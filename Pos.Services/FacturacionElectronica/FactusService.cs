using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.FacturacionElectronica;

public record FEResultado(bool Exito, string? Cufe, string? Mensaje, int? FacturaElectronicaId = null);

/// <summary>
/// Integración con Factus (factura electrónica DIAN). Portado de FactusService.js: OAuth
/// (grant_type=password), construcción del documento (customer + items con tributos), envío a
/// /v1/bills/validate y almacenamiento de CUFE/PDF/estado en facturas_electronicas.
/// NOTA: la transmisión real requiere credenciales válidas de Factus (sandbox/producción).
/// </summary>
public class FactusService
{
    private readonly IDbContextFactory<PosDbContext> _factory;
    private readonly ILogger<FactusService> _logger;
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(40) };

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public FactusService(IDbContextFactory<PosDbContext> factory, ILogger<FactusService> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    // ---- Configuración ----

    public ConfiguracionFactus? ObtenerConfig()
    {
        using var db = _factory.CreateDbContext();
        return db.ConfiguracionFactus.AsNoTracking().FirstOrDefault();
    }

    public void GuardarConfig(ConfiguracionFactus cfg)
    {
        using var db = _factory.CreateDbContext();
        var actual = db.ConfiguracionFactus.FirstOrDefault();
        if (actual == null)
        {
            db.ConfiguracionFactus.Add(cfg);
        }
        else
        {
            actual.Endpoint = cfg.Endpoint; actual.Email = cfg.Email; actual.Password = cfg.Password;
            actual.ClientId = cfg.ClientId; actual.ClientSecret = cfg.ClientSecret; actual.Ambiente = cfg.Ambiente;
            actual.Activo = cfg.Activo; actual.Nit = cfg.Nit; actual.RazonSocial = cfg.RazonSocial;
            actual.NombreComercial = cfg.NombreComercial; actual.Direccion = cfg.Direccion; actual.Telefono = cfg.Telefono;
            actual.EmailFacturacion = cfg.EmailFacturacion;
        }
        db.SaveChanges();
    }

    // ---- OAuth ----

    public async Task<(bool ok, string mensaje)> ProbarConexionAsync()
    {
        var cfg = ObtenerConfig();
        if (cfg == null) return (false, "No hay configuración de Factus.");
        var token = await ObtenerTokenAsync(cfg);
        return token != null ? (true, "Conexión exitosa con Factus.") : (false, "No se pudo autenticar. Revisa las credenciales y el endpoint.");
    }

    private async Task<string?> ObtenerTokenAsync(ConfiguracionFactus cfg)
    {
        if (!string.IsNullOrEmpty(cfg.AccessToken) && cfg.TokenExpiry is DateTime exp && exp > DateTime.Now.AddMinutes(2))
            return cfg.AccessToken;

        try
        {
            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["client_id"] = cfg.ClientId,
                ["client_secret"] = cfg.ClientSecret,
                ["username"] = cfg.Email,
                ["password"] = cfg.Password
            });
            using var resp = await Http.PostAsync($"{cfg.Endpoint.TrimEnd('/')}/oauth/token", form);
            var body = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("Factus OAuth {Code}: {Body}", (int)resp.StatusCode, Recortar(body));
                return null;
            }
            using var doc = JsonDocument.Parse(body);
            var token = doc.RootElement.TryGetProperty("access_token", out var t) ? t.GetString() : null;
            int expira = doc.RootElement.TryGetProperty("expires_in", out var e) ? e.GetInt32() : 3600;
            if (token == null) return null;

            using var db = _factory.CreateDbContext();
            var c = db.ConfiguracionFactus.Find(cfg.Id);
            if (c != null) { c.AccessToken = token; c.TokenExpiry = DateTime.Now.AddSeconds(expira - 60); db.SaveChanges(); }
            return token;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Factus OAuth error");
            return null;
        }
    }

    // ---- Transmisión de factura ----

    public async Task<FEResultado> TransmitirAsync(int facturaId)
    {
        var cfg = ObtenerConfig();
        if (cfg == null || !cfg.Activo) return new FEResultado(false, null, "Factura electrónica no está activa/configurada.");

        using var db = _factory.CreateDbContext();
        var factura = db.Facturas.FirstOrDefault(f => f.Id == facturaId);
        if (factura == null) return new FEResultado(false, null, "Factura no encontrada.");
        var detalles = db.DetallesFactura.AsNoTracking().Where(d => d.FacturaId == facturaId).ToList();
        var prodIds = detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value).Distinct().ToList();
        var nombres = db.Productos.AsNoTracking().Where(p => prodIds.Contains(p.Id)).ToDictionary(p => p.Id, p => p.Nombre);
        var cliente = factura.ClienteId is int cid ? db.Clientes.AsNoTracking().FirstOrDefault(c => c.Id == cid) : null;

        var payload = ConstruirDocumento(factura, detalles, nombres, cliente);

        var token = await ObtenerTokenAsync(cfg);
        if (token == null)
            return GuardarError(db, factura, cliente, "No se pudo autenticar con Factus.", "AUTH_ERROR");

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, $"{cfg.Endpoint.TrimEnd('/')}/v1/bills/validate");
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            req.Content = new StringContent(JsonSerializer.Serialize(payload, JsonOpts), Encoding.UTF8, "application/json");

            using var resp = await Http.SendAsync(req);
            var body = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                return GuardarError(db, factura, cliente, $"Factus {(int)resp.StatusCode}: {Recortar(body)}", "TRANSMISSION_ERROR", body);

            return GuardarExito(db, factura, cliente, body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Factus transmisión error");
            return GuardarError(db, factura, cliente, ex.Message, "TRANSMISSION_ERROR");
        }
    }

    private FacturaDocumento ConstruirDocumento(Factura f, List<DetalleFactura> detalles, Dictionary<int, string> nombres, Cliente? cliente)
    {
        bool esJuridica = cliente?.TipoPersonaId == 2;
        string tipoDoc = cliente?.TipoDocumento ?? "CC";
        string identificacion = cliente?.NumeroDocumento ?? "222222222222";

        var customer = new FacturaCustomer
        {
            IdentificationDocumentId = FactusHelpers.MapearTipoDocumentoId(tipoDoc),
            Identification = identificacion,
            Dv = (esJuridica || tipoDoc == "NIT") ? FactusHelpers.CalcularDV(identificacion) : null,
            Company = esJuridica ? cliente?.Nombre : null,
            Names = esJuridica ? null : (cliente?.Nombre ?? "CONSUMIDOR FINAL"),
            LegalOrganizationId = esJuridica ? 1 : 2,
            TributeId = 21,
            MunicipalityId = cliente?.CodigoMunicipio ?? "05001",
            Address = cliente?.Direccion,
            Email = cliente?.Email,
            Phone = cliente?.Telefono
        };

        var items = detalles.Select(d => new FacturaItem
        {
            CodeReference = d.ProductoId is int pid ? $"PROD{pid}" : "SIN-CODIGO",
            Name = d.ProductoId is int p && nombres.TryGetValue(p, out var n) ? n : "Producto",
            Quantity = d.Cantidad,
            Price = d.PrecioUnitario,
            DiscountRate = 0,
            Discount = d.Descuento,
            TaxRate = d.PorcentajeImpuesto,
            UnitMeasureId = 70,
            StandardCodeId = 1,
            IsExcluded = d.PorcentajeImpuesto == 0 ? 1 : 0,
            TributeId = FactusHelpers.TributeId(d.TipoImpuesto)
        }).ToList();

        return new FacturaDocumento
        {
            Document = "01",
            ReferenceCode = $"FAC{f.NumeroFactura}",
            PaymentForm = "1",
            PaymentMethodCode = f.MetodoPago ?? "10",
            Customer = customer,
            Items = items
        };
    }

    private FEResultado GuardarExito(PosDbContext db, Factura factura, Cliente? cliente, string body)
    {
        string? cufe = null, numero = null, status = null, pdf = null, xml = null, publicUrl = null, factusId = null;
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            var data = root.TryGetProperty("data", out var d) ? d : root;
            var bill = data.TryGetProperty("bill", out var b) ? b : data;
            cufe = Str(bill, "cufe");
            numero = Str(bill, "number");
            status = Str(bill, "status");
            factusId = Str(bill, "id");
            pdf = Str(bill, "pdf_url") ?? Str(data, "pdf_url");
            xml = Str(bill, "xml_url") ?? Str(data, "xml_url");
            publicUrl = Str(bill, "public_url") ?? Str(data, "public_url");
        }
        catch { /* respuesta inesperada: se guarda igual con lo disponible */ }

        var fe = new FacturaElectronica
        {
            FacturaId = factura.Id,
            ResolucionId = factura.ResolucionId,
            NumeroFacturaElectronica = numero ?? factura.NumeroFactura,
            Prefijo = "FAC",
            Numero = long.TryParse(new string((numero ?? "0").Where(char.IsDigit).ToArray()), out var nn) ? nn : 0,
            Cufe = cufe,
            FactusId = factusId,
            FactusStatus = status ?? "validada",
            PdfUrl = pdf ?? publicUrl,
            XmlUrl = xml,
            FactusResponse = body,
            Subtotal = factura.Subtotal,
            Impuestos = factura.Impuesto + factura.Impoconsumo,
            Descuentos = factura.Descuento,
            Total = factura.Total,
            ClienteTipoDocumento = cliente?.TipoDocumento,
            ClienteNumeroDocumento = cliente?.NumeroDocumento,
            ClienteNombre = cliente?.Nombre ?? factura.ClienteNombre,
            FechaEmision = DateTime.Now,
            FechaEnvioFactus = DateTime.Now
        };
        db.FacturasElectronicas.Add(fe);
        factura.TieneFacturaElectronica = true;
        if (numero != null) factura.NumeroFactura = numero;
        db.SaveChanges();
        _logger.LogInformation("Factura electrónica transmitida: {Num} CUFE={Cufe}", fe.NumeroFacturaElectronica, cufe);
        return new FEResultado(true, cufe, "Transmitida a la DIAN.", fe.Id);
    }

    private FEResultado GuardarError(PosDbContext db, Factura factura, Cliente? cliente, string mensaje, string codigo, string? body = null)
    {
        var fe = new FacturaElectronica
        {
            FacturaId = factura.Id,
            ResolucionId = factura.ResolucionId,
            NumeroFacturaElectronica = factura.NumeroFactura,
            Prefijo = "FAC",
            Numero = 0,
            FactusStatus = "error",
            ErrorMessage = mensaje,
            ErrorCode = codigo,
            FactusResponse = body,
            Subtotal = factura.Subtotal,
            Impuestos = factura.Impuesto + factura.Impoconsumo,
            Descuentos = factura.Descuento,
            Total = factura.Total,
            ClienteNombre = cliente?.Nombre ?? factura.ClienteNombre,
            FechaEmision = DateTime.Now
        };
        db.FacturasElectronicas.Add(fe);
        db.SaveChanges();
        _logger.LogWarning("Factura electrónica con error: {Msg}", mensaje);
        return new FEResultado(false, null, mensaje, fe.Id);
    }

    private static string? Str(JsonElement el, string prop) =>
        el.ValueKind == JsonValueKind.Object && el.TryGetProperty(prop, out var v) && v.ValueKind != JsonValueKind.Null
            ? (v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString())
            : null;

    private static string Recortar(string s) => s.Length > 400 ? s.Substring(0, 400) : s;
}

// ---- Modelos del documento Factus (snake_case por la JsonNamingPolicy) ----

public class FacturaDocumento
{
    public string Document { get; set; } = "01";
    public long? NumberingRangeId { get; set; }
    public string ReferenceCode { get; set; } = "";
    public string? Observation { get; set; }
    public string PaymentForm { get; set; } = "1";
    public string PaymentMethodCode { get; set; } = "10";
    public FacturaCustomer Customer { get; set; } = new();
    public List<FacturaItem> Items { get; set; } = new();
}

public class FacturaCustomer
{
    public int IdentificationDocumentId { get; set; }
    public string Identification { get; set; } = "";
    public string? Dv { get; set; }
    public string? Company { get; set; }
    public string? Names { get; set; }
    public int LegalOrganizationId { get; set; }
    public int TributeId { get; set; }
    public string MunicipalityId { get; set; } = "05001";
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
}

public class FacturaItem
{
    public string CodeReference { get; set; } = "";
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxRate { get; set; }
    public int UnitMeasureId { get; set; } = 70;
    public int StandardCodeId { get; set; } = 1;
    public int IsExcluded { get; set; }
    public int TributeId { get; set; }
}

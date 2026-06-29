using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Pos.Data;

namespace Pos.Services.Impresion;

/// <summary>
/// Arma e imprime el tiquete de una factura. Para Fase 1 imprime de forma síncrona vía winspool
/// (RAW) a la impresora indicada o a la predeterminada; si no hay impresora, guarda el tiquete a
/// un archivo de texto (previsualización). La cola en proceso con reintentos se añade luego.
/// </summary>
public class ImpresionService
{
    private readonly IDbContextFactory<PosDbContext> _factory;
    private readonly ILogger<ImpresionService> _logger;

    public ImpresionService(IDbContextFactory<PosDbContext> factory, ILogger<ImpresionService> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public ReciboData CargarRecibo(int facturaId)
    {
        using var db = _factory.CreateDbContext();
        var f = db.Facturas.AsNoTracking().First(x => x.Id == facturaId);
        var cfg = db.ConfiguracionSistema.AsNoTracking().FirstOrDefault();
        var detalles = db.DetallesFactura.AsNoTracking().Where(d => d.FacturaId == facturaId).ToList();

        var productoIds = detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value).Distinct().ToList();
        var nombresProd = db.Productos.AsNoTracking().Where(p => productoIds.Contains(p.Id))
            .ToDictionary(p => p.Id, p => p.Nombre);
        var varianteIds = detalles.Where(d => d.VarianteId != null).Select(d => d.VarianteId!.Value).Distinct().ToList();
        var nombresVar = db.ProductosVariantes.AsNoTracking().Where(v => varianteIds.Contains(v.Id))
            .ToDictionary(v => v.Id, v => v.Nombre);

        string? metodo = null;
        if (f.MetodoPagoId is int mpid)
            metodo = db.MetodosPago.AsNoTracking().Where(m => m.Id == mpid).Select(m => m.Nombre).FirstOrDefault();

        var data = new ReciboData
        {
            NegocioNombre = cfg?.NombreNegocio ?? "Comidas Rápidas",
            Nit = cfg?.Nit,
            Direccion = cfg?.Direccion,
            Telefono = cfg?.Telefono,
            NumeroFactura = f.NumeroFactura,
            Fecha = f.CreatedAt,
            ClienteNombre = f.ClienteNombre ?? "CONSUMIDOR FINAL",
            Subtotal = f.Subtotal,
            Iva = f.Impuesto,
            Impoconsumo = f.Impoconsumo,
            Descuento = f.Descuento,
            Total = f.Total,
            Propina = f.PropinaMonto,
            MetodoPago = metodo ?? f.MetodoPago ?? "Efectivo",
            DineroRecibido = f.DineroRecibido,
            Cambio = f.Cambio
        };

        foreach (var d in detalles)
        {
            string nombre = d.VarianteId is int vid && nombresVar.TryGetValue(vid, out var nv) ? nv
                : d.ProductoId is int pid && nombresProd.TryGetValue(pid, out var np) ? np
                : "Producto";
            // El valor mostrado por línea es el precio de venta (IVA incluido) por cantidad.
            decimal totalLinea = d.PrecioUnitario * d.Cantidad - d.Descuento;
            data.Items.Add(new ReciboItem(d.Cantidad, nombre, d.PrecioUnitario, totalLinea));
        }

        return data;
    }

    /// <summary>
    /// Imprime el tiquete. Devuelve el nombre de la impresora usada, o la ruta del archivo si no
    /// había impresora disponible. No lanza por falta de impresora (registra y guarda a archivo).
    /// </summary>
    public string ImprimirFactura(int facturaId, string? impresora = null, int anchoPapel = 80, string? carpetaFallback = null)
    {
        var data = CargarRecibo(facturaId);
        int ancho = anchoPapel == 58 ? 32 : 48;
        var lineas = ReciboFormatter.Construir(data, ancho);
        var bytes = ReciboFormatter.AEscPos(lineas);

        var destino = impresora ?? RawPrinterHelper.ImpresoraPredeterminada();
        if (!string.IsNullOrWhiteSpace(destino))
        {
            try
            {
                RawPrinterHelper.EnviarBytes(destino!, bytes);
                _logger.LogInformation("Tiquete de factura {Num} enviado a la impresora '{Imp}'.", data.NumeroFactura, destino);
                return destino!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fallo al imprimir en '{Imp}'; se guardará a archivo.", destino);
            }
        }

        // Sin impresora (o falló): guardar previsualización + bytes a archivo.
        return GuardarAArchivo(facturaId, data, lineas, bytes, ancho, carpetaFallback);
    }

    /// <summary>Imprime (o guarda a archivo) el tiquete de cocina de una comanda.</summary>
    public string ImprimirComanda(int comandaId, string? impresora = null, int anchoPapel = 80, string? carpetaFallback = null)
    {
        var data = CargarComanda(comandaId);
        int ancho = anchoPapel == 58 ? 32 : 48;
        var bytes = ComandaFormatter.AEscPos(data, ancho);

        var destino = impresora ?? RawPrinterHelper.ImpresoraPredeterminada();
        if (!string.IsNullOrWhiteSpace(destino))
        {
            try
            {
                RawPrinterHelper.EnviarBytes(destino!, bytes);
                _logger.LogInformation("Comanda {Num} enviada a la impresora '{Imp}'.", data.Numero, destino);
                return destino!;
            }
            catch (Exception ex) { _logger.LogError(ex, "Fallo al imprimir comanda en '{Imp}'.", destino); }
        }

        carpetaFallback ??= Path.Combine(Path.GetTempPath(), "PosComidasRapidas_tickets");
        Directory.CreateDirectory(carpetaFallback);
        string txtPath = Path.Combine(carpetaFallback, $"comanda_{data.Numero}.txt");
        File.WriteAllText(txtPath, ComandaFormatter.ATexto(data, ancho));
        File.WriteAllBytes(Path.Combine(carpetaFallback, $"comanda_{data.Numero}.escpos.bin"), bytes);
        _logger.LogWarning("Sin impresora. Comanda guardada en '{Txt}'.", txtPath);
        return txtPath;
    }

    public ComandaData CargarComanda(int comandaId)
    {
        using var db = _factory.CreateDbContext();
        var c = db.Comandas.AsNoTracking().First(x => x.Id == comandaId);
        var detalles = db.DetallesComanda.AsNoTracking()
            .Where(d => d.ComandaId == comandaId && d.Estado != "anulado").ToList();

        var prodIds = detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value).Distinct().ToList();
        var nombres = db.Productos.AsNoTracking().Where(p => prodIds.Contains(p.Id)).ToDictionary(p => p.Id, p => p.Nombre);
        var zonas = db.ZonasCocina.AsNoTracking().ToDictionary(z => z.Id, z => z.Nombre);
        var mesa = db.Mesas.AsNoTracking().FirstOrDefault(m => m.Id == c.MesaId);

        var data = new ComandaData
        {
            Numero = c.NumeroComanda,
            Mesa = mesa != null ? (mesa.Nombre ?? $"Mesa {mesa.Numero}") : $"Mesa {c.MesaId}",
            Fecha = c.CreatedAt,
            Mesero = c.MeseroNombre ?? c.Usuario,
            Notas = c.NotasGenerales
        };
        foreach (var d in detalles)
        {
            string nombre = d.ProductoId is int pid && nombres.TryGetValue(pid, out var n) ? n : "Producto";
            string? zona = d.ZonaCocinaId is int zid && zonas.TryGetValue(zid, out var zn) ? zn : null;
            data.Items.Add(new ComandaItem(d.Cantidad, nombre, d.Notas, zona));
        }
        return data;
    }

    /// <summary>Imprime (o guarda) el tiquete de cierre de caja.</summary>
    public string ImprimirCierre(int cierreId, string? impresora = null, int anchoPapel = 80, string? carpetaFallback = null)
    {
        var data = CargarCierre(cierreId);
        int ancho = anchoPapel == 58 ? 32 : 48;
        var bytes = CierreFormatter.AEscPos(data, ancho);

        var destino = impresora ?? RawPrinterHelper.ImpresoraPredeterminada();
        if (!string.IsNullOrWhiteSpace(destino))
        {
            try { RawPrinterHelper.EnviarBytes(destino!, bytes); _logger.LogInformation("Cierre {Id} impreso en '{Imp}'.", cierreId, destino); return destino!; }
            catch (Exception ex) { _logger.LogError(ex, "Fallo al imprimir cierre en '{Imp}'.", destino); }
        }
        carpetaFallback ??= Path.Combine(Path.GetTempPath(), "PosComidasRapidas_tickets");
        Directory.CreateDirectory(carpetaFallback);
        string txt = Path.Combine(carpetaFallback, $"cierre_{cierreId}.txt");
        File.WriteAllText(txt, CierreFormatter.ATexto(data, ancho));
        _logger.LogWarning("Sin impresora. Cierre guardado en '{Txt}'.", txt);
        return txt;
    }

    public CierreData CargarCierre(int cierreId)
    {
        using var db = _factory.CreateDbContext();
        var c = db.CierresCaja.AsNoTracking().First(x => x.Id == cierreId);
        var cfg = db.ConfiguracionSistema.AsNoTracking().FirstOrDefault();
        return new CierreData
        {
            Negocio = cfg?.NombreNegocio ?? "Comidas Rápidas",
            Fecha = c.FechaCierre,
            Usuario = c.Usuario,
            MontoInicial = c.MontoInicial ?? 0,
            TotalVentas = c.TotalVentas ?? 0,
            Efectivo = c.TotalEfectivo ?? 0,
            Tarjeta = c.TotalTarjeta ?? 0,
            Transferencia = c.TotalTransferencia ?? 0,
            Ingresos = c.TotalIngresos,
            Egresos = c.TotalEgresos,
            Esperado = c.MontoEsperado ?? 0,
            Contado = c.MontoFinal,
            Diferencia = c.Diferencia,
            Propinas = c.TotalPropinas,
            CantidadFacturas = c.CantidadFacturas,
            ConsecutivoInicial = c.ConsecutivoInicial,
            ConsecutivoFinal = c.ConsecutivoFinal
        };
    }

    /// <summary>Texto plano del tiquete (para previsualización en pantalla).</summary>
    public string RenderizarTexto(int facturaId, int anchoPapel = 80)
    {
        var data = CargarRecibo(facturaId);
        int ancho = anchoPapel == 58 ? 32 : 48;
        return ReciboFormatter.ATexto(ReciboFormatter.Construir(data, ancho), ancho);
    }

    private string GuardarAArchivo(int facturaId, ReciboData data, List<ReciboLinea> lineas, byte[] bytes, int ancho, string? carpeta)
    {
        carpeta ??= Path.Combine(Path.GetTempPath(), "PosComidasRapidas_tickets");
        Directory.CreateDirectory(carpeta);
        string baseName = $"factura_{data.NumeroFactura}_{facturaId}";
        string txtPath = Path.Combine(carpeta, baseName + ".txt");
        string binPath = Path.Combine(carpeta, baseName + ".escpos.bin");
        File.WriteAllText(txtPath, ReciboFormatter.ATexto(lineas, ancho));
        File.WriteAllBytes(binPath, bytes);
        _logger.LogWarning("Sin impresora disponible. Tiquete guardado en '{Txt}'.", txtPath);
        return txtPath;
    }
}

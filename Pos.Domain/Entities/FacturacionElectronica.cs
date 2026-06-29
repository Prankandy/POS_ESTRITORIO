using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

/// <summary>Configuración del proveedor de factura electrónica (Factus). Un único registro.</summary>
[Table("configuracion_factus")]
public class ConfiguracionFactus : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Endpoint { get; set; } = "https://sandbox.factus.com.co/api";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiry { get; set; }
    /// <summary>sandbox | production.</summary>
    public string Ambiente { get; set; } = "sandbox";
    public bool Activo { get; set; }
    public string? Nit { get; set; }
    public string? RazonSocial { get; set; }
    public string? NombreComercial { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? EmailFacturacion { get; set; }
    public string? RegimenTributario { get; set; }
    public string? TipoContribuyente { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Registro de una factura transmitida (o intentada) a la DIAN vía Factus.</summary>
[Table("facturas_electronicas")]
public class FacturaElectronica : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public int FacturaId { get; set; }
    public int? ResolucionId { get; set; }
    public string NumeroFacturaElectronica { get; set; } = "";
    public string Prefijo { get; set; } = "";
    public long Numero { get; set; }
    public string? Cufe { get; set; }
    public string? FactusId { get; set; }
    public string? FactusStatus { get; set; }
    public string? PdfUrl { get; set; }
    public string? XmlUrl { get; set; }
    public string? AttachedDocumentUrl { get; set; }
    /// <summary>jsonb en origen; respuesta cruda de Factus como texto JSON.</summary>
    public string? FactusResponse { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Impuestos { get; set; }
    public decimal Descuentos { get; set; }
    public decimal Total { get; set; }
    public string? ClienteTipoDocumento { get; set; }
    public string? ClienteNumeroDocumento { get; set; }
    public string? ClienteNombre { get; set; }
    public string? ClienteEmail { get; set; }
    public string? ClienteTelefono { get; set; }
    public string? ClienteDireccion { get; set; }
    public DateTime FechaEmision { get; set; }
    public DateTime? FechaEnvioFactus { get; set; }
    public DateTime? FechaAprobacionDian { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("historial_resoluciones")]
public class HistorialResolucion : IHasCreatedAt
{
    public int Id { get; set; }
    public int ResolucionId { get; set; }
    public long NumeroAnterior { get; set; }
    public long NumeroNuevo { get; set; }
    public string Motivo { get; set; } = "";
    public int? FacturaId { get; set; }
    public string? Usuario { get; set; }
    public DateTime CreatedAt { get; set; }
}

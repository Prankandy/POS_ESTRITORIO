using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("proveedores")]
public class Proveedor : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string RazonSocial { get; set; } = null!;
    public string? NombreComercial { get; set; }
    public string TipoDocumento { get; set; } = "NIT";
    public string NumeroDocumento { get; set; } = null!;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Celular { get; set; }
    public string? Direccion { get; set; }
    public string? Ciudad { get; set; }
    public int PlazoPago { get; set; }
    public string? NombreContacto { get; set; }
    public string? Notas { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("cuentas_por_cobrar")]
public class CuentaPorCobrar : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public int FacturaId { get; set; }
    public int ClienteId { get; set; }
    public decimal MontoOriginal { get; set; }
    public decimal MontoCxc { get; set; }
    public decimal SaldoPendiente { get; set; }
    public DateTime FechaFactura { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public int DiasCredito { get; set; } = 30;
    /// <summary>pendiente | parcial | pagada | anulada.</summary>
    public string Estado { get; set; } = "pendiente";
    public string? Notas { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("abonos_cxc")]
public class AbonoCxc : IHasCreatedAt
{
    public int Id { get; set; }
    public int CuentaPorCobrarId { get; set; }
    public decimal Monto { get; set; }
    public int MetodoPagoId { get; set; }
    public DateTime FechaPago { get; set; }
    public string? Referencia { get; set; }
    public string? Notas { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

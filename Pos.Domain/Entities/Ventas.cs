using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("metodos_pago")]
public class MetodoPago : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string CodigoDian { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? Icono { get; set; }
    public bool Activo { get; set; } = true;
    public int Orden { get; set; }
    public string? Color { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("clientes")]
public class Cliente : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string TipoDocumento { get; set; } = null!;
    public string NumeroDocumento { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Celular { get; set; }
    public string? Direccion { get; set; }
    public string? Ciudad { get; set; }
    public string? Departamento { get; set; }
    public string? CodigoPostal { get; set; }
    public string? CodigoMunicipio { get; set; }
    public string? Dv { get; set; }
    public int? DepartamentoId { get; set; }
    public int? CiudadId { get; set; }
    public bool Activo { get; set; } = true;
    public bool EsEditable { get; set; } = true;
    public bool EsConsumidorFinal { get; set; }
    public int? TipoPersonaId { get; set; }
    public string? PrimerNombre { get; set; }
    public string? SegundoNombre { get; set; }
    public string? PrimerApellido { get; set; }
    public string? SegundoApellido { get; set; }
    public string? Notas { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("facturas")]
public class Factura : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string NumeroFactura { get; set; } = null!;
    public int? AperturaCajaId { get; set; }
    public int? ResolucionId { get; set; }
    public int? ClienteId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "pendiente";
    public string? MetodoPago { get; set; }
    public int? MetodoPagoId { get; set; }
    public decimal? DineroRecibido { get; set; }
    public decimal? Cambio { get; set; }
    public string? ClienteNombre { get; set; }
    public bool TieneFacturaElectronica { get; set; }
    public int? MesaId { get; set; }
    public decimal PropinaMonto { get; set; }
    public string? PropinaMetodo { get; set; } = "10%";
    public decimal Ica { get; set; }
    public decimal Retefuente { get; set; }
    public decimal Impoconsumo { get; set; }
    public Guid? IdempotencyKey { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
    public ICollection<FacturaMetodoPago> MetodosPago { get; set; } = new List<FacturaMetodoPago>();
}

[Table("detalle_factura")]
public class DetalleFactura : IHasCreatedAt
{
    public int Id { get; set; }
    public int? FacturaId { get; set; }
    public int? ProductoId { get; set; }
    public int? VarianteId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
    public string? Notas { get; set; }
    public string? TipoImpuesto { get; set; }
    public decimal PorcentajeImpuesto { get; set; }
    public bool ParaLlevar { get; set; }
    public DateTime CreatedAt { get; set; }

    public Factura? Factura { get; set; }
}

[Table("factura_metodos_pago")]
public class FacturaMetodoPago : IHasCreatedAt
{
    public int Id { get; set; }
    public int FacturaId { get; set; }
    public int MetodoPagoId { get; set; }
    public decimal Monto { get; set; }
    public DateTime CreatedAt { get; set; }

    public Factura? Factura { get; set; }
}

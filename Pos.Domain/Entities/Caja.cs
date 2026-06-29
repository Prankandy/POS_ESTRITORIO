using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("cajas")]
public class Caja : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Codigo { get; set; } = null!;
    public string? Ubicacion { get; set; }
    public bool Activa { get; set; } = true;
    public int? ResolucionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("aperturas_caja")]
public class AperturaCaja : IHasCreatedAt
{
    public int Id { get; set; }
    public DateTime FechaApertura { get; set; }
    public decimal MontoInicial { get; set; }
    public string? Usuario { get; set; }
    public string Estado { get; set; } = "abierta";
    public string? Notas { get; set; }
    public int? CajaId { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("cierres_caja")]
public class CierreCaja : IHasCreatedAt
{
    public int Id { get; set; }
    public int? AperturaCajaId { get; set; }
    public DateTime FechaCierre { get; set; }
    public decimal? MontoInicial { get; set; }
    public decimal? TotalVentas { get; set; }
    public decimal? TotalEfectivo { get; set; }
    public decimal? TotalTarjeta { get; set; }
    public decimal? TotalTransferencia { get; set; }
    public decimal TotalIngresos { get; set; }
    public decimal TotalEgresos { get; set; }
    public decimal? MontoFinal { get; set; }
    public decimal? MontoEsperado { get; set; }
    public decimal? Diferencia { get; set; }
    public int CantidadFacturas { get; set; }
    public string? Usuario { get; set; }
    public string? Notas { get; set; }
    public decimal? TotalEnCajaEfectivo { get; set; }
    public decimal TotalPropinas { get; set; }
    public string? ConsecutivoInicial { get; set; }
    public string? ConsecutivoFinal { get; set; }

    // Campos jsonb del reporte de cierre, guardados como texto JSON.
    public string? ArqueoDetalle { get; set; }
    public string? Impuestos { get; set; }
    public string? FacturasEspera { get; set; }
    public string? ProductosVendidos { get; set; }
    public string? PropinasDetalle { get; set; }
    public string? TurnosDetalle { get; set; }
    public string? VentasDetalle { get; set; }

    public DateTime CreatedAt { get; set; }
}

[Table("movimientos_caja")]
public class MovimientoCaja : IHasCreatedAt
{
    public int Id { get; set; }
    public int AperturaCajaId { get; set; }
    public string Tipo { get; set; } = null!;
    public decimal Monto { get; set; }
    public string Concepto { get; set; } = null!;
    public string? Descripcion { get; set; }
    public int? ProveedorId { get; set; }
    public int? MetodoPagoId { get; set; }
    public string? Usuario { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("movimientos_inventario")]
public class MovimientoInventario : IHasCreatedAt
{
    public int Id { get; set; }
    public string Tipo { get; set; } = null!;
    public int? ProductoId { get; set; }
    public int? VarianteId { get; set; }
    public int Cantidad { get; set; }
    public decimal? CostoUnitario { get; set; }
    public decimal? CostoTotal { get; set; }
    public int? StockAnterior { get; set; }
    public int? StockNuevo { get; set; }
    public int? FacturaId { get; set; }
    public int? UsuarioId { get; set; }
    public string? Nota { get; set; }
    public string? ReferenciaExterna { get; set; }
    public DateTime CreatedAt { get; set; }
}

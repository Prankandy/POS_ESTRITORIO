using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("comandas")]
public class Comanda : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string NumeroComanda { get; set; } = null!;
    public int MesaId { get; set; }
    public int? MeseroId { get; set; }
    public int? FacturaId { get; set; }
    /// <summary>pendiente | en_preparacion | completada | facturada | cancelada.</summary>
    public string Estado { get; set; } = "pendiente";
    public string? NotasGenerales { get; set; }
    public string? Usuario { get; set; }
    public string? MeseroNombre { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<DetalleComanda> Detalles { get; set; } = new List<DetalleComanda>();
}

[Table("detalle_comanda")]
public class DetalleComanda : IHasCreatedAt
{
    public int Id { get; set; }
    public int? ComandaId { get; set; }
    public int? ProductoId { get; set; }
    public int? VarianteId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public string? Notas { get; set; }
    /// <summary>pendiente | preparando | listo | entregado | anulado.</summary>
    public string Estado { get; set; } = "pendiente";
    public string? MotivoAnulacion { get; set; }
    public int? ZonaCocinaId { get; set; }
    public int? AnuladoPor { get; set; }
    public DateTime? AnuladoAt { get; set; }
    public int? FacturaId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Comanda? Comanda { get; set; }
}

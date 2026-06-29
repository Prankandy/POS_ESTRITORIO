using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("categorias")]
public class Categoria : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public string TipoInterfaz { get; set; } = "retail";
    public string? ImagenUrl { get; set; }
    public int Orden { get; set; }
    public string? CodigoExterno { get; set; }
    public string Color { get; set; } = "#3b82f6";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("productos")]
public class Producto : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int? CategoriaId { get; set; }
    public bool Activo { get; set; } = true;
    public string? ImagenUrl { get; set; }
    /// <summary>jsonb en origen; guardado como texto JSON.</summary>
    public string? ImagenesAdicionales { get; set; }
    public string TipoInterfaz { get; set; } = "retail";
    public string? Sku { get; set; }
    public string? CodigoBarras { get; set; }
    public bool TieneVariantes { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public decimal CostoPromedio { get; set; }

    // Identidad fiscal (consumo en el local)
    public bool Gravado { get; set; }
    public string? TipoImpuesto { get; set; }
    public decimal PorcentajeIva { get; set; }
    public decimal PorcentajeImpoconsumo { get; set; } = 8m;
    public bool Excluido { get; set; }
    public bool Exento { get; set; }

    // Identidad fiscal dual (para llevar)
    public bool ImpuestoDual { get; set; }
    public bool PlGravado { get; set; }
    public string? PlTipoImpuesto { get; set; }
    public decimal PlPorcentajeIva { get; set; }
    public decimal PlPorcentajeImpoconsumo { get; set; }
    public bool PlExcluido { get; set; }
    public bool PlExento { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Categoria? Categoria { get; set; }
    public ICollection<ProductoVariante> Variantes { get; set; } = new List<ProductoVariante>();
}

[Table("productos_variantes")]
public class ProductoVariante : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Sku { get; set; }
    public string? CodigoBarras { get; set; }
    public decimal PrecioAdicional { get; set; }
    public decimal? PrecioVenta { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public decimal CostoPromedio { get; set; }
    public string? ImagenUrl { get; set; }
    public bool Activo { get; set; } = true;

    public bool Gravado { get; set; }
    public string? TipoImpuesto { get; set; }
    public decimal PorcentajeIva { get; set; }
    public decimal PorcentajeImpoconsumo { get; set; } = 8m;
    public bool Excluido { get; set; }
    public bool Exento { get; set; }

    public bool ImpuestoDual { get; set; }
    public bool PlGravado { get; set; }
    public string? PlTipoImpuesto { get; set; }
    public decimal PlPorcentajeIva { get; set; }
    public decimal PlPorcentajeImpoconsumo { get; set; }
    public bool PlExcluido { get; set; }
    public bool PlExento { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Producto? Producto { get; set; }
}

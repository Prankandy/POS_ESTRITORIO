using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("categorias_insumos")]
public class CategoriaInsumo : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? Color { get; set; }
    public bool Activo { get; set; } = true;
    public int Orden { get; set; }
    public string? CodigoExterno { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("unidades_medida")]
public class UnidadMedida : IHasCreatedAt
{
    public int Id { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    /// <summary>volumen | peso | unidad.</summary>
    public string Tipo { get; set; } = null!;
    /// <summary>Factor a la unidad base del tipo (p. ej. lt=1000 ml; kg=1000 g; unidad=1).</summary>
    public decimal FactorBase { get; set; } = 1m;
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

[Table("insumos")]
public class Insumo : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public int? CategoriaInsumoId { get; set; }
    public int UnidadMedidaId { get; set; }
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoPromedio { get; set; }
    public int? ProveedorId { get; set; }
    public bool Activo { get; set; } = true;
    public string? CodigoExterno { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("movimientos_insumos")]
public class MovimientoInsumo : IHasCreatedAt
{
    public int Id { get; set; }
    public int InsumoId { get; set; }
    /// <summary>entrada | salida | ajuste | venta | devolucion | consumo_interno.</summary>
    public string Tipo { get; set; } = null!;
    public decimal Cantidad { get; set; }
    public decimal StockAnterior { get; set; }
    public decimal StockNuevo { get; set; }
    public decimal? CostoUnitario { get; set; }
    public string? Nota { get; set; }
    public string? ReferenciaExterna { get; set; }
    public int? UsuarioId { get; set; }
    public int? FacturaId { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("recetas")]
public class Receta : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    /// <summary>Cuántas porciones produce la receta (la cantidad se divide por esto).</summary>
    public int Rendimiento { get; set; } = 1;
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<RecetaInsumo> Insumos { get; set; } = new List<RecetaInsumo>();
}

[Table("receta_insumos")]
public class RecetaInsumo : IHasCreatedAt
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    public int InsumoId { get; set; }
    public decimal Cantidad { get; set; }
    public int UnidadMedidaId { get; set; }
    public string? Notas { get; set; }
    public int Orden { get; set; }
    public DateTime CreatedAt { get; set; }

    public Receta? Receta { get; set; }
}

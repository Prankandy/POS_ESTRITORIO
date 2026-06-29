using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("salones")]
public class Salon : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public int Orden { get; set; }
    public decimal PlanoAncho { get; set; } = 1200m;
    public decimal PlanoAlto { get; set; } = 800m;
    /// <summary>"generico" o "diseno".</summary>
    public string ModoVisualizacion { get; set; } = "generico";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("mesas")]
public class Mesa : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public string? Nombre { get; set; }
    public int? SalonId { get; set; }
    public int Capacidad { get; set; } = 4;
    /// <summary>disponible | en_uso | ocupada | facturada.</summary>
    public string Estado { get; set; } = "disponible";
    public int? BloqueadaPor { get; set; }
    public DateTime? BloqueadaHasta { get; set; }
    public double PosicionX { get; set; }
    public double PosicionY { get; set; }
    public double Ancho { get; set; } = 100;
    public double Alto { get; set; } = 100;
    public double Rotacion { get; set; }
    /// <summary>rectangular | redonda | cuadrada.</summary>
    public string Forma { get; set; } = "rectangular";
    public string? Color { get; set; }
    public int ZIndex { get; set; }
    public string? Icono { get; set; }
    public bool Activa { get; set; } = true;
    public int? MesaPadreId { get; set; }
    public bool EsSubmesa { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("meseros")]
public class Mesero : IHasCreatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

[Table("zonas_cocina")]
public class ZonaCocina : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string Color { get; set; } = "#3b82f6";
    public bool Activa { get; set; } = true;
    public int Orden { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("objetos_decorativos")]
public class ObjetoDecorativo : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public int SalonId { get; set; }
    /// <summary>imagen | texto | pared | barra | planta | etc.</summary>
    public string Tipo { get; set; } = null!;
    public string? Nombre { get; set; }
    public decimal PosicionX { get; set; }
    public decimal PosicionY { get; set; }
    public decimal Ancho { get; set; } = 100m;
    public decimal Alto { get; set; } = 100m;
    public decimal Rotacion { get; set; }
    public string? Color { get; set; }
    public int ZIndex { get; set; }
    public string? Icono { get; set; }
    /// <summary>jsonb en origen; texto JSON.</summary>
    public string? Propiedades { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

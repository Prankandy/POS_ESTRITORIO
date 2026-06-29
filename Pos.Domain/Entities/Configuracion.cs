using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

/// <summary>Configuración global. Solo debe existir 1 registro (id = 1).</summary>
[Table("configuracion_sistema")]
public class ConfiguracionSistema : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string NombreNegocio { get; set; } = "Comidas Rápidas";
    public string? Nit { get; set; }
    public string? RazonSocial { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? SitioWeb { get; set; }
    public string? LogoUrl { get; set; }

    public decimal IvaPorcentaje { get; set; } = 0m;
    public bool AplicarIvaAutomaticamente { get; set; } = true;
    public bool HabilitarDescuentos { get; set; } = true;
    public decimal DescuentoMaximoPorcentaje { get; set; } = 50m;
    public bool RequiereAutorizacionDescuento { get; set; } = true;

    public string Moneda { get; set; } = "COP";
    public string SimboloMoneda { get; set; } = "$";
    public string SeparadorMiles { get; set; } = ".";
    public string SeparadorDecimales { get; set; } = ",";
    public int Decimales { get; set; } = 0;

    public string PrefijoFactura { get; set; } = "FAC-";
    public int NumeroInicialFactura { get; set; } = 1;

    public bool AlertasInventarioBajo { get; set; } = true;
    public bool PermitirVentasSinStock { get; set; } = false;
    public bool ControlInventarioActivo { get; set; } = true;

    public bool HabilitarPropinas { get; set; } = true;
    public decimal PropinaPorcentajeDefecto { get; set; } = 10m;
    public string ModoVisualizacionMesas { get; set; } = "generico";

    // Columnas jsonb del sistema de referencia, guardadas como texto JSON.
    public string? TurnosDisponibles { get; set; } = "[\"mañana\",\"tarde\",\"noche\"]";
    public string? HorariosAtencion { get; set; }
    public string? DiasFestivos { get; set; } = "[]";

    public string? ActualizadoPor { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("modulos_sistema")]
public class ModuloSistema : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? Icono { get; set; }
    public int Orden { get; set; }
    public bool Habilitado { get; set; } = true;
    public bool EsCore { get; set; }
    public string? RequierePermiso { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("modulos_items")]
public class ModuloItem : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public int? ModuloId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Titulo { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? Icono { get; set; }
    public string Ruta { get; set; } = null!;
    public int Orden { get; set; }
    public bool Habilitado { get; set; } = true;
    public string? RequierePermiso { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("resoluciones_electronicas")]
public class ResolucionElectronica : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public bool EsElectronica { get; set; } = true;
    public string NumeroResolucion { get; set; } = null!;
    public DateOnly FechaResolucion { get; set; }
    public string Prefijo { get; set; } = null!;
    public long RangoInicial { get; set; }
    public long RangoFinal { get; set; }
    public long NumeroActual { get; set; }
    public DateOnly FechaVigenciaDesde { get; set; }
    public DateOnly FechaVigenciaHasta { get; set; }
    public string? ClaveTecnica { get; set; }
    public string? SetPruebas { get; set; }
    public bool Activa { get; set; } = true;
    public string Tipo { get; set; } = "factura";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("departamentos")]
public class Departamento : IHasCreatedAt
{
    public int Id { get; set; }
    public string CodigoDian { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

[Table("ciudades")]
public class Ciudad : IHasCreatedAt
{
    public int Id { get; set; }
    public string CodigoDian { get; set; } = null!;
    public int? DepartamentoId { get; set; }
    public string Nombre { get; set; } = null!;
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Configuracion;

/// <summary>Acceso a la configuración global del sistema (un único registro, id = 1).</summary>
public class ConfiguracionService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public ConfiguracionService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public ConfiguracionSistema Obtener()
    {
        using var db = _factory.CreateDbContext();
        return db.ConfiguracionSistema.AsNoTracking().FirstOrDefault()
               ?? new ConfiguracionSistema { Id = 1 };
    }

    /// <summary>Guarda los datos de empresa y parámetros generales.</summary>
    public void GuardarEmpresa(ConfiguracionSistema datos)
    {
        using var db = _factory.CreateDbContext();
        var c = db.ConfiguracionSistema.FirstOrDefault() ?? new ConfiguracionSistema { Id = 1 };
        bool nuevo = c.Id == 0 || !db.ConfiguracionSistema.Any();
        c.NombreNegocio = datos.NombreNegocio;
        c.Nit = datos.Nit;
        c.RazonSocial = datos.RazonSocial;
        c.Direccion = datos.Direccion;
        c.Telefono = datos.Telefono;
        c.Email = datos.Email;
        c.PrefijoFactura = datos.PrefijoFactura;
        c.IvaPorcentaje = datos.IvaPorcentaje;
        c.HabilitarPropinas = datos.HabilitarPropinas;
        c.PropinaPorcentajeDefecto = datos.PropinaPorcentajeDefecto;
        c.ControlInventarioActivo = datos.ControlInventarioActivo;
        c.PermitirVentasSinStock = datos.PermitirVentasSinStock;
        if (nuevo) db.ConfiguracionSistema.Add(c);
        db.SaveChanges();
    }

    /// <summary>Medios de pago activos, ordenados.</summary>
    public List<MetodoPago> MetodosPagoActivos()
    {
        using var db = _factory.CreateDbContext();
        return db.MetodosPago.AsNoTracking().Where(m => m.Activo).OrderBy(m => m.Orden).ToList();
    }
}

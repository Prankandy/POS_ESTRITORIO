using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Services.Seguridad;

namespace Pos.Services.Configuracion;

/// <summary>Ítem del menú navegable.</summary>
public record MenuItem(string Codigo, string Titulo, string? Descripcion, string? Icono, string Ruta, string? RequierePermiso);

/// <summary>Grupo de menú (módulo) con sus ítems visibles.</summary>
public record MenuModulo(string Codigo, string Nombre, string? Icono, int Orden, IReadOnlyList<MenuItem> Items);

/// <summary>
/// Construye el menú a partir de modulos_sistema + modulos_items (data-driven), filtrando por
/// módulo habilitado y por los permisos del usuario actual. Replica buildMenuFromModulos del web.
/// </summary>
public class ModulosService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public ModulosService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    /// <summary>Todos los módulos (para administración).</summary>
    public List<ModuloSistema> ListarTodos()
    {
        using var db = _factory.CreateDbContext();
        return db.ModulosSistema.AsNoTracking().OrderBy(m => m.Orden).ToList();
    }

    public void ToggleModulo(int id, bool habilitado)
    {
        using var db = _factory.CreateDbContext();
        var m = db.ModulosSistema.Find(id);
        if (m == null || m.EsCore) return; // los módulos core no se desactivan
        m.Habilitado = habilitado;
        db.SaveChanges();
    }

    /// <summary>Códigos de los módulos habilitados.</summary>
    public HashSet<string> ModulosHabilitados()
    {
        using var db = _factory.CreateDbContext();
        return db.ModulosSistema.Where(m => m.Habilitado).Select(m => m.Codigo)
                 .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Menú visible para la sesión: módulos habilitados con sus ítems permitidos.</summary>
    public List<MenuModulo> ConstruirMenu(SesionActual sesion)
    {
        using var db = _factory.CreateDbContext();

        var modulos = db.ModulosSistema.AsNoTracking()
            .Where(m => m.Habilitado)
            .OrderBy(m => m.Orden)
            .ToList();

        var items = db.ModulosItems.AsNoTracking()
            .Where(i => i.Habilitado)
            .OrderBy(i => i.Orden)
            .ToList();

        var resultado = new List<MenuModulo>();
        foreach (var m in modulos)
        {
            var visibles = items
                .Where(i => i.ModuloId == m.Id)
                .Where(i => string.IsNullOrEmpty(i.RequierePermiso) || sesion.TienePermiso(i.RequierePermiso!))
                .Select(i => new MenuItem(i.Codigo, i.Titulo, i.Descripcion, i.Icono, i.Ruta, i.RequierePermiso))
                .ToList();

            if (visibles.Count > 0)
                resultado.Add(new MenuModulo(m.Codigo, m.Nombre, m.Icono, m.Orden, visibles));
        }
        return resultado;
    }
}

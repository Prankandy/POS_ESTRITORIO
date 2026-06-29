using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Catalogo;

/// <summary>Consulta de catálogo (categorías y productos) para el punto de venta.</summary>
public class CatalogoService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public CatalogoService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<Categoria> CategoriasActivas()
    {
        using var db = _factory.CreateDbContext();
        return db.Categorias.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.Orden).ThenBy(c => c.Nombre).ToList();
    }

    public List<Producto> ProductosPorCategoria(int? categoriaId)
    {
        using var db = _factory.CreateDbContext();
        var q = db.Productos.AsNoTracking().Where(p => p.Activo);
        if (categoriaId is int cid) q = q.Where(p => p.CategoriaId == cid);
        return q.OrderBy(p => p.Nombre).ToList();
    }

    /// <summary>Búsqueda por nombre, SKU o código de barras (para la caja de búsqueda del POS).</summary>
    public List<Producto> Buscar(string texto, int limite = 20)
    {
        if (string.IsNullOrWhiteSpace(texto)) return new();
        using var db = _factory.CreateDbContext();
        var t = texto.Trim();
        return db.Productos.AsNoTracking()
            .Where(p => p.Activo && (
                p.Nombre.Contains(t) ||
                (p.Sku != null && p.Sku.Contains(t)) ||
                (p.CodigoBarras != null && p.CodigoBarras.Contains(t))))
            .OrderBy(p => p.Nombre)
            .Take(limite)
            .ToList();
    }

    public List<Producto> PorIds(IEnumerable<int> ids)
    {
        var lista = ids.Distinct().ToList();
        using var db = _factory.CreateDbContext();
        return db.Productos.AsNoTracking().Where(p => lista.Contains(p.Id)).ToList();
    }

    /// <summary>Coincidencia exacta por SKU o código de barras (lector de código de barras).</summary>
    public Producto? PorCodigoExacto(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo)) return null;
        using var db = _factory.CreateDbContext();
        var c = codigo.Trim();
        return db.Productos.AsNoTracking()
            .FirstOrDefault(p => p.Activo && (p.Sku == c || p.CodigoBarras == c));
    }
}

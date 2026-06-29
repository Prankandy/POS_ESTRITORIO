using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Inventario;

/// <summary>Insumo con datos para mostrar (unidad, categoría, alerta de bajo stock).</summary>
public record InsumoVista(Insumo Insumo, string Unidad, string Categoria, bool Bajo);

/// <summary>CRUD de insumos, stock, entradas (costo promedio ponderado) y ajustes.</summary>
public class InsumosService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public InsumosService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<UnidadMedida> Unidades()
    {
        using var db = _factory.CreateDbContext();
        return db.UnidadesMedida.AsNoTracking().Where(u => u.Activo).OrderBy(u => u.Nombre).ToList();
    }

    public List<Insumo> InsumosActivos()
    {
        using var db = _factory.CreateDbContext();
        return db.Insumos.AsNoTracking().Where(i => i.Activo).OrderBy(i => i.Nombre).ToList();
    }

    public List<InsumoVista> ListarConStock()
    {
        using var db = _factory.CreateDbContext();
        var insumos = db.Insumos.AsNoTracking().Where(i => i.Activo).OrderBy(i => i.Nombre).ToList();
        var unidades = db.UnidadesMedida.AsNoTracking().ToDictionary(u => u.Id, u => u.Codigo);
        var cats = db.CategoriasInsumos.AsNoTracking().ToDictionary(c => c.Id, c => c.Nombre);
        return insumos.Select(i => new InsumoVista(
            i,
            unidades.GetValueOrDefault(i.UnidadMedidaId, ""),
            i.CategoriaInsumoId is int cid ? cats.GetValueOrDefault(cid, "") : "",
            i.StockActual <= i.StockMinimo)).ToList();
    }

    public List<InsumoVista> BajoStock() => ListarConStock().Where(v => v.Bajo).ToList();

    /// <summary>Entrada de stock con costo promedio ponderado.</summary>
    public void RegistrarEntrada(int insumoId, decimal cantidad, decimal costoUnitario, int? usuarioId = null, string? nota = null)
    {
        if (cantidad <= 0) throw new InvalidOperationException("La cantidad debe ser positiva.");
        using var db = _factory.CreateDbContext();
        var insumo = db.Insumos.Find(insumoId) ?? throw new InvalidOperationException("Insumo no encontrado.");

        decimal anterior = insumo.StockActual;
        decimal nuevo = anterior + cantidad;
        decimal costoAnterior = insumo.CostoPromedio;
        insumo.CostoPromedio = nuevo > 0 ? ((anterior * costoAnterior) + (cantidad * costoUnitario)) / nuevo : costoUnitario;
        insumo.CostoUnitario = costoUnitario;
        insumo.StockActual = nuevo;

        db.MovimientosInsumos.Add(new MovimientoInsumo
        {
            InsumoId = insumoId,
            Tipo = "entrada",
            Cantidad = cantidad,
            StockAnterior = anterior,
            StockNuevo = nuevo,
            CostoUnitario = costoUnitario,
            UsuarioId = usuarioId,
            Nota = nota ?? "Entrada de inventario"
        });
        db.SaveChanges();
    }

    /// <summary>Ajuste de stock (conteo físico): fija el stock al valor indicado.</summary>
    public void Ajustar(int insumoId, decimal nuevoStock, int? usuarioId = null, string? nota = null)
    {
        using var db = _factory.CreateDbContext();
        var insumo = db.Insumos.Find(insumoId) ?? throw new InvalidOperationException("Insumo no encontrado.");
        decimal anterior = insumo.StockActual;
        insumo.StockActual = nuevoStock;
        db.MovimientosInsumos.Add(new MovimientoInsumo
        {
            InsumoId = insumoId,
            Tipo = "ajuste",
            Cantidad = nuevoStock - anterior,
            StockAnterior = anterior,
            StockNuevo = nuevoStock,
            CostoUnitario = insumo.CostoPromedio,
            UsuarioId = usuarioId,
            Nota = nota ?? "Ajuste por conteo físico"
        });
        db.SaveChanges();
    }

    public Insumo Crear(string nombre, int unidadMedidaId, int? categoriaId, decimal stockInicial, decimal stockMinimo, decimal costo)
    {
        using var db = _factory.CreateDbContext();
        var insumo = new Insumo
        {
            Nombre = nombre,
            UnidadMedidaId = unidadMedidaId,
            CategoriaInsumoId = categoriaId,
            StockActual = stockInicial,
            StockMinimo = stockMinimo,
            CostoUnitario = costo,
            CostoPromedio = costo,
            Activo = true
        };
        db.Insumos.Add(insumo);
        db.SaveChanges();
        return insumo;
    }
}

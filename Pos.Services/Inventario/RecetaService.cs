using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Services.Ventas;

namespace Pos.Services.Inventario;

/// <summary>
/// Recetas (BOM) y explosión de insumos al vender. Al vender un producto con receta activa,
/// descuenta los insumos convirtiendo unidades por factor_base, replicando la lógica del web.
/// </summary>
public class RecetaService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public RecetaService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    /// <summary>Descuenta insumos por las recetas de los productos vendidos (dentro de la transacción de venta).</summary>
    public void ExplotarBOM(PosDbContext db, IReadOnlyList<DetalleInput> detalles, int facturaId, int? usuarioId)
    {
        var prodIds = detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value).Distinct().ToList();
        if (prodIds.Count == 0) return;

        var recetas = db.Recetas.Where(r => r.Activo && prodIds.Contains(r.ProductoId)).ToList();
        if (recetas.Count == 0) return;

        var recetaIds = recetas.Select(r => r.Id).ToList();
        var recetaInsumos = db.RecetaInsumos.Where(ri => recetaIds.Contains(ri.RecetaId)).ToList();
        var factores = db.UnidadesMedida.ToDictionary(u => u.Id, u => u.FactorBase);

        foreach (var d in detalles)
        {
            if (d.ProductoId is not int pid) continue;
            var receta = recetas.FirstOrDefault(r => r.ProductoId == pid);
            if (receta == null) continue;

            decimal multiplicador = receta.Rendimiento > 0 ? (decimal)d.Cantidad / receta.Rendimiento : d.Cantidad;

            foreach (var ri in recetaInsumos.Where(x => x.RecetaId == receta.Id))
            {
                var insumo = db.Insumos.Find(ri.InsumoId);
                if (insumo == null) continue;

                decimal factorReceta = factores.GetValueOrDefault(ri.UnidadMedidaId, 1m);
                decimal factorInsumo = factores.GetValueOrDefault(insumo.UnidadMedidaId, 1m);
                decimal cantidadBase = ri.Cantidad * factorReceta;
                decimal cantidadEnInsumo = factorInsumo != 0 ? cantidadBase / factorInsumo : cantidadBase;
                decimal aDescontar = cantidadEnInsumo * multiplicador;

                decimal anterior = insumo.StockActual;
                insumo.StockActual = anterior - aDescontar;
                db.MovimientosInsumos.Add(new MovimientoInsumo
                {
                    InsumoId = insumo.Id,
                    Tipo = "venta",
                    Cantidad = -aDescontar,
                    StockAnterior = anterior,
                    StockNuevo = insumo.StockActual,
                    CostoUnitario = insumo.CostoPromedio,
                    FacturaId = facturaId,
                    UsuarioId = usuarioId,
                    Nota = $"Venta factura {facturaId}"
                });
            }
        }
    }

    // ---- CRUD para el editor de recetas ----

    public Receta? ObtenerPorProducto(int productoId)
    {
        using var db = _factory.CreateDbContext();
        var receta = db.Recetas.AsNoTracking().FirstOrDefault(r => r.ProductoId == productoId);
        if (receta == null) return null;
        receta.Insumos = db.RecetaInsumos.AsNoTracking().Where(ri => ri.RecetaId == receta.Id).OrderBy(ri => ri.Orden).ToList();
        return receta;
    }

    /// <summary>Crea o reemplaza la receta de un producto con sus insumos.</summary>
    public void Guardar(int productoId, string? nombre, int rendimiento, List<RecetaInsumo> insumos)
    {
        using var db = _factory.CreateDbContext();
        using var tx = db.Database.BeginTransaction();
        var receta = db.Recetas.FirstOrDefault(r => r.ProductoId == productoId);
        if (receta == null)
        {
            receta = new Receta { ProductoId = productoId, Nombre = nombre, Rendimiento = Math.Max(1, rendimiento), Activo = true };
            db.Recetas.Add(receta);
            db.SaveChanges();
        }
        else
        {
            receta.Nombre = nombre;
            receta.Rendimiento = Math.Max(1, rendimiento);
            var viejos = db.RecetaInsumos.Where(ri => ri.RecetaId == receta.Id).ToList();
            db.RecetaInsumos.RemoveRange(viejos);
            db.SaveChanges();
        }

        int orden = 1;
        foreach (var ri in insumos)
            db.RecetaInsumos.Add(new RecetaInsumo
            {
                RecetaId = receta.Id,
                InsumoId = ri.InsumoId,
                Cantidad = ri.Cantidad,
                UnidadMedidaId = ri.UnidadMedidaId,
                Notas = ri.Notas,
                Orden = orden++
            });
        db.SaveChanges();
        tx.Commit();
    }
}

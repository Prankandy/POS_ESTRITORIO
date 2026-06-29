using Pos.Data;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos.Services.Ventas;

namespace Pos.Services.Inventario;

/// <summary>Excepción de negocio para stock insuficiente.</summary>
public class StockInsuficienteException : Exception
{
    public StockInsuficienteException(string mensaje) : base(mensaje) { }
}

/// <summary>
/// Movimientos de inventario con decremento de stock EXPLÍCITO (reemplaza el trigger
/// actualizar_stock_movimiento de Postgres). Todas las operaciones deben ejecutarse dentro
/// de la transacción del llamador; el llamador hace SaveChanges/Commit.
/// </summary>
public class InventarioService
{
    /// <summary>
    /// Registra un movimiento y actualiza el stock en la misma operación.
    /// La cantidad va con signo (venta = negativa). Devuelve el movimiento agregado al contexto.
    /// </summary>
    public MovimientoInventario RegistrarMovimiento(
        PosDbContext db,
        int? productoId,
        int? varianteId,
        int cantidadConSigno,
        string tipo,
        string? nota = null,
        string? referencia = null,
        int? facturaId = null,
        int? usuarioId = null,
        decimal? costoUnitario = null)
    {
        int stockAnterior;
        int stockNuevo;

        if (varianteId is int vid)
        {
            var variante = db.ProductosVariantes.First(v => v.Id == vid);
            stockAnterior = variante.StockActual;
            stockNuevo = stockAnterior + cantidadConSigno;
            variante.StockActual = stockNuevo;
        }
        else if (productoId is int pid)
        {
            var producto = db.Productos.First(p => p.Id == pid);
            stockAnterior = producto.StockActual;
            stockNuevo = stockAnterior + cantidadConSigno;
            producto.StockActual = stockNuevo;
        }
        else
        {
            throw new ArgumentException("Se requiere productoId o varianteId.");
        }

        var mov = new MovimientoInventario
        {
            Tipo = tipo,
            ProductoId = productoId,
            VarianteId = varianteId,
            Cantidad = cantidadConSigno,
            StockAnterior = stockAnterior,
            StockNuevo = stockNuevo,
            FacturaId = facturaId,
            UsuarioId = usuarioId,
            Nota = nota,
            ReferenciaExterna = referencia,
            CostoUnitario = costoUnitario
        };
        db.MovimientosInventario.Add(mov);
        return mov;
    }

    /// <summary>Verifica stock suficiente para los detalles de una venta; lanza si falta.</summary>
    public void VerificarStock(PosDbContext db, IEnumerable<DetalleInput> detalles)
    {
        foreach (var d in detalles)
        {
            if (d.VarianteId is int vid)
            {
                var v = db.ProductosVariantes.First(x => x.Id == vid);
                if (v.StockActual < d.Cantidad)
                    throw new StockInsuficienteException($"Stock insuficiente para la variante '{v.Nombre}' (disponible {v.StockActual}, requerido {d.Cantidad}).");
            }
            else if (d.ProductoId is int pid)
            {
                var p = db.Productos.First(x => x.Id == pid);
                if (p.StockActual < d.Cantidad)
                    throw new StockInsuficienteException($"Stock insuficiente para '{p.Nombre}' (disponible {p.StockActual}, requerido {d.Cantidad}).");
            }
        }
    }

    /// <summary>Registra el movimiento de venta (cantidad negativa) por cada detalle.</summary>
    public void DescontarPorVenta(PosDbContext db, IEnumerable<DetalleInput> detalles, int facturaId, string numeroFactura, int? usuarioId)
    {
        foreach (var d in detalles)
        {
            RegistrarMovimiento(
                db,
                productoId: d.VarianteId == null ? d.ProductoId : null,
                varianteId: d.VarianteId,
                cantidadConSigno: -d.Cantidad,
                tipo: TipoMovimientoInventario.Venta,
                nota: "Venta",
                referencia: $"Factura {numeroFactura}",
                facturaId: facturaId,
                usuarioId: usuarioId);
        }
    }
}

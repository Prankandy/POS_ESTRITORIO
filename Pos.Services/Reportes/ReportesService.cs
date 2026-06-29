using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Enums;

namespace Pos.Services.Reportes;

public record ResumenVentas(decimal TotalVentas, int CantidadFacturas, decimal TicketPromedio, decimal TotalImpuestos, decimal TotalPropinas);
public record ProductoVendido(string Nombre, int Cantidad, decimal Total);
public record VentaMetodo(string Metodo, decimal Total);

/// <summary>Reportes de ventas por periodo (cálculos en memoria para evitar Sum(decimal) en SQLite).</summary>
public class ReportesService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public ReportesService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    private List<int> FacturaIds(PosDbContext db, DateTime desde, DateTime hasta) =>
        db.Facturas.Where(f => f.Estado == EstadoFactura.Pagada && f.CreatedAt >= desde && f.CreatedAt < hasta)
                   .Select(f => f.Id).ToList();

    public ResumenVentas Resumen(DateTime desde, DateTime hasta)
    {
        using var db = _factory.CreateDbContext();
        var facturas = db.Facturas.AsNoTracking()
            .Where(f => f.Estado == EstadoFactura.Pagada && f.CreatedAt >= desde && f.CreatedAt < hasta).ToList();
        decimal total = facturas.Sum(f => f.Total - f.PropinaMonto);
        int n = facturas.Count;
        decimal imp = facturas.Sum(f => f.Impuesto + f.Impoconsumo);
        decimal prop = facturas.Sum(f => f.PropinaMonto);
        return new ResumenVentas(total, n, n > 0 ? Math.Round(total / n, 2) : 0, imp, prop);
    }

    public List<ProductoVendido> ProductosMasVendidos(DateTime desde, DateTime hasta, int topN = 10)
    {
        using var db = _factory.CreateDbContext();
        var ids = FacturaIds(db, desde, hasta);
        var detalles = db.DetallesFactura.AsNoTracking().Where(d => d.FacturaId != null && ids.Contains(d.FacturaId.Value)).ToList();
        var prodIds = detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value).Distinct().ToList();
        var nombres = db.Productos.AsNoTracking().Where(p => prodIds.Contains(p.Id)).ToDictionary(p => p.Id, p => p.Nombre);
        return detalles.Where(d => d.ProductoId != null)
            .GroupBy(d => d.ProductoId!.Value)
            .Select(g => new ProductoVendido(nombres.GetValueOrDefault(g.Key, "?"), g.Sum(x => x.Cantidad), g.Sum(x => x.Total)))
            .OrderByDescending(x => x.Cantidad).Take(topN).ToList();
    }

    public List<VentaMetodo> VentasPorMetodo(DateTime desde, DateTime hasta)
    {
        using var db = _factory.CreateDbContext();
        var ids = FacturaIds(db, desde, hasta);
        var pagos = db.FacturaMetodosPago.AsNoTracking().Where(p => ids.Contains(p.FacturaId)).ToList();
        var metodos = db.MetodosPago.AsNoTracking().ToDictionary(m => m.Id, m => m.Nombre);
        return pagos.GroupBy(p => p.MetodoPagoId)
            .Select(g => new VentaMetodo(metodos.GetValueOrDefault(g.Key, "?"), g.Sum(x => x.Monto)))
            .OrderByDescending(x => x.Total).ToList();
    }
}

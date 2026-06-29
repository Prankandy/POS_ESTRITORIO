using Microsoft.EntityFrameworkCore;
using Pos.Data;

namespace Pos.Services.Ventas;

public record FacturaResumen(int Id, string Numero, DateTime Fecha, decimal Total, string Estado,
    bool TieneFE, string? FEStatus, string? Cufe, string? MetodoPago);

/// <summary>Consultas de facturas (historial de ventas).</summary>
public class VentasConsultaService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public VentasConsultaService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<FacturaResumen> Recientes(int n = 200)
    {
        using var db = _factory.CreateDbContext();
        var facturas = db.Facturas.AsNoTracking().OrderByDescending(f => f.Id).Take(n).ToList();
        var ids = facturas.Select(f => f.Id).ToList();
        var fes = db.FacturasElectronicas.AsNoTracking().Where(fe => ids.Contains(fe.FacturaId)).ToList();
        return facturas.Select(f =>
        {
            var fe = fes.Where(x => x.FacturaId == f.Id).OrderByDescending(x => x.Id).FirstOrDefault();
            return new FacturaResumen(f.Id, f.NumeroFactura, f.CreatedAt, f.Total, f.Estado,
                f.TieneFacturaElectronica, fe?.FactusStatus, fe?.Cufe, f.MetodoPago);
        }).ToList();
    }
}

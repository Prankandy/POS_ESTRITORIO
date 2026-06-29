using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Compras;

public record CxcVista(CuentaPorCobrar Cuenta, string Cliente, string Factura);

/// <summary>Cuentas por cobrar (ventas a crédito) y abonos.</summary>
public class CxcService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public CxcService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    /// <summary>Crea una CxC dentro de la transacción de venta (cuando hay pago con código DIAN 2).</summary>
    public void CrearDesdeFactura(PosDbContext db, Factura factura, decimal montoCxc, int diasCredito, int? usuarioId)
    {
        if (factura.ClienteId is not int clienteId || montoCxc <= 0) return;
        var fecha = factura.CreatedAt == default ? DateTime.Now : factura.CreatedAt;
        db.CuentasPorCobrar.Add(new CuentaPorCobrar
        {
            FacturaId = factura.Id,
            ClienteId = clienteId,
            MontoOriginal = factura.Total,
            MontoCxc = montoCxc,
            SaldoPendiente = montoCxc,
            FechaFactura = fecha,
            FechaVencimiento = DateOnly.FromDateTime(fecha.AddDays(diasCredito)),
            DiasCredito = diasCredito,
            Estado = "pendiente",
            CreatedBy = usuarioId
        });
    }

    public List<CxcVista> Listar(bool soloPendientes = true)
    {
        using var db = _factory.CreateDbContext();
        var q = db.CuentasPorCobrar.AsNoTracking().AsQueryable();
        if (soloPendientes) q = q.Where(c => c.Estado == "pendiente" || c.Estado == "parcial");
        var cuentas = q.OrderBy(c => c.FechaVencimiento).ToList();
        var clienteIds = cuentas.Select(c => c.ClienteId).Distinct().ToList();
        var facturaIds = cuentas.Select(c => c.FacturaId).Distinct().ToList();
        var clientes = db.Clientes.AsNoTracking().Where(c => clienteIds.Contains(c.Id)).ToDictionary(c => c.Id, c => c.Nombre);
        var facturas = db.Facturas.AsNoTracking().Where(f => facturaIds.Contains(f.Id)).ToDictionary(f => f.Id, f => f.NumeroFactura);
        return cuentas.Select(c => new CxcVista(c,
            clientes.GetValueOrDefault(c.ClienteId, $"Cliente #{c.ClienteId}"),
            facturas.GetValueOrDefault(c.FacturaId, $"#{c.FacturaId}"))).ToList();
    }

    public decimal TotalPendiente() => Listar(true).Sum(v => v.Cuenta.SaldoPendiente);

    public void Abonar(int cxcId, decimal monto, int metodoPagoId, int? usuarioId, string? referencia = null)
    {
        if (monto <= 0) throw new InvalidOperationException("El abono debe ser positivo.");
        using var db = _factory.CreateDbContext();
        using var tx = db.Database.BeginTransaction();
        var cxc = db.CuentasPorCobrar.Find(cxcId) ?? throw new InvalidOperationException("Cuenta no encontrada.");
        if (monto > cxc.SaldoPendiente) monto = cxc.SaldoPendiente;

        db.AbonosCxc.Add(new AbonoCxc
        {
            CuentaPorCobrarId = cxcId,
            Monto = monto,
            MetodoPagoId = metodoPagoId,
            FechaPago = DateTime.Now,
            Referencia = referencia,
            CreatedBy = usuarioId
        });
        cxc.SaldoPendiente -= monto;
        cxc.Estado = cxc.SaldoPendiente <= 0 ? "pagada" : "parcial";
        db.SaveChanges();
        tx.Commit();
    }
}

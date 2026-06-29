using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Domain.Enums;

namespace Pos.Services.Caja;

/// <summary>Resumen en vivo del turno de caja abierto.</summary>
public record ResumenCaja(decimal MontoInicial, decimal TotalVentas, decimal Efectivo, decimal Tarjeta,
    decimal Transferencia, decimal Ingresos, decimal Egresos, decimal EsperadoEfectivo, int CantidadFacturas, decimal Propinas);

/// <summary>Apertura, movimientos y cierre de caja con reporte de totales.</summary>
public class CajaService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public CajaService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    /// <summary>Calcula los totales del turno abierto (sin cerrarlo) para la pantalla y el arqueo.</summary>
    public ResumenCaja ResumenApertura(int aperturaId)
    {
        using var db = _factory.CreateDbContext();
        var apertura = db.AperturasCaja.AsNoTracking().FirstOrDefault(a => a.Id == aperturaId);
        if (apertura == null) return new ResumenCaja(0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

        var facturas = db.Facturas.AsNoTracking()
            .Where(f => f.AperturaCajaId == aperturaId && f.Estado == EstadoFactura.Pagada).ToList();
        decimal totalVentas = facturas.Sum(f => f.Total - f.PropinaMonto);
        decimal propinas = facturas.Sum(f => f.PropinaMonto);

        var pagos = (from fp in db.FacturaMetodosPago.AsNoTracking()
                     join f in db.Facturas.AsNoTracking() on fp.FacturaId equals f.Id
                     join mp in db.MetodosPago.AsNoTracking() on fp.MetodoPagoId equals mp.Id
                     where f.AperturaCajaId == aperturaId && f.Estado == EstadoFactura.Pagada
                     select new { mp.CodigoDian, fp.Monto }).ToList();
        decimal efectivo = pagos.Where(p => p.CodigoDian == CodigoDian.Efectivo).Sum(p => p.Monto);
        decimal tarjeta = pagos.Where(p => p.CodigoDian is CodigoDian.TarjetaCredito or CodigoDian.TarjetaDebito).Sum(p => p.Monto);
        decimal transferencia = pagos.Where(p => p.CodigoDian is CodigoDian.Transferencia or CodigoDian.Consignacion or CodigoDian.DebitoInterbancario).Sum(p => p.Monto);

        decimal ingresos = db.MovimientosCaja.Where(m => m.AperturaCajaId == aperturaId && m.Tipo == TipoMovimientoCaja.Ingreso).Select(m => m.Monto).AsEnumerable().Sum();
        decimal egresos = db.MovimientosCaja.Where(m => m.AperturaCajaId == aperturaId && m.Tipo == TipoMovimientoCaja.Egreso).Select(m => m.Monto).AsEnumerable().Sum();

        return new ResumenCaja(apertura.MontoInicial, totalVentas, efectivo, tarjeta, transferencia,
            ingresos, egresos, apertura.MontoInicial + efectivo + ingresos - egresos, facturas.Count, propinas);
    }

    public List<MovimientoCaja> MovimientosDe(int aperturaId)
    {
        using var db = _factory.CreateDbContext();
        return db.MovimientosCaja.AsNoTracking().Where(m => m.AperturaCajaId == aperturaId)
            .OrderByDescending(m => m.Id).ToList();
    }

    public List<CierreCaja> ListarCierres(int n = 100)
    {
        using var db = _factory.CreateDbContext();
        return db.CierresCaja.AsNoTracking().OrderByDescending(c => c.Id).Take(n).ToList();
    }

    public CierreCaja? ObtenerCierre(int id)
    {
        using var db = _factory.CreateDbContext();
        return db.CierresCaja.AsNoTracking().FirstOrDefault(c => c.Id == id);
    }

    /// <summary>Apertura de caja activa (estado "abierta"), o null.</summary>
    public AperturaCaja? AperturaActiva()
    {
        using var db = _factory.CreateDbContext();
        return db.AperturasCaja.AsNoTracking().FirstOrDefault(a => a.Estado == EstadoCaja.Abierta);
    }

    public AperturaCaja AbrirCaja(decimal montoInicial, string usuario, int? cajaId = null, string? notas = null)
    {
        using var db = _factory.CreateDbContext();
        if (db.AperturasCaja.Any(a => a.Estado == EstadoCaja.Abierta))
            throw new InvalidOperationException("Ya existe una caja abierta. Ciérrela antes de abrir otra.");

        var apertura = new AperturaCaja
        {
            FechaApertura = DateTime.Now,
            MontoInicial = montoInicial,
            Usuario = usuario,
            Estado = EstadoCaja.Abierta,
            CajaId = cajaId,
            Notas = notas
        };
        db.AperturasCaja.Add(apertura);
        db.SaveChanges();
        return apertura;
    }

    public MovimientoCaja RegistrarMovimiento(int aperturaId, string tipo, decimal monto, string concepto,
        string? descripcion = null, string? usuario = null, int? metodoPagoId = null, int? proveedorId = null)
    {
        if (monto <= 0) throw new ArgumentException("El monto debe ser positivo.");
        using var db = _factory.CreateDbContext();
        var mov = new MovimientoCaja
        {
            AperturaCajaId = aperturaId,
            Tipo = tipo,
            Monto = monto,
            Concepto = concepto,
            Descripcion = descripcion,
            Usuario = usuario,
            MetodoPagoId = metodoPagoId,
            ProveedorId = proveedorId
        };
        db.MovimientosCaja.Add(mov);
        db.SaveChanges();
        return mov;
    }

    /// <summary>
    /// Cierra la caja y genera el reporte (desglose por método de pago, propinas, ingresos/egresos,
    /// monto esperado y diferencia). El arqueo físico es opcional.
    /// </summary>
    public CierreCaja CerrarCaja(int aperturaId, string usuario, decimal? montoContado = null,
        string? arqueoDetalleJson = null, string? notas = null)
    {
        using var db = _factory.CreateDbContext();
        var apertura = db.AperturasCaja.FirstOrDefault(a => a.Id == aperturaId)
            ?? throw new InvalidOperationException("Apertura de caja no encontrada.");
        if (apertura.Estado != EstadoCaja.Abierta)
            throw new InvalidOperationException("La caja ya está cerrada.");

        var facturas = db.Facturas.AsNoTracking()
            .Where(f => f.AperturaCajaId == aperturaId && f.Estado == EstadoFactura.Pagada)
            .ToList();

        decimal totalVentas = facturas.Sum(f => f.Total - f.PropinaMonto);
        decimal totalPropinas = facturas.Sum(f => f.PropinaMonto);
        int cantidad = facturas.Count;

        // Desglose por método de pago real (factura_metodos_pago join metodos_pago).
        var pagos = (from fp in db.FacturaMetodosPago.AsNoTracking()
                     join f in db.Facturas.AsNoTracking() on fp.FacturaId equals f.Id
                     join mp in db.MetodosPago.AsNoTracking() on fp.MetodoPagoId equals mp.Id
                     where f.AperturaCajaId == aperturaId && f.Estado == EstadoFactura.Pagada
                     select new { mp.CodigoDian, mp.Nombre, fp.Monto }).ToList();

        decimal efectivo = pagos.Where(p => p.CodigoDian == CodigoDian.Efectivo).Sum(p => p.Monto);
        decimal tarjeta = pagos.Where(p => p.CodigoDian is CodigoDian.TarjetaCredito or CodigoDian.TarjetaDebito).Sum(p => p.Monto);
        decimal transferencia = pagos.Where(p => p.CodigoDian is CodigoDian.Transferencia or CodigoDian.Consignacion or CodigoDian.DebitoInterbancario).Sum(p => p.Monto);

        var ventasDetalle = pagos
            .GroupBy(p => new { p.CodigoDian, p.Nombre })
            .Select(g => new { metodo = g.Key.Nombre, codigo_dian = g.Key.CodigoDian, monto = g.Sum(x => x.Monto) })
            .ToList();

        // EF/SQLite no puede sumar decimal (almacenado como TEXT) del lado servidor:
        // se materializan los montos y se suman en memoria.
        decimal ingresos = db.MovimientosCaja
            .Where(m => m.AperturaCajaId == aperturaId && m.Tipo == TipoMovimientoCaja.Ingreso)
            .Select(m => m.Monto).AsEnumerable().Sum();
        decimal egresos = db.MovimientosCaja
            .Where(m => m.AperturaCajaId == aperturaId && m.Tipo == TipoMovimientoCaja.Egreso)
            .Select(m => m.Monto).AsEnumerable().Sum();

        decimal montoEsperado = apertura.MontoInicial + efectivo + ingresos - egresos;
        decimal totalEnCajaEfectivo = montoEsperado;

        var consecutivos = facturas.OrderBy(f => f.Id).ToList();

        var cierre = new CierreCaja
        {
            AperturaCajaId = aperturaId,
            FechaCierre = DateTime.Now,
            MontoInicial = apertura.MontoInicial,
            TotalVentas = totalVentas,
            TotalEfectivo = efectivo,
            TotalTarjeta = tarjeta,
            TotalTransferencia = transferencia,
            TotalIngresos = ingresos,
            TotalEgresos = egresos,
            MontoFinal = montoContado,
            MontoEsperado = montoEsperado,
            Diferencia = montoContado.HasValue ? montoContado.Value - montoEsperado : null,
            CantidadFacturas = cantidad,
            Usuario = usuario,
            Notas = notas,
            TotalPropinas = totalPropinas,
            TotalEnCajaEfectivo = totalEnCajaEfectivo,
            ConsecutivoInicial = consecutivos.FirstOrDefault()?.NumeroFactura,
            ConsecutivoFinal = consecutivos.LastOrDefault()?.NumeroFactura,
            ArqueoDetalle = arqueoDetalleJson,
            VentasDetalle = JsonSerializer.Serialize(ventasDetalle)
        };

        db.CierresCaja.Add(cierre);
        apertura.Estado = EstadoCaja.Cerrada;
        db.SaveChanges();
        return cierre;
    }
}

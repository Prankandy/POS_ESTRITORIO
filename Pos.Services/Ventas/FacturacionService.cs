using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos.Services.Compras;
using Pos.Services.Inventario;

namespace Pos.Services.Ventas;

/// <summary>
/// Crea facturas replicando crearFactura del sistema de referencia en UNA sola transacción:
/// idempotencia, caja abierta, numeración, factura + detalles + descuento de stock explícito +
/// pagos (multipago). La explosión de recetas (BOM) y la facturación electrónica se añaden en
/// fases posteriores. El cálculo de impuestos lo provee <see cref="VentaCalculator"/>.
/// </summary>
public class FacturacionService
{
    private readonly IDbContextFactory<PosDbContext> _factory;
    private readonly NumeracionService _numeracion;
    private readonly InventarioService _inventario;
    private readonly RecetaService _recetas;
    private readonly CxcService _cxc;

    public FacturacionService(
        IDbContextFactory<PosDbContext> factory,
        NumeracionService numeracion,
        InventarioService inventario,
        RecetaService recetas,
        CxcService cxc)
    {
        _factory = factory;
        _numeracion = numeracion;
        _inventario = inventario;
        _recetas = recetas;
        _cxc = cxc;
    }

    private static decimal R2(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

    public FacturaResultado CrearFactura(CrearFacturaInput input, int? usuarioId = null, string? usuarioNombre = null)
    {
        using var db = _factory.CreateDbContext();
        using var tx = db.Database.BeginTransaction();
        try
        {
            // 1. Idempotencia: si ya existe una factura con esta clave, devolverla.
            if (input.IdempotencyKey is Guid key)
            {
                var existente = db.Facturas.FirstOrDefault(f => f.IdempotencyKey == key);
                if (existente != null)
                {
                    tx.Commit();
                    return new FacturaResultado
                    {
                        FacturaId = existente.Id,
                        NumeroFactura = existente.NumeroFactura,
                        Total = existente.Total,
                        TieneFacturaElectronica = existente.TieneFacturaElectronica,
                        YaExistia = true
                    };
                }
            }

            // 2. Caja abierta (obligatoria para vender).
            var apertura = db.AperturasCaja.FirstOrDefault(a => a.Estado == EstadoCaja.Abierta)
                ?? throw new InvalidOperationException("No hay una caja abierta. Abra la caja para registrar ventas.");

            // 3. Resolución electrónica (de la caja física, si existe).
            ResolucionElectronica? resolucion = null;
            if (apertura.CajaId is int cajaId)
            {
                var caja = db.Cajas.FirstOrDefault(c => c.Id == cajaId);
                if (caja?.ResolucionId is int rid)
                    resolucion = db.ResolucionesElectronicas.FirstOrDefault(r => r.Id == rid);
            }

            // 4. Configuración y módulos.
            var config = db.ConfiguracionSistema.First();
            bool inventarioHabilitado = config.ControlInventarioActivo &&
                db.ModulosSistema.Any(m => m.Codigo == "inventario" && m.Habilitado);

            // 5. Numeración (incrementa el consecutivo de la resolución dentro de la transacción).
            var num = _numeracion.GenerarNumero(db, resolucion);

            // 6. Cliente.
            string clienteNombre = input.ClienteNombre ?? "CONSUMIDOR FINAL";
            if (input.ClienteId is int cid)
            {
                var c = db.Clientes.FirstOrDefault(x => x.Id == cid);
                if (c != null) clienteNombre = c.Nombre;
            }

            // 7. Método de pago principal.
            var principal = input.MetodosPago.Count > 0
                ? input.MetodosPago.Aggregate((a, b) => a.Monto >= b.Monto ? a : b)
                : null;
            int? metodoPagoId = principal?.MetodoPagoId
                ?? db.MetodosPago.Where(m => m.CodigoDian == input.MetodoPago).Select(m => (int?)m.Id).FirstOrDefault();

            // 8. Factura (cabecera).
            var factura = new Factura
            {
                NumeroFactura = num.NumeroFactura,
                AperturaCajaId = apertura.Id,
                ResolucionId = num.ResolucionId,
                ClienteId = input.ClienteId,
                ClienteNombre = clienteNombre,
                Subtotal = R2(input.Subtotal),
                Impuesto = R2(input.Impuestos),
                Impoconsumo = R2(input.Impoconsumo),
                Descuento = R2(input.Descuento),
                PropinaMonto = R2(input.Propina),
                PropinaMetodo = input.PropinaMetodo,
                Total = R2(input.Total),
                Estado = EstadoFactura.Pagada,
                MetodoPago = input.MetodoPago,
                MetodoPagoId = metodoPagoId,
                DineroRecibido = input.DineroRecibido,
                Cambio = input.Cambio,
                TieneFacturaElectronica = num.TieneFacturaElectronica,
                MesaId = input.MesaId,
                IdempotencyKey = input.IdempotencyKey
            };
            db.Facturas.Add(factura);
            db.SaveChanges(); // materializa factura.Id

            // 9. Verificación de stock (si aplica).
            if (inventarioHabilitado && !config.PermitirVentasSinStock)
                _inventario.VerificarStock(db, input.Detalles);

            // 10. Detalles (total = subtotal + impuesto − descuento, como el sistema de referencia).
            foreach (var d in input.Detalles)
            {
                db.DetallesFactura.Add(new DetalleFactura
                {
                    FacturaId = factura.Id,
                    ProductoId = d.ProductoId,
                    VarianteId = d.VarianteId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = R2(d.PrecioUnitario),
                    Subtotal = R2(d.Subtotal),
                    Descuento = R2(d.Descuento),
                    Impuesto = R2(d.Impuesto),
                    TipoImpuesto = d.TipoImpuesto,
                    PorcentajeImpuesto = d.PorcentajeImpuesto,
                    Total = R2(d.Subtotal + d.Impuesto - d.Descuento),
                    Notas = d.Notas,
                    ParaLlevar = d.ParaLlevar
                });
            }

            // 11. Descuento de stock explícito (reemplaza el trigger de Postgres).
            if (inventarioHabilitado)
                _inventario.DescontarPorVenta(db, input.Detalles, factura.Id, factura.NumeroFactura, usuarioId);

            // 11b. Explosión de recetas (BOM): descuenta insumos de los productos con receta.
            bool recetasHabilitado = db.ModulosSistema.Any(m => m.Codigo == "recetas" && m.Habilitado);
            if (recetasHabilitado)
                _recetas.ExplotarBOM(db, input.Detalles, factura.Id, usuarioId);

            // 12. Pagos (multipago); si no se especifican, un único pago con el método principal.
            if (input.MetodosPago.Count > 0)
            {
                foreach (var p in input.MetodosPago)
                    db.FacturaMetodosPago.Add(new FacturaMetodoPago
                    {
                        FacturaId = factura.Id,
                        MetodoPagoId = p.MetodoPagoId,
                        Monto = R2(p.Monto)
                    });
            }
            else if (metodoPagoId is int mpid)
            {
                db.FacturaMetodosPago.Add(new FacturaMetodoPago
                {
                    FacturaId = factura.Id,
                    MetodoPagoId = mpid,
                    Monto = R2(input.Total)
                });
            }

            // 12b. Cuenta por cobrar si hay pago a crédito (código DIAN 2) y cliente asociado.
            decimal montoCxc = input.MetodosPago.Where(p => p.CodigoDian == CodigoDian.CuentaPorCobrar).Sum(p => p.Monto);
            if (montoCxc > 0 && factura.ClienteId != null)
                _cxc.CrearDesdeFactura(db, factura, montoCxc, 30, usuarioId);

            db.SaveChanges();
            tx.Commit();

            return new FacturaResultado
            {
                FacturaId = factura.Id,
                NumeroFactura = factura.NumeroFactura,
                Total = factura.Total,
                TieneFacturaElectronica = factura.TieneFacturaElectronica,
                Advertencia = num.Advertencia
            };
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}

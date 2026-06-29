using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos.Services.Caja;
using Pos.Services.Catalogo;
using Pos.Services.Compras;
using Pos.Services.FacturacionElectronica;
using Pos.Services.Mesas;
using Pos.Services.Ventas;

namespace Pos_Comidas_Rapidas.Infraestructura;

/// <summary>
/// Prueba headless end-to-end del flujo de venta: siembra productos demo, abre caja,
/// calcula impuestos, crea una factura (verificando factura+detalle+pagos+stock en una
/// transacción), prueba idempotencia y cierra la caja con su reporte.
/// </summary>
public static class SelfTest
{
    public static void Ejecutar(IServiceProvider sp)
    {
        var factory = sp.GetRequiredService<IDbContextFactory<PosDbContext>>();
        var caja = sp.GetRequiredService<CajaService>();
        var facturacion = sp.GetRequiredService<FacturacionService>();

        var (hamburguesa, gaseosa) = SembrarDemo(factory);

        // Abrir caja si no hay una abierta.
        var apertura = caja.AperturaActiva() ?? caja.AbrirCaja(100_000m, "admin");
        Log.Information("Caja activa id={Id} montoInicial={Monto}", apertura.Id, apertura.MontoInicial);

        // Construir carrito: 2 hamburguesas (INC 8%) + 1 gaseosa (IVA 19%).
        var items = new List<CartItemInput>
        {
            ItemDe(hamburguesa, 2),
            ItemDe(gaseosa, 1)
        };

        var venta = VentaCalculator.Calcular(items);
        Log.Information("Cálculo -> subtotalLineas={SL} baseGravable={BG} IVA={IVA} INC={INC} total={T}",
            venta.SubtotalLineas, venta.BaseGravableTotal, venta.TotalIva, venta.TotalImpoconsumo, venta.TotalConPropina);

        var pagos = new List<PagoInput>
        {
            new() { MetodoPagoId = 1, CodigoDian = CodigoDian.Efectivo, Monto = venta.TotalConPropina }
        };
        var input = VentaCalculator.AInput(venta, pagos, dineroRecibido: venta.TotalConPropina, cambio: 0);

        var resultado = facturacion.CrearFactura(input, usuarioId: 1, usuarioNombre: "admin");
        Log.Information("Factura creada -> id={Id} numero={Num} total={Total} ya_existia={Ya}",
            resultado.FacturaId, resultado.NumeroFactura, resultado.Total, resultado.YaExistia);

        // Idempotencia: reenviar el mismo input (misma clave) no debe duplicar.
        var resultado2 = facturacion.CrearFactura(input, usuarioId: 1, usuarioNombre: "admin");
        Log.Information("Reintento idempotente -> id={Id} ya_existia={Ya} (debe ser true)", resultado2.FacturaId, resultado2.YaExistia);

        VerificarFactura(factory, resultado.FacturaId, hamburguesa.Id, gaseosa.Id);

        // Verificación BOM: la receta de la hamburguesa (x2) descuenta insumos.
        using (var db = factory.CreateDbContext())
        {
            decimal carne = db.Insumos.First(i => i.Nombre == "Carne molida").StockActual;
            decimal pan = db.Insumos.First(i => i.Nombre == "Pan de hamburguesa").StockActual;
            decimal queso = db.Insumos.First(i => i.Nombre == "Queso").StockActual;
            int movs = db.MovimientosInsumos.Count(m => m.FacturaId == resultado.FacturaId);
            Log.Information("VERIFICACION BOM -> carne={C} (debe 49700) pan={P} (debe 198) queso={Q} (debe 9940) movsInsumo={M} (debe 5)",
                carne, pan, queso, movs);
        }

        // Previsualización del tiquete (texto plano).
        var impresion = sp.GetRequiredService<Pos.Services.Impresion.ImpresionService>();
        var ticket = impresion.RenderizarTexto(resultado.FacturaId, anchoPapel: 80);
        Log.Information("TIQUETE (80mm):\n{Ticket}", ticket);

        // PDF de la factura (QuestPDF).
        var pdfSvc = sp.GetRequiredService<Pos.Services.Pdf.PdfService>();
        var pdf = pdfSvc.Factura(resultado.FacturaId);
        Log.Information("PDF FACTURA -> {N} bytes, header={H} (debe %PDF)", pdf.Length, System.Text.Encoding.ASCII.GetString(pdf, 0, 5));
        try { var cap = Path.Combine(Path.GetTempPath(), "pos_capturas"); Directory.CreateDirectory(cap); File.WriteAllBytes(Path.Combine(cap, "factura.pdf"), pdf); File.WriteAllBytes(Path.Combine(cap, "reporte.pdf"), pdfSvc.Reporte(DateTime.Today, DateTime.Today.AddDays(1), "Hoy")); } catch { }

        // Flujo de mesa: comanda -> facturar mesa (pago con tarjeta, no afecta arqueo de efectivo).
        ProbarMesaComanda(sp, factory, facturacion, hamburguesa, gaseosa);

        // Flujo CxC: venta a crédito (código DIAN 2) -> cuenta por cobrar -> abono.
        ProbarCxc(sp, factory, facturacion, gaseosa);

        // Cerrar caja con arqueo (efectivo contado = esperado).
        var esperadoEfectivo = apertura.MontoInicial + venta.TotalConPropina;
        var cierre = caja.CerrarCaja(apertura.Id, "admin", montoContado: esperadoEfectivo);
        Log.Information("Cierre -> ventas={V} efectivo={E} esperado={Esp} diferencia={Dif} facturas={N}",
            cierre.TotalVentas, cierre.TotalEfectivo, cierre.MontoEsperado, cierre.Diferencia, cierre.CantidadFacturas);
        Log.Information("TIQUETE CIERRE:\n{T}", Pos.Services.Impresion.CierreFormatter.ATexto(impresion.CargarCierre(cierre.Id), 48));

        Log.Information("SelfTest COMPLETADO.");
    }

    private static void ProbarMesaComanda(IServiceProvider sp, IDbContextFactory<PosDbContext> factory, FacturacionService facturacion, Producto ham, Producto gas)
    {
        var comandas = sp.GetRequiredService<ComandasService>();
        var mesasSvc = sp.GetRequiredService<MesasService>();
        var salones = sp.GetRequiredService<SalonesService>();
        var catalogo = sp.GetRequiredService<CatalogoService>();

        var salon = salones.Activos().First();
        var mesa = mesasSvc.PorSalon(salon.Id).First();

        var items = new List<ItemComandaInput>
        {
            new(ham.Id, null, 1, ham.Precio, null),
            new(gas.Id, null, 2, gas.Precio, "sin hielo")
        };
        var comanda = comandas.CrearComanda(mesa.Id, "Mesa de prueba", items, "admin");
        using (var db = factory.CreateDbContext())
            Log.Information("Comanda -> {Num} mesa.estado={E} (debe ocupada) items={N} totalMesa={T}",
                comanda.NumeroComanda, db.Mesas.First(m => m.Id == mesa.Id).Estado, comanda.Detalles.Count, comandas.TotalMesa(mesa.Id));

        var impresion = sp.GetRequiredService<Pos.Services.Impresion.ImpresionService>();
        Log.Information("TIQUETE COMANDA:\n{T}", Pos.Services.Impresion.ComandaFormatter.ATexto(impresion.CargarComanda(comanda.Id), 48));

        // Fase 4: verificación del DV (módulo 11) con vectores deterministas.
        Log.Information("FACTUS DV -> dv('1')={A} (esp 8) · dv('12')={B} (esp 9) · dv('0')={Z} (esp 0) · dv('900373115')={C}",
            FactusHelpers.CalcularDV("1"), FactusHelpers.CalcularDV("12"), FactusHelpers.CalcularDV("0"), FactusHelpers.CalcularDV("900373115"));

        // Facturar la mesa con sus comandas.
        var detalles = comandas.DetallesActivosPorMesa(mesa.Id);
        var prods = catalogo.PorIds(detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value)).ToDictionary(p => p.Id);
        var cart = detalles.Where(d => d.ProductoId != null && prods.ContainsKey(d.ProductoId!.Value))
            .Select(d => CarritoMapper.DesdeProducto(prods[d.ProductoId!.Value], d.Cantidad, d.PrecioUnitario)).ToList();
        var venta = VentaCalculator.Calcular(cart);
        var pagos = new List<PagoInput> { new() { MetodoPagoId = 3, CodigoDian = CodigoDian.TarjetaDebito, Monto = venta.TotalConPropina } };
        var input = VentaCalculator.AInput(venta, pagos, mesaId: mesa.Id);
        var res = facturacion.CrearFactura(input, 1, "admin");
        comandas.FacturarMesa(mesa.Id, res.FacturaId);

        using (var db = factory.CreateDbContext())
        {
            var f = db.Facturas.First(x => x.Id == res.FacturaId);
            Log.Information("VERIFICACIÓN MESA -> factura={Num} factura.mesa_id={MId} (debe {MesaId}) mesa.estado={EM} (debe facturada) comanda.estado={EC} (debe facturada) total={T}",
                res.NumeroFactura, f.MesaId, mesa.Id, db.Mesas.First(m => m.Id == mesa.Id).Estado, db.Comandas.First(c => c.Id == comanda.Id).Estado, res.Total);
        }
    }

    private static void ProbarCxc(IServiceProvider sp, IDbContextFactory<PosDbContext> factory, FacturacionService facturacion, Producto gas)
    {
        var cxcSvc = sp.GetRequiredService<CxcService>();
        int clienteId;
        using (var db = factory.CreateDbContext())
        {
            var cli = db.Clientes.FirstOrDefault(c => c.NumeroDocumento == "900111222");
            if (cli == null)
            {
                cli = new Cliente { TipoDocumento = "NIT", NumeroDocumento = "900111222", Nombre = "Cliente Crédito SAS", TipoPersonaId = 2 };
                db.Clientes.Add(cli); db.SaveChanges();
            }
            clienteId = cli.Id;
        }

        // Venta a crédito: 1 gaseosa, pago con método CxC (código DIAN 2).
        var venta = VentaCalculator.Calcular(new List<CartItemInput> { ItemDe(gas, 1) });
        var pagos = new List<PagoInput> { new() { MetodoPagoId = 9, CodigoDian = CodigoDian.CuentaPorCobrar, Monto = venta.TotalConPropina } };
        var input = VentaCalculator.AInput(venta, pagos, clienteId: clienteId);
        var res = facturacion.CrearFactura(input, 1, "admin");

        using (var db = factory.CreateDbContext())
        {
            var cxc = db.CuentasPorCobrar.First(c => c.FacturaId == res.FacturaId);
            Log.Information("CxC creada -> id={Id} saldo={S} (debe {T}) estado={E}", cxc.Id, cxc.SaldoPendiente, res.Total, cxc.Estado);
            cxcSvc.Abonar(cxc.Id, Math.Round(cxc.SaldoPendiente / 2, 0), 1, 1);
            var cxc2 = db.CuentasPorCobrar.AsNoTracking().First(c => c.Id == cxc.Id);
            Log.Information("CxC tras abono -> saldo={S} estado={E} (debe parcial)", cxc2.SaldoPendiente, cxc2.Estado);
        }
    }

    private static CartItemInput ItemDe(Producto p, int cantidad) => new()
    {
        Tipo = "producto",
        Id = p.Id,
        Nombre = p.Nombre,
        Sku = p.Sku,
        Precio = p.Precio,
        Cantidad = cantidad,
        Stock = p.StockActual,
        Gravado = p.Gravado,
        TipoImpuesto = p.TipoImpuesto,
        PorcentajeIva = p.PorcentajeIva,
        Excluido = p.Excluido,
        Exento = p.Exento,
        ImpuestoDual = p.ImpuestoDual,
        PlGravado = p.PlGravado,
        PlTipoImpuesto = p.PlTipoImpuesto,
        PlPorcentajeIva = p.PlPorcentajeIva,
        PlExcluido = p.PlExcluido,
        PlExento = p.PlExento
    };

    private static (Producto hamburguesa, Producto gaseosa) SembrarDemo(IDbContextFactory<PosDbContext> factory)
    {
        using var db = factory.CreateDbContext();
        Pos.Data.Seed.SeedData.SeedCatalogoDemo(db); // asegura el catálogo demo
        var hamburguesa = db.Productos.First(p => p.Sku == "DEMO-HAM");
        var gaseosa = db.Productos.First(p => p.Sku == "DEMO-GAS");
        return (hamburguesa, gaseosa);
    }

    private static void VerificarFactura(IDbContextFactory<PosDbContext> factory, int facturaId, int hamburguesaId, int gaseosaId)
    {
        using var db = factory.CreateDbContext();
        var f = db.Facturas.First(x => x.Id == facturaId);
        int detalles = db.DetallesFactura.Count(d => d.FacturaId == facturaId);
        int pagos = db.FacturaMetodosPago.Count(p => p.FacturaId == facturaId);
        int movs = db.MovimientosInventario.Count(m => m.FacturaId == facturaId);
        int stockHam = db.Productos.First(p => p.Id == hamburguesaId).StockActual;
        int stockGas = db.Productos.First(p => p.Id == gaseosaId).StockActual;

        Log.Information("VERIFICACIÓN -> detalles={D} pagos={P} movimientos={M} stockHamburguesa={SH} stockGaseosa={SG}",
            detalles, pagos, movs, stockHam, stockGas);
        Log.Information("VERIFICACIÓN -> factura.subtotal={S} impuesto={I} impoconsumo={INC} descuento={Dx} total={T} estado={E} FE={FE}",
            f.Subtotal, f.Impuesto, f.Impoconsumo, f.Descuento, f.Total, f.Estado, f.TieneFacturaElectronica);
    }
}

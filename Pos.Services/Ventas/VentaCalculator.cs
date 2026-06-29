using Pos.Domain.Enums;

namespace Pos.Services.Ventas;

/// <summary>
/// Calcula totales e impuestos de una venta replicando exactamente la lógica del POS web
/// (calculoImpuestos + construcción de detalles de POSRetail.jsx). Los precios INCLUYEN impuesto:
/// base = precioFinal / (1 + %/100); impuesto = precioFinal - base. El descuento global se
/// distribuye proporcionalmente y se ignora si hay descuentos unitarios.
/// </summary>
public static class VentaCalculator
{
    private static decimal R2(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

    public static VentaCalculada Calcular(
        IReadOnlyList<CartItemInput> items,
        decimal descuentoGlobalPct = 0,
        bool modoParaLlevar = false,
        decimal? propinaPorcentaje = null,
        decimal? propinaFija = null)
    {
        var r = new VentaCalculada();

        decimal subtotal = items.Sum(i => i.Precio * i.Cantidad);
        r.SubtotalLineas = subtotal;

        bool hayDescuentosUnitarios = items.Any(i => i.DescuentoUnitario > 0);
        decimal descuentoUnitarioTotal = items.Sum(i => (i.Precio * i.Cantidad) * (i.DescuentoUnitario / 100m));
        decimal descuentoGlobalAplicado = hayDescuentosUnitarios ? 0m : subtotal * (descuentoGlobalPct / 100m);
        r.DescuentoTotal = descuentoUnitarioTotal + descuentoGlobalAplicado;

        foreach (var item in items)
        {
            decimal totalItem = item.Precio * item.Cantidad;
            decimal descUnitItem = totalItem * (item.DescuentoUnitario / 100m);
            decimal totalTrasDscUnit = totalItem - descUnitItem;

            decimal proporcion = subtotal > 0 ? totalTrasDscUnit / subtotal : 0m;
            decimal descGlobalItem = descuentoGlobalAplicado * proporcion;
            decimal descuentoTotalItem = descUnitItem + descGlobalItem;
            decimal precioFinal = totalItem - descuentoTotalItem;

            // Identidad fiscal (mesa vs para llevar)
            bool usePL = modoParaLlevar && item.ImpuestoDual;
            bool gravado = usePL ? item.PlGravado : item.Gravado;
            string? tipo = usePL ? item.PlTipoImpuesto : item.TipoImpuesto;
            decimal pctIva = usePL ? item.PlPorcentajeIva : item.PorcentajeIva;
            bool excluido = usePL ? item.PlExcluido : item.Excluido;
            bool exento = usePL ? item.PlExento : item.Exento;

            decimal baseGravableItem = precioFinal;
            decimal impuestoItem = 0m;
            string? tipoImpuestoItem = null;
            decimal porcentajeItem = 0m;

            if (excluido || exento || !gravado)
            {
                r.BaseExcluida += precioFinal;
            }
            else if (tipo == TipoImpuesto.Iva)
            {
                decimal porcentaje = pctIva > 0 ? pctIva : 19m;
                decimal divisor = 1m + (porcentaje / 100m);
                baseGravableItem = precioFinal / divisor;
                impuestoItem = precioFinal - baseGravableItem;
                tipoImpuestoItem = TipoImpuesto.Iva;
                porcentajeItem = porcentaje;
                r.TotalIva += impuestoItem;
                r.BaseIva += baseGravableItem;
            }
            else if (tipo == TipoImpuesto.Impoconsumo)
            {
                baseGravableItem = precioFinal / 1.08m;
                impuestoItem = precioFinal - baseGravableItem;
                tipoImpuestoItem = TipoImpuesto.Impoconsumo;
                porcentajeItem = 8m;
                r.TotalImpoconsumo += impuestoItem;
                r.BaseImpoconsumo += baseGravableItem;
            }
            else
            {
                // Gravado sin tipo reconocido: tratar el precio como base.
                r.BaseExcluida += precioFinal;
            }

            r.Detalles.Add(new DetalleInput
            {
                ProductoId = item.Tipo == "variante" ? item.ProductoId ?? item.Id : item.Id,
                VarianteId = item.Tipo == "variante" ? item.Id : null,
                Cantidad = item.Cantidad,
                PrecioUnitario = R2(item.Precio),
                Subtotal = R2(baseGravableItem),
                Descuento = R2(descuentoTotalItem),
                Impuesto = R2(impuestoItem),
                TipoImpuesto = tipoImpuestoItem,
                PorcentajeImpuesto = porcentajeItem,
                ParaLlevar = modoParaLlevar,
                Notas = string.IsNullOrEmpty(item.Sku) ? null : $"SKU: {item.Sku}"
            });
        }

        r.Total = subtotal - r.DescuentoTotal;
        r.BaseGravableTotal = r.BaseIva + r.BaseImpoconsumo + r.BaseExcluida;

        decimal propinaMaxima = r.BaseGravableTotal * 0.95m;
        decimal propinaBruta = propinaFija ?? r.BaseGravableTotal * ((propinaPorcentaje ?? 0m) / 100m);
        r.PropinaMonto = Math.Min(propinaBruta, propinaMaxima);
        r.TotalConPropina = r.Total + r.PropinaMonto;

        return r;
    }

    /// <summary>Construye el input de creación de factura a partir de una venta calculada.</summary>
    public static CrearFacturaInput AInput(
        VentaCalculada v,
        List<PagoInput> pagos,
        int? clienteId = null,
        string? clienteNombre = null,
        int? mesaId = null,
        decimal? dineroRecibido = null,
        decimal? cambio = null)
    {
        var principal = pagos.Count > 0 ? pagos.Aggregate((a, b) => a.Monto >= b.Monto ? a : b) : null;
        return new CrearFacturaInput
        {
            ClienteId = clienteId,
            ClienteNombre = clienteNombre,
            Subtotal = R2(v.BaseGravableTotal),
            Impuestos = R2(v.TotalIva),
            Impoconsumo = R2(v.TotalImpoconsumo),
            Descuento = R2(v.DescuentoTotal),
            Propina = R2(v.PropinaMonto),
            PropinaMetodo = principal?.CodigoDian ?? CodigoDian.Efectivo,
            Total = R2(v.TotalConPropina),
            MetodoPago = principal?.CodigoDian ?? CodigoDian.Efectivo,
            MetodosPago = pagos,
            Detalles = v.Detalles,
            MesaId = mesaId,
            DineroRecibido = dineroRecibido,
            Cambio = cambio,
            IdempotencyKey = Guid.NewGuid()
        };
    }
}

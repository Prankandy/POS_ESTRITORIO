using Pos.Domain.Entities;

namespace Pos.Services.Ventas;

/// <summary>Construye ítems de carrito a partir de productos (reutilizado por POS y mesas).</summary>
public static class CarritoMapper
{
    public static CartItemInput DesdeProducto(Producto p, int cantidad = 1, decimal? precio = null) => new()
    {
        Tipo = "producto", Id = p.Id, Nombre = p.Nombre, Sku = p.Sku, Precio = precio ?? p.Precio, Cantidad = cantidad,
        Stock = p.StockActual, Gravado = p.Gravado, TipoImpuesto = p.TipoImpuesto, PorcentajeIva = p.PorcentajeIva,
        Excluido = p.Excluido, Exento = p.Exento, ImpuestoDual = p.ImpuestoDual, PlGravado = p.PlGravado,
        PlTipoImpuesto = p.PlTipoImpuesto, PlPorcentajeIva = p.PlPorcentajeIva, PlExcluido = p.PlExcluido, PlExento = p.PlExento
    };
}

/// <summary>Ítem del carrito (entrada para el cálculo de la venta). Espeja el cart del POS web.</summary>
public class CartItemInput
{
    public string Tipo { get; set; } = "producto"; // "producto" | "variante"
    public int Id { get; set; }                     // id del producto o de la variante
    public int? ProductoId { get; set; }            // id del producto si Tipo == variante
    public string Nombre { get; set; } = "";
    public string? Sku { get; set; }
    public decimal Precio { get; set; }             // precio IVA incluido
    public int Cantidad { get; set; }
    public int Stock { get; set; }
    public decimal DescuentoUnitario { get; set; }  // porcentaje

    // Identidad fiscal (consumo en el local)
    public bool Gravado { get; set; }
    public string? TipoImpuesto { get; set; }       // "IVA" | "IMPOCONSUMO" | null
    public decimal PorcentajeIva { get; set; }
    public bool Excluido { get; set; }
    public bool Exento { get; set; }

    // Identidad fiscal dual (para llevar)
    public bool ImpuestoDual { get; set; }
    public bool PlGravado { get; set; }
    public string? PlTipoImpuesto { get; set; }
    public decimal PlPorcentajeIva { get; set; }
    public bool PlExcluido { get; set; }
    public bool PlExento { get; set; }
}

/// <summary>Línea de detalle ya calculada (lo que se persiste en detalle_factura).</summary>
public class DetalleInput
{
    public int? ProductoId { get; set; }
    public int? VarianteId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }       // base gravable (tras descuentos)
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public string? TipoImpuesto { get; set; }
    public decimal PorcentajeImpuesto { get; set; }
    public bool ParaLlevar { get; set; }
    public string? Notas { get; set; }
}

/// <summary>Un pago dentro de una factura (multipago).</summary>
public class PagoInput
{
    public int MetodoPagoId { get; set; }
    public decimal Monto { get; set; }
    public string? CodigoDian { get; set; }
}

/// <summary>Entrada para crear una factura (espeja el input de crearFactura del web).</summary>
public class CrearFacturaInput
{
    public int? ClienteId { get; set; }
    public string? ClienteNombre { get; set; }
    public decimal Subtotal { get; set; }       // base gravable total
    public decimal Impuestos { get; set; }      // IVA total
    public decimal Impoconsumo { get; set; }
    public decimal Descuento { get; set; }
    public decimal Propina { get; set; }
    public string PropinaMetodo { get; set; } = "10";
    public decimal Total { get; set; }          // total con propina
    public string MetodoPago { get; set; } = "10"; // codigo_dian principal
    public List<PagoInput> MetodosPago { get; set; } = new();
    public List<DetalleInput> Detalles { get; set; } = new();
    public int? MesaId { get; set; }
    public decimal? DineroRecibido { get; set; }
    public decimal? Cambio { get; set; }
    public Guid? IdempotencyKey { get; set; }
}

/// <summary>Resultado del cálculo de una venta (totales + detalles listos para facturar).</summary>
public class VentaCalculada
{
    public decimal SubtotalLineas { get; set; }   // Σ precio*cantidad (IVA incluido)
    public decimal DescuentoTotal { get; set; }
    public decimal TotalIva { get; set; }
    public decimal BaseIva { get; set; }
    public decimal TotalImpoconsumo { get; set; }
    public decimal BaseImpoconsumo { get; set; }
    public decimal BaseExcluida { get; set; }
    public decimal TotalImpuestos => TotalIva + TotalImpoconsumo;
    public decimal Total { get; set; }            // subtotalLineas - descuentoTotal
    public decimal BaseGravableTotal { get; set; }
    public decimal PropinaMonto { get; set; }
    public decimal TotalConPropina { get; set; }
    public List<DetalleInput> Detalles { get; set; } = new();
}

/// <summary>Resultado de crear una factura.</summary>
public class FacturaResultado
{
    public int FacturaId { get; set; }
    public string NumeroFactura { get; set; } = "";
    public decimal Total { get; set; }
    public bool TieneFacturaElectronica { get; set; }
    public bool YaExistia { get; set; }           // idempotencia: ya estaba creada
    public string? Advertencia { get; set; }
}

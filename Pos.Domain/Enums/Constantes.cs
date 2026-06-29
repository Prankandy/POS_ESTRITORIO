namespace Pos.Domain.Enums;

// El sistema de referencia guarda estos valores como texto. Se mantienen como
// constantes string (no enums) para fidelidad total con la lógica portada.

public static class EstadoCaja
{
    public const string Abierta = "abierta";
    public const string Cerrada = "cerrada";
}

public static class EstadoFactura
{
    public const string Pendiente = "pendiente";
    public const string Pagada = "pagada";
    public const string Anulada = "anulada";
}

public static class TipoMovimientoCaja
{
    public const string Ingreso = "ingreso";
    public const string Egreso = "egreso";
}

public static class TipoMovimientoInventario
{
    public const string Venta = "venta";
    public const string Entrada = "entrada";
    public const string Salida = "salida";
    public const string Ajuste = "ajuste";
    public const string Devolucion = "devolucion";
}

public static class TipoImpuesto
{
    public const string Iva = "IVA";
    public const string Impoconsumo = "IMPOCONSUMO";
}

public static class EstadoMesa
{
    public const string Disponible = "disponible";
    public const string EnUso = "en_uso";
    public const string Ocupada = "ocupada";
    public const string Facturada = "facturada";
}

public static class FormaMesa
{
    public const string Rectangular = "rectangular";
    public const string Redonda = "redonda";
    public const string Cuadrada = "cuadrada";
}

public static class ModoVisualizacion
{
    public const string Generico = "generico";
    public const string Diseno = "diseno";
}

public static class EstadoComanda
{
    public const string Pendiente = "pendiente";
    public const string EnPreparacion = "en_preparacion";
    public const string Completada = "completada";
    public const string Facturada = "facturada";
    public const string Cancelada = "cancelada";
}

public static class EstadoDetalleComanda
{
    public const string Pendiente = "pendiente";
    public const string Preparando = "preparando";
    public const string Listo = "listo";
    public const string Entregado = "entregado";
    public const string Anulado = "anulado";
}

/// <summary>Códigos DIAN de medios de pago (catálogo 1.5 / metodos_pago.codigo_dian).</summary>
public static class CodigoDian
{
    public const string Efectivo = "10";
    public const string TarjetaCredito = "48";
    public const string TarjetaDebito = "49";
    public const string Transferencia = "45";
    public const string Consignacion = "42";
    public const string DebitoInterbancario = "46";
    public const string Cheque = "20";
    public const string NoDefinido = "1";
    public const string CuentaPorCobrar = "2";
}

public static class RolCodigo
{
    public const string Admin = "admin";
    public const string Cajero = "cajero";
    public const string Vendedor = "vendedor";
    public const string Mesero = "mesero";
}

public static class TipoPermisoUsuario
{
    public const string Conceder = "conceder";
    public const string Denegar = "denegar";
}

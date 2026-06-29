using System.Globalization;
using System.Text;

namespace Pos.Services.Impresion;

/// <summary>Datos necesarios para formatear el tiquete de una factura.</summary>
public class ReciboData
{
    public string NegocioNombre { get; set; } = "";
    public string? Nit { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string NumeroFactura { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string ClienteNombre { get; set; } = "CONSUMIDOR FINAL";
    public string? ClienteDocumento { get; set; }
    public List<ReciboItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }   // base gravable
    public decimal Iva { get; set; }
    public decimal Impoconsumo { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public decimal Propina { get; set; }
    public string MetodoPago { get; set; } = "";
    public decimal? DineroRecibido { get; set; }
    public decimal? Cambio { get; set; }
}

public record ReciboItem(int Cantidad, string Nombre, decimal PrecioUnitario, decimal Total);

/// <summary>Una línea del recibo con sus atributos de presentación.</summary>
public record ReciboLinea(string Texto, bool Centrado = false, bool Negrita = false, bool Doble = false);

/// <summary>
/// Construye el contenido del tiquete (independiente del transporte). Luego se renderiza a
/// bytes ESC/POS o a texto plano. Espeja formatearFactura del sistema de referencia (simplificado;
/// el QR/CUFE de factura electrónica se añade en la fase de DIAN).
/// </summary>
public static class ReciboFormatter
{
    private static readonly NumberFormatInfo MonedaCol = new() { NumberGroupSeparator = ".", NumberDecimalDigits = 0 };

    public static string Moneda(decimal v) => "$" + Math.Round(v, 0, MidpointRounding.AwayFromZero).ToString("#,##0", MonedaCol);

    public static List<ReciboLinea> Construir(ReciboData d, int ancho)
    {
        var l = new List<ReciboLinea>();

        l.Add(new ReciboLinea(d.NegocioNombre, Centrado: true, Negrita: true, Doble: true));
        if (!string.IsNullOrWhiteSpace(d.Nit)) l.Add(new ReciboLinea($"NIT: {d.Nit}", Centrado: true));
        if (!string.IsNullOrWhiteSpace(d.Direccion)) l.Add(new ReciboLinea(d.Direccion!, Centrado: true));
        if (!string.IsNullOrWhiteSpace(d.Telefono)) l.Add(new ReciboLinea($"Tel: {d.Telefono}", Centrado: true));
        l.Add(Sep(ancho));

        l.Add(new ReciboLinea($"FACTURA DE VENTA No. {d.NumeroFactura}", Negrita: true));
        l.Add(new ReciboLinea($"Fecha: {d.Fecha:dd/MM/yyyy HH:mm}"));
        l.Add(new ReciboLinea($"Cliente: {d.ClienteNombre}"));
        if (!string.IsNullOrWhiteSpace(d.ClienteDocumento)) l.Add(new ReciboLinea($"Doc: {d.ClienteDocumento}"));
        l.Add(Sep(ancho));

        // Encabezado de items
        l.Add(new ReciboLinea(DosCol("CANT DESCRIPCION", "VALOR", ancho)));
        l.Add(Sep(ancho));
        foreach (var it in d.Items)
        {
            // Línea 1: "n x Nombre"  (puede truncarse al ancho)
            string nombre = $"{it.Cantidad} x {it.Nombre}";
            if (nombre.Length > ancho) nombre = nombre.Substring(0, ancho);
            l.Add(new ReciboLinea(nombre));
            // Línea 2: precio unitario a la izquierda, total a la derecha
            l.Add(new ReciboLinea(DosCol($"   {Moneda(it.PrecioUnitario)} c/u", Moneda(it.Total), ancho)));
        }
        l.Add(Sep(ancho));

        // Totales
        if (d.Descuento > 0) l.Add(new ReciboLinea(DosCol("Descuento", "-" + Moneda(d.Descuento), ancho)));
        l.Add(new ReciboLinea(DosCol("Base gravable", Moneda(d.Subtotal), ancho)));
        if (d.Iva > 0) l.Add(new ReciboLinea(DosCol("IVA", Moneda(d.Iva), ancho)));
        if (d.Impoconsumo > 0) l.Add(new ReciboLinea(DosCol("Impoconsumo (8%)", Moneda(d.Impoconsumo), ancho)));
        l.Add(new ReciboLinea(DosCol("TOTAL", Moneda(d.Total), ancho), Negrita: true, Doble: false));
        if (d.Propina > 0) l.Add(new ReciboLinea(DosCol("Propina", Moneda(d.Propina), ancho)));
        l.Add(Sep(ancho));

        l.Add(new ReciboLinea($"Forma de pago: {d.MetodoPago}"));
        if (d.DineroRecibido is decimal rec) l.Add(new ReciboLinea(DosCol("Recibido", Moneda(rec), ancho)));
        if (d.Cambio is decimal cam && cam > 0) l.Add(new ReciboLinea(DosCol("Cambio", Moneda(cam), ancho)));
        l.Add(Sep(ancho));

        if (d.Propina > 0)
            l.Add(new ReciboLinea("La propina es voluntaria (10% sugerido segun DIAN).", Centrado: true));
        l.Add(new ReciboLinea("¡Gracias por su compra!", Centrado: true, Negrita: true));

        return l;
    }

    private static ReciboLinea Sep(int ancho) => new(new string('-', ancho));

    public static string Centrar(string s, int ancho)
    {
        if (s.Length >= ancho) return s.Length > ancho ? s.Substring(0, ancho) : s;
        int pad = (ancho - s.Length) / 2;
        return new string(' ', pad) + s;
    }

    /// <summary>Izquierda + derecha justificadas al ancho (la izquierda se trunca si es necesario).</summary>
    public static string DosCol(string izq, string der, int ancho)
    {
        int espacio = ancho - der.Length;
        if (espacio < 1) return (izq + " " + der).PadRight(ancho).Substring(0, ancho);
        if (izq.Length > espacio - 1) izq = izq.Substring(0, espacio - 1);
        return izq.PadRight(espacio) + der;
    }

    /// <summary>Renderiza las líneas a un buffer ESC/POS listo para imprimir.</summary>
    public static byte[] AEscPos(IEnumerable<ReciboLinea> lineas, int avanceFinal = 4, bool cortar = true)
    {
        var e = new EscPos().Inicializar();
        foreach (var ln in lineas)
        {
            if (ln.Centrado) e.AlinearCentro(); else e.AlinearIzquierda();
            if (ln.Negrita) e.Negrita(true);
            if (ln.Doble) e.Tamano(true, true);
            e.Linea(ln.Texto);
            if (ln.Doble) e.TamanoNormal();
            if (ln.Negrita) e.Negrita(false);
        }
        e.AlinearIzquierda().Avanzar(avanceFinal);
        if (cortar) e.Cortar();
        return e.AByteArray();
    }

    /// <summary>Renderiza las líneas a texto plano (previsualización sin impresora).</summary>
    public static string ATexto(IEnumerable<ReciboLinea> lineas, int ancho)
    {
        var sb = new StringBuilder();
        foreach (var ln in lineas)
            sb.AppendLine(ln.Centrado ? Centrar(ln.Texto, ancho) : ln.Texto);
        return sb.ToString();
    }
}

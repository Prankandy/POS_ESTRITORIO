using System.Text;

namespace Pos.Services.Impresion;

public class CierreData
{
    public string Negocio { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string? Usuario { get; set; }
    public decimal MontoInicial { get; set; }
    public decimal TotalVentas { get; set; }
    public decimal Efectivo { get; set; }
    public decimal Tarjeta { get; set; }
    public decimal Transferencia { get; set; }
    public decimal Ingresos { get; set; }
    public decimal Egresos { get; set; }
    public decimal Esperado { get; set; }
    public decimal? Contado { get; set; }
    public decimal? Diferencia { get; set; }
    public decimal Propinas { get; set; }
    public int CantidadFacturas { get; set; }
    public string? ConsecutivoInicial { get; set; }
    public string? ConsecutivoFinal { get; set; }
}

/// <summary>Tiquete de cierre de caja (arqueo). Espeja formatearCierreCaja del sistema de referencia.</summary>
public static class CierreFormatter
{
    public static byte[] AEscPos(CierreData d, int ancho)
    {
        var e = new EscPos().Inicializar();
        e.AlinearCentro().Negrita(true).Tamano(true, true).Linea("CIERRE DE CAJA").TamanoNormal().Negrita(false);
        e.Linea(d.Negocio);
        e.AlinearIzquierda().Linea(new string('-', ancho));
        e.Linea($"Fecha: {d.Fecha:dd/MM/yyyy HH:mm}");
        if (!string.IsNullOrWhiteSpace(d.Usuario)) e.Linea($"Cajero: {d.Usuario}");
        e.Linea($"Facturas: {d.CantidadFacturas}");
        if (!string.IsNullOrWhiteSpace(d.ConsecutivoInicial)) e.Linea($"Consec: {d.ConsecutivoInicial} - {d.ConsecutivoFinal}");
        e.Linea(new string('-', ancho));
        e.Linea(ReciboFormatter.DosCol("Base inicial", ReciboFormatter.Moneda(d.MontoInicial), ancho));
        e.Linea(ReciboFormatter.DosCol("Ventas", ReciboFormatter.Moneda(d.TotalVentas), ancho));
        e.Linea(new string('-', ancho));
        e.Linea(ReciboFormatter.DosCol("Efectivo", ReciboFormatter.Moneda(d.Efectivo), ancho));
        e.Linea(ReciboFormatter.DosCol("Tarjeta", ReciboFormatter.Moneda(d.Tarjeta), ancho));
        e.Linea(ReciboFormatter.DosCol("Transferencia", ReciboFormatter.Moneda(d.Transferencia), ancho));
        if (d.Propinas > 0) e.Linea(ReciboFormatter.DosCol("Propinas", ReciboFormatter.Moneda(d.Propinas), ancho));
        if (d.Ingresos > 0) e.Linea(ReciboFormatter.DosCol("Ingresos", ReciboFormatter.Moneda(d.Ingresos), ancho));
        if (d.Egresos > 0) e.Linea(ReciboFormatter.DosCol("Egresos", "-" + ReciboFormatter.Moneda(d.Egresos), ancho));
        e.Linea(new string('-', ancho));
        e.Negrita(true);
        e.Linea(ReciboFormatter.DosCol("Esperado efectivo", ReciboFormatter.Moneda(d.Esperado), ancho));
        if (d.Contado is decimal c)
        {
            e.Linea(ReciboFormatter.DosCol("Contado", ReciboFormatter.Moneda(c), ancho));
            e.Linea(ReciboFormatter.DosCol("Diferencia", ReciboFormatter.Moneda(d.Diferencia ?? 0), ancho));
        }
        e.Negrita(false);
        e.AlinearCentro().Avanzar(2).Linea("___________________").Linea("Firma cajero");
        e.AlinearIzquierda().Avanzar(4).Cortar();
        return e.AByteArray();
    }

    public static string ATexto(CierreData d, int ancho)
    {
        var sb = new StringBuilder();
        sb.AppendLine(ReciboFormatter.Centrar("CIERRE DE CAJA", ancho));
        sb.AppendLine(ReciboFormatter.Centrar(d.Negocio, ancho));
        sb.AppendLine(new string('-', ancho));
        sb.AppendLine($"Fecha: {d.Fecha:dd/MM/yyyy HH:mm}   Cajero: {d.Usuario}");
        sb.AppendLine($"Facturas: {d.CantidadFacturas}");
        sb.AppendLine(new string('-', ancho));
        sb.AppendLine(ReciboFormatter.DosCol("Base inicial", ReciboFormatter.Moneda(d.MontoInicial), ancho));
        sb.AppendLine(ReciboFormatter.DosCol("Ventas", ReciboFormatter.Moneda(d.TotalVentas), ancho));
        sb.AppendLine(ReciboFormatter.DosCol("Efectivo", ReciboFormatter.Moneda(d.Efectivo), ancho));
        sb.AppendLine(ReciboFormatter.DosCol("Tarjeta", ReciboFormatter.Moneda(d.Tarjeta), ancho));
        sb.AppendLine(ReciboFormatter.DosCol("Transferencia", ReciboFormatter.Moneda(d.Transferencia), ancho));
        if (d.Ingresos > 0) sb.AppendLine(ReciboFormatter.DosCol("Ingresos", ReciboFormatter.Moneda(d.Ingresos), ancho));
        if (d.Egresos > 0) sb.AppendLine(ReciboFormatter.DosCol("Egresos", "-" + ReciboFormatter.Moneda(d.Egresos), ancho));
        sb.AppendLine(new string('-', ancho));
        sb.AppendLine(ReciboFormatter.DosCol("Esperado efectivo", ReciboFormatter.Moneda(d.Esperado), ancho));
        if (d.Contado is decimal c)
        {
            sb.AppendLine(ReciboFormatter.DosCol("Contado", ReciboFormatter.Moneda(c), ancho));
            sb.AppendLine(ReciboFormatter.DosCol("Diferencia", ReciboFormatter.Moneda(d.Diferencia ?? 0), ancho));
        }
        return sb.ToString();
    }
}

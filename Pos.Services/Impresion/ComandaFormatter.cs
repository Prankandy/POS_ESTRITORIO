using System.Text;

namespace Pos.Services.Impresion;

public class ComandaData
{
    public string Numero { get; set; } = "";
    public string Mesa { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string? Mesero { get; set; }
    public string? Notas { get; set; }
    public List<ComandaItem> Items { get; set; } = new();
}

public record ComandaItem(int Cantidad, string Nombre, string? Notas, string? Zona);

/// <summary>Tiquete de cocina (comanda): sin precios, fuente grande, para preparación.</summary>
public static class ComandaFormatter
{
    public static byte[] AEscPos(ComandaData d, int ancho)
    {
        var e = new EscPos().Inicializar();
        e.AlinearCentro().Negrita(true).Tamano(true, true).Linea("COMANDA").TamanoNormal().Negrita(false);
        e.Linea(d.Numero);
        e.AlinearIzquierda().Linea(new string('-', ancho));
        e.Linea($"Mesa: {d.Mesa}");
        e.Linea($"Hora: {d.Fecha:HH:mm:ss}");
        if (!string.IsNullOrWhiteSpace(d.Mesero)) e.Linea($"Mesero: {d.Mesero}");
        e.Linea(new string('-', ancho));

        foreach (var it in d.Items)
        {
            e.Negrita(true).Tamano(false, true).Linea($"{it.Cantidad} x {it.Nombre}").TamanoNormal().Negrita(false);
            if (!string.IsNullOrWhiteSpace(it.Notas)) e.Linea($"   >> {it.Notas}");
            if (!string.IsNullOrWhiteSpace(it.Zona)) e.Linea($"   [{it.Zona}]");
        }

        e.Linea(new string('-', ancho));
        if (!string.IsNullOrWhiteSpace(d.Notas)) e.Linea($"Nota: {d.Notas}");
        e.AlinearIzquierda().Avanzar(4).Cortar();
        return e.AByteArray();
    }

    public static string ATexto(ComandaData d, int ancho)
    {
        var sb = new StringBuilder();
        sb.AppendLine(ReciboFormatter.Centrar("*** COMANDA ***", ancho));
        sb.AppendLine(ReciboFormatter.Centrar(d.Numero, ancho));
        sb.AppendLine(new string('-', ancho));
        sb.AppendLine($"Mesa: {d.Mesa}");
        sb.AppendLine($"Hora: {d.Fecha:HH:mm:ss}");
        if (!string.IsNullOrWhiteSpace(d.Mesero)) sb.AppendLine($"Mesero: {d.Mesero}");
        sb.AppendLine(new string('-', ancho));
        foreach (var it in d.Items)
        {
            sb.AppendLine($"{it.Cantidad} x {it.Nombre}" + (string.IsNullOrWhiteSpace(it.Zona) ? "" : $"  [{it.Zona}]"));
            if (!string.IsNullOrWhiteSpace(it.Notas)) sb.AppendLine($"   >> {it.Notas}");
        }
        sb.AppendLine(new string('-', ancho));
        if (!string.IsNullOrWhiteSpace(d.Notas)) sb.AppendLine($"Nota: {d.Notas}");
        return sb.ToString();
    }
}

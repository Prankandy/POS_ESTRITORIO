using System.Drawing;
using System.Drawing.Text;

namespace Pos_Comidas_Rapidas.Infraestructura;

/// <summary>
/// Gestor de tema (claro/oscuro) estilo Apple. Expone la paleta actual, la fuente de interfaz
/// (SF Pro si está instalada, si no Segoe UI) y un evento para que las vistas se re-tematicen.
/// </summary>
public static class Tema
{
    public static Paleta P { get; private set; } = Paleta.Claro;
    public static bool Oscuro { get; private set; }

    /// <summary>Se dispara al cambiar de tema; las vistas deben re-aplicar colores.</summary>
    public static event Action? Cambiado;

    public static void Alternar() => Establecer(!Oscuro);

    public static void Establecer(bool oscuro)
    {
        Oscuro = oscuro;
        P = oscuro ? Paleta.Oscuro : Paleta.Claro;
        Cambiado?.Invoke();
    }

    // Geometría general (réplica del referente: tarjetas 12, botones 8).
    public const int Radio = 12;
    public const int RadioBoton = 8;
    public const int AlturaBotonPrimario = 52;
    public const int MinTouch = 44;

    public static string Familia { get; } = ResolverFamilia();

    public static Font Fuente(float tamano, FontStyle estilo = FontStyle.Regular) => new(Familia, tamano, estilo);

    private static string ResolverFamilia()
    {
        string[] preferidas = { "SF Pro Display", "SF Pro Text", "Helvetica Neue", "Segoe UI Variable Display", "Segoe UI" };
        try
        {
            using var fc = new InstalledFontCollection();
            var disponibles = fc.Families.Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            return preferidas.FirstOrDefault(disponibles.Contains) ?? "Segoe UI";
        }
        catch { return "Segoe UI"; }
    }
}

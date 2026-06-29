using System.Drawing;

namespace Pos_Comidas_Rapidas.Infraestructura;

/// <summary>
/// Paleta de colores de un tema. El tema Claro replica EXACTAMENTE el sistema web de referencia
/// (PosFac_Bares): primario slate #2c3e50, acento #3498db, header con degradado azul, tarjetas
/// blancas borde #dee2e6. El tema Oscuro es una variante armonizada de la misma marca.
/// </summary>
public sealed class Paleta
{
    public required bool EsOscuro { get; init; }
    public required Color Fondo { get; init; }
    public required Color Superficie { get; init; }
    public required Color Superficie2 { get; init; }
    public required Color BarraSuperior { get; init; }     // color sólido de respaldo de la barra
    public required Color TextoPrimario { get; init; }
    public required Color TextoSecundario { get; init; }
    public required Color Primario { get; init; }          // botón primario (slate en claro)
    public required Color PrimarioHover { get; init; }
    public required Color Acento { get; init; }            // enlaces / foco / KPIs (azul)
    public required Color AcentoHover { get; init; }
    public required Color Separador { get; init; }
    public required Color Exito { get; init; }
    public required Color Peligro { get; init; }
    public required Color Sombra { get; init; }
    public required Color CampoFondo { get; init; }
    public required Color CampoBorde { get; init; }
    // Degradado del header (azul de marca, igual en ambos temas).
    public required Color BarraGrad1 { get; init; }
    public required Color BarraGrad2 { get; init; }
    public required Color BarraGrad3 { get; init; }

    /// <summary>Tema claro — réplica del sistema web de referencia.</summary>
    public static readonly Paleta Claro = new()
    {
        EsOscuro = false,
        Fondo = Color.FromArgb(238, 242, 247),          // gris azulado claro (body gradient aprox)
        Superficie = Color.White,
        Superficie2 = Color.FromArgb(248, 249, 250),    // #f8f9fa
        BarraSuperior = Color.FromArgb(30, 64, 175),    // #1e40af
        TextoPrimario = Color.FromArgb(44, 62, 80),     // #2c3e50
        TextoSecundario = Color.FromArgb(127, 140, 141),// #7f8c8d
        Primario = Color.FromArgb(44, 62, 80),          // #2c3e50
        PrimarioHover = Color.FromArgb(26, 37, 47),     // #1a252f
        Acento = Color.FromArgb(52, 152, 219),          // #3498db
        AcentoHover = Color.FromArgb(41, 128, 185),     // #2980b9
        Separador = Color.FromArgb(222, 226, 230),      // #dee2e6
        Exito = Color.FromArgb(39, 174, 96),            // #27ae60
        Peligro = Color.FromArgb(231, 76, 60),          // #e74c3c
        Sombra = Color.FromArgb(26, 0, 0, 0),           // rgba(0,0,0,.1)
        CampoFondo = Color.FromArgb(248, 250, 252),     // #f8fafc
        CampoBorde = Color.FromArgb(222, 226, 230),     // #dee2e6
        BarraGrad1 = Color.FromArgb(30, 64, 175),       // #1e40af
        BarraGrad2 = Color.FromArgb(59, 130, 246),      // #3b82f6
        BarraGrad3 = Color.FromArgb(96, 165, 250)       // #60a5fa
    };

    /// <summary>Tema oscuro — variante armonizada (mantiene el header azul de marca).</summary>
    public static readonly Paleta Oscuro = new()
    {
        EsOscuro = true,
        Fondo = Color.FromArgb(15, 23, 42),             // slate-900
        Superficie = Color.FromArgb(30, 41, 59),        // slate-800
        Superficie2 = Color.FromArgb(51, 65, 85),       // slate-700
        BarraSuperior = Color.FromArgb(30, 58, 138),
        TextoPrimario = Color.FromArgb(226, 232, 240),  // slate-200
        TextoSecundario = Color.FromArgb(148, 163, 184),// slate-400
        Primario = Color.FromArgb(59, 130, 246),        // azul (slate sería invisible en oscuro)
        PrimarioHover = Color.FromArgb(37, 99, 235),
        Acento = Color.FromArgb(96, 165, 250),
        AcentoHover = Color.FromArgb(59, 130, 246),
        Separador = Color.FromArgb(51, 65, 85),
        Exito = Color.FromArgb(48, 209, 88),
        Peligro = Color.FromArgb(248, 113, 113),
        Sombra = Color.FromArgb(90, 0, 0, 0),
        CampoFondo = Color.FromArgb(30, 41, 59),
        CampoBorde = Color.FromArgb(51, 65, 85),
        BarraGrad1 = Color.FromArgb(30, 58, 138),
        BarraGrad2 = Color.FromArgb(37, 99, 235),
        BarraGrad3 = Color.FromArgb(59, 130, 246)
    };
}

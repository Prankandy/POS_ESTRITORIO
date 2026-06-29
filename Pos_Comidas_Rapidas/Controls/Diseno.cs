using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>Utilidades de dibujo (esquinas redondeadas).</summary>
public static class Dibujo
{
    public static GraphicsPath Redondear(Rectangle r, int radio)
    {
        var path = new GraphicsPath();
        int d = Math.Max(0, radio) * 2;
        if (d <= 0 || d > r.Width || d > r.Height)
        {
            // radio demasiado grande para el rectángulo: usar el mínimo lado.
            d = Math.Min(d, Math.Min(r.Width, r.Height));
            if (d <= 0) { path.AddRectangle(r); return path; }
        }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

/// <summary>
/// Tarjeta estilo Apple: superficie redondeada con sombra suave. Se re-tematiza al cambiar el tema.
/// Usa Padding para que el contenido no toque las esquinas/sombra.
/// </summary>
public class TarjetaPanel : Panel
{
    public int Radio { get; set; } = Tema.Radio;
    public bool ConSombra { get; set; } = true;
    public bool ConBorde { get; set; }

    public TarjetaPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.P.Fondo;
        Padding = new Padding(18);
        Tema.Cambiado += OnTema;
    }

    private void OnTema()
    {
        if (IsDisposed) return;
        BackColor = Tema.P.Fondo;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        int m = ConSombra ? 7 : 1;
        var rect = new Rectangle(m, m, Width - 2 * m - 1, Height - 2 * m - 1);
        if (rect.Width <= 0 || rect.Height <= 0) return;

        if (ConSombra)
        {
            for (int i = m; i >= 1; i--)
            {
                var sr = new Rectangle(rect.X - i, rect.Y - i + 2, rect.Width + 2 * i, rect.Height + 2 * i);
                int alpha = (int)(Tema.P.Sombra.A * (1.0 - (double)i / (m + 1)) * 0.5);
                using var path = Dibujo.Redondear(sr, Radio + i);
                using var pen = new Pen(Color.FromArgb(Math.Clamp(alpha, 0, 255), Tema.P.Sombra), 2);
                g.DrawPath(pen, path);
            }
        }

        using (var fill = Dibujo.Redondear(rect, Radio))
        using (var b = new SolidBrush(Tema.P.Superficie))
        {
            g.FillPath(b, fill);
            if (ConBorde)
            {
                using var pen = new Pen(Tema.P.Separador);
                g.DrawPath(pen, fill);
            }
        }
    }
}

/// <summary>
/// Botón-tarjeta estilo Apple (para productos/categorías): rectángulo redondeado con título y
/// subtítulo, estados hover/seleccionado, dibujado a mano. Se re-tematiza con el tema.
/// </summary>
public class BotonCard : Button
{
    public string Titulo { get; set; } = "";
    public string Subtitulo { get; set; } = "";
    public string? Etiqueta { get; set; }            // ej. AGOTADO / R
    public Color BarraColor { get; set; } = Color.Transparent;
    public bool Seleccionado { get; set; }
    public int Radio { get; set; } = 14;

    private bool _hover;

    public BotonCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Tema.P.Fondo;
        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Tema.P.Fondo);

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        Color fondo = Seleccionado ? Tema.P.Acento
            : _hover ? Tema.P.Superficie2
            : Tema.P.Superficie;
        Color texto = Seleccionado ? Color.White : Tema.P.TextoPrimario;
        Color sub = Seleccionado ? Color.FromArgb(230, 255, 255, 255) : Tema.P.TextoSecundario;

        using (var path = Dibujo.Redondear(rect, Radio))
        {
            using var b = new SolidBrush(Enabled ? fondo : Tema.P.Superficie2);
            g.FillPath(b, path);
            if (!Seleccionado)
            {
                using var pen = new Pen(Tema.P.Separador);
                g.DrawPath(pen, path);
            }
        }

        // Barra de color de categoría (acento del producto).
        if (BarraColor != Color.Transparent && !Seleccionado)
        {
            using var barra = new SolidBrush(BarraColor);
            g.FillRectangle(barra, rect.X + 10, rect.Y + 12, 4, 18);
        }

        var padIzq = (BarraColor != Color.Transparent && !Seleccionado) ? 22 : 12;
        var areaTexto = new Rectangle(rect.X + padIzq, rect.Y + 10, rect.Width - padIzq - 10, rect.Height - 20);

        using var fTitulo = Tema.Fuente(10.5f, FontStyle.Bold);
        using var fSub = Tema.Fuente(11f, FontStyle.Bold);
        using var bTitulo = new SolidBrush(Enabled ? texto : Tema.P.TextoSecundario);
        using var bSub = new SolidBrush(sub);

        TextRenderer.DrawText(g, Titulo, fTitulo, areaTexto, bTitulo.Color,
            TextFormatFlags.WordBreak | TextFormatFlags.Top | TextFormatFlags.Left);

        if (!string.IsNullOrEmpty(Subtitulo))
        {
            var areaSub = new Rectangle(areaTexto.X, rect.Bottom - 30, areaTexto.Width, 22);
            TextRenderer.DrawText(g, Subtitulo, fSub, areaSub, bSub.Color,
                TextFormatFlags.Bottom | TextFormatFlags.Left);
        }

        if (!string.IsNullOrEmpty(Etiqueta))
        {
            using var fEt = Tema.Fuente(7.5f, FontStyle.Bold);
            TextRenderer.DrawText(g, Etiqueta, fEt, new Point(rect.X + 10, rect.Y + 8), Tema.P.Peligro);
        }
    }
}

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>Utilidades del header con degradado.</summary>
internal static class HeaderGrad
{
    /// <summary>
    /// Pinta en <paramref name="c"/> la porción del degradado de la barra que le corresponde según su
    /// posición dentro de la <see cref="BarraGradiente"/> ancestro. Así cada superficie del header
    /// (panel, flow, botón) muestra el degradado SIN depender de transparencia (que WinForms no compone
    /// de forma fiable sobre un padre UserPaint).
    /// </summary>
    public static void PintarFondo(Graphics g, Control c)
    {
        int offsetX = 0;
        Control? p = c;
        while (p != null && p is not BarraGradiente) { offsetX += p.Left; p = p.Parent; }
        int barW = (p as BarraGradiente)?.Width ?? c.Width;
        if (barW <= 0) barW = Math.Max(1, c.Width);

        var full = new Rectangle(-offsetX, 0, barW, Math.Max(1, c.Height));
        using var brush = new LinearGradientBrush(full, Tema.P.BarraGrad1, Tema.P.BarraGrad3, LinearGradientMode.Horizontal);
        brush.InterpolationColors = new ColorBlend
        {
            Colors = new[] { Tema.P.BarraGrad1, Tema.P.BarraGrad2, Tema.P.BarraGrad3 },
            Positions = new[] { 0f, 0.5f, 1f }
        };
        g.FillRectangle(brush, c.ClientRectangle);
    }
}

/// <summary>Barra superior con degradado azul de marca (#1e40af → #3b82f6 → #60a5fa).</summary>
public sealed class BarraGradiente : Panel
{
    public BarraGradiente()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Tema.Cambiado += () => { if (!IsDisposed) Invalidate(true); };
    }

    protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(true); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;
        var rect = new Rectangle(0, 0, Width, Height);
        using var brush = new LinearGradientBrush(rect, Tema.P.BarraGrad1, Tema.P.BarraGrad3, LinearGradientMode.Horizontal);
        brush.InterpolationColors = new ColorBlend
        {
            Colors = new[] { Tema.P.BarraGrad1, Tema.P.BarraGrad2, Tema.P.BarraGrad3 },
            Positions = new[] { 0f, 0.5f, 1f }
        };
        e.Graphics.FillRectangle(brush, rect);
    }
}

/// <summary>Panel que pinta su tramo del degradado del header (para alojar texto/controles).</summary>
public class PanelHeader : Panel
{
    public PanelHeader()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Tema.Cambiado += () => { if (!IsDisposed) Invalidate(true); };
        LocationChanged += (_, _) => Invalidate(true);
    }
    protected override void OnPaint(PaintEventArgs e) => HeaderGrad.PintarFondo(e.Graphics, this);
}

/// <summary>Etiqueta que pinta su tramo del degradado del header y encima el texto (sin transparencia).</summary>
public class LabelHeader : Label
{
    public LabelHeader()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Tema.Cambiado += () => { if (!IsDisposed) Invalidate(); };
        LocationChanged += (_, _) => Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        HeaderGrad.PintarFondo(e.Graphics, this);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, BanderasAlineacion());
    }

    private TextFormatFlags BanderasAlineacion()
    {
        var f = TextFormatFlags.NoPrefix | TextFormatFlags.WordEllipsis;
        f |= TextAlign switch
        {
            ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
            ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
            _ => TextFormatFlags.HorizontalCenter
        };
        f |= TextAlign switch
        {
            ContentAlignment.TopLeft or ContentAlignment.TopCenter or ContentAlignment.TopRight => TextFormatFlags.Top,
            ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight => TextFormatFlags.Bottom,
            _ => TextFormatFlags.VerticalCenter
        };
        return f;
    }
}

/// <summary>FlowLayoutPanel que pinta su tramo del degradado del header.</summary>
public class FlowHeader : FlowLayoutPanel
{
    public FlowHeader()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Tema.Cambiado += () => { if (!IsDisposed) Invalidate(true); };
        LocationChanged += (_, _) => Invalidate(true);
    }
    protected override void OnPaint(PaintEventArgs e) => HeaderGrad.PintarFondo(e.Graphics, this);
}

/// <summary>
/// Ítem de navegación del header: pinta su tramo del degradado y encima el texto blanco; hover con
/// píldora translúcida; activo con píldora blanca y texto slate (réplica de .nav-item del referente).
/// </summary>
public sealed class BotonNav : Button
{
    public bool Activo { get; set; }
    private bool _hover;

    public BotonNav()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Tema.Fuente(10.5f, FontStyle.Bold);
        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
        LocationChanged += (_, _) => Invalidate();
        Tema.Cambiado += () => { if (!IsDisposed) Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        // 1) fondo: tramo del degradado de la barra (opaco, sin transparencia).
        HeaderGrad.PintarFondo(g, this);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 5, Width - 2, Height - 10);

        Color texto = Color.White;
        if (Activo)
        {
            using var path = Dibujo.Redondear(rect, 11);
            using var b = new SolidBrush(Color.White);
            g.FillPath(b, path);
            texto = Tema.P.TextoPrimario;
        }
        else if (_hover)
        {
            using var path = Dibujo.Redondear(rect, 11);
            using var b = new SolidBrush(Color.FromArgb(45, 255, 255, 255));
            g.FillPath(b, path);
        }

        TextRenderer.DrawText(g, Text, Font, rect, texto,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

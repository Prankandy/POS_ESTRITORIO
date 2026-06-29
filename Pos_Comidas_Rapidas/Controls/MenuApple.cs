using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>Renderer de menús estilo Apple: superficie, ítem activo en azul redondeado, sin gutter.</summary>
public sealed class MenuRendererApple : ToolStripProfessionalRenderer
{
    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        e.Graphics.Clear(Tema.P.Superficie);
    }

    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
    {
        // Sin margen de iconos.
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        using var path = Dibujo.Redondear(rect, 12);
        using var pen = new Pen(Tema.P.Separador);
        g.DrawPath(pen, path);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (!(e.Item.Selected || e.Item.Pressed)) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(5, 2, e.Item.Width - 10, e.Item.Height - 4);
        using var path = Dibujo.Redondear(r, 8);
        using var b = new SolidBrush(Tema.P.Acento);
        g.FillPath(b, path);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = (e.Item.Selected || e.Item.Pressed) ? Color.White : Tema.P.TextoPrimario;
        e.TextFont = Tema.Fuente(10.5f);
        base.OnRenderItemText(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        var b = e.Item.Bounds;
        int y = b.Height / 2;
        using var pen = new Pen(Tema.P.Separador);
        e.Graphics.DrawLine(pen, b.Left + 12, y, b.Right - 12, y);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = e.Item.Selected ? Color.White : Tema.P.TextoSecundario;
        base.OnRenderArrow(e);
    }
}

/// <summary>Menú contextual estilo Apple (superficie, esquinas redondeadas, ítems altos).</summary>
public sealed class MenuApple : ContextMenuStrip
{
    public MenuApple()
    {
        Renderer = new MenuRendererApple();
        ShowImageMargin = false;
        ShowCheckMargin = false;
        Font = Tema.Fuente(10.5f);
        BackColor = Tema.P.Superficie;
        ForeColor = Tema.P.TextoPrimario;
        Padding = new Padding(4, 6, 4, 6);
    }

    /// <summary>Agrega un ítem ya estilizado (alto táctil, padding).</summary>
    public ToolStripMenuItem Agregar(string texto, string? tooltip, EventHandler onClick)
    {
        var mi = new ToolStripMenuItem(texto)
        {
            ToolTipText = tooltip,
            Padding = new Padding(14, 8, 22, 8),
            Font = Tema.Fuente(10.5f),
            ForeColor = Tema.P.TextoPrimario
        };
        mi.Click += onClick;
        Items.Add(mi);
        return mi;
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (Width > 0 && Height > 0)
        {
            using var path = Dibujo.Redondear(new Rectangle(0, 0, Width, Height), 12);
            Region = new Region(path);
        }
    }
}

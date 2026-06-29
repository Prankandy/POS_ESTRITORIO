using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

public enum VarianteBoton { Primario, Secundario, Peligro, Exito, Texto }

/// <summary>Botón plano redondeado estilo Apple, tematizado (claro/oscuro) y con hover.</summary>
public class BotonApple : Button
{
    public VarianteBoton Variante { get; set; } = VarianteBoton.Primario;
    public int Radio { get; set; } = Tema.RadioBoton;

    private bool _hover;

    public BotonApple()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Tema.Fuente(11f, FontStyle.Bold);
        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Tema.P.Fondo);

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        (Color fondo, Color texto, Color? borde) = Colores();

        using (var path = Dibujo.Redondear(rect, Radio))
        {
            if (fondo != Color.Transparent)
            {
                using var b = new SolidBrush(fondo);
                g.FillPath(b, path);
            }
            if (borde is Color bc)
            {
                using var pen = new Pen(bc);
                g.DrawPath(pen, path);
            }
        }

        TextRenderer.DrawText(g, Text, Font, rect, texto,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    private (Color fondo, Color texto, Color? borde) Colores()
    {
        if (!Enabled)
            return (Tema.P.Superficie2, Tema.P.TextoSecundario, null);

        return Variante switch
        {
            VarianteBoton.Primario => (_hover ? Tema.P.PrimarioHover : Tema.P.Primario, Color.White, null),
            VarianteBoton.Exito => (Mezcla(Tema.P.Exito, _hover), Color.White, null),
            VarianteBoton.Peligro => (Mezcla(Tema.P.Peligro, _hover), Color.White, null),
            VarianteBoton.Secundario => (_hover ? Tema.P.Separador : Tema.P.Superficie2, Tema.P.TextoPrimario, Tema.P.Separador),
            VarianteBoton.Texto => (Color.Transparent, _hover ? Tema.P.AcentoHover : Tema.P.Acento, null),
            _ => (Tema.P.Primario, Color.White, null)
        };
    }

    private static Color Mezcla(Color c, bool hover)
    {
        if (!hover) return c;
        return Color.FromArgb(c.A, Math.Max(0, c.R - 18), Math.Max(0, c.G - 18), Math.Max(0, c.B - 18));
    }
}

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>
/// Tarjeta de bienvenida del inicio: fondo redondeado tono azul con círculos decorativos, logo
/// circular con iniciales, badge de estado de caja y textos (título, negocio, subtítulo, fecha/NIT).
/// Los botones de acceso rápido se agregan como hijos.
/// </summary>
public sealed class HeroPanel : Panel
{
    public string Titulo { get; set; } = "¡BIENVENID@!";
    public string Negocio { get; set; } = "";
    public string Subtitulo { get; set; } = "";
    public string FechaNit { get; set; } = "";
    public string Iniciales { get; set; } = "";
    public string EstadoTexto { get; set; } = "";
    public bool CajaAbierta { get; set; }

    public HeroPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Tema.Cambiado += OnTema;
        AplicarColor();
    }

    private void OnTema() { if (!IsDisposed) { AplicarColor(); Invalidate(); } }
    protected override void Dispose(bool disposing) { if (disposing) Tema.Cambiado -= OnTema; base.Dispose(disposing); }

    private Color HeroBg => Tema.Oscuro ? Color.FromArgb(30, 42, 60) : Color.FromArgb(232, 240, 254);   // #e8f0fe
    private Color TituloColor => Tema.Oscuro ? Tema.P.TextoPrimario : Color.FromArgb(30, 58, 95);        // #1e3a5f
    private Color NegocioColor => Tema.Oscuro ? Tema.P.Acento : Color.FromArgb(37, 99, 235);             // #2563eb
    private Color SubColor => Tema.Oscuro ? Color.FromArgb(155, 176, 204) : Color.FromArgb(90, 100, 120);// #5a6478
    private void AplicarColor() => BackColor = HeroBg; // para que los botones hijos combinen

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Tema.P.Fondo);

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Dibujo.Redondear(rect, 22))
        {
            using var b = new SolidBrush(HeroBg);
            g.FillPath(b, path);

            // Círculos decorativos (clip al panel redondeado).
            var clip = g.Clip;
            g.SetClip(path, CombineMode.Replace);
            using (var c1 = new SolidBrush(Color.FromArgb(Tema.Oscuro ? 22 : 38, Tema.P.Acento)))
            {
                g.FillEllipse(c1, Width - 360, -120, 320, 320);
                g.FillEllipse(c1, Width - 560, Height - 180, 240, 240);
            }
            g.Clip = clip;
        }

        // Logo circular (derecha) con borde blanco grueso (réplica del referente)
        int logoD = Math.Min(190, Height - 80);
        int logoX = Width - logoD - 60;
        int logoY = (Height - logoD) / 2;
        using (var borde = new SolidBrush(Color.White))
            g.FillEllipse(borde, logoX - 6, logoY - 6, logoD + 12, logoD + 12);
        using (var logoB = new SolidBrush(Color.FromArgb(20, 20, 22)))
            g.FillEllipse(logoB, logoX, logoY, logoD, logoD);
        using (var ring = new Pen(Color.FromArgb(120, 255, 255, 255), 2))
            g.DrawEllipse(ring, logoX + 12, logoY + 12, logoD - 24, logoD - 24);
        using (var fLogo = Tema.Fuente(logoD / 4.2f, FontStyle.Bold))
            TextRenderer.DrawText(g, Iniciales, fLogo, new Rectangle(logoX, logoY, logoD, logoD), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // Badge de estado de caja (arriba derecha)
        DibujarBadge(g);

        // Textos (izquierda)
        int x = 44, areaTextoW = logoX - x - 30;
        using var fTitulo = Tema.Fuente(30f, FontStyle.Bold);
        using var fNeg = Tema.Fuente(15f, FontStyle.Bold);
        using var fSub = Tema.Fuente(11f);
        using var fFecha = Tema.Fuente(9.5f);
        TextRenderer.DrawText(g, Titulo, fTitulo, new Point(x, 36), TituloColor, TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Negocio, fNeg, new Point(x + 2, 88), NegocioColor, TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Subtitulo, fSub, new Rectangle(x + 2, 118, areaTextoW, 48), SubColor, TextFormatFlags.WordBreak);
        TextRenderer.DrawText(g, FechaNit, fFecha, new Point(x + 2, 168), SubColor, TextFormatFlags.NoPrefix);
    }

    private void DibujarBadge(Graphics g)
    {
        if (string.IsNullOrEmpty(EstadoTexto)) return;
        using var f = Tema.Fuente(9f, FontStyle.Bold);
        var sz = TextRenderer.MeasureText(EstadoTexto, f);
        int w = sz.Width + 38, h = 28;
        var r = new Rectangle(Width - w - 24, 22, w, h);
        Color baseC = CajaAbierta ? Tema.P.Exito : Tema.P.Peligro;
        using (var path = Dibujo.Redondear(r, 14))
        using (var b = new SolidBrush(Color.FromArgb(235, Tema.Oscuro ? Color.FromArgb(60, 60, 64) : Color.White)))
        using (var pen = new Pen(Color.FromArgb(120, baseC)))
        { g.FillPath(b, path); g.DrawPath(pen, path); }
        using (var dot = new SolidBrush(baseC))
            g.FillEllipse(dot, r.X + 14, r.Y + h / 2 - 4, 8, 8);
        TextRenderer.DrawText(g, EstadoTexto, f, new Rectangle(r.X + 24, r.Y, r.Width - 24, r.Height), baseC,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }
}

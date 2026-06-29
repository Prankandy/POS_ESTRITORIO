using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>
/// Lienzo del plano de un salón: dibuja las mesas por posición/tamaño/forma y permite, en modo
/// diseño, seleccionar y arrastrar. En modo vista, hace clic para gestionar la mesa.
/// </summary>
public sealed class LienzoMesas : Panel
{
    public List<Mesa> Mesas { get; set; } = new();
    public bool Diseno { get; set; }
    public Mesa? Seleccionada { get; private set; }

    public event Action<Mesa?>? SeleccionCambiada;
    public event Action<Mesa>? MesaClicada;
    public event Action? LayoutModificado;

    private bool _arrastrando;
    private double _offX, _offY;

    public LienzoMesas()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.P.Fondo;
        Tema.Cambiado += () => { if (!IsDisposed) { BackColor = Tema.P.Fondo; Invalidate(); } };
    }

    public void Seleccionar(Mesa? m) { Seleccionada = m; Invalidate(); SeleccionCambiada?.Invoke(m); }

    public static Color ColorEstado(string estado) => estado switch
    {
        EstadoMesa.Disponible => Color.FromArgb(52, 199, 89),
        EstadoMesa.Ocupada => Color.FromArgb(255, 59, 48),
        EstadoMesa.EnUso => Color.FromArgb(255, 149, 0),
        EstadoMesa.Facturada => Color.FromArgb(175, 82, 222),
        _ => Color.Gray
    };

    private Mesa? MesaEn(Point p)
    {
        Mesa? hit = null;
        foreach (var m in Mesas.OrderBy(m => m.ZIndex))
        {
            var r = new RectangleF((float)m.PosicionX, (float)m.PosicionY, (float)m.Ancho, (float)m.Alto);
            if (r.Contains(p)) hit = m; // el último (z mayor) gana
        }
        return hit;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        var m = MesaEn(e.Location);
        Seleccionar(m);
        if (m == null) return;
        if (Diseno)
        {
            _arrastrando = true;
            _offX = e.X - m.PosicionX;
            _offY = e.Y - m.PosicionY;
        }
        else
        {
            MesaClicada?.Invoke(m);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_arrastrando && Seleccionada != null)
        {
            Seleccionada.PosicionX = Math.Max(0, e.X - _offX);
            Seleccionada.PosicionY = Math.Max(0, e.Y - _offY);
            Invalidate();
            LayoutModificado?.Invoke();
        }
        else if (Diseno)
        {
            Cursor = MesaEn(e.Location) != null ? Cursors.SizeAll : Cursors.Default;
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _arrastrando = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Tema.P.Fondo);

        if (Diseno) DibujarCuadricula(g);

        foreach (var m in Mesas.OrderBy(m => m.ZIndex))
            DibujarMesa(g, m, m == Seleccionada);
    }

    private void DibujarCuadricula(Graphics g)
    {
        using var pen = new Pen(Color.FromArgb(Tema.Oscuro ? 28 : 18, Tema.P.TextoSecundario));
        for (int x = 0; x < Width; x += 40) g.DrawLine(pen, x, 0, x, Height);
        for (int y = 0; y < Height; y += 40) g.DrawLine(pen, 0, y, Width, y);
    }

    private void DibujarMesa(Graphics g, Mesa m, bool sel)
    {
        var rect = new Rectangle((int)m.PosicionX, (int)m.PosicionY, (int)m.Ancho, (int)m.Alto);
        Color baseColor = ColorEstado(m.Estado);

        using (var path = FormaPath(rect, m.Forma))
        {
            using var b = new SolidBrush(Color.FromArgb(Tema.Oscuro ? 235 : 255, baseColor));
            g.FillPath(b, path);
            using var pen = new Pen(Oscurecer(baseColor, 30), 1.5f);
            g.DrawPath(pen, path);

            if (sel)
            {
                using var selPen = new Pen(Tema.P.Acento, 3f);
                g.DrawPath(selPen, path);
            }
        }

        // Número (grande) + nombre/capacidad.
        using var fNum = Tema.Fuente(Math.Max(12f, (float)m.Alto / 5f), FontStyle.Bold);
        using var fSub = Tema.Fuente(8.5f, FontStyle.Bold);
        var numRect = new Rectangle(rect.X, rect.Y + 4, rect.Width, rect.Height - 22);
        TextRenderer.DrawText(g, m.Numero.ToString(), fNum, numRect, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        var subRect = new Rectangle(rect.X, rect.Bottom - 20, rect.Width, 18);
        TextRenderer.DrawText(g, $"👥 {m.Capacidad}", fSub, subRect, Color.FromArgb(235, 255, 255, 255),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private static GraphicsPath FormaPath(Rectangle r, string forma)
    {
        var path = new GraphicsPath();
        if (forma == FormaMesa.Redonda)
            path.AddEllipse(r);
        else
            return Dibujo.Redondear(r, forma == FormaMesa.Cuadrada ? 8 : 14);
        return path;
    }

    private static Color Oscurecer(Color c, int v) =>
        Color.FromArgb(c.A, Math.Max(0, c.R - v), Math.Max(0, c.G - v), Math.Max(0, c.B - v));
}

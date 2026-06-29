using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>
/// Campo de texto estilo Apple: caja redondeada con relleno y borde visibles, placeholder y
/// soporte de contraseña. Se re-tematiza con el tema. Reemplaza a HopeTextBox (que no rendía
/// con suficiente contraste sobre las tarjetas).
/// </summary>
public class CajaTexto : Panel
{
    /// <summary>TextBox interno (expuesto para asignar el foco).</summary>
    public readonly TextBox Inner = new();

    public int Radio { get; set; } = 10;

    public CajaTexto()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Padding = new Padding(14, 0, 14, 0);
        Height = 44;

        Inner.BorderStyle = BorderStyle.None;
        Inner.AutoSize = false;
        Inner.Font = Tema.Fuente(12f);
        Controls.Add(Inner);

        Aplicar();
        Tema.Cambiado += OnTema;
    }

    private void OnTema() { if (!IsDisposed) Aplicar(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    // --- Propiedades reenviadas al TextBox interno ---

    public new string Text { get => Inner.Text; set => Inner.Text = value; }

    public string Hint
    {
        get => Inner.PlaceholderText;
        set => Inner.PlaceholderText = value;
    }

    public bool UseSystemPasswordChar { get => Inner.UseSystemPasswordChar; set => Inner.UseSystemPasswordChar = value; }
    public int MaxLength { get => Inner.MaxLength; set => Inner.MaxLength = value; }
    public HorizontalAlignment Alineacion { get => Inner.TextAlign; set => Inner.TextAlign = value; }

    public new event KeyEventHandler KeyDown
    {
        add => Inner.KeyDown += value;
        remove => Inner.KeyDown -= value;
    }

    public void Enfocar() => Inner.Focus();

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        if (Inner != null) { Inner.Font = Font; PosicionarInner(); }
    }

    protected override void OnResize(EventArgs e) { base.OnResize(e); PosicionarInner(); }

    private void PosicionarInner()
    {
        if (Inner == null) return;
        int h = Inner.PreferredHeight;
        Inner.SetBounds(Padding.Left, Math.Max(0, (Height - h) / 2), Math.Max(10, Width - Padding.Left - Padding.Right), h);
    }

    private void Aplicar()
    {
        Inner.BackColor = Tema.P.CampoFondo;
        Inner.ForeColor = Tema.P.TextoPrimario;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Tema.P.Fondo);

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Dibujo.Redondear(rect, Radio);
        using var b = new SolidBrush(Tema.P.CampoFondo);
        using var pen = new Pen(Tema.P.CampoBorde);
        g.FillPath(b, path);
        g.DrawPath(pen, path);
    }
}

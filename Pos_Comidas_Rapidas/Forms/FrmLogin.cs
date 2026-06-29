using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Inicio de sesión: fondo degradado azul y tarjeta blanca central (réplica del referente).</summary>
public sealed class FrmLogin : Form
{
    private readonly AuthService _auth;

    private readonly CajaTexto _txtUsuario = new();
    private readonly CajaTexto _txtPassword = new();
    private readonly CajaTexto _txtPin = new();
    private readonly Label _lblError = new();

    private const int CardW = 400, CardH = 560;
    private Rectangle _card;

    public FrmLogin(AuthService auth)
    {
        _auth = auth;
        DoubleBuffered = true;
        ConstruirUi();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _txtPassword.Enfocar();
    }

    private void ConstruirUi()
    {
        Text = "Comidas Rápidas — Ingreso";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(480, 680);
        Font = Tema.Fuente(10.5f);

        int cardX = (ClientSize.Width - CardW) / 2;
        int cardY = (ClientSize.Height - CardH) / 2;
        _card = new Rectangle(cardX, cardY, CardW, CardH);

        int x = cardX + 36;
        int w = CardW - 72;
        int y = cardY + 36;

        void Add(Control c, int alto, int gap)
        {
            c.Location = new Point(x, y);
            c.Width = w;
            c.Height = alto;
            Controls.Add(c);
            y += alto + gap;
        }

        Add(LogoInsignia(), 84, 12);
        Add(Centrado("Comidas Rápidas", 21f, Tema.P.TextoPrimario, true), 34, 0);
        Add(Centrado("Punto de Venta", 11f, Tema.P.TextoSecundario), 22, 24);

        Add(Etiqueta("USUARIO"), 16, 5);
        _txtUsuario.Hint = "Usuario"; _txtUsuario.Font = Tema.Fuente(12f);
        Add(_txtUsuario, 46, 14);

        Add(Etiqueta("CONTRASEÑA"), 16, 5);
        _txtPassword.Hint = "Contraseña"; _txtPassword.UseSystemPasswordChar = true; _txtPassword.Font = Tema.Fuente(12f);
        Add(_txtPassword, 46, 20);

        var btnLogin = new BotonApple { Text = "Ingresar", Variante = VarianteBoton.Primario };
        btnLogin.Click += (_, _) => IntentarLoginUsuario();
        Add(btnLogin, Tema.AlturaBotonPrimario, 16);

        Add(Centrado("— o ingresa con PIN —", 9f, Tema.P.TextoSecundario), 18, 10);

        var filaPin = new Panel { Height = 46, Width = w, BackColor = Tema.P.Superficie };
        _txtPin.Hint = "PIN"; _txtPin.UseSystemPasswordChar = true; _txtPin.MaxLength = 6;
        _txtPin.Font = Tema.Fuente(14f, FontStyle.Bold); _txtPin.Alineacion = HorizontalAlignment.Center;
        _txtPin.Width = w - 112; _txtPin.Height = 46; _txtPin.Location = new Point(0, 0);
        var btnPin = new BotonApple { Text = "PIN", Variante = VarianteBoton.Secundario, Width = 102, Height = 46, Location = new Point(w - 102, 0) };
        btnPin.Click += (_, _) => IntentarLoginPin();
        filaPin.Controls.Add(_txtPin);
        filaPin.Controls.Add(btnPin);
        Add(filaPin, 46, 8);

        _lblError.Font = Tema.Fuente(9.5f, FontStyle.Bold);
        _lblError.ForeColor = Tema.P.Peligro;
        _lblError.AutoSize = false;
        _lblError.TextAlign = ContentAlignment.MiddleCenter;
        _lblError.BackColor = Tema.P.Superficie;
        Add(_lblError, 30, 0);

        AcceptButton = btnLogin;
        _txtUsuario.Text = "admin";
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // Fondo degradado azul diagonal (#1F6BDE → #2F7BEF → #3068D9).
        var g = e.Graphics;
        using var brush = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(31, 107, 222), Color.FromArgb(48, 104, 217), LinearGradientMode.ForwardDiagonal);
        brush.InterpolationColors = new ColorBlend
        {
            Colors = new[] { Color.FromArgb(31, 107, 222), Color.FromArgb(47, 123, 239), Color.FromArgb(48, 104, 217) },
            Positions = new[] { 0f, 0.5f, 1f }
        };
        g.FillRectangle(brush, ClientRectangle);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Sombra suave de la tarjeta.
        for (int i = 10; i >= 1; i--)
        {
            var sr = new Rectangle(_card.X - i, _card.Y - i + 4, _card.Width + 2 * i, _card.Height + 2 * i);
            using var sp = Dibujo.Redondear(sr, 24 + i);
            using var pen = new Pen(Color.FromArgb(Math.Clamp((int)(60 * (1.0 - i / 11.0)), 0, 255), 0, 0, 40), 2);
            g.DrawPath(pen, sp);
        }
        // Tarjeta blanca redondeada.
        using var path = Dibujo.Redondear(_card, 24);
        using var b = new SolidBrush(Tema.P.Superficie);
        g.FillPath(b, path);
    }

    private Panel LogoInsignia()
    {
        // Cuadro con degradado azul y emoji (similar al login-logo del referente).
        var p = new Panel { BackColor = Tema.P.Superficie };
        p.Paint += (_, ev) =>
        {
            var g = ev.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Tema.P.Superficie);
            int d = 80, lx = (p.Width - d) / 2, ly = 0;
            var r = new Rectangle(lx, ly, d, d);
            using (var grad = new LinearGradientBrush(r, Color.FromArgb(30, 64, 175), Color.FromArgb(96, 165, 250), LinearGradientMode.ForwardDiagonal))
            using (var path = Dibujo.Redondear(r, 20))
                g.FillPath(grad, path);
            using var f = Tema.Fuente(34f);
            TextRenderer.DrawText(g, "🍔", f, r, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        return p;
    }

    private Label Centrado(string texto, float size, Color color, bool bold = false) => new()
    {
        Text = texto, Font = Tema.Fuente(size, bold ? FontStyle.Bold : FontStyle.Regular),
        AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
        ForeColor = color, BackColor = Tema.P.Superficie
    };

    private Label Etiqueta(string texto) => new()
    {
        Text = texto, Font = Tema.Fuente(8.5f, FontStyle.Bold), AutoSize = false,
        ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Superficie, TextAlign = ContentAlignment.MiddleLeft
    };

    private void IntentarLoginUsuario()
    {
        _lblError.Text = "";
        var u = _auth.IniciarSesion(_txtUsuario.Text.Trim(), _txtPassword.Text);
        if (u == null)
        {
            _lblError.Text = "Usuario o contraseña incorrectos.";
            _txtPassword.Enfocar();
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }

    private void IntentarLoginPin()
    {
        _lblError.Text = "";
        var u = _auth.IniciarSesionConPin(_txtPin.Text.Trim());
        if (u == null)
        {
            _lblError.Text = "PIN inválido.";
            _txtPin.Text = "";
            _txtPin.Enfocar();
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}

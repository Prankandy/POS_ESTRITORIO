using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.FacturacionElectronica;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;
using HopeSwitch = ReaLTaiizor.Controls.HopeSwitch;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Configuración de factura electrónica DIAN (Factus): credenciales, ambiente y empresa.</summary>
public sealed class UcConfigFactus : UserControl
{
    private readonly FactusService _factus;

    private readonly CajaTexto _endpoint = new();
    private readonly CajaTexto _email = new();
    private readonly CajaTexto _password = new();
    private readonly CajaTexto _clientId = new();
    private readonly CajaTexto _clientSecret = new();
    private readonly CajaTexto _nit = new();
    private readonly CajaTexto _razon = new();
    private readonly CajaTexto _direccion = new();
    private readonly CajaTexto _telefono = new();
    private readonly BotonApple _btnSandbox = new() { Text = "Sandbox", Variante = VarianteBoton.Primario, Width = 130, Height = 38 };
    private readonly BotonApple _btnProd = new() { Text = "Producción", Variante = VarianteBoton.Secundario, Width = 130, Height = 38 };
    private readonly HopeSwitch _swActivo = new();
    private string _ambiente = "sandbox";

    public UcConfigFactus(FactusService factus)
    {
        _factus = factus;
        ConstruirUi();
        Cargar();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    private void OnTema() { BackColor = Tema.P.Fondo; Estilo.TematizarSwitch(_swActivo); }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;
        BackColor = Tema.P.Fondo;

        var titulo = new Label { Text = "  Facturación Electrónica (DIAN · Factus)", Dock = DockStyle.Top, Height = 50, Font = Tema.Fuente(15f, FontStyle.Bold), ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, TextAlign = ContentAlignment.MiddleLeft };

        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20, 6, 20, 20), BackColor = Tema.P.Fondo };
        var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, BackColor = Tema.P.Fondo, Width = 560 };

        flow.Controls.Add(Campo("Endpoint (API)", _endpoint));
        flow.Controls.Add(Campo("Email", _email));
        flow.Controls.Add(Campo("Contraseña", _password, password: true));
        flow.Controls.Add(Campo("Client ID", _clientId));
        flow.Controls.Add(Campo("Client Secret", _clientSecret, password: true));

        var ambienteRow = new Panel { Width = 520, Height = 64, BackColor = Tema.P.Fondo, Margin = new Padding(0, 4, 0, 4) };
        ambienteRow.Controls.Add(new Label { Text = "AMBIENTE", AutoSize = false, Width = 520, Height = 18, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        _btnSandbox.Location = new Point(0, 22); _btnProd.Location = new Point(140, 22);
        _btnSandbox.Click += (_, _) => SetAmbiente("sandbox");
        _btnProd.Click += (_, _) => SetAmbiente("production");
        ambienteRow.Controls.Add(_btnSandbox); ambienteRow.Controls.Add(_btnProd);
        flow.Controls.Add(ambienteRow);

        var activoRow = new Panel { Width = 520, Height = 50, BackColor = Tema.P.Fondo, Margin = new Padding(0, 4, 0, 4) };
        activoRow.Controls.Add(new Label { Text = "Activar factura electrónica", AutoSize = false, Width = 300, Height = 30, Location = new Point(0, 10), ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(11f, FontStyle.Bold) });
        _swActivo.Size = new Size(50, 26); _swActivo.Location = new Point(320, 12); Estilo.TematizarSwitch(_swActivo);
        activoRow.Controls.Add(_swActivo);
        flow.Controls.Add(activoRow);

        flow.Controls.Add(SeparadorTitulo("Datos de la empresa"));
        flow.Controls.Add(Campo("NIT", _nit));
        flow.Controls.Add(Campo("Razón social", _razon));
        flow.Controls.Add(Campo("Dirección", _direccion));
        flow.Controls.Add(Campo("Teléfono", _telefono));

        var botones = new Panel { Width = 520, Height = 60, BackColor = Tema.P.Fondo, Margin = new Padding(0, 8, 0, 0) };
        var btnGuardar = new BotonApple { Text = "Guardar", Variante = VarianteBoton.Primario, Width = 160, Height = 48, Location = new Point(0, 6) };
        btnGuardar.Click += (_, _) => Guardar();
        var btnProbar = new BotonApple { Text = "Probar conexión", Variante = VarianteBoton.Secundario, Width = 180, Height = 48, Location = new Point(176, 6) };
        btnProbar.Click += async (_, _) => await Probar();
        botones.Controls.Add(btnGuardar); botones.Controls.Add(btnProbar);
        flow.Controls.Add(botones);

        scroll.Controls.Add(flow);
        Controls.Add(scroll);
        Controls.Add(titulo);
    }

    private Panel Campo(string etiqueta, CajaTexto caja, bool password = false)
    {
        var row = new Panel { Width = 520, Height = 66, BackColor = Tema.P.Fondo, Margin = new Padding(0, 2, 0, 2) };
        row.Controls.Add(new Label { Text = etiqueta.ToUpperInvariant(), AutoSize = false, Width = 520, Height = 18, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        caja.Location = new Point(0, 22); caja.Width = 520; caja.Height = 42;
        if (password) caja.UseSystemPasswordChar = true;
        row.Controls.Add(caja);
        return row;
    }

    private Label SeparadorTitulo(string texto) => new()
    {
        Text = texto, AutoSize = false, Width = 520, Height = 36, ForeColor = Tema.P.TextoPrimario,
        BackColor = Tema.P.Fondo, Font = Tema.Fuente(12f, FontStyle.Bold), TextAlign = ContentAlignment.BottomLeft, Margin = new Padding(0, 10, 0, 2)
    };

    private void SetAmbiente(string a)
    {
        _ambiente = a;
        _btnSandbox.Variante = a == "sandbox" ? VarianteBoton.Primario : VarianteBoton.Secundario;
        _btnProd.Variante = a == "production" ? VarianteBoton.Primario : VarianteBoton.Secundario;
        _btnSandbox.Invalidate(); _btnProd.Invalidate();
    }

    private void Cargar()
    {
        var cfg = _factus.ObtenerConfig();
        if (cfg == null) { _endpoint.Text = "https://sandbox.factus.com.co/api"; SetAmbiente("sandbox"); return; }
        _endpoint.Text = cfg.Endpoint; _email.Text = cfg.Email; _password.Text = cfg.Password;
        _clientId.Text = cfg.ClientId; _clientSecret.Text = cfg.ClientSecret;
        _nit.Text = cfg.Nit ?? ""; _razon.Text = cfg.RazonSocial ?? ""; _direccion.Text = cfg.Direccion ?? ""; _telefono.Text = cfg.Telefono ?? "";
        _swActivo.Checked = cfg.Activo;
        SetAmbiente(cfg.Ambiente);
    }

    private void Guardar()
    {
        _factus.GuardarConfig(new ConfiguracionFactus
        {
            Endpoint = _endpoint.Text.Trim(), Email = _email.Text.Trim(), Password = _password.Text,
            ClientId = _clientId.Text.Trim(), ClientSecret = _clientSecret.Text.Trim(), Ambiente = _ambiente,
            Activo = _swActivo.Checked, Nit = _nit.Text.Trim(), RazonSocial = _razon.Text.Trim(),
            Direccion = _direccion.Text.Trim(), Telefono = _telefono.Text.Trim()
        });
        MessageBox.Show("Configuración guardada.", "Factus", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task Probar()
    {
        Guardar();
        var (ok, mensaje) = await _factus.ProbarConexionAsync();
        MessageBox.Show(mensaje, "Probar conexión", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }
}

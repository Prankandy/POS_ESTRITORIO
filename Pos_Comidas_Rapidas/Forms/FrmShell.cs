using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using HopeSwitch = ReaLTaiizor.Controls.HopeSwitch;
using Pos.Services.Configuracion;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Ventana principal estilo Apple: barra superior limpia, navegación y switch de tema.</summary>
public sealed class FrmShell : Form
{
    private readonly SesionActual _sesion;
    private readonly ModulosService _modulos;
    private readonly ConfiguracionService _config;
    private readonly AuthService _auth;
    private readonly IServiceProvider _sp;

    private readonly BarraGradiente _barra = new() { Dock = DockStyle.Top, Height = 70 };
    private readonly FlowHeader _nav = new();
    private readonly Panel _contenido = new() { Dock = DockStyle.Fill };
    private readonly LabelHeader _lblMarca = new();
    private readonly LabelHeader _lblUsuario = new();
    private readonly HopeSwitch _switchTema = new();
    private string _rutaActual = "";

    public bool CerrarSesionSolicitado { get; private set; }

    public FrmShell(SesionActual sesion, ModulosService modulos, ConfiguracionService config, AuthService auth, IServiceProvider sp)
    {
        _sesion = sesion; _modulos = modulos; _config = config; _auth = auth; _sp = sp;
        ConstruirUi();
        AplicarTema();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    private void OnTema()
    {
        AplicarTema();
        ConstruirNavegacion();
        // La recreación del contenido se DIFIERE: si se dispusiera el control visible aquí (dentro del
        // despacho de Tema.Cambiado), su propio OnTema —que sigue en la lista de invocación del evento—
        // se ejecutaría sobre controles ya dispuestos (p.ej. un DataGridView) lanzando
        // "Cannot access a disposed object". BeginInvoke lo aplaza hasta que termine el despacho.
        if (IsHandleCreated && !IsDisposed) BeginInvoke(new Action(RecrearContenido));
        else RecrearContenido();
    }

    private void RecrearContenido()
    {
        if (IsDisposed) return;
        // recrea el contenido con la nueva paleta
        if (_rutaActual == "/pos") Navegar("/pos", "Punto de Venta");
        else if (_rutaActual is "/mesas" or "/configuracion/salones") Navegar(_rutaActual, "Mesas");
        else if (_rutaActual == "/cocina") Navegar("/cocina", "Cocina");
        else if (_rutaActual == "/insumos") Navegar("/insumos", "Insumos");
        else if (_rutaActual == "/recetas") Navegar("/recetas", "Recetas");
        else if (_rutaActual == "/historial") Navegar("/historial", "Historial");
        else if (_rutaActual == "/configuracion") Navegar("/configuracion", "Configuración");
        else if (_rutaActual is "/reportes" or "/") Navegar(_rutaActual, "Reportes");
        else if (_rutaActual == "/clientes") Navegar(_rutaActual, "Clientes");
        else if (_rutaActual is "/caja" or "/movimientos-caja") Navegar(_rutaActual, "Caja");
        else if (_rutaActual == "/historial-cierres") Navegar(_rutaActual, "Cierres");
        else if (_rutaActual == "/cuentas-por-cobrar") Navegar(_rutaActual, "CxC");
        else if (_rutaActual == "/compras-inventario") Navegar(_rutaActual, "Proveedores");
        else MostrarBienvenida();
        Refresh();
    }

    private void ConstruirUi()
    {
        var cfg = _config.Obtener();
        Text = $"Comidas Rápidas — {cfg.NombreNegocio}";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1180, 720);
        Font = Tema.Fuente(10.5f);

        _lblMarca.Text = "  " + cfg.NombreNegocio;
        _lblMarca.Font = Tema.Fuente(15f, FontStyle.Bold);
        _lblMarca.AutoSize = false;
        _lblMarca.Dock = DockStyle.Left;
        _lblMarca.Width = 250;
        _lblMarca.ForeColor = Color.White;
        _lblMarca.BackColor = Color.Transparent;
        _lblMarca.TextAlign = ContentAlignment.MiddleLeft;

        _nav.Dock = DockStyle.Fill;
        _nav.FlowDirection = FlowDirection.LeftToRight;
        _nav.WrapContents = false;
        _nav.BackColor = Color.Transparent;
        _nav.Padding = new Padding(8, 17, 8, 8);

        var derecha = new PanelHeader { Dock = DockStyle.Right, Width = 430 };

        _lblUsuario.Text = $"{_sesion.Usuario?.Nombre} · {_sesion.Rol}";
        _lblUsuario.Font = Tema.Fuente(10f, FontStyle.Bold);
        _lblUsuario.AutoSize = false;
        _lblUsuario.Dock = DockStyle.Fill;
        _lblUsuario.ForeColor = Color.White;
        _lblUsuario.BackColor = Color.Transparent;
        _lblUsuario.TextAlign = ContentAlignment.MiddleRight;
        _lblUsuario.Padding = new Padding(0, 0, 12, 0);

        var panelSwitch = new PanelHeader { Dock = DockStyle.Right, Width = 92 };
        var lblModo = new LabelHeader { Text = "🌙", AutoSize = false, Dock = DockStyle.Left, Width = 26, TextAlign = ContentAlignment.MiddleCenter, Font = Tema.Fuente(11f), ForeColor = Color.White };
        _switchTema.Size = new Size(50, 26);
        _switchTema.Location = new Point(32, 22);
        _switchTema.Checked = Tema.Oscuro;
        _switchTema.CheckedChanged += (_, _) => Tema.Establecer(_switchTema.Checked);
        Estilo.TematizarSwitch(_switchTema);
        panelSwitch.Controls.Add(_switchTema);
        panelSwitch.Controls.Add(lblModo);

        var btnSalir = new BotonNav { Text = "Cerrar sesión", Dock = DockStyle.Right, Width = 130, Margin = new Padding(8) };
        btnSalir.Click += (_, _) => { CerrarSesionSolicitado = true; _auth.CerrarSesion(); Close(); };

        derecha.Controls.Add(_lblUsuario);
        derecha.Controls.Add(btnSalir);
        derecha.Controls.Add(panelSwitch);

        _barra.Controls.Add(_nav);
        _barra.Controls.Add(derecha);
        _barra.Controls.Add(_lblMarca);

        Controls.Add(_contenido);
        Controls.Add(_barra);

        ConstruirNavegacion();
        MostrarBienvenida();
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _barra.Invalidate();           // BarraGradiente repinta el degradado
        _contenido.BackColor = Tema.P.Fondo;
        _lblMarca.ForeColor = Color.White;
        _lblUsuario.ForeColor = Color.White;
        Estilo.TematizarSwitch(_switchTema);
    }

    private void ConstruirNavegacion()
    {
        _nav.Controls.Clear();
        foreach (var modulo in _modulos.ConstruirMenu(_sesion))
        {
            var btn = new BotonNav
            {
                Text = modulo.Nombre, AutoSize = false, Height = 38,
                Width = Math.Max(84, TextRenderer.MeasureText(modulo.Nombre, Tema.Fuente(10.5f, FontStyle.Bold)).Width + 30),
                Margin = new Padding(2, 0, 2, 0)
            };

            var menu = new MenuApple();
            foreach (var item in modulo.Items)
            {
                var it = item;
                menu.Agregar(it.Titulo, it.Descripcion, (_, _) => Navegar(it.Ruta, it.Titulo));
            }
            btn.Click += (_, _) => menu.Show(btn, new Point(0, btn.Height + 4));
            _nav.Controls.Add(btn);
        }
    }

    /// <summary>Hook de prueba (smoke test): navega a una ruta para validar el ciclo de vida del contenido.</summary>
    internal void NavegarPrueba(string ruta) => Navegar(ruta, ruta);

    private void Navegar(string ruta, string titulo)
    {
        _rutaActual = ruta;
        switch (ruta)
        {
            case "/pos":
                SetContenido(_sp.GetRequiredService<UcPuntoVenta>());
                break;
            case "/mesas":
            case "/configuracion/salones":
                SetContenido(_sp.GetRequiredService<UcMesas>());
                break;
            case "/cocina":
                SetContenido(_sp.GetRequiredService<UcCocina>());
                break;
            case "/insumos":
                SetContenido(_sp.GetRequiredService<UcInsumos>());
                break;
            case "/recetas":
                SetContenido(_sp.GetRequiredService<UcRecetas>());
                break;
            case "/historial":
                SetContenido(_sp.GetRequiredService<UcHistorial>());
                break;
            case "/configuracion":
                SetContenido(_sp.GetRequiredService<UcConfiguracion>());
                break;
            case "/reportes":
            case "/":
                SetContenido(_sp.GetRequiredService<UcReportes>());
                break;
            case "/clientes":
                SetContenido(_sp.GetRequiredService<UcClientes>());
                break;
            case "/caja":
            case "/movimientos-caja":
                SetContenido(_sp.GetRequiredService<UcCaja>());
                break;
            case "/historial-cierres":
                SetContenido(_sp.GetRequiredService<UcHistorialCierres>());
                break;
            case "/cuentas-por-cobrar":
                SetContenido(_sp.GetRequiredService<UcCuentasPorCobrar>());
                break;
            case "/compras-inventario":
                SetContenido(_sp.GetRequiredService<UcProveedores>());
                break;
            case "/configuracion/factus":
                SetContenido(_sp.GetRequiredService<UcConfigFactus>());
                break;
            case "/resoluciones":
                SetContenido(_sp.GetRequiredService<UcResoluciones>());
                break;
            default:
                MostrarPlaceholder(titulo, ruta);
                break;
        }
    }

    private void MostrarBienvenida()
    {
        _rutaActual = "";
        var inicio = _sp.GetRequiredService<UcInicio>();
        inicio.Navegar += ruta => Navegar(ruta, ruta);
        SetContenido(inicio);
    }

    private void MostrarPlaceholder(string titulo, string ruta)
    {
        var lbl = new Label
        {
            Text = $"{titulo}\n\nPantalla en construcción ({ruta}).",
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            Font = Tema.Fuente(16f, FontStyle.Bold), ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo
        };
        SetContenido(lbl);
    }

    private void SetContenido(Control control)
    {
        _contenido.SuspendLayout();
        foreach (Control c in _contenido.Controls) c.Dispose();
        _contenido.Controls.Clear();
        control.Dock = DockStyle.Fill;
        _contenido.Controls.Add(control);
        _contenido.ResumeLayout();
    }
}

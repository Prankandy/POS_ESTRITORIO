using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos.Services.Caja;
using Pos.Services.Configuracion;
using Pos.Services.Impresion;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Pantalla de inicio (dashboard): bienvenida, accesos rápidos y resumen del día.</summary>
public sealed class UcInicio : UserControl
{
    private readonly ConfiguracionService _config;
    private readonly CajaService _caja;
    private readonly SesionActual _sesion;

    private readonly HeroPanel _hero = new() { Dock = DockStyle.Top, Height = 300 };
    private readonly Panel _resumen = new() { Dock = DockStyle.Top, AutoSize = false, Height = 150 };

    /// <summary>Solicita navegar a una ruta (la maneja el shell).</summary>
    public event Action<string>? Navegar;

    public UcInicio(ConfiguracionService config, CajaService caja, SesionActual sesion)
    {
        _config = config; _caja = caja; _sesion = sesion;
        ConstruirUi();
        AplicarTema();
        Recargar();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing) { if (disposing) Tema.Cambiado -= OnTema; base.Dispose(disposing); }
    private void OnTema() { AplicarTema(); Recargar(); }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(24, 20, 24, 20);
        AutoScroll = true;

        // Accesos rápidos (hijos del hero, fila inferior).
        BotonApple Acc(string txt, VarianteBoton v, string ruta, int x, int y, int w)
        {
            var b = new BotonApple { Text = txt, Variante = v, Location = new Point(x, y), Width = w, Height = 42, Radio = 21, Font = Tema.Fuente(10.5f, FontStyle.Bold) };
            b.Click += (_, _) => Navegar?.Invoke(ruta);
            return b;
        }
        _hero.Controls.Add(Acc("Ir a Facturar  →", VarianteBoton.Primario, "/pos", 44, 210, 180));
        _hero.Controls.Add(Acc("Historial de ventas", VarianteBoton.Secundario, "/historial", 236, 210, 180));
        _hero.Controls.Add(Acc("Mov. Caja", VarianteBoton.Secundario, "/movimientos-caja", 428, 210, 140));
        _hero.Controls.Add(Acc("Notas Crédito", VarianteBoton.Secundario, "/notas-credito", 44, 256, 180));

        Controls.Add(_resumen);
        Controls.Add(_hero);
    }

    private void Recargar()
    {
        var cfg = _config.Obtener();
        _hero.Titulo = "¡BIENVENID@!";
        _hero.Negocio = cfg.NombreNegocio;
        _hero.Subtitulo = "Bienvenido de vuelta a tu centro de control. Aquí está el resumen de tu operación hoy.";
        _hero.FechaNit = $"{Capitalizar(DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", new CultureInfo("es-CO")))}" +
                         (string.IsNullOrWhiteSpace(cfg.Nit) ? "" : $"     NIT: {cfg.Nit}");
        _hero.Iniciales = Iniciales(cfg.NombreNegocio);

        var apertura = _caja.AperturaActiva();
        _hero.CajaAbierta = apertura != null;
        _hero.EstadoTexto = apertura != null ? "Caja Abierta" : "Caja Cerrada";
        _hero.Invalidate();

        ConstruirResumen(apertura);
    }

    private void ConstruirResumen(Pos.Domain.Entities.AperturaCaja? apertura)
    {
        foreach (Control c in _resumen.Controls) c.Dispose();
        _resumen.Controls.Clear();

        if (apertura == null)
        {
            var aviso = new TarjetaPanel { Dock = DockStyle.Top, Height = 76, ConSombra = false, ConBorde = true, Padding = new Padding(20, 0, 20, 0) };
            var lbl = new Label
            {
                Text = "🕒   No hay caja abierta. Abre la caja para ver el resumen de ventas.",
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.P.Acento, BackColor = Tema.P.Superficie, Font = Tema.Fuente(11.5f, FontStyle.Bold)
            };
            aviso.Controls.Add(lbl);
            _resumen.Controls.Add(aviso);
            return;
        }

        var r = _caja.ResumenApertura(apertura.Id);
        var flow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Tema.P.Fondo };
        flow.Controls.Add(Kpi("Ventas de hoy", ReciboFormatter.Moneda(r.TotalVentas), Tema.P.Acento));
        flow.Controls.Add(Kpi("Facturas", r.CantidadFacturas.ToString(), Tema.P.TextoPrimario));
        flow.Controls.Add(Kpi("Efectivo esperado", ReciboFormatter.Moneda(r.EsperadoEfectivo), Tema.P.Exito));
        flow.Controls.Add(Kpi("Propinas", ReciboFormatter.Moneda(r.Propinas), Tema.P.TextoPrimario));
        _resumen.Controls.Add(flow);
    }

    private TarjetaPanel Kpi(string titulo, string valor, Color color)
    {
        var card = new TarjetaPanel { Width = 230, Height = 96, Margin = new Padding(0, 8, 12, 8), ConSombra = true, Padding = new Padding(16) };
        var cont = new Panel { Dock = DockStyle.Fill, BackColor = Tema.P.Superficie };
        cont.Controls.Add(new Label { Text = valor, Dock = DockStyle.Top, Height = 38, ForeColor = color, BackColor = Tema.P.Superficie, Font = Tema.Fuente(19f, FontStyle.Bold) });
        cont.Controls.Add(new Label { Text = titulo.ToUpperInvariant(), Dock = DockStyle.Top, Height = 18, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        card.Controls.Add(cont);
        return card;
    }

    private static string Iniciales(string nombre)
    {
        var palabras = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (palabras.Length == 0) return "POS";
        if (palabras.Length == 1) return palabras[0].Substring(0, Math.Min(2, palabras[0].Length)).ToUpperInvariant();
        return ("" + palabras[0][0] + palabras[1][0]).ToUpperInvariant();
    }

    private static string Capitalizar(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1);

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _resumen.BackColor = Tema.P.Fondo;
        foreach (Control c in _hero.Controls) c.BackColor = _hero.BackColor; // botones combinan con el hero
    }
}

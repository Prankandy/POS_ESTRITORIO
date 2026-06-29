using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos.Services.Catalogo;
using Pos.Services.Mesas;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>
/// Pantalla de cocina (KDS): muestra las comandas activas como tarjetas, filtrables por zona, con
/// tiempo transcurrido y avance de estado por ítem. Auto-refresco por timer.
/// </summary>
public sealed class UcCocina : UserControl
{
    private readonly ComandasService _comandas;
    private readonly MesasService _mesas;
    private readonly CatalogoService _catalogo;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 6000 };

    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 56 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly FlowLayoutPanel _tabs = new();
    private readonly FlowLayoutPanel _board = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(14) };
    private int? _zonaSel;

    public UcCocina(ComandasService comandas, MesasService mesas, CatalogoService catalogo)
    {
        _comandas = comandas;
        _mesas = mesas;
        _catalogo = catalogo;
        ConstruirUi();
        AplicarTema();
        Recargar();
        _timer.Tick += (_, _) => Recargar();
        Tema.Cambiado += OnTema;
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); _timer.Start(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _timer.Stop(); _timer.Dispose(); Tema.Cambiado -= OnTema; }
        base.Dispose(disposing);
    }

    private void OnTema() { AplicarTema(); Recargar(); }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;

        var titulo = new Label { Text = "  Cocina · Comandas en vivo", Dock = DockStyle.Left, Width = 320, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        _tabs.Dock = DockStyle.Fill; _tabs.FlowDirection = FlowDirection.LeftToRight; _tabs.WrapContents = false; _tabs.Padding = new Padding(8, 10, 0, 0);
        var btnRefrescar = new BotonApple { Text = "Refrescar", Variante = VarianteBoton.Secundario, Dock = DockStyle.Right, Width = 110, Margin = new Padding(8) };
        btnRefrescar.Click += (_, _) => Recargar();

        _toolbar.Controls.Add(_tabs);
        _toolbar.Controls.Add(btnRefrescar);
        _toolbar.Controls.Add(titulo);

        Controls.Add(_board);
        Controls.Add(_hairline);
        Controls.Add(_toolbar);
    }

    private void ConstruirTabs()
    {
        _tabs.Controls.Clear();
        _tabs.Controls.Add(TabZona("Todas", null));
        foreach (var z in _comandas.ZonasActivas())
            _tabs.Controls.Add(TabZona(z.Nombre, z.Id));
    }

    private BotonApple TabZona(string nombre, int? id)
    {
        var b = new BotonApple { Text = nombre, Height = 36, Width = Math.Max(96, TextRenderer.MeasureText(nombre, Tema.Fuente(11f, FontStyle.Bold)).Width + 28), Margin = new Padding(2, 0, 2, 0), Variante = id == _zonaSel ? VarianteBoton.Primario : VarianteBoton.Secundario };
        b.Click += (_, _) => { _zonaSel = id; Recargar(); };
        return b;
    }

    private void Recargar()
    {
        ConstruirTabs();
        _board.SuspendLayout();
        foreach (Control c in _board.Controls) c.Dispose();
        _board.Controls.Clear();

        var comandas = _comandas.ActivasGlobal();
        var mesas = _mesas.Todas().ToDictionary(m => m.Id, m => m.Nombre ?? $"Mesa {m.Numero}");
        var prodIds = comandas.SelectMany(c => c.Detalles).Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value).Distinct();
        var nombres = _catalogo.PorIds(prodIds).ToDictionary(p => p.Id, p => p.Nombre);

        int mostradas = 0;
        foreach (var c in comandas)
        {
            var dets = c.Detalles.Where(d => _zonaSel == null || d.ZonaCocinaId == _zonaSel).ToList();
            if (dets.Count == 0) continue;
            _board.Controls.Add(TarjetaComanda(c, dets, mesas.GetValueOrDefault(c.MesaId, $"Mesa {c.MesaId}"), nombres));
            mostradas++;
        }

        if (mostradas == 0)
        {
            _board.Controls.Add(new Label { Text = "No hay comandas pendientes.", AutoSize = true, ForeColor = Tema.P.TextoSecundario, Font = Tema.Fuente(13f), Margin = new Padding(8) });
        }
        _board.ResumeLayout();
    }

    private static Color ColorEstadoDetalle(string estado) => estado switch
    {
        EstadoDetalleComanda.Pendiente => Color.FromArgb(142, 142, 147),
        EstadoDetalleComanda.Preparando => Color.FromArgb(255, 149, 0),
        EstadoDetalleComanda.Listo => Color.FromArgb(52, 199, 89),
        EstadoDetalleComanda.Entregado => Color.FromArgb(99, 99, 102),
        _ => Color.Gray
    };

    private static string Etiqueta(string estado) => estado switch
    {
        EstadoDetalleComanda.Pendiente => "Pendiente",
        EstadoDetalleComanda.Preparando => "Preparando",
        EstadoDetalleComanda.Listo => "Listo",
        EstadoDetalleComanda.Entregado => "Entregado",
        _ => estado
    };

    private TarjetaPanel TarjetaComanda(Comanda c, List<DetalleComanda> dets, string mesa, Dictionary<int, string> nombres)
    {
        int alto = 12 + 30 + 22 + dets.Count * 34 + 12 + 44 + 16;
        var card = new TarjetaPanel { Width = 312, Height = alto, Margin = new Padding(8), ConSombra = true, Padding = new Padding(14) };

        var cont = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Tema.P.Superficie };

        double mins = (DateTime.Now - c.CreatedAt).TotalMinutes;
        Color colorTiempo = mins >= 10 ? Tema.P.Peligro : mins >= 5 ? Color.FromArgb(255, 149, 0) : Tema.P.TextoSecundario;

        cont.Controls.Add(new Label { Text = $"{c.NumeroComanda} · {mesa}", AutoSize = false, Width = 280, Height = 26, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(12.5f, FontStyle.Bold) });
        cont.Controls.Add(new Label { Text = $"⏱ {(int)mins} min  ·  {c.CreatedAt:HH:mm}", AutoSize = false, Width = 280, Height = 20, ForeColor = colorTiempo, BackColor = Tema.P.Superficie, Font = Tema.Fuente(9.5f, FontStyle.Bold) });

        foreach (var d in dets)
        {
            string nombre = d.ProductoId is int pid && nombres.TryGetValue(pid, out var n) ? n : "Producto";
            var item = new Label
            {
                Text = $"  {d.Cantidad}× {nombre}" + (string.IsNullOrWhiteSpace(d.Notas) ? "" : $"  · {d.Notas}") + $"   ({Etiqueta(d.Estado)})",
                AutoSize = false, Width = 280, Height = 30, Margin = new Padding(0, 3, 0, 0),
                BackColor = ColorEstadoDetalle(d.Estado), ForeColor = Color.White,
                Font = Tema.Fuente(10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand,
                Tag = d.Id
            };
            item.Click += (_, _) => { _comandas.AvanzarDetalle((int)item.Tag!); Recargar(); };
            cont.Controls.Add(item);
        }

        var btnListo = new BotonApple { Text = "Marcar todo listo", Variante = VarianteBoton.Exito, Width = 280, Height = 40, Margin = new Padding(0, 8, 0, 0) };
        btnListo.Click += (_, _) => { _comandas.MarcarComandaCompletada(c.Id); Recargar(); };
        cont.Controls.Add(btnListo);

        card.Controls.Add(cont);
        return card;
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        _tabs.BackColor = Tema.P.BarraSuperior;
        _board.BackColor = Tema.P.Fondo;
        foreach (Control c in _toolbar.Controls) if (c is Label l) { l.BackColor = Tema.P.BarraSuperior; l.ForeColor = Tema.P.TextoPrimario; }
    }
}

using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos.Services.Caja;
using Pos.Services.Impresion;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Gestión de caja: estado del turno, ingresos/egresos, arqueo y cierre, y movimientos.</summary>
public sealed class UcCaja : UserControl
{
    private readonly CajaService _caja;
    private readonly ImpresionService _impresion;
    private readonly SesionActual _sesion;

    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 54 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly FlowLayoutPanel _kpis = new() { Dock = DockStyle.Top, Height = 116, Padding = new Padding(16, 12, 16, 4) };
    private readonly FlowLayoutPanel _acciones = new() { Dock = DockStyle.Top, Height = 64, Padding = new Padding(16, 8, 16, 8) };
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };
    private readonly Label _lblEstado = new();
    private AperturaCaja? _apertura;

    public UcCaja(CajaService caja, ImpresionService impresion, SesionActual sesion)
    {
        _caja = caja; _impresion = impresion; _sesion = sesion;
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
        var titulo = new Label { Text = "  Caja", Dock = DockStyle.Left, Width = 120, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        _lblEstado.Dock = DockStyle.Left; _lblEstado.Width = 260; _lblEstado.TextAlign = ContentAlignment.MiddleLeft; _lblEstado.Font = Tema.Fuente(11f, FontStyle.Bold);
        _toolbar.Controls.Add(_lblEstado); _toolbar.Controls.Add(titulo);

        _kpis.FlowDirection = FlowDirection.LeftToRight; _kpis.WrapContents = false;
        _acciones.FlowDirection = FlowDirection.LeftToRight; _acciones.WrapContents = false;

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.RowHeadersVisible = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 30;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "tipo", HeaderText = "Tipo", FillWeight = 14 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "con", HeaderText = "Concepto", FillWeight = 46 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "mon", HeaderText = "Monto", FillWeight = 20, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "fec", HeaderText = "Fecha", FillWeight = 20 });
        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 16) };
        wrap.Controls.Add(_dgv);
        var lblMov = new Label { Text = "Movimientos del turno", Dock = DockStyle.Top, Height = 26, ForeColor = Tema.P.TextoSecundario, Font = Tema.Fuente(10f, FontStyle.Bold), Padding = new Padding(16, 4, 0, 0) };

        Controls.Add(wrap);
        Controls.Add(lblMov);
        Controls.Add(_acciones);
        Controls.Add(_kpis);
        Controls.Add(_hairline);
        Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        _apertura = _caja.AperturaActiva();
        _kpis.Controls.Clear();
        _acciones.Controls.Clear();

        if (_apertura == null)
        {
            _lblEstado.Text = "● Caja cerrada"; _lblEstado.ForeColor = Tema.P.Peligro;
            _kpis.Controls.Add(Kpi("Estado", "Cerrada", Tema.P.Peligro));
            var btnAbrir = new BotonApple { Text = "Abrir caja", Variante = VarianteBoton.Primario, Width = 160, Height = 46, Margin = new Padding(0, 0, 8, 0) };
            btnAbrir.Click += (_, _) => AbrirCaja();
            _acciones.Controls.Add(btnAbrir);
            _dgv.Rows.Clear();
            Estilo.TematizarGrid(_dgv);
            return;
        }

        var r = _caja.ResumenApertura(_apertura.Id);
        _lblEstado.Text = $"● Caja abierta · {_apertura.FechaApertura:dd/MM HH:mm}"; _lblEstado.ForeColor = Tema.P.Exito;
        _kpis.Controls.Add(Kpi("Base inicial", ReciboFormatter.Moneda(r.MontoInicial), Tema.P.TextoPrimario));
        _kpis.Controls.Add(Kpi("Ventas", ReciboFormatter.Moneda(r.TotalVentas), Tema.P.Acento));
        _kpis.Controls.Add(Kpi("Efectivo esperado", ReciboFormatter.Moneda(r.EsperadoEfectivo), Tema.P.Exito));
        _kpis.Controls.Add(Kpi("Facturas", r.CantidadFacturas.ToString(), Tema.P.TextoPrimario));

        var btnIngreso = new BotonApple { Text = "Ingreso", Variante = VarianteBoton.Secundario, Width = 130, Height = 46, Margin = new Padding(0, 0, 8, 0) };
        btnIngreso.Click += (_, _) => Movimiento(true);
        var btnEgreso = new BotonApple { Text = "Egreso", Variante = VarianteBoton.Secundario, Width = 130, Height = 46, Margin = new Padding(0, 0, 8, 0) };
        btnEgreso.Click += (_, _) => Movimiento(false);
        var btnCierre = new BotonApple { Text = "Arqueo y cierre", Variante = VarianteBoton.Peligro, Width = 180, Height = 46, Margin = new Padding(0, 0, 8, 0) };
        btnCierre.Click += (_, _) => Cerrar();
        _acciones.Controls.Add(btnIngreso); _acciones.Controls.Add(btnEgreso); _acciones.Controls.Add(btnCierre);

        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var m in _caja.MovimientosDe(_apertura.Id))
            _dgv.Rows.Add(m.Tipo == TipoMovimientoCaja.Ingreso ? "Ingreso" : "Egreso", m.Concepto,
                (m.Tipo == TipoMovimientoCaja.Egreso ? "-" : "") + ReciboFormatter.Moneda(m.Monto), m.CreatedAt.ToString("dd/MM HH:mm"));
    }

    private void AbrirCaja()
    {
        using var dlg = new FrmMonto("Abrir caja", "Monto inicial (base):");
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _caja.AbrirCaja(dlg.Valor, _sesion.Usuario?.Nombre ?? "admin");
        Recargar();
    }

    private void Movimiento(bool ingreso)
    {
        if (_apertura == null) return;
        using var dlg = new FrmMovimiento(ingreso);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _caja.RegistrarMovimiento(_apertura.Id, ingreso ? TipoMovimientoCaja.Ingreso : TipoMovimientoCaja.Egreso,
            dlg.Monto, dlg.Concepto, usuario: _sesion.Usuario?.Nombre);
        Recargar();
    }

    private void Cerrar()
    {
        if (_apertura == null) return;
        var r = _caja.ResumenApertura(_apertura.Id);
        using var dlg = new FrmArqueo(r.EsperadoEfectivo);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        var cierre = _caja.CerrarCaja(_apertura.Id, _sesion.Usuario?.Nombre ?? "admin", dlg.MontoContado, dlg.ArqueoJson);
        string destino;
        try { destino = _impresion.ImprimirCierre(cierre.Id); }
        catch (Exception ex) { destino = "(error impresión: " + ex.Message + ")"; }
        MessageBox.Show($"Caja cerrada.\n\nEsperado: {ReciboFormatter.Moneda(cierre.MontoEsperado ?? 0)}\nContado: {ReciboFormatter.Moneda(cierre.MontoFinal ?? 0)}\nDiferencia: {ReciboFormatter.Moneda(cierre.Diferencia ?? 0)}\nTiquete: {destino}",
            "Cierre de caja", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Recargar();
    }

    private TarjetaPanel Kpi(string titulo, string valor, Color colorValor)
    {
        var card = new TarjetaPanel { Width = 220, Height = 88, Margin = new Padding(6), ConSombra = true, Padding = new Padding(14) };
        var cont = new Panel { Dock = DockStyle.Fill, BackColor = Tema.P.Superficie };
        cont.Controls.Add(new Label { Text = valor, Dock = DockStyle.Top, Height = 36, ForeColor = colorValor, BackColor = Tema.P.Superficie, Font = Tema.Fuente(18f, FontStyle.Bold) });
        cont.Controls.Add(new Label { Text = titulo.ToUpperInvariant(), Dock = DockStyle.Top, Height = 18, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        card.Controls.Add(cont);
        return card;
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        _kpis.BackColor = Tema.P.Fondo; _acciones.BackColor = Tema.P.Fondo;
        foreach (Control c in _toolbar.Controls) if (c is Label l) l.BackColor = Tema.P.BarraSuperior;
        if (_dgv.Parent != null) _dgv.Parent.BackColor = Tema.P.Fondo;
    }
}

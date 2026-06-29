using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Impresion;
using Pos.Services.Ventas;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Modal de pago estilo Apple: medios de pago, multipago, pendiente y cambio.</summary>
public sealed class FrmMetodosPago : Form
{
    private readonly decimal _total;
    private readonly List<MetodoPago> _metodos;
    private readonly List<PagoInput> _pagos = new();

    private MetodoPago? _seleccionado;
    private readonly FlowLayoutPanel _panelMetodos = new();
    private readonly CajaTexto _txtMonto = new();
    private readonly ListView _lstPagos = new();
    private readonly Label _lblPagado = new();
    private readonly Label _lblPendiente = new();
    private readonly Label _lblCambio = new();
    private readonly BotonApple _btnConfirmar = new() { Text = "Confirmar venta", Variante = VarianteBoton.Exito };

    public IReadOnlyList<PagoInput> Pagos => _pagos;
    public decimal DineroRecibido { get; private set; }
    public decimal Cambio { get; private set; }

    public FrmMetodosPago(decimal total, List<MetodoPago> metodos)
    {
        _total = total;
        _metodos = metodos;
        _seleccionado = metodos.FirstOrDefault();
        ConstruirUi();
        Recalcular();
    }

    private void ConstruirUi()
    {
        Text = "Cobrar";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(820, 580);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        var lblTotal = new Label
        {
            Text = $"Total a pagar   {Money(_total)}", Dock = DockStyle.Top, Height = 64,
            Font = Tema.Fuente(20f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Tema.P.Acento, BackColor = Tema.P.Fondo
        };

        var izq = new Panel { Dock = DockStyle.Left, Width = 400, Padding = new Padding(16), BackColor = Tema.P.Fondo };

        _panelMetodos.Dock = DockStyle.Top;
        _panelMetodos.Height = 124;
        _panelMetodos.FlowDirection = FlowDirection.LeftToRight;
        _panelMetodos.WrapContents = true;
        _panelMetodos.BackColor = Tema.P.Fondo;
        foreach (var m in _metodos) _panelMetodos.Controls.Add(CrearBotonMetodo(m));

        _txtMonto.Dock = DockStyle.Top;
        _txtMonto.Font = Tema.Fuente(20f, FontStyle.Bold);
        _txtMonto.Height = 46;
        _txtMonto.Alineacion = HorizontalAlignment.Right;
        var montoWrap = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 6, 0, 4), BackColor = Tema.P.Fondo };
        montoWrap.Controls.Add(_txtMonto);

        var filaBotones = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Tema.P.Fondo };
        var btnExacto = new BotonApple { Text = "Exacto", Variante = VarianteBoton.Secundario, Dock = DockStyle.Left, Width = 120 };
        btnExacto.Click += (_, _) => _txtMonto.Text = Math.Max(0, Pendiente()).ToString("0", CultureInfo.InvariantCulture);
        var btnAgregar = new BotonApple { Text = "Agregar pago", Variante = VarianteBoton.Primario, Dock = DockStyle.Fill };
        btnAgregar.Click += (_, _) => AgregarPago();
        filaBotones.Controls.Add(btnAgregar);
        filaBotones.Controls.Add(btnExacto);

        var keypad = new UcNumericKeypad { Dock = DockStyle.Fill, Objetivo = _txtMonto };

        izq.Controls.Add(keypad);
        izq.Controls.Add(filaBotones);
        izq.Controls.Add(montoWrap);
        izq.Controls.Add(_panelMetodos);

        var der = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Tema.P.Fondo };

        _lstPagos.Dock = DockStyle.Fill;
        _lstPagos.View = View.Details;
        _lstPagos.FullRowSelect = true;
        _lstPagos.BackColor = Tema.P.Superficie;
        _lstPagos.ForeColor = Tema.P.TextoPrimario;
        _lstPagos.BorderStyle = BorderStyle.None;
        _lstPagos.Font = Tema.Fuente(10.5f);
        _lstPagos.Columns.Add("Método", 220);
        _lstPagos.Columns.Add("Monto", 120, HorizontalAlignment.Right);

        var btnQuitar = new BotonApple { Text = "Quitar pago seleccionado", Variante = VarianteBoton.Texto, Dock = DockStyle.Bottom, Height = 34 };
        btnQuitar.Click += (_, _) => QuitarPago();

        var totales = new Panel { Dock = DockStyle.Bottom, Height = 158, BackColor = Tema.P.Fondo };
        ConfigLabel(_lblPagado, "Pagado", 0);
        ConfigLabel(_lblPendiente, "Pendiente", 32);
        ConfigLabel(_lblCambio, "Cambio", 64);
        _btnConfirmar.Dock = DockStyle.Bottom;
        _btnConfirmar.Height = 56;
        _btnConfirmar.Font = Tema.Fuente(14f, FontStyle.Bold);
        _btnConfirmar.Click += (_, _) => Confirmar();
        totales.Controls.Add(_lblCambio);
        totales.Controls.Add(_lblPendiente);
        totales.Controls.Add(_lblPagado);
        totales.Controls.Add(_btnConfirmar);

        der.Controls.Add(_lstPagos);
        der.Controls.Add(btnQuitar);
        der.Controls.Add(totales);

        Controls.Add(der);
        Controls.Add(izq);
        Controls.Add(lblTotal);
    }

    private BotonApple CrearBotonMetodo(MetodoPago m)
    {
        var b = new BotonApple
        {
            Text = m.Nombre, Width = 178, Height = 52, Margin = new Padding(4),
            Variante = m == _seleccionado ? VarianteBoton.Primario : VarianteBoton.Secundario,
            Tag = m, Font = Tema.Fuente(11f, FontStyle.Bold)
        };
        b.Click += (_, _) =>
        {
            _seleccionado = m;
            foreach (Control c in _panelMetodos.Controls)
                if (c is BotonApple bb && bb.Tag is MetodoPago)
                {
                    bb.Variante = bb.Tag == _seleccionado ? VarianteBoton.Primario : VarianteBoton.Secundario;
                    bb.Invalidate();
                }
        };
        return b;
    }

    private void ConfigLabel(Label l, string prefijo, int y)
    {
        l.Tag = prefijo;
        l.Text = $"{prefijo}   $0";
        l.Location = new Point(2, y);
        l.AutoSize = false; l.Width = 380; l.Height = 28;
        l.BackColor = Tema.P.Fondo;
        l.ForeColor = Tema.P.TextoPrimario;
        l.Font = Tema.Fuente(13f, FontStyle.Bold);
    }

    private decimal MontoIngresado()
        => decimal.TryParse(_txtMonto.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private decimal Pagado() => _pagos.Sum(p => p.Monto);
    private decimal Pendiente() => _total - Pagado();

    private void AgregarPago()
    {
        if (_seleccionado == null) { MessageBox.Show("Seleccione un medio de pago."); return; }
        var monto = MontoIngresado();
        if (monto <= 0) { MessageBox.Show("Ingrese un monto válido."); return; }
        _pagos.Add(new PagoInput { MetodoPagoId = _seleccionado.Id, CodigoDian = _seleccionado.CodigoDian, Monto = monto });
        _lstPagos.Items.Add(new ListViewItem(new[] { _seleccionado.Nombre, Money(monto) }));
        _txtMonto.Text = "";
        Recalcular();
    }

    private void QuitarPago()
    {
        if (_lstPagos.SelectedItems.Count == 0) return;
        int idx = _lstPagos.SelectedItems[0].Index;
        _pagos.RemoveAt(idx);
        _lstPagos.Items.RemoveAt(idx);
        Recalcular();
    }

    private void Recalcular()
    {
        decimal pagado = Pagado();
        decimal pendiente = Pendiente();
        decimal cambio = Math.Max(0, pagado - _total);
        _lblPagado.Text = $"{_lblPagado.Tag}   {Money(pagado)}";
        _lblPendiente.Text = $"{_lblPendiente.Tag}   {Money(Math.Max(0, pendiente))}";
        _lblCambio.Text = $"{_lblCambio.Tag}   {Money(cambio)}";
        _lblPendiente.ForeColor = pendiente > 0 ? Tema.P.Peligro : Tema.P.Exito;
        _btnConfirmar.Enabled = pendiente <= 0;
    }

    private void Confirmar()
    {
        if (Pendiente() > 0) return;
        DineroRecibido = Pagado();
        Cambio = Math.Max(0, Pagado() - _total);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static string Money(decimal v) => ReciboFormatter.Moneda(v);
}

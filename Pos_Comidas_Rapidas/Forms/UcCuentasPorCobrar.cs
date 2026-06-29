using System.Drawing;
using System.Windows.Forms;
using Pos.Services.Compras;
using Pos.Services.Impresion;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Cuentas por cobrar (ventas a crédito): saldos pendientes y registro de abonos.</summary>
public sealed class UcCuentasPorCobrar : UserControl
{
    private readonly CxcService _cxc;
    private readonly SesionActual _sesion;

    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };
    private readonly Label _lblTotal = new();
    private List<CxcVista> _datos = new();

    public UcCuentasPorCobrar(CxcService cxc, SesionActual sesion)
    {
        _cxc = cxc;
        _sesion = sesion;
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
        var titulo = new Label { Text = "  Cuentas por Cobrar", Dock = DockStyle.Left, Width = 230, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        _lblTotal.Dock = DockStyle.Left; _lblTotal.Width = 280; _lblTotal.TextAlign = ContentAlignment.MiddleLeft; _lblTotal.Font = Tema.Fuente(11f, FontStyle.Bold);
        var botones = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 11, 12, 0) };
        var btnAbonar = new BotonApple { Text = "Registrar abono", Variante = VarianteBoton.Primario, Width = 160, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnAbonar.Click += (_, _) => Abonar();
        botones.Controls.Add(btnAbonar);
        _toolbar.Controls.Add(_lblTotal); _toolbar.Controls.Add(botones); _toolbar.Controls.Add(titulo);

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 32;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "f", HeaderText = "Factura", FillWeight = 16 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "c", HeaderText = "Cliente", FillWeight = 28 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "m", HeaderText = "Crédito", FillWeight = 16, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "s", HeaderText = "Saldo", FillWeight = 16, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "v", HeaderText = "Vence", FillWeight = 14 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "e", HeaderText = "Estado", FillWeight = 10 });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        wrap.Controls.Add(_dgv);
        Controls.Add(wrap); Controls.Add(_hairline); Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        _datos = _cxc.Listar(soloPendientes: true);
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var v in _datos)
        {
            int idx = _dgv.Rows.Add(v.Factura, v.Cliente, ReciboFormatter.Moneda(v.Cuenta.MontoCxc),
                ReciboFormatter.Moneda(v.Cuenta.SaldoPendiente), v.Cuenta.FechaVencimiento.ToString("dd/MM/yy"), v.Cuenta.Estado);
            if (v.Cuenta.FechaVencimiento < DateOnly.FromDateTime(DateTime.Today)) _dgv.Rows[idx].DefaultCellStyle.ForeColor = Tema.P.Peligro;
        }
        var total = _datos.Sum(v => v.Cuenta.SaldoPendiente);
        _lblTotal.Text = $"Pendiente total: {ReciboFormatter.Moneda(total)}";
        _lblTotal.ForeColor = total > 0 ? Tema.P.Peligro : Tema.P.Exito;
    }

    private void Abonar()
    {
        if (_dgv.SelectedRows.Count == 0) { MessageBox.Show("Selecciona una cuenta."); return; }
        var v = _datos[_dgv.SelectedRows[0].Index];
        using var dlg = new FrmMonto($"Abono — {v.Cliente}", $"Monto a abonar (saldo {ReciboFormatter.Moneda(v.Cuenta.SaldoPendiente)}):");
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Valor <= 0) return;
        try
        {
            _cxc.Abonar(v.Cuenta.Id, dlg.Valor, metodoPagoId: 1, usuarioId: _sesion.Usuario?.Id);
            Recargar();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        foreach (Control c in _toolbar.Controls) { if (c is Label l) l.BackColor = Tema.P.BarraSuperior; if (c is FlowLayoutPanel f) f.BackColor = Tema.P.BarraSuperior; }
        if (_dgv.Parent != null) _dgv.Parent.BackColor = Tema.P.Fondo;
    }
}

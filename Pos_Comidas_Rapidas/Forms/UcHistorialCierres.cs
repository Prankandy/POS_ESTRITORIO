using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Caja;
using Pos.Services.Impresion;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Historial de cierres de caja con reimpresión.</summary>
public sealed class UcHistorialCierres : UserControl
{
    private readonly CajaService _caja;
    private readonly ImpresionService _impresion;
    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };
    private List<CierreCaja> _datos = new();

    public UcHistorialCierres(CajaService caja, ImpresionService impresion)
    {
        _caja = caja; _impresion = impresion;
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
        var titulo = new Label { Text = "  Historial de Cierres", Dock = DockStyle.Left, Width = 260, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        var botones = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 11, 12, 0) };
        var btnReimp = new BotonApple { Text = "Reimprimir", Variante = VarianteBoton.Secundario, Width = 130, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnReimp.Click += (_, _) => Reimprimir();
        botones.Controls.Add(btnReimp);
        _toolbar.Controls.Add(titulo); _toolbar.Controls.Add(botones);

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 30;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "f", HeaderText = "Fecha", FillWeight = 18 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "u", HeaderText = "Cajero", FillWeight = 16 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "v", HeaderText = "Ventas", FillWeight = 16, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "e", HeaderText = "Esperado", FillWeight = 16, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "d", HeaderText = "Diferencia", FillWeight = 16, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "n", HeaderText = "Facturas", FillWeight = 10, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        wrap.Controls.Add(_dgv);
        Controls.Add(wrap); Controls.Add(_hairline); Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        _datos = _caja.ListarCierres();
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var c in _datos)
        {
            int idx = _dgv.Rows.Add(c.FechaCierre.ToString("dd/MM/yyyy HH:mm"), c.Usuario ?? "—",
                ReciboFormatter.Moneda(c.TotalVentas ?? 0), ReciboFormatter.Moneda(c.MontoEsperado ?? 0),
                ReciboFormatter.Moneda(c.Diferencia ?? 0), c.CantidadFacturas);
            if ((c.Diferencia ?? 0) != 0) _dgv.Rows[idx].Cells["d"].Style.ForeColor = Tema.P.Peligro;
        }
    }

    private void Reimprimir()
    {
        if (_dgv.SelectedRows.Count == 0) { MessageBox.Show("Selecciona un cierre."); return; }
        var c = _datos[_dgv.SelectedRows[0].Index];
        try { var dest = _impresion.ImprimirCierre(c.Id); MessageBox.Show($"Cierre enviado.\n{dest}", "Reimprimir", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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

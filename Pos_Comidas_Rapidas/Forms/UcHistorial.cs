using System.Drawing;
using System.Windows.Forms;
using Pos.Services.FacturacionElectronica;
using Pos.Services.Impresion;
using Pos.Services.Ventas;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Historial de ventas: lista de facturas, reimpresión y transmisión a la DIAN (Factus).</summary>
public sealed class UcHistorial : UserControl
{
    private readonly VentasConsultaService _ventas;
    private readonly ImpresionService _impresion;
    private readonly FactusService _factus;
    private readonly Pos.Services.Pdf.PdfService _pdf;

    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };
    private List<FacturaResumen> _datos = new();

    public UcHistorial(VentasConsultaService ventas, ImpresionService impresion, FactusService factus, Pos.Services.Pdf.PdfService pdf)
    {
        _ventas = ventas;
        _impresion = impresion;
        _factus = factus;
        _pdf = pdf;
        ConstruirUi();
        AplicarTema();
        Recargar();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    private void OnTema() { AplicarTema(); Recargar(); }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;
        var titulo = new Label { Text = "  Historial de Ventas", Dock = DockStyle.Left, Width = 260, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };

        var botones = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 11, 12, 0) };
        var btnPdf = new BotonApple { Text = "Factura PDF", Variante = VarianteBoton.Secundario, Width = 130, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnPdf.Click += (_, _) => ExportarPdf();
        var btnReimprimir = new BotonApple { Text = "Reimprimir", Variante = VarianteBoton.Secundario, Width = 120, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnReimprimir.Click += (_, _) => Reimprimir();
        var btnDian = new BotonApple { Text = "Transmitir DIAN", Variante = VarianteBoton.Primario, Width = 160, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnDian.Click += async (_, _) => await TransmitirDian();
        var btnRefrescar = new BotonApple { Text = "Refrescar", Variante = VarianteBoton.Texto, Width = 100, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnRefrescar.Click += (_, _) => Recargar();
        botones.Controls.Add(btnRefrescar);
        botones.Controls.Add(btnDian);
        botones.Controls.Add(btnReimprimir);
        botones.Controls.Add(btnPdf);

        _toolbar.Controls.Add(titulo);
        _toolbar.Controls.Add(botones);

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 32;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "num", HeaderText = "Factura", FillWeight = 16 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "fecha", HeaderText = "Fecha", FillWeight = 20 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "total", HeaderText = "Total", FillWeight = 16, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "estado", HeaderText = "Estado", FillWeight = 12 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "fe", HeaderText = "DIAN", FillWeight = 36 });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        wrap.Controls.Add(_dgv);
        Controls.Add(wrap);
        Controls.Add(_hairline);
        Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        _datos = _ventas.Recientes();
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var f in _datos)
        {
            string fe = !f.TieneFE ? "—"
                : f.Cufe != null ? $"✓ CUFE {Recorta(f.Cufe)}"
                : f.FEStatus == "error" ? "✗ Error" : (f.FEStatus ?? "pendiente");
            _dgv.Rows.Add(f.Numero, f.Fecha.ToString("dd/MM/yyyy HH:mm"), ReciboFormatter.Moneda(f.Total), f.Estado, fe);
        }
    }

    private static string Recorta(string s) => s.Length > 18 ? s.Substring(0, 18) + "…" : s;

    private FacturaResumen? Seleccionada()
    {
        if (_dgv.SelectedRows.Count == 0) { MessageBox.Show("Selecciona una factura."); return null; }
        return _datos[_dgv.SelectedRows[0].Index];
    }

    private void ExportarPdf()
    {
        var f = Seleccionada(); if (f == null) return;
        try
        {
            var pdf = _pdf.Factura(f.Id);
            Infraestructura.PdfHelper.GuardarYAbrir(pdf, $"factura_{f.Numero}.pdf");
        }
        catch (Exception ex) { MessageBox.Show("Error al generar el PDF:\n" + ex.Message, "PDF", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Reimprimir()
    {
        var f = Seleccionada(); if (f == null) return;
        try { var dest = _impresion.ImprimirFactura(f.Id); MessageBox.Show($"Tiquete enviado.\n{dest}", "Reimprimir", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show("Error al imprimir:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private async Task TransmitirDian()
    {
        var f = Seleccionada(); if (f == null) return;
        var cfg = _factus.ObtenerConfig();
        if (cfg == null || !cfg.Activo)
        {
            MessageBox.Show("La factura electrónica no está activada. Configúrala en PosBox → Configurar Factus.", "DIAN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var res = await _factus.TransmitirAsync(f.Id);
        MessageBox.Show(res.Exito ? $"Transmitida.\nCUFE: {res.Cufe}" : $"No se pudo transmitir:\n{res.Mensaje}",
            "Transmitir DIAN", MessageBoxButtons.OK, res.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        Recargar();
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        foreach (Control c in _toolbar.Controls)
        {
            if (c is Label l) l.BackColor = Tema.P.BarraSuperior;
            if (c is FlowLayoutPanel fp) fp.BackColor = Tema.P.BarraSuperior;
        }
        if (_dgv.Parent != null) _dgv.Parent.BackColor = Tema.P.Fondo;
    }
}

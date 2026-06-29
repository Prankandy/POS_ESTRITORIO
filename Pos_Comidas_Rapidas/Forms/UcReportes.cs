using System.Drawing;
using System.Windows.Forms;
using Pos.Services.Impresion;
using Pos.Services.Reportes;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Reportes de ventas: KPIs del periodo, productos más vendidos y ventas por método de pago.</summary>
public sealed class UcReportes : UserControl
{
    private readonly ReportesService _reportes;
    private readonly Pos.Services.Pdf.PdfService _pdf;

    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly FlowLayoutPanel _kpis = new() { Dock = DockStyle.Top, Height = 120, Padding = new Padding(16, 12, 16, 4) };
    private readonly DataGridView _dgvProductos = new() { Dock = DockStyle.Fill };
    private readonly DataGridView _dgvMetodos = new() { Dock = DockStyle.Fill };
    private readonly BotonApple _btnHoy = new() { Text = "Hoy", Variante = VarianteBoton.Primario, Width = 90, Height = 38 };
    private readonly BotonApple _btn7 = new() { Text = "7 días", Variante = VarianteBoton.Secundario, Width = 90, Height = 38 };
    private readonly BotonApple _btnMes = new() { Text = "Mes", Variante = VarianteBoton.Secundario, Width = 90, Height = 38 };
    private string _periodo = "hoy";

    public UcReportes(ReportesService reportes, Pos.Services.Pdf.PdfService pdf)
    {
        _reportes = reportes;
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
        var titulo = new Label { Text = "  Reportes", Dock = DockStyle.Left, Width = 160, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        var filtros = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 10, 12, 0) };
        _btnHoy.Click += (_, _) => SetPeriodo("hoy");
        _btn7.Click += (_, _) => SetPeriodo("semana");
        _btnMes.Click += (_, _) => SetPeriodo("mes");
        var btnPdf = new BotonApple { Text = "Exportar PDF", Variante = VarianteBoton.Primario, Width = 130, Height = 38, Margin = new Padding(16, 0, 0, 0) };
        btnPdf.Click += (_, _) => ExportarPdf();
        filtros.Controls.Add(_btnHoy); filtros.Controls.Add(_btn7); filtros.Controls.Add(_btnMes); filtros.Controls.Add(btnPdf);
        _toolbar.Controls.Add(titulo); _toolbar.Controls.Add(filtros);

        _kpis.FlowDirection = FlowDirection.LeftToRight; _kpis.WrapContents = false;

        // Cuerpo: dos grids (productos top | ventas por método)
        var cuerpo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(16, 4, 16, 16) };
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        var colProd = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 8, 0) };
        colProd.Controls.Add(_dgvProductos);
        colProd.Controls.Add(new Label { Text = "Productos más vendidos", Dock = DockStyle.Top, Height = 28, ForeColor = Tema.P.TextoSecundario, Font = Tema.Fuente(10f, FontStyle.Bold) });
        var colMet = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 0, 0) };
        colMet.Controls.Add(_dgvMetodos);
        colMet.Controls.Add(new Label { Text = "Ventas por método de pago", Dock = DockStyle.Top, Height = 28, ForeColor = Tema.P.TextoSecundario, Font = Tema.Fuente(10f, FontStyle.Bold) });
        cuerpo.Controls.Add(colProd, 0, 0);
        cuerpo.Controls.Add(colMet, 1, 0);

        ConfigGrid(_dgvProductos);
        _dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "p", HeaderText = "Producto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "c", HeaderText = "Cant.", Width = 70, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "t", HeaderText = "Total", Width = 110, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        ConfigGrid(_dgvMetodos);
        _dgvMetodos.Columns.Add(new DataGridViewTextBoxColumn { Name = "m", HeaderText = "Método", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _dgvMetodos.Columns.Add(new DataGridViewTextBoxColumn { Name = "t", HeaderText = "Total", Width = 120, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });

        Controls.Add(cuerpo);
        Controls.Add(_kpis);
        Controls.Add(_hairline);
        Controls.Add(_toolbar);
    }

    private void ConfigGrid(DataGridView dgv)
    {
        dgv.ReadOnly = true; dgv.AllowUserToAddRows = false; dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgv.RowTemplate.Height = 30;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
    }

    private void SetPeriodo(string p)
    {
        _periodo = p;
        _btnHoy.Variante = p == "hoy" ? VarianteBoton.Primario : VarianteBoton.Secundario;
        _btn7.Variante = p == "semana" ? VarianteBoton.Primario : VarianteBoton.Secundario;
        _btnMes.Variante = p == "mes" ? VarianteBoton.Primario : VarianteBoton.Secundario;
        _btnHoy.Invalidate(); _btn7.Invalidate(); _btnMes.Invalidate();
        Recargar();
    }

    private (DateTime desde, DateTime hasta) Rango()
    {
        var hoy = DateTime.Today;
        var manana = hoy.AddDays(1);
        return _periodo switch
        {
            "semana" => (hoy.AddDays(-6), manana),
            "mes" => (new DateTime(hoy.Year, hoy.Month, 1), manana),
            _ => (hoy, manana)
        };
    }

    private void ExportarPdf()
    {
        var (desde, hasta) = Rango();
        string label = _periodo switch { "semana" => "Últimos 7 días", "mes" => "Este mes", _ => "Hoy" };
        try
        {
            var pdf = _pdf.Reporte(desde, hasta, label);
            Infraestructura.PdfHelper.GuardarYAbrir(pdf, $"reporte_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }
        catch (Exception ex) { MessageBox.Show("Error al generar el PDF:\n" + ex.Message, "PDF", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Recargar()
    {
        var (desde, hasta) = Rango();
        var r = _reportes.Resumen(desde, hasta);

        _kpis.Controls.Clear();
        _kpis.Controls.Add(Kpi("Ventas", ReciboFormatter.Moneda(r.TotalVentas), Tema.P.Acento));
        _kpis.Controls.Add(Kpi("Facturas", r.CantidadFacturas.ToString(), Tema.P.TextoPrimario));
        _kpis.Controls.Add(Kpi("Ticket prom.", ReciboFormatter.Moneda(r.TicketPromedio), Tema.P.TextoPrimario));
        _kpis.Controls.Add(Kpi("Impuestos", ReciboFormatter.Moneda(r.TotalImpuestos), Tema.P.TextoPrimario));
        _kpis.Controls.Add(Kpi("Propinas", ReciboFormatter.Moneda(r.TotalPropinas), Tema.P.Exito));

        Estilo.TematizarGrid(_dgvProductos);
        _dgvProductos.Rows.Clear();
        foreach (var p in _reportes.ProductosMasVendidos(desde, hasta))
            _dgvProductos.Rows.Add(p.Nombre, p.Cantidad.ToString(), ReciboFormatter.Moneda(p.Total));

        Estilo.TematizarGrid(_dgvMetodos);
        _dgvMetodos.Rows.Clear();
        foreach (var m in _reportes.VentasPorMetodo(desde, hasta))
            _dgvMetodos.Rows.Add(m.Metodo, ReciboFormatter.Moneda(m.Total));
    }

    private TarjetaPanel Kpi(string titulo, string valor, Color colorValor)
    {
        var card = new TarjetaPanel { Width = 200, Height = 92, Margin = new Padding(6), ConSombra = true, Padding = new Padding(14) };
        var cont = new Panel { Dock = DockStyle.Fill, BackColor = Tema.P.Superficie };
        cont.Controls.Add(new Label { Text = valor, Dock = DockStyle.Top, Height = 38, ForeColor = colorValor, BackColor = Tema.P.Superficie, Font = Tema.Fuente(19f, FontStyle.Bold) });
        cont.Controls.Add(new Label { Text = titulo.ToUpperInvariant(), Dock = DockStyle.Top, Height = 18, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        card.Controls.Add(cont);
        return card;
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        _kpis.BackColor = Tema.P.Fondo;
        foreach (Control c in _toolbar.Controls)
        {
            if (c is Label l) l.BackColor = Tema.P.BarraSuperior;
            if (c is FlowLayoutPanel fp) fp.BackColor = Tema.P.BarraSuperior;
        }
    }
}

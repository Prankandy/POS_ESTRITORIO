using System.Drawing;
using System.Windows.Forms;
using Pos.Services.FacturacionElectronica;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Resoluciones de numeración DIAN: lista y alta.</summary>
public sealed class UcResoluciones : UserControl
{
    private readonly ResolucionesService _svc;
    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };

    public UcResoluciones(ResolucionesService svc)
    {
        _svc = svc;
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
        var titulo = new Label { Text = "  Resoluciones DIAN", Dock = DockStyle.Left, Width = 280, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        var btnNueva = new BotonApple { Text = "Nueva resolución", Variante = VarianteBoton.Primario, Dock = DockStyle.Right, Width = 180, Height = 38, Margin = new Padding(8) };
        btnNueva.Click += (_, _) => Nueva();
        _toolbar.Controls.Add(titulo);
        _toolbar.Controls.Add(btnNueva);

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 34;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "num", HeaderText = "Resolución", FillWeight = 24 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "pre", HeaderText = "Prefijo", FillWeight = 12 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "rango", HeaderText = "Rango", FillWeight = 18 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "actual", HeaderText = "Actual", FillWeight = 12 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "vig", HeaderText = "Vigencia", FillWeight = 22 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "estado", HeaderText = "Estado", FillWeight = 12 });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        wrap.Controls.Add(_dgv);
        Controls.Add(wrap);
        Controls.Add(_hairline);
        Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var r in _svc.Listar())
            _dgv.Rows.Add(r.NumeroResolucion, r.Prefijo, $"{r.RangoInicial}–{r.RangoFinal}", r.NumeroActual,
                $"{r.FechaVigenciaDesde:dd/MM/yy}–{r.FechaVigenciaHasta:dd/MM/yy}", r.Activa ? (r.EsElectronica ? "Electrónica" : "POS") : "Inactiva");
    }

    private void Nueva()
    {
        using var dlg = new FrmResolucion();
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _svc.Crear(dlg.NumeroResolucion, dlg.Prefijo, dlg.RangoInicial, dlg.RangoFinal, dlg.FechaResolucion, dlg.VigenciaDesde, dlg.VigenciaHasta, esElectronica: true);
        Recargar();
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        foreach (Control c in _toolbar.Controls) if (c is Label l) l.BackColor = Tema.P.BarraSuperior;
        if (_dgv.Parent != null) _dgv.Parent.BackColor = Tema.P.Fondo;
    }
}

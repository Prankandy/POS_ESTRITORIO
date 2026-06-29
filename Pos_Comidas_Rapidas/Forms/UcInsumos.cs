using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos.Services.Inventario;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Inventario de insumos: stock, entradas (costo promedio) y ajustes por conteo.</summary>
public sealed class UcInsumos : UserControl
{
    private readonly InsumosService _insumos;
    private readonly SesionActual _sesion;

    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };
    private readonly Label _lblResumen = new();
    private List<InsumoVista> _datos = new();

    public UcInsumos(InsumosService insumos, SesionActual sesion)
    {
        _insumos = insumos;
        _sesion = sesion;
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

        var titulo = new Label { Text = "  Insumos", Dock = DockStyle.Left, Width = 200, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        _lblResumen.Dock = DockStyle.Left; _lblResumen.Width = 280; _lblResumen.TextAlign = ContentAlignment.MiddleLeft; _lblResumen.Font = Tema.Fuente(10f, FontStyle.Bold);

        var botones = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 11, 12, 0) };
        var btnEntrada = new BotonApple { Text = "Entrada", Variante = VarianteBoton.Primario, Width = 110, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnEntrada.Click += (_, _) => Entrada();
        var btnAjuste = new BotonApple { Text = "Ajustar", Variante = VarianteBoton.Secundario, Width = 100, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnAjuste.Click += (_, _) => Ajustar();
        botones.Controls.Add(btnAjuste);
        botones.Controls.Add(btnEntrada);

        _toolbar.Controls.Add(_lblResumen);
        _toolbar.Controls.Add(botones);
        _toolbar.Controls.Add(titulo);

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 34;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "nombre", HeaderText = "Insumo", FillWeight = 26 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "cat", HeaderText = "Categoría", FillWeight = 16 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "stock", HeaderText = "Stock", FillWeight = 14, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "und", HeaderText = "Unidad", FillWeight = 10 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "min", HeaderText = "Mínimo", FillWeight = 12, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "costo", HeaderText = "Costo prom.", FillWeight = 12, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "estado", HeaderText = "Estado", FillWeight = 10 });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        wrap.Controls.Add(_dgv);

        Controls.Add(wrap);
        Controls.Add(_hairline);
        Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        _datos = _insumos.ListarConStock();
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var v in _datos)
        {
            int idx = _dgv.Rows.Add(
                v.Insumo.Nombre, v.Categoria,
                v.Insumo.StockActual.ToString("0.##", CultureInfo.InvariantCulture), v.Unidad,
                v.Insumo.StockMinimo.ToString("0.##", CultureInfo.InvariantCulture),
                v.Insumo.CostoPromedio.ToString("0.####", CultureInfo.InvariantCulture),
                v.Bajo ? "BAJO" : "OK");
            if (v.Bajo) _dgv.Rows[idx].DefaultCellStyle.ForeColor = Tema.P.Peligro;
        }
        int bajos = _datos.Count(d => d.Bajo);
        _lblResumen.Text = $"{_datos.Count} insumos · {bajos} bajo stock";
        _lblResumen.ForeColor = bajos > 0 ? Tema.P.Peligro : Tema.P.TextoSecundario;
    }

    private InsumoVista? Seleccionado()
    {
        if (_dgv.SelectedRows.Count == 0) { MessageBox.Show("Selecciona un insumo."); return null; }
        return _datos[_dgv.SelectedRows[0].Index];
    }

    private void Entrada()
    {
        var v = Seleccionado(); if (v == null) return;
        using var dlgCant = new FrmMonto($"Entrada — {v.Insumo.Nombre}", $"Cantidad a ingresar ({v.Unidad}):");
        if (dlgCant.ShowDialog(this) != DialogResult.OK || dlgCant.Valor <= 0) return;
        using var dlgCosto = new FrmMonto("Costo unitario", "Costo unitario (opcional):");
        decimal costo = dlgCosto.ShowDialog(this) == DialogResult.OK ? dlgCosto.Valor : v.Insumo.CostoPromedio;
        _insumos.RegistrarEntrada(v.Insumo.Id, dlgCant.Valor, costo, _sesion.Usuario?.Id);
        Recargar();
    }

    private void Ajustar()
    {
        var v = Seleccionado(); if (v == null) return;
        using var dlg = new FrmMonto($"Ajuste — {v.Insumo.Nombre}", $"Nuevo stock real ({v.Unidad}):");
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _insumos.Ajustar(v.Insumo.Id, dlg.Valor, _sesion.Usuario?.Id);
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
            if (c is FlowLayoutPanel f) f.BackColor = Tema.P.BarraSuperior;
        }
        if (_dgv.Parent != null) _dgv.Parent.BackColor = Tema.P.Fondo;
    }
}

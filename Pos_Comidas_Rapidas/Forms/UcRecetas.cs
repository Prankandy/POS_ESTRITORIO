using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Catalogo;
using Pos.Services.Inventario;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Editor de recetas (BOM): asocia insumos y cantidades a un producto de venta.</summary>
public sealed class UcRecetas : UserControl
{
    private readonly CatalogoService _catalogo;
    private readonly RecetaService _recetas;
    private readonly InsumosService _insumosSvc;

    private readonly FlowLayoutPanel _productos = new();
    private readonly Panel _editor = new() { Dock = DockStyle.Fill };
    private readonly CajaTexto _rendimiento = new();
    private readonly DataGridView _dgv = new();
    private readonly Label _lblProducto = new();

    private Producto? _sel;
    private readonly List<RecetaInsumo> _items = new();
    private List<Insumo> _insumos = new();
    private Dictionary<int, string> _nombresInsumo = new();
    private Dictionary<int, string> _unidades = new();

    public UcRecetas(CatalogoService catalogo, RecetaService recetas, InsumosService insumosSvc)
    {
        _catalogo = catalogo;
        _recetas = recetas;
        _insumosSvc = insumosSvc;
        ConstruirUi();
        AplicarTema();
        CargarDatos();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    private void OnTema() { AplicarTema(); CargarProductos(); RefrescarGrid(); }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Izquierda: productos
        var izq = new Panel { Dock = DockStyle.Fill };
        var tituloProd = new Label { Text = "  Productos", Dock = DockStyle.Top, Height = 40, Font = Tema.Fuente(12f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        _productos.Dock = DockStyle.Fill; _productos.FlowDirection = FlowDirection.TopDown; _productos.WrapContents = false; _productos.AutoScroll = true; _productos.Padding = new Padding(10);
        izq.Controls.Add(_productos); izq.Controls.Add(tituloProd);

        // Derecha: editor
        _lblProducto.Dock = DockStyle.Top; _lblProducto.Height = 44; _lblProducto.Font = Tema.Fuente(14f, FontStyle.Bold); _lblProducto.TextAlign = ContentAlignment.MiddleLeft; _lblProducto.Padding = new Padding(16, 0, 0, 0);

        var barra = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(16, 8, 16, 8) };
        var lblRend = new Label { Text = "Rendimiento (porciones):", Dock = DockStyle.Left, Width = 180, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(10.5f, FontStyle.Bold) };
        _rendimiento.Dock = DockStyle.Left; _rendimiento.Width = 90; _rendimiento.Height = 40; _rendimiento.Text = "1";
        barra.Controls.Add(_rendimiento); barra.Controls.Add(lblRend);

        var acciones = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(16, 8, 16, 12) };
        var btnGuardar = new BotonApple { Text = "Guardar receta", Variante = VarianteBoton.Exito, Dock = DockStyle.Right, Width = 170, Height = 44 };
        btnGuardar.Click += (_, _) => Guardar();
        var btnAgregar = new BotonApple { Text = "+ Insumo", Variante = VarianteBoton.Primario, Dock = DockStyle.Left, Width = 130, Height = 44 };
        btnAgregar.Click += (_, _) => AgregarInsumo();
        var btnQuitar = new BotonApple { Text = "Quitar", Variante = VarianteBoton.Secundario, Dock = DockStyle.Left, Width = 110, Height = 44, Margin = new Padding(8, 0, 0, 0) };
        btnQuitar.Click += (_, _) => QuitarInsumo();
        acciones.Controls.Add(btnGuardar); acciones.Controls.Add(btnQuitar); acciones.Controls.Add(btnAgregar);

        _dgv.Dock = DockStyle.Fill; _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 34;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "insumo", HeaderText = "Insumo", FillWeight = 50 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "cant", HeaderText = "Cantidad", FillWeight = 30, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "und", HeaderText = "Unidad", FillWeight = 20 });
        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 4, 16, 4) };
        gridWrap.Controls.Add(_dgv);

        _editor.Controls.Add(gridWrap);
        _editor.Controls.Add(acciones);
        _editor.Controls.Add(barra);
        _editor.Controls.Add(_lblProducto);

        root.Controls.Add(izq, 0, 0);
        root.Controls.Add(_editor, 1, 0);
        Controls.Add(root);
        MostrarEditor(false);
    }

    private void CargarDatos()
    {
        _insumos = _insumosSvc.InsumosActivos();
        _nombresInsumo = _insumos.ToDictionary(i => i.Id, i => i.Nombre);
        _unidades = _insumosSvc.Unidades().ToDictionary(u => u.Id, u => u.Codigo);
        CargarProductos();
    }

    private void CargarProductos()
    {
        _productos.Controls.Clear();
        foreach (var p in _catalogo.ProductosPorCategoria(null))
        {
            var prod = p;
            var b = new BotonApple
            {
                Text = p.Nombre, Width = 210, Height = 42, Margin = new Padding(2),
                Variante = _sel?.Id == p.Id ? VarianteBoton.Primario : VarianteBoton.Secundario,
                TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(10.5f, FontStyle.Bold)
            };
            b.Click += (_, _) => Seleccionar(prod);
            _productos.Controls.Add(b);
        }
    }

    private void Seleccionar(Producto p)
    {
        _sel = p;
        _items.Clear();
        var receta = _recetas.ObtenerPorProducto(p.Id);
        _rendimiento.Text = (receta?.Rendimiento ?? 1).ToString();
        if (receta != null) _items.AddRange(receta.Insumos);
        _lblProducto.Text = $"Receta · {p.Nombre}";
        MostrarEditor(true);
        CargarProductos();
        RefrescarGrid();
    }

    private void MostrarEditor(bool visible)
    {
        foreach (Control c in _editor.Controls) c.Visible = visible;
        if (!visible)
        {
            _lblProducto.Visible = true;
            _lblProducto.Text = "Selecciona un producto para editar su receta";
        }
    }

    private void RefrescarGrid()
    {
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var ri in _items)
            _dgv.Rows.Add(_nombresInsumo.GetValueOrDefault(ri.InsumoId, $"#{ri.InsumoId}"),
                ri.Cantidad.ToString("0.####", CultureInfo.InvariantCulture),
                _unidades.GetValueOrDefault(ri.UnidadMedidaId, ""));
    }

    private void AgregarInsumo()
    {
        if (_sel == null) return;
        using var dlg = new FrmInsumoReceta(_insumos, _unidades);
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.InsumoSeleccionado == null) return;
        var ins = dlg.InsumoSeleccionado;
        var existente = _items.FirstOrDefault(x => x.InsumoId == ins.Id);
        if (existente != null) existente.Cantidad = dlg.Cantidad;
        else _items.Add(new RecetaInsumo { InsumoId = ins.Id, Cantidad = dlg.Cantidad, UnidadMedidaId = ins.UnidadMedidaId });
        RefrescarGrid();
    }

    private void QuitarInsumo()
    {
        if (_dgv.SelectedRows.Count == 0) return;
        int idx = _dgv.SelectedRows[0].Index;
        if (idx >= 0 && idx < _items.Count) { _items.RemoveAt(idx); RefrescarGrid(); }
    }

    private void Guardar()
    {
        if (_sel == null) return;
        if (_items.Count == 0) { MessageBox.Show("Agrega al menos un insumo a la receta."); return; }
        int rend = int.TryParse(_rendimiento.Text, out var r) ? r : 1;
        _recetas.Guardar(_sel.Id, _sel.Nombre, rend, _items.ToList());
        MessageBox.Show($"Receta de {_sel.Nombre} guardada.", "Recetas", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _editor.BackColor = Tema.P.Fondo;
        _productos.BackColor = Tema.P.Fondo;
        _lblProducto.BackColor = Tema.P.Fondo; _lblProducto.ForeColor = Tema.P.TextoPrimario;
        foreach (Control c in _editor.Controls)
        {
            if (c is Panel p) { p.BackColor = Tema.P.Fondo; foreach (Control cc in p.Controls) if (cc is Label l) l.BackColor = Tema.P.Fondo; }
        }
    }
}

using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Catalogo;
using Pos.Services.Impresion;
using Pos.Services.Mesas;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Toma de pedido (comanda) para una mesa: catálogo + nueva orden + comandas activas.</summary>
public sealed class FrmComandar : Form
{
    private sealed class ItemNuevo { public Producto Producto = null!; public int Cantidad; public string? Notas; }

    private readonly Mesa _mesa;
    private readonly CatalogoService _catalogo;
    private readonly ComandasService _comandas;
    private readonly ImpresionService _impresion;
    private readonly SesionActual _sesion;

    private readonly List<ItemNuevo> _nueva = new();
    private int? _categoriaSel;

    private readonly FlowLayoutPanel _cats = new();
    private readonly FlowLayoutPanel _prods = new();
    private readonly DataGridView _dgvNueva = new();
    private readonly DataGridView _dgvActivas = new();
    private readonly CajaTexto _notas = new();
    private readonly Label _lblTotalNueva = new();
    private readonly Label _lblTotalMesa = new();

    public FrmComandar(Mesa mesa, CatalogoService catalogo, ComandasService comandas, ImpresionService impresion, SesionActual sesion)
    {
        _mesa = mesa;
        _catalogo = catalogo;
        _comandas = comandas;
        _impresion = impresion;
        _sesion = sesion;
        ConstruirUi();
        CargarCategorias();
        CargarProductos(null);
        CargarActivas();
        RefrescarNueva();
    }

    private void ConstruirUi()
    {
        Text = $"Comanda — {_mesa.Nombre ?? "Mesa " + _mesa.Numero}";
        StartPosition = FormStartPosition.CenterParent;
        WindowState = FormWindowState.Maximized;
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Tema.P.BarraSuperior };
        var lblT = new Label { Text = $"  Mesa {_mesa.Numero} · Tomar pedido", Dock = DockStyle.Left, Width = 420, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.BarraSuperior, Font = Tema.Fuente(14f, FontStyle.Bold) };
        var btnCerrar = new BotonApple { Text = "Cerrar", Variante = VarianteBoton.Secundario, Dock = DockStyle.Right, Width = 120, Margin = new Padding(8) };
        btnCerrar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        header.Controls.Add(lblT);
        header.Controls.Add(btnCerrar);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440));

        _cats.Dock = DockStyle.Fill; _cats.FlowDirection = FlowDirection.TopDown; _cats.WrapContents = false; _cats.AutoScroll = true; _cats.Padding = new Padding(12, 14, 6, 12); _cats.BackColor = Tema.P.Fondo;
        _prods.Dock = DockStyle.Fill; _prods.FlowDirection = FlowDirection.LeftToRight; _prods.WrapContents = true; _prods.AutoScroll = true; _prods.Padding = new Padding(12); _prods.BackColor = Tema.P.Fondo;

        var derecha = new Panel { Dock = DockStyle.Fill, BackColor = Tema.P.Superficie };

        // Comandas ya enviadas (cuenta actual de la mesa)
        var hdrAct = new Label { Text = "Pedido actual de la mesa", Dock = DockStyle.Top, Height = 30, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(10f, FontStyle.Bold), Padding = new Padding(14, 6, 0, 0) };
        ConfigGrid(_dgvActivas, alturaFila: 32); _dgvActivas.Dock = DockStyle.Top; _dgvActivas.Height = 150;
        _dgvActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "p", HeaderText = "Producto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _dgvActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "c", HeaderText = "Cant", Width = 50 });
        _dgvActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "s", HeaderText = "Subtotal", Width = 90 });
        _lblTotalMesa.Dock = DockStyle.Top; _lblTotalMesa.Height = 28; _lblTotalMesa.TextAlign = ContentAlignment.MiddleRight; _lblTotalMesa.Padding = new Padding(0, 0, 16, 0); _lblTotalMesa.ForeColor = Tema.P.TextoPrimario; _lblTotalMesa.BackColor = Tema.P.Superficie; _lblTotalMesa.Font = Tema.Fuente(11f, FontStyle.Bold);

        // Nueva orden
        var hdrNew = new Label { Text = "Nueva orden", Dock = DockStyle.Top, Height = 30, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(10f, FontStyle.Bold), Padding = new Padding(14, 6, 0, 0) };
        ConfigGrid(_dgvNueva, alturaFila: 36); _dgvNueva.Dock = DockStyle.Fill;
        _dgvNueva.Columns.Add(new DataGridViewTextBoxColumn { Name = "prod", HeaderText = "Producto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _dgvNueva.Columns.Add(new DataGridViewTextBoxColumn { Name = "cant", HeaderText = "Cant", Width = 46 });
        _dgvNueva.Columns.Add(new DataGridViewButtonColumn { Name = "menos", HeaderText = "", Text = "−", UseColumnTextForButtonValue = true, Width = 34, FlatStyle = FlatStyle.Flat });
        _dgvNueva.Columns.Add(new DataGridViewButtonColumn { Name = "mas", HeaderText = "", Text = "+", UseColumnTextForButtonValue = true, Width = 34, FlatStyle = FlatStyle.Flat });
        _dgvNueva.Columns.Add(new DataGridViewButtonColumn { Name = "quitar", HeaderText = "", Text = "✕", UseColumnTextForButtonValue = true, Width = 34, FlatStyle = FlatStyle.Flat });
        _dgvNueva.CellContentClick += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= _nueva.Count) return;
            var it = _nueva[e.RowIndex];
            string col = _dgvNueva.Columns[e.ColumnIndex].Name;
            if (col == "menos") { it.Cantidad--; if (it.Cantidad <= 0) _nueva.RemoveAt(e.RowIndex); }
            else if (col == "mas") it.Cantidad++;
            else if (col == "quitar") _nueva.RemoveAt(e.RowIndex);
            else return;
            RefrescarNueva();
        };

        var pie = new Panel { Dock = DockStyle.Bottom, Height = 150, Padding = new Padding(14, 6, 14, 12), BackColor = Tema.P.Superficie };
        _notas.Dock = DockStyle.Top; _notas.Height = 40; _notas.Hint = "Notas generales (opcional)";
        _lblTotalNueva.Dock = DockStyle.Top; _lblTotalNueva.Height = 32; _lblTotalNueva.TextAlign = ContentAlignment.MiddleRight; _lblTotalNueva.ForeColor = Tema.P.TextoPrimario; _lblTotalNueva.BackColor = Tema.P.Superficie; _lblTotalNueva.Font = Tema.Fuente(13f, FontStyle.Bold);
        var btnEnviar = new BotonApple { Text = "Enviar Comanda", Variante = VarianteBoton.Exito, Dock = DockStyle.Bottom, Height = 54, Font = Tema.Fuente(14f, FontStyle.Bold) };
        btnEnviar.Click += (_, _) => Enviar();
        pie.Controls.Add(_lblTotalNueva);
        pie.Controls.Add(_notas);
        pie.Controls.Add(btnEnviar);

        derecha.Controls.Add(_dgvNueva);
        derecha.Controls.Add(hdrNew);
        derecha.Controls.Add(_lblTotalMesa);
        derecha.Controls.Add(_dgvActivas);
        derecha.Controls.Add(hdrAct);
        derecha.Controls.Add(pie);

        var centro = new Panel { Dock = DockStyle.Fill, BackColor = Tema.P.Fondo };
        centro.Controls.Add(_prods);

        root.Controls.Add(_cats, 0, 0);
        root.Controls.Add(centro, 1, 0);
        root.Controls.Add(derecha, 2, 0);

        Controls.Add(root);
        Controls.Add(header);
    }

    private void ConfigGrid(DataGridView dgv, int alturaFila)
    {
        dgv.AllowUserToAddRows = false; dgv.ReadOnly = true; dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dgv.RowTemplate.Height = alturaFila;
        Estilo.TematizarGrid(dgv);
    }

    private void CargarCategorias()
    {
        _cats.Controls.Clear();
        _cats.Controls.Add(BtnCat("Todas", null));
        foreach (var c in _catalogo.CategoriasActivas()) _cats.Controls.Add(BtnCat(c.Nombre, c.Id));
    }

    private BotonApple BtnCat(string nombre, int? id)
    {
        var b = new BotonApple { Text = nombre, Width = 150, Height = 46, Margin = new Padding(2), Variante = id == _categoriaSel ? VarianteBoton.Primario : VarianteBoton.Secundario, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(11f, FontStyle.Bold) };
        b.Click += (_, _) => { _categoriaSel = id; CargarCategorias(); CargarProductos(id); };
        return b;
    }

    private void CargarProductos(int? catId)
    {
        _prods.Controls.Clear();
        foreach (var p in _catalogo.ProductosPorCategoria(catId))
        {
            var card = new BotonCard { Width = 150, Height = 92, Margin = new Padding(6), Titulo = p.Nombre, Subtitulo = ReciboFormatter.Moneda(p.Precio) };
            var prod = p;
            card.Click += (_, _) => Agregar(prod);
            _prods.Controls.Add(card);
        }
    }

    private void Agregar(Producto p)
    {
        var e = _nueva.FirstOrDefault(x => x.Producto.Id == p.Id);
        if (e != null) e.Cantidad++;
        else _nueva.Add(new ItemNuevo { Producto = p, Cantidad = 1 });
        RefrescarNueva();
    }

    private void RefrescarNueva()
    {
        _dgvNueva.Rows.Clear();
        decimal total = 0;
        foreach (var it in _nueva)
        {
            total += it.Producto.Precio * it.Cantidad;
            _dgvNueva.Rows.Add(it.Producto.Nombre, it.Cantidad.ToString(), "−", "+", "✕");
        }
        _lblTotalNueva.Text = $"Nueva orden:  {ReciboFormatter.Moneda(total)}";
    }

    private void CargarActivas()
    {
        _dgvActivas.Rows.Clear();
        var detalles = _comandas.DetallesActivosPorMesa(_mesa.Id);
        var prods = _catalogo.PorIds(detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value))
            .ToDictionary(p => p.Id, p => p.Nombre);
        decimal total = 0;
        foreach (var d in detalles)
        {
            total += d.Subtotal;
            string nombre = d.ProductoId is int pid && prods.TryGetValue(pid, out var n) ? n : "Producto";
            _dgvActivas.Rows.Add(nombre, d.Cantidad.ToString(), ReciboFormatter.Moneda(d.Subtotal));
        }
        _lblTotalMesa.Text = $"Total mesa:  {ReciboFormatter.Moneda(total)}";
    }

    private void Enviar()
    {
        if (_nueva.Count == 0) { MessageBox.Show("Agrega productos a la orden."); return; }
        var items = _nueva.Select(it => new ItemComandaInput(it.Producto.Id, null, it.Cantidad, it.Producto.Precio, it.Notas)).ToList();
        try
        {
            var comanda = _comandas.CrearComanda(_mesa.Id, string.IsNullOrWhiteSpace(_notas.Text) ? null : _notas.Text.Trim(), items, _sesion.Usuario?.Nombre);
            string impreso;
            try { impreso = _impresion.ImprimirComanda(comanda.Id); }
            catch (Exception ei) { impreso = "(error impresión: " + ei.Message + ")"; }
            _nueva.Clear();
            _notas.Text = "";
            RefrescarNueva();
            CargarActivas();
            MessageBox.Show($"Comanda {comanda.NumeroComanda} enviada a cocina.\nTiquete: {impreso}", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo enviar la comanda:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

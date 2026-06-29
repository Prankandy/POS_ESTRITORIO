using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos.Services.Caja;
using Pos.Services.Catalogo;
using Pos.Services.Configuracion;
using Pos.Services.Impresion;
using Pos.Services.Seguridad;
using Pos.Services.Ventas;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Punto de venta (mostrador) con estética Apple: tarjetas de producto, carrito y cobro.</summary>
public sealed class UcPuntoVenta : UserControl
{
    private readonly CatalogoService _catalogo;
    private readonly CajaService _caja;
    private readonly FacturacionService _facturacion;
    private readonly ImpresionService _impresion;
    private readonly ConfiguracionService _config;
    private readonly Pos.Services.Clientes.ClientesService _clientes;
    private readonly SesionActual _sesion;

    private readonly List<CartItemInput> _carrito = new();
    private Cliente? _clienteSel;
    private readonly BotonApple _btnCliente = new() { Text = "Cliente: Consumidor Final", Variante = VarianteBoton.Secundario };

    private readonly FlowLayoutPanel _panelCategorias = new();
    private readonly FlowLayoutPanel _panelProductos = new();
    private readonly CajaTexto _txtBusqueda = new();
    private readonly Panel _carritoPanel = new();
    private readonly Panel _centro = new();
    private readonly DataGridView _dgv = new();
    private readonly Label _lblTotales = new();
    private readonly Label _lblCajaEstado = new();
    private readonly BotonApple _btnCobrar = new() { Text = "COBRAR", Variante = VarianteBoton.Exito };
    private int? _categoriaSel;

    public UcPuntoVenta(CatalogoService catalogo, CajaService caja, FacturacionService facturacion,
        ImpresionService impresion, ConfiguracionService config, Pos.Services.Clientes.ClientesService clientes, SesionActual sesion)
    {
        _catalogo = catalogo; _caja = caja; _facturacion = facturacion;
        _impresion = impresion; _config = config; _clientes = clientes; _sesion = sesion;
        ConstruirUi();
        AplicarTema();
        CargarCategorias();
        CargarProductos(null);
        ActualizarEstadoCaja();
        RefrescarCarrito();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    private void OnTema()
    {
        AplicarTema();
        CargarCategorias();
        CargarProductos(_categoriaSel);
        ActualizarEstadoCaja();
        RefrescarCarrito();
    }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 182));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 408));

        // Categorías
        _panelCategorias.Dock = DockStyle.Fill;
        _panelCategorias.FlowDirection = FlowDirection.TopDown;
        _panelCategorias.WrapContents = false;
        _panelCategorias.AutoScroll = true;
        _panelCategorias.Padding = new Padding(12, 14, 6, 12);

        // Productos
        _centro.Dock = DockStyle.Fill;
        _txtBusqueda.Dock = DockStyle.Top;
        _txtBusqueda.Height = 42;
        _txtBusqueda.Hint = "Buscar producto o escanear código de barras…";
        _txtBusqueda.Font = Tema.Fuente(12f);
        _txtBusqueda.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { EjecutarBusqueda(); e.SuppressKeyPress = true; } };
        var busquedaWrap = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(16, 10, 16, 4) };
        busquedaWrap.Controls.Add(_txtBusqueda);
        _panelProductos.Dock = DockStyle.Fill;
        _panelProductos.FlowDirection = FlowDirection.LeftToRight;
        _panelProductos.WrapContents = true;
        _panelProductos.AutoScroll = true;
        _panelProductos.Padding = new Padding(12);
        _centro.Controls.Add(_panelProductos);
        _centro.Controls.Add(busquedaWrap);

        // Carrito (sidebar)
        _carritoPanel.Dock = DockStyle.Fill;

        var barraCaja = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(16, 0, 12, 0) };
        _lblCajaEstado.Dock = DockStyle.Fill;
        _lblCajaEstado.TextAlign = ContentAlignment.MiddleLeft;
        _lblCajaEstado.Font = Tema.Fuente(10.5f, FontStyle.Bold);
        var btnAbrirCaja = new BotonApple { Text = "Abrir caja", Variante = VarianteBoton.Secundario, Dock = DockStyle.Right, Width = 118, Margin = new Padding(0, 8, 0, 8) };
        btnAbrirCaja.Click += (_, _) => AbrirCaja();
        barraCaja.Controls.Add(_lblCajaEstado);
        barraCaja.Controls.Add(btnAbrirCaja);

        var barraCliente = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(12, 4, 12, 4) };
        _btnCliente.Dock = DockStyle.Fill;
        _btnCliente.TextAlign = ContentAlignment.MiddleLeft;
        _btnCliente.Font = Tema.Fuente(10f, FontStyle.Bold);
        _btnCliente.Click += (_, _) => SeleccionarCliente();
        barraCliente.Controls.Add(_btnCliente);

        ConfigurarGrid();
        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 4, 12, 4) };
        gridWrap.Controls.Add(_dgv);

        var pie = new Panel { Dock = DockStyle.Bottom, Height = 200, Padding = new Padding(16, 8, 16, 14) };
        _lblTotales.Dock = DockStyle.Top;
        _lblTotales.Height = 108;
        _lblTotales.Font = Tema.Fuente(12f);
        _lblTotales.TextAlign = ContentAlignment.TopLeft;
        _btnCobrar.Dock = DockStyle.Bottom;
        _btnCobrar.Height = 58;
        _btnCobrar.Font = Tema.Fuente(15f, FontStyle.Bold);
        _btnCobrar.Click += (_, _) => Cobrar();
        var btnVaciar = new BotonApple { Text = "Vaciar carrito", Variante = VarianteBoton.Texto, Dock = DockStyle.Bottom, Height = 32 };
        btnVaciar.Click += (_, _) => { _carrito.Clear(); RefrescarCarrito(); };
        pie.Controls.Add(_btnCobrar);
        pie.Controls.Add(btnVaciar);
        pie.Controls.Add(_lblTotales);

        _carritoPanel.Controls.Add(gridWrap);
        _carritoPanel.Controls.Add(pie);
        _carritoPanel.Controls.Add(barraCliente);
        _carritoPanel.Controls.Add(barraCaja);

        root.Controls.Add(_panelCategorias, 0, 0);
        root.Controls.Add(_centro, 1, 0);
        root.Controls.Add(_carritoPanel, 2, 0);
        Controls.Add(root);
    }

    private void ConfigurarGrid()
    {
        _dgv.Dock = DockStyle.Fill;
        _dgv.AllowUserToAddRows = false;
        _dgv.ReadOnly = true;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgv.MultiSelect = false;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        _dgv.RowTemplate.Height = 40;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "prod", HeaderText = "Producto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "cant", HeaderText = "Cant", Width = 46, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "total", HeaderText = "Total", Width = 88, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _dgv.Columns.Add(new DataGridViewButtonColumn { Name = "menos", HeaderText = "", Text = "−", UseColumnTextForButtonValue = true, Width = 34, FlatStyle = FlatStyle.Flat });
        _dgv.Columns.Add(new DataGridViewButtonColumn { Name = "mas", HeaderText = "", Text = "+", UseColumnTextForButtonValue = true, Width = 34, FlatStyle = FlatStyle.Flat });
        _dgv.Columns.Add(new DataGridViewButtonColumn { Name = "quitar", HeaderText = "", Text = "✕", UseColumnTextForButtonValue = true, Width = 34, FlatStyle = FlatStyle.Flat });
        _dgv.CellContentClick += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= _carrito.Count) return;
            var item = _carrito[e.RowIndex];
            string col = _dgv.Columns[e.ColumnIndex].Name;
            if (col == "menos") { item.Cantidad--; if (item.Cantidad <= 0) _carrito.RemoveAt(e.RowIndex); }
            else if (col == "mas") item.Cantidad++;
            else if (col == "quitar") _carrito.RemoveAt(e.RowIndex);
            else return;
            RefrescarCarrito();
        };
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _panelCategorias.BackColor = Tema.P.Fondo;
        _centro.BackColor = Tema.P.Fondo;
        _panelProductos.BackColor = Tema.P.Fondo;
        if (_txtBusqueda.Parent != null) _txtBusqueda.Parent.BackColor = Tema.P.Fondo;

        _carritoPanel.BackColor = Tema.P.Superficie;
        foreach (Control c in _carritoPanel.Controls) c.BackColor = Tema.P.Superficie;
        _lblTotales.BackColor = Tema.P.Superficie;
        _lblTotales.ForeColor = Tema.P.TextoPrimario;
        _lblCajaEstado.BackColor = Tema.P.Superficie;
        Estilo.TematizarGrid(_dgv);
    }

    private void CargarCategorias()
    {
        _panelCategorias.Controls.Clear();
        _panelCategorias.Controls.Add(BotonCategoria("Todas", null));
        foreach (var c in _catalogo.CategoriasActivas())
            _panelCategorias.Controls.Add(BotonCategoria(c.Nombre, c.Id));
    }

    private BotonApple BotonCategoria(string nombre, int? id)
    {
        var b = new BotonApple
        {
            Text = nombre, Width = 158, Height = 46, Margin = new Padding(2),
            Variante = id == _categoriaSel ? VarianteBoton.Primario : VarianteBoton.Secundario,
            TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(11f, FontStyle.Bold)
        };
        b.Click += (_, _) => { _categoriaSel = id; CargarCategorias(); CargarProductos(id); };
        return b;
    }

    private void CargarProductos(int? categoriaId)
    {
        _panelProductos.Controls.Clear();
        foreach (var p in _catalogo.ProductosPorCategoria(categoriaId))
            _panelProductos.Controls.Add(TarjetaProducto(p));
    }

    private BotonCard TarjetaProducto(Producto p)
    {
        var cfg = _config.Obtener();
        bool agotado = p.StockActual <= 0 && !cfg.PermitirVentasSinStock && cfg.ControlInventarioActivo;
        var card = new BotonCard
        {
            Width = 158, Height = 96, Margin = new Padding(6),
            Titulo = p.Nombre, Subtitulo = ReciboFormatter.Moneda(p.Precio),
            Etiqueta = agotado ? "AGOTADO" : null, Enabled = !agotado
        };
        card.Click += (_, _) => AgregarAlCarrito(p);
        return card;
    }

    private void AgregarAlCarrito(Producto p)
    {
        var existente = _carrito.FirstOrDefault(i => i.Tipo == "producto" && i.Id == p.Id);
        if (existente != null) existente.Cantidad++;
        else _carrito.Add(DesdeProducto(p));
        RefrescarCarrito();
    }

    private static CartItemInput DesdeProducto(Producto p) => new()
    {
        Tipo = "producto", Id = p.Id, Nombre = p.Nombre, Sku = p.Sku, Precio = p.Precio, Cantidad = 1,
        Stock = p.StockActual, Gravado = p.Gravado, TipoImpuesto = p.TipoImpuesto, PorcentajeIva = p.PorcentajeIva,
        Excluido = p.Excluido, Exento = p.Exento, ImpuestoDual = p.ImpuestoDual, PlGravado = p.PlGravado,
        PlTipoImpuesto = p.PlTipoImpuesto, PlPorcentajeIva = p.PlPorcentajeIva, PlExcluido = p.PlExcluido, PlExento = p.PlExento
    };

    private void EjecutarBusqueda()
    {
        var texto = _txtBusqueda.Text.Trim();
        if (string.IsNullOrEmpty(texto)) return;
        var exacto = _catalogo.PorCodigoExacto(texto);
        if (exacto != null) { AgregarAlCarrito(exacto); _txtBusqueda.Text = ""; return; }
        _panelProductos.Controls.Clear();
        foreach (var p in _catalogo.Buscar(texto))
            _panelProductos.Controls.Add(TarjetaProducto(p));
    }

    private void RefrescarCarrito()
    {
        _dgv.Rows.Clear();
        foreach (var i in _carrito)
            _dgv.Rows.Add(i.Nombre, i.Cantidad.ToString(), ReciboFormatter.Moneda(i.Precio * i.Cantidad), "−", "+", "✕");

        var v = VentaCalculator.Calcular(_carrito);
        _lblTotales.Text =
            $"Base gravable      {ReciboFormatter.Moneda(v.BaseGravableTotal)}\n" +
            (v.TotalIva > 0 ? $"IVA                {ReciboFormatter.Moneda(v.TotalIva)}\n" : "") +
            (v.TotalImpoconsumo > 0 ? $"Impoconsumo (8%)   {ReciboFormatter.Moneda(v.TotalImpoconsumo)}\n" : "") +
            $"\nTOTAL              {ReciboFormatter.Moneda(v.TotalConPropina)}";
        _btnCobrar.Enabled = _carrito.Count > 0;
    }

    private void ActualizarEstadoCaja()
    {
        var apertura = _caja.AperturaActiva();
        if (apertura != null)
        {
            _lblCajaEstado.Text = $"●  Caja abierta · base {ReciboFormatter.Moneda(apertura.MontoInicial)}";
            _lblCajaEstado.ForeColor = Tema.P.Exito;
        }
        else
        {
            _lblCajaEstado.Text = "●  Caja cerrada";
            _lblCajaEstado.ForeColor = Tema.P.Peligro;
        }
    }

    private void AbrirCaja()
    {
        if (_caja.AperturaActiva() != null) { MessageBox.Show("La caja ya está abierta."); return; }
        using var dlg = new FrmMonto("Abrir caja", "Monto inicial (base):");
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _caja.AbrirCaja(dlg.Valor, _sesion.Usuario?.Nombre ?? "admin");
        ActualizarEstadoCaja();
    }

    private void SeleccionarCliente()
    {
        using var dlg = new FrmSeleccionCliente(_clientes);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _clienteSel = dlg.Seleccionado;
        ActualizarCliente();
    }

    private void ActualizarCliente()
    {
        _btnCliente.Text = "Cliente: " + (_clienteSel?.Nombre ?? "Consumidor Final");
        _btnCliente.Invalidate();
    }

    private void Cobrar()
    {
        if (_carrito.Count == 0) { MessageBox.Show("El carrito está vacío."); return; }
        if (_caja.AperturaActiva() == null) { MessageBox.Show("No hay una caja abierta. Abra la caja para registrar ventas."); return; }

        var venta = VentaCalculator.Calcular(_carrito);
        var metodos = _config.MetodosPagoActivos();
        using var pago = new FrmMetodosPago(venta.TotalConPropina, metodos);
        if (pago.ShowDialog(this) != DialogResult.OK) return;

        // Venta a crédito (código DIAN 2) requiere un cliente identificado.
        bool hayCredito = pago.Pagos.Any(p => p.CodigoDian == CodigoDian.CuentaPorCobrar);
        if (hayCredito && _clienteSel == null)
        {
            MessageBox.Show("Las ventas a crédito requieren seleccionar un cliente.", "Cuenta por cobrar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var input = VentaCalculator.AInput(venta, pago.Pagos.ToList(), clienteId: _clienteSel?.Id,
            clienteNombre: _clienteSel?.Nombre, dineroRecibido: pago.DineroRecibido, cambio: pago.Cambio);
        try
        {
            var resultado = _facturacion.CrearFactura(input, _sesion.Usuario?.Id, _sesion.Usuario?.Nombre);
            string destino;
            try { destino = _impresion.ImprimirFactura(resultado.FacturaId); }
            catch (Exception exImp) { destino = "(error de impresión: " + exImp.Message + ")"; }

            MessageBox.Show(
                $"Venta registrada.\n\nFactura: {resultado.NumeroFactura}\nTotal: {ReciboFormatter.Moneda(resultado.Total)}\n" +
                $"Cambio: {ReciboFormatter.Moneda(pago.Cambio)}\nTiquete: {destino}",
                "Venta exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _carrito.Clear();
            RefrescarCarrito();
            _clienteSel = null; ActualizarCliente();
            CargarProductos(_categoriaSel);
            _txtBusqueda.Enfocar();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo completar la venta:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

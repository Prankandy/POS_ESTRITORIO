using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Domain.Enums;
using Pos.Services.Caja;
using Pos.Services.Catalogo;
using Pos.Services.Configuracion;
using Pos.Services.Impresion;
using Pos.Services.Mesas;
using Pos.Services.Seguridad;
using Pos.Services.Ventas;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>
/// Mesas y salones: pestañas de salón, lienzo del plano (vista), y modo Diseñar para crear el
/// propio diseño de mesas (arrastrar, agregar, editar, eliminar) y guardarlo.
/// </summary>
public sealed class UcMesas : UserControl
{
    private readonly SalonesService _salones;
    private readonly MesasService _mesasSvc;
    private readonly ComandasService _comandas;
    private readonly CatalogoService _catalogo;
    private readonly FacturacionService _facturacion;
    private readonly ImpresionService _impresion;
    private readonly ConfiguracionService _config;
    private readonly CajaService _caja;
    private readonly SesionActual _sesion;

    private List<Salon> _listaSalones = new();
    private Salon? _salonSel;
    private List<Mesa> _mesas = new();
    private bool _diseno;
    private bool _poblando;

    private readonly FlowLayoutPanel _tabs = new();
    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 60 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly Panel _contenedor = new() { Dock = DockStyle.Fill, AutoScroll = true };
    private readonly LienzoMesas _lienzo = new();
    private readonly Panel _props = new() { Dock = DockStyle.Right, Width = 270, Visible = false };
    private readonly BotonApple _btnVer = new() { Text = "Ver", Variante = VarianteBoton.Primario, Width = 92, Height = 38 };
    private readonly BotonApple _btnDisenar = new() { Text = "Diseñar", Variante = VarianteBoton.Secundario, Width = 92, Height = 38 };
    private readonly BotonApple _btnAgregar = new() { Text = "+ Mesa", Variante = VarianteBoton.Secundario, Width = 100, Height = 38, Visible = false };
    private readonly BotonApple _btnGuardar = new() { Text = "Guardar", Variante = VarianteBoton.Exito, Width = 110, Height = 38, Visible = false };

    private CajaTexto _inNumero = null!, _inNombre = null!, _inCapacidad = null!, _inAncho = null!, _inAlto = null!;

    public UcMesas(SalonesService salones, MesasService mesasSvc, ComandasService comandas,
        CatalogoService catalogo, FacturacionService facturacion, ImpresionService impresion,
        ConfiguracionService config, CajaService caja, SesionActual sesion)
    {
        _salones = salones;
        _mesasSvc = mesasSvc;
        _comandas = comandas;
        _catalogo = catalogo;
        _facturacion = facturacion;
        _impresion = impresion;
        _config = config;
        _caja = caja;
        _sesion = sesion;
        ConstruirUi();
        AplicarTema();
        CargarSalones();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    private void OnTema() { AplicarTema(); CargarSalones(); }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;

        _tabs.Dock = DockStyle.Left;
        _tabs.AutoSize = true;
        _tabs.FlowDirection = FlowDirection.LeftToRight;
        _tabs.WrapContents = false;
        _tabs.Padding = new Padding(12, 11, 0, 0);

        _btnVer.Click += (_, _) => SetModo(false);
        _btnDisenar.Click += (_, _) => SetModo(true);
        _btnAgregar.Click += (_, _) => AgregarMesa();
        _btnGuardar.Click += (_, _) => Guardar();
        var btnNuevoSalon = new BotonApple { Text = "+ Salón", Variante = VarianteBoton.Texto, Width = 96, Height = 38 };
        btnNuevoSalon.Click += (_, _) => NuevoSalon();

        var derecha = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 11, 12, 0) };
        derecha.Controls.Add(_btnGuardar);
        derecha.Controls.Add(_btnAgregar);
        derecha.Controls.Add(Separador());
        derecha.Controls.Add(_btnVer);
        derecha.Controls.Add(_btnDisenar);
        derecha.Controls.Add(Separador());
        derecha.Controls.Add(btnNuevoSalon);

        _toolbar.Controls.Add(_tabs);
        _toolbar.Controls.Add(derecha);

        var leyenda = ConstruirLeyenda();

        _lienzo.Location = new Point(0, 0);
        _lienzo.SeleccionCambiada += PoblarProps;
        _lienzo.MesaClicada += OnMesaClicada;
        _lienzo.LayoutModificado += () => { };
        _contenedor.Controls.Add(_lienzo);

        ConstruirProps();

        Controls.Add(_contenedor);
        Controls.Add(_props);
        Controls.Add(leyenda);
        Controls.Add(_hairline);
        Controls.Add(_toolbar);
    }

    private Control Separador() => new Panel { Width = 1, Height = 30, Margin = new Padding(8, 4, 8, 0), BackColor = Tema.P.Separador };

    private Panel ConstruirLeyenda()
    {
        var p = new Panel { Dock = DockStyle.Top, Height = 32, Padding = new Padding(16, 6, 0, 0) };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        void Item(string txt, Color c)
        {
            var dot = new Panel { Width = 12, Height = 12, BackColor = c, Margin = new Padding(8, 4, 4, 0) };
            var lbl = new Label { Text = txt, AutoSize = true, ForeColor = Tema.P.TextoSecundario, BackColor = Color.Transparent, Margin = new Padding(0, 1, 10, 0), Font = Tema.Fuente(9.5f) };
            flow.Controls.Add(dot); flow.Controls.Add(lbl);
        }
        Item("Disponible", LienzoMesas.ColorEstado(EstadoMesa.Disponible));
        Item("Ocupada", LienzoMesas.ColorEstado(EstadoMesa.Ocupada));
        Item("Facturada", LienzoMesas.ColorEstado(EstadoMesa.Facturada));
        p.Controls.Add(flow);
        return p;
    }

    private void ConstruirProps()
    {
        _props.Padding = new Padding(16);
        int y = 14;
        Label Tit(string t) { var l = new Label { Text = t, AutoSize = false, Width = 238, Height = 18, Location = new Point(16, y), ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(8.5f, FontStyle.Bold) }; y += 20; _props.Controls.Add(l); return l; }
        CajaTexto Caja() { var c = new CajaTexto { Location = new Point(16, y), Width = 238, Height = 40 }; y += 48; _props.Controls.Add(c); return c; }

        var titulo = new Label { Text = "Propiedades de la mesa", AutoSize = false, Width = 238, Height = 24, Location = new Point(16, y), ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(12f, FontStyle.Bold) };
        _props.Controls.Add(titulo); y += 34;

        Tit("NÚMERO"); _inNumero = Caja();
        Tit("NOMBRE"); _inNombre = Caja();
        Tit("CAPACIDAD"); _inCapacidad = Caja();
        Tit("ANCHO / ALTO");
        _inAncho = new CajaTexto { Location = new Point(16, y), Width = 113, Height = 40 };
        _inAlto = new CajaTexto { Location = new Point(141, y), Width = 113, Height = 40 };
        _props.Controls.Add(_inAncho); _props.Controls.Add(_inAlto); y += 48;

        Tit("FORMA");
        var btnRect = new BotonApple { Text = "Rectangular", Variante = VarianteBoton.Secundario, Location = new Point(16, y), Width = 113, Height = 38 };
        var btnRound = new BotonApple { Text = "Redonda", Variante = VarianteBoton.Secundario, Location = new Point(141, y), Width = 113, Height = 38 };
        btnRect.Click += (_, _) => SetForma(FormaMesa.Rectangular);
        btnRound.Click += (_, _) => SetForma(FormaMesa.Redonda);
        _props.Controls.Add(btnRect); _props.Controls.Add(btnRound); y += 50;

        var btnEliminar = new BotonApple { Text = "Eliminar mesa", Variante = VarianteBoton.Peligro, Location = new Point(16, y), Width = 238, Height = 44 };
        btnEliminar.Click += (_, _) => EliminarMesa();
        _props.Controls.Add(btnEliminar);

        foreach (var caja in new[] { _inNumero, _inNombre, _inCapacidad, _inAncho, _inAlto })
            caja.Inner.TextChanged += (_, _) => AplicarProps();
    }

    private void CargarSalones()
    {
        _listaSalones = _salones.Activos();
        _tabs.Controls.Clear();
        foreach (var s in _listaSalones)
        {
            var b = new BotonApple
            {
                Text = s.Nombre, Width = Math.Max(110, TextRenderer.MeasureText(s.Nombre, Tema.Fuente(11f, FontStyle.Bold)).Width + 28),
                Height = 38, Margin = new Padding(2, 0, 2, 0),
                Variante = (_salonSel != null && s.Id == _salonSel.Id) ? VarianteBoton.Primario : VarianteBoton.Secundario,
                Tag = s
            };
            b.Click += (_, _) => SeleccionarSalon(s);
            _tabs.Controls.Add(b);
        }
        if (_salonSel == null && _listaSalones.Count > 0) SeleccionarSalon(_listaSalones[0]);
        else if (_salonSel != null) SeleccionarSalon(_listaSalones.FirstOrDefault(x => x.Id == _salonSel.Id) ?? _listaSalones.FirstOrDefault());
        else MostrarVacio();
    }

    private void MostrarVacio()
    {
        _lienzo.Mesas = new();
        _lienzo.Invalidate();
    }

    private void SeleccionarSalon(Salon? s)
    {
        _salonSel = s;
        if (s == null) { MostrarVacio(); return; }
        _mesas = _mesasSvc.PorSalon(s.Id);
        _lienzo.Mesas = _mesas;
        _lienzo.Size = new Size(Math.Max(_contenedor.Width, (int)s.PlanoAncho), Math.Max(_contenedor.Height, (int)s.PlanoAlto));
        _lienzo.Seleccionar(null);
        _lienzo.Invalidate();
        // refrescar resaltado de tabs
        foreach (Control c in _tabs.Controls)
            if (c is BotonApple b && b.Tag is Salon sa)
            { b.Variante = sa.Id == s.Id ? VarianteBoton.Primario : VarianteBoton.Secundario; b.Invalidate(); }
    }

    /// <summary>Activa el modo diseño y selecciona la primera mesa (para verificación/captura).</summary>
    public void ActivarDisenoDemo()
    {
        SetModo(true);
        if (_mesas.Count > 0) _lienzo.Seleccionar(_mesas[0]);
    }

    private void SetModo(bool diseno)
    {
        _diseno = diseno;
        _lienzo.Diseno = diseno;
        _btnVer.Variante = diseno ? VarianteBoton.Secundario : VarianteBoton.Primario;
        _btnDisenar.Variante = diseno ? VarianteBoton.Primario : VarianteBoton.Secundario;
        _btnVer.Invalidate(); _btnDisenar.Invalidate();
        _btnAgregar.Visible = diseno;
        _btnGuardar.Visible = diseno;
        _props.Visible = diseno && _lienzo.Seleccionada != null;
        _lienzo.Invalidate();
    }

    private void AgregarMesa()
    {
        if (_salonSel == null) { MessageBox.Show("Crea o selecciona un salón primero."); return; }
        var mesa = _mesasSvc.Crear(_salonSel.Id);
        _mesas.Add(mesa);
        _lienzo.Seleccionar(mesa);
        _lienzo.Invalidate();
    }

    private void Guardar()
    {
        if (_salonSel == null) return;
        _mesasSvc.GuardarLayout(_mesas);
        MessageBox.Show("Diseño del salón guardado.", "Mesas", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void NuevoSalon()
    {
        using var dlg = new FrmTexto("Nuevo salón", "Nombre del salón:");
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        var s = _salones.Crear(dlg.Valor);
        _salonSel = s;
        CargarSalones();
        SetModo(true);
    }

    private void EliminarMesa()
    {
        if (_lienzo.Seleccionada is not Mesa m) return;
        if (MessageBox.Show($"¿Eliminar la mesa {m.Numero}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        if (m.Id > 0) _mesasSvc.Eliminar(m.Id);
        _mesas.Remove(m);
        _lienzo.Seleccionar(null);
        _lienzo.Invalidate();
    }

    private void SetForma(string forma)
    {
        if (_lienzo.Seleccionada is not Mesa m) return;
        m.Forma = forma;
        _lienzo.Invalidate();
    }

    private void OnMesaClicada(Mesa m)
    {
        var menu = new MenuApple();
        menu.Agregar("Agregar pedido", "Tomar comanda para esta mesa", (_, _) => AbrirComandar(m));
        menu.Agregar("Ver cuenta", "Ver los pedidos y total de la mesa", (_, _) => VerCuenta(m));
        menu.Agregar("Facturar mesa", "Cobrar y cerrar la cuenta", (_, _) => FacturarMesa(m));
        menu.Agregar("Liberar mesa", "Marcar la mesa como disponible", (_, _) => LiberarMesa(m));
        menu.Show(_lienzo, _lienzo.PointToClient(Cursor.Position));
    }

    private void RecargarMesas() { if (_salonSel != null) SeleccionarSalon(_salonSel); }

    private void AbrirComandar(Mesa m)
    {
        using var f = new FrmComandar(m, _catalogo, _comandas, _impresion, _sesion);
        f.ShowDialog(this);
        RecargarMesas();
    }

    private void VerCuenta(Mesa m)
    {
        var detalles = _comandas.DetallesActivosPorMesa(m.Id);
        if (detalles.Count == 0) { MessageBox.Show("La mesa no tiene pedidos.", "Cuenta", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        var prods = _catalogo.PorIds(detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value)).ToDictionary(p => p.Id, p => p.Nombre);
        decimal total = 0;
        var sb = new System.Text.StringBuilder();
        foreach (var d in detalles)
        {
            total += d.Subtotal;
            string nombre = d.ProductoId is int pid && prods.TryGetValue(pid, out var n) ? n : "Producto";
            sb.AppendLine($"{d.Cantidad} x {nombre}   {ReciboFormatter.Moneda(d.Subtotal)}");
        }
        sb.AppendLine();
        sb.AppendLine($"TOTAL: {ReciboFormatter.Moneda(total)}");
        MessageBox.Show(sb.ToString(), $"Cuenta — Mesa {m.Numero}", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void FacturarMesa(Mesa m)
    {
        var detalles = _comandas.DetallesActivosPorMesa(m.Id);
        if (detalles.Count == 0) { MessageBox.Show("La mesa no tiene pedidos para facturar."); return; }
        if (_caja.AperturaActiva() == null) { MessageBox.Show("No hay caja abierta. Ábrela en Punto de Venta."); return; }

        var prods = _catalogo.PorIds(detalles.Where(d => d.ProductoId != null).Select(d => d.ProductoId!.Value)).ToDictionary(p => p.Id);
        var carrito = new List<CartItemInput>();
        foreach (var d in detalles)
            if (d.ProductoId is int pid && prods.TryGetValue(pid, out var p))
                carrito.Add(CarritoMapper.DesdeProducto(p, d.Cantidad, d.PrecioUnitario));
        if (carrito.Count == 0) { MessageBox.Show("No se pudieron cargar los productos de la mesa."); return; }

        var venta = VentaCalculator.Calcular(carrito);
        using var pago = new FrmMetodosPago(venta.TotalConPropina, _config.MetodosPagoActivos());
        if (pago.ShowDialog(this) != DialogResult.OK) return;

        var input = VentaCalculator.AInput(venta, pago.Pagos.ToList(), mesaId: m.Id, dineroRecibido: pago.DineroRecibido, cambio: pago.Cambio);
        try
        {
            var res = _facturacion.CrearFactura(input, _sesion.Usuario?.Id, _sesion.Usuario?.Nombre);
            _comandas.FacturarMesa(m.Id, res.FacturaId);
            string destino;
            try { destino = _impresion.ImprimirFactura(res.FacturaId); }
            catch (Exception ei) { destino = "(error impresión: " + ei.Message + ")"; }
            MessageBox.Show($"Mesa {m.Numero} facturada.\n\nFactura: {res.NumeroFactura}\nTotal: {ReciboFormatter.Moneda(res.Total)}\nCambio: {ReciboFormatter.Moneda(pago.Cambio)}\nTiquete: {destino}", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RecargarMesas();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo facturar la mesa:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LiberarMesa(Mesa m)
    {
        _mesasSvc.CambiarEstado(m.Id, EstadoMesa.Disponible);
        RecargarMesas();
    }

    private void PoblarProps(Mesa? m)
    {
        _props.Visible = _diseno && m != null;
        if (m == null) return;
        _poblando = true;
        _inNumero.Text = m.Numero.ToString();
        _inNombre.Text = m.Nombre ?? "";
        _inCapacidad.Text = m.Capacidad.ToString();
        _inAncho.Text = ((int)m.Ancho).ToString();
        _inAlto.Text = ((int)m.Alto).ToString();
        _poblando = false;
    }

    private void AplicarProps()
    {
        if (_poblando || _lienzo.Seleccionada is not Mesa m) return;
        if (int.TryParse(_inNumero.Text, out var num)) m.Numero = num;
        m.Nombre = _inNombre.Text;
        if (int.TryParse(_inCapacidad.Text, out var cap)) m.Capacidad = cap;
        if (double.TryParse(_inAncho.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var an) && an >= 40) m.Ancho = an;
        if (double.TryParse(_inAlto.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var al) && al >= 40) m.Alto = al;
        _lienzo.Invalidate();
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        _tabs.BackColor = Tema.P.BarraSuperior;
        foreach (Control c in _toolbar.Controls) if (c is FlowLayoutPanel fp) fp.BackColor = Tema.P.BarraSuperior;
        _contenedor.BackColor = Tema.P.Fondo;
        _lienzo.BackColor = Tema.P.Fondo;
        _props.BackColor = Tema.P.Superficie;
        foreach (Control c in _props.Controls) if (c is Label l) l.BackColor = Tema.P.Superficie;
    }
}

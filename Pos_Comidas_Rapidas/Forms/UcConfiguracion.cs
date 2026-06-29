using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Configuracion;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;
using HopeSwitch = ReaLTaiizor.Controls.HopeSwitch;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Centro de configuración: empresa, usuarios/roles y módulos.</summary>
public sealed class UcConfiguracion : UserControl
{
    private readonly ConfiguracionService _config;
    private readonly UsuariosService _usuarios;
    private readonly ModulosService _modulos;

    private readonly FlowLayoutPanel _nav = new();
    private readonly Panel _contenido = new() { Dock = DockStyle.Fill };

    // Campos de empresa
    private readonly CajaTexto _negocio = new(), _nit = new(), _razon = new(), _direccion = new(),
        _telefono = new(), _email = new(), _prefijo = new(), _iva = new(), _propina = new();
    private readonly HopeSwitch _swPropinas = new(), _swInventario = new(), _swSinStock = new();

    private readonly DataGridView _dgvUsuarios = new();
    private List<Usuario> _usuariosCache = new();
    private List<Rol> _rolesCache = new();

    // Controles reutilizados entre sub-vistas: NO deben disponerse al cambiar de pestaña.
    private readonly Control[] _persistentes;
    private readonly Panel _cache = new() { Visible = false };

    public UcConfiguracion(ConfiguracionService config, UsuariosService usuarios, ModulosService modulos)
    {
        _config = config; _usuarios = usuarios; _modulos = modulos;
        _persistentes = new Control[]
        {
            _negocio, _nit, _razon, _direccion, _telefono, _email, _prefijo, _iva, _propina,
            _swPropinas, _swInventario, _swSinStock, _dgvUsuarios
        };
        ConstruirUi();
        AplicarTema();
        MostrarEmpresa();
        Tema.Cambiado += OnTema;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Tema.Cambiado -= OnTema;
        base.Dispose(disposing);
    }

    private void OnTema() { AplicarTema(); }

    /// <summary>Hook de prueba (smoke test): cicla las sub-vistas para validar reutilización de controles.</summary>
    internal void CicloSubVistasPrueba()
    {
        MostrarUsuarios(); MostrarEmpresa(); MostrarModulos(); MostrarUsuarios(); MostrarEmpresa();
    }

    private void ConstruirUi()
    {
        Dock = DockStyle.Fill;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var navPanel = new Panel { Dock = DockStyle.Fill };
        var titulo = new Label { Text = "  Configuración", Dock = DockStyle.Top, Height = 50, Font = Tema.Fuente(13f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        _nav.Dock = DockStyle.Fill; _nav.FlowDirection = FlowDirection.TopDown; _nav.WrapContents = false; _nav.Padding = new Padding(10, 6, 6, 6);
        _nav.Controls.Add(NavBtn("Empresa", MostrarEmpresa));
        _nav.Controls.Add(NavBtn("Usuarios y roles", MostrarUsuarios));
        _nav.Controls.Add(NavBtn("Módulos", MostrarModulos));
        navPanel.Controls.Add(_nav); navPanel.Controls.Add(titulo);

        root.Controls.Add(navPanel, 0, 0);
        root.Controls.Add(_contenido, 1, 0);
        Controls.Add(root);
        Controls.Add(_cache); // contenedor oculto que conserva los controles reutilizables
    }

    private BotonApple NavBtn(string txt, Action accion)
    {
        var b = new BotonApple { Text = txt, Width = 188, Height = 44, Margin = new Padding(2), Variante = VarianteBoton.Secundario, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(11f, FontStyle.Bold) };
        b.Click += (_, _) => accion();
        return b;
    }

    private void SetContenido(Control c)
    {
        _contenido.SuspendLayout();
        // Rescatar los controles reutilizables del contenido saliente para que x.Dispose() NO los destruya
        // (van anidados dentro de los paneles, así que un Dispose recursivo los dispondría).
        foreach (var p in _persistentes)
            if (!p.IsDisposed && EsDescendiente(p, _contenido))
                _cache.Controls.Add(p);
        foreach (Control x in _contenido.Controls.Cast<Control>().ToArray()) x.Dispose();
        _contenido.Controls.Clear();
        c.Dock = DockStyle.Fill;
        _contenido.Controls.Add(c);
        _contenido.ResumeLayout();
    }

    private static bool EsDescendiente(Control c, Control ancestro)
    {
        for (var x = c.Parent; x != null; x = x.Parent)
            if (x == ancestro) return true;
        return false;
    }

    // ---------- Empresa ----------
    private void MostrarEmpresa()
    {
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24, 16, 24, 24), BackColor = Tema.P.Fondo };
        var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Width = 600, BackColor = Tema.P.Fondo };
        flow.Controls.Add(new Label { Text = "Datos de la empresa", AutoSize = false, Width = 560, Height = 34, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(15f, FontStyle.Bold) });

        flow.Controls.Add(Campo("Nombre del negocio", _negocio));
        flow.Controls.Add(Campo("NIT", _nit));
        flow.Controls.Add(Campo("Razón social", _razon));
        flow.Controls.Add(Campo("Dirección", _direccion));
        flow.Controls.Add(Campo("Teléfono", _telefono));
        flow.Controls.Add(Campo("Email", _email));
        flow.Controls.Add(Campo("Prefijo de factura", _prefijo));
        flow.Controls.Add(Campo("IVA por defecto (%)", _iva));
        flow.Controls.Add(Campo("Propina sugerida (%)", _propina));

        flow.Controls.Add(SwitchRow("Habilitar propinas", _swPropinas));
        flow.Controls.Add(SwitchRow("Control de inventario", _swInventario));
        flow.Controls.Add(SwitchRow("Permitir ventas sin stock", _swSinStock));

        var cfg = _config.Obtener();
        _negocio.Text = cfg.NombreNegocio; _nit.Text = cfg.Nit ?? ""; _razon.Text = cfg.RazonSocial ?? "";
        _direccion.Text = cfg.Direccion ?? ""; _telefono.Text = cfg.Telefono ?? ""; _email.Text = cfg.Email ?? "";
        _prefijo.Text = cfg.PrefijoFactura; _iva.Text = cfg.IvaPorcentaje.ToString("0.##", CultureInfo.InvariantCulture);
        _propina.Text = cfg.PropinaPorcentajeDefecto.ToString("0.##", CultureInfo.InvariantCulture);
        _swPropinas.Checked = cfg.HabilitarPropinas; _swInventario.Checked = cfg.ControlInventarioActivo; _swSinStock.Checked = cfg.PermitirVentasSinStock;
        Estilo.TematizarSwitch(_swPropinas); Estilo.TematizarSwitch(_swInventario); Estilo.TematizarSwitch(_swSinStock);

        var btn = new BotonApple { Text = "Guardar", Variante = VarianteBoton.Primario, Width = 180, Height = 48, Margin = new Padding(0, 12, 0, 0) };
        btn.Click += (_, _) => GuardarEmpresa();
        flow.Controls.Add(btn);

        scroll.Controls.Add(flow);
        SetContenido(scroll);
    }

    private Panel Campo(string etiqueta, CajaTexto caja)
    {
        var row = new Panel { Width = 560, Height = 66, BackColor = Tema.P.Fondo, Margin = new Padding(0, 2, 0, 2) };
        row.Controls.Add(new Label { Text = etiqueta.ToUpperInvariant(), AutoSize = false, Width = 560, Height = 18, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        caja.Location = new Point(0, 22); caja.Width = 560; caja.Height = 42;
        row.Controls.Add(caja);
        return row;
    }

    private Panel SwitchRow(string etiqueta, HopeSwitch sw)
    {
        var row = new Panel { Width = 560, Height = 40, BackColor = Tema.P.Fondo, Margin = new Padding(0, 2, 0, 2) };
        row.Controls.Add(new Label { Text = etiqueta, Location = new Point(0, 8), AutoSize = false, Width = 400, Height = 26, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(11f, FontStyle.Bold) });
        sw.Size = new Size(48, 24); sw.Location = new Point(420, 8); Estilo.TematizarSwitch(sw);
        row.Controls.Add(sw);
        return row;
    }

    private void GuardarEmpresa()
    {
        decimal.TryParse(_iva.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var iva);
        decimal.TryParse(_propina.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var prop);
        _config.GuardarEmpresa(new ConfiguracionSistema
        {
            NombreNegocio = _negocio.Text.Trim(), Nit = _nit.Text.Trim(), RazonSocial = _razon.Text.Trim(),
            Direccion = _direccion.Text.Trim(), Telefono = _telefono.Text.Trim(), Email = _email.Text.Trim(),
            PrefijoFactura = _prefijo.Text.Trim(), IvaPorcentaje = iva, PropinaPorcentajeDefecto = prop,
            HabilitarPropinas = _swPropinas.Checked, ControlInventarioActivo = _swInventario.Checked, PermitirVentasSinStock = _swSinStock.Checked
        });
        MessageBox.Show("Configuración guardada.", "Empresa", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------- Usuarios ----------
    private void MostrarUsuarios()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.P.Fondo };
        var barra = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(16, 9, 16, 9), BackColor = Tema.P.Fondo };
        var btnNuevo = new BotonApple { Text = "Nuevo usuario", Variante = VarianteBoton.Primario, Dock = DockStyle.Left, Width = 150, Height = 38 };
        btnNuevo.Click += (_, _) => NuevoUsuario();
        var btnEditar = new BotonApple { Text = "Editar", Variante = VarianteBoton.Secundario, Dock = DockStyle.Left, Width = 110, Height = 38, Margin = new Padding(8, 0, 0, 0) };
        btnEditar.Click += (_, _) => EditarUsuario();
        var btnPass = new BotonApple { Text = "Cambiar contraseña", Variante = VarianteBoton.Texto, Dock = DockStyle.Left, Width = 180, Height = 38 };
        btnPass.Click += (_, _) => CambiarPassword();
        barra.Controls.Add(btnPass); barra.Controls.Add(btnEditar); barra.Controls.Add(btnNuevo);

        _dgvUsuarios.Dock = DockStyle.Fill; _dgvUsuarios.ReadOnly = true; _dgvUsuarios.AllowUserToAddRows = false;
        _dgvUsuarios.MultiSelect = false; _dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgvUsuarios.RowTemplate.Height = 32;
        _dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvUsuarios.Columns.Clear();
        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "n", HeaderText = "Nombre", FillWeight = 30 });
        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "u", HeaderText = "Usuario", FillWeight = 25 });
        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "r", HeaderText = "Rol", FillWeight = 20 });
        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "pin", HeaderText = "PIN", FillWeight = 12 });
        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "act", HeaderText = "Activo", FillWeight = 13 });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 16), BackColor = Tema.P.Fondo };
        wrap.Controls.Add(_dgvUsuarios);
        panel.Controls.Add(wrap); panel.Controls.Add(barra);
        SetContenido(panel);
        RecargarUsuarios();
    }

    private void RecargarUsuarios()
    {
        _rolesCache = _usuarios.Roles();
        _usuariosCache = _usuarios.Listar();
        Estilo.TematizarGrid(_dgvUsuarios);
        _dgvUsuarios.Rows.Clear();
        foreach (var u in _usuariosCache)
            _dgvUsuarios.Rows.Add(u.Nombre, u.Username, u.Rol, u.CodigoPin ?? "—", u.Activo ? "Sí" : "No");
    }

    private Usuario? UsuarioSel() => _dgvUsuarios.SelectedRows.Count > 0 ? _usuariosCache[_dgvUsuarios.SelectedRows[0].Index] : null;

    private void NuevoUsuario()
    {
        using var dlg = new FrmUsuario(_rolesCache, null);
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.RolSeleccionado == null) return;
        try { _usuarios.Crear(dlg.Nombre, dlg.Username, dlg.RolSeleccionado, dlg.Pin, dlg.Password, dlg.PuedeConfigurar); RecargarUsuarios(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void EditarUsuario()
    {
        var u = UsuarioSel(); if (u == null) { MessageBox.Show("Selecciona un usuario."); return; }
        using var dlg = new FrmUsuario(_rolesCache, u);
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.RolSeleccionado == null) return;
        _usuarios.Actualizar(u.Id, dlg.Nombre, dlg.RolSeleccionado, dlg.Pin, dlg.Activo, dlg.PuedeConfigurar);
        if (dlg.Password.Length > 0) _usuarios.CambiarPassword(u.Id, dlg.Password);
        RecargarUsuarios();
    }

    private void CambiarPassword()
    {
        var u = UsuarioSel(); if (u == null) { MessageBox.Show("Selecciona un usuario."); return; }
        using var dlg = new FrmTexto("Cambiar contraseña", $"Nueva contraseña para {u.Nombre}:");
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Valor.Length == 0) return;
        _usuarios.CambiarPassword(u.Id, dlg.Valor);
        MessageBox.Show("Contraseña actualizada.", "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------- Módulos ----------
    private void MostrarModulos()
    {
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24, 16, 24, 24), BackColor = Tema.P.Fondo };
        var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Width = 620, BackColor = Tema.P.Fondo };
        flow.Controls.Add(new Label { Text = "Módulos del sistema", AutoSize = false, Width = 580, Height = 34, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(15f, FontStyle.Bold) });

        foreach (var m in _modulos.ListarTodos())
        {
            var row = new Panel { Width = 580, Height = 48, BackColor = Tema.P.Superficie, Margin = new Padding(0, 3, 0, 3) };
            row.Controls.Add(new Label { Text = m.Nombre + (m.EsCore ? "  (núcleo)" : ""), Location = new Point(14, 12), AutoSize = true, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Superficie, Font = Tema.Fuente(11f, FontStyle.Bold) });
            var sw = new HopeSwitch { Size = new Size(48, 24), Location = new Point(520, 12) };
            Estilo.TematizarSwitch(sw);
            sw.Checked = m.Habilitado;
            sw.Enabled = !m.EsCore;
            int id = m.Id;
            sw.CheckedChanged += (_, _) => _modulos.ToggleModulo(id, sw.Checked);
            row.Controls.Add(sw);
            flow.Controls.Add(row);
        }
        scroll.Controls.Add(flow);
        SetContenido(scroll);
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _contenido.BackColor = Tema.P.Fondo;
        _nav.BackColor = Tema.P.Fondo;
        if (_nav.Parent != null) foreach (Control c in _nav.Parent.Controls) if (c is Label l) { l.BackColor = Tema.P.Fondo; l.ForeColor = Tema.P.TextoPrimario; }
    }
}

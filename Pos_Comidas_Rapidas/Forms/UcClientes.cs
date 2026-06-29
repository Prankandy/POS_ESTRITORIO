using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Clientes;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Gestión de clientes: lista, búsqueda y alta/edición.</summary>
public sealed class UcClientes : UserControl
{
    private readonly ClientesService _svc;
    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly CajaTexto _busqueda = new();
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };
    private List<Cliente> _datos = new();

    public UcClientes(ClientesService svc)
    {
        _svc = svc;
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
        var titulo = new Label { Text = "  Clientes", Dock = DockStyle.Left, Width = 130, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        _busqueda.Dock = DockStyle.Left; _busqueda.Width = 280; _busqueda.Height = 38; _busqueda.Hint = "Buscar por nombre o documento…";
        _busqueda.Inner.TextChanged += (_, _) => Recargar();
        var busqWrap = new Panel { Dock = DockStyle.Left, Width = 300, Padding = new Padding(0, 10, 0, 0), BackColor = Tema.P.BarraSuperior };
        busqWrap.Controls.Add(_busqueda);

        var botones = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 11, 12, 0) };
        var btnNuevo = new BotonApple { Text = "Nuevo", Variante = VarianteBoton.Primario, Width = 110, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnNuevo.Click += (_, _) => Nuevo();
        var btnEditar = new BotonApple { Text = "Editar", Variante = VarianteBoton.Secundario, Width = 100, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnEditar.Click += (_, _) => Editar();
        botones.Controls.Add(btnEditar); botones.Controls.Add(btnNuevo);
        _toolbar.Controls.Add(busqWrap); _toolbar.Controls.Add(botones); _toolbar.Controls.Add(titulo);

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 32;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "n", HeaderText = "Nombre", FillWeight = 36 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "d", HeaderText = "Documento", FillWeight = 24 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "t", HeaderText = "Teléfono", FillWeight = 20 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "e", HeaderText = "Email", FillWeight = 20 });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        wrap.Controls.Add(_dgv);
        Controls.Add(wrap); Controls.Add(_hairline); Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        _datos = _svc.Buscar(_busqueda.Text);
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var c in _datos)
            _dgv.Rows.Add(c.Nombre, $"{c.TipoDocumento} {c.NumeroDocumento}", c.Telefono ?? "—", c.Email ?? "—");
    }

    private Cliente? Sel() => _dgv.SelectedRows.Count > 0 ? _datos[_dgv.SelectedRows[0].Index] : null;

    private void Nuevo()
    {
        using var dlg = new FrmCliente(null);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { _svc.Crear(dlg.TipoDocumento, dlg.NumeroDocumento, dlg.Nombre, dlg.Telefono, dlg.Email, dlg.EsJuridica); Recargar(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Editar()
    {
        var c = Sel(); if (c == null) { MessageBox.Show("Selecciona un cliente."); return; }
        using var dlg = new FrmCliente(c);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _svc.Actualizar(c.Id, dlg.TipoDocumento, dlg.NumeroDocumento, dlg.Nombre, dlg.Telefono, dlg.Email, dlg.EsJuridica);
        Recargar();
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        foreach (Control c in _toolbar.Controls) { if (c is Label l) l.BackColor = Tema.P.BarraSuperior; if (c is FlowLayoutPanel f) f.BackColor = Tema.P.BarraSuperior; if (c is Panel p) p.BackColor = Tema.P.BarraSuperior; }
        if (_dgv.Parent != null) _dgv.Parent.BackColor = Tema.P.Fondo;
    }
}

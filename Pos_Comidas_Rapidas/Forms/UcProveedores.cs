using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Compras;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Proveedores: lista y alta/edición.</summary>
public sealed class UcProveedores : UserControl
{
    private readonly ProveedoresService _svc;
    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 58 };
    private readonly Panel _hairline = new() { Dock = DockStyle.Top, Height = 1 };
    private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill };
    private List<Proveedor> _datos = new();

    public UcProveedores(ProveedoresService svc)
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
        var titulo = new Label { Text = "  Proveedores", Dock = DockStyle.Left, Width = 240, TextAlign = ContentAlignment.MiddleLeft, Font = Tema.Fuente(14f, FontStyle.Bold) };
        var botones = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 11, 12, 0) };
        var btnNuevo = new BotonApple { Text = "Nuevo", Variante = VarianteBoton.Primario, Width = 110, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnNuevo.Click += (_, _) => Nuevo();
        var btnEditar = new BotonApple { Text = "Editar", Variante = VarianteBoton.Secundario, Width = 100, Height = 38, Margin = new Padding(4, 0, 4, 0) };
        btnEditar.Click += (_, _) => Editar();
        botones.Controls.Add(btnEditar); botones.Controls.Add(btnNuevo);
        _toolbar.Controls.Add(titulo); _toolbar.Controls.Add(botones);

        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 32;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "r", HeaderText = "Razón social", FillWeight = 34 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "d", HeaderText = "Documento", FillWeight = 20 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "t", HeaderText = "Teléfono", FillWeight = 16 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "c", HeaderText = "Contacto", FillWeight = 20 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "p", HeaderText = "Plazo", FillWeight = 10 });

        var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        wrap.Controls.Add(_dgv);
        Controls.Add(wrap); Controls.Add(_hairline); Controls.Add(_toolbar);
    }

    private void Recargar()
    {
        _datos = _svc.Listar();
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var p in _datos)
            _dgv.Rows.Add(p.RazonSocial, $"{p.TipoDocumento} {p.NumeroDocumento}", p.Telefono ?? "—", p.NombreContacto ?? "—", p.PlazoPago + " d");
    }

    private Proveedor? Sel() => _dgv.SelectedRows.Count > 0 ? _datos[_dgv.SelectedRows[0].Index] : null;

    private void Nuevo()
    {
        using var dlg = new FrmProveedor(null);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _svc.Crear(dlg.RazonSocial, dlg.TipoDocumento, dlg.NumeroDocumento, dlg.Telefono, dlg.Email, dlg.PlazoPago, dlg.Contacto);
        Recargar();
    }

    private void Editar()
    {
        var p = Sel(); if (p == null) { MessageBox.Show("Selecciona un proveedor."); return; }
        using var dlg = new FrmProveedor(p);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _svc.Actualizar(p.Id, dlg.RazonSocial, dlg.TipoDocumento, dlg.NumeroDocumento, dlg.Telefono, dlg.Email, dlg.PlazoPago, dlg.Contacto);
        Recargar();
    }

    private void AplicarTema()
    {
        BackColor = Tema.P.Fondo;
        _toolbar.BackColor = Tema.P.BarraSuperior;
        _hairline.BackColor = Tema.P.Separador;
        foreach (Control c in _toolbar.Controls) { if (c is Label l) l.BackColor = Tema.P.BarraSuperior; if (c is FlowLayoutPanel f) f.BackColor = Tema.P.BarraSuperior; }
        if (_dgv.Parent != null) _dgv.Parent.BackColor = Tema.P.Fondo;
    }
}

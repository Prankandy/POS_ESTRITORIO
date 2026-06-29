using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos.Services.Clientes;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Selector de cliente para el punto de venta (buscar, elegir, consumidor final o crear).</summary>
public sealed class FrmSeleccionCliente : Form
{
    private readonly ClientesService _svc;
    private readonly CajaTexto _busqueda = new();
    private readonly DataGridView _dgv = new();
    private List<Cliente> _datos = new();

    /// <summary>Cliente elegido; null = Consumidor Final.</summary>
    public Cliente? Seleccionado { get; private set; }

    public FrmSeleccionCliente(ClientesService svc)
    {
        _svc = svc;
        Text = "Seleccionar cliente";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(560, 520);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        _busqueda.Location = new Point(16, 16); _busqueda.Width = 528; _busqueda.Height = 42; _busqueda.Hint = "Buscar por nombre o documento…";
        _busqueda.Inner.TextChanged += (_, _) => Recargar();
        Controls.Add(_busqueda);

        _dgv.Location = new Point(16, 70); _dgv.Size = new Size(528, 360);
        _dgv.ReadOnly = true; _dgv.AllowUserToAddRows = false; _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _dgv.RowTemplate.Height = 32;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "n", HeaderText = "Nombre", FillWeight = 55 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "d", HeaderText = "Documento", FillWeight = 45 });
        _dgv.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Elegir(); };
        Controls.Add(_dgv);

        var btnConsumidor = new BotonApple { Text = "Consumidor Final", Variante = VarianteBoton.Secundario, Location = new Point(16, 444), Width = 180, Height = 50 };
        btnConsumidor.Click += (_, _) => { Seleccionado = null; DialogResult = DialogResult.OK; Close(); };
        var btnNuevo = new BotonApple { Text = "Nuevo", Variante = VarianteBoton.Texto, Location = new Point(204, 444), Width = 110, Height = 50 };
        btnNuevo.Click += (_, _) => Nuevo();
        var btnElegir = new BotonApple { Text = "Seleccionar", Variante = VarianteBoton.Primario, Location = new Point(384, 444), Width = 160, Height = 50 };
        btnElegir.Click += (_, _) => Elegir();
        Controls.Add(btnConsumidor); Controls.Add(btnNuevo); Controls.Add(btnElegir);

        Recargar();
    }

    private void Recargar()
    {
        _datos = _svc.Buscar(_busqueda.Text);
        Estilo.TematizarGrid(_dgv);
        _dgv.Rows.Clear();
        foreach (var c in _datos) _dgv.Rows.Add(c.Nombre, $"{c.TipoDocumento} {c.NumeroDocumento}");
    }

    private void Elegir()
    {
        if (_dgv.SelectedRows.Count == 0) { MessageBox.Show("Selecciona un cliente o usa Consumidor Final."); return; }
        Seleccionado = _datos[_dgv.SelectedRows[0].Index];
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Nuevo()
    {
        using var dlg = new FrmCliente(null);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var c = _svc.Crear(dlg.TipoDocumento, dlg.NumeroDocumento, dlg.Nombre, dlg.Telefono, dlg.Email, dlg.EsJuridica);
            Seleccionado = c; DialogResult = DialogResult.OK; Close();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}

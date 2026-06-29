using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Diálogo para agregar un insumo a una receta (insumo + cantidad).</summary>
public sealed class FrmInsumoReceta : Form
{
    private readonly ComboBox _combo = new();
    private readonly CajaTexto _cantidad = new();

    public Insumo? InsumoSeleccionado => _combo.SelectedItem as Insumo;
    public decimal Cantidad => decimal.TryParse(_cantidad.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : 0;

    public FrmInsumoReceta(List<Insumo> insumos, Dictionary<int, string> unidades)
    {
        Text = "Agregar insumo";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(420, 240);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        Controls.Add(new Label { Text = "INSUMO", Location = new Point(20, 18), AutoSize = true, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        _combo.Location = new Point(20, 40); _combo.Width = 380; _combo.Height = 32;
        _combo.DropDownStyle = ComboBoxStyle.DropDownList;
        _combo.FlatStyle = FlatStyle.Flat;
        _combo.Font = Tema.Fuente(11f);
        _combo.DisplayMember = "Nombre";
        _combo.DataSource = insumos;
        Controls.Add(_combo);

        Controls.Add(new Label { Text = "CANTIDAD (en la unidad del insumo)", Location = new Point(20, 88), AutoSize = true, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        _cantidad.Location = new Point(20, 110); _cantidad.Width = 380; _cantidad.Height = 42;
        Controls.Add(_cantidad);

        var btnOk = new BotonApple { Text = "Agregar", Variante = VarianteBoton.Primario, Location = new Point(220, 176), Width = 180, Height = 46 };
        btnOk.Click += (_, _) =>
        {
            if (InsumoSeleccionado == null) { MessageBox.Show("Selecciona un insumo."); return; }
            if (Cantidad <= 0) { MessageBox.Show("Cantidad inválida."); return; }
            DialogResult = DialogResult.OK; Close();
        };
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Location = new Point(20, 176), Width = 180, Height = 46 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnOk); Controls.Add(btnCancel);
    }
}

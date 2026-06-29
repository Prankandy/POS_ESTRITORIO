using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Registrar un ingreso o egreso de caja (concepto + monto).</summary>
public sealed class FrmMovimiento : Form
{
    private readonly CajaTexto _concepto = new();
    private readonly CajaTexto _monto = new();

    public string Concepto => _concepto.Text.Trim();
    public decimal Monto => decimal.TryParse(_monto.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : 0;

    public FrmMovimiento(bool esIngreso)
    {
        Text = esIngreso ? "Registrar ingreso" : "Registrar egreso";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(400, 250);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        Controls.Add(new Label { Text = "CONCEPTO", Location = new Point(20, 18), AutoSize = true, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        _concepto.Location = new Point(20, 40); _concepto.Width = 360; _concepto.Height = 42;
        Controls.Add(_concepto);

        Controls.Add(new Label { Text = "MONTO", Location = new Point(20, 92), AutoSize = true, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        _monto.Location = new Point(20, 114); _monto.Width = 360; _monto.Height = 44; _monto.Font = Tema.Fuente(15f, FontStyle.Bold);
        Controls.Add(_monto);

        var btnOk = new BotonApple { Text = "Registrar", Variante = esIngreso ? VarianteBoton.Exito : VarianteBoton.Peligro, Location = new Point(200, 184), Width = 180, Height = 48 };
        btnOk.Click += (_, _) => { if (Concepto.Length > 0 && Monto > 0) { DialogResult = DialogResult.OK; Close(); } else MessageBox.Show("Concepto y monto válidos requeridos."); };
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Location = new Point(20, 184), Width = 170, Height = 48 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnOk); Controls.Add(btnCancel);
    }
}

using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Diálogo de monto con teclado táctil (apertura de caja, etc.), estilo Apple.</summary>
public sealed class FrmMonto : Form
{
    private readonly CajaTexto _txt = new();

    public decimal Valor { get; private set; }

    public FrmMonto(string titulo, string etiqueta)
    {
        Text = titulo;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(340, 460);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        var lbl = new Label
        {
            Text = etiqueta, Dock = DockStyle.Top, Height = 30, ForeColor = Tema.P.TextoSecundario,
            BackColor = Tema.P.Fondo, Font = Tema.Fuente(10.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0)
        };

        _txt.Dock = DockStyle.Top;
        _txt.Font = Tema.Fuente(22f, FontStyle.Bold);
        _txt.Height = 52;
        _txt.Alineacion = HorizontalAlignment.Right;
        var txtWrap = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(14, 4, 14, 8), BackColor = Tema.P.Fondo };
        txtWrap.Controls.Add(_txt);

        var keypad = new UcNumericKeypad(incluirOk: true) { Dock = DockStyle.Fill, Objetivo = _txt };
        keypad.Aceptar += (_, _) => Aceptar();
        var keypadWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Tema.P.Fondo };
        keypadWrap.Controls.Add(keypad);

        Controls.Add(keypadWrap);
        Controls.Add(txtWrap);
        Controls.Add(lbl);
    }

    private void Aceptar()
    {
        Valor = decimal.TryParse(_txt.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : 0m;
        DialogResult = DialogResult.OK;
        Close();
    }
}

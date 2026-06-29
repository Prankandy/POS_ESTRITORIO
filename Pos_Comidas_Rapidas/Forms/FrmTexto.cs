using System.Drawing;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Diálogo simple de entrada de texto estilo Apple.</summary>
public sealed class FrmTexto : Form
{
    private readonly CajaTexto _txt = new();
    public string Valor => _txt.Text.Trim();

    public FrmTexto(string titulo, string etiqueta, string valorInicial = "")
    {
        Text = titulo;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(380, 180);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        var lbl = new Label
        {
            Text = etiqueta, Location = new Point(20, 18), AutoSize = true,
            ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(9.5f, FontStyle.Bold)
        };
        _txt.Location = new Point(20, 44);
        _txt.Width = 340; _txt.Height = 44;
        _txt.Text = valorInicial;

        var btnOk = new BotonApple { Text = "Aceptar", Variante = VarianteBoton.Primario, Location = new Point(200, 110), Width = 160, Height = 46 };
        btnOk.Click += (_, _) => { if (Valor.Length > 0) { DialogResult = DialogResult.OK; Close(); } };
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Location = new Point(20, 110), Width = 160, Height = 46 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.Add(lbl);
        Controls.Add(_txt);
        Controls.Add(btnOk);
        Controls.Add(btnCancel);
        AcceptButton = btnOk;
    }

    protected override void OnShown(EventArgs e) { base.OnShown(e); _txt.Enfocar(); }
}

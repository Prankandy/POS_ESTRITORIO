using System.Drawing;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>Teclado numérico táctil estilo Apple (1-9, 0, C, ←) que edita un control objetivo.</summary>
public sealed class UcNumericKeypad : UserControl
{
    private readonly TableLayoutPanel _grid = new();

    /// <summary>Control cuyo Text edita el teclado (TextBox o HopeTextBox).</summary>
    public Control? Objetivo { get; set; }

    public event EventHandler? Aceptar;

    public UcNumericKeypad(bool incluirOk = false)
    {
        BackColor = Tema.P.Fondo;
        _grid.Dock = DockStyle.Fill;
        _grid.ColumnCount = 3;
        int filas = incluirOk ? 5 : 4;
        _grid.RowCount = filas;
        _grid.BackColor = Tema.P.Fondo;
        for (int c = 0; c < 3; c++) _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
        for (int r = 0; r < filas; r++) _grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / filas));

        string[] teclas = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "←" };
        foreach (var t in teclas) _grid.Controls.Add(CrearBoton(t, VarianteBoton.Secundario));

        if (incluirOk)
        {
            var ok = CrearBoton("OK", VarianteBoton.Exito);
            _grid.Controls.Add(ok, 0, 4);
            _grid.SetColumnSpan(ok, 3);
        }
        Controls.Add(_grid);
    }

    private BotonApple CrearBoton(string texto, VarianteBoton variante)
    {
        var b = new BotonApple
        {
            Text = texto, Dock = DockStyle.Fill, Margin = new Padding(4),
            Variante = variante, Font = Tema.Fuente(17f, FontStyle.Bold)
        };
        b.Click += (_, _) => Pulsar(texto);
        return b;
    }

    private void Pulsar(string tecla)
    {
        if (tecla == "OK") { Aceptar?.Invoke(this, EventArgs.Empty); return; }
        if (Objetivo == null) return;
        switch (tecla)
        {
            case "C": Objetivo.Text = ""; break;
            case "←": if (Objetivo.Text.Length > 0) Objetivo.Text = Objetivo.Text[..^1]; break;
            default: Objetivo.Text += tecla; break;
        }
    }
}

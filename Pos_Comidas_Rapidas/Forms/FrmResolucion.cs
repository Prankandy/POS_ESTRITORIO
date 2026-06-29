using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Diálogo para crear una resolución de numeración DIAN.</summary>
public sealed class FrmResolucion : Form
{
    private readonly CajaTexto _numero = new();
    private readonly CajaTexto _prefijo = new();
    private readonly CajaTexto _rangoIni = new();
    private readonly CajaTexto _rangoFin = new();
    private readonly DateTimePicker _fechaRes = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _desde = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _hasta = new() { Format = DateTimePickerFormat.Short };

    public string NumeroResolucion => _numero.Text.Trim();
    public string Prefijo => _prefijo.Text.Trim();
    public long RangoInicial => long.TryParse(_rangoIni.Text, out var v) ? v : 0;
    public long RangoFinal => long.TryParse(_rangoFin.Text, out var v) ? v : 0;
    public DateOnly FechaResolucion => DateOnly.FromDateTime(_fechaRes.Value);
    public DateOnly VigenciaDesde => DateOnly.FromDateTime(_desde.Value);
    public DateOnly VigenciaHasta => DateOnly.FromDateTime(_hasta.Value);

    public FrmResolucion()
    {
        Text = "Nueva resolución DIAN";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(440, 470);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        int y = 18;
        void Fila(string et, Control c, string? valor = null)
        {
            var l = new Label { Text = et.ToUpperInvariant(), Location = new Point(20, y), AutoSize = false, Width = 400, Height = 16, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) };
            Controls.Add(l); y += 18;
            c.Location = new Point(20, y); c.Width = 400; if (c is CajaTexto) c.Height = 40; else c.Height = 30;
            if (valor != null && c is CajaTexto ct) ct.Text = valor;
            Controls.Add(c); y += (c is CajaTexto ? 48 : 40);
        }

        _fechaRes.Value = DateTime.Today;
        _desde.Value = DateTime.Today;
        _hasta.Value = DateTime.Today.AddYears(1);

        Fila("Número de resolución", _numero, "18760000001");
        Fila("Prefijo", _prefijo, "FE");
        var filaRango = new Panel { Location = new Point(20, y), Width = 400, Height = 64, BackColor = Tema.P.Fondo };
        filaRango.Controls.Add(new Label { Text = "RANGO (INICIAL / FINAL)", Location = new Point(0, 0), AutoSize = false, Width = 400, Height = 16, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
        _rangoIni.Location = new Point(0, 18); _rangoIni.Width = 192; _rangoIni.Height = 40; _rangoIni.Text = "1";
        _rangoFin.Location = new Point(208, 18); _rangoFin.Width = 192; _rangoFin.Height = 40; _rangoFin.Text = "1000";
        filaRango.Controls.Add(_rangoIni); filaRango.Controls.Add(_rangoFin);
        Controls.Add(filaRango); y += 70;
        Fila("Fecha de resolución", _fechaRes);
        Fila("Vigencia desde", _desde);
        Fila("Vigencia hasta", _hasta);

        var btnOk = new BotonApple { Text = "Crear", Variante = VarianteBoton.Primario, Location = new Point(240, y + 6), Width = 180, Height = 46 };
        btnOk.Click += (_, _) => { if (Validar()) { DialogResult = DialogResult.OK; Close(); } };
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Location = new Point(20, y + 6), Width = 180, Height = 46 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnOk); Controls.Add(btnCancel);
    }

    private bool Validar()
    {
        if (NumeroResolucion.Length == 0 || Prefijo.Length == 0) { MessageBox.Show("Número y prefijo son obligatorios."); return false; }
        if (RangoFinal < RangoInicial) { MessageBox.Show("El rango final debe ser mayor o igual al inicial."); return false; }
        return true;
    }
}

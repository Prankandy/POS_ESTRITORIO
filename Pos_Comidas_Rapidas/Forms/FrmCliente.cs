using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;
using HopeSwitch = ReaLTaiizor.Controls.HopeSwitch;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Crear o editar un cliente.</summary>
public sealed class FrmCliente : Form
{
    private readonly CajaTexto _nombre = new(), _numDoc = new(), _telefono = new(), _email = new();
    private readonly ComboBox _tipoDoc = new();
    private readonly HopeSwitch _juridica = new();

    public string Nombre => _nombre.Text.Trim();
    public string TipoDocumento => _tipoDoc.SelectedItem?.ToString() ?? "CC";
    public string NumeroDocumento => _numDoc.Text.Trim();
    public string? Telefono => _telefono.Text.Trim();
    public string? Email => _email.Text.Trim();
    public bool EsJuridica => _juridica.Checked;

    public FrmCliente(Cliente? existente)
    {
        Text = existente == null ? "Nuevo cliente" : "Editar cliente";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(420, 380);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        int y = 16;
        void Campo(string et, Control c, int alto = 42)
        {
            Controls.Add(new Label { Text = et.ToUpperInvariant(), Location = new Point(20, y), AutoSize = false, Width = 380, Height = 16, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
            y += 18; c.Location = new Point(20, y); c.Width = 380; c.Height = alto; Controls.Add(c); y += alto + 8;
        }

        Campo("Nombre / Razón social", _nombre);
        _tipoDoc.DropDownStyle = ComboBoxStyle.DropDownList; _tipoDoc.FlatStyle = FlatStyle.Flat; _tipoDoc.Font = Tema.Fuente(11f);
        _tipoDoc.Items.AddRange(new object[] { "CC", "NIT", "CE", "Pasaporte", "TI" }); _tipoDoc.SelectedIndex = 0;
        Campo("Tipo de documento", _tipoDoc, 32);
        Campo("Número de documento", _numDoc);
        Campo("Teléfono", _telefono);
        Campo("Email", _email);

        var sw = new Panel { Location = new Point(20, y), Width = 380, Height = 30, BackColor = Tema.P.Fondo };
        sw.Controls.Add(new Label { Text = "Persona jurídica (empresa)", Location = new Point(0, 4), AutoSize = true, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(10.5f, FontStyle.Bold) });
        _juridica.Size = new Size(48, 24); _juridica.Location = new Point(250, 2); Estilo.TematizarSwitch(_juridica);
        sw.Controls.Add(_juridica); Controls.Add(sw); y += 40;

        var btnOk = new BotonApple { Text = "Guardar", Variante = VarianteBoton.Primario, Location = new Point(220, y + 4), Width = 180, Height = 46 };
        btnOk.Click += (_, _) => { if (Nombre.Length > 0 && NumeroDocumento.Length > 0) { DialogResult = DialogResult.OK; Close(); } else MessageBox.Show("Nombre y documento son obligatorios."); };
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Location = new Point(20, y + 4), Width = 180, Height = 46 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnOk); Controls.Add(btnCancel);

        if (existente != null)
        {
            _nombre.Text = existente.Nombre; _tipoDoc.SelectedItem = existente.TipoDocumento;
            _numDoc.Text = existente.NumeroDocumento; _telefono.Text = existente.Telefono ?? "";
            _email.Text = existente.Email ?? ""; _juridica.Checked = existente.TipoPersonaId == 2;
            if (_tipoDoc.SelectedItem == null) _tipoDoc.SelectedIndex = 0;
        }
    }
}

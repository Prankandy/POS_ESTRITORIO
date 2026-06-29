using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Crear o editar un proveedor.</summary>
public sealed class FrmProveedor : Form
{
    private readonly CajaTexto _razon = new(), _numDoc = new(), _telefono = new(), _email = new(), _plazo = new(), _contacto = new();
    private readonly ComboBox _tipoDoc = new();

    public string RazonSocial => _razon.Text.Trim();
    public string TipoDocumento => _tipoDoc.SelectedItem?.ToString() ?? "NIT";
    public string NumeroDocumento => _numDoc.Text.Trim();
    public string? Telefono => _telefono.Text.Trim();
    public string? Email => _email.Text.Trim();
    public int PlazoPago => int.TryParse(_plazo.Text, out var v) ? v : 0;
    public string? Contacto => _contacto.Text.Trim();

    public FrmProveedor(Proveedor? existente)
    {
        Text = existente == null ? "Nuevo proveedor" : "Editar proveedor";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(420, 430);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        int y = 16;
        void Campo(string et, Control c, int alto = 42)
        {
            Controls.Add(new Label { Text = et.ToUpperInvariant(), Location = new Point(20, y), AutoSize = false, Width = 380, Height = 16, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
            y += 18; c.Location = new Point(20, y); c.Width = 380; c.Height = alto; Controls.Add(c); y += alto + 8;
        }

        Campo("Razón social", _razon);
        _tipoDoc.DropDownStyle = ComboBoxStyle.DropDownList; _tipoDoc.FlatStyle = FlatStyle.Flat; _tipoDoc.Font = Tema.Fuente(11f);
        _tipoDoc.Items.AddRange(new object[] { "NIT", "CC", "CE" }); _tipoDoc.SelectedIndex = 0;
        Campo("Tipo de documento", _tipoDoc, 32);
        Campo("Número de documento", _numDoc);
        Campo("Teléfono", _telefono);
        Campo("Email", _email);
        Campo("Plazo de pago (días)", _plazo);
        Campo("Contacto", _contacto);

        var btnOk = new BotonApple { Text = "Guardar", Variante = VarianteBoton.Primario, Location = new Point(220, y + 4), Width = 180, Height = 46 };
        btnOk.Click += (_, _) => { if (RazonSocial.Length > 0 && NumeroDocumento.Length > 0) { DialogResult = DialogResult.OK; Close(); } else MessageBox.Show("Razón social y documento son obligatorios."); };
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Location = new Point(20, y + 4), Width = 180, Height = 46 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnOk); Controls.Add(btnCancel);

        if (existente != null)
        {
            _razon.Text = existente.RazonSocial; _tipoDoc.SelectedItem = existente.TipoDocumento;
            _numDoc.Text = existente.NumeroDocumento; _telefono.Text = existente.Telefono ?? "";
            _email.Text = existente.Email ?? ""; _plazo.Text = existente.PlazoPago.ToString(); _contacto.Text = existente.NombreContacto ?? "";
            if (_tipoDoc.SelectedItem == null) _tipoDoc.SelectedIndex = 0;
        }
    }
}

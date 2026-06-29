using System.Drawing;
using System.Windows.Forms;
using Pos.Domain.Entities;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;
using HopeSwitch = ReaLTaiizor.Controls.HopeSwitch;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Crear o editar un usuario.</summary>
public sealed class FrmUsuario : Form
{
    private readonly CajaTexto _nombre = new();
    private readonly CajaTexto _usuario = new();
    private readonly ComboBox _rol = new();
    private readonly CajaTexto _pin = new();
    private readonly CajaTexto _password = new();
    private readonly HopeSwitch _activo = new();
    private readonly HopeSwitch _config = new();
    private readonly bool _esNuevo;

    public string Nombre => _nombre.Text.Trim();
    public string Username => _usuario.Text.Trim();
    public Rol? RolSeleccionado => _rol.SelectedItem as Rol;
    public string? Pin => _pin.Text.Trim();
    public string Password => _password.Text;
    public bool Activo => _activo.Checked;
    public bool PuedeConfigurar => _config.Checked;

    public FrmUsuario(List<Rol> roles, Usuario? existente)
    {
        _esNuevo = existente == null;
        Text = _esNuevo ? "Nuevo usuario" : "Editar usuario";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(420, 470);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        int y = 16;
        void Campo(string et, Control c, int alto = 42)
        {
            Controls.Add(new Label { Text = et.ToUpperInvariant(), Location = new Point(20, y), AutoSize = false, Width = 380, Height = 16, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(8.5f, FontStyle.Bold) });
            y += 18; c.Location = new Point(20, y); c.Width = 380; c.Height = alto; Controls.Add(c); y += alto + 8;
        }

        Campo("Nombre", _nombre);
        Campo("Usuario (acceso)", _usuario);
        _usuario.Inner.Enabled = _esNuevo;
        _rol.DropDownStyle = ComboBoxStyle.DropDownList; _rol.FlatStyle = FlatStyle.Flat; _rol.Font = Tema.Fuente(11f);
        _rol.DisplayMember = "Nombre"; _rol.DataSource = roles;
        Campo("Rol", _rol, 32);
        Campo("PIN (opcional)", _pin);
        _pin.UseSystemPasswordChar = true; _pin.MaxLength = 6;
        Campo(_esNuevo ? "Contraseña" : "Nueva contraseña (opcional)", _password);
        _password.UseSystemPasswordChar = true;

        var swRow = new Panel { Location = new Point(20, y), Width = 380, Height = 30, BackColor = Tema.P.Fondo };
        swRow.Controls.Add(new Label { Text = "Activo", Location = new Point(0, 4), AutoSize = true, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(10.5f, FontStyle.Bold) });
        _activo.Size = new Size(48, 24); _activo.Location = new Point(70, 2); Estilo.TematizarSwitch(_activo); _activo.Checked = existente?.Activo ?? true;
        swRow.Controls.Add(new Label { Text = "Puede configurar", Location = new Point(150, 4), AutoSize = true, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(10.5f, FontStyle.Bold) });
        _config.Size = new Size(48, 24); _config.Location = new Point(310, 2); Estilo.TematizarSwitch(_config); _config.Checked = existente?.PuedeConfigurar ?? false;
        swRow.Controls.Add(_activo); swRow.Controls.Add(_config);
        Controls.Add(swRow); y += 40;

        var btnOk = new BotonApple { Text = "Guardar", Variante = VarianteBoton.Primario, Location = new Point(220, y + 4), Width = 180, Height = 46 };
        btnOk.Click += (_, _) => { if (Validar()) { DialogResult = DialogResult.OK; Close(); } };
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Location = new Point(20, y + 4), Width = 180, Height = 46 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnOk); Controls.Add(btnCancel);

        if (existente != null)
        {
            _nombre.Text = existente.Nombre; _usuario.Text = existente.Username; _pin.Text = existente.CodigoPin ?? "";
            if (existente.RolId is int rid) _rol.SelectedItem = roles.FirstOrDefault(r => r.Id == rid);
        }
    }

    private bool Validar()
    {
        if (Nombre.Length == 0 || Username.Length == 0) { MessageBox.Show("Nombre y usuario son obligatorios."); return false; }
        if (RolSeleccionado == null) { MessageBox.Show("Selecciona un rol."); return false; }
        if (_esNuevo && Password.Length == 0) { MessageBox.Show("Define una contraseña."); return false; }
        return true;
    }
}

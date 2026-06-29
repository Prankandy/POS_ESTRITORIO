using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;
using Pos.Services.Impresion;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Forms;

/// <summary>Arqueo de caja: conteo de efectivo por denominación y comparación con lo esperado.</summary>
public sealed class FrmArqueo : Form
{
    private static readonly decimal[] Denominaciones = { 100000, 50000, 20000, 10000, 5000, 2000, 1000, 500, 200, 100 };
    private readonly Dictionary<decimal, CajaTexto> _campos = new();
    private readonly decimal _esperado;
    private readonly Label _lblContado = new(), _lblEsperado = new(), _lblDiferencia = new();

    public decimal MontoContado { get; private set; }
    public string ArqueoJson { get; private set; } = "[]";

    public FrmArqueo(decimal esperado)
    {
        _esperado = esperado;
        Text = "Arqueo y cierre de caja";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(460, 620);
        BackColor = Tema.P.Fondo;
        Font = Tema.Fuente(10.5f);

        var titulo = new Label { Text = "Conteo de efectivo", Dock = DockStyle.Top, Height = 40, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(14f, FontStyle.Bold), Padding = new Padding(20, 8, 0, 0) };

        var panel = new Panel { Dock = DockStyle.Top, Height = 380, Padding = new Padding(20, 4, 20, 4), BackColor = Tema.P.Fondo, AutoScroll = true };
        int y = 0;
        foreach (var d in Denominaciones)
        {
            var row = new Panel { Location = new Point(0, y), Width = 400, Height = 34, BackColor = Tema.P.Fondo };
            row.Controls.Add(new Label { Text = ReciboFormatter.Moneda(d), Location = new Point(0, 6), Width = 110, Height = 24, ForeColor = Tema.P.TextoPrimario, BackColor = Tema.P.Fondo, Font = Tema.Fuente(11f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight });
            row.Controls.Add(new Label { Text = "x", Location = new Point(120, 6), Width = 20, Height = 24, ForeColor = Tema.P.TextoSecundario, BackColor = Tema.P.Fondo, TextAlign = ContentAlignment.MiddleCenter });
            var caja = new CajaTexto { Location = new Point(146, 0), Width = 120, Height = 32 };
            caja.Inner.TextChanged += (_, _) => Recalcular();
            _campos[d] = caja;
            row.Controls.Add(caja);
            panel.Controls.Add(row);
            y += 36;
        }

        var totales = new Panel { Dock = DockStyle.Top, Height = 110, Padding = new Padding(20, 6, 20, 6), BackColor = Tema.P.Fondo };
        Conf(_lblContado, "Contado", 0); Conf(_lblEsperado, "Esperado", 30); Conf(_lblDiferencia, "Diferencia", 60);
        totales.Controls.Add(_lblDiferencia); totales.Controls.Add(_lblEsperado); totales.Controls.Add(_lblContado);

        var acciones = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(20, 8, 20, 12), BackColor = Tema.P.Fondo };
        var btnCerrar = new BotonApple { Text = "Cerrar caja", Variante = VarianteBoton.Peligro, Dock = DockStyle.Right, Width = 180, Height = 44 };
        btnCerrar.Click += (_, _) => Confirmar();
        var btnCancel = new BotonApple { Text = "Cancelar", Variante = VarianteBoton.Secundario, Dock = DockStyle.Left, Width = 160, Height = 44 };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        acciones.Controls.Add(btnCerrar); acciones.Controls.Add(btnCancel);

        Controls.Add(acciones);
        Controls.Add(totales);
        Controls.Add(panel);
        Controls.Add(titulo);
        Recalcular();
    }

    private void Conf(Label l, string prefijo, int y)
    {
        l.Tag = prefijo; l.Location = new Point(0, y); l.AutoSize = false; l.Width = 400; l.Height = 26;
        l.BackColor = Tema.P.Fondo; l.Font = Tema.Fuente(13f, FontStyle.Bold);
    }

    private void Recalcular()
    {
        decimal total = 0;
        foreach (var (denom, caja) in _campos)
            if (int.TryParse(caja.Text, out var n) && n > 0) total += denom * n;
        MontoContado = total;
        decimal dif = total - _esperado;
        _lblContado.Text = $"{_lblContado.Tag}:  {ReciboFormatter.Moneda(total)}"; _lblContado.ForeColor = Tema.P.TextoPrimario;
        _lblEsperado.Text = $"{_lblEsperado.Tag}:  {ReciboFormatter.Moneda(_esperado)}"; _lblEsperado.ForeColor = Tema.P.TextoSecundario;
        _lblDiferencia.Text = $"{_lblDiferencia.Tag}:  {ReciboFormatter.Moneda(dif)}";
        _lblDiferencia.ForeColor = dif == 0 ? Tema.P.Exito : Tema.P.Peligro;
    }

    private void Confirmar()
    {
        var detalle = _campos
            .Where(kv => int.TryParse(kv.Value.Text, out var n) && n > 0)
            .Select(kv => new { denominacion = kv.Key, cantidad = int.Parse(kv.Value.Text), subtotal = kv.Key * int.Parse(kv.Value.Text) })
            .ToList();
        ArqueoJson = JsonSerializer.Serialize(detalle);
        if (Math.Abs(MontoContado - _esperado) > 1000)
        {
            if (MessageBox.Show($"Hay un descuadre de {ReciboFormatter.Moneda(MontoContado - _esperado)}.\n¿Cerrar de todos modos?",
                "Descuadre", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}

using System.Diagnostics;
using System.Windows.Forms;

namespace Pos_Comidas_Rapidas.Infraestructura;

/// <summary>Guarda un PDF en disco y lo abre con el visor predeterminado del sistema.</summary>
public static class PdfHelper
{
    public static void GuardarYAbrir(byte[] pdf, string nombreArchivo)
    {
        try
        {
            var carpeta = Path.Combine(Path.GetTempPath(), "PosComidasRapidas_pdf");
            Directory.CreateDirectory(carpeta);
            var ruta = Path.Combine(carpeta, nombreArchivo);
            File.WriteAllBytes(ruta, pdf);
            Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo abrir el PDF:\n\n" + ex.Message, "PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

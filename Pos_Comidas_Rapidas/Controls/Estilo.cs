using System.Drawing;
using System.Windows.Forms;
using HopeSwitch = ReaLTaiizor.Controls.HopeSwitch;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas.Controls;

/// <summary>Aplica el tema actual al switch de ReaLTaiizor y al DataGridView del carrito.</summary>
public static class Estilo
{
    public static void TematizarSwitch(HopeSwitch sw)
    {
        sw.BaseOnColor = Tema.P.Acento;
        sw.BaseOffColor = Tema.P.Separador;
        sw.BaseColor = Tema.P.Superficie;
    }

    public static void TematizarGrid(DataGridView dgv)
    {
        dgv.EnableHeadersVisualStyles = false;
        dgv.BackgroundColor = Tema.P.Superficie;
        dgv.GridColor = Tema.P.Separador;
        dgv.BorderStyle = BorderStyle.None;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToResizeRows = false;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        dgv.ColumnHeadersDefaultCellStyle.BackColor = Tema.P.Superficie;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Tema.P.TextoSecundario;
        dgv.ColumnHeadersDefaultCellStyle.Font = Tema.Fuente(9.5f, FontStyle.Bold);
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.P.Superficie;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.ColumnHeadersHeight = 34;

        dgv.DefaultCellStyle.BackColor = Tema.P.Superficie;
        dgv.DefaultCellStyle.ForeColor = Tema.P.TextoPrimario;
        dgv.DefaultCellStyle.Font = Tema.Fuente(10.5f);
        dgv.DefaultCellStyle.SelectionBackColor = Tema.P.Superficie2;
        dgv.DefaultCellStyle.SelectionForeColor = Tema.P.TextoPrimario;
        dgv.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
    }
}

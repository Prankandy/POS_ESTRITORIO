using System.Text;

namespace Pos.Services.Impresion;

/// <summary>
/// Constructor de buffers ESC/POS para impresoras térmicas. Inicializa la página de códigos
/// CP850 (Latinoamérica) y normaliza el texto a esa codificación. Soporta alineación, negrita,
/// doble alto/ancho, alimentación y corte parcial. Portado de printer.js (buildEscPosBuffer).
/// </summary>
public sealed class EscPos
{
    private static readonly byte ESC = 0x1B;
    private static readonly byte GS = 0x1D;
    private static readonly Encoding Cp850;

    private readonly List<byte> _buf = new();

    static EscPos()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Cp850 = Encoding.GetEncoding(850);
    }

    public EscPos Inicializar()
    {
        _buf.AddRange(new byte[] { ESC, (byte)'@' });      // reset
        _buf.AddRange(new byte[] { ESC, (byte)'t', 2 });   // página de códigos PC850
        return this;
    }

    public EscPos AlinearIzquierda() { _buf.AddRange(new byte[] { ESC, (byte)'a', 0 }); return this; }
    public EscPos AlinearCentro() { _buf.AddRange(new byte[] { ESC, (byte)'a', 1 }); return this; }
    public EscPos AlinearDerecha() { _buf.AddRange(new byte[] { ESC, (byte)'a', 2 }); return this; }

    public EscPos Negrita(bool on) { _buf.AddRange(new byte[] { ESC, (byte)'E', (byte)(on ? 1 : 0) }); return this; }

    /// <summary>Tamaño de carácter: n=0 normal; bit alto (0x10) doble alto, bit ancho (0x20) doble ancho.</summary>
    public EscPos Tamano(bool dobleAncho, bool dobleAlto)
    {
        byte n = 0;
        if (dobleAncho) n |= 0x20;
        if (dobleAlto) n |= 0x10;
        _buf.AddRange(new byte[] { GS, (byte)'!', n });
        return this;
    }

    public EscPos TamanoNormal() => Tamano(false, false);

    public EscPos Texto(string texto)
    {
        _buf.AddRange(Cp850.GetBytes(Normalizar(texto)));
        return this;
    }

    public EscPos Linea(string texto = "") => Texto(texto + "\n");

    public EscPos Avanzar(int lineas = 1)
    {
        _buf.AddRange(new byte[] { ESC, (byte)'d', (byte)Math.Clamp(lineas, 0, 255) });
        return this;
    }

    /// <summary>Corte parcial del papel (GS V 66 n).</summary>
    public EscPos Cortar()
    {
        _buf.AddRange(new byte[] { GS, (byte)'V', 66, 0 });
        return this;
    }

    public byte[] AByteArray() => _buf.ToArray();

    /// <summary>Reemplaza caracteres fuera de CP850 problemáticos (mantiene tildes y ñ).</summary>
    private static string Normalizar(string s)
    {
        return s
            .Replace('‘', '\'').Replace('’', '\'')   // comillas tipográficas
            .Replace('“', '"').Replace('”', '"')
            .Replace('–', '-').Replace('—', '-')     // guiones largos
            .Replace('€', 'E')                            // €
            .Replace('…', '.');                           // …
    }
}

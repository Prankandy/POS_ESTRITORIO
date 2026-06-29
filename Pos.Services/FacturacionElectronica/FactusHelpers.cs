namespace Pos.Services.FacturacionElectronica;

/// <summary>Funciones puras portadas de FactusService.js (DIAN/Factus).</summary>
public static class FactusHelpers
{
    private static readonly int[] Pesos = { 71, 67, 59, 53, 47, 43, 41, 37, 29, 23, 19, 17, 13, 7, 3 };

    /// <summary>Dígito de verificación del NIT (algoritmo módulo 11 de la DIAN).</summary>
    public static string CalcularDV(string? nit)
    {
        if (string.IsNullOrWhiteSpace(nit)) return "";
        var limpio = new string(nit.Where(char.IsDigit).ToArray());
        if (limpio.Length == 0) return "";

        int suma = 0;
        for (int i = 0; i < limpio.Length; i++)
        {
            int digito = limpio[limpio.Length - 1 - i] - '0';
            suma += digito * Pesos[Pesos.Length - 1 - i];
        }
        int residuo = suma % 11;
        int dv = residuo > 1 ? 11 - residuo : residuo;
        return dv.ToString();
    }

    /// <summary>ID de tipo de documento en el catálogo de Factus.</summary>
    public static int MapearTipoDocumentoId(string? tipo) => tipo switch
    {
        "CC" => 3,
        "NIT" => 6,
        "CE" => 4,
        "Pasaporte" => 7,
        "TI" => 2,
        _ => 3
    };

    /// <summary>tribute_id de Factus: 4 = Impoconsumo, 1 = IVA (por defecto).</summary>
    public static int TributeId(string? tipoImpuesto) => tipoImpuesto == "IMPOCONSUMO" ? 4 : 1;
}

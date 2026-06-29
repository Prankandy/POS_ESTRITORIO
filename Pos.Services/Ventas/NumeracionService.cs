using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Ventas;

/// <summary>
/// Genera el número de factura replicando crearFactura: con resolución usa prefijo+numero_actual
/// e incrementa el consecutivo (validando vigencia y rango); sin resolución usa un consecutivo
/// entero simple (max+1). Debe ejecutarse dentro de la transacción de creación de la factura.
/// </summary>
public class NumeracionService
{
    public record ResultadoNumeracion(string NumeroFactura, int? ResolucionId, bool TieneFacturaElectronica, string? Advertencia);

    /// <param name="resolucion">Resolución activa (o null para consecutivo interno).</param>
    public ResultadoNumeracion GenerarNumero(PosDbContext db, ResolucionElectronica? resolucion)
    {
        if (resolucion is { Activa: true })
            return ConResolucion(db, resolucion);

        // Sin resolución: consecutivo entero simple (1, 2, 3, ...).
        long max = 0;
        foreach (var n in db.Facturas.Select(f => f.NumeroFactura))
            if (EsEntero(n) && long.TryParse(n, out var v) && v > max) max = v;
        return new ResultadoNumeracion((max + 1).ToString(), null, false, null);
    }

    private ResultadoNumeracion ConResolucion(PosDbContext db, ResolucionElectronica res)
    {
        bool vencida = false, agotada = false;
        string? advertencia = null;

        var hoy = DateOnly.FromDateTime(DateTime.Today);
        if (res.FechaVigenciaHasta < hoy)
        {
            vencida = true;
            advertencia = $"RESOLUCIÓN VENCIDA: venció el {res.FechaVigenciaHasta:dd/MM/yyyy}. " +
                          "La factura se registró pero NO será transmitida a la DIAN.";
        }

        long numeroActual = res.NumeroActual;
        if (numeroActual > res.RangoFinal)
        {
            agotada = true;
            numeroActual = SiguienteConPrefijo(db, res.Prefijo);
            advertencia = $"CONSECUTIVOS AGOTADOS: excedió el rango autorizado (hasta {res.RangoFinal}). " +
                          "La factura se registró pero NO será transmitida a la DIAN.";
        }

        string numero = $"{res.Prefijo}{numeroActual}";

        if (!agotada)
            res.NumeroActual = res.NumeroActual + 1; // el llamador persiste el contexto

        int? resolucionId = (vencida || agotada) ? null : res.Id;
        bool tieneFe = resolucionId != null && !vencida && !agotada;
        return new ResultadoNumeracion(numero, resolucionId, tieneFe, advertencia);
    }

    private static long SiguienteConPrefijo(PosDbContext db, string prefijo)
    {
        long max = 0;
        foreach (var n in db.Facturas.Where(f => f.NumeroFactura.StartsWith(prefijo)).Select(f => f.NumeroFactura))
        {
            var resto = n.Substring(prefijo.Length);
            if (long.TryParse(resto, out var v) && v > max) max = v;
        }
        return max + 1;
    }

    private static bool EsEntero(string s) => s.Length > 0 && s.All(char.IsDigit);
}

using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.FacturacionElectronica;

/// <summary>CRUD de resoluciones de numeración DIAN.</summary>
public class ResolucionesService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public ResolucionesService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<ResolucionElectronica> Listar()
    {
        using var db = _factory.CreateDbContext();
        return db.ResolucionesElectronicas.AsNoTracking().OrderByDescending(r => r.Id).ToList();
    }

    public ResolucionElectronica Crear(string numeroResolucion, string prefijo, long rangoInicial, long rangoFinal,
        DateOnly fechaResolucion, DateOnly vigenciaDesde, DateOnly vigenciaHasta, bool esElectronica)
    {
        using var db = _factory.CreateDbContext();
        var r = new ResolucionElectronica
        {
            NumeroResolucion = numeroResolucion,
            Prefijo = prefijo,
            RangoInicial = rangoInicial,
            RangoFinal = rangoFinal,
            NumeroActual = rangoInicial,
            FechaResolucion = fechaResolucion,
            FechaVigenciaDesde = vigenciaDesde,
            FechaVigenciaHasta = vigenciaHasta,
            EsElectronica = esElectronica,
            Activa = true,
            Tipo = "factura"
        };
        db.ResolucionesElectronicas.Add(r);
        db.SaveChanges();
        return r;
    }
}

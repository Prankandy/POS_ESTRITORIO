using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Mesas;

/// <summary>CRUD de salones.</summary>
public class SalonesService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public SalonesService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<Salon> Activos()
    {
        using var db = _factory.CreateDbContext();
        return db.Salones.AsNoTracking().Where(s => s.Activo).OrderBy(s => s.Orden).ThenBy(s => s.Nombre).ToList();
    }

    public Salon Crear(string nombre, string? descripcion = null)
    {
        using var db = _factory.CreateDbContext();
        int orden = (db.Salones.Select(s => (int?)s.Orden).Max() ?? 0) + 1;
        var s = new Salon { Nombre = nombre, Descripcion = descripcion, Orden = orden, ModoVisualizacion = "diseno" };
        db.Salones.Add(s);
        db.SaveChanges();
        return s;
    }

    public void ActualizarModo(int salonId, string modo)
    {
        using var db = _factory.CreateDbContext();
        var s = db.Salones.Find(salonId);
        if (s == null) return;
        s.ModoVisualizacion = modo;
        db.SaveChanges();
    }

    public void Renombrar(int salonId, string nombre, string? descripcion)
    {
        using var db = _factory.CreateDbContext();
        var s = db.Salones.Find(salonId);
        if (s == null) return;
        s.Nombre = nombre;
        s.Descripcion = descripcion;
        db.SaveChanges();
    }
}

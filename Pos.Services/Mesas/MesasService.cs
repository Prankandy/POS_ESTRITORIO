using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Domain.Enums;

namespace Pos.Services.Mesas;

/// <summary>CRUD de mesas, estados y persistencia del diseño del salón.</summary>
public class MesasService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public MesasService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<Mesa> PorSalon(int salonId)
    {
        using var db = _factory.CreateDbContext();
        return db.Mesas.AsNoTracking()
            .Where(m => m.SalonId == salonId && m.Activa)
            .OrderBy(m => m.ZIndex).ThenBy(m => m.Numero)
            .ToList();
    }

    /// <summary>Todas las mesas activas (para resolver número/nombre en la pantalla de cocina).</summary>
    public List<Mesa> Todas()
    {
        using var db = _factory.CreateDbContext();
        return db.Mesas.AsNoTracking().Where(m => m.Activa).ToList();
    }

    public Mesa Crear(int salonId)
    {
        using var db = _factory.CreateDbContext();
        int numero = (db.Mesas.Where(m => m.SalonId == salonId).Select(m => (int?)m.Numero).Max() ?? 0) + 1;
        var mesa = new Mesa
        {
            SalonId = salonId,
            Numero = numero,
            Nombre = $"Mesa {numero}",
            Capacidad = 4,
            Estado = EstadoMesa.Disponible,
            PosicionX = 60,
            PosicionY = 60,
            Ancho = 130,
            Alto = 100,
            Forma = FormaMesa.Rectangular,
            ZIndex = numero
        };
        db.Mesas.Add(mesa);
        db.SaveChanges();
        return mesa;
    }

    public void Eliminar(int mesaId)
    {
        using var db = _factory.CreateDbContext();
        var m = db.Mesas.Find(mesaId);
        if (m == null) return;
        db.Mesas.Remove(m);
        db.SaveChanges();
    }

    public void CambiarEstado(int mesaId, string estado)
    {
        using var db = _factory.CreateDbContext();
        var m = db.Mesas.Find(mesaId);
        if (m == null) return;
        m.Estado = estado;
        db.SaveChanges();
    }

    /// <summary>Persiste posición, tamaño, forma y datos de cada mesa (guardar diseño).</summary>
    public void GuardarLayout(IEnumerable<Mesa> mesas)
    {
        using var db = _factory.CreateDbContext();
        foreach (var m in mesas)
        {
            if (m.Id <= 0) continue;
            var e = db.Mesas.Find(m.Id);
            if (e == null) continue;
            e.PosicionX = m.PosicionX;
            e.PosicionY = m.PosicionY;
            e.Ancho = m.Ancho;
            e.Alto = m.Alto;
            e.Rotacion = m.Rotacion;
            e.Forma = m.Forma;
            e.Color = m.Color;
            e.Numero = m.Numero;
            e.Nombre = m.Nombre;
            e.Capacidad = m.Capacidad;
            e.ZIndex = m.ZIndex;
            e.Estado = m.Estado;
        }
        db.SaveChanges();
    }
}

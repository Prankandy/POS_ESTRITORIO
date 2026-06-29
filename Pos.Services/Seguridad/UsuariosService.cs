using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Seguridad;

/// <summary>CRUD de usuarios y consulta de roles.</summary>
public class UsuariosService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public UsuariosService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<Usuario> Listar()
    {
        using var db = _factory.CreateDbContext();
        return db.Usuarios.AsNoTracking().OrderBy(u => u.Nombre).ToList();
    }

    public List<Rol> Roles()
    {
        using var db = _factory.CreateDbContext();
        return db.Roles.AsNoTracking().Where(r => r.Activo).OrderBy(r => r.Nombre).ToList();
    }

    public Usuario Crear(string nombre, string username, Rol rol, string? pin, string passwordPlano, bool puedeConfigurar)
    {
        using var db = _factory.CreateDbContext();
        if (db.Usuarios.Any(u => u.Username == username))
            throw new InvalidOperationException("Ya existe un usuario con ese nombre de acceso.");
        var u = new Usuario
        {
            Nombre = nombre,
            Username = username,
            Rol = rol.Codigo,
            RolId = rol.Id,
            CodigoPin = string.IsNullOrWhiteSpace(pin) ? null : pin,
            PasswordHash = AuthService.HashPassword(string.IsNullOrEmpty(passwordPlano) ? "1234" : passwordPlano),
            PuedeConfigurar = puedeConfigurar,
            Activo = true
        };
        db.Usuarios.Add(u);
        db.SaveChanges();
        return u;
    }

    public void Actualizar(int id, string nombre, Rol rol, string? pin, bool activo, bool puedeConfigurar)
    {
        using var db = _factory.CreateDbContext();
        var u = db.Usuarios.Find(id);
        if (u == null) return;
        u.Nombre = nombre;
        u.Rol = rol.Codigo;
        u.RolId = rol.Id;
        u.CodigoPin = string.IsNullOrWhiteSpace(pin) ? null : pin;
        u.Activo = activo;
        u.PuedeConfigurar = puedeConfigurar;
        db.SaveChanges();
    }

    public void CambiarPassword(int id, string passwordPlano)
    {
        if (string.IsNullOrEmpty(passwordPlano)) return;
        using var db = _factory.CreateDbContext();
        var u = db.Usuarios.Find(id);
        if (u == null) return;
        u.PasswordHash = AuthService.HashPassword(passwordPlano);
        db.SaveChanges();
    }
}

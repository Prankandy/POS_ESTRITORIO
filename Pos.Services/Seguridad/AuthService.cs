using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Services.Configuracion;

namespace Pos.Services.Seguridad;

/// <summary>Autenticación por usuario/contraseña y por PIN, y establecimiento de la sesión.</summary>
public class AuthService
{
    private readonly IDbContextFactory<PosDbContext> _factory;
    private readonly PermissionService _permisos;
    private readonly ModulosService _modulos;
    private readonly SesionActual _sesion;

    public AuthService(
        IDbContextFactory<PosDbContext> factory,
        PermissionService permisos,
        ModulosService modulos,
        SesionActual sesion)
    {
        _factory = factory;
        _permisos = permisos;
        _modulos = modulos;
        _sesion = sesion;
    }

    public static string HashPassword(string plano) => BCrypt.Net.BCrypt.HashPassword(plano);

    public static bool VerifyPassword(string plano, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(plano, hash); }
        catch { return false; }
    }

    /// <summary>Inicia sesión con usuario y contraseña. Devuelve null si las credenciales son inválidas.</summary>
    public Usuario? IniciarSesion(string usuario, string password)
    {
        using var db = _factory.CreateDbContext();
        var u = db.Usuarios.FirstOrDefault(x => x.Username == usuario && x.Activo);
        if (u == null || !VerifyPassword(password, u.PasswordHash)) return null;
        RegistrarIngreso(db, u);
        EstablecerSesion(u);
        return u;
    }

    /// <summary>Inicia sesión por PIN (cambio rápido de cajero). Devuelve null si no hay coincidencia.</summary>
    public Usuario? IniciarSesionConPin(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin)) return null;
        using var db = _factory.CreateDbContext();
        var u = db.Usuarios.FirstOrDefault(x => x.CodigoPin == pin && x.Activo);
        if (u == null) return null;
        RegistrarIngreso(db, u);
        EstablecerSesion(u);
        return u;
    }

    public void CerrarSesion() => _sesion.Cerrar();

    private static void RegistrarIngreso(PosDbContext db, Usuario u)
    {
        u.UltimoLogin = DateTime.Now;
        db.SaveChanges();
    }

    private void EstablecerSesion(Usuario u)
    {
        var permisos = _permisos.ObtenerPermisos(u.Id, u.RolId, u.Rol);
        var modulos = _modulos.ModulosHabilitados();
        _sesion.Establecer(u, permisos, modulos);
    }
}

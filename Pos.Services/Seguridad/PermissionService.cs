using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Enums;

namespace Pos.Services.Seguridad;

/// <summary>
/// Calcula el conjunto de permisos efectivos de un usuario, replicando la lógica de
/// usuario_tiene_permiso del sistema de referencia: denegación explícita gana, y los
/// permisos se conceden por rol (rol_permisos) o por usuario (usuario_permisos 'conceder').
/// </summary>
public class PermissionService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public PermissionService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public HashSet<string> ObtenerPermisos(int usuarioId, int? rolId, string rolCodigo)
    {
        using var db = _factory.CreateDbContext();

        // El admin tiene todo (además omite chequeos en SesionActual).
        if (string.Equals(rolCodigo, RolCodigo.Admin, StringComparison.OrdinalIgnoreCase))
            return db.Permisos.Select(p => p.Codigo).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var concedidosPorRol = rolId == null
            ? Enumerable.Empty<string>()
            : from rp in db.RolPermisos
              join p in db.Permisos on rp.PermisoId equals p.Id
              where rp.RolId == rolId
              select p.Codigo;

        var concedidosPorUsuario = from up in db.UsuarioPermisos
                                   join p in db.Permisos on up.PermisoId equals p.Id
                                   where up.UsuarioId == usuarioId && up.Tipo == TipoPermisoUsuario.Conceder
                                   select p.Codigo;

        var denegadosPorUsuario = (from up in db.UsuarioPermisos
                                   join p in db.Permisos on up.PermisoId equals p.Id
                                   where up.UsuarioId == usuarioId && up.Tipo == TipoPermisoUsuario.Denegar
                                   select p.Codigo).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var efectivos = concedidosPorRol
            .Concat(concedidosPorUsuario)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        efectivos.ExceptWith(denegadosPorUsuario);
        return efectivos;
    }
}

using System.ComponentModel.DataAnnotations.Schema;
using Pos.Domain.Abstractions;

namespace Pos.Domain.Entities;

[Table("usuarios")]
public class Usuario : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    [Column("usuario")] public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    /// <summary>Código de rol en texto (p. ej. "admin"). El rol "admin" omite chequeos de permiso.</summary>
    public string Rol { get; set; } = null!;
    public string? CodigoPin { get; set; }
    public bool PuedeConfigurar { get; set; }
    public bool Activo { get; set; } = true;
    public string? Telefono { get; set; }
    public string? FotoUrl { get; set; }
    public string? Turno { get; set; }
    public DateTime? UltimoLogin { get; set; }
    public int? RolId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("roles")]
public class Rol : IHasCreatedAt, IHasUpdatedAt
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Codigo { get; set; } = null!;
    public string? Descripcion { get; set; }
    public bool EsSistema { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[Table("permisos")]
public class Permiso : IHasCreatedAt
{
    public int Id { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string Modulo { get; set; } = null!;
    public string Accion { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

[Table("rol_permisos")]
public class RolPermiso : IHasCreatedAt
{
    public int Id { get; set; }
    public int? RolId { get; set; }
    public int? PermisoId { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("usuario_permisos")]
public class UsuarioPermiso : IHasCreatedAt
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    public int? PermisoId { get; set; }
    /// <summary>"conceder" o "denegar" (denegar gana).</summary>
    public string Tipo { get; set; } = "conceder";
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

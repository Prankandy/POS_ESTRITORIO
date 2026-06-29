using Pos.Domain.Entities;
using Pos.Domain.Enums;

namespace Pos.Services.Seguridad;

/// <summary>
/// Estado de la sesión activa (usuario, permisos y módulos habilitados).
/// Singleton: en WinForms hay un único usuario por proceso.
/// </summary>
public class SesionActual
{
    private readonly HashSet<string> _permisos = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _modulos = new(StringComparer.OrdinalIgnoreCase);

    public Usuario? Usuario { get; private set; }
    public bool Autenticado => Usuario != null;
    public string Rol => Usuario?.Rol ?? string.Empty;

    /// <summary>El rol "admin" omite los chequeos de permiso (igual que el sistema de referencia).</summary>
    public bool EsAdmin => string.Equals(Rol, RolCodigo.Admin, StringComparison.OrdinalIgnoreCase);

    public void Establecer(Usuario usuario, IEnumerable<string> permisos, IEnumerable<string> modulosHabilitados)
    {
        Usuario = usuario;
        _permisos.Clear();
        foreach (var p in permisos) _permisos.Add(p);
        _modulos.Clear();
        foreach (var m in modulosHabilitados) _modulos.Add(m);
    }

    public void Cerrar()
    {
        Usuario = null;
        _permisos.Clear();
        _modulos.Clear();
    }

    public bool TienePermiso(string codigo) => EsAdmin || _permisos.Contains(codigo);

    public bool TieneAlgunPermiso(params string[] codigos) =>
        EsAdmin || codigos.Any(_permisos.Contains);

    public bool ModuloHabilitado(string codigo) => _modulos.Contains(codigo);

    public IReadOnlyCollection<string> Permisos => _permisos;
}

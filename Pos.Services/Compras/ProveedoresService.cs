using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Compras;

/// <summary>CRUD de proveedores.</summary>
public class ProveedoresService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public ProveedoresService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<Proveedor> Listar()
    {
        using var db = _factory.CreateDbContext();
        return db.Proveedores.AsNoTracking().Where(p => p.Activo).OrderBy(p => p.RazonSocial).ToList();
    }

    public Proveedor Crear(string razonSocial, string tipoDoc, string numeroDoc, string? telefono, string? email, int plazoPago, string? contacto)
    {
        using var db = _factory.CreateDbContext();
        var p = new Proveedor
        {
            RazonSocial = razonSocial, TipoDocumento = tipoDoc, NumeroDocumento = numeroDoc,
            Telefono = telefono, Email = email, PlazoPago = plazoPago, NombreContacto = contacto, Activo = true
        };
        db.Proveedores.Add(p);
        db.SaveChanges();
        return p;
    }

    public void Actualizar(int id, string razonSocial, string tipoDoc, string numeroDoc, string? telefono, string? email, int plazoPago, string? contacto)
    {
        using var db = _factory.CreateDbContext();
        var p = db.Proveedores.Find(id);
        if (p == null) return;
        p.RazonSocial = razonSocial; p.TipoDocumento = tipoDoc; p.NumeroDocumento = numeroDoc;
        p.Telefono = telefono; p.Email = email; p.PlazoPago = plazoPago; p.NombreContacto = contacto;
        db.SaveChanges();
    }

    public void Desactivar(int id)
    {
        using var db = _factory.CreateDbContext();
        var p = db.Proveedores.Find(id);
        if (p == null) return;
        p.Activo = false;
        db.SaveChanges();
    }
}

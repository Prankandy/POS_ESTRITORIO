using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Services.Clientes;

/// <summary>CRUD y búsqueda de clientes.</summary>
public class ClientesService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public ClientesService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    public List<Cliente> Listar()
    {
        using var db = _factory.CreateDbContext();
        return db.Clientes.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.Nombre).ToList();
    }

    public List<Cliente> Buscar(string texto, int limite = 20)
    {
        if (string.IsNullOrWhiteSpace(texto)) return Listar().Take(limite).ToList();
        using var db = _factory.CreateDbContext();
        var t = texto.Trim();
        return db.Clientes.AsNoTracking()
            .Where(c => c.Activo && (c.Nombre.Contains(t) || c.NumeroDocumento.Contains(t)))
            .OrderBy(c => c.Nombre).Take(limite).ToList();
    }

    public Cliente Crear(string tipoDoc, string numDoc, string nombre, string? telefono, string? email, bool esJuridica)
    {
        using var db = _factory.CreateDbContext();
        if (db.Clientes.Any(c => c.NumeroDocumento == numDoc))
            throw new InvalidOperationException("Ya existe un cliente con ese documento.");
        var c = new Cliente
        {
            TipoDocumento = tipoDoc,
            NumeroDocumento = numDoc,
            Nombre = nombre,
            Telefono = telefono,
            Email = email,
            TipoPersonaId = esJuridica ? 2 : 1,
            Activo = true,
            EsEditable = true
        };
        db.Clientes.Add(c);
        db.SaveChanges();
        return c;
    }

    public void Actualizar(int id, string tipoDoc, string numDoc, string nombre, string? telefono, string? email, bool esJuridica)
    {
        using var db = _factory.CreateDbContext();
        var c = db.Clientes.Find(id);
        if (c == null) return;
        c.TipoDocumento = tipoDoc; c.NumeroDocumento = numDoc; c.Nombre = nombre;
        c.Telefono = telefono; c.Email = email; c.TipoPersonaId = esJuridica ? 2 : 1;
        db.SaveChanges();
    }
}

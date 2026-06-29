using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;
using Pos.Domain.Enums;

namespace Pos.Services.Mesas;

/// <summary>Ítem de una nueva comanda.</summary>
public record ItemComandaInput(int ProductoId, int? VarianteId, int Cantidad, decimal Precio, string? Notas);

/// <summary>Gestión de comandas (pedidos a cocina) por mesa.</summary>
public class ComandasService
{
    private readonly IDbContextFactory<PosDbContext> _factory;

    public ComandasService(IDbContextFactory<PosDbContext> factory) => _factory = factory;

    private static readonly string[] EstadosActivos =
        { EstadoComanda.Pendiente, EstadoComanda.EnPreparacion, EstadoComanda.Completada };

    public Comanda CrearComanda(int mesaId, string? notas, List<ItemComandaInput> items, string? usuario, int? meseroId = null, string? meseroNombre = null)
    {
        if (items.Count == 0) throw new InvalidOperationException("La comanda no tiene productos.");

        using var db = _factory.CreateDbContext();
        using var tx = db.Database.BeginTransaction();

        int consecutivo = db.Comandas.Count() + 1;
        var comanda = new Comanda
        {
            NumeroComanda = $"CMD-{consecutivo:D6}",
            MesaId = mesaId,
            MeseroId = meseroId,
            MeseroNombre = meseroNombre,
            Estado = EstadoComanda.Pendiente,
            NotasGenerales = notas,
            Usuario = usuario
        };
        db.Comandas.Add(comanda);
        db.SaveChanges();

        // Resolución de zona por categoría (bebidas → Barra, resto → Cocina).
        var zonas = db.ZonasCocina.Where(z => z.Activa).ToList();
        int? zonaCocina = zonas.FirstOrDefault(z => z.Nombre == "Cocina")?.Id ?? zonas.FirstOrDefault()?.Id;
        int? zonaBarra = zonas.FirstOrDefault(z => z.Nombre == "Barra")?.Id ?? zonaCocina;
        var prodIds = items.Select(i => i.ProductoId).Distinct().ToList();
        var prodCat = db.Productos.Where(p => prodIds.Contains(p.Id)).Select(p => new { p.Id, p.CategoriaId }).ToList();
        var catNombre = db.Categorias.ToDictionary(c => c.Id, c => c.Nombre.ToLowerInvariant());

        int? ZonaDe(int productoId)
        {
            var pc = prodCat.FirstOrDefault(x => x.Id == productoId);
            if (pc?.CategoriaId is int cid && catNombre.TryGetValue(cid, out var nom) && nom.Contains("bebida"))
                return zonaBarra;
            return zonaCocina;
        }

        foreach (var it in items)
        {
            db.DetallesComanda.Add(new DetalleComanda
            {
                ComandaId = comanda.Id,
                ProductoId = it.ProductoId,
                VarianteId = it.VarianteId,
                Cantidad = it.Cantidad,
                PrecioUnitario = it.Precio,
                Subtotal = it.Precio * it.Cantidad,
                Notas = it.Notas,
                ZonaCocinaId = ZonaDe(it.ProductoId),
                Estado = EstadoDetalleComanda.Pendiente
            });
        }

        // La mesa pasa a ocupada.
        var mesa = db.Mesas.Find(mesaId);
        if (mesa != null) mesa.Estado = EstadoMesa.Ocupada;

        db.SaveChanges();
        tx.Commit();

        comanda.Detalles = db.DetallesComanda.Where(d => d.ComandaId == comanda.Id).ToList();
        return comanda;
    }

    public List<Comanda> ActivasPorMesa(int mesaId)
    {
        using var db = _factory.CreateDbContext();
        var comandas = db.Comandas.AsNoTracking()
            .Where(c => c.MesaId == mesaId && EstadosActivos.Contains(c.Estado))
            .OrderBy(c => c.CreatedAt)
            .ToList();
        var ids = comandas.Select(c => c.Id).ToList();
        var detalles = db.DetallesComanda.AsNoTracking()
            .Where(d => d.ComandaId != null && ids.Contains(d.ComandaId.Value) && d.Estado != EstadoDetalleComanda.Anulado)
            .ToList();
        foreach (var c in comandas)
            c.Detalles = detalles.Where(d => d.ComandaId == c.Id).ToList();
        return comandas;
    }

    /// <summary>Todos los detalles activos (no anulados) de las comandas activas de la mesa.</summary>
    public List<DetalleComanda> DetallesActivosPorMesa(int mesaId)
    {
        using var db = _factory.CreateDbContext();
        var ids = db.Comandas.Where(c => c.MesaId == mesaId && EstadosActivos.Contains(c.Estado)).Select(c => c.Id).ToList();
        return db.DetallesComanda.AsNoTracking()
            .Where(d => d.ComandaId != null && ids.Contains(d.ComandaId.Value) && d.Estado != EstadoDetalleComanda.Anulado)
            .ToList();
    }

    public decimal TotalMesa(int mesaId)
        => DetallesActivosPorMesa(mesaId).Sum(d => d.Subtotal);

    /// <summary>Marca como facturadas las comandas activas de la mesa y deja la mesa en estado facturada.</summary>
    public void FacturarMesa(int mesaId, int facturaId)
    {
        using var db = _factory.CreateDbContext();
        using var tx = db.Database.BeginTransaction();

        var comandas = db.Comandas.Where(c => c.MesaId == mesaId && EstadosActivos.Contains(c.Estado)).ToList();
        var ids = comandas.Select(c => c.Id).ToList();
        foreach (var c in comandas) { c.Estado = EstadoComanda.Facturada; c.FacturaId = facturaId; }

        var detalles = db.DetallesComanda.Where(d => d.ComandaId != null && ids.Contains(d.ComandaId.Value)).ToList();
        foreach (var d in detalles) d.FacturaId = facturaId;

        var mesa = db.Mesas.Find(mesaId);
        if (mesa != null) mesa.Estado = EstadoMesa.Facturada;

        db.SaveChanges();
        tx.Commit();
    }

    /// <summary>Todas las comandas activas (para la pantalla de cocina), con sus detalles no anulados.</summary>
    public List<Comanda> ActivasGlobal()
    {
        using var db = _factory.CreateDbContext();
        var comandas = db.Comandas.AsNoTracking()
            .Where(c => EstadosActivos.Contains(c.Estado))
            .OrderBy(c => c.CreatedAt)
            .ToList();
        var ids = comandas.Select(c => c.Id).ToList();
        var detalles = db.DetallesComanda.AsNoTracking()
            .Where(d => d.ComandaId != null && ids.Contains(d.ComandaId.Value) && d.Estado != EstadoDetalleComanda.Anulado)
            .ToList();
        foreach (var c in comandas) c.Detalles = detalles.Where(d => d.ComandaId == c.Id).ToList();
        return comandas;
    }

    public List<ZonaCocina> ZonasActivas()
    {
        using var db = _factory.CreateDbContext();
        return db.ZonasCocina.AsNoTracking().Where(z => z.Activa).OrderBy(z => z.Orden).ToList();
    }

    /// <summary>Avanza el estado de un ítem: pendiente → preparando → listo → entregado.</summary>
    public void AvanzarDetalle(int detalleId)
    {
        using var db = _factory.CreateDbContext();
        var d = db.DetallesComanda.Find(detalleId);
        if (d == null) return;
        d.Estado = d.Estado switch
        {
            EstadoDetalleComanda.Pendiente => EstadoDetalleComanda.Preparando,
            EstadoDetalleComanda.Preparando => EstadoDetalleComanda.Listo,
            EstadoDetalleComanda.Listo => EstadoDetalleComanda.Entregado,
            _ => d.Estado
        };
        db.SaveChanges();
    }

    /// <summary>Marca todos los ítems como listos y la comanda como completada.</summary>
    public void MarcarComandaCompletada(int comandaId)
    {
        using var db = _factory.CreateDbContext();
        var c = db.Comandas.Find(comandaId);
        if (c == null) return;
        var detalles = db.DetallesComanda.Where(d => d.ComandaId == comandaId && d.Estado != EstadoDetalleComanda.Anulado).ToList();
        foreach (var d in detalles)
            if (d.Estado != EstadoDetalleComanda.Entregado) d.Estado = EstadoDetalleComanda.Listo;
        c.Estado = EstadoComanda.Completada;
        db.SaveChanges();
    }

    public void AnularDetalle(int detalleId, string motivo, int? usuarioId)
    {
        using var db = _factory.CreateDbContext();
        var d = db.DetallesComanda.Find(detalleId);
        if (d == null) return;
        d.Estado = EstadoDetalleComanda.Anulado;
        d.MotivoAnulacion = motivo;
        d.AnuladoPor = usuarioId;
        d.AnuladoAt = DateTime.Now;
        db.SaveChanges();
    }
}

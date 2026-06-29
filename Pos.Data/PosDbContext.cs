using System.Text;
using Microsoft.EntityFrameworkCore;
using Pos.Domain.Abstractions;
using Pos.Domain.Entities;

namespace Pos.Data;

/// <summary>
/// Contexto EF Core para la base SQLite local. Aplica convenciones de nombres
/// snake_case (para coincidir con el esquema del sistema de referencia), almacena
/// los <see cref="decimal"/> como TEXT (precisión de moneda) y actualiza
/// automáticamente las marcas created_at / updated_at.
/// </summary>
public class PosDbContext : DbContext
{
    public PosDbContext(DbContextOptions<PosDbContext> options) : base(options) { }

    // Seguridad
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<RolPermiso> RolPermisos => Set<RolPermiso>();
    public DbSet<UsuarioPermiso> UsuarioPermisos => Set<UsuarioPermiso>();

    // Configuración / catálogos de sistema
    public DbSet<ConfiguracionSistema> ConfiguracionSistema => Set<ConfiguracionSistema>();
    public DbSet<ModuloSistema> ModulosSistema => Set<ModuloSistema>();
    public DbSet<ModuloItem> ModulosItems => Set<ModuloItem>();
    public DbSet<ResolucionElectronica> ResolucionesElectronicas => Set<ResolucionElectronica>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();

    // Catálogo de productos
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<ProductoVariante> ProductosVariantes => Set<ProductoVariante>();

    // Ventas
    public DbSet<MetodoPago> MetodosPago => Set<MetodoPago>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<DetalleFactura> DetallesFactura => Set<DetalleFactura>();
    public DbSet<FacturaMetodoPago> FacturaMetodosPago => Set<FacturaMetodoPago>();

    // Mesas / salones
    public DbSet<Salon> Salones => Set<Salon>();
    public DbSet<Mesa> Mesas => Set<Mesa>();
    public DbSet<Mesero> Meseros => Set<Mesero>();
    public DbSet<ZonaCocina> ZonasCocina => Set<ZonaCocina>();
    public DbSet<ObjetoDecorativo> ObjetosDecorativos => Set<ObjetoDecorativo>();
    public DbSet<Comanda> Comandas => Set<Comanda>();
    public DbSet<DetalleComanda> DetallesComanda => Set<DetalleComanda>();

    // Insumos / recetas (BOM)
    public DbSet<CategoriaInsumo> CategoriasInsumos => Set<CategoriaInsumo>();
    public DbSet<UnidadMedida> UnidadesMedida => Set<UnidadMedida>();
    public DbSet<Insumo> Insumos => Set<Insumo>();
    public DbSet<MovimientoInsumo> MovimientosInsumos => Set<MovimientoInsumo>();
    public DbSet<Receta> Recetas => Set<Receta>();
    public DbSet<RecetaInsumo> RecetaInsumos => Set<RecetaInsumo>();

    // Compras / cuentas por cobrar
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<CuentaPorCobrar> CuentasPorCobrar => Set<CuentaPorCobrar>();
    public DbSet<AbonoCxc> AbonosCxc => Set<AbonoCxc>();

    // Facturación electrónica (DIAN / Factus)
    public DbSet<ConfiguracionFactus> ConfiguracionFactus => Set<ConfiguracionFactus>();
    public DbSet<FacturaElectronica> FacturasElectronicas => Set<FacturaElectronica>();
    public DbSet<HistorialResolucion> HistorialResoluciones => Set<HistorialResolucion>();

    // Caja e inventario
    public DbSet<Caja> Cajas => Set<Caja>();
    public DbSet<AperturaCaja> AperturasCaja => Set<AperturaCaja>();
    public DbSet<CierreCaja> CierresCaja => Set<CierreCaja>();
    public DbSet<MovimientoCaja> MovimientosCaja => Set<MovimientoCaja>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            // Si la entidad no tiene [Table], usar snake_case del nombre CLR.
            var tableName = entity.GetTableName();
            if (!string.IsNullOrEmpty(tableName) && tableName == entity.ClrType.Name)
                entity.SetTableName(ToSnakeCase(tableName));

            foreach (var property in entity.GetProperties())
            {
                // Respetar [Column] explícito; si no, convertir a snake_case.
                var current = property.GetColumnName();
                if (current == property.Name)
                    property.SetColumnName(ToSnakeCase(property.Name));

                // Moneda y porcentajes: almacenar decimal como TEXT (sin pérdida).
                if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                    property.SetColumnType("TEXT");
            }
        }

        // Índice único para idempotencia de facturas (evita doble cobro en reintentos).
        modelBuilder.Entity<Factura>()
            .HasIndex(f => f.IdempotencyKey)
            .IsUnique()
            .HasFilter("idempotency_key IS NOT NULL");

        modelBuilder.Entity<Factura>().HasIndex(f => f.NumeroFactura);
        modelBuilder.Entity<Producto>().HasIndex(p => p.CodigoBarras);
        modelBuilder.Entity<Producto>().HasIndex(p => p.Sku);
        modelBuilder.Entity<ProductoVariante>().HasIndex(v => v.CodigoBarras);
        modelBuilder.Entity<ProductoVariante>().HasIndex(v => v.Sku);
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Permiso>().HasIndex(p => p.Codigo).IsUnique();
        modelBuilder.Entity<Rol>().HasIndex(r => r.Codigo).IsUnique();
        modelBuilder.Entity<MetodoPago>().HasIndex(m => m.CodigoDian);

        // Relaciones explícitas de la factura (FKs ya presentes como escalares).
        modelBuilder.Entity<DetalleFactura>()
            .HasOne(d => d.Factura)
            .WithMany(f => f.Detalles)
            .HasForeignKey(d => d.FacturaId);

        modelBuilder.Entity<FacturaMetodoPago>()
            .HasOne(fp => fp.Factura)
            .WithMany(f => f.MetodosPago)
            .HasForeignKey(fp => fp.FacturaId);

        modelBuilder.Entity<DetalleComanda>()
            .HasOne(d => d.Comanda)
            .WithMany(c => c.Detalles)
            .HasForeignKey(d => d.ComandaId);

        modelBuilder.Entity<Comanda>().HasIndex(c => c.MesaId);
        modelBuilder.Entity<Comanda>().HasIndex(c => c.NumeroComanda);

        modelBuilder.Entity<RecetaInsumo>()
            .HasOne(ri => ri.Receta)
            .WithMany(r => r.Insumos)
            .HasForeignKey(ri => ri.RecetaId);

        modelBuilder.Entity<Receta>().HasIndex(r => r.ProductoId);
        modelBuilder.Entity<MovimientoInsumo>().HasIndex(m => m.InsumoId);
    }

    public override int SaveChanges()
    {
        AplicarMarcasTiempo();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AplicarMarcasTiempo();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void AplicarMarcasTiempo()
    {
        var ahora = DateTime.Now;
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added && entry.Entity is IHasCreatedAt creado && creado.CreatedAt == default)
                creado.CreatedAt = ahora;

            if (entry.Entity is IHasUpdatedAt actualizado)
            {
                if (entry.State == EntityState.Added && actualizado.UpdatedAt == default)
                    actualizado.UpdatedAt = ahora;
                else if (entry.State == EntityState.Modified)
                    actualizado.UpdatedAt = ahora;
            }
        }
    }

    internal static string ToSnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;
        var sb = new StringBuilder(name.Length + 8);
        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            if (char.IsUpper(c))
            {
                if (i > 0) sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }
}

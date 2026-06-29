using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Pos.Data;
using Pos.Data.Seed;
using Pos.Services.Seguridad;

namespace Pos.Services;

/// <summary>Aplica las migraciones pendientes y siembra los datos base en el arranque.</summary>
public class DatabaseInitializer
{
    private readonly IDbContextFactory<PosDbContext> _factory;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(IDbContextFactory<PosDbContext> factory, ILogger<DatabaseInitializer> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public void Inicializar()
    {
        using var db = _factory.CreateDbContext();
        _logger.LogInformation("Aplicando migraciones de base de datos...");
        db.Database.Migrate();
        _logger.LogInformation("Sembrando datos base...");
        SeedData.EnsureSeeded(db, AuthService.HashPassword);
        SeedData.SeedCatalogoDemo(db); // catálogo demo (solo si no hay productos)
        SeedData.SeedZonasCocina(db);  // zonas de cocina por defecto
        SeedData.SeedInsumosDemo(db);  // unidades, insumos y receta demo (BOM)
        SeedData.SeedMesasDemo(db);    // salón + mesas demo (solo si no hay salones)
        _logger.LogInformation("Base de datos lista.");
    }
}

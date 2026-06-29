using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Pos.Data;

public static class DependencyInjection
{
    /// <summary>Construye la cadena de conexión SQLite con claves foráneas activas.</summary>
    public static string BuildConnectionString(string dbPath)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            ForeignKeys = true,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        };
        return builder.ToString();
    }

    /// <summary>
    /// Registra un <see cref="IDbContextFactory{PosDbContext}"/> apuntando al archivo SQLite indicado.
    /// En WinForms se usa un factory para crear contextos cortos por operación (evita capturar un
    /// DbContext scoped en servicios singleton y problemas de concurrencia entre formularios).
    /// </summary>
    public static IServiceCollection AddPosData(this IServiceCollection services, string dbPath)
    {
        var connectionString = BuildConnectionString(dbPath);
        services.AddSingleton<SqlitePragmaInterceptor>();
        services.AddDbContextFactory<PosDbContext>((sp, options) =>
        {
            options.UseSqlite(connectionString);
            options.AddInterceptors(sp.GetRequiredService<SqlitePragmaInterceptor>());
        });
        return services;
    }
}

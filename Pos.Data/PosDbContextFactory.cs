using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Pos.Data;

/// <summary>
/// Factory de tiempo de diseño usada por las herramientas de EF Core
/// (dotnet ef migrations / database update). No se usa en ejecución.
/// </summary>
public sealed class PosDbContextFactory : IDesignTimeDbContextFactory<PosDbContext>
{
    public PosDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PosDbContext>()
            .UseSqlite(DependencyInjection.BuildConnectionString("pos_design.db"))
            .Options;
        return new PosDbContext(options);
    }
}

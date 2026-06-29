namespace Pos_Comidas_Rapidas.Infraestructura;

/// <summary>
/// Rutas de datos de la aplicación. Todo se guarda junto al ejecutable (app autocontenida):
/// la base de datos en la carpeta "BD" y los registros en "logs".
/// </summary>
public static class AppPaths
{
    /// <summary>Carpeta del ejecutable (donde están el .exe y los binarios).</summary>
    public static string BaseDir { get; } = AppContext.BaseDirectory;

    /// <summary>Carpeta de la base de datos: &lt;app&gt;\BD</summary>
    public static string DbDir { get; } = Path.Combine(BaseDir, "BD");

    /// <summary>Archivo SQLite: &lt;app&gt;\BD\pos.db</summary>
    public static string DbPath => Path.Combine(DbDir, "pos.db");

    /// <summary>Carpeta de registros: &lt;app&gt;\logs</summary>
    public static string LogsDir => Path.Combine(BaseDir, "logs");

    public static void EnsureDirs()
    {
        Directory.CreateDirectory(DbDir);
        Directory.CreateDirectory(LogsDir);
    }
}

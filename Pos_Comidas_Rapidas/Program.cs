using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Pos.Services;
using Pos_Comidas_Rapidas.Forms;
using Pos_Comidas_Rapidas.Infraestructura;

namespace Pos_Comidas_Rapidas;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        // Modos sin bucle de UI: inicializar BD, venta de prueba o smoke test de formularios.
        bool soloInicializar = args.Any(a => string.Equals(a, "--initdb", StringComparison.OrdinalIgnoreCase));
        bool selfTest = args.Any(a => string.Equals(a, "--selftest", StringComparison.OrdinalIgnoreCase));
        bool uiTest = args.Any(a => string.Equals(a, "--uitest", StringComparison.OrdinalIgnoreCase));

        // Configuración de WinForms (DPI/fuente/estilos): necesaria salvo en modos de pura BD/servicios.
        if (!soloInicializar && !selfTest)
            ApplicationConfiguration.Initialize();
        AppPaths.EnsureDirs();

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
            .WriteTo.File(Path.Combine(AppPaths.LogsDir, "pos-.log"), rollingInterval: RollingInterval.Day)
            .WriteTo.Console()
            .CreateLogger();

        try
        {
            var builder = Host.CreateApplicationBuilder();
            builder.Services.AddSerilog();
            builder.Services.AddPosServices(AppPaths.DbPath);
            builder.Services.AddTransient<FrmLogin>();
            builder.Services.AddTransient<FrmShell>();
            builder.Services.AddTransient<Forms.UcInicio>();
            builder.Services.AddTransient<Forms.UcPuntoVenta>();
            builder.Services.AddTransient<Forms.UcMesas>();
            builder.Services.AddTransient<Forms.UcCocina>();
            builder.Services.AddTransient<Forms.UcInsumos>();
            builder.Services.AddTransient<Forms.UcConfigFactus>();
            builder.Services.AddTransient<Forms.UcResoluciones>();
            builder.Services.AddTransient<Forms.UcRecetas>();
            builder.Services.AddTransient<Forms.UcHistorial>();
            builder.Services.AddTransient<Forms.UcConfiguracion>();
            builder.Services.AddTransient<Forms.UcReportes>();
            builder.Services.AddTransient<Forms.UcCuentasPorCobrar>();
            builder.Services.AddTransient<Forms.UcProveedores>();
            builder.Services.AddTransient<Forms.UcClientes>();
            builder.Services.AddTransient<Forms.UcCaja>();
            builder.Services.AddTransient<Forms.UcHistorialCierres>();

            using var host = builder.Build();
            var sp = host.Services;

            // Migrar + sembrar la base de datos antes de mostrar la UI.
            sp.GetRequiredService<DatabaseInitializer>().Inicializar();

            if (soloInicializar)
            {
                VerificarSeed(sp);
                Log.Information("Inicialización de BD completada (modo --initdb). Ruta: {Db}", AppPaths.DbPath);
                return;
            }

            if (selfTest)
            {
                SelfTest.Ejecutar(sp);
                return;
            }

            if (uiTest)
            {
                UiSmokeTest.Ejecutar(sp);
                return;
            }

            // Las excepciones del hilo de UI se registran y se muestran sin tumbar la aplicación
            // (antes cualquier excepción en el bucle de mensajes salía por el catch de arranque y cerraba todo).
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) =>
            {
                Log.Error(e.Exception, "Excepción no controlada en el hilo de UI");
                MessageBox.Show(
                    "Ocurrió un error inesperado (la aplicación seguirá abierta):\n\n" + e.Exception.Message,
                    "Pos Comidas Rápidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            EjecutarBucleSesion(sp);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Error fatal en el arranque de la aplicación");
            MessageBox.Show(
                "Ocurrió un error al iniciar la aplicación:\n\n" + ex.Message,
                "Pos Comidas Rápidas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static void VerificarSeed(IServiceProvider sp)
    {
        using var db = sp.GetRequiredService<Microsoft.EntityFrameworkCore.IDbContextFactory<Pos.Data.PosDbContext>>().CreateDbContext();
        Log.Information("Seed -> roles={Roles} permisos={Permisos} rol_permisos={RP} metodos_pago={MP} " +
                        "departamentos={Dep} ciudades={Ciu} modulos={Mod} items={Items} config={Cfg} usuarios={Usr}",
            db.Roles.Count(), db.Permisos.Count(), db.RolPermisos.Count(), db.MetodosPago.Count(),
            db.Departamentos.Count(), db.Ciudades.Count(), db.ModulosSistema.Count(), db.ModulosItems.Count(),
            db.ConfiguracionSistema.Count(), db.Usuarios.Count());

        var admin = db.Usuarios.FirstOrDefault(u => u.Username == "admin");
        if (admin != null)
            Log.Information("Admin ok -> id={Id} rol={Rol} pin={Pin} verifyPwd={Ok}",
                admin.Id, admin.Rol, admin.CodigoPin,
                Pos.Services.Seguridad.AuthService.VerifyPassword("admin123", admin.PasswordHash));
    }

    private static void EjecutarBucleSesion(IServiceProvider sp)
    {
        while (true)
        {
            using (var login = sp.GetRequiredService<FrmLogin>())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return; // el usuario canceló el ingreso -> salir
            }

            var shell = sp.GetRequiredService<FrmShell>();
            Application.Run(shell);
            bool volverAlLogin = shell.CerrarSesionSolicitado;
            shell.Dispose();

            if (!volverAlLogin)
                return; // cerró la ventana principal -> salir
        }
    }
}

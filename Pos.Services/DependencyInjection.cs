using Microsoft.Extensions.DependencyInjection;
using Pos.Data;
using Pos.Services.Caja;
using Pos.Services.Configuracion;
using Pos.Services.Inventario;
using Pos.Services.Seguridad;
using Pos.Services.Ventas;

namespace Pos.Services;

public static class DependencyInjection
{
    /// <summary>Registra la capa de datos y los servicios de negocio.</summary>
    public static IServiceCollection AddPosServices(this IServiceCollection services, string dbPath)
    {
        services.AddPosData(dbPath);

        // Estado de sesión (único usuario por proceso).
        services.AddSingleton<SesionActual>();

        // Servicios de negocio (singletons; crean contextos cortos vía el factory).
        services.AddSingleton<PermissionService>();
        services.AddSingleton<UsuariosService>();
        services.AddSingleton<ModulosService>();
        services.AddSingleton<ConfiguracionService>();
        services.AddSingleton<AuthService>();
        services.AddSingleton<DatabaseInitializer>();

        // Ventas, inventario y caja.
        services.AddSingleton<NumeracionService>();
        services.AddSingleton<InventarioService>();
        services.AddSingleton<Inventario.RecetaService>();
        services.AddSingleton<Inventario.InsumosService>();
        services.AddSingleton<CajaService>();
        services.AddSingleton<FacturacionService>();
        services.AddSingleton<VentasConsultaService>();
        services.AddSingleton<Reportes.ReportesService>();

        // Clientes.
        services.AddSingleton<Clientes.ClientesService>();

        // Compras / cuentas por cobrar.
        services.AddSingleton<Compras.ProveedoresService>();
        services.AddSingleton<Compras.CxcService>();

        // Mesas / salones / comandas.
        services.AddSingleton<Mesas.SalonesService>();
        services.AddSingleton<Mesas.MesasService>();
        services.AddSingleton<Mesas.ComandasService>();

        // Facturación electrónica (DIAN / Factus).
        services.AddSingleton<FacturacionElectronica.FactusService>();
        services.AddSingleton<FacturacionElectronica.ResolucionesService>();

        // Impresión y PDF.
        services.AddSingleton<Impresion.ImpresionService>();
        services.AddSingleton<Pdf.PdfService>();

        // Catálogo (productos/categorías para el POS).
        services.AddSingleton<Catalogo.CatalogoService>();

        return services;
    }
}

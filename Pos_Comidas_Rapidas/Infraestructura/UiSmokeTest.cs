using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Pos.Services.Catalogo;
using Pos.Services.Configuracion;
using Pos.Services.Mesas;
using Pos.Services.Seguridad;
using Pos_Comidas_Rapidas.Controls;
using Pos_Comidas_Rapidas.Forms;

namespace Pos_Comidas_Rapidas.Infraestructura;

/// <summary>
/// Smoke test sin mostrar ventanas: construye cada formulario/control para detectar errores de
/// inicialización (controles ReaLTaiizor, tema, controles propios) que la compilación no detecta.
/// </summary>
public static class UiSmokeTest
{
    public static void Ejecutar(IServiceProvider sp)
    {
        var auth = sp.GetRequiredService<AuthService>();
        auth.IniciarSesion("admin", "admin123"); // poblar la sesión para los formularios

        int ok = 0, fallos = 0;
        void Probar(string nombre, Func<Control> crear)
        {
            try
            {
                using var c = crear();
                c.CreateControl(); // crea el handle y dispara la primera disposición
                Log.Information("UI OK: {Nombre}", nombre);
                ok++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "UI FALLO: {Nombre}", nombre);
                fallos++;
            }
        }

        Probar("BotonApple", () => new BotonApple { Text = "X", Width = 80, Height = 40 });
        Probar("TarjetaPanel", () => new TarjetaPanel { Width = 200, Height = 120 });
        Probar("BotonCard", () => new BotonCard { Titulo = "Prod", Subtitulo = "$1.000", Width = 150, Height = 90 });
        Probar("UcNumericKeypad", () => new UcNumericKeypad(true));
        Probar("FrmLogin", () => sp.GetRequiredService<FrmLogin>());
        Probar("UcInicio", () => sp.GetRequiredService<UcInicio>());
        Probar("UcPuntoVenta", () => sp.GetRequiredService<UcPuntoVenta>());
        Probar("UcMesas", () => sp.GetRequiredService<UcMesas>());
        Probar("UcCocina", () => sp.GetRequiredService<UcCocina>());
        Probar("UcInsumos", () => sp.GetRequiredService<UcInsumos>());
        Probar("UcConfigFactus", () => sp.GetRequiredService<UcConfigFactus>());
        Probar("UcResoluciones", () => sp.GetRequiredService<UcResoluciones>());
        Probar("UcRecetas", () => sp.GetRequiredService<UcRecetas>());
        Probar("UcHistorial", () => sp.GetRequiredService<UcHistorial>());
        Probar("UcConfiguracion", () => sp.GetRequiredService<UcConfiguracion>());
        Probar("UcReportes", () => sp.GetRequiredService<UcReportes>());
        Probar("UcCuentasPorCobrar", () => sp.GetRequiredService<UcCuentasPorCobrar>());
        Probar("UcProveedores", () => sp.GetRequiredService<UcProveedores>());
        Probar("UcClientes", () => sp.GetRequiredService<UcClientes>());
        Probar("UcCaja", () => sp.GetRequiredService<UcCaja>());
        Probar("UcHistorialCierres", () => sp.GetRequiredService<UcHistorialCierres>());
        Probar("FrmArqueo", () => new FrmArqueo(134000m));
        Probar("FrmShell", () => sp.GetRequiredService<FrmShell>());
        Probar("FrmMonto", () => new FrmMonto("Abrir caja", "Monto inicial:"));
        Probar("FrmMetodosPago", () => new FrmMetodosPago(34000m, sp.GetRequiredService<ConfiguracionService>().MetodosPagoActivos()));

        var salones = sp.GetRequiredService<SalonesService>().Activos();
        if (salones.Count > 0)
        {
            var mesas = sp.GetRequiredService<MesasService>().PorSalon(salones[0].Id);
            if (mesas.Count > 0)
                Probar("FrmComandar", () => new FrmComandar(mesas[0],
                    sp.GetRequiredService<CatalogoService>(), sp.GetRequiredService<ComandasService>(),
                    sp.GetRequiredService<Pos.Services.Impresion.ImpresionService>(), sp.GetRequiredService<SesionActual>()));
        }

        // Probar también el modo oscuro construyendo el shell con el tema alterno.
        Tema.Establecer(true);
        Probar("FrmShell (oscuro)", () => sp.GetRequiredService<FrmShell>());
        Probar("UcPuntoVenta (oscuro)", () => sp.GetRequiredService<UcPuntoVenta>());
        Tema.Establecer(false);

        CapturarImagenes(sp);

        Log.Information("UI smoke test -> OK={Ok} FALLOS={Fallos}", ok, fallos);
    }

    /// <summary>Renderiza algunos formularios a PNG (sin mostrarlos) para verificación visual.</summary>
    private static void CapturarImagenes(IServiceProvider sp)
    {
        var carpeta = Path.Combine(Path.GetTempPath(), "pos_capturas");
        Directory.CreateDirectory(carpeta);

        void Capturar(string nombre, Control c, int w, int h)
        {
            try
            {
                if (c is Form f) { f.StartPosition = FormStartPosition.Manual; f.WindowState = FormWindowState.Normal; }
                c.Size = new System.Drawing.Size(w, h);
                c.CreateControl();
                c.PerformLayout();
                Application.DoEvents();
                using var bmp = new System.Drawing.Bitmap(w, h);
                c.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, w, h));
                var ruta = Path.Combine(carpeta, nombre + ".png");
                bmp.Save(ruta, System.Drawing.Imaging.ImageFormat.Png);
                Log.Information("Captura -> {Ruta}", ruta);
            }
            catch (Exception ex) { Log.Error(ex, "Captura FALLO: {Nombre}", nombre); }
            finally { c.Dispose(); }
        }

        Tema.Establecer(false);
        Capturar("login", sp.GetRequiredService<FrmLogin>(), 480, 680);
        Capturar("header", ConstruirHeaderDemo(), 1280, 70);
        Capturar("inicio_cerrada", sp.GetRequiredService<UcInicio>(), 1280, 700);
        Capturar("pos_claro", sp.GetRequiredService<UcPuntoVenta>(), 1280, 760);
        Capturar("mesas_claro", sp.GetRequiredService<UcMesas>(), 1280, 760);
        var diseno = sp.GetRequiredService<UcMesas>();
        diseno.ActivarDisenoDemo();
        Capturar("mesas_diseno", diseno, 1280, 760);
        Tema.Establecer(true);
        Capturar("mesas_oscuro", sp.GetRequiredService<UcMesas>(), 1280, 760);
        Tema.Establecer(false);

        // Comanda demo para que la cocina muestre tarjetas.
        try
        {
            var salones2 = sp.GetRequiredService<SalonesService>().Activos();
            if (salones2.Count > 0)
            {
                var mesas2 = sp.GetRequiredService<MesasService>().PorSalon(salones2[0].Id);
                var prods = sp.GetRequiredService<CatalogoService>().ProductosPorCategoria(null);
                if (mesas2.Count > 0 && prods.Count >= 2)
                    sp.GetRequiredService<ComandasService>().CrearComanda(mesas2[0].Id, "Mesa de prueba",
                        new List<ItemComandaInput> { new(prods[0].Id, null, 2, prods[0].Precio, "sin cebolla"), new(prods[1].Id, null, 1, prods[1].Precio, null) }, "admin");
            }
        }
        catch (Exception ex) { Log.Error(ex, "comanda demo"); }

        Capturar("cocina_claro", sp.GetRequiredService<UcCocina>(), 1280, 760);
        Capturar("insumos_claro", sp.GetRequiredService<UcInsumos>(), 1280, 760);
        Capturar("factus_claro", sp.GetRequiredService<UcConfigFactus>(), 1280, 760);
        Capturar("recetas_claro", sp.GetRequiredService<UcRecetas>(), 1280, 760);
        Capturar("config_claro", sp.GetRequiredService<UcConfiguracion>(), 1280, 760);

        // Venta demo para que el reporte muestre datos.
        try
        {
            var caja = sp.GetRequiredService<Pos.Services.Caja.CajaService>();
            if (caja.AperturaActiva() == null) caja.AbrirCaja(100000m, "admin");
            var prods = sp.GetRequiredService<CatalogoService>().ProductosPorCategoria(null);
            if (prods.Count >= 2)
            {
                var cart = new List<Pos.Services.Ventas.CartItemInput>
                {
                    Pos.Services.Ventas.CarritoMapper.DesdeProducto(prods[0], 3),
                    Pos.Services.Ventas.CarritoMapper.DesdeProducto(prods[1], 2)
                };
                var venta = Pos.Services.Ventas.VentaCalculator.Calcular(cart);
                var pagos = new List<Pos.Services.Ventas.PagoInput> { new() { MetodoPagoId = 1, CodigoDian = "10", Monto = venta.TotalConPropina } };
                var input = Pos.Services.Ventas.VentaCalculator.AInput(venta, pagos, dineroRecibido: venta.TotalConPropina, cambio: 0);
                sp.GetRequiredService<Pos.Services.Ventas.FacturacionService>().CrearFactura(input, 1, "admin");
            }
        }
        catch (Exception ex) { Log.Error(ex, "venta demo reportes"); }

        Capturar("reportes_claro", sp.GetRequiredService<UcReportes>(), 1280, 760);
        Capturar("inicio_abierta", sp.GetRequiredService<UcInicio>(), 1280, 700);
        Capturar("caja_claro", sp.GetRequiredService<UcCaja>(), 1280, 760);
        Capturar("proveedores_claro", sp.GetRequiredService<UcProveedores>(), 1280, 760);
        Tema.Establecer(true);
        Capturar("cocina_oscuro", sp.GetRequiredService<UcCocina>(), 1280, 760);
        Tema.Establecer(false);

        CapturarMenu(carpeta, "menu_claro");
        Tema.Establecer(true);
        CapturarMenu(carpeta, "menu_oscuro");
        Tema.Establecer(false);

        VerificarToggleTemaShell(sp);
        VerificarSubVistasConfig(sp);
    }

    /// <summary>
    /// Reproduce el crash "Cannot access a disposed object" al navegar entre las sub-pestañas de
    /// Configuración (que reutilizan controles compartidos). Debe terminar sin excepción.
    /// </summary>
    private static void VerificarSubVistasConfig(IServiceProvider sp)
    {
        try
        {
            var uc = sp.GetRequiredService<UcConfiguracion>();
            uc.Size = new System.Drawing.Size(1100, 700);
            uc.CreateControl();              // crea handles (donde se producía el ObjectDisposedException)
            uc.CicloSubVistasPrueba();       // Usuarios → Empresa → Módulos → Usuarios → Empresa
            Application.DoEvents();
            uc.Dispose();
            Log.Information("Ciclo de sub-vistas de Configuración -> OK (sin disposed object)");
        }
        catch (Exception ex) { Log.Error(ex, "Ciclo de sub-vistas de Configuración FALLO"); }
    }

    /// <summary>
    /// Reproduce el escenario del crash "Cannot access a disposed object: DataGridView": shell mostrando
    /// una pantalla con grid (Configuración) y alternando el tema varias veces. Debe terminar sin excepción.
    /// </summary>
    private static void VerificarToggleTemaShell(IServiceProvider sp)
    {
        try
        {
            sp.GetRequiredService<AuthService>().IniciarSesion("admin", "admin123");
            var shell = sp.GetRequiredService<FrmShell>();
            shell.CreateControl();                  // crea el handle sin mostrar la ventana
            shell.NavegarPrueba("/configuracion");  // pantalla con DataGridView
            Application.DoEvents();
            for (int i = 0; i < 6; i++)
            {
                Tema.Establecer(i % 2 == 0);
                Application.DoEvents();             // procesa el BeginInvoke diferido (recreación de contenido)
            }
            Tema.Establecer(false);
            Application.DoEvents();
            shell.Dispose();
            Log.Information("Toggle de tema en shell con grid -> OK (sin disposed object)");
        }
        catch (Exception ex) { Log.Error(ex, "Toggle de tema en shell FALLO"); }
    }

    /// <summary>Header de demostración (barra degradada + marca + nav blanca) para verificar el diseño.</summary>
    private static BarraGradiente ConstruirHeaderDemo()
    {
        var bar = new BarraGradiente { Width = 1280, Height = 70 };
        var marca = new LabelHeader
        {
            Text = "  Comidas Rápidas", Dock = System.Windows.Forms.DockStyle.Left, Width = 250, AutoSize = false,
            ForeColor = System.Drawing.Color.White, Font = Tema.Fuente(15f, System.Drawing.FontStyle.Bold), TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        };
        var derecha = new PanelHeader { Dock = System.Windows.Forms.DockStyle.Right, Width = 320 };
        var lblUser = new LabelHeader { Text = "Administrador · Admin", Dock = System.Windows.Forms.DockStyle.Fill, AutoSize = false, ForeColor = System.Drawing.Color.White, Font = Tema.Fuente(10f, System.Drawing.FontStyle.Bold), TextAlign = System.Drawing.ContentAlignment.MiddleRight, Padding = new System.Windows.Forms.Padding(0, 0, 12, 0) };
        var btnSalir = new BotonNav { Text = "Cerrar sesión", Dock = System.Windows.Forms.DockStyle.Right, Width = 130 };
        derecha.Controls.Add(lblUser); derecha.Controls.Add(btnSalir);
        var nav = new FlowHeader { Dock = System.Windows.Forms.DockStyle.Fill, WrapContents = false, Padding = new System.Windows.Forms.Padding(8, 17, 8, 8) };
        string[] secciones = { "VENTAS", "INVENTARIO", "CAJA", "CLIENTES", "REPORTES", "CONFIGURACIÓN" };
        for (int i = 0; i < secciones.Length; i++)
        {
            var b = new BotonNav { Text = secciones[i], AutoSize = false, Height = 38, Activo = i == 0, Margin = new System.Windows.Forms.Padding(2, 0, 2, 0) };
            b.Width = Math.Max(84, System.Windows.Forms.TextRenderer.MeasureText(secciones[i], Tema.Fuente(10.5f, System.Drawing.FontStyle.Bold)).Width + 30);
            nav.Controls.Add(b);
        }
        bar.Controls.Add(nav); bar.Controls.Add(derecha); bar.Controls.Add(marca);
        return bar;
    }

    private static void CapturarMenu(string carpeta, string nombre)
    {
        try
        {
            var menu = new MenuApple();
            menu.Agregar("Punto de Venta", null, (_, _) => { });
            menu.Agregar("Historial de Ventas", null, (_, _) => { });
            var sel = menu.Agregar("Movimientos de Caja", null, (_, _) => { });
            menu.Agregar("Notas de Crédito", null, (_, _) => { });
            menu.CreateControl();
            var sz = menu.PreferredSize;
            menu.Size = sz;
            menu.PerformLayout();
            try { sel.Select(); } catch { }
            using var bmp = new System.Drawing.Bitmap(Math.Max(40, sz.Width), Math.Max(40, sz.Height));
            menu.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height));
            bmp.Save(Path.Combine(carpeta, nombre + ".png"), System.Drawing.Imaging.ImageFormat.Png);
            Log.Information("Captura -> {Nombre}", nombre);
            menu.Dispose();
        }
        catch (Exception ex) { Log.Error(ex, "Captura menú FALLO: {Nombre}", nombre); }
    }

    /// <summary>Tarjeta con los mismos elementos del login (para verificar render de card+input+botón).</summary>
    private static TarjetaPanel CardDePrueba()
    {
        var card = new TarjetaPanel { Size = new System.Drawing.Size(384, 280) };
        var lbl = new System.Windows.Forms.Label
        {
            Text = "USUARIO", Location = new System.Drawing.Point(34, 24), AutoSize = true,
            BackColor = Tema.P.Superficie, ForeColor = Tema.P.TextoSecundario, Font = Tema.Fuente(9f, System.Drawing.FontStyle.Bold)
        };
        var input = new CajaTexto { Location = new System.Drawing.Point(34, 48), Width = 316, Height = 44 };
        input.Hint = "Usuario";
        var input2 = new CajaTexto { Location = new System.Drawing.Point(34, 104), Width = 316, Height = 44 };
        input2.Hint = "Contraseña"; input2.UseSystemPasswordChar = true;
        var btn = new BotonApple { Text = "Ingresar", Location = new System.Drawing.Point(34, 168), Width = 316, Height = 54, Variante = VarianteBoton.Primario };
        card.Controls.Add(lbl);
        card.Controls.Add(input);
        card.Controls.Add(input2);
        card.Controls.Add(btn);
        return card;
    }
}

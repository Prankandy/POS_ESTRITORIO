using Microsoft.EntityFrameworkCore;
using Pos.Domain.Entities;
using Pos.Domain.Enums;

namespace Pos.Data.Seed;

/// <summary>
/// Siembra los datos base indispensables (idempotente). Refleja el catálogo del
/// sistema de referencia: roles, permisos, métodos de pago DIAN, módulos del menú,
/// departamentos/ciudades y la configuración por defecto, más un usuario admin.
/// </summary>
public static class SeedData
{
    /// <summary>Credenciales del admin sembrado por defecto (cambiar tras el primer ingreso).</summary>
    public const string AdminUsuario = "admin";
    public const string AdminPasswordPlano = "admin123";
    public const string AdminPin = "1234";

    /// <param name="hashPassword">Función para hashear la contraseña del admin (se inyecta desde la capa de servicios).</param>
    public static void EnsureSeeded(PosDbContext db, Func<string, string> hashPassword)
    {
        SeedRoles(db);
        SeedPermisos(db);
        SeedRolPermisos(db);
        SeedMetodosPago(db);
        SeedDepartamentos(db);
        SeedCiudades(db);
        SeedModulos(db);
        SeedConfiguracion(db);
        SeedAdmin(db, hashPassword);
    }

    private static void SeedRoles(PosDbContext db)
    {
        if (db.Roles.Any()) return;
        db.Roles.AddRange(
            new Rol { Id = 1, Nombre = "Administrador", Codigo = "admin", Descripcion = "Acceso total al sistema", EsSistema = true },
            new Rol { Id = 2, Nombre = "Cajero", Codigo = "cajero", Descripcion = "Operación de caja y ventas", EsSistema = true },
            new Rol { Id = 3, Nombre = "Vendedor", Codigo = "vendedor", Descripcion = "Solo realizar ventas", EsSistema = true },
            new Rol { Id = 4, Nombre = "Bodeguero", Codigo = "bodeguero", Descripcion = "Gestión de inventario", EsSistema = true },
            new Rol { Id = 5, Nombre = "Gerente", Codigo = "gerente", Descripcion = "Reportes y configuración limitada", EsSistema = true }
        );
        db.SaveChanges();
    }

    // Conjunto núcleo de permisos (se ampliará en fases posteriores hacia la matriz completa).
    private static readonly (string codigo, string nombre, string modulo, string accion)[] PermisosCore =
    {
        ("ventas.crear", "Crear ventas", "ventas", "crear"),
        ("ventas.ver", "Ver ventas", "ventas", "leer"),
        ("ventas.anular", "Anular ventas", "ventas", "eliminar"),
        ("caja.ver", "Ver caja", "caja", "leer"),
        ("caja.abrir", "Abrir caja", "caja", "crear"),
        ("caja.cerrar", "Cerrar caja", "caja", "editar"),
        ("caja.ver_historial", "Ver historial de cierres", "caja", "leer"),
        ("caja.movimientos", "Registrar movimientos de caja", "caja", "crear"),
        ("productos.ver", "Ver productos", "inventario", "leer"),
        ("productos.gestionar", "Gestionar productos", "inventario", "editar"),
        ("categorias.ver", "Ver categorías", "inventario", "leer"),
        ("inventario.ver", "Ver inventario", "inventario", "leer"),
        ("inventario.ajuste", "Ajustar inventario", "inventario", "editar"),
        ("clientes.ver", "Ver clientes", "clientes", "leer"),
        ("clientes.gestionar", "Gestionar clientes", "clientes", "editar"),
        ("cxc.gestionar", "Gestionar cuentas por cobrar", "clientes", "editar"),
        ("reportes.ver", "Ver reportes", "reportes", "leer"),
        ("reportes.ventas", "Ver reportes de ventas", "reportes", "leer"),
        ("facturacion.nota_credito", "Crear notas de crédito", "ventas", "crear"),
        ("mesas.ver", "Ver mapa de mesas", "mesas", "leer"),
        ("mesas.administrar", "Administrar mesas y salones", "mesas", "editar"),
        ("cocina.ver", "Ver pantalla de cocina", "mesas", "leer"),
        ("comandas.crear", "Crear comandas", "mesas", "crear"),
        ("comandas.anular", "Anular ítems de comanda", "mesas", "eliminar"),
        ("configuracion.ver", "Acceder a configuración", "configuracion", "leer"),
        ("configuracion.editar", "Editar configuración", "configuracion", "editar"),
        ("usuarios.gestionar", "Gestionar usuarios y roles", "configuracion", "editar"),
    };

    private static void SeedPermisos(PosDbContext db)
    {
        if (db.Permisos.Any()) return;
        int id = 1;
        foreach (var (codigo, nombre, modulo, accion) in PermisosCore)
            db.Permisos.Add(new Permiso { Id = id++, Codigo = codigo, Nombre = nombre, Modulo = modulo, Accion = accion });
        db.SaveChanges();
    }

    private static void SeedRolPermisos(PosDbContext db)
    {
        if (db.RolPermisos.Any()) return;
        var permisos = db.Permisos.ToList();

        // Admin: todos (además omite chequeos por código de rol).
        foreach (var p in permisos)
            db.RolPermisos.Add(new RolPermiso { RolId = 1, PermisoId = p.Id });

        // Cajero: ventas, caja, productos/clientes (lectura), mesas/cocina.
        var cajero = new[]
        {
            "ventas.crear", "ventas.ver", "caja.ver", "caja.abrir", "caja.cerrar",
            "caja.ver_historial", "caja.movimientos", "productos.ver", "categorias.ver",
            "clientes.ver", "mesas.ver", "cocina.ver", "comandas.crear"
        };
        foreach (var p in permisos.Where(x => cajero.Contains(x.Codigo)))
            db.RolPermisos.Add(new RolPermiso { RolId = 2, PermisoId = p.Id });

        // Vendedor: solo ventas y consulta de productos.
        var vendedor = new[] { "ventas.crear", "ventas.ver", "productos.ver", "categorias.ver", "clientes.ver" };
        foreach (var p in permisos.Where(x => vendedor.Contains(x.Codigo)))
            db.RolPermisos.Add(new RolPermiso { RolId = 3, PermisoId = p.Id });

        db.SaveChanges();
    }

    private static void SeedMetodosPago(PosDbContext db)
    {
        if (db.MetodosPago.Any()) return;
        db.MetodosPago.AddRange(
            new MetodoPago { Id = 1, CodigoDian = CodigoDian.Efectivo, Nombre = "EFECTIVO", Descripcion = "Pago en efectivo", Icono = "DollarSign", Activo = true, Orden = 1, Color = "#10b981" },
            new MetodoPago { Id = 2, CodigoDian = CodigoDian.TarjetaCredito, Nombre = "Tarjeta de Crédito", Descripcion = "Pago con tarjeta de crédito", Icono = "CreditCard", Activo = false, Orden = 2, Color = "#3b82f6" },
            new MetodoPago { Id = 3, CodigoDian = CodigoDian.TarjetaDebito, Nombre = "TARJETA", Descripcion = "Pago con tarjeta débito", Icono = "CreditCard", Activo = true, Orden = 3, Color = "#ef4444" },
            new MetodoPago { Id = 4, CodigoDian = CodigoDian.Consignacion, Nombre = "Consignación Bancaria", Descripcion = "Consignación en cuenta bancaria", Icono = "Building2", Activo = false, Orden = 4, Color = "#f59e0b" },
            new MetodoPago { Id = 5, CodigoDian = CodigoDian.Transferencia, Nombre = "TRANSFERENCIA", Descripcion = "Transferencia bancaria", Icono = "Smartphone", Activo = true, Orden = 5, Color = "#06b6d4" },
            new MetodoPago { Id = 6, CodigoDian = CodigoDian.DebitoInterbancario, Nombre = "Débito Interbancario", Descripcion = "Transferencia débito interbancario", Icono = "ArrowLeftRight", Activo = false, Orden = 6, Color = "#ec4899" },
            new MetodoPago { Id = 7, CodigoDian = CodigoDian.Cheque, Nombre = "Cheque", Descripcion = "Pago con cheque", Icono = "FileText", Activo = false, Orden = 7, Color = "#6b7280" },
            new MetodoPago { Id = 8, CodigoDian = CodigoDian.NoDefinido, Nombre = "Instrumento no definido", Descripcion = "Instrumento no definido", Icono = "HelpCircle", Activo = false, Orden = 99, Color = "#9ca3af" },
            new MetodoPago { Id = 9, CodigoDian = CodigoDian.CuentaPorCobrar, Nombre = "Cuenta por Cobrar - CxC", Descripcion = "Venta a crédito - genera deuda al cliente", Icono = "FileText", Activo = true, Orden = 8, Color = "#f97316" }
        );
        db.SaveChanges();
    }

    private static readonly (int id, string cod, string nombre)[] Departamentos =
    {
        (1,"05","Antioquia"),(2,"08","Atlántico"),(3,"11","Bogotá D.C."),(4,"13","Bolívar"),
        (5,"15","Boyacá"),(6,"17","Caldas"),(7,"18","Caquetá"),(8,"19","Cauca"),(9,"20","Cesar"),
        (10,"23","Córdoba"),(11,"25","Cundinamarca"),(12,"27","Chocó"),(13,"41","Huila"),
        (14,"44","La Guajira"),(15,"47","Magdalena"),(16,"50","Meta"),(17,"52","Nariño"),
        (18,"54","Norte de Santander"),(19,"63","Quindío"),(20,"66","Risaralda"),(21,"68","Santander"),
        (22,"70","Sucre"),(23,"73","Tolima"),(24,"76","Valle del Cauca"),(25,"81","Arauca"),
        (26,"85","Casanare"),(27,"86","Putumayo"),(28,"88","Archipiélago de San Andrés"),
        (29,"91","Amazonas"),(30,"94","Guainía"),(31,"95","Guaviare"),(32,"97","Vaupés"),(33,"99","Vichada")
    };

    private static void SeedDepartamentos(PosDbContext db)
    {
        if (db.Departamentos.Any()) return;
        foreach (var (id, cod, nombre) in Departamentos)
            db.Departamentos.Add(new Departamento { Id = id, CodigoDian = cod, Nombre = nombre });
        db.SaveChanges();
    }

    // Capitales (subconjunto DIVIPOLA). El catálogo completo se cargará en la fase de facturación electrónica.
    private static readonly (string cod, int deptoId, string nombre)[] Ciudades =
    {
        ("05001",1,"Medellín"),("08001",2,"Barranquilla"),("11001",3,"Bogotá D.C."),
        ("13001",4,"Cartagena"),("15001",5,"Tunja"),("17001",6,"Manizales"),("18001",7,"Florencia"),
        ("19001",8,"Popayán"),("20001",9,"Valledupar"),("23001",10,"Montería"),("25001",11,"Agua de Dios"),
        ("27001",12,"Quibdó"),("41001",13,"Neiva"),("44001",14,"Riohacha"),("47001",15,"Santa Marta"),
        ("50001",16,"Villavicencio"),("52001",17,"Pasto"),("54001",18,"Cúcuta"),("63001",19,"Armenia"),
        ("66001",20,"Pereira"),("68001",21,"Bucaramanga"),("70001",22,"Sincelejo"),("73001",23,"Ibagué"),
        ("76001",24,"Cali")
    };

    private static void SeedCiudades(PosDbContext db)
    {
        if (db.Ciudades.Any()) return;
        int id = 1;
        foreach (var (cod, deptoId, nombre) in Ciudades)
            db.Ciudades.Add(new Ciudad { Id = id++, CodigoDian = cod, DepartamentoId = deptoId, Nombre = nombre });
        db.SaveChanges();
    }

    private static void SeedModulos(PosDbContext db)
    {
        if (!db.ModulosSistema.Any())
        {
            db.ModulosSistema.AddRange(
                new ModuloSistema { Id = 1, Codigo = "ventas", Nombre = "Ventas", Descripcion = "Gestión de ventas y facturación", Icono = "Receipt", Orden = 1, EsCore = true },
                new ModuloSistema { Id = 2, Codigo = "inventario", Nombre = "Inventario", Descripcion = "Gestión de productos y stock", Icono = "Package", Orden = 2 },
                new ModuloSistema { Id = 3, Codigo = "caja", Nombre = "Caja", Descripcion = "Apertura, cierre y gestión de caja", Icono = "DollarSign", Orden = 3, EsCore = true },
                new ModuloSistema { Id = 4, Codigo = "clientes", Nombre = "Clientes", Descripcion = "Gestión de clientes", Icono = "Users", Orden = 4 },
                new ModuloSistema { Id = 5, Codigo = "reportes", Nombre = "Reportes", Descripcion = "Dashboard y reportes del sistema", Icono = "BarChart3", Orden = 5 },
                new ModuloSistema { Id = 6, Codigo = "configuracion", Nombre = "Configuración", Descripcion = "Configuración del sistema", Icono = "Settings", Orden = 6, EsCore = true },
                new ModuloSistema { Id = 7, Codigo = "posbox", Nombre = "PosBox", Descripcion = "Facturación electrónica DIAN", Icono = "FileCheck", Orden = 7 },
                new ModuloSistema { Id = 8, Codigo = "mesas", Nombre = "Mesas", Descripcion = "Gestión de mesas y comandas de cocina", Icono = "UtensilsCrossed", Orden = 2 },
                new ModuloSistema { Id = 9, Codigo = "recetas", Nombre = "Recetas e Insumos", Descripcion = "Insumos, recetas y explosión de inventario", Icono = "ChefHat", Orden = 8 }
            );
            db.SaveChanges();
        }

        if (!db.ModulosItems.Any())
        {
            void Item(int id, int mod, string codigo, string titulo, string desc, string icono, string ruta, int orden, bool hab = true, string? permiso = null)
                => db.ModulosItems.Add(new ModuloItem { Id = id, ModuloId = mod, Codigo = codigo, Titulo = titulo, Descripcion = desc, Icono = icono, Ruta = ruta, Orden = orden, Habilitado = hab, RequierePermiso = permiso });

            Item(1, 1, "ventas.pos", "Punto de Venta", "Registrar ventas y facturación", "ShoppingCart", "/pos", 1, true, "ventas.crear");
            Item(2, 1, "ventas.historial", "Historial de Ventas", "Ver todas las facturas generadas", "History", "/historial", 2, true, "ventas.ver");
            Item(3, 1, "ventas.movimientos", "Movimientos de Caja", "Registrar ingresos y egresos de caja", "TrendingUp", "/movimientos-caja", 3, true, "caja.movimientos");
            Item(4, 1, "ventas.notas_credito", "Notas de Crédito", "Crear notas de crédito a facturas", "FileMinus", "/notas-credito", 4, true, "facturacion.nota_credito");
            Item(5, 2, "inventario.stock", "Stock Actual", "Consulta rápida de inventario disponible", "Eye", "/stock-actual", 1, true, "inventario.ver");
            Item(6, 2, "inventario.productos", "Gestión de Productos", "Administrar productos e inventario", "Package", "/catalogo", 2, true, "productos.gestionar");
            Item(7, 2, "inventario.categorias", "Gestión de Categorías", "Organizar productos por categorías", "Tag", "/categorias", 3, true, "categorias.ver");
            Item(8, 2, "inventario.compras", "Compras e Inventario", "Proveedores, órdenes, entradas y kardex", "ShoppingCart", "/compras-inventario", 4, true, "inventario.ver");
            Item(9, 3, "caja.gestion", "Gestión de Caja", "Abrir, cerrar y ver estado de caja", "DollarSign", "/caja", 1, true, "caja.ver");
            Item(10, 3, "caja.historial", "Historial de Cierres", "Ver cierres anteriores", "FileText", "/historial-cierres", 2, true, "caja.ver_historial");
            Item(11, 4, "clientes.gestion", "Gestión de Clientes", "Ver y administrar clientes", "Users", "/clientes", 1, true, "clientes.ver");
            Item(12, 5, "reportes.dashboard", "Dashboard", "Estadísticas y métricas", "BarChart3", "/", 1, true, "reportes.ver");
            Item(13, 5, "reportes.centro", "Centro de Reportes", "Informes contables, operativos y comerciales", "FileText", "/reportes", 2, true, "reportes.ver");
            Item(14, 6, "configuracion.sistema", "Configuración del Sistema", "Acceso restringido - Requiere contraseña", "Settings", "/configuracion", 1, true, "configuracion.ver");
            Item(15, 8, "mesas.mapa", "Mapa de Mesas", "Vista de mesas por salón con estado en tiempo real", "LayoutGrid", "/mesas", 1, true, "mesas.ver");
            Item(16, 8, "mesas.cocina", "Pantalla Cocina (KDS)", "Pantalla de cocina para gestión de pedidos", "ChefHat", "/cocina", 2, true, "cocina.ver");
            Item(17, 8, "mesas.salones", "Gestionar Salones", "Administrar salones y mesas", "Building2", "/configuracion/salones", 3, true, "mesas.administrar");
            Item(18, 8, "mesas.zonas", "Zonas de Cocina", "Configurar zonas de producción y alertas", "Flame", "/configuracion/zonas-cocina", 4, true, "mesas.administrar");
            Item(19, 9, "recetas.insumos", "Gestión de Insumos", "Administrar materias primas e ingredientes", "Package", "/insumos", 1);
            Item(20, 9, "recetas.editor", "Editor de Recetas", "Asociar insumos a productos de venta", "BookOpen", "/recetas", 2);
            Item(24, 4, "cxc", "Cuentas por Cobrar", "Gestión de créditos y abonos", "FileText", "/cuentas-por-cobrar", 2, true, "cxc.gestionar");
            Item(25, 7, "posbox.factus", "Configurar Factus", "Credenciales y empresa para factura electrónica DIAN", "FileCheck", "/configuracion/factus", 1);
            Item(26, 7, "posbox.resoluciones", "Resoluciones DIAN", "Rangos de numeración autorizados", "FileText", "/resoluciones", 2);

            db.SaveChanges();
        }
    }

    private static void SeedConfiguracion(PosDbContext db)
    {
        if (db.ConfiguracionSistema.Any()) return;
        db.ConfiguracionSistema.Add(new ConfiguracionSistema
        {
            Id = 1,
            NombreNegocio = "Comidas Rápidas",
            Moneda = "COP",
            SimboloMoneda = "$",
            Decimales = 0,
            PrefijoFactura = "FAC-",
            NumeroInicialFactura = 1,
            HabilitarPropinas = true,
            PropinaPorcentajeDefecto = 10m,
            PermitirVentasSinStock = false,
            ControlInventarioActivo = true,
            ModoVisualizacionMesas = "generico"
        });
        db.SaveChanges();
    }

    /// <summary>
    /// Catálogo DEMO de comidas rápidas (idempotente, solo si no hay productos). Pensado para
    /// poder probar el POS de inmediato; elimínalo cuando cargues tu catálogo real.
    /// </summary>
    public static void SeedCatalogoDemo(PosDbContext db)
    {
        if (db.Productos.Any()) return;

        var hamburguesas = new Categoria { Nombre = "Hamburguesas", TipoInterfaz = "restaurante", Color = "#ef4444", Orden = 1 };
        var bebidas = new Categoria { Nombre = "Bebidas", TipoInterfaz = "restaurante", Color = "#06b6d4", Orden = 2 };
        var acomp = new Categoria { Nombre = "Acompañamientos", TipoInterfaz = "restaurante", Color = "#f59e0b", Orden = 3 };
        db.Categorias.AddRange(hamburguesas, bebidas, acomp);
        db.SaveChanges();

        Producto Inc(string nombre, string sku, decimal precio, int catId) => new()
        {
            Nombre = nombre, Sku = sku, Precio = precio, CategoriaId = catId, StockActual = 100,
            Gravado = true, TipoImpuesto = TipoImpuesto.Impoconsumo, PorcentajeImpoconsumo = 8m
        };
        Producto Iva(string nombre, string sku, decimal precio, int catId) => new()
        {
            Nombre = nombre, Sku = sku, Precio = precio, CategoriaId = catId, StockActual = 100,
            Gravado = true, TipoImpuesto = TipoImpuesto.Iva, PorcentajeIva = 19m
        };

        db.Productos.AddRange(
            Inc("Hamburguesa Clásica", "DEMO-HAM", 15_000m, hamburguesas.Id),
            Inc("Hamburguesa Doble", "DEMO-HAM2", 22_000m, hamburguesas.Id),
            Inc("Perro Caliente", "DEMO-PERRO", 12_000m, hamburguesas.Id),
            Iva("Gaseosa 400ml", "DEMO-GAS", 4_000m, bebidas.Id),
            Iva("Agua 600ml", "DEMO-AGUA", 3_000m, bebidas.Id),
            Inc("Jugo Natural", "DEMO-JUGO", 6_000m, bebidas.Id),
            Inc("Papas Fritas", "DEMO-PAPAS", 8_000m, acomp.Id),
            Inc("Aros de Cebolla", "DEMO-AROS", 9_000m, acomp.Id)
        );
        db.SaveChanges();
    }

    /// <summary>Unidades de medida, insumos demo y receta de la hamburguesa (BOM). Solo si no hay insumos.</summary>
    public static void SeedInsumosDemo(PosDbContext db)
    {
        if (!db.UnidadesMedida.Any())
        {
            db.UnidadesMedida.AddRange(
                new UnidadMedida { Id = 1, Codigo = "g", Nombre = "Gramo", Tipo = "peso", FactorBase = 1m },
                new UnidadMedida { Id = 2, Codigo = "kg", Nombre = "Kilogramo", Tipo = "peso", FactorBase = 1000m },
                new UnidadMedida { Id = 3, Codigo = "ml", Nombre = "Mililitro", Tipo = "volumen", FactorBase = 1m },
                new UnidadMedida { Id = 4, Codigo = "lt", Nombre = "Litro", Tipo = "volumen", FactorBase = 1000m },
                new UnidadMedida { Id = 5, Codigo = "und", Nombre = "Unidad", Tipo = "unidad", FactorBase = 1m }
            );
            db.SaveChanges();
        }

        if (db.Insumos.Any()) return;

        if (!db.CategoriasInsumos.Any())
        {
            db.CategoriasInsumos.AddRange(
                new CategoriaInsumo { Id = 1, Nombre = "Carnes", Color = "#ef4444", Orden = 1 },
                new CategoriaInsumo { Id = 2, Nombre = "Panadería", Color = "#f59e0b", Orden = 2 },
                new CategoriaInsumo { Id = 3, Nombre = "Lácteos", Color = "#3b82f6", Orden = 3 },
                new CategoriaInsumo { Id = 4, Nombre = "Vegetales", Color = "#22c55e", Orden = 4 }
            );
            db.SaveChanges();
        }

        db.Insumos.AddRange(
            new Insumo { Id = 1, Nombre = "Carne molida", CategoriaInsumoId = 1, UnidadMedidaId = 1, StockActual = 50000m, StockMinimo = 2000m, CostoPromedio = 0.03m },
            new Insumo { Id = 2, Nombre = "Pan de hamburguesa", CategoriaInsumoId = 2, UnidadMedidaId = 5, StockActual = 200m, StockMinimo = 20m, CostoPromedio = 600m },
            new Insumo { Id = 3, Nombre = "Queso", CategoriaInsumoId = 3, UnidadMedidaId = 1, StockActual = 10000m, StockMinimo = 500m, CostoPromedio = 0.05m },
            new Insumo { Id = 4, Nombre = "Lechuga", CategoriaInsumoId = 4, UnidadMedidaId = 1, StockActual = 5000m, StockMinimo = 300m, CostoPromedio = 0.01m },
            new Insumo { Id = 5, Nombre = "Tomate", CategoriaInsumoId = 4, UnidadMedidaId = 1, StockActual = 5000m, StockMinimo = 300m, CostoPromedio = 0.012m }
        );
        db.SaveChanges();

        var ham = db.Productos.FirstOrDefault(p => p.Sku == "DEMO-HAM");
        if (ham != null && !db.Recetas.Any(r => r.ProductoId == ham.Id))
        {
            var receta = new Receta { ProductoId = ham.Id, Nombre = "Hamburguesa Clásica", Rendimiento = 1 };
            db.Recetas.Add(receta);
            db.SaveChanges();
            db.RecetaInsumos.AddRange(
                new RecetaInsumo { RecetaId = receta.Id, InsumoId = 1, Cantidad = 150m, UnidadMedidaId = 1, Orden = 1 }, // 150 g carne
                new RecetaInsumo { RecetaId = receta.Id, InsumoId = 2, Cantidad = 1m, UnidadMedidaId = 5, Orden = 2 },   // 1 pan
                new RecetaInsumo { RecetaId = receta.Id, InsumoId = 3, Cantidad = 30m, UnidadMedidaId = 1, Orden = 3 },  // 30 g queso
                new RecetaInsumo { RecetaId = receta.Id, InsumoId = 4, Cantidad = 20m, UnidadMedidaId = 1, Orden = 4 },  // 20 g lechuga
                new RecetaInsumo { RecetaId = receta.Id, InsumoId = 5, Cantidad = 25m, UnidadMedidaId = 1, Orden = 5 }   // 25 g tomate
            );
            db.SaveChanges();
        }
    }

    /// <summary>Zonas de cocina por defecto (Cocina, Barra).</summary>
    public static void SeedZonasCocina(PosDbContext db)
    {
        if (db.ZonasCocina.Any()) return;
        db.ZonasCocina.AddRange(
            new ZonaCocina { Nombre = "Cocina", Descripcion = "Preparación de alimentos", Color = "#f97316", Orden = 1 },
            new ZonaCocina { Nombre = "Barra", Descripcion = "Bebidas", Color = "#06b6d4", Orden = 2 }
        );
        db.SaveChanges();
    }

    /// <summary>Salón demo con mesas en cuadrícula (solo si no hay salones). Para probar el módulo.</summary>
    public static void SeedMesasDemo(PosDbContext db)
    {
        if (db.Salones.Any()) return;

        var salon = new Salon { Nombre = "Salón Principal", Descripcion = "Salón principal del local", Orden = 1, PlanoAncho = 1200m, PlanoAlto = 800m, ModoVisualizacion = "diseno" };
        db.Salones.Add(salon);
        db.SaveChanges();

        var estados = new[] { EstadoMesa.Disponible, EstadoMesa.Ocupada, EstadoMesa.Disponible, EstadoMesa.Facturada, EstadoMesa.Disponible, EstadoMesa.Disponible };
        int numero = 1;
        double[] xs = { 120, 360, 600 };
        double[] ys = { 140, 380 };
        foreach (var y in ys)
            foreach (var x in xs)
            {
                db.Mesas.Add(new Mesa
                {
                    Numero = numero,
                    Nombre = $"Mesa {numero}",
                    SalonId = salon.Id,
                    Capacidad = 4,
                    Estado = estados[numero - 1],
                    PosicionX = x,
                    PosicionY = y,
                    Ancho = 130,
                    Alto = 100,
                    Forma = numero % 3 == 0 ? FormaMesa.Redonda : FormaMesa.Rectangular,
                    ZIndex = numero
                });
                numero++;
            }
        db.SaveChanges();
    }

    private static void SeedAdmin(PosDbContext db, Func<string, string> hashPassword)
    {
        if (db.Usuarios.Any()) return;
        db.Usuarios.Add(new Usuario
        {
            Id = 1,
            Nombre = "Administrador",
            Username = AdminUsuario,
            PasswordHash = hashPassword(AdminPasswordPlano),
            Rol = RolCodigo.Admin,
            RolId = 1,
            CodigoPin = AdminPin,
            PuedeConfigurar = true,
            Activo = true
        });
        db.SaveChanges();
    }
}

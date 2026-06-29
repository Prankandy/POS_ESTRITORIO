using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pos.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "aperturas_caja",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    fecha_apertura = table.Column<DateTime>(type: "TEXT", nullable: false),
                    monto_inicial = table.Column<decimal>(type: "TEXT", nullable: false),
                    usuario = table.Column<string>(type: "TEXT", nullable: true),
                    estado = table.Column<string>(type: "TEXT", nullable: false),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    caja_id = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aperturas_caja", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cajas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    codigo = table.Column<string>(type: "TEXT", nullable: false),
                    ubicacion = table.Column<string>(type: "TEXT", nullable: true),
                    activa = table.Column<bool>(type: "INTEGER", nullable: false),
                    resolucion_id = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cajas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    tipo_interfaz = table.Column<string>(type: "TEXT", nullable: false),
                    imagen_url = table.Column<string>(type: "TEXT", nullable: true),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    codigo_externo = table.Column<string>(type: "TEXT", nullable: true),
                    color = table.Column<string>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cierres_caja",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    apertura_caja_id = table.Column<int>(type: "INTEGER", nullable: true),
                    fecha_cierre = table.Column<DateTime>(type: "TEXT", nullable: false),
                    monto_inicial = table.Column<decimal>(type: "TEXT", nullable: true),
                    total_ventas = table.Column<decimal>(type: "TEXT", nullable: true),
                    total_efectivo = table.Column<decimal>(type: "TEXT", nullable: true),
                    total_tarjeta = table.Column<decimal>(type: "TEXT", nullable: true),
                    total_transferencia = table.Column<decimal>(type: "TEXT", nullable: true),
                    total_ingresos = table.Column<decimal>(type: "TEXT", nullable: false),
                    total_egresos = table.Column<decimal>(type: "TEXT", nullable: false),
                    monto_final = table.Column<decimal>(type: "TEXT", nullable: true),
                    monto_esperado = table.Column<decimal>(type: "TEXT", nullable: true),
                    diferencia = table.Column<decimal>(type: "TEXT", nullable: true),
                    cantidad_facturas = table.Column<int>(type: "INTEGER", nullable: false),
                    usuario = table.Column<string>(type: "TEXT", nullable: true),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    total_en_caja_efectivo = table.Column<decimal>(type: "TEXT", nullable: true),
                    total_propinas = table.Column<decimal>(type: "TEXT", nullable: false),
                    consecutivo_inicial = table.Column<string>(type: "TEXT", nullable: true),
                    consecutivo_final = table.Column<string>(type: "TEXT", nullable: true),
                    arqueo_detalle = table.Column<string>(type: "TEXT", nullable: true),
                    impuestos = table.Column<string>(type: "TEXT", nullable: true),
                    facturas_espera = table.Column<string>(type: "TEXT", nullable: true),
                    productos_vendidos = table.Column<string>(type: "TEXT", nullable: true),
                    propinas_detalle = table.Column<string>(type: "TEXT", nullable: true),
                    turnos_detalle = table.Column<string>(type: "TEXT", nullable: true),
                    ventas_detalle = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cierres_caja", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ciudades",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    codigo_dian = table.Column<string>(type: "TEXT", nullable: false),
                    departamento_id = table.Column<int>(type: "INTEGER", nullable: true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ciudades", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    tipo_documento = table.Column<string>(type: "TEXT", nullable: false),
                    numero_documento = table.Column<string>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    email = table.Column<string>(type: "TEXT", nullable: true),
                    telefono = table.Column<string>(type: "TEXT", nullable: true),
                    celular = table.Column<string>(type: "TEXT", nullable: true),
                    direccion = table.Column<string>(type: "TEXT", nullable: true),
                    ciudad = table.Column<string>(type: "TEXT", nullable: true),
                    departamento = table.Column<string>(type: "TEXT", nullable: true),
                    codigo_postal = table.Column<string>(type: "TEXT", nullable: true),
                    codigo_municipio = table.Column<string>(type: "TEXT", nullable: true),
                    dv = table.Column<string>(type: "TEXT", nullable: true),
                    departamento_id = table.Column<int>(type: "INTEGER", nullable: true),
                    ciudad_id = table.Column<int>(type: "INTEGER", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    es_editable = table.Column<bool>(type: "INTEGER", nullable: false),
                    es_consumidor_final = table.Column<bool>(type: "INTEGER", nullable: false),
                    tipo_persona_id = table.Column<int>(type: "INTEGER", nullable: true),
                    primer_nombre = table.Column<string>(type: "TEXT", nullable: true),
                    segundo_nombre = table.Column<string>(type: "TEXT", nullable: true),
                    primer_apellido = table.Column<string>(type: "TEXT", nullable: true),
                    segundo_apellido = table.Column<string>(type: "TEXT", nullable: true),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "configuracion_sistema",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre_negocio = table.Column<string>(type: "TEXT", nullable: false),
                    nit = table.Column<string>(type: "TEXT", nullable: true),
                    razon_social = table.Column<string>(type: "TEXT", nullable: true),
                    direccion = table.Column<string>(type: "TEXT", nullable: true),
                    telefono = table.Column<string>(type: "TEXT", nullable: true),
                    email = table.Column<string>(type: "TEXT", nullable: true),
                    sitio_web = table.Column<string>(type: "TEXT", nullable: true),
                    logo_url = table.Column<string>(type: "TEXT", nullable: true),
                    iva_porcentaje = table.Column<decimal>(type: "TEXT", nullable: false),
                    aplicar_iva_automaticamente = table.Column<bool>(type: "INTEGER", nullable: false),
                    habilitar_descuentos = table.Column<bool>(type: "INTEGER", nullable: false),
                    descuento_maximo_porcentaje = table.Column<decimal>(type: "TEXT", nullable: false),
                    requiere_autorizacion_descuento = table.Column<bool>(type: "INTEGER", nullable: false),
                    moneda = table.Column<string>(type: "TEXT", nullable: false),
                    simbolo_moneda = table.Column<string>(type: "TEXT", nullable: false),
                    separador_miles = table.Column<string>(type: "TEXT", nullable: false),
                    separador_decimales = table.Column<string>(type: "TEXT", nullable: false),
                    decimales = table.Column<int>(type: "INTEGER", nullable: false),
                    prefijo_factura = table.Column<string>(type: "TEXT", nullable: false),
                    numero_inicial_factura = table.Column<int>(type: "INTEGER", nullable: false),
                    alertas_inventario_bajo = table.Column<bool>(type: "INTEGER", nullable: false),
                    permitir_ventas_sin_stock = table.Column<bool>(type: "INTEGER", nullable: false),
                    control_inventario_activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    habilitar_propinas = table.Column<bool>(type: "INTEGER", nullable: false),
                    propina_porcentaje_defecto = table.Column<decimal>(type: "TEXT", nullable: false),
                    modo_visualizacion_mesas = table.Column<string>(type: "TEXT", nullable: false),
                    turnos_disponibles = table.Column<string>(type: "TEXT", nullable: true),
                    horarios_atencion = table.Column<string>(type: "TEXT", nullable: true),
                    dias_festivos = table.Column<string>(type: "TEXT", nullable: true),
                    actualizado_por = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuracion_sistema", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departamentos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    codigo_dian = table.Column<string>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departamentos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "facturas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    numero_factura = table.Column<string>(type: "TEXT", nullable: false),
                    apertura_caja_id = table.Column<int>(type: "INTEGER", nullable: true),
                    resolucion_id = table.Column<int>(type: "INTEGER", nullable: true),
                    cliente_id = table.Column<int>(type: "INTEGER", nullable: true),
                    subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                    impuesto = table.Column<decimal>(type: "TEXT", nullable: false),
                    descuento = table.Column<decimal>(type: "TEXT", nullable: false),
                    total = table.Column<decimal>(type: "TEXT", nullable: false),
                    estado = table.Column<string>(type: "TEXT", nullable: false),
                    metodo_pago = table.Column<string>(type: "TEXT", nullable: true),
                    metodo_pago_id = table.Column<int>(type: "INTEGER", nullable: true),
                    dinero_recibido = table.Column<decimal>(type: "TEXT", nullable: true),
                    cambio = table.Column<decimal>(type: "TEXT", nullable: true),
                    cliente_nombre = table.Column<string>(type: "TEXT", nullable: true),
                    tiene_factura_electronica = table.Column<bool>(type: "INTEGER", nullable: false),
                    mesa_id = table.Column<int>(type: "INTEGER", nullable: true),
                    propina_monto = table.Column<decimal>(type: "TEXT", nullable: false),
                    propina_metodo = table.Column<string>(type: "TEXT", nullable: true),
                    ica = table.Column<decimal>(type: "TEXT", nullable: false),
                    retefuente = table.Column<decimal>(type: "TEXT", nullable: false),
                    impoconsumo = table.Column<decimal>(type: "TEXT", nullable: false),
                    idempotency_key = table.Column<Guid>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_facturas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "metodos_pago",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    codigo_dian = table.Column<string>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    icono = table.Column<string>(type: "TEXT", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    color = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metodos_pago", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "modulos_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    modulo_id = table.Column<int>(type: "INTEGER", nullable: true),
                    codigo = table.Column<string>(type: "TEXT", nullable: false),
                    titulo = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    icono = table.Column<string>(type: "TEXT", nullable: true),
                    ruta = table.Column<string>(type: "TEXT", nullable: false),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    habilitado = table.Column<bool>(type: "INTEGER", nullable: false),
                    requiere_permiso = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modulos_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "modulos_sistema",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    codigo = table.Column<string>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    icono = table.Column<string>(type: "TEXT", nullable: true),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    habilitado = table.Column<bool>(type: "INTEGER", nullable: false),
                    es_core = table.Column<bool>(type: "INTEGER", nullable: false),
                    requiere_permiso = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modulos_sistema", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "movimientos_caja",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    apertura_caja_id = table.Column<int>(type: "INTEGER", nullable: false),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    monto = table.Column<decimal>(type: "TEXT", nullable: false),
                    concepto = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    proveedor_id = table.Column<int>(type: "INTEGER", nullable: true),
                    metodo_pago_id = table.Column<int>(type: "INTEGER", nullable: true),
                    usuario = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_caja", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "movimientos_inventario",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    producto_id = table.Column<int>(type: "INTEGER", nullable: true),
                    variante_id = table.Column<int>(type: "INTEGER", nullable: true),
                    cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    costo_unitario = table.Column<decimal>(type: "TEXT", nullable: true),
                    costo_total = table.Column<decimal>(type: "TEXT", nullable: true),
                    stock_anterior = table.Column<int>(type: "INTEGER", nullable: true),
                    stock_nuevo = table.Column<int>(type: "INTEGER", nullable: true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: true),
                    usuario_id = table.Column<int>(type: "INTEGER", nullable: true),
                    nota = table.Column<string>(type: "TEXT", nullable: true),
                    referencia_externa = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_inventario", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permisos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    codigo = table.Column<string>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    modulo = table.Column<string>(type: "TEXT", nullable: false),
                    accion = table.Column<string>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permisos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "resoluciones_electronicas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    es_electronica = table.Column<bool>(type: "INTEGER", nullable: false),
                    numero_resolucion = table.Column<string>(type: "TEXT", nullable: false),
                    fecha_resolucion = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    prefijo = table.Column<string>(type: "TEXT", nullable: false),
                    rango_inicial = table.Column<long>(type: "INTEGER", nullable: false),
                    rango_final = table.Column<long>(type: "INTEGER", nullable: false),
                    numero_actual = table.Column<long>(type: "INTEGER", nullable: false),
                    fecha_vigencia_desde = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    fecha_vigencia_hasta = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    clave_tecnica = table.Column<string>(type: "TEXT", nullable: true),
                    set_pruebas = table.Column<string>(type: "TEXT", nullable: true),
                    activa = table.Column<bool>(type: "INTEGER", nullable: false),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_resoluciones_electronicas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rol_permisos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    rol_id = table.Column<int>(type: "INTEGER", nullable: true),
                    permiso_id = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rol_permisos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    codigo = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    es_sistema = table.Column<bool>(type: "INTEGER", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuario_permisos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    usuario_id = table.Column<int>(type: "INTEGER", nullable: true),
                    permiso_id = table.Column<int>(type: "INTEGER", nullable: true),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    created_by = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_permisos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    usuario = table.Column<string>(type: "TEXT", nullable: false),
                    password_hash = table.Column<string>(type: "TEXT", nullable: false),
                    rol = table.Column<string>(type: "TEXT", nullable: false),
                    codigo_pin = table.Column<string>(type: "TEXT", nullable: true),
                    puede_configurar = table.Column<bool>(type: "INTEGER", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    telefono = table.Column<string>(type: "TEXT", nullable: true),
                    foto_url = table.Column<string>(type: "TEXT", nullable: true),
                    turno = table.Column<string>(type: "TEXT", nullable: true),
                    ultimo_login = table.Column<DateTime>(type: "TEXT", nullable: true),
                    rol_id = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "productos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    precio = table.Column<decimal>(type: "TEXT", nullable: false),
                    categoria_id = table.Column<int>(type: "INTEGER", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    imagen_url = table.Column<string>(type: "TEXT", nullable: true),
                    imagenes_adicionales = table.Column<string>(type: "TEXT", nullable: true),
                    tipo_interfaz = table.Column<string>(type: "TEXT", nullable: false),
                    sku = table.Column<string>(type: "TEXT", nullable: true),
                    codigo_barras = table.Column<string>(type: "TEXT", nullable: true),
                    tiene_variantes = table.Column<bool>(type: "INTEGER", nullable: false),
                    stock_actual = table.Column<int>(type: "INTEGER", nullable: false),
                    stock_minimo = table.Column<int>(type: "INTEGER", nullable: false),
                    costo_promedio = table.Column<decimal>(type: "TEXT", nullable: false),
                    gravado = table.Column<bool>(type: "INTEGER", nullable: false),
                    tipo_impuesto = table.Column<string>(type: "TEXT", nullable: true),
                    porcentaje_iva = table.Column<decimal>(type: "TEXT", nullable: false),
                    porcentaje_impoconsumo = table.Column<decimal>(type: "TEXT", nullable: false),
                    excluido = table.Column<bool>(type: "INTEGER", nullable: false),
                    exento = table.Column<bool>(type: "INTEGER", nullable: false),
                    impuesto_dual = table.Column<bool>(type: "INTEGER", nullable: false),
                    pl_gravado = table.Column<bool>(type: "INTEGER", nullable: false),
                    pl_tipo_impuesto = table.Column<string>(type: "TEXT", nullable: true),
                    pl_porcentaje_iva = table.Column<decimal>(type: "TEXT", nullable: false),
                    pl_porcentaje_impoconsumo = table.Column<decimal>(type: "TEXT", nullable: false),
                    pl_excluido = table.Column<bool>(type: "INTEGER", nullable: false),
                    pl_exento = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos", x => x.id);
                    table.ForeignKey(
                        name: "FK_productos_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "detalle_factura",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: true),
                    producto_id = table.Column<int>(type: "INTEGER", nullable: true),
                    variante_id = table.Column<int>(type: "INTEGER", nullable: true),
                    cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "TEXT", nullable: false),
                    subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                    descuento = table.Column<decimal>(type: "TEXT", nullable: false),
                    impuesto = table.Column<decimal>(type: "TEXT", nullable: false),
                    total = table.Column<decimal>(type: "TEXT", nullable: false),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    tipo_impuesto = table.Column<string>(type: "TEXT", nullable: true),
                    porcentaje_impuesto = table.Column<decimal>(type: "TEXT", nullable: false),
                    para_llevar = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_factura", x => x.id);
                    table.ForeignKey(
                        name: "FK_detalle_factura_facturas_factura_id",
                        column: x => x.factura_id,
                        principalTable: "facturas",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "factura_metodos_pago",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: false),
                    metodo_pago_id = table.Column<int>(type: "INTEGER", nullable: false),
                    monto = table.Column<decimal>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_factura_metodos_pago", x => x.id);
                    table.ForeignKey(
                        name: "FK_factura_metodos_pago_facturas_factura_id",
                        column: x => x.factura_id,
                        principalTable: "facturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "productos_variantes",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    producto_id = table.Column<int>(type: "INTEGER", nullable: true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    sku = table.Column<string>(type: "TEXT", nullable: true),
                    codigo_barras = table.Column<string>(type: "TEXT", nullable: true),
                    precio_adicional = table.Column<decimal>(type: "TEXT", nullable: false),
                    precio_venta = table.Column<decimal>(type: "TEXT", nullable: true),
                    stock_actual = table.Column<int>(type: "INTEGER", nullable: false),
                    stock_minimo = table.Column<int>(type: "INTEGER", nullable: false),
                    costo_promedio = table.Column<decimal>(type: "TEXT", nullable: false),
                    imagen_url = table.Column<string>(type: "TEXT", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    gravado = table.Column<bool>(type: "INTEGER", nullable: false),
                    tipo_impuesto = table.Column<string>(type: "TEXT", nullable: true),
                    porcentaje_iva = table.Column<decimal>(type: "TEXT", nullable: false),
                    porcentaje_impoconsumo = table.Column<decimal>(type: "TEXT", nullable: false),
                    excluido = table.Column<bool>(type: "INTEGER", nullable: false),
                    exento = table.Column<bool>(type: "INTEGER", nullable: false),
                    impuesto_dual = table.Column<bool>(type: "INTEGER", nullable: false),
                    pl_gravado = table.Column<bool>(type: "INTEGER", nullable: false),
                    pl_tipo_impuesto = table.Column<string>(type: "TEXT", nullable: true),
                    pl_porcentaje_iva = table.Column<decimal>(type: "TEXT", nullable: false),
                    pl_porcentaje_impoconsumo = table.Column<decimal>(type: "TEXT", nullable: false),
                    pl_excluido = table.Column<bool>(type: "INTEGER", nullable: false),
                    pl_exento = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos_variantes", x => x.id);
                    table.ForeignKey(
                        name: "FK_productos_variantes_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_detalle_factura_factura_id",
                table: "detalle_factura",
                column: "factura_id");

            migrationBuilder.CreateIndex(
                name: "IX_factura_metodos_pago_factura_id",
                table: "factura_metodos_pago",
                column: "factura_id");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_idempotency_key",
                table: "facturas",
                column: "idempotency_key",
                unique: true,
                filter: "idempotency_key IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_numero_factura",
                table: "facturas",
                column: "numero_factura");

            migrationBuilder.CreateIndex(
                name: "IX_metodos_pago_codigo_dian",
                table: "metodos_pago",
                column: "codigo_dian");

            migrationBuilder.CreateIndex(
                name: "IX_permisos_codigo",
                table: "permisos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_productos_categoria_id",
                table: "productos",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "IX_productos_codigo_barras",
                table: "productos",
                column: "codigo_barras");

            migrationBuilder.CreateIndex(
                name: "IX_productos_sku",
                table: "productos",
                column: "sku");

            migrationBuilder.CreateIndex(
                name: "IX_productos_variantes_codigo_barras",
                table: "productos_variantes",
                column: "codigo_barras");

            migrationBuilder.CreateIndex(
                name: "IX_productos_variantes_producto_id",
                table: "productos_variantes",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "IX_productos_variantes_sku",
                table: "productos_variantes",
                column: "sku");

            migrationBuilder.CreateIndex(
                name: "IX_roles_codigo",
                table: "roles",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_usuario",
                table: "usuarios",
                column: "usuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aperturas_caja");

            migrationBuilder.DropTable(
                name: "cajas");

            migrationBuilder.DropTable(
                name: "cierres_caja");

            migrationBuilder.DropTable(
                name: "ciudades");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "configuracion_sistema");

            migrationBuilder.DropTable(
                name: "departamentos");

            migrationBuilder.DropTable(
                name: "detalle_factura");

            migrationBuilder.DropTable(
                name: "factura_metodos_pago");

            migrationBuilder.DropTable(
                name: "metodos_pago");

            migrationBuilder.DropTable(
                name: "modulos_items");

            migrationBuilder.DropTable(
                name: "modulos_sistema");

            migrationBuilder.DropTable(
                name: "movimientos_caja");

            migrationBuilder.DropTable(
                name: "movimientos_inventario");

            migrationBuilder.DropTable(
                name: "permisos");

            migrationBuilder.DropTable(
                name: "productos_variantes");

            migrationBuilder.DropTable(
                name: "resoluciones_electronicas");

            migrationBuilder.DropTable(
                name: "rol_permisos");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "usuario_permisos");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "facturas");

            migrationBuilder.DropTable(
                name: "productos");

            migrationBuilder.DropTable(
                name: "categorias");
        }
    }
}

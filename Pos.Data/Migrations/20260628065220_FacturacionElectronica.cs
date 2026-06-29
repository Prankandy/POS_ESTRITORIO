using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pos.Data.Migrations
{
    /// <inheritdoc />
    public partial class FacturacionElectronica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "configuracion_factus",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    endpoint = table.Column<string>(type: "TEXT", nullable: false),
                    email = table.Column<string>(type: "TEXT", nullable: false),
                    password = table.Column<string>(type: "TEXT", nullable: false),
                    client_id = table.Column<string>(type: "TEXT", nullable: false),
                    client_secret = table.Column<string>(type: "TEXT", nullable: false),
                    access_token = table.Column<string>(type: "TEXT", nullable: true),
                    refresh_token = table.Column<string>(type: "TEXT", nullable: true),
                    token_expiry = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ambiente = table.Column<string>(type: "TEXT", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    nit = table.Column<string>(type: "TEXT", nullable: true),
                    razon_social = table.Column<string>(type: "TEXT", nullable: true),
                    nombre_comercial = table.Column<string>(type: "TEXT", nullable: true),
                    direccion = table.Column<string>(type: "TEXT", nullable: true),
                    telefono = table.Column<string>(type: "TEXT", nullable: true),
                    email_facturacion = table.Column<string>(type: "TEXT", nullable: true),
                    regimen_tributario = table.Column<string>(type: "TEXT", nullable: true),
                    tipo_contribuyente = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuracion_factus", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "facturas_electronicas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: false),
                    resolucion_id = table.Column<int>(type: "INTEGER", nullable: true),
                    numero_factura_electronica = table.Column<string>(type: "TEXT", nullable: false),
                    prefijo = table.Column<string>(type: "TEXT", nullable: false),
                    numero = table.Column<long>(type: "INTEGER", nullable: false),
                    cufe = table.Column<string>(type: "TEXT", nullable: true),
                    factus_id = table.Column<string>(type: "TEXT", nullable: true),
                    factus_status = table.Column<string>(type: "TEXT", nullable: true),
                    pdf_url = table.Column<string>(type: "TEXT", nullable: true),
                    xml_url = table.Column<string>(type: "TEXT", nullable: true),
                    attached_document_url = table.Column<string>(type: "TEXT", nullable: true),
                    factus_response = table.Column<string>(type: "TEXT", nullable: true),
                    error_message = table.Column<string>(type: "TEXT", nullable: true),
                    error_code = table.Column<string>(type: "TEXT", nullable: true),
                    subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                    impuestos = table.Column<decimal>(type: "TEXT", nullable: false),
                    descuentos = table.Column<decimal>(type: "TEXT", nullable: false),
                    total = table.Column<decimal>(type: "TEXT", nullable: false),
                    cliente_tipo_documento = table.Column<string>(type: "TEXT", nullable: true),
                    cliente_numero_documento = table.Column<string>(type: "TEXT", nullable: true),
                    cliente_nombre = table.Column<string>(type: "TEXT", nullable: true),
                    cliente_email = table.Column<string>(type: "TEXT", nullable: true),
                    cliente_telefono = table.Column<string>(type: "TEXT", nullable: true),
                    cliente_direccion = table.Column<string>(type: "TEXT", nullable: true),
                    fecha_emision = table.Column<DateTime>(type: "TEXT", nullable: false),
                    fecha_envio_factus = table.Column<DateTime>(type: "TEXT", nullable: true),
                    fecha_aprobacion_dian = table.Column<DateTime>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_facturas_electronicas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "historial_resoluciones",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    resolucion_id = table.Column<int>(type: "INTEGER", nullable: false),
                    numero_anterior = table.Column<long>(type: "INTEGER", nullable: false),
                    numero_nuevo = table.Column<long>(type: "INTEGER", nullable: false),
                    motivo = table.Column<string>(type: "TEXT", nullable: false),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: true),
                    usuario = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_historial_resoluciones", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "configuracion_factus");

            migrationBuilder.DropTable(
                name: "facturas_electronicas");

            migrationBuilder.DropTable(
                name: "historial_resoluciones");
        }
    }
}

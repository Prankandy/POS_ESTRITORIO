using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pos.Data.Migrations
{
    /// <inheritdoc />
    public partial class ComprasCxc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "abonos_cxc",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    cuenta_por_cobrar_id = table.Column<int>(type: "INTEGER", nullable: false),
                    monto = table.Column<decimal>(type: "TEXT", nullable: false),
                    metodo_pago_id = table.Column<int>(type: "INTEGER", nullable: false),
                    fecha_pago = table.Column<DateTime>(type: "TEXT", nullable: false),
                    referencia = table.Column<string>(type: "TEXT", nullable: true),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    created_by = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_abonos_cxc", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cuentas_por_cobrar",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: false),
                    cliente_id = table.Column<int>(type: "INTEGER", nullable: false),
                    monto_original = table.Column<decimal>(type: "TEXT", nullable: false),
                    monto_cxc = table.Column<decimal>(type: "TEXT", nullable: false),
                    saldo_pendiente = table.Column<decimal>(type: "TEXT", nullable: false),
                    fecha_factura = table.Column<DateTime>(type: "TEXT", nullable: false),
                    fecha_vencimiento = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    dias_credito = table.Column<int>(type: "INTEGER", nullable: false),
                    estado = table.Column<string>(type: "TEXT", nullable: false),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    created_by = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cuentas_por_cobrar", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "proveedores",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    razon_social = table.Column<string>(type: "TEXT", nullable: false),
                    nombre_comercial = table.Column<string>(type: "TEXT", nullable: true),
                    tipo_documento = table.Column<string>(type: "TEXT", nullable: false),
                    numero_documento = table.Column<string>(type: "TEXT", nullable: false),
                    email = table.Column<string>(type: "TEXT", nullable: true),
                    telefono = table.Column<string>(type: "TEXT", nullable: true),
                    celular = table.Column<string>(type: "TEXT", nullable: true),
                    direccion = table.Column<string>(type: "TEXT", nullable: true),
                    ciudad = table.Column<string>(type: "TEXT", nullable: true),
                    plazo_pago = table.Column<int>(type: "INTEGER", nullable: false),
                    nombre_contacto = table.Column<string>(type: "TEXT", nullable: true),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proveedores", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "abonos_cxc");

            migrationBuilder.DropTable(
                name: "cuentas_por_cobrar");

            migrationBuilder.DropTable(
                name: "proveedores");
        }
    }
}

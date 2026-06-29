using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pos.Data.Migrations
{
    /// <inheritdoc />
    public partial class Comandas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "comandas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    numero_comanda = table.Column<string>(type: "TEXT", nullable: false),
                    mesa_id = table.Column<int>(type: "INTEGER", nullable: false),
                    mesero_id = table.Column<int>(type: "INTEGER", nullable: true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: true),
                    estado = table.Column<string>(type: "TEXT", nullable: false),
                    notas_generales = table.Column<string>(type: "TEXT", nullable: true),
                    usuario = table.Column<string>(type: "TEXT", nullable: true),
                    mesero_nombre = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comandas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "detalle_comanda",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    comanda_id = table.Column<int>(type: "INTEGER", nullable: true),
                    producto_id = table.Column<int>(type: "INTEGER", nullable: true),
                    variante_id = table.Column<int>(type: "INTEGER", nullable: true),
                    cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "TEXT", nullable: false),
                    subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    estado = table.Column<string>(type: "TEXT", nullable: false),
                    motivo_anulacion = table.Column<string>(type: "TEXT", nullable: true),
                    zona_cocina_id = table.Column<int>(type: "INTEGER", nullable: true),
                    anulado_por = table.Column<int>(type: "INTEGER", nullable: true),
                    anulado_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_comanda", x => x.id);
                    table.ForeignKey(
                        name: "FK_detalle_comanda_comandas_comanda_id",
                        column: x => x.comanda_id,
                        principalTable: "comandas",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_comandas_mesa_id",
                table: "comandas",
                column: "mesa_id");

            migrationBuilder.CreateIndex(
                name: "IX_comandas_numero_comanda",
                table: "comandas",
                column: "numero_comanda");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_comanda_comanda_id",
                table: "detalle_comanda",
                column: "comanda_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "detalle_comanda");

            migrationBuilder.DropTable(
                name: "comandas");
        }
    }
}

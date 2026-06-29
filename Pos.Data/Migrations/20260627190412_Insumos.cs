using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pos.Data.Migrations
{
    /// <inheritdoc />
    public partial class Insumos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias_insumos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    color = table.Column<string>(type: "TEXT", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    codigo_externo = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias_insumos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "insumos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    categoria_insumo_id = table.Column<int>(type: "INTEGER", nullable: true),
                    unidad_medida_id = table.Column<int>(type: "INTEGER", nullable: false),
                    stock_actual = table.Column<decimal>(type: "TEXT", nullable: false),
                    stock_minimo = table.Column<decimal>(type: "TEXT", nullable: false),
                    costo_unitario = table.Column<decimal>(type: "TEXT", nullable: false),
                    costo_promedio = table.Column<decimal>(type: "TEXT", nullable: false),
                    proveedor_id = table.Column<int>(type: "INTEGER", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    codigo_externo = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insumos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "movimientos_insumos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    insumo_id = table.Column<int>(type: "INTEGER", nullable: false),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    cantidad = table.Column<decimal>(type: "TEXT", nullable: false),
                    stock_anterior = table.Column<decimal>(type: "TEXT", nullable: false),
                    stock_nuevo = table.Column<decimal>(type: "TEXT", nullable: false),
                    costo_unitario = table.Column<decimal>(type: "TEXT", nullable: true),
                    nota = table.Column<string>(type: "TEXT", nullable: true),
                    referencia_externa = table.Column<string>(type: "TEXT", nullable: true),
                    usuario_id = table.Column<int>(type: "INTEGER", nullable: true),
                    factura_id = table.Column<int>(type: "INTEGER", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_insumos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "recetas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    producto_id = table.Column<int>(type: "INTEGER", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: true),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    rendimiento = table.Column<int>(type: "INTEGER", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recetas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "unidades_medida",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    codigo = table.Column<string>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    factor_base = table.Column<decimal>(type: "TEXT", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unidades_medida", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "receta_insumos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    receta_id = table.Column<int>(type: "INTEGER", nullable: false),
                    insumo_id = table.Column<int>(type: "INTEGER", nullable: false),
                    cantidad = table.Column<decimal>(type: "TEXT", nullable: false),
                    unidad_medida_id = table.Column<int>(type: "INTEGER", nullable: false),
                    notas = table.Column<string>(type: "TEXT", nullable: true),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_receta_insumos", x => x.id);
                    table.ForeignKey(
                        name: "FK_receta_insumos_recetas_receta_id",
                        column: x => x.receta_id,
                        principalTable: "recetas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_insumos_insumo_id",
                table: "movimientos_insumos",
                column: "insumo_id");

            migrationBuilder.CreateIndex(
                name: "IX_receta_insumos_receta_id",
                table: "receta_insumos",
                column: "receta_id");

            migrationBuilder.CreateIndex(
                name: "IX_recetas_producto_id",
                table: "recetas",
                column: "producto_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "categorias_insumos");

            migrationBuilder.DropTable(
                name: "insumos");

            migrationBuilder.DropTable(
                name: "movimientos_insumos");

            migrationBuilder.DropTable(
                name: "receta_insumos");

            migrationBuilder.DropTable(
                name: "unidades_medida");

            migrationBuilder.DropTable(
                name: "recetas");
        }
    }
}

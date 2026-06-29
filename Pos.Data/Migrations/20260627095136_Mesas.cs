using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pos.Data.Migrations
{
    /// <inheritdoc />
    public partial class Mesas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "mesas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    numero = table.Column<int>(type: "INTEGER", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: true),
                    salon_id = table.Column<int>(type: "INTEGER", nullable: true),
                    capacidad = table.Column<int>(type: "INTEGER", nullable: false),
                    estado = table.Column<string>(type: "TEXT", nullable: false),
                    bloqueada_por = table.Column<int>(type: "INTEGER", nullable: true),
                    bloqueada_hasta = table.Column<DateTime>(type: "TEXT", nullable: true),
                    posicion_x = table.Column<double>(type: "REAL", nullable: false),
                    posicion_y = table.Column<double>(type: "REAL", nullable: false),
                    ancho = table.Column<double>(type: "REAL", nullable: false),
                    alto = table.Column<double>(type: "REAL", nullable: false),
                    rotacion = table.Column<double>(type: "REAL", nullable: false),
                    forma = table.Column<string>(type: "TEXT", nullable: false),
                    color = table.Column<string>(type: "TEXT", nullable: true),
                    z_index = table.Column<int>(type: "INTEGER", nullable: false),
                    icono = table.Column<string>(type: "TEXT", nullable: true),
                    activa = table.Column<bool>(type: "INTEGER", nullable: false),
                    mesa_padre_id = table.Column<int>(type: "INTEGER", nullable: true),
                    es_submesa = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mesas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "meseros",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_meseros", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "objetos_decorativos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    salon_id = table.Column<int>(type: "INTEGER", nullable: false),
                    tipo = table.Column<string>(type: "TEXT", nullable: false),
                    nombre = table.Column<string>(type: "TEXT", nullable: true),
                    posicion_x = table.Column<decimal>(type: "TEXT", nullable: false),
                    posicion_y = table.Column<decimal>(type: "TEXT", nullable: false),
                    ancho = table.Column<decimal>(type: "TEXT", nullable: false),
                    alto = table.Column<decimal>(type: "TEXT", nullable: false),
                    rotacion = table.Column<decimal>(type: "TEXT", nullable: false),
                    color = table.Column<string>(type: "TEXT", nullable: true),
                    z_index = table.Column<int>(type: "INTEGER", nullable: false),
                    icono = table.Column<string>(type: "TEXT", nullable: true),
                    propiedades = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_objetos_decorativos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "salones",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    plano_ancho = table.Column<decimal>(type: "TEXT", nullable: false),
                    plano_alto = table.Column<decimal>(type: "TEXT", nullable: false),
                    modo_visualizacion = table.Column<string>(type: "TEXT", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_salones", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "zonas_cocina",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nombre = table.Column<string>(type: "TEXT", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    color = table.Column<string>(type: "TEXT", nullable: false),
                    activa = table.Column<bool>(type: "INTEGER", nullable: false),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_zonas_cocina", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "mesas");

            migrationBuilder.DropTable(
                name: "meseros");

            migrationBuilder.DropTable(
                name: "objetos_decorativos");

            migrationBuilder.DropTable(
                name: "salones");

            migrationBuilder.DropTable(
                name: "zonas_cocina");
        }
    }
}

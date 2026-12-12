using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGC.AccesoADatos.Migrations
{
    
    public partial class IntegrarInventario : Migration
    {
       
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipos_Clientes_ClienteId",
                table: "Equipos");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipos_ModelosEquipo_ModeloEquipoId",
                table: "Equipos");

            migrationBuilder.DropForeignKey(
                name: "FK_LecturasMensuales_Equipos_EquipoId",
                table: "LecturasMensuales");

            migrationBuilder.DropForeignKey(
                name: "FK_LecturasMensuales_Usuarios_UsuarioRegistroId",
                table: "LecturasMensuales");

            migrationBuilder.DropIndex(
                name: "IX_LecturasMensuales_EquipoId",
                table: "LecturasMensuales");

            migrationBuilder.AlterColumn<string>(
                name: "Modelo",
                table: "ModelosEquipo",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Marca",
                table: "ModelosEquipo",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Periodo",
                table: "LecturasMensuales",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Ubicacion",
                table: "Equipos",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Serie",
                table: "Equipos",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Equipos",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Articulos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Costo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockActual = table.Column<int>(type: "int", nullable: false),
                    StockMinimo = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articulos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CompatibilidadesRepuesto",
                columns: table => new
                {
                    ArticuloId = table.Column<int>(type: "int", nullable: false),
                    ModeloEquipoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompatibilidadesRepuesto", x => new { x.ArticuloId, x.ModeloEquipoId });
                    table.ForeignKey(
                        name: "FK_CompatibilidadesRepuesto_Articulos_ArticuloId",
                        column: x => x.ArticuloId,
                        principalTable: "Articulos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompatibilidadesRepuesto_ModelosEquipo_ModeloEquipoId",
                        column: x => x.ModeloEquipoId,
                        principalTable: "ModelosEquipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientosInventario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticuloId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosInventario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovimientosInventario_Articulos_ArticuloId",
                        column: x => x.ArticuloId,
                        principalTable: "Articulos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosInventario_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModelosEquipo_Marca_Modelo",
                table: "ModelosEquipo",
                columns: new[] { "Marca", "Modelo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LecturasMensuales_EquipoId_Periodo",
                table: "LecturasMensuales",
                columns: new[] { "EquipoId", "Periodo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_Serie",
                table: "Equipos",
                column: "Serie",
                unique: true,
                filter: "[Serie] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Articulos_Codigo",
                table: "Articulos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompatibilidadesRepuesto_ModeloEquipoId",
                table: "CompatibilidadesRepuesto",
                column: "ModeloEquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_ArticuloId",
                table: "MovimientosInventario",
                column: "ArticuloId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_Fecha",
                table: "MovimientosInventario",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_UsuarioId",
                table: "MovimientosInventario",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipos_Clientes_ClienteId",
                table: "Equipos",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipos_ModelosEquipo_ModeloEquipoId",
                table: "Equipos",
                column: "ModeloEquipoId",
                principalTable: "ModelosEquipo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LecturasMensuales_Equipos_EquipoId",
                table: "LecturasMensuales",
                column: "EquipoId",
                principalTable: "Equipos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LecturasMensuales_Usuarios_UsuarioRegistroId",
                table: "LecturasMensuales",
                column: "UsuarioRegistroId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipos_Clientes_ClienteId",
                table: "Equipos");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipos_ModelosEquipo_ModeloEquipoId",
                table: "Equipos");

            migrationBuilder.DropForeignKey(
                name: "FK_LecturasMensuales_Equipos_EquipoId",
                table: "LecturasMensuales");

            migrationBuilder.DropForeignKey(
                name: "FK_LecturasMensuales_Usuarios_UsuarioRegistroId",
                table: "LecturasMensuales");

            migrationBuilder.DropTable(
                name: "CompatibilidadesRepuesto");

            migrationBuilder.DropTable(
                name: "MovimientosInventario");

            migrationBuilder.DropTable(
                name: "Articulos");

            migrationBuilder.DropIndex(
                name: "IX_ModelosEquipo_Marca_Modelo",
                table: "ModelosEquipo");

            migrationBuilder.DropIndex(
                name: "IX_LecturasMensuales_EquipoId_Periodo",
                table: "LecturasMensuales");

            migrationBuilder.DropIndex(
                name: "IX_Equipos_Serie",
                table: "Equipos");

            migrationBuilder.AlterColumn<string>(
                name: "Modelo",
                table: "ModelosEquipo",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "Marca",
                table: "ModelosEquipo",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "Periodo",
                table: "LecturasMensuales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(7)",
                oldMaxLength: 7);

            migrationBuilder.AlterColumn<string>(
                name: "Ubicacion",
                table: "Equipos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "Serie",
                table: "Equipos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Equipos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.CreateIndex(
                name: "IX_LecturasMensuales_EquipoId",
                table: "LecturasMensuales",
                column: "EquipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipos_Clientes_ClienteId",
                table: "Equipos",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipos_ModelosEquipo_ModeloEquipoId",
                table: "Equipos",
                column: "ModeloEquipoId",
                principalTable: "ModelosEquipo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LecturasMensuales_Equipos_EquipoId",
                table: "LecturasMensuales",
                column: "EquipoId",
                principalTable: "Equipos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LecturasMensuales_Usuarios_UsuarioRegistroId",
                table: "LecturasMensuales",
                column: "UsuarioRegistroId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

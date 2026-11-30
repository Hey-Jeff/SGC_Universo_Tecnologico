using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGC.AccesoADatos.Migrations;

/// <summary>Seguimiento de gestiones: rowversion y fecha de actualización en solicitudes, movimientos (tracking) y documentos adjuntos.</summary>
[DbContext(typeof(SgcDbContext))]
[Migration("20261127000000_IntegrarSeguimiento")]
public partial class IntegrarSeguimiento : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<byte[]>(name: "Version", table: "SolicitudesCredito", type: "rowversion", rowVersion: true, nullable: false, defaultValue: new byte[0]);
        migrationBuilder.AddColumn<DateTime>(name: "FechaActualizacion", table: "SolicitudesCredito", type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()");

        migrationBuilder.CreateTable(
            name: "MovimientosCredito",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                SolicitudCreditoId = table.Column<int>(type: "int", nullable: false),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                Accion = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                EstadoAnterior = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                EstadoNuevo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Comentario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovimientosCredito", x => x.Id);
                table.ForeignKey("FK_MovimientosCredito_SolicitudesCredito_SolicitudCreditoId", x => x.SolicitudCreditoId, "SolicitudesCredito", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_MovimientosCredito_Usuarios_UsuarioId", x => x.UsuarioId, "Usuarios", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DocumentosCredito",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                SolicitudCreditoId = table.Column<int>(type: "int", nullable: false),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Contenido = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DocumentosCredito", x => x.Id);
                table.ForeignKey("FK_DocumentosCredito_SolicitudesCredito_SolicitudCreditoId", x => x.SolicitudCreditoId, "SolicitudesCredito", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_DocumentosCredito_Usuarios_UsuarioId", x => x.UsuarioId, "Usuarios", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(name: "IX_MovimientosCredito_SolicitudCreditoId", table: "MovimientosCredito", column: "SolicitudCreditoId");
        migrationBuilder.CreateIndex(name: "IX_MovimientosCredito_UsuarioId", table: "MovimientosCredito", column: "UsuarioId");
        migrationBuilder.CreateIndex(name: "IX_DocumentosCredito_SolicitudCreditoId", table: "DocumentosCredito", column: "SolicitudCreditoId");
        migrationBuilder.CreateIndex(name: "IX_DocumentosCredito_UsuarioId", table: "DocumentosCredito", column: "UsuarioId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "DocumentosCredito");
        migrationBuilder.DropTable(name: "MovimientosCredito");
        migrationBuilder.DropColumn(name: "FechaActualizacion", table: "SolicitudesCredito");
        migrationBuilder.DropColumn(name: "Version", table: "SolicitudesCredito");
    }
}

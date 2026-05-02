using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace TurnoSystem.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Empleados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ventanilla = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportesAtencion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalTurnosGenerados = table.Column<int>(type: "int", nullable: false),
                    TotalTurnosAtendidos = table.Column<int>(type: "int", nullable: false),
                    TotalTurnosCancelados = table.Column<int>(type: "int", nullable: false),
                    TotalNormales = table.Column<int>(type: "int", nullable: false),
                    TotalPreferenciales = table.Column<int>(type: "int", nullable: false),
                    TiempoPromedioAtencionMinutos = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportesAtencion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Turnos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TipoTurno = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaLlamado = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaFinAtencion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VentanillaAsignada = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpleadoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turnos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Turnos_Empleados_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "Empleados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Empleados",
                columns: new[] { "Id", "Activo", "Email", "Nombre", "PasswordHash", "Ventanilla" },
                values: new object[,]
                {
                    { 1, true, "admin@turnos.com", "Admin Sistema", "$2b$11$tIyl1x4VnQxleuXrfvNxjO0pQ7pio3lpaxabqUMe7UqQpvO.XfKKy", "Ventanilla 1" },
                    { 2, true, "maria@turnos.com", "Maria Garcia", "$2b$11$tIyl1x4VnQxleuXrfvNxjO0pQ7pio3lpaxabqUMe7UqQpvO.XfKKy", "Ventanilla 2" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_Email",
                table: "Empleados",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportesAtencion_Fecha",
                table: "ReportesAtencion",
                column: "Fecha",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_EmpleadoId",
                table: "Turnos",
                column: "EmpleadoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Turnos");
            migrationBuilder.DropTable(name: "ReportesAtencion");
            migrationBuilder.DropTable(name: "Empleados");
        }
    }
}

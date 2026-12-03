using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpDeskWebIA.Datos.Migrations;

public partial class PermissionCatalogAndAssignments : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Permisos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Modulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreadoPorId = table.Column<int>(type: "int", nullable: true),
                FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModificadoPorId = table.Column<int>(type: "int", nullable: true),
                EstaEliminado = table.Column<bool>(type: "bit", nullable: false),
                FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Permisos", permiso => permiso.Id));

        migrationBuilder.CreateTable(
            name: "RolPermisos",
            columns: table => new
            {
                RolId = table.Column<int>(type: "int", nullable: false),
                PermisoId = table.Column<int>(type: "int", nullable: false),
                FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreadoPorId = table.Column<int>(type: "int", nullable: true),
                FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModificadoPorId = table.Column<int>(type: "int", nullable: true),
                EstaEliminado = table.Column<bool>(type: "bit", nullable: false),
                FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RolPermisos", permiso => new { permiso.RolId, permiso.PermisoId });
                table.ForeignKey(
                    name: "FK_RolPermisos_AspNetRoles_RolId",
                    column: permiso => permiso.RolId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RolPermisos_Permisos_PermisoId",
                    column: permiso => permiso.PermisoId,
                    principalTable: "Permisos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UsuarioPermisos",
            columns: table => new
            {
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                PermisoId = table.Column<int>(type: "int", nullable: false),
                FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreadoPorId = table.Column<int>(type: "int", nullable: true),
                FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModificadoPorId = table.Column<int>(type: "int", nullable: true),
                EstaEliminado = table.Column<bool>(type: "bit", nullable: false),
                FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UsuarioPermisos", permiso => new { permiso.UsuarioId, permiso.PermisoId });
                table.ForeignKey(
                    name: "FK_UsuarioPermisos_AspNetUsers_UsuarioId",
                    column: permiso => permiso.UsuarioId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UsuarioPermisos_Permisos_PermisoId",
                    column: permiso => permiso.PermisoId,
                    principalTable: "Permisos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Permisos_Nombre",
            table: "Permisos",
            column: "Nombre",
            unique: true,
            filter: "[EstaEliminado] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_RolPermisos_PermisoId",
            table: "RolPermisos",
            column: "PermisoId");

        migrationBuilder.CreateIndex(
            name: "IX_UsuarioPermisos_PermisoId",
            table: "UsuarioPermisos",
            column: "PermisoId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "RolPermisos");
        migrationBuilder.DropTable(name: "UsuarioPermisos");
        migrationBuilder.DropTable(name: "Permisos");
    }
}

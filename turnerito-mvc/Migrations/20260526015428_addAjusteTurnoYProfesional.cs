using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace turnerito_mvc.Migrations
{
    /// <inheritdoc />
    public partial class addAjusteTurnoYProfesional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_UsuarioId",
                table: "HorariosAtencion");

            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_AspNetUsers_UsuarioId",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "Apellido",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Turnos");

            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Turnos",
                newName: "ProfesionalId");

            migrationBuilder.RenameColumn(
                name: "Telefono",
                table: "Turnos",
                newName: "ClienteTelefono");

            migrationBuilder.RenameIndex(
                name: "IX_Turnos_UsuarioId",
                table: "Turnos",
                newName: "IX_Turnos_ProfesionalId");

            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "HorariosAtencion",
                newName: "ProfesionalId");

            migrationBuilder.RenameIndex(
                name: "IX_HorariosAtencion_UsuarioId",
                table: "HorariosAtencion",
                newName: "IX_HorariosAtencion_ProfesionalId");

            migrationBuilder.AddColumn<string>(
                name: "ClienteNombre",
                table: "Turnos",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ServicioId",
                table: "Turnos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_ServicioId",
                table: "Turnos",
                column: "ServicioId");

            migrationBuilder.AddForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_ProfesionalId",
                table: "HorariosAtencion",
                column: "ProfesionalId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_AspNetUsers_ProfesionalId",
                table: "Turnos",
                column: "ProfesionalId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_Servicios_ServicioId",
                table: "Turnos",
                column: "ServicioId",
                principalTable: "Servicios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_ProfesionalId",
                table: "HorariosAtencion");

            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_AspNetUsers_ProfesionalId",
                table: "Turnos");

            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_Servicios_ServicioId",
                table: "Turnos");

            migrationBuilder.DropIndex(
                name: "IX_Turnos_ServicioId",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "ClienteNombre",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "ServicioId",
                table: "Turnos");

            migrationBuilder.RenameColumn(
                name: "ProfesionalId",
                table: "Turnos",
                newName: "UsuarioId");

            migrationBuilder.RenameColumn(
                name: "ClienteTelefono",
                table: "Turnos",
                newName: "Telefono");

            migrationBuilder.RenameIndex(
                name: "IX_Turnos_ProfesionalId",
                table: "Turnos",
                newName: "IX_Turnos_UsuarioId");

            migrationBuilder.RenameColumn(
                name: "ProfesionalId",
                table: "HorariosAtencion",
                newName: "UsuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_HorariosAtencion_ProfesionalId",
                table: "HorariosAtencion",
                newName: "IX_HorariosAtencion_UsuarioId");

            migrationBuilder.AddColumn<string>(
                name: "Apellido",
                table: "Turnos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Turnos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_UsuarioId",
                table: "HorariosAtencion",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_AspNetUsers_UsuarioId",
                table: "Turnos",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}

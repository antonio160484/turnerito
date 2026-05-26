using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace turnerito_mvc.Migrations
{
    /// <inheritdoc />
    public partial class LastUsuarioIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_UsuarioId",
                table: "HorariosAtencion");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioId",
                table: "HorariosAtencion",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_UsuarioId",
                table: "HorariosAtencion",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_UsuarioId",
                table: "HorariosAtencion");

            migrationBuilder.AlterColumn<string>(
                name: "UsuarioId",
                table: "HorariosAtencion",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_HorariosAtencion_AspNetUsers_UsuarioId",
                table: "HorariosAtencion",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

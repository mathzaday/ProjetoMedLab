using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoMedLab.Migrations
{
    /// <inheritdoc />
    public partial class init54 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exames_Pacientes_PacienteId1",
                table: "Exames");

            migrationBuilder.DropIndex(
                name: "IX_Exames_PacienteId1",
                table: "Exames");

            migrationBuilder.DropColumn(
                name: "PacienteId1",
                table: "Exames");

            migrationBuilder.AlterColumn<int>(
                name: "PacienteId",
                table: "Exames",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Exames_PacienteId",
                table: "Exames",
                column: "PacienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exames_Pacientes_PacienteId",
                table: "Exames",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exames_Pacientes_PacienteId",
                table: "Exames");

            migrationBuilder.DropIndex(
                name: "IX_Exames_PacienteId",
                table: "Exames");

            migrationBuilder.AlterColumn<string>(
                name: "PacienteId",
                table: "Exames",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "PacienteId1",
                table: "Exames",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Exames_PacienteId1",
                table: "Exames",
                column: "PacienteId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Exames_Pacientes_PacienteId1",
                table: "Exames",
                column: "PacienteId1",
                principalTable: "Pacientes",
                principalColumn: "Id");
        }
    }
}

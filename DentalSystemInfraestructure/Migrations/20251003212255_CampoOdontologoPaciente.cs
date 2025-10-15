using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalSystemInfraestructure.Migrations
{
    /// <inheritdoc />
    public partial class CampoOdontologoPaciente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OdontologoId",
                table: "Pacientes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_OdontologoId",
                table: "Pacientes",
                column: "OdontologoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pacientes_Odontologos_OdontologoId",
                table: "Pacientes",
                column: "OdontologoId",
                principalTable: "Odontologos",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pacientes_Odontologos_OdontologoId",
                table: "Pacientes");

            migrationBuilder.DropIndex(
                name: "IX_Pacientes_OdontologoId",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "OdontologoId",
                table: "Pacientes");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalSystemInfraestructure.Migrations
{
    /// <inheritdoc />
    public partial class CorreccionCampoOdontologo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OdonotologoId",
                table: "Citas");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OdonotologoId",
                table: "Citas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}

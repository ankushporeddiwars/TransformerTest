using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTrtSelectedPhaseWinding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SelectedPhase",
                table: "TemperatureRiseTests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SelectedWinding",
                table: "TemperatureRiseTests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedPhase",
                table: "TemperatureRiseTests");

            migrationBuilder.DropColumn(
                name: "SelectedWinding",
                table: "TemperatureRiseTests");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReadingGaugeColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // OTI gauge reading
            migrationBuilder.AddColumn<decimal>(
                name: "OtiReading1",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            // WTI gauge readings 1-6
            migrationBuilder.AddColumn<decimal>(
                name: "WtiReading1",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WtiReading2",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WtiReading3",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WtiReading4",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WtiReading5",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WtiReading6",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            // Vrms channel
            migrationBuilder.AddColumn<decimal>(
                name: "Vrms",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            // CT wattmeter channels
            migrationBuilder.AddColumn<decimal>(
                name: "Ct1",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Ct2",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Ct3",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            // W wattmeter channels
            migrationBuilder.AddColumn<decimal>(
                name: "W1",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "W2",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "W3",
                table: "TemperatureRiseTestReadings",
                type: "decimal(18,4)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "OtiReading1", table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "WtiReading1", table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "WtiReading2", table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "WtiReading3", table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "WtiReading4", table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "WtiReading5", table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "WtiReading6", table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "Vrms",        table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "Ct1",         table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "Ct2",         table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "Ct3",         table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "W1",          table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "W2",          table: "TemperatureRiseTestReadings");
            migrationBuilder.DropColumn(name: "W3",          table: "TemperatureRiseTestReadings");
        }
    }
}

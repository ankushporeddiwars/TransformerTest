using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IncreaseReadingTypeLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReadingType",
                table: "TemperatureRiseTestReadings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "C",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldDefaultValue: "C");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReadingType",
                table: "TemperatureRiseTestReadings",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "C",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "C");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransformerTests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransformerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Make = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManufacturingYear = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RatingUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cooling = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HVVoltage = table.Column<int>(type: "int", nullable: false),
                    LVVoltage = table.Column<int>(type: "int", nullable: false),
                    Vector = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Frequency = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Taps = table.Column<int>(type: "int", nullable: false),
                    HV_1U = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HV_1V = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HV_1W = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LV_1U = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LV_1V = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LV_1W = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HV_AcceptanceLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LV_AcceptanceLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HV_TestCurrent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LV_TestCurrent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResistanceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransformerTests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransformerTests");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

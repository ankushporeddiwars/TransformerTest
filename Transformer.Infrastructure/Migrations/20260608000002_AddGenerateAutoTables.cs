using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGenerateAutoTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GenerateULRnoAuto",
                columns: table => new
                {
                    ID           = table.Column<int>(type: "int", nullable: false)
                                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartULRNo   = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    CurrentULRNo = table.Column<int>(type: "int", nullable: false),
                    Year         = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenerateULRnoAuto", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "GenerateReportNoAuto",
                columns: table => new
                {
                    ID              = table.Column<int>(type: "int", nullable: false)
                                          .Annotation("SqlServer:Identity", "1, 1"),
                    StartReportNo   = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    CurrentReportNo = table.Column<int>(type: "int", nullable: false),
                    Year            = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenerateReportNoAuto", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "GenerateULRnoAuto");
            migrationBuilder.DropTable(name: "GenerateReportNoAuto");
        }
    }
}

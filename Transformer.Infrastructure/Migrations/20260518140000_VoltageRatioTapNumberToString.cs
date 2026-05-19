using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class VoltageRatioTapNumberToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "ALTER TABLE [VoltageRatioTests] ALTER COLUMN [TapNumber] NVARCHAR(MAX) NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [VoltageRatioTests]
                SET [TapNumber] = NULL
                WHERE TRY_CAST([TapNumber] AS int) IS NULL AND [TapNumber] IS NOT NULL;
            ");
            migrationBuilder.Sql(
                "ALTER TABLE [VoltageRatioTests] ALTER COLUMN [TapNumber] INT NULL;");
        }
    }
}

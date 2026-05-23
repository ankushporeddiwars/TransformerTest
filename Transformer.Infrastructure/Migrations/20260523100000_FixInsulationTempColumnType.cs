using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixInsulationTempColumnType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The InsulationTests.Temp column was added directly to the database as int
            // on some systems, but the EF Core model maps it to double? (float).
            // Convert int → float where needed, or add the column if it doesn't exist yet.
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1 FROM sys.columns c
                    JOIN sys.objects o ON o.object_id = c.object_id
                    WHERE o.name = 'InsulationTests' AND c.name = 'Temp'
                )
                BEGIN
                    ALTER TABLE InsulationTests ADD Temp float NULL;
                END
                ELSE IF EXISTS (
                    SELECT 1 FROM sys.columns c
                    JOIN sys.objects o ON o.object_id = c.object_id
                    WHERE o.name = 'InsulationTests' AND c.name = 'Temp'
                      AND c.system_type_id = 56
                )
                BEGIN
                    ALTER TABLE InsulationTests ALTER COLUMN Temp float NULL;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM sys.columns c
                    JOIN sys.objects o ON o.object_id = c.object_id
                    WHERE o.name = 'InsulationTests' AND c.name = 'Temp'
                      AND c.system_type_id = 62
                )
                BEGIN
                    ALTER TABLE InsulationTests ALTER COLUMN Temp int NULL;
                END
            ");
        }
    }
}

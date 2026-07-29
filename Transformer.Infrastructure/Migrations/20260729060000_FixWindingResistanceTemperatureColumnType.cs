using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Transformer.Infrastructure.Data;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AppDbContext))]
    [Migration("20260729060000_FixWindingResistanceTemperatureColumnType")]
    public partial class FixWindingResistanceTemperatureColumnType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // WindingResistanceTests.Temperature was int, which silently truncated the
            // decimal values entered into dgvWindingResistance's temperature cell
            // (e.g. 45.75 -> 45). The EF Core model now maps it to decimal(18,4);
            // convert existing int columns in place, or add the column as decimal if
            // some system never got it at all.
            //
            // A default constraint on the column (auto-named per database, e.g.
            // DF__WindingRe__Tempe__xxxxxxxx) blocks ALTER COLUMN, so it must be
            // dropped by name (looked up dynamically — the name isn't the same across
            // systems) before altering, then recreated under a stable, known name.
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM sys.columns c
                    JOIN sys.objects o ON o.object_id = c.object_id
                    WHERE o.name = 'WindingResistanceTests' AND c.name = 'Temperature'
                      AND c.system_type_id = 56 -- int
                )
                BEGIN
                    DECLARE @dfName sysname;
                    SELECT @dfName = dc.name
                    FROM sys.default_constraints dc
                    JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                    WHERE dc.parent_object_id = OBJECT_ID('WindingResistanceTests') AND c.name = 'Temperature';

                    IF @dfName IS NOT NULL
                        EXEC('ALTER TABLE WindingResistanceTests DROP CONSTRAINT [' + @dfName + ']');

                    ALTER TABLE WindingResistanceTests ALTER COLUMN Temperature decimal(18,4) NULL;

                    IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_WindingResistanceTests_Temperature')
                        ALTER TABLE WindingResistanceTests ADD CONSTRAINT DF_WindingResistanceTests_Temperature DEFAULT (0) FOR Temperature;
                END
                ELSE IF NOT EXISTS (
                    SELECT 1 FROM sys.columns c
                    JOIN sys.objects o ON o.object_id = c.object_id
                    WHERE o.name = 'WindingResistanceTests' AND c.name = 'Temperature'
                )
                BEGIN
                    ALTER TABLE WindingResistanceTests ADD Temperature decimal(18,4) NULL
                        CONSTRAINT DF_WindingResistanceTests_Temperature DEFAULT (0);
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
                    WHERE o.name = 'WindingResistanceTests' AND c.name = 'Temperature'
                      AND c.system_type_id = 106 -- decimal
                )
                BEGIN
                    DECLARE @dfName sysname;
                    SELECT @dfName = dc.name
                    FROM sys.default_constraints dc
                    JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                    WHERE dc.parent_object_id = OBJECT_ID('WindingResistanceTests') AND c.name = 'Temperature';

                    IF @dfName IS NOT NULL
                        EXEC('ALTER TABLE WindingResistanceTests DROP CONSTRAINT [' + @dfName + ']');

                    ALTER TABLE WindingResistanceTests ALTER COLUMN Temperature int NULL;

                    IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_WindingResistanceTests_Temperature')
                        ALTER TABLE WindingResistanceTests ADD CONSTRAINT DF_WindingResistanceTests_Temperature DEFAULT (0) FOR Temperature;
                END
            ");
        }
    }
}

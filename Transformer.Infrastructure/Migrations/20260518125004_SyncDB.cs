using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // sp_rename N'[torder_TAT].[note4]', N'Note4', 'COLUMN' was the original
            // command, but it fails on databases where the column is already named 'Note4'
            // (SQL Server CI collation treats note4 == Note4, making the rename ambiguous).
            // The conditional below uses a binary-collation check to only rename when the
            // column name is literally lowercase 'note4'.
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM   sys.columns c
                    JOIN   sys.objects o ON o.object_id = c.object_id
                    WHERE  o.name = 'torder_TAT'
                      AND  c.name COLLATE Latin1_General_BIN = 'note4'
                )
                BEGIN
                    EXEC sp_rename N'[torder_TAT].[note4]', N'Note4', 'COLUMN';
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM   sys.columns c
                    JOIN   sys.objects o ON o.object_id = c.object_id
                    WHERE  o.name = 'torder_TAT'
                      AND  c.name COLLATE Latin1_General_BIN = 'Note4'
                )
                BEGIN
                    EXEC sp_rename N'[torder_TAT].[Note4]', N'note4', 'COLUMN';
                END
            ");
        }
    }
}

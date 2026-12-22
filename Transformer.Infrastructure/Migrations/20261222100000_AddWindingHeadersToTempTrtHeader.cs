using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Transformer.Infrastructure.Data;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AppDbContext))]
    [Migration("20261222100000_AddWindingHeadersToTempTrtHeader")]
    public partial class AddWindingHeadersToTempTrtHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // temp_trt_header.h1..h6 are shared by two reports with different meanings:
            //   - Save (UpsertReportTempTablesAsync) writes Tab-1 reading-grid captions (t1, t2, ...)
            //   - Tab-3 Print writes winding names (HV, LV, ...) for the trt_detHeader report
            // Whichever ran last won. Winding names now get their own columns wind_h1..wind_h6.
            // Old rows keep NULL here and the report query falls back to h1..h6.
            for (int i = 1; i <= 6; i++)
            {
                migrationBuilder.Sql(
                    $"IF COL_LENGTH('temp_trt_header', 'wind_h{i}') IS NULL " +
                    $"ALTER TABLE temp_trt_header ADD wind_h{i} nvarchar(50) NULL;");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (int i = 1; i <= 6; i++)
            {
                migrationBuilder.Sql(
                    $"IF COL_LENGTH('temp_trt_header', 'wind_h{i}') IS NOT NULL " +
                    $"ALTER TABLE temp_trt_header DROP COLUMN wind_h{i};");
            }
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Transformer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixResultTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ----------------------------------------------------------------
            // LLTestResult — table is completely missing; create it.
            // ----------------------------------------------------------------
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LLTestResult' AND type = 'U')
BEGIN
    CREATE TABLE [LLTestResult] (
        [Id]         int            IDENTITY(1,1) NOT NULL,
        [MainID]     int            NULL,
        [srno]       nvarchar(max)  NULL,
        [Lot]        nvarchar(max)  NULL,
        [TestType]   nvarchar(max)  NULL,
        [TapNo]      int            NULL,
        [Result]     nvarchar(max)  NULL,
        [Remark]     nvarchar(max)  NULL,
        [Conclusion] nvarchar(max)  NULL,
        CONSTRAINT [PK_LLTestResult] PRIMARY KEY ([Id])
    );
END
");

            // ----------------------------------------------------------------
            // IOVTTestResult — may also be missing; create it if absent.
            // ----------------------------------------------------------------
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IOVTTestResult' AND type = 'U')
BEGIN
    CREATE TABLE [IOVTTestResult] (
        [Id]         int            IDENTITY(1,1) NOT NULL,
        [MainID]     int            NULL,
        [srno]       nvarchar(max)  NULL,
        [Lot]        nvarchar(max)  NULL,
        [TestType]   nvarchar(max)  NULL,
        [TapNo]      int            NULL,
        [Result]     nvarchar(max)  NULL,
        [Remark]     nvarchar(max)  NULL,
        [Conclusion] nvarchar(max)  NULL,
        CONSTRAINT [PK_IOVTTestResult] PRIMARY KEY ([Id])
    );
END
");

            // ----------------------------------------------------------------
            // NLLTestResult — table exists from the legacy VB app but has no
            // Id (IDENTITY) column.  Rebuild it preserving all existing rows.
            // ----------------------------------------------------------------
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'NLLTestResult' AND type = 'U')
   AND NOT EXISTS (
       SELECT 1 FROM sys.columns c
       JOIN   sys.tables  t ON t.object_id = c.object_id
       WHERE  t.name = 'NLLTestResult' AND c.name = 'Id'
   )
BEGIN
    -- Preserve existing rows in a staging table
    SELECT
        ISNULL(CAST(MainID AS int),   NULL) AS MainID,
        ISNULL(CAST(srno   AS nvarchar(max)), NULL) AS srno,
        -- Lot column may not exist in the legacy table; default to NULL
        CAST(NULL AS nvarchar(max))          AS Lot,
        ISNULL(CAST(TestType AS nvarchar(max)), NULL) AS TestType,
        ISNULL(CAST(TapNo    AS int),  NULL) AS TapNo,
        ISNULL(CAST(Result   AS nvarchar(max)), NULL) AS [Result],
        ISNULL(CAST(Remark   AS nvarchar(max)), NULL) AS Remark,
        ISNULL(CAST(Conclusion AS nvarchar(max)), NULL) AS Conclusion
    INTO [NLLTestResult_Migration_Backup]
    FROM [NLLTestResult];

    DROP TABLE [NLLTestResult];

    CREATE TABLE [NLLTestResult] (
        [Id]         int            IDENTITY(1,1) NOT NULL,
        [MainID]     int            NULL,
        [srno]       nvarchar(max)  NULL,
        [Lot]        nvarchar(max)  NULL,
        [TestType]   nvarchar(max)  NULL,
        [TapNo]      int            NULL,
        [Result]     nvarchar(max)  NULL,
        [Remark]     nvarchar(max)  NULL,
        [Conclusion] nvarchar(max)  NULL,
        CONSTRAINT [PK_NLLTestResult] PRIMARY KEY ([Id])
    );

    INSERT INTO [NLLTestResult] (MainID, srno, Lot, TestType, TapNo, [Result], Remark, Conclusion)
    SELECT MainID, srno, Lot, TestType, TapNo, [Result], Remark, Conclusion
    FROM [NLLTestResult_Migration_Backup];

    DROP TABLE [NLLTestResult_Migration_Backup];
END
ELSE IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'NLLTestResult' AND type = 'U')
BEGIN
    CREATE TABLE [NLLTestResult] (
        [Id]         int            IDENTITY(1,1) NOT NULL,
        [MainID]     int            NULL,
        [srno]       nvarchar(max)  NULL,
        [Lot]        nvarchar(max)  NULL,
        [TestType]   nvarchar(max)  NULL,
        [TapNo]      int            NULL,
        [Result]     nvarchar(max)  NULL,
        [Remark]     nvarchar(max)  NULL,
        [Conclusion] nvarchar(max)  NULL,
        CONSTRAINT [PK_NLLTestResult] PRIMARY KEY ([Id])
    );
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS [LLTestResult];");
            migrationBuilder.Sql("DROP TABLE IF EXISTS [IOVTTestResult];");
            // NLLTestResult rebuild cannot be safely reversed without data loss
        }
    }
}

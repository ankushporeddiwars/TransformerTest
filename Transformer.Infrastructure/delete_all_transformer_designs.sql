/* =============================================================================
   delete_all_transformer_designs.sql

   Deletes ALL Transformer Designs (TransformerTests) and every table that holds
   data belonging to a design / lot / serial number (tests, results, TRT, TAT,
   freeze/ULR, fault logs, lots).

   MASTER / CONFIGURATION TABLES ARE NOT TOUCHED:
     Users, MasterData, DesignDataEntities (templates), ExportTemplates,
     ConnectionMasters, VectorMasters, TypeMasters, PhaseMasters, METALMASTER,
     InstrumentSettings, scanner, chanel, trip_settings, TblCTPanel,
     ReportHeaders, GenerateULRnoAuto, GenerateReportNoAuto, __EFMigrationsHistory

   HOW TO RUN
     1. Take a full database backup first.
     2. Run as-is (@Commit = 0)  -> DRY RUN: shows row counts, then ROLLS BACK.
     3. Check the output, set @Commit = 1 and run again to actually delete.

   OPTIONS
     @ReseedIdentity = 1  -> identity columns of the cleared tables restart at 1
     @ResetCounters  = 1  -> also reset ULR / Report No running counters
                             (GenerateULRnoAuto, GenerateReportNoAuto)
   ============================================================================= */

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Commit         bit = 0;   -- 0 = dry run (rollback), 1 = delete for real
DECLARE @ReseedIdentity bit = 0;   -- 1 = restart identity values at 1
DECLARE @ResetCounters  bit = 0;   -- 1 = reset ULR / Report No counters

/* ---- Tables to clear, in delete order (children first, TransformerTests last) ---- */
DECLARE @Tables TABLE (Seq int IDENTITY(1,1) PRIMARY KEY, TableName sysname NOT NULL);
INSERT INTO @Tables (TableName) VALUES
    -- Temperature Rise Test (new) : deepest children first
    ('ResistanceMeasurementReadings'),
    ('ResistanceMeasurements'),
    ('TemperatureDeterminationReadings'),
    ('TemperatureDeterminations'),
    ('TemperatureRiseTestReadings'),
    ('TemperatureRiseTests'),

    -- Test result tables
    ('HVTestResult'),
    ('IOVTTestResult'),
    ('LLTestResult'),
    ('NLLTestResult'),

    -- Routine tests (FK -> TransformerTests)
    ('HighVoltageTests'),
    ('InducedOverVoltageTests'),
    ('InsulationTests'),
    ('LoadLossTests'),
    ('NoLoadLossTests'),
    ('VoltageRatioTests'),
    ('WindingResistanceTests'),

    -- Legacy TRT tables (MainId / LotId)
    ('trt_details_for_Report'),
    ('trt_details_det'),
    ('trt_detail'),
    ('trt_dgv_header'),
    ('trt_cool_curve'),
    ('Trt_image'),
    ('trt_UploadImage'),
    ('trtest'),
    ('trt_header'),
    ('shrt_trt_detail'),
    ('shrt_trt_header'),
    ('temp_trt_detail'),
    ('temp_trt_det'),
    ('temp_trt_header'),

    -- TAT / Other Details / Freeze / ULR / Faults (MainID / srno)
    ('OrderSampleDetail_TAT'),
    ('OrderTestDetail_TAT'),
    ('AllTest_UploadImage_TAT'),
    ('torder_TAT'),
    ('FreezeData'),
    ('GenerateULRno'),
    ('FaultData'),

    -- Lots
    ('LotTransformers'),
    ('Lots'),

    -- Legacy VB design tables (only if they still exist in this DB)
    ('BulkMainDET'),
    ('bulkMain'),

    -- Transformer Design itself
    ('TransformerTests');

/* ---- Pre-check: any OTHER table with a FK to a table we clear? (would block delete) ---- */
PRINT '--- Pre-check: foreign keys from tables NOT in this script ---';
SELECT  OBJECT_NAME(fk.parent_object_id)      AS ReferencingTable,
        fk.name                               AS ForeignKey,
        OBJECT_NAME(fk.referenced_object_id)  AS ReferencedTable
FROM    sys.foreign_keys fk
WHERE   OBJECT_NAME(fk.referenced_object_id) IN (SELECT TableName FROM @Tables)
  AND   OBJECT_NAME(fk.parent_object_id) NOT IN (SELECT TableName FROM @Tables);
IF @@ROWCOUNT = 0 PRINT 'None - OK.';

/* ---- Delete ---- */
DECLARE @Seq int, @Name sysname, @Sql nvarchar(max), @Rows int;
DECLARE @Result TABLE (Seq int, TableName sysname, RowsDeleted int NULL, Note varchar(50));

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR SELECT Seq, TableName FROM @Tables ORDER BY Seq;
    OPEN cur;
    FETCH NEXT FROM cur INTO @Seq, @Name;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF OBJECT_ID(N'dbo.' + QUOTENAME(@Name), N'U') IS NULL
        BEGIN
            INSERT INTO @Result VALUES (@Seq, @Name, NULL, 'table not found - skipped');
        END
        ELSE
        BEGIN
            SET @Sql = N'DELETE FROM dbo.' + QUOTENAME(@Name) + N'; SET @r = @@ROWCOUNT;';
            EXEC sp_executesql @Sql, N'@r int OUTPUT', @r = @Rows OUTPUT;
            INSERT INTO @Result VALUES (@Seq, @Name, @Rows,
                CASE WHEN @Commit = 1 THEN 'deleted' ELSE 'DRY RUN - would delete' END);

            IF @ReseedIdentity = 1 AND OBJECTPROPERTY(OBJECT_ID(N'dbo.' + QUOTENAME(@Name)), 'TableHasIdentity') = 1
            BEGIN
                SET @Sql = N'DBCC CHECKIDENT (''dbo.' + QUOTENAME(@Name) + N''', RESEED, 0) WITH NO_INFOMSGS;';
                EXEC sp_executesql @Sql;
            END
        END
        FETCH NEXT FROM cur INTO @Seq, @Name;
    END
    CLOSE cur;
    DEALLOCATE cur;

    /* Optional: reset ULR / Report No running counters (they are configuration-like) */
    IF @ResetCounters = 1
    BEGIN
        IF OBJECT_ID(N'dbo.GenerateULRnoAuto', N'U') IS NOT NULL
        BEGIN
            UPDATE dbo.GenerateULRnoAuto SET CurrentULRNo = 0;
            INSERT INTO @Result VALUES (999, 'GenerateULRnoAuto', @@ROWCOUNT, 'counter reset to 0');
        END
        IF OBJECT_ID(N'dbo.GenerateReportNoAuto', N'U') IS NOT NULL
        BEGIN
            UPDATE dbo.GenerateReportNoAuto SET CurrentReportNo = 0;
            INSERT INTO @Result VALUES (1000, 'GenerateReportNoAuto', @@ROWCOUNT, 'counter reset to 0');
        END
    END

    SELECT CASE WHEN @Commit = 1 THEN 'COMMIT - data deleted'
                ELSE 'DRY RUN - rolled back, nothing deleted (set @Commit = 1)' END AS Mode;
    SELECT TableName, RowsDeleted, Note FROM @Result ORDER BY Seq;

    IF @Commit = 1
    BEGIN
        COMMIT TRANSACTION;
        PRINT '*** COMMITTED: all transformer designs and dependent data deleted. ***';
    END
    ELSE
    BEGIN
        ROLLBACK TRANSACTION;
        PRINT '*** DRY RUN: nothing was deleted (rolled back). Set @Commit = 1 to delete. ***';
    END
END TRY
BEGIN CATCH
    IF CURSOR_STATUS('local', 'cur') >= 0 BEGIN CLOSE cur; DEALLOCATE cur; END
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

    SELECT TableName, RowsDeleted, Note FROM @Result ORDER BY Seq;   -- progress before the error
    PRINT '*** ERROR - everything rolled back, nothing deleted. ***';
    PRINT 'Failed on table: ' + ISNULL(@Name, '?');
    PRINT ERROR_MESSAGE();
END CATCH;

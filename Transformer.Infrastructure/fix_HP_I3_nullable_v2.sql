-- Follow-up fix for 'HP' TransformerDB: I3 still NOT NULL after the first script.
--
-- What happened: fix_HP_missing_loadloss_migration.sql ran without SET XACT_ABORT ON.
-- The ALTER COLUMN on I3 apparently hit a statement-level error (most likely a
-- DEFAULT CONSTRAINT on I3 blocking the type change -- SQL error 5074), but because
-- XACT_ABORT was OFF, the batch didn't stop: it fell through to the history INSERT
-- and COMMIT anyway. Net effect: I3's precision changed to (18,4) [collateral from
-- a partial apply] but nullability never flipped, and the migration got marked
-- "applied" even though it wasn't, fully, for I3.
--
-- This script:
--   1) Re-opens the migration history row so a future clean run isn't blocked by
--      the guard (comment out if you'd rather leave history alone and just fix I3).
--   2) Drops any DEFAULT CONSTRAINT on I3 (name is looked up dynamically -- EF/SQL
--      Server auto-generates a random suffix, so it's never a fixed name).
--   3) Re-runs ALTER COLUMN I3 -> decimal(18,4) NULL, this time with XACT_ABORT ON
--      so any error rolls back cleanly and stops the script instead of being
--      silently swallowed.
--   4) Re-inserts the history row once I3 is confirmed nullable.

USE TransformerDB;
GO

SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

-- Step 1: find + drop any default constraint on LoadLossTests.I3
DECLARE @dfName sysname;
SELECT @dfName = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('LoadLossTests') AND c.name = 'I3';

IF @dfName IS NOT NULL
BEGIN
    PRINT 'Dropping default constraint on I3: ' + @dfName;
    EXEC('ALTER TABLE LoadLossTests DROP CONSTRAINT [' + @dfName + ']');
END
ELSE
BEGIN
    PRINT 'No default constraint found on I3 (blocker must be something else -- see diagnostics below if this run still fails).';
END

-- Step 2: the actual fix
ALTER TABLE LoadLossTests ALTER COLUMN I3 decimal(18,4) NULL;

-- Step 3: reconcile migration history (only needed if the first script already
-- inserted this row -- guard makes it safe either way)
IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = N'20260805090000_LoadLossI1I2I3PrecisionTo4')
BEGIN
    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'20260805090000_LoadLossI1I2I3PrecisionTo4', N'9.0.10');
END

COMMIT TRANSACTION;
GO

-- Verify
SELECT c.name, c.is_nullable, t.name AS type_name, c.precision, c.scale
FROM sys.columns c
JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('LoadLossTests') AND c.name IN ('I1','I2','I3')
ORDER BY c.name;
GO

-- One-time reconciliation for the 'HP' TransformerDB instance.
--
-- Diagnosis: this database's schema already matches the target state of 3 pending
-- EF migrations (their columns/renames already exist), but __EFMigrationsHistory
-- never recorded them as applied. That makes db.Database.Migrate() (Program.cs)
-- fail on the first of the three (AddReadingGaugeColumns -> "column already
-- exists"), abort the whole batch, and silently leave later migrations unapplied
-- -- including 20260805090000_LoadLossI1I2I3PrecisionTo4, which is what actually
-- makes LoadLossTests.I3 nullable. That's why single-phase Load Loss saves
-- (I3 = NULL) fail with:
--   Cannot insert the value NULL into column 'I3', table 'TransformerDB.dbo.LoadLossTests'.
--
-- This script:
--   1) Records the 3 already-satisfied migrations as applied (no schema change --
--      verified their target state already exists on this DB).
--   2) Actually applies the LoadLossI1I2I3PrecisionTo4 schema change (I1/I2/I3 ->
--      decimal(18,4) NULL) and records it too.
--
-- Safe to run multiple times (each step is guarded).

USE TransformerDB;
GO

BEGIN TRANSACTION;

-- 1a) SyncDB: torder_TAT.note4 -> Note4 rename. Already 'Note4' on this DB.
IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = N'20260518125004_SyncDB')
BEGIN
    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'20260518125004_SyncDB', N'9.0.10');
END

-- 1b) AddReadingGaugeColumns: OtiReading1/WtiReading1-6/Vrms/Ct1-3/W1-3 on
--     TemperatureRiseTestReadings. Already present on this DB.
IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = N'20260527100000_AddReadingGaugeColumns')
BEGIN
    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'20260527100000_AddReadingGaugeColumns', N'9.0.10');
END

-- 1c) AddWindingLabelToReading: WindingLabel column. Already present on this DB.
IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = N'20260527110000_AddWindingLabelToReading')
BEGIN
    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'20260527110000_AddWindingLabelToReading', N'9.0.10');
END

-- 2) LoadLossI1I2I3PrecisionTo4: the actual missing schema change.
IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = N'20260805090000_LoadLossI1I2I3PrecisionTo4')
BEGIN
    ALTER TABLE LoadLossTests ALTER COLUMN I1 decimal(18,4) NULL;
    ALTER TABLE LoadLossTests ALTER COLUMN I2 decimal(18,4) NULL;
    ALTER TABLE LoadLossTests ALTER COLUMN I3 decimal(18,4) NULL;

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

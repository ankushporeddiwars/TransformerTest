IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251209173843_InitialCreate'
)
BEGIN
    CREATE TABLE [TransformerTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerName] nvarchar(max) NOT NULL,
        [SerialNumber] nvarchar(max) NOT NULL,
        [Make] nvarchar(max) NOT NULL,
        [ManufacturingYear] int NOT NULL,
        [Rating] decimal(18,2) NOT NULL,
        [RatingUnit] nvarchar(max) NOT NULL,
        [Type] nvarchar(max) NOT NULL,
        [Cooling] nvarchar(max) NOT NULL,
        [HVVoltage] int NOT NULL,
        [LVVoltage] int NOT NULL,
        [Vector] nvarchar(max) NOT NULL,
        [Frequency] decimal(18,2) NOT NULL,
        [Taps] int NOT NULL,
        [HV_1U] decimal(18,2) NULL,
        [HV_1V] decimal(18,2) NULL,
        [HV_1W] decimal(18,2) NULL,
        [LV_1U] decimal(18,2) NULL,
        [LV_1V] decimal(18,2) NULL,
        [LV_1W] decimal(18,2) NULL,
        [HV_AcceptanceLimit] decimal(18,2) NULL,
        [LV_AcceptanceLimit] decimal(18,2) NULL,
        [HV_TestCurrent] nvarchar(max) NOT NULL,
        [LV_TestCurrent] nvarchar(max) NOT NULL,
        [ResistanceType] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_TransformerTests] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251209173843_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [Username] nvarchar(max) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251209173843_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251209173843_InitialCreate', N'9.0.10');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    DECLARE @var sysname;
    SELECT @var = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'HVVoltage');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var + '];');
    ALTER TABLE [TransformerTests] DROP COLUMN [HVVoltage];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'LVVoltage');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [TransformerTests] DROP COLUMN [LVVoltage];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'ManufacturingYear');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [TransformerTests] DROP COLUMN [ManufacturingYear];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    EXEC sp_rename N'[TransformerTests].[Taps]', N'Phase', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    EXEC sp_rename N'[TransformerTests].[RatingUnit]', N'WindingSecondary', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    EXEC sp_rename N'[TransformerTests].[LV_AcceptanceLimit]', N'TolerenceImpedence', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'SerialNumber');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [SerialNumber] bit NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Rating');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Rating] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'CreatedDate');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [CreatedDate] date NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [AcceptanceCriteriavoltageRatio] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [AcceptanceTolerence] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [CTRatio] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [CTRatioIOVT] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [CTRatioLoadLoss] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [Conditions] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [DesignData] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [Efficiency] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [FrqIOVT] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [GuaranteedImpedence] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [GuaranteedLoadLoss100] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [GuaranteedLoadLoss50] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [HV_IOVT] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [HV_Unit] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [InsulationTime] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [KVA] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [LV_IOVT] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [LV_Unit] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [NoLoadCurrent] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [NoLoadLoass] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [Notes] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [OilQuantity] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PODate] date NOT NULL DEFAULT '0001-01-01';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PTRatio] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PTRatioIOVT] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PTRatioLoadLoss] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PoNumber] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PrimaryCurrent] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PrimaryFour] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PrimaryOne] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PrimaryThree] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PrimaryTwo] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [PrimaryVoltage] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [RefTemprature] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [ReferenceStandard] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [ReviewedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [Root] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [SecondaryCurrent] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [SecondaryFour] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [SecondaryKVA] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [SecondaryOne] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [SecondaryThree] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [SecondaryTwo] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [SecondaryVoltage] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [StarRating] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TapChanger] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TapProvided] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TempRise] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TemperatureWinding] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TemplateName] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TestDate] date NOT NULL DEFAULT '0001-01-01';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [Time] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TimeVoltageTest] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TotalLoss] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TotalLossCheckBox100] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TotalLossCheckBox75] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [TransfomerQty] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [Voltage] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [VoltageIn] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [VoltageSteps] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [VoltageTo] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [Winding] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [WindingMaterial] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [WindingPrimary] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [WindingVariation] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    CREATE TABLE [MasterData] (
        [Id] int NOT NULL IDENTITY,
        [Category] nvarchar(50) NOT NULL,
        [Value] nvarchar(100) NOT NULL,
        [Keyword] nvarchar(50) NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_MasterData] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112175853_MasterTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260112175853_MasterTable', N'9.0.10');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'TransformerName');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [TransformerTests] DROP COLUMN [TransformerName];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [ConfirmPassword] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [Designation] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [Email] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [FullName] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [Gender] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [ModifiedDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [PhoneNumber] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [Role] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [SecurityAnswer] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    ALTER TABLE [Users] ADD [SecurityQuestion] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'WindingVariation');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [WindingVariation] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'WindingSecondary');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [WindingSecondary] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'WindingPrimary');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [WindingPrimary] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'WindingMaterial');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [WindingMaterial] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Winding');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Winding] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Vector');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Vector] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Type');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Type] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'TimeVoltageTest');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [TimeVoltageTest] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'TemplateName');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [TemplateName] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'TapProvided');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [TapProvided] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'TapChanger');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [TapChanger] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var18 sysname;
    SELECT @var18 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'StarRating');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var18 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [StarRating] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var19 sysname;
    SELECT @var19 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'SecondaryTwo');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var19 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [SecondaryTwo] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var20 sysname;
    SELECT @var20 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'SecondaryThree');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var20 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [SecondaryThree] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var21 sysname;
    SELECT @var21 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'SecondaryOne');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var21 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [SecondaryOne] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var22 sysname;
    SELECT @var22 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'SecondaryFour');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var22 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [SecondaryFour] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var23 sysname;
    SELECT @var23 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Root');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var23 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Root] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var24 sysname;
    SELECT @var24 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'ReviewedBy');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var24 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [ReviewedBy] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var25 sysname;
    SELECT @var25 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'ReferenceStandard');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var25 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [ReferenceStandard] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var26 sysname;
    SELECT @var26 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'RefTemprature');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var26 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [RefTemprature] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var27 sysname;
    SELECT @var27 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PrimaryTwo');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var27 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PrimaryTwo] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var28 sysname;
    SELECT @var28 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PrimaryThree');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var28 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PrimaryThree] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var29 sysname;
    SELECT @var29 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PrimaryOne');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var29 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PrimaryOne] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var30 sysname;
    SELECT @var30 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PrimaryFour');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var30 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PrimaryFour] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var31 sysname;
    SELECT @var31 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PTRatioLoadLoss');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var31 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PTRatioLoadLoss] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var32 sysname;
    SELECT @var32 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PTRatioIOVT');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var32 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PTRatioIOVT] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var33 sysname;
    SELECT @var33 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PTRatio');
    IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var33 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PTRatio] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var34 sysname;
    SELECT @var34 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'NoLoadLoass');
    IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var34 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [NoLoadLoass] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var35 sysname;
    SELECT @var35 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'NoLoadCurrent');
    IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var35 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [NoLoadCurrent] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var36 sysname;
    SELECT @var36 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'LV_Unit');
    IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var36 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [LV_Unit] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var37 sysname;
    SELECT @var37 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'LV_TestCurrent');
    IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var37 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [LV_TestCurrent] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var38 sysname;
    SELECT @var38 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'LV_1W');
    IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var38 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [LV_1W] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var39 sysname;
    SELECT @var39 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'LV_1V');
    IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var39 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [LV_1V] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var40 sysname;
    SELECT @var40 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'LV_1U');
    IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var40 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [LV_1U] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var41 sysname;
    SELECT @var41 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'InsulationTime');
    IF @var41 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var41 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [InsulationTime] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var42 sysname;
    SELECT @var42 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'HV_Unit');
    IF @var42 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var42 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [HV_Unit] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var43 sysname;
    SELECT @var43 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'HV_TestCurrent');
    IF @var43 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var43 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [HV_TestCurrent] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var44 sysname;
    SELECT @var44 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'HV_AcceptanceLimit');
    IF @var44 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var44 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [HV_AcceptanceLimit] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var45 sysname;
    SELECT @var45 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'HV_1W');
    IF @var45 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var45 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [HV_1W] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var46 sysname;
    SELECT @var46 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'HV_1V');
    IF @var46 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var46 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [HV_1V] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var47 sysname;
    SELECT @var47 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'HV_1U');
    IF @var47 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var47 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [HV_1U] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var48 sysname;
    SELECT @var48 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Cooling');
    IF @var48 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var48 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Cooling] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var49 sysname;
    SELECT @var49 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Conditions');
    IF @var49 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var49 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Conditions] int NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var50 sysname;
    SELECT @var50 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'CTRatioLoadLoss');
    IF @var50 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var50 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [CTRatioLoadLoss] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var51 sysname;
    SELECT @var51 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'CTRatioIOVT');
    IF @var51 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var51 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [CTRatioIOVT] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var52 sysname;
    SELECT @var52 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'CTRatio');
    IF @var52 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var52 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [CTRatio] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var53 sysname;
    SELECT @var53 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'AcceptanceTolerence');
    IF @var53 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var53 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [AcceptanceTolerence] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    DECLARE @var54 sysname;
    SELECT @var54 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'AcceptanceCriteriavoltageRatio');
    IF @var54 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var54 + '];');
    ALTER TABLE [TransformerTests] ALTER COLUMN [AcceptanceCriteriavoltageRatio] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [DesignDataEntities] (
        [DesignId] int NOT NULL IDENTITY,
        [TemplateName] nvarchar(max) NULL,
        [CreatedDate] date NOT NULL,
        [Type] int NOT NULL,
        [ReferenceStandard] int NOT NULL,
        [Rating] int NOT NULL,
        [StarRating] nvarchar(max) NULL,
        [Frequency] decimal(18,2) NOT NULL,
        [Phase] int NOT NULL,
        [Winding] int NULL,
        [Vector] int NOT NULL,
        [Cooling] int NOT NULL,
        [WindingPrimary] int NOT NULL,
        [WindingSecondary] int NOT NULL,
        [PrimaryOne] nvarchar(max) NULL,
        [PrimaryTwo] nvarchar(max) NULL,
        [PrimaryThree] nvarchar(max) NULL,
        [PrimaryFour] nvarchar(max) NULL,
        [SecondaryOne] nvarchar(max) NULL,
        [SecondaryTwo] nvarchar(max) NULL,
        [SecondaryFour] nvarchar(max) NULL,
        [SecondaryThree] nvarchar(max) NULL,
        [Root] int NULL,
        [WindingMaterial] int NULL,
        [KVA] decimal(18,2) NOT NULL,
        [PrimaryVoltage] decimal(18,2) NOT NULL,
        [PrimaryCurrent] decimal(18,2) NOT NULL,
        [SecondaryKVA] decimal(18,2) NOT NULL,
        [SecondaryVoltage] decimal(18,2) NOT NULL,
        [SecondaryCurrent] decimal(18,2) NOT NULL,
        [TempRise] nvarchar(max) NOT NULL,
        [RefTemprature] int NULL,
        [TemperatureWinding] nvarchar(max) NOT NULL,
        [OilQuantity] nvarchar(max) NOT NULL,
        [TapChanger] int NULL,
        [TapProvided] int NULL,
        [WindingVariation] int NULL,
        [Voltage] nvarchar(max) NOT NULL,
        [VoltageTo] nvarchar(max) NULL,
        [VoltageIn] nvarchar(max) NOT NULL,
        [VoltageSteps] nvarchar(max) NOT NULL,
        [HV_Unit] int NULL,
        [LV_Unit] int NULL,
        [HV_1U] nvarchar(max) NULL,
        [HV_1V] nvarchar(max) NULL,
        [HV_1W] nvarchar(max) NULL,
        [LV_1U] nvarchar(max) NULL,
        [LV_1V] nvarchar(max) NULL,
        [LV_1W] nvarchar(max) NULL,
        [HV_TestCurrent] int NOT NULL,
        [LV_TestCurrent] int NOT NULL,
        [ResistanceType] nvarchar(max) NOT NULL,
        [AcceptanceCriteriavoltageRatio] nvarchar(max) NULL,
        [InsulationTime] int NULL,
        [HV_AcceptanceLimit] nvarchar(max) NULL,
        [AcceptanceTolerence] nvarchar(max) NULL,
        [NoLoadLoass] nvarchar(max) NULL,
        [NoLoadCurrent] nvarchar(max) NULL,
        [PTRatio] int NULL,
        [CTRatio] int NULL,
        [GuaranteedLoadLoss50] decimal(18,2) NULL,
        [GuaranteedLoadLoss100] decimal(18,2) NULL,
        [GuaranteedImpedence] decimal(18,2) NULL,
        [TolerenceImpedence] decimal(18,2) NULL,
        [PTRatioLoadLoss] int NULL,
        [CTRatioLoadLoss] int NULL,
        [TotalLossCheckBox100] bit NOT NULL,
        [TotalLossCheckBox75] bit NOT NULL,
        [FrqIOVT] decimal(18,2) NULL,
        [Time] decimal(18,2) NULL,
        [CTRatioIOVT] int NULL,
        [PTRatioIOVT] int NULL,
        [TimeVoltageTest] int NULL,
        [HV_IOVT] decimal(18,2) NULL,
        [LV_IOVT] decimal(18,2) NULL,
        [Notes] nvarchar(max) NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_DesignDataEntities] PRIMARY KEY ([DesignId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [HighVoltageTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [TestVoltage] decimal(18,2) NULL,
        [TestDuration] int NULL,
        [TestType] nvarchar(max) NULL,
        [Passed] bit NOT NULL,
        [Remarks] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_HighVoltageTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HighVoltageTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [InducedOverVoltageTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [Frequency] decimal(18,2) NULL,
        [Time] decimal(18,2) NULL,
        [CTRatio] int NULL,
        [PTRatio] int NULL,
        [TimeVoltageTest] int NULL,
        [HV_IOVT] decimal(18,2) NULL,
        [LV_IOVT] decimal(18,2) NULL,
        [AppliedVoltage] decimal(18,2) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_InducedOverVoltageTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InducedOverVoltageTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [InstrumentSettings] (
        [Id] int NOT NULL IDENTITY,
        [InstrumentName] nvarchar(max) NOT NULL,
        [InstrumentType] nvarchar(max) NOT NULL,
        [ConnectionString] nvarchar(max) NOT NULL,
        [ComPort] nvarchar(max) NOT NULL,
        [BaudRate] int NOT NULL,
        [DataBits] int NOT NULL,
        [Parity] nvarchar(max) NOT NULL,
        [StopBits] nvarchar(max) NOT NULL,
        [Timeout] int NOT NULL,
        [IsEnabled] bit NOT NULL,
        [CalibrationDate] nvarchar(max) NOT NULL,
        [CalibrationDueDate] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_InstrumentSettings] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [InsulationTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [InsulationTime] int NULL,
        [HV_AcceptanceLimit] nvarchar(max) NULL,
        [AcceptanceTolerance] nvarchar(max) NULL,
        [ResistanceValue] decimal(18,2) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_InsulationTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InsulationTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [LoadLossTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [GuaranteedLoadLoss50] decimal(18,2) NULL,
        [GuaranteedLoadLoss100] decimal(18,2) NULL,
        [GuaranteedImpedance] decimal(18,2) NULL,
        [ToleranceImpedance] decimal(18,2) NULL,
        [PTRatio] int NULL,
        [CTRatio] int NULL,
        [TotalLossCheckBox100] bit NOT NULL,
        [TotalLossCheckBox75] bit NOT NULL,
        [MeasuredLoss] decimal(18,2) NULL,
        [MeasuredImpedance] decimal(18,2) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_LoadLossTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoadLossTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [Lots] (
        [Id] int NOT NULL IDENTITY,
        [MainID] int NOT NULL,
        [LotName] nvarchar(max) NOT NULL,
        [TotalTransformers] int NOT NULL,
        [CompletedTransformers] int NOT NULL,
        [UnderTestTransformers] int NOT NULL,
        [TestDate] date NOT NULL,
        [AutoGenerateSerial] bit NOT NULL,
        [SerialPrefix] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_Lots] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [NoLoadLossTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [NoLoadLoss] nvarchar(max) NULL,
        [NoLoadCurrent] nvarchar(max) NULL,
        [PTRatio] int NULL,
        [CTRatio] int NULL,
        [Voltage] decimal(18,2) NULL,
        [Current] decimal(18,2) NULL,
        [Power] decimal(18,2) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_NoLoadLossTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_NoLoadLossTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [ReportHeaders] (
        [Id] int NOT NULL IDENTITY,
        [CompanyName] nvarchar(max) NOT NULL,
        [CompanyAddress] nvarchar(max) NOT NULL,
        [CompanyPhone] nvarchar(max) NOT NULL,
        [CompanyEmail] nvarchar(max) NOT NULL,
        [ReportTitle] nvarchar(max) NOT NULL,
        [ReportSubtitle] nvarchar(max) NOT NULL,
        [ShowLogo] bit NOT NULL,
        [LogoPath] nvarchar(max) NOT NULL,
        [ShowDate] bit NOT NULL,
        [ShowPageNumber] bit NOT NULL,
        [FooterText] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_ReportHeaders] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [TemperatureRiseTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [TestKey] nvarchar(50) NOT NULL,
        [TestDate] datetime2 NOT NULL,
        [SupplyWinding] nvarchar(50) NOT NULL,
        [ShortCircuitWinding] nvarchar(50) NOT NULL,
        [CoolingType] nvarchar(50) NOT NULL,
        [RatedCurrent] decimal(18,4) NOT NULL,
        [TapPosition] nvarchar(20) NOT NULL,
        [TopOilRiseLimit] decimal(18,4) NOT NULL,
        [WindingRiseLimit] decimal(18,4) NOT NULL,
        [HotSpotRiseLimit] decimal(18,4) NOT NULL,
        [NoLoadLoss] decimal(18,4) NOT NULL,
        [LoadLoss] decimal(18,4) NOT NULL,
        [TotalLoss] decimal(18,4) NOT NULL,
        [PTRatio] nvarchar(50) NOT NULL,
        [CTRatio] nvarchar(50) NOT NULL,
        [Frequency] decimal(18,2) NOT NULL,
        [HotSpotFactor] decimal(18,2) NOT NULL,
        [WiringType] nvarchar(10) NOT NULL,
        [TestInterval] int NOT NULL,
        [CoolerCount] int NOT NULL,
        [HasT4Sensor] bit NOT NULL,
        [UsePowerAnalyzer] bit NOT NULL,
        [Use2WattMeter] bit NOT NULL,
        [HasWaterCooling] bit NOT NULL,
        [HasNoCooler] bit NOT NULL,
        [TestPassed] bit NOT NULL,
        [AcceptanceCheck] bit NOT NULL,
        [AcceptanceCriteria] nvarchar(500) NOT NULL,
        [ReferenceStandard] nvarchar(100) NOT NULL,
        [Unit] nvarchar(20) NOT NULL,
        [EditPageNumbers] bit NOT NULL,
        [StartPageNumber] int NOT NULL,
        [TotalPageNumbers] nvarchar(20) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        [CreatedBy] nvarchar(100) NOT NULL,
        [ModifiedBy] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_TemperatureRiseTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureRiseTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [TrippingSettings] (
        [Id] int NOT NULL IDENTITY,
        [TestType] nvarchar(max) NOT NULL,
        [MinValue] decimal(18,2) NOT NULL,
        [MaxValue] decimal(18,2) NOT NULL,
        [Unit] nvarchar(max) NOT NULL,
        [IsEnabled] bit NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_TrippingSettings] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [VoltageRatioTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [AcceptanceCriteria] nvarchar(max) NULL,
        [HVVoltage] decimal(18,2) NULL,
        [LVVoltage] decimal(18,2) NULL,
        [Ratio] decimal(18,2) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_VoltageRatioTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VoltageRatioTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [WindingResistanceTests] (
        [Id] int NOT NULL IDENTITY,
        [TransformerTestId] int NOT NULL,
        [HV_Unit] int NULL,
        [LV_Unit] int NULL,
        [HV_1U] nvarchar(max) NULL,
        [HV_1V] nvarchar(max) NULL,
        [HV_1W] nvarchar(max) NULL,
        [LV_1U] nvarchar(max) NULL,
        [LV_1V] nvarchar(max) NULL,
        [LV_1W] nvarchar(max) NULL,
        [HV_TestCurrent] int NOT NULL,
        [LV_TestCurrent] int NOT NULL,
        [ResistanceType] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_WindingResistanceTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WindingResistanceTests_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [LotTransformers] (
        [Id] int NOT NULL IDENTITY,
        [LotId] int NOT NULL,
        [SerialNumber] nvarchar(max) NOT NULL,
        [LotNumber] nvarchar(max) NOT NULL,
        [TransformerTestId] int NULL,
        [IsCompleted] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_LotTransformers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LotTransformers_Lots_LotId] FOREIGN KEY ([LotId]) REFERENCES [Lots] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_LotTransformers_TransformerTests_TransformerTestId] FOREIGN KEY ([TransformerTestId]) REFERENCES [TransformerTests] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [ResistanceMeasurements] (
        [Id] int NOT NULL IDENTITY,
        [TemperatureRiseTestId] int NOT NULL,
        [MeasurementType] nvarchar(50) NOT NULL,
        [R0Value] decimal(18,6) NOT NULL,
        [ResistanceInterval] nvarchar(50) NOT NULL,
        [Phase] nvarchar(20) NOT NULL,
        [Winding] nvarchar(50) NOT NULL,
        [ResistanceValue] decimal(18,6) NOT NULL,
        [CoolResistance1] decimal(18,6) NULL,
        [CoolResistance2] decimal(18,6) NULL,
        [CoolResistance3] decimal(18,6) NULL,
        [TapNumber] nvarchar(20) NOT NULL,
        [Unit] nvarchar(20) NOT NULL,
        [CoolResEnabled] bit NOT NULL,
        [Channel1] nvarchar(50) NOT NULL,
        [Channel2] nvarchar(50) NOT NULL,
        [LV1Selected] bit NOT NULL,
        [LV2Selected] bit NOT NULL,
        [ChannelEnabled] bit NOT NULL,
        [StartTime] nvarchar(20) NOT NULL,
        [EditPageNumbers] bit NOT NULL,
        [StartPageNumber] int NOT NULL,
        [TotalPageNumbers] nvarchar(20) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_ResistanceMeasurements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ResistanceMeasurements_TemperatureRiseTests_TemperatureRiseTestId] FOREIGN KEY ([TemperatureRiseTestId]) REFERENCES [TemperatureRiseTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [TemperatureDeterminations] (
        [Id] int NOT NULL IDENTITY,
        [TemperatureRiseTestId] int NOT NULL,
        [Temperature1Header] decimal(18,2) NOT NULL,
        [Temperature2Header] decimal(18,2) NOT NULL,
        [HeaderChange] nvarchar(200) NOT NULL,
        [EditPageNumbers] bit NOT NULL,
        [StartPageNumber] int NOT NULL,
        [TotalPageNumbers] nvarchar(20) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_TemperatureDeterminations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureDeterminations_TemperatureRiseTests_TemperatureRiseTestId] FOREIGN KEY ([TemperatureRiseTestId]) REFERENCES [TemperatureRiseTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [TemperatureRiseTestReadings] (
        [Id] int NOT NULL IDENTITY,
        [TemperatureRiseTestId] int NOT NULL,
        [ReadingTime] nvarchar(20) NOT NULL,
        [ReadingType] nvarchar(10) NOT NULL,
        [PowerKW] decimal(18,4) NOT NULL,
        [AverageVoltage] decimal(18,4) NOT NULL,
        [AverageCurrent] decimal(18,4) NOT NULL,
        [Temperature1] decimal(18,4) NOT NULL,
        [Temperature2] decimal(18,4) NOT NULL,
        [Temperature3] decimal(18,4) NOT NULL,
        [Temperature4] decimal(18,4) NULL,
        [AverageTemperature] decimal(18,4) NOT NULL,
        [TopOilTemperature] decimal(18,4) NOT NULL,
        [TopOilTemperature2] decimal(18,4) NULL,
        [TopOilTemperature3] decimal(18,4) NULL,
        [AverageTopOilTemperature] decimal(18,4) NULL,
        [TopOilRise] decimal(18,4) NOT NULL,
        [CoolerInletTemp1] decimal(18,4) NULL,
        [CoolerOutletTemp1] decimal(18,4) NULL,
        [CoolerInletTemp2] decimal(18,4) NULL,
        [CoolerOutletTemp2] decimal(18,4) NULL,
        [CoolerInletTemp3] decimal(18,4) NULL,
        [CoolerOutletTemp3] decimal(18,4) NULL,
        [WaterInletTemp1] decimal(18,4) NULL,
        [WaterOutletTemp1] decimal(18,4) NULL,
        [WaterInletTemp2] decimal(18,4) NULL,
        [WaterOutletTemp2] decimal(18,4) NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_TemperatureRiseTestReadings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureRiseTestReadings_TemperatureRiseTests_TemperatureRiseTestId] FOREIGN KEY ([TemperatureRiseTestId]) REFERENCES [TemperatureRiseTests] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [ResistanceMeasurementReadings] (
        [Id] int NOT NULL IDENTITY,
        [ResistanceMeasurementId] int NOT NULL,
        [ReadingTime] nvarchar(20) NOT NULL,
        [ResistanceValue] decimal(18,6) NOT NULL,
        [Temperature] decimal(18,2) NOT NULL,
        [Remarks] nvarchar(50) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_ResistanceMeasurementReadings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ResistanceMeasurementReadings_ResistanceMeasurements_ResistanceMeasurementId] FOREIGN KEY ([ResistanceMeasurementId]) REFERENCES [ResistanceMeasurements] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE TABLE [TemperatureDeterminationReadings] (
        [Id] int NOT NULL IDENTITY,
        [TemperatureDeterminationId] int NOT NULL,
        [Winding] nvarchar(50) NOT NULL,
        [ColdResistance] decimal(18,6) NOT NULL,
        [ColdTemperature] decimal(18,2) NOT NULL,
        [HotResistance] decimal(18,6) NOT NULL,
        [AmbientTemperature] decimal(18,2) NOT NULL,
        [MeanTemperatureRise] decimal(18,2) NOT NULL,
        [CorrectedTemperatureRise] decimal(18,2) NOT NULL,
        [LimitValue] decimal(18,2) NULL,
        [Result] nvarchar(50) NOT NULL,
        [Remarks] nvarchar(200) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_TemperatureDeterminationReadings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureDeterminationReadings_TemperatureDeterminations_TemperatureDeterminationId] FOREIGN KEY ([TemperatureDeterminationId]) REFERENCES [TemperatureDeterminations] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_HighVoltageTests_TransformerTestId] ON [HighVoltageTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_InducedOverVoltageTests_TransformerTestId] ON [InducedOverVoltageTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_InsulationTests_TransformerTestId] ON [InsulationTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_LoadLossTests_TransformerTestId] ON [LoadLossTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_LotTransformers_LotId] ON [LotTransformers] ([LotId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_LotTransformers_TransformerTestId] ON [LotTransformers] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_NoLoadLossTests_TransformerTestId] ON [NoLoadLossTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_ResistanceMeasurementReadings_ResistanceMeasurementId] ON [ResistanceMeasurementReadings] ([ResistanceMeasurementId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_ResistanceMeasurements_TemperatureRiseTestId] ON [ResistanceMeasurements] ([TemperatureRiseTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_TemperatureDeterminationReadings_TemperatureDeterminationId] ON [TemperatureDeterminationReadings] ([TemperatureDeterminationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_TemperatureDeterminations_TemperatureRiseTestId] ON [TemperatureDeterminations] ([TemperatureRiseTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_TemperatureRiseTestReadings_TemperatureRiseTestId] ON [TemperatureRiseTestReadings] ([TemperatureRiseTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_TemperatureRiseTests_TransformerTestId] ON [TemperatureRiseTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_VoltageRatioTests_TransformerTestId] ON [VoltageRatioTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    CREATE INDEX [IX_WindingResistanceTests_TransformerTestId] ON [WindingResistanceTests] ([TransformerTestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042112_SyncWithDatabase'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260224042112_SyncWithDatabase', N'9.0.10');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260224042237_LotAdded'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260224042237_LotAdded', N'9.0.10');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313061459_NewDBChanges'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [HVtoLV] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313061459_NewDBChanges'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [HvtoE] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313061459_NewDBChanges'
)
BEGIN
    ALTER TABLE [TransformerTests] ADD [LVtoE] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313061459_NewDBChanges'
)
BEGIN
    ALTER TABLE [DesignDataEntities] ADD [HVtoLV] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313061459_NewDBChanges'
)
BEGIN
    ALTER TABLE [DesignDataEntities] ADD [HvtoE] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313061459_NewDBChanges'
)
BEGIN
    ALTER TABLE [DesignDataEntities] ADD [LVtoE] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313061459_NewDBChanges'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260313061459_NewDBChanges', N'9.0.10');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    EXEC sp_rename N'[torder_TAT].[note4]', N'Note4', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    EXEC sp_rename N'[torder_TAT].[note3]', N'Note3', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    EXEC sp_rename N'[torder_TAT].[note2]', N'Note2', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    EXEC sp_rename N'[torder_TAT].[note1]', N'Note1', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    DECLARE @var55 sysname;
    SELECT @var55 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[WindingResistanceTests]') AND [c].[name] = N'Tap');
    IF @var55 IS NOT NULL EXEC(N'ALTER TABLE [WindingResistanceTests] DROP CONSTRAINT [' + @var55 + '];');
    EXEC(N'UPDATE [WindingResistanceTests] SET [Tap] = N'''' WHERE [Tap] IS NULL');
    ALTER TABLE [WindingResistanceTests] ALTER COLUMN [Tap] nvarchar(max) NOT NULL;
    ALTER TABLE [WindingResistanceTests] ADD DEFAULT N'' FOR [Tap];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    DECLARE @var56 sysname;
    SELECT @var56 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'TimeVoltageTest');
    IF @var56 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var56 + '];');
    EXEC(N'UPDATE [TransformerTests] SET [TimeVoltageTest] = 0 WHERE [TimeVoltageTest] IS NULL');
    ALTER TABLE [TransformerTests] ALTER COLUMN [TimeVoltageTest] int NOT NULL;
    ALTER TABLE [TransformerTests] ADD DEFAULT 0 FOR [TimeVoltageTest];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    DECLARE @var57 sysname;
    SELECT @var57 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'Time');
    IF @var57 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var57 + '];');
    EXEC(N'UPDATE [TransformerTests] SET [Time] = 0.0 WHERE [Time] IS NULL');
    ALTER TABLE [TransformerTests] ALTER COLUMN [Time] decimal(18,2) NOT NULL;
    ALTER TABLE [TransformerTests] ADD DEFAULT 0.0 FOR [Time];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523071246_SyncModelChanges'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260523071246_SyncModelChanges', N'9.0.10');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523100000_FixInsulationTempColumnType'
)
BEGIN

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
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523100000_FixInsulationTempColumnType'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260523100000_FixInsulationTempColumnType', N'9.0.10');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523192419_AddTrtLotIdSerialNumber'
)
BEGIN
    DECLARE @var58 sysname;
    SELECT @var58 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'TapChanger');
    IF @var58 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var58 + '];');
    EXEC(N'UPDATE [TransformerTests] SET [TapChanger] = 0 WHERE [TapChanger] IS NULL');
    ALTER TABLE [TransformerTests] ALTER COLUMN [TapChanger] int NOT NULL;
    ALTER TABLE [TransformerTests] ADD DEFAULT 0 FOR [TapChanger];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523192419_AddTrtLotIdSerialNumber'
)
BEGIN
    DECLARE @var59 sysname;
    SELECT @var59 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'PTRatio');
    IF @var59 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var59 + '];');
    EXEC(N'UPDATE [TransformerTests] SET [PTRatio] = 0 WHERE [PTRatio] IS NULL');
    ALTER TABLE [TransformerTests] ALTER COLUMN [PTRatio] int NOT NULL;
    ALTER TABLE [TransformerTests] ADD DEFAULT 0 FOR [PTRatio];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523192419_AddTrtLotIdSerialNumber'
)
BEGIN
    DECLARE @var60 sysname;
    SELECT @var60 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransformerTests]') AND [c].[name] = N'CTRatio');
    IF @var60 IS NOT NULL EXEC(N'ALTER TABLE [TransformerTests] DROP CONSTRAINT [' + @var60 + '];');
    EXEC(N'UPDATE [TransformerTests] SET [CTRatio] = 0 WHERE [CTRatio] IS NULL');
    ALTER TABLE [TransformerTests] ALTER COLUMN [CTRatio] int NOT NULL;
    ALTER TABLE [TransformerTests] ADD DEFAULT 0 FOR [CTRatio];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523192419_AddTrtLotIdSerialNumber'
)
BEGIN
    ALTER TABLE [TemperatureRiseTests] ADD [LotId] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523192419_AddTrtLotIdSerialNumber'
)
BEGIN
    ALTER TABLE [TemperatureRiseTests] ADD [SerialNumber] nvarchar(50) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523192419_AddTrtLotIdSerialNumber'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260523192419_AddTrtLotIdSerialNumber', N'9.0.10');
END;

COMMIT;
GO


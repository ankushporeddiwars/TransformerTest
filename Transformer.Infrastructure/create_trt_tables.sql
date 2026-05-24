-- Run this script in SSMS against TransformerDB to create missing TRT tables.
-- Safe to run multiple times; uses IF NOT EXISTS guards.

-- Migration: add LotId + SerialNumber to existing TemperatureRiseTests table
IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemperatureRiseTests]') AND type = 'U')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[TemperatureRiseTests]') AND name = 'LotId')
        ALTER TABLE [dbo].[TemperatureRiseTests] ADD [LotId] int NOT NULL DEFAULT 0;
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[TemperatureRiseTests]') AND name = 'SerialNumber')
        ALTER TABLE [dbo].[TemperatureRiseTests] ADD [SerialNumber] nvarchar(50) NOT NULL DEFAULT '';
    PRINT 'Migrated TemperatureRiseTests: LotId + SerialNumber columns ensured';
END
GO

-- 1. TemperatureRiseTests
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemperatureRiseTests]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TemperatureRiseTests] (
        [Id]                   int             NOT NULL IDENTITY(1,1),
        [TransformerTestId]    int             NOT NULL,
        [LotId]                int             NOT NULL DEFAULT 0,
        [SerialNumber]         nvarchar(50)    NOT NULL DEFAULT '',
        [TestKey]              nvarchar(50)    NOT NULL,
        [TestDate]             datetime2       NOT NULL,
        [SupplyWinding]        nvarchar(50)    NOT NULL,
        [ShortCircuitWinding]  nvarchar(50)    NOT NULL,
        [CoolingType]          nvarchar(50)    NOT NULL,
        [RatedCurrent]         decimal(18,4)   NOT NULL DEFAULT 0,
        [TapPosition]          nvarchar(20)    NOT NULL DEFAULT '',
        [TopOilRiseLimit]      decimal(18,4)   NOT NULL DEFAULT 0,
        [WindingRiseLimit]     decimal(18,4)   NOT NULL DEFAULT 0,
        [HotSpotRiseLimit]     decimal(18,4)   NOT NULL DEFAULT 0,
        [NoLoadLoss]           decimal(18,4)   NOT NULL DEFAULT 0,
        [LoadLoss]             decimal(18,4)   NOT NULL DEFAULT 0,
        [TotalLoss]            decimal(18,4)   NOT NULL DEFAULT 0,
        [PTRatio]              nvarchar(50)    NOT NULL DEFAULT '',
        [CTRatio]              nvarchar(50)    NOT NULL DEFAULT '',
        [Frequency]            decimal(18,2)   NOT NULL DEFAULT 50,
        [HotSpotFactor]        decimal(18,2)   NOT NULL DEFAULT 1.3,
        [WiringType]           nvarchar(10)    NOT NULL DEFAULT '3P4W',
        [TestInterval]         int             NOT NULL DEFAULT 30,
        [CoolerCount]          int             NOT NULL DEFAULT 1,
        [HasT4Sensor]          bit             NOT NULL DEFAULT 0,
        [UsePowerAnalyzer]     bit             NOT NULL DEFAULT 0,
        [Use2WattMeter]        bit             NOT NULL DEFAULT 0,
        [HasWaterCooling]      bit             NOT NULL DEFAULT 0,
        [HasNoCooler]          bit             NOT NULL DEFAULT 0,
        [TestPassed]           bit             NOT NULL DEFAULT 0,
        [AcceptanceCheck]      bit             NOT NULL DEFAULT 0,
        [AcceptanceCriteria]   nvarchar(500)   NOT NULL DEFAULT '',
        [ReferenceStandard]    nvarchar(100)   NOT NULL DEFAULT '',
        [Unit]                 nvarchar(20)    NOT NULL DEFAULT 'Ohms',
        [EditPageNumbers]      bit             NOT NULL DEFAULT 0,
        [StartPageNumber]      int             NOT NULL DEFAULT 4,
        [TotalPageNumbers]     nvarchar(20)    NOT NULL DEFAULT '',
        [CreatedDate]          datetime2       NOT NULL DEFAULT GETDATE(),
        [ModifiedDate]         datetime2       NULL,
        [CreatedBy]            nvarchar(100)   NOT NULL DEFAULT '',
        [ModifiedBy]           nvarchar(100)   NOT NULL DEFAULT '',
        [FileName]             nvarchar(260)   NULL,
        [UploadedImage]        varbinary(max)  NULL,
        CONSTRAINT [PK_TemperatureRiseTests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureRiseTests_TransformerTests] FOREIGN KEY ([TransformerTestId])
            REFERENCES [dbo].[TransformerTests] ([Id])
    );
    PRINT 'Created table TemperatureRiseTests';
END
ELSE
    PRINT 'Table TemperatureRiseTests already exists';
GO

-- 2. TemperatureRiseTestReadings
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemperatureRiseTestReadings]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TemperatureRiseTestReadings] (
        [Id]                       int             NOT NULL IDENTITY(1,1),
        [TemperatureRiseTestId]    int             NOT NULL,
        [ReadingTime]              nvarchar(20)    NOT NULL,
        [ReadingType]              nvarchar(10)    NOT NULL DEFAULT 'C',
        [PowerKW]                  decimal(18,4)   NOT NULL DEFAULT 0,
        [AverageVoltage]           decimal(18,4)   NOT NULL DEFAULT 0,
        [AverageCurrent]           decimal(18,4)   NOT NULL DEFAULT 0,
        [Temperature1]             decimal(18,4)   NOT NULL DEFAULT 0,
        [Temperature2]             decimal(18,4)   NOT NULL DEFAULT 0,
        [Temperature3]             decimal(18,4)   NOT NULL DEFAULT 0,
        [Temperature4]             decimal(18,4)   NULL,
        [AverageTemperature]       decimal(18,4)   NOT NULL DEFAULT 0,
        [TopOilTemperature]        decimal(18,4)   NOT NULL DEFAULT 0,
        [TopOilTemperature2]       decimal(18,4)   NULL,
        [TopOilTemperature3]       decimal(18,4)   NULL,
        [AverageTopOilTemperature] decimal(18,4)   NULL,
        [TopOilRise]               decimal(18,4)   NOT NULL DEFAULT 0,
        [CoolerInletTemp1]         decimal(18,4)   NULL,
        [CoolerOutletTemp1]        decimal(18,4)   NULL,
        [CoolerInletTemp2]         decimal(18,4)   NULL,
        [CoolerOutletTemp2]        decimal(18,4)   NULL,
        [CoolerInletTemp3]         decimal(18,4)   NULL,
        [CoolerOutletTemp3]        decimal(18,4)   NULL,
        [WaterInletTemp1]          decimal(18,4)   NULL,
        [WaterOutletTemp1]         decimal(18,4)   NULL,
        [WaterInletTemp2]          decimal(18,4)   NULL,
        [WaterOutletTemp2]         decimal(18,4)   NULL,
        [CreatedDate]              datetime2       NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_TemperatureRiseTestReadings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureRiseTestReadings_TemperatureRiseTests] FOREIGN KEY ([TemperatureRiseTestId])
            REFERENCES [dbo].[TemperatureRiseTests] ([Id]) ON DELETE CASCADE
    );
    PRINT 'Created table TemperatureRiseTestReadings';
END
ELSE
    PRINT 'Table TemperatureRiseTestReadings already exists';
GO

-- 3. ResistanceMeasurements
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ResistanceMeasurements]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ResistanceMeasurements] (
        [Id]                    int             NOT NULL IDENTITY(1,1),
        [TemperatureRiseTestId] int             NOT NULL,
        [MeasurementType]       nvarchar(50)    NOT NULL DEFAULT '',
        [R0Value]               decimal(18,6)   NOT NULL DEFAULT 0,
        [ResistanceInterval]    nvarchar(50)    NOT NULL DEFAULT '',
        [Phase]                 nvarchar(20)    NOT NULL DEFAULT '',
        [Winding]               nvarchar(50)    NOT NULL DEFAULT '',
        [ResistanceValue]       decimal(18,6)   NOT NULL DEFAULT 0,
        [CoolResistance1]       decimal(18,6)   NULL,
        [CoolResistance2]       decimal(18,6)   NULL,
        [CoolResistance3]       decimal(18,6)   NULL,
        [TapNumber]             nvarchar(20)    NOT NULL DEFAULT '',
        [Unit]                  nvarchar(20)    NOT NULL DEFAULT 'Ohms',
        [CoolResEnabled]        bit             NOT NULL DEFAULT 0,
        [Channel1]              nvarchar(50)    NOT NULL DEFAULT '',
        [Channel2]              nvarchar(50)    NOT NULL DEFAULT '',
        [LV1Selected]           bit             NOT NULL DEFAULT 1,
        [LV2Selected]           bit             NOT NULL DEFAULT 0,
        [ChannelEnabled]        bit             NOT NULL DEFAULT 0,
        [StartTime]             nvarchar(20)    NOT NULL DEFAULT '',
        [EditPageNumbers]       bit             NOT NULL DEFAULT 0,
        [StartPageNumber]       int             NOT NULL DEFAULT 0,
        [TotalPageNumbers]      nvarchar(20)    NOT NULL DEFAULT '',
        [CreatedDate]           datetime2       NOT NULL DEFAULT GETDATE(),
        [ModifiedDate]          datetime2       NULL,
        CONSTRAINT [PK_ResistanceMeasurements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ResistanceMeasurements_TemperatureRiseTests] FOREIGN KEY ([TemperatureRiseTestId])
            REFERENCES [dbo].[TemperatureRiseTests] ([Id]) ON DELETE CASCADE
    );
    PRINT 'Created table ResistanceMeasurements';
END
ELSE
    PRINT 'Table ResistanceMeasurements already exists';
GO

-- 4. ResistanceMeasurementReadings
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ResistanceMeasurementReadings]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[ResistanceMeasurementReadings] (
        [Id]                      int             NOT NULL IDENTITY(1,1),
        [ResistanceMeasurementId] int             NOT NULL,
        [ReadingTime]             nvarchar(20)    NOT NULL,
        [ResistanceValue]         decimal(18,6)   NOT NULL DEFAULT 0,
        [Temperature]             decimal(18,2)   NOT NULL DEFAULT 0,
        [Remarks]                 nvarchar(50)    NOT NULL DEFAULT '',
        [CreatedDate]             datetime2       NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_ResistanceMeasurementReadings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ResistanceMeasurementReadings_ResistanceMeasurements] FOREIGN KEY ([ResistanceMeasurementId])
            REFERENCES [dbo].[ResistanceMeasurements] ([Id]) ON DELETE CASCADE
    );
    PRINT 'Created table ResistanceMeasurementReadings';
END
ELSE
    PRINT 'Table ResistanceMeasurementReadings already exists';
GO

-- 5. TemperatureDeterminations
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemperatureDeterminations]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TemperatureDeterminations] (
        [Id]                    int             NOT NULL IDENTITY(1,1),
        [TemperatureRiseTestId] int             NOT NULL,
        [Temperature1Header]    decimal(18,2)   NOT NULL DEFAULT 0,
        [Temperature2Header]    decimal(18,2)   NOT NULL DEFAULT 0,
        [HeaderChange]          nvarchar(200)   NOT NULL DEFAULT '',
        [EditPageNumbers]       bit             NOT NULL DEFAULT 0,
        [StartPageNumber]       int             NOT NULL DEFAULT 0,
        [TotalPageNumbers]      nvarchar(20)    NOT NULL DEFAULT '',
        [CreatedDate]           datetime2       NOT NULL DEFAULT GETDATE(),
        [ModifiedDate]          datetime2       NULL,
        CONSTRAINT [PK_TemperatureDeterminations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureDeterminations_TemperatureRiseTests] FOREIGN KEY ([TemperatureRiseTestId])
            REFERENCES [dbo].[TemperatureRiseTests] ([Id]) ON DELETE CASCADE
    );
    PRINT 'Created table TemperatureDeterminations';
END
ELSE
    PRINT 'Table TemperatureDeterminations already exists';
GO

-- 6. TemperatureDeterminationReadings
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemperatureDeterminationReadings]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[TemperatureDeterminationReadings] (
        [Id]                         int             NOT NULL IDENTITY(1,1),
        [TemperatureDeterminationId] int             NOT NULL,
        [Winding]                    nvarchar(50)    NOT NULL DEFAULT '',
        [ColdResistance]             decimal(18,6)   NOT NULL DEFAULT 0,
        [ColdTemperature]            decimal(18,2)   NOT NULL DEFAULT 0,
        [HotResistance]              decimal(18,6)   NOT NULL DEFAULT 0,
        [AmbientTemperature]         decimal(18,2)   NOT NULL DEFAULT 0,
        [MeanTemperatureRise]        decimal(18,2)   NOT NULL DEFAULT 0,
        [CorrectedTemperatureRise]   decimal(18,2)   NOT NULL DEFAULT 0,
        [LimitValue]                 decimal(18,2)   NULL,
        [Result]                     nvarchar(50)    NOT NULL DEFAULT '',
        [Remarks]                    nvarchar(200)   NOT NULL DEFAULT '',
        [CreatedDate]                datetime2       NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_TemperatureDeterminationReadings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TemperatureDeterminationReadings_TemperatureDeterminations] FOREIGN KEY ([TemperatureDeterminationId])
            REFERENCES [dbo].[TemperatureDeterminations] ([Id]) ON DELETE CASCADE
    );
    PRINT 'Created table TemperatureDeterminationReadings';
END
ELSE
    PRINT 'Table TemperatureDeterminationReadings already exists';
GO

-- 7. trt_cool_curve (legacy resistance extrapolation data — read by RDLS reports)
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trt_cool_curve]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[trt_cool_curve] (
        [Id]        int            NOT NULL IDENTITY(1,1),
        [trsrno]    nvarchar(50)   NULL,
        [supp]      nvarchar(50)   NULL,
        [short]     nvarchar(50)   NULL,
        [cool_type] nvarchar(200)  NULL,
        [mcurr]     nvarchar(50)   NULL,
        [tap_pos]   nvarchar(50)   NULL,
        [t_loss]    nvarchar(50)   NULL,
        [min1]      nvarchar(50)   NULL,
        [sec]       nvarchar(50)   NULL,
        [res]       nvarchar(200)  NULL,
        [ex_res]    nvarchar(200)  NULL,
        [rindex]    real           NULL,
        [coolc]     nvarchar(50)   NULL,
        [tnote]     nvarchar(250)  NULL,
        [testdate]  datetime2      NULL,
        [windres]   nvarchar(50)   NULL,
        [windtemp]  nvarchar(50)   NULL,
        [dry]       nvarchar(10)   NULL,
        [amb]       nvarchar(50)   NULL,
        [R0]        float          NULL,
        [volt]      float          NULL,
        [curr]      float          NULL,
        [phase]     nvarchar(50)   NULL,
        [ll_key]    nvarchar(100)  NULL,
        [cool_unit] nvarchar(20)   NULL,
        CONSTRAINT [PK_trt_cool_curve] PRIMARY KEY ([Id])
    );
    PRINT 'Created table trt_cool_curve';
END
ELSE
    PRINT 'Table trt_cool_curve already exists';
GO

-- 8. Trt_image (cooling-curve graph images — note capital T, matches legacy VB table name)
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Trt_image]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Trt_image] (
        [Id]        int             NOT NULL IDENTITY(1,1),
        [trsrno]    nvarchar(50)    NULL,
        [llkey]     nvarchar(200)   NULL,
        [image]     varbinary(max)  NULL,
        [coolc]     nvarchar(200)   NULL,
        [cool_type] nvarchar(200)   NULL,
        [phase]     nvarchar(150)   NULL,
        CONSTRAINT [PK_Trt_image] PRIMARY KEY ([Id])
    );
    PRINT 'Created table Trt_image';
END
ELSE
    PRINT 'Table Trt_image already exists';
GO

PRINT 'Done.';

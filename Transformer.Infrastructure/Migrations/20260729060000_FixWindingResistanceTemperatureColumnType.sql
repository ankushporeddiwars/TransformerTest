BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260729060000_FixWindingResistanceTemperatureColumnType'
)
BEGIN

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
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260729060000_FixWindingResistanceTemperatureColumnType'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260729060000_FixWindingResistanceTemperatureColumnType', N'9.0.10');
END;

COMMIT;
GO


using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Services
{
    public class DatabaseBackupService
    {
        private readonly string _connectionString;

        public DatabaseBackupService(AppDbContext context)
        {
            _connectionString = context.Database.GetConnectionString()
                                ?? throw new InvalidOperationException("Connection string not found.");
        }

        public async Task BackupAsync(string backupFilePath, IProgress<string> progress, CancellationToken ct = default)
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            string dbName = builder.InitialCatalog;

            progress.Report("Connecting to SQL Server...");
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            progress.Report($"Backing up '{dbName}' to file...");
            string sql = $@"
                BACKUP DATABASE [{dbName}]
                TO DISK = N'{EscapePath(backupFilePath)}'
                WITH NOFORMAT, NOINIT,
                     NAME = N'{dbName} - Full Backup',
                     SKIP, NOREWIND, NOUNLOAD, STATS = 10";

            using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 600 };
            await cmd.ExecuteNonQueryAsync(ct);
            progress.Report("Backup completed successfully.");
        }

        public async Task RestoreAsync(string backupFilePath, IProgress<string> progress, CancellationToken ct = default)
        {
            var src  = new SqlConnectionStringBuilder(_connectionString);
            string dbName = src.InitialCatalog;

            // Connect to master to perform restore (cannot restore the active database)
            src.InitialCatalog = "master";
            string masterCs = src.ConnectionString;

            progress.Report("Connecting to SQL Server (master)...");
            using var conn = new SqlConnection(masterCs);
            await conn.OpenAsync(ct);

            // Kill all existing connections to the target database
            progress.Report("Disconnecting active users...");
            string killSql = $@"
                DECLARE @kill NVARCHAR(MAX) = N'';
                SELECT @kill = @kill + N'KILL ' + CAST(session_id AS NVARCHAR(10)) + N'; '
                FROM   sys.dm_exec_sessions
                WHERE  database_id = DB_ID(N'{dbName}')
                  AND  session_id  <> @@SPID;
                IF LEN(@kill) > 0 EXEC sp_executesql @kill;";

            using (var killCmd = new SqlCommand(killSql, conn) { CommandTimeout = 60 })
                await killCmd.ExecuteNonQueryAsync(ct);

            // Set single-user mode and restore
            progress.Report($"Restoring '{dbName}' from backup file...");
            string restoreSql = $@"
                ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                RESTORE DATABASE [{dbName}]
                FROM DISK = N'{EscapePath(backupFilePath)}'
                WITH REPLACE, STATS = 10;
                ALTER DATABASE [{dbName}] SET MULTI_USER;";

            using var restoreCmd = new SqlCommand(restoreSql, conn) { CommandTimeout = 600 };
            await restoreCmd.ExecuteNonQueryAsync(ct);

            progress.Report("Restore completed successfully. Please restart the application.");
        }

        private static string EscapePath(string path) => path.Replace("'", "''");
    }
}

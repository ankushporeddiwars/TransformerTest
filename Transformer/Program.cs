using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Infrastructure.Data;
using Transformer.Infrastructure.Repositories;
using Transformer.Infrastructure.Services;

namespace Transformer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer("Server=190.100.100.4,1435;Database=TransformerDB;User Id=sa;Password=Bhopal@2026;TrustServerCertificate=True;MultipleActiveResultSets=True",
    sql => sql.CommandTimeout(120))
       .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));


            services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer("Server=190.100.100.4,1435;Database=TransformerDB;User Id=sa;Password=Bhopal@2026;TrustServerCertificate=True;MultipleActiveResultSets=True",
        sql => sql.CommandTimeout(120))
           .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

            services.AddSingleton<ILogger, FileLogger>();

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITransformerRepository, TransformerRepository>();
            services.AddScoped<IMasterDataRepository, MasterDataRepository>();
            services.AddScoped<IDesignRepository, TemplateRepository>();
            services.AddScoped<ILotRepository, LotRepository>();
            services.AddScoped<IWindingResistanceTestRepository, WindingResistanceTestRepository>();
            services.AddScoped<IVoltageRatioTestRepository, VoltageRatioTestRepository>();
            services.AddScoped<IInsulationTestRepository, InsulationTestRepository>();
            services.AddScoped<INoLoadLossTestRepository, NoLoadLossTestRepository>();
            services.AddScoped<ILoadLossTestRepository, LoadLossTestRepository>();
            services.AddScoped<IInducedOverVoltageTestRepository, InducedOverVoltageTestRepository>();
            services.AddScoped<IHighVoltageTestRepository, HighVoltageTestRepository>();
            services.AddScoped<ITemperatureRiseTestRepository, TemperatureRiseTestRepository>();
            services.AddScoped<IReportHeaderRepository, ReportHeaderRepository>();
            services.AddScoped<ITrippingSettingsRepository, TrippingSettingsRepository>();
            services.AddScoped<IInstrumentSettingsRepository, InstrumentSettingsRepository>();
            services.AddScoped<IReportServiceRepository, ReportServiceRepository>();
            services.AddScoped<IDTScannerRepository, DTScannerRepository>();
            services.AddScoped<ILLTestResultRepository, LLTestResultRepository>();
            services.AddScoped<INLLTestResultRepository, NLLTestResultRepository>();
            services.AddScoped<IIOVTTestResultRepository, IOVTTestResultRepository>();
            services.AddScoped<IHVTestResultRepository, HVTestResultRepository>();
            services.AddScoped<IFaultDataRepository, FaultDataRepository>();
            services.AddScoped<ITOrderTATRepository, TOrderTATRepository>();
            services.AddScoped<IOrderSampleDetailTATRepository, OrderSampleDetailTATRepository>();
            services.AddScoped<IOrderTestDetailTATRepository, OrderTestDetailTATRepository>();
            services.AddScoped<IAllTestUploadImageTATRepository, AllTestUploadImageTATRepository>();
            services.AddScoped<ITblChanelRepository, TblChanelRepository>();
            services.AddScoped<ITrtHeaderRepository, TrtHeaderRepository>();
            services.AddScoped<ITempTrtReportRepository, TempTrtReportRepository>();
            services.AddScoped<IExportTemplateRepository, ExportTemplateRepository>();
            services.AddScoped<Transformer.Infrastructure.Services.ExcelExportService>();
            // Services
            services.AddScoped<AuthService>();
            services.AddScoped<TransformerService>();
            services.AddScoped<MasterDataService>();
            services.AddScoped<DesignTemplate>();
            services.AddScoped<LotService>();
            services.AddScoped<TransformerTestService>();
            services.AddScoped<TestManager>();
            services.AddScoped<UserManagementService>();
            services.AddScoped<ReportHeaderService>();
            services.AddScoped<TrippingSettingsService>();
            services.AddScoped<InstrumentSettingsService>();
            services.AddScoped<ReportDataService>();
            services.AddScoped<ScannerService>();
            services.AddScoped<FaultDataService>();
            services.AddScoped<Transformer.Infrastructure.Services.DatabaseBackupService>();
            var provider = services.BuildServiceProvider();

            // Apply any pending EF Core migrations automatically on startup.
            // This ensures new tables (LLTestResult, NLLTestResult schema fix, etc.)
            // are created on every machine without a manual `dotnet ef database update`.
            using (var scope = provider.CreateScope())
            {
                try
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.Database.SetCommandTimeout(300);
                    db.Database.Migrate();
                    DbSeeder.SeedAsync(db).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Migration failed:\n{ex.Message}", "DB Migration Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login(
                provider.GetRequiredService<AuthService>(),
                provider.GetRequiredService<TransformerService>(),
                provider));
        }

        private static void OnThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            LogUnhandled(e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
                LogUnhandled(ex);
        }

        private static void LogUnhandled(Exception ex)
        {
            try
            {
                var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", $"Logs_{DateTime.Now:yyyyMMdd}.log");
                Directory.CreateDirectory(Path.GetDirectoryName(logPath));
                var entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [FATAL  ] [Unhandled] {ex.GetType().Name}: {ex.Message}{Environment.NewLine}  StackTrace: {ex.StackTrace}{Environment.NewLine}";
                File.AppendAllText(logPath, entry);
            }
            catch { }
        }
    }
}

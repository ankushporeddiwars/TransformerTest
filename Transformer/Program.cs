using Microsoft.EntityFrameworkCore;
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
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();

            // Register AppDbContext with a valid connection string
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=HP;Database=TransformerDB;User Id=sa;Password=Ankush1993;TrustServerCertificate=True;MultipleActiveResultSets=True"));

            // Existing services
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITransformerRepository, TransformerRepository>();
            services.AddScoped<IMasterDataRepository, MasterDataRepository>();
            services.AddScoped<IDesignRepository, TemplateRepository>();
            services.AddScoped<ILogger, FileLogger>();
      

            // Test repositories
            services.AddScoped<IWindingResistanceTestRepository, WindingResistanceTestRepository>();
            services.AddScoped<IVoltageRatioTestRepository, VoltageRatioTestRepository>();
            services.AddScoped<IInsulationTestRepository, InsulationTestRepository>();
            services.AddScoped<INoLoadLossTestRepository, NoLoadLossTestRepository>();
            services.AddScoped<ILoadLossTestRepository, LoadLossTestRepository>();
            services.AddScoped<IInducedOverVoltageTestRepository, InducedOverVoltageTestRepository>();
            services.AddScoped<IHighVoltageTestRepository, HighVoltageTestRepository>();
            services.AddScoped<ITransformerRepository, TransformerRepository>();
            services.AddScoped<IWindingResistanceTestRepository, WindingResistanceTestRepository>();
            services.AddScoped<IVoltageRatioTestRepository, VoltageRatioTestRepository>();
            services.AddScoped<IInsulationTestRepository, InsulationTestRepository>();
            services.AddScoped<INoLoadLossTestRepository, NoLoadLossTestRepository>();
            services.AddScoped<ILoadLossTestRepository, LoadLossTestRepository>();
            services.AddScoped<IInducedOverVoltageTestRepository, InducedOverVoltageTestRepository>();
            services.AddScoped<IHighVoltageTestRepository, HighVoltageTestRepository>();
            services.AddScoped<ITemperatureRiseTestRepository, TemperatureRiseTestRepository>();
            services.AddScoped<ILotRepository, LotRepository>();
            // Test services
            services.AddScoped<TransformerTestService>();
            services.AddScoped<TestManager>();
            services.AddScoped<TransformerTestService>();
            // System management repositories
            services.AddScoped<IReportHeaderRepository, ReportHeaderRepository>();
            services.AddScoped<ITrippingSettingsRepository, TrippingSettingsRepository>();
            services.AddScoped<IInstrumentSettingsRepository, InstrumentSettingsRepository>();

            // System management services
            services.AddScoped<UserManagementService>();
            services.AddScoped<ReportHeaderService>();
            services.AddScoped<TrippingSettingsService>();
            services.AddScoped<InstrumentSettingsService>();
            services.AddScoped<AuthService>();
            services.AddScoped<TransformerService>();
            services.AddScoped<MasterDataService>();
            services.AddScoped<DesignTemplate>();
            services.AddScoped<ILogger, FileLogger>();
            services.AddScoped<TransformerService>();
            services.AddScoped<MasterDataService>();
            services.AddScoped<TransformerTestService>();
            services.AddScoped<TestManager>();
            services.AddScoped<LotService>();
            // Forms
            //services.AddTransient<TransformerTestingForm>();


            var provider = services.BuildServiceProvider();
            Application.Run(new Login(
                provider.GetRequiredService<AuthService>(),
                provider.GetRequiredService<TransformerService>(),
                provider));

            //// To customize application configuration such as set high DPI settings or default font,
            //// see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            //Application.Run(new LogIn());
        }
    }
}
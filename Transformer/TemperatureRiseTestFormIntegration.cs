using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Infrastructure.Repositories;

namespace Transformer
{
    public static class TemperatureRiseTestFormIntegration
    {
        public static void RegisterTemperatureRiseTestServices(IServiceCollection services)
        {
            services.AddScoped<ITemperatureRiseTestRepository, TemperatureRiseTestRepository>();
        }

        public static void OpenTemperatureRiseTestForm(IServiceProvider serviceProvider, int transformerTestId)
        {
            try
            {
                var logger = serviceProvider.GetRequiredService<ILogger>();
                var transformerRepository = serviceProvider.GetRequiredService<ITransformerRepository>();
                var tempratureRiseTestRepository = serviceProvider.GetRequiredService<ITemperatureRiseTestRepository>();
                var lotRepository = serviceProvider.GetRequiredService<ILotRepository>();
                var masterDataService = serviceProvider.GetRequiredService<MasterDataService>();
                var instrumentSettingsService = serviceProvider.GetRequiredService<InstrumentSettingsService>();
                var chanelRepository = serviceProvider.GetRequiredService<ITblChanelRepository>();
                var trtHeaderRepository = serviceProvider.GetRequiredService<ITrtHeaderRepository>();
                var tempTrtReportRepository = serviceProvider.GetRequiredService<ITempTrtReportRepository>();
                var windingResistanceTestRepository = serviceProvider.GetRequiredService<IWindingResistanceTestRepository>();
                var noLoadLossTestRepository = serviceProvider.GetRequiredService<INoLoadLossTestRepository>();
                var loadLossTestRepository = serviceProvider.GetRequiredService<ILoadLossTestRepository>();
                var reportDataService = serviceProvider.GetRequiredService<Transformer.Applications.Services.ReportDataService>();

                using var form = new TemperatureRiseTestForm(tempratureRiseTestRepository, trtHeaderRepository, tempTrtReportRepository, transformerRepository, lotRepository, windingResistanceTestRepository, noLoadLossTestRepository, loadLossTestRepository, masterDataService, reportDataService, instrumentSettingsService, chanelRepository, logger);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                try
                {
                    var logger = serviceProvider.GetRequiredService<ILogger>();
                    logger.LogError("Error opening Temperature Rise Test form", ex);
                }
                catch { }
            }
        }

        public static void MenuTemperatureRiseTest_Click(object sender, EventArgs e, IServiceProvider serviceProvider)
        {
            OpenTemperatureRiseTestForm(serviceProvider, GetCurrentTransformerTestId());
        }

        private static int GetCurrentTransformerTestId() => 1;
    }

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTemperatureRiseTestServices(this IServiceCollection services)
        {
            services.AddScoped<ITemperatureRiseTestRepository, TemperatureRiseTestRepository>();
            services.AddScoped<ITrtHeaderRepository, TrtHeaderRepository>();
            return services;
        }
    }
}

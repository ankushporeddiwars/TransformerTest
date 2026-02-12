using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Infrastructure.Repositories;

namespace Transformer
{
    /// <summary>
    /// Example showing how to integrate the TemperatureRiseTestForm with the existing architecture
    /// </summary>
    public static class TemperatureRiseTestFormIntegration
    {
        /// <summary>
        /// Register Temperature Rise Test services with dependency injection
        /// This should be called during application startup in Program.cs
        /// </summary>
        public static void RegisterTemperatureRiseTestServices(IServiceCollection services)
        {
            // Register repository
            services.AddScoped<ITemperatureRiseTestRepository, TemperatureRiseTestRepository>();
            
            // The TransformerTestService is already registered and will be updated to include
            // the ITemperatureRiseTestRepository dependency
        }

        /// <summary>
        /// Example of how to open the Temperature Rise Test form from another form
        /// </summary>
        /// <param name="serviceProvider">The DI service provider</param>
        /// <param name="transformerTestId">The transformer test ID</param>
        public static void OpenTemperatureRiseTestForm(IServiceProvider serviceProvider, int transformerTestId)
        {
            try
            {
                // Resolve services from DI container
                var transformerRepository = serviceProvider.GetRequiredService<TransformerRepository>();
                var tempratureRiseTestRepository = serviceProvider.GetRequiredService<TemperatureRiseTestRepository>();
                var masterDataService = serviceProvider.GetRequiredService<MasterDataService>();
                // Create and show the form
                using var form = new TemperatureRiseTestForm(tempratureRiseTestRepository, transformerRepository, masterDataService);
                
                // Set any initial data if needed
                // form.TransformerTestId = transformerTestId;
                
                var result = form.ShowDialog();
                
                if (result == DialogResult.OK)
                {
                    MessageBox.Show("Temperature Rise Test completed successfully!", 
                                  "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Temperature Rise Test form: {ex.Message}", 
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Example of how to call this from a menu item or button click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public static void MenuTemperatureRiseTest_Click(object sender, EventArgs e, IServiceProvider serviceProvider)
        {
            // Assuming you have a way to get the current transformer test ID
            int currentTransformerTestId = GetCurrentTransformerTestId();
            
            OpenTemperatureRiseTestForm(serviceProvider, currentTransformerTestId);
        }

        private static int GetCurrentTransformerTestId()
        {
            // This would be implemented based on your application's state management
            // For example, from a selected item in a grid, or from a global state object
            return 1; // Placeholder
        }
    }

    /// <summary>
    /// Extension methods for easier integration
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Add all Temperature Rise Test related services
        /// </summary>
        public static IServiceCollection AddTemperatureRiseTestServices(this IServiceCollection services)
        {
            services.AddScoped<ITemperatureRiseTestRepository, TemperatureRiseTestRepository>();
            return services;
        }
    }
}
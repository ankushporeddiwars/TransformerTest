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
                options.UseSqlServer("Server=HP;Database=TransformerDB;User Id=sa;Password=Ankush1993;TrustServerCertificate=True"));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITransformerRepository, TransformerRepository>();
            services.AddScoped<IMasterDataRepository, MasterDataRepository>();
            services.AddScoped<IDesignRepository, TemplateRepository>();
            services.AddScoped<ILogger, FileLogger>();
            services.AddScoped<AuthService>();
            services.AddScoped<TransformerService>();
            services.AddScoped<MasterDataService>();
            services.AddScoped<DesignTemplate>();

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
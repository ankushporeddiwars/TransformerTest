using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Infrastructure.Data;
using Transformer.Infrastructure.Repositories;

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
                options.UseSqlServer("YOUR_CONNECTION_STRING_HERE"));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<AuthService>();

            var provider = services.BuildServiceProvider();
            Application.Run(new Login(provider.GetRequiredService<AuthService>()));

            //// To customize application configuration such as set high DPI settings or default font,
            //// see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            //Application.Run(new LogIn());
        }
    }
}
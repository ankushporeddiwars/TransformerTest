using Microsoft.Extensions.DependencyInjection;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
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

            //services.AddDbContext<AppDbContext>(options =>
            //    options.UseSqlServer("YOUR CONNECTION STRING"));

            //services.AddScoped<IUserRepository, UserRepository>();
            //services.AddScoped<AuthService>();

            var provider = services.BuildServiceProvider();
            Application.Run(new LogIn());  // Application.Run(new LogIn(provider.GetRequiredService<AuthService>()));

            //// To customize application configuration such as set high DPI settings or default font,
            //// see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            //Application.Run(new LogIn());
        }
    }
}
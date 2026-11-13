using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Transformer.Infrastructure.Data
{
    /// <summary>
    /// Design-time factory used only by EF Core CLI tooling (dotnet ef migrations add /
    /// dotnet ef database update). Not used at app runtime -- Program.cs builds AppDbContext
    /// through DI with its own connection string from Transformer/App.config instead.
    ///
    /// This factory used to hardcode its own connection string (a different server/DB/
    /// password than the runtime app uses). It now reads the same Transformer/App.config
    /// "ConnectionString" key the app uses, so migration tooling always targets whatever
    /// server the app itself is configured for and there's only one place to update.
    /// </summary>
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(GetConnectionString());

            return new AppDbContext(optionsBuilder.Options);
        }

        private static string GetConnectionString()
        {
            var configPath = FindAppConfig();
            if (configPath != null)
            {
                var value = XDocument.Load(configPath)
                    .Root?
                    .Element("appSettings")?
                    .Elements("add")
                    .FirstOrDefault(e => (string?)e.Attribute("key") == "ConnectionString")?
                    .Attribute("value")?.Value;

                if (!string.IsNullOrWhiteSpace(value))
                    return value;
            }

            throw new InvalidOperationException(
                "Could not read \"ConnectionString\" from Transformer/App.config. " +
                "Run dotnet ef from somewhere inside the Transformer solution tree so " +
                "Transformer/App.config can be located.");
        }

        /// <summary>
        /// Walks up from the current working directory to find the solution root
        /// (the folder containing Transformer.sln), then returns the path to
        /// Transformer/App.config beneath it. Works no matter which project folder
        /// "dotnet ef" is invoked from, and regardless of --startup-project.
        /// </summary>
        private static string? FindAppConfig()
        {
            var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (dir != null)
            {
                if (dir.GetFiles("*.sln").Length > 0)
                {
                    var candidate = Path.Combine(dir.FullName, "Transformer", "App.config");
                    return File.Exists(candidate) ? candidate : null;
                }
                dir = dir.Parent;
            }
            return null;
        }
    }
}

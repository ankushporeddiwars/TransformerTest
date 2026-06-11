using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Transformer.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("Server=NTL-PC138\\SQLEXPRESS;Database=TransformerDB;User Id=sa;Password=Bhopal@2026;TrustServerCertificate=True;MultipleActiveResultSets=True");
            
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}

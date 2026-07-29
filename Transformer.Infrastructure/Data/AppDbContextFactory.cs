using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Transformer.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("Server=190.100.100.2;Database=TransformerDB;User Id=sa;Password=Bhopal@2026;TrustServerCertificate=True;MultipleActiveResultSets=True");
            
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}

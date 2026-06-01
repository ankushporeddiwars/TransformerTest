using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Transformer.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("Server=HP;Database=TransformerDB_Bhopal;User Id=sa;Password=Ankush1993;TrustServerCertificate=True;MultipleActiveResultSets=True");
            
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}

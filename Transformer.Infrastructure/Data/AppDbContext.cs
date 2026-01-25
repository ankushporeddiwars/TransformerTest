using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TransformerTest> TransformerTests { get; set; }
        public DbSet<DesignDataEntity> DesignDataEntities { get; set; }
        public DbSet<MasterData> MasterData { get; set; }
    }
}

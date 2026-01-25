using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class WindingResistanceTestRepository : TestRepository<WindingResistanceTest>, IWindingResistanceTestRepository
    {
        public WindingResistanceTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<WindingResistanceTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync();
        }
    }

    public class VoltageRatioTestRepository : TestRepository<VoltageRatioTest>, IVoltageRatioTestRepository
    {
        public VoltageRatioTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<VoltageRatioTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync();
        }
    }

    public class InsulationTestRepository : TestRepository<InsulationTest>, IInsulationTestRepository
    {
        public InsulationTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<InsulationTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync();
        }
    }

    public class NoLoadLossTestRepository : TestRepository<NoLoadLossTest>, INoLoadLossTestRepository
    {
        public NoLoadLossTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<NoLoadLossTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync();
        }
    }

    public class LoadLossTestRepository : TestRepository<LoadLossTest>, ILoadLossTestRepository
    {
        public LoadLossTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<LoadLossTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync();
        }
    }

    public class InducedOverVoltageTestRepository : TestRepository<InducedOverVoltageTest>, IInducedOverVoltageTestRepository
    {
        public InducedOverVoltageTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<InducedOverVoltageTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync();
        }
    }

    public class HighVoltageTestRepository : TestRepository<HighVoltageTest>, IHighVoltageTestRepository
    {
        public HighVoltageTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<HighVoltageTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync();
        }
    }
}
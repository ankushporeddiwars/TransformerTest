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
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"WindingResistanceTest: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<WindingResistanceTest?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber); }
            catch (Exception ex) { _logger.LogError($"WindingResistanceTest: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<WindingResistanceTest?> GetByTapWithLotAsync(int mainId, int lotId, string tap)
        {
            try
            {
                return await _dbSet
                  .Join(_context.LotTransformers, w => w.LotId, lt => lt.LotId, (w, lt) => new { w, lt })
                  .Join(_context.Lots, x => x.lt.LotId, l => l.Id, (x, l) => new { x.w, x.lt, l })
                  .Where(x => x.w.TransformerTestId == mainId
                           && x.w.LotId == lotId
                           && x.l.MainID == mainId)
                  .Select(x => x.w)
                  .FirstOrDefaultAsync();
                //var validLotIds = _context.Lots
                //    .Where(l => l.MainID == mainId)
                //    .Select(l => l.Id);

                //return await _dbSet
                //    .Where(w => w.TransformerTestId == mainId
                //             && w.LotId == lotId
                //             //&& int.TryParse(tap, out var tapInt) && w.Tap == tapInt
                //             && validLotIds.Contains(w.LotId))
                //    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError($"WindingResistanceTest: GetByTapWithLotAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<WindingResistanceTest>> GetAllBySerialAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"WindingResistanceTest: GetAllBySerialAsync failed", ex); throw; }
        }

        public async Task<WindingResistanceTest?> GetByCompositeKeyWithTapAsync(int mainId, int lotId, string serialNumber, string tap)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber && x.Tap == tap); }
            catch (Exception ex) { _logger.LogError($"WindingResistanceTest: GetByCompositeKeyWithTapAsync failed", ex); throw; }
        }
    }

    public class VoltageRatioTestRepository : TestRepository<VoltageRatioTest>, IVoltageRatioTestRepository
    {
        public VoltageRatioTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<VoltageRatioTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"VoltageRatioTest: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<VoltageRatioTest?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber); }
            catch (Exception ex) { _logger.LogError($"VoltageRatioTest: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<VoltageRatioTest?> GetByCompositeKeyWithTapAsync(int mainId, int lotId, string serialNumber, string tapNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber && x.TapNumber == tapNumber); }
            catch (Exception ex) { _logger.LogError($"VoltageRatioTest: GetByCompositeKeyWithTapAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<VoltageRatioTest>> GetAllBySerialAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"VoltageRatioTest: GetAllBySerialAsync failed", ex); throw; }
        }
    }

    public class InsulationTestRepository : TestRepository<InsulationTest>, IInsulationTestRepository
    {
        public InsulationTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<InsulationTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"InsulationTest: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<InsulationTest?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber); }
            catch (Exception ex) { _logger.LogError($"InsulationTest: GetByCompositeKeyAsync failed", ex); throw; }
        }
    }

    public class NoLoadLossTestRepository : TestRepository<NoLoadLossTest>, INoLoadLossTestRepository
    {
        public NoLoadLossTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<NoLoadLossTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"NoLoadLossTest: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<IEnumerable<NoLoadLossTest>> GetByTransformerTestNLLAsync(int transformerTestId, int lotId, string serialNumber)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId && x.LotId == lotId && x.SerialNumber == serialNumber).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"NoLoadLossTest: GetByTransformerTestNLLAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<NoLoadLossTest?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber); }
            catch (Exception ex) { _logger.LogError($"NoLoadLossTest: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<NoLoadLossTest?> GetForTrtAsync(int mainId, int lotId, string serialNumber)
        {
            try
            {
                return await _dbSet
                    .Where(x => x.TransformerTestId == mainId
                             && x.LotId == lotId
                             && x.SerialNumber == serialNumber)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError($"NoLoadLossTest: GetForTrtAsync failed", ex); throw; }
        }
    }

    public class LoadLossTestRepository : TestRepository<LoadLossTest>, ILoadLossTestRepository
    {
        public LoadLossTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<LoadLossTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"LoadLossTest: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<LoadLossTest?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber); }
            catch (Exception ex) { _logger.LogError($"LoadLossTest: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<LoadLossTest?> GetByCompositeKeyWithPercentageAsync(int mainId, int lotId, string serialNumber, int percentage)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber && x.Percentage50_100 == percentage); }
            catch (Exception ex) { _logger.LogError($"LoadLossTest: GetByCompositeKeyWithPercentageAsync failed", ex); throw; }
        }

        public async Task<LoadLossTest?> GetByCompositeKeyWithTapAndPercentageAsync(int mainId, int lotId, string serialNumber, int? tap, int percentage)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber && x.Tap == tap && x.Percentage50_100 == percentage); }
            catch (Exception ex) { _logger.LogError($"LoadLossTest: GetByCompositeKeyWithTapAndPercentageAsync failed", ex); throw; }
        }

        public async Task<LoadLossTest?> GetAt100PercentAsync(int mainId, int lotId, string serialNumber)
        {
            try
            {
                // Percentage50_100 filter is applied client-side to avoid a boxed-cast exception
                // caused by a type mismatch between the entity (int) and the actual DB column type.
                var records = await _dbSet
                    .Where(x => x.TransformerTestId == mainId
                             && x.LotId == lotId
                             && x.SerialNumber == serialNumber)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();
                return records.FirstOrDefault(x => x.Percentage50_100 == 1);
            }
            catch (Exception ex) { _logger.LogError($"LoadLossTest: GetAt100PercentAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<LoadLossTest>> GetAllBySerialAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"LoadLossTest: GetAllBySerialAsync failed", ex); throw; }
        }
    }

    public class InducedOverVoltageTestRepository : TestRepository<InducedOverVoltageTest>, IInducedOverVoltageTestRepository
    {
        public InducedOverVoltageTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<InducedOverVoltageTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"InducedOverVoltageTest: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<InducedOverVoltageTest?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber); }
            catch (Exception ex) { _logger.LogError($"InducedOverVoltageTest: GetByCompositeKeyAsync failed", ex); throw; }
        }
    }

    public class HighVoltageTestRepository : TestRepository<HighVoltageTest>, IHighVoltageTestRepository
    {
        public HighVoltageTestRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<HighVoltageTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestId == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"HighVoltageTest: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<HighVoltageTest?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestId == mainId && x.LotId == lotId && x.SerialNumber == serialNumber); }
            catch (Exception ex) { _logger.LogError($"HighVoltageTest: GetByCompositeKeyAsync failed", ex); throw; }
        }
    }

    public class LLTestResultRepository : TestRepository<LLTestResult>, ILLTestResultRepository
    {
        public LLTestResultRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<LLTestResult>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.MainID == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"LLTestResult: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<LLTestResult?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.MainID == mainId && x.Lot == lotId.ToString() && x.Srno == serialNumber); }
            catch (Exception ex) { _logger.LogError($"LLTestResult: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<LLTestResult?> GetByCompositeKeyWithTapAsync(int? mainId, string srno, string lot, string tapNo, string testType)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.MainID == mainId && x.Srno == srno && x.Lot == lot && x.TapNo == tapNo && x.TestType == testType); }
            catch (Exception ex) { _logger.LogError($"LLTestResult: GetByCompositeKeyWithTapAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<LLTestResult>> GetByMainIdAsync(int mainId)
        {
            try { return await _dbSet.Where(x => x.MainID == mainId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"LLTestResult: GetByMainIdAsync failed for MainID {mainId}", ex); throw; }
        }
    }

    public class NLLTestResultRepository : TestRepository<NLLTestResult>, INLLTestResultRepository
    {
        public NLLTestResultRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<NLLTestResult>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.MainID == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"NLLTestResult: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<NLLTestResult?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.MainID == mainId && x.Lot == lotId.ToString() && x.Srno == serialNumber); }
            catch (Exception ex) { _logger.LogError($"NLLTestResult: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<NLLTestResult?> GetByCompositeKeyWithTapAsync(int? mainId, string srno, string lot, string tapNo, string testType)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.MainID == mainId && x.Srno == srno && x.Lot == lot && x.TapNo == tapNo && x.TestType == testType); }
            catch (Exception ex) { _logger.LogError($"NLLTestResult: GetByCompositeKeyWithTapAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<NLLTestResult>> GetByMainIdAsync(int mainId)
        {
            try { return await _dbSet.Where(x => x.MainID == mainId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"NLLTestResult: GetByMainIdAsync failed for MainID {mainId}", ex); throw; }
        }
    }

    public class IOVTTestResultRepository : TestRepository<IOVTTestResult>, IIOVTTestResultRepository
    {
        public IOVTTestResultRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<IOVTTestResult>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.MainID == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"IOVTTestResult: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<IOVTTestResult?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.MainID == mainId && x.Lot == lotId.ToString() && x.Srno == serialNumber); }
            catch (Exception ex) { _logger.LogError($"IOVTTestResult: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<IOVTTestResult>> GetByMainIdAsync(int mainId)
        {
            try { return await _dbSet.Where(x => x.MainID == mainId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"IOVTTestResult: GetByMainIdAsync failed for MainID {mainId}", ex); throw; }
        }
    }

    public class HVTestResultRepository : TestRepository<HVTestResult>, IHVTestResultRepository
    {
        public HVTestResultRepository(AppDbContext context, ILogger logger) : base(context, logger) { }

        public override async Task<IEnumerable<HVTestResult>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestID == transformerTestId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"HVTestResult: GetByTransformerTestIdAsync failed for ID {transformerTestId}", ex); throw; }
        }

        public override async Task<HVTestResult?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _dbSet.FirstOrDefaultAsync(x => x.TransformerTestID == mainId && x.Lot == lotId.ToString() && x.Srno == serialNumber); }
            catch (Exception ex) { _logger.LogError($"HVTestResult: GetByCompositeKeyAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<HVTestResult>> GetByMainIdAsync(int mainId)
        {
            try { return await _dbSet.Where(x => x.TransformerTestID == mainId).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"HVTestResult: GetByMainIdAsync failed for MainID {mainId}", ex); throw; }
        }

        public async Task DeleteByCompositeKeyAsync(int mainId, string srno, string lot, string tapNo, string testType)
        {
            try
            {
                var existing = await _dbSet
                    .Where(x => x.TransformerTestID == mainId && x.Srno == srno && x.Lot == lot
                             && x.TapNo == tapNo && x.TestType == testType)
                    .ToListAsync();
                if (existing.Any())
                {
                    _dbSet.RemoveRange(existing);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex) { _logger.LogError($"HVTestResult: DeleteByCompositeKeyAsync failed", ex); throw; }
        }
    }
}

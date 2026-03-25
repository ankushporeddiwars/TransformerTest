using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class LotRepository : ILotRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public LotRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Lot>> GetAllAsync()
        {
            try
            {
                return await _context.Lots.Include(l => l.LotTransformers).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("LotRepository: GetAllAsync failed", ex);
                throw;
            }
        }

        public async Task<Lot> GetByIdAsync(int id)
        {
            try
            {
                var lot = await _context.Lots.FindAsync(id);
                if (lot == null) throw new KeyNotFoundException($"Lot with ID {id} not found.");
                return lot;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: GetByIdAsync failed for ID={id}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<Lot>> GetByMainIdAsync(int mainId)
        {
            try
            {
                var lots = await _context.Lots.Where(l => l.MainID == mainId).ToListAsync();
                if (lots == null || !lots.Any())
                    throw new KeyNotFoundException($"No lots found for MainID {mainId}.");
                return lots;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: GetByMainIdAsync failed for MainID={mainId}", ex);
                throw;
            }
        }

        public async Task<Lot> AddAsync(Lot lot)
        {
            try
            {
                await _context.Lots.AddAsync(lot);
                await _context.SaveChangesAsync();
                return lot;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: AddAsync failed for LotName={lot.LotName}", ex);
                throw;
            }
        }

        public async Task UpdateAsync(Lot lot)
        {
            try
            {
                _context.Entry(lot).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: UpdateAsync failed for ID={lot.Id}", ex);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var lot = await _context.Lots.FindAsync(id);
                if (lot != null)
                {
                    _context.Lots.Remove(lot);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: DeleteAsync failed for ID={id}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<LotTransformer>> GetLotTransformersAsync(int lotId)
        {
            try
            {
                return await _context.LotTransformers.Where(lt => lt.LotId == lotId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: GetLotTransformersAsync failed for LotId={lotId}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<LotTransformerDto>> GetLotTransformersByMainIdAsync(int mainId)
        {
            try
            {
                var query = _context.LotTransformers
                    .Join(_context.Lots,
                        lt => lt.LotId, l => l.Id, (lt, l) => new { lt, l })
                    .Join(_context.TransformerTests,
                        x => x.l.MainID, t => t.Id,
                        (x, t) => new LotTransformerDto { Id = x.lt.Id, SerialNumber = x.lt.SerialNumber });

                if (mainId > 0)
                    query = _context.LotTransformers
                        .Join(_context.Lots.Where(l => l.MainID == mainId),
                            lt => lt.LotId, l => l.Id, (lt, l) => new { lt, l })
                        .Join(_context.TransformerTests,
                            x => x.l.MainID, t => t.Id,
                            (x, t) => new LotTransformerDto { Id = x.lt.Id, SerialNumber = x.lt.SerialNumber });

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: GetLotTransformersByMainIdAsync failed for MainID={mainId}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<AllTestDataDto>> GetAllTestDataAsync()
        {
            try
            {
                return await _context.VWAlltestdata1.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("LotRepository: GetAllTestDataAsync failed", ex);
                throw;
            }
        }

        public async Task SetTestCompletedAsync(string serialNumber, string lotNumber)
        {
            try
            {
                var lotTransformer = await _context.LotTransformers
                    .FirstOrDefaultAsync(lt => lt.SerialNumber == serialNumber && lt.LotNumber == lotNumber);
                if (lotTransformer != null)
                {
                    lotTransformer.IsCompleted = true;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: SetTestCompletedAsync failed for SerialNumber={serialNumber}", ex);
                throw;
            }
        }

        public async Task<LotTransformer> AddLotTransformerAsync(LotTransformer lotTransformer)
        {
            try
            {
                await _context.LotTransformers.AddAsync(lotTransformer);
                await _context.SaveChangesAsync();
                return lotTransformer;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LotRepository: AddLotTransformerAsync failed for LotId={lotTransformer.LotId}", ex);
                throw;
            }
        }
    }
}

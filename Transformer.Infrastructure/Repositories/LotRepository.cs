using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
            return await _context.Lots.Include(l => l.LotTransformers).ToListAsync();
        }

        public async Task<Lot> GetByIdAsync(int id)
        {
            var lot = await _context.Lots.FindAsync(id);
            if (lot == null) throw new KeyNotFoundException($"Lot with ID {id} not found.");
            return lot;
        }
        public async Task<IEnumerable<Lot>> GetByMainIdAsync(int mainId)
        {
            // Filter the Lots table where the MainID matches the parameter
            var lots = await _context.Lots
                                     .Where(l => l.MainID == mainId)
                                     .ToListAsync();

            // Check if the list is empty
            if (lots == null || !lots.Any())
            {
                throw new KeyNotFoundException($"No lots found for MainID {mainId}.");
            }

            return lots;
        }
        public async Task<Lot> AddAsync(Lot lot)
        {
            await _context.Lots.AddAsync(lot);
            await _context.SaveChangesAsync();
            return lot;
        }

        public async Task UpdateAsync(Lot lot)
        {
            _context.Entry(lot).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var lot = await _context.Lots.FindAsync(id);
            if (lot != null)
            {
                _context.Lots.Remove(lot);
                await _context.SaveChangesAsync();
            }
        }

        // --- Relationship Methods (LotTransformer) ---

        public async Task<IEnumerable<LotTransformer>> GetLotTransformersAsync(int lotId)
        {
            return await _context.LotTransformers
                .Where(lt => lt.LotId == lotId)
                .ToListAsync();
        }

        public async Task<IEnumerable<LotTransformerDto>> GetLotTransformersByMainIdAsync(int mainId)
        {
            var query = _context.LotTransformers
                .Join(_context.Lots,
                    lt => lt.LotId,
                    l  => l.Id,
                    (lt, l) => new { lt, l })
                .Join(_context.TransformerTests,
                    x  => x.l.MainID,
                    t  => t.Id,
                    (x, t) => new LotTransformerDto
                    {
                        Id           = x.lt.Id,
                        SerialNumber = x.lt.SerialNumber
                    });

            if (mainId > 0)
                query = _context.LotTransformers
                    .Join(_context.Lots.Where(l => l.MainID == mainId),
                        lt => lt.LotId,
                        l  => l.Id,
                        (lt, l) => new { lt, l })
                    .Join(_context.TransformerTests,
                        x  => x.l.MainID,
                        t  => t.Id,
                        (x, t) => new LotTransformerDto
                        {
                            Id           = x.lt.Id,
                            SerialNumber = x.lt.SerialNumber
                        });

            return await query.ToListAsync();
        }

        public async Task<LotTransformer> AddLotTransformerAsync(LotTransformer lotTransformer)
        {
            await _context.LotTransformers.AddAsync(lotTransformer);
            await _context.SaveChangesAsync();
            return lotTransformer;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TransformerRepository : ITransformerRepository
    {
        private readonly AppDbContext _context;

        public TransformerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TransformerTest> GetByIdAsync(int id)
        {
            return await _context.TransformerTests.FindAsync(id);
        }

        public async Task<IEnumerable<TransformerTest>> GetAllAsync()
        {
            return await _context.TransformerTests.ToListAsync();
        }

        public async Task<TransformerTest> AddAsync(TransformerTest transformer)
        {
            await _context.TransformerTests.AddAsync(transformer);
            await _context.SaveChangesAsync();
            return transformer;
        }

        public async Task UpdateAsync(TransformerTest transformer)
        {
            transformer.ModifiedDate = System.DateTime.Now;
            _context.TransformerTests.Update(transformer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var transformer = await GetByIdAsync(id);
            if (transformer != null)
            {
                _context.TransformerTests.Remove(transformer);
                await _context.SaveChangesAsync();
            }
        }
    }
}

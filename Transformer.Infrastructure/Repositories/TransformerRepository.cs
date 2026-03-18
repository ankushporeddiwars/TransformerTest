using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TransformerRepository : ITransformerRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public TransformerRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TransformerTest> GetByIdAsync(int id)
        {
            _logger.LogInfo($"Getting transformer by ID: {id}");
            return await _context.TransformerTests.FindAsync(id);
        }

        public async Task<IEnumerable<TransformerTest>> GetAllAsync()
        {
            _logger.LogInfo("Getting all transformers");
            return await _context.TransformerTests.ToListAsync();
        }

        public async Task<TransformerTest> AddAsync(TransformerTest transformer)
        {
            _logger.LogInfo($"Adding new transformer: {transformer.TemplateName}");
            await _context.TransformerTests.AddAsync(transformer);
            await _context.SaveChangesAsync();
            return transformer;
        }

        public async Task UpdateAsync(TransformerTest transformer)
        {
            _logger.LogInfo($"Updating transformer: {transformer.TemplateName}");
            transformer.ModifiedDate = System.DateTime.Now;
            _context.TransformerTests.Update(transformer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting transformer with ID: {id}");
            var transformer = await GetByIdAsync(id);
            if (transformer != null)
            {
                _context.TransformerTests.Remove(transformer);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<VoltageVariationResult>> GetVoltageRatioBySerialNoAsync(int serialNo)
        {
            return await _context.Set<VoltageVariationResult>()
                .FromSqlInterpolated($"SELECT * FROM dbo.voltagevariation({serialNo}) WHERE tapno <> 0")
                .ToListAsync();
        }

    }
}

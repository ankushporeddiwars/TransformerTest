using Microsoft.EntityFrameworkCore;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class MasterDataRepository : IMasterDataRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public MasterDataRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MasterData>> GetByCategoryAsync(string category)
        {
            _logger.LogInfo($"Getting master data for category: {category}");
            return await _context.MasterData
                .Where(x => x.Category == category && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<MasterData>> GetByKeywordAsync(string keyword)
        {
            _logger.LogInfo($"Getting master data for keyword: {keyword}");
            return await _context.MasterData
                .Where(x => x.Keyword == keyword && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
        }

        public async Task<MasterData> AddAsync(MasterData masterData)
        {
            _logger.LogInfo($"Adding master data: {masterData.Category} - {masterData.Value}");
            await _context.MasterData.AddAsync(masterData);
            await _context.SaveChangesAsync();
            return masterData;
        }

        public async Task UpdateAsync(MasterData masterData)
        {
            _logger.LogInfo($"Updating master data: {masterData.Id}");
            _context.MasterData.Update(masterData);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting master data with ID: {id}");
            var masterData = await _context.MasterData.FindAsync(id);
            if (masterData != null)
            {
                _context.MasterData.Remove(masterData);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<string> GetByIdAsync(int id)
        {
            return await _context.MasterData
                .Where(x => x.Id == id).Select(x => x.Value).FirstOrDefaultAsync();
        }
    }
}
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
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
            try
            {
                return await _context.MasterData
                    .Where(x => x.Category == category && x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: GetByCategoryAsync failed for Category={category}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<MasterData>> GetByKeywordAsync(string keyword)
        {
            try
            {
                return await _context.MasterData
                    .Where(x => x.Keyword == keyword && x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: GetByKeywordAsync failed for Keyword={keyword}", ex);
                throw;
            }
        }

        public async Task<string> GetByIdAsync(int id)
        {
            try
            {
                return await _context.MasterData
                    .Where(x => x.Id == id)
                    .Select(x => x.Value)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: GetByIdAsync failed for ID={id}", ex);
                throw;
            }
        }

        public async Task<MasterData> AddAsync(MasterData masterData)
        {
            try
            {
                await _context.MasterData.AddAsync(masterData);
                await _context.SaveChangesAsync();
                return masterData;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: AddAsync failed for Category={masterData.Category}", ex);
                throw;
            }
        }

        public async Task UpdateAsync(MasterData masterData)
        {
            try
            {
                _context.MasterData.Update(masterData);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: UpdateAsync failed for ID={masterData.Id}", ex);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var masterData = await _context.MasterData.FindAsync(id);
                if (masterData != null)
                {
                    _context.MasterData.Remove(masterData);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: DeleteAsync failed for ID={id}", ex);
                throw;
            }
        }
        public async Task<VectorConnectionDto> GetVectorConnectionsAsync(string vectorName)
        {
            try
            {
                return await _context.Set<VectorConnectionDto>()
                    .FromSqlRaw($"SELECT conn1 AS Conn1, conn2 AS Conn2 FROM vwvector WHERE vectorname = '{vectorName}'")
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: GetVectorConnectionsAsync failed for VectorName={vectorName}", ex);
                throw;
            }
        }
    }
}

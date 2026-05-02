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
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger _logger;

        public MasterDataRepository(IDbContextFactory<AppDbContext> contextFactory, ILogger logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
        }

        public async Task<IEnumerable<MasterData>> GetByCategoryAsync(string category)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.MasterData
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
                using var context = _contextFactory.CreateDbContext();
                return await context.MasterData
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
                using var context = _contextFactory.CreateDbContext();
                return await context.MasterData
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
                using var context = _contextFactory.CreateDbContext();
                await context.MasterData.AddAsync(masterData);
                await context.SaveChangesAsync();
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
                using var context = _contextFactory.CreateDbContext();
                context.MasterData.Update(masterData);
                await context.SaveChangesAsync();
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
                using var context = _contextFactory.CreateDbContext();
                var masterData = await context.MasterData.FindAsync(id);
                if (masterData != null)
                {
                    context.MasterData.Remove(masterData);
                    await context.SaveChangesAsync();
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
                using var context = _contextFactory.CreateDbContext();
                return await context.Set<VectorConnectionDto>()
                    .FromSqlRaw($"SELECT conn1 AS Conn1, conn2 AS Conn2 FROM vwvector WHERE vectorname = '{vectorName}'")
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: GetVectorConnectionsAsync failed for VectorName={vectorName}", ex);
                throw;
            }
        }

        public async Task<double> GetMetalValByNameAsync(string winding)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var metal = await context.MetalMasters
                            .FirstOrDefaultAsync(m => m.MetalName == winding);
                return metal?.MetalVal ?? 234.5;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MasterDataRepository: GetMetalValByNameAsync failed for MetalId={winding}", ex);
                throw;
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TemplateRepository : IDesignRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger _logger;

        public TemplateRepository(IDbContextFactory<AppDbContext> contextFactory, ILogger logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
        }

        public async Task<DesignDataEntity> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug($"TemplateRepository: GetByIdAsync ID={id}");
                using var context = _contextFactory.CreateDbContext();
                return await context.DesignDataEntities.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TemplateRepository: GetByIdAsync failed for ID={id}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<DesignDataEntity>> GetAllAsync()
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.DesignDataEntities.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemplateRepository: GetAllAsync failed", ex);
                throw;
            }
        }

        public async Task<DesignDataEntity> AddAsync(DesignDataEntity designData)
        {
            try
            {
                _logger.LogInfo($"TemplateRepository: Adding DesignId={designData.DesignId}");
                using var context = _contextFactory.CreateDbContext();
                await context.DesignDataEntities.AddAsync(designData);
                await context.SaveChangesAsync();
                return designData;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TemplateRepository: AddAsync failed for DesignId={designData.DesignId}", ex);
                throw;
            }
        }

        public async Task UpdateAsync(DesignDataEntity designData)
        {
            try
            {
                _logger.LogInfo($"TemplateRepository: Updating DesignId={designData.DesignId}");
                using var context = _contextFactory.CreateDbContext();
                var tracked = await context.DesignDataEntities.FindAsync(designData.DesignId);
                if (tracked == null) return;
                designData.ModifiedDate = DateTime.Now;
                context.Entry(tracked).CurrentValues.SetValues(designData);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TemplateRepository: UpdateAsync failed for DesignId={designData.DesignId}", ex);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                _logger.LogInfo($"TemplateRepository: DeleteAsync ID={id}");
                using var context = _contextFactory.CreateDbContext();
                var designData = await context.DesignDataEntities.FindAsync(id);
                if (designData != null)
                {
                    context.DesignDataEntities.Remove(designData);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TemplateRepository: DeleteAsync failed for ID={id}", ex);
                throw;
            }
        }

        public async Task<string> GetTemplateNameBySerialNoAsync(string serialNo)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                return await (
                    from d in context.DesignDataEntities
                    join t in context.TransformerTests on d.DesignId equals t.TemplateID
                    join l in context.Lots on t.Id equals l.MainID
                    join lt in context.LotTransformers on l.Id equals lt.LotId
                    where lt.SerialNumber == serialNo
                    select d.TemplateName
                ).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TemplateRepository: GetTemplateNameBySerialNoAsync failed for SerialNo={serialNo}", ex);
                throw;
            }
        }
    }
}

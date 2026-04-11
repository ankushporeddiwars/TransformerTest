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
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public TemplateRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DesignDataEntity> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug($"TemplateRepository: GetByIdAsync ID={id}");
                return await _context.DesignDataEntities.FindAsync(id);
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
                return await _context.DesignDataEntities.ToListAsync();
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
                await _context.DesignDataEntities.AddAsync(designData);
                await _context.SaveChangesAsync();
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
                var tracked = await _context.DesignDataEntities.FindAsync(designData.DesignId);
                if (tracked == null) return;
                designData.ModifiedDate = DateTime.Now;
                _context.Entry(tracked).CurrentValues.SetValues(designData);
                await _context.SaveChangesAsync();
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
                var designData = await GetByIdAsync(id);
                if (designData != null)
                {
                    _context.DesignDataEntities.Remove(designData);
                    await _context.SaveChangesAsync();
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
                return await (
                    from d in _context.DesignDataEntities
                    join t in _context.TransformerTests on d.DesignId equals t.TemplateID
                    join l in _context.Lots on t.Id equals l.MainID
                    join lt in _context.LotTransformers on l.Id equals lt.LotId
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

using Microsoft.EntityFrameworkCore;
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
            _logger.LogInfo($"Getting Design Template by ID: {id}");
            return await _context.DesignDataEntities.FindAsync(id);
        }

        public async Task<IEnumerable<DesignDataEntity>> GetAllAsync()
        {
            _logger.LogInfo("Getting all Template");
            return await _context.DesignDataEntities.ToListAsync();
        }

        public async Task<DesignDataEntity> AddAsync(DesignDataEntity designData)
        {
            _logger.LogInfo($"Adding new Design Template: {designData.DesignId}");
            await _context.DesignDataEntities.AddAsync(designData);
            await _context.SaveChangesAsync();
            return designData;
        }

        public async Task UpdateAsync(DesignDataEntity designData)
        {
            _logger.LogInfo($"Updating Design Template: {designData.DesignId}");
            designData.ModifiedDate = System.DateTime.Now;
            _context.DesignDataEntities.Update(designData);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting Design Template with ID: {id}");
            var designData = await GetByIdAsync(id);
            if (designData != null)
            {
                _context.DesignDataEntities.Remove(designData);
                await _context.SaveChangesAsync();
            }
        }

        // SQL: select templatename from TemplateMaster a
        //      inner join bulkmain b on a.TemplateID = b.TemplateID
        //      inner join bulkmaindet c on b.MainID = c.MainID
        //      where c.SrNo = @serialNo
        public async Task<string> GetTemplateNameBySerialNoAsync(string serialNo)
        {
            return await (
                from d in _context.DesignDataEntities                          // TemplateMaster (a)
                join t in _context.TransformerTests on d.DesignId equals t.TemplateID  // bulkmain (b)
                join l in _context.Lots on t.Id equals l.MainID // bulkmain (b)
                join lt in _context.LotTransformers on l.Id equals lt.LotId // bulkmaindet (c)
                where lt.SerialNumber == serialNo
                select d.TemplateName
            ).FirstOrDefaultAsync();
        }
    }
}

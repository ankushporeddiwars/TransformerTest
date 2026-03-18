using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class DesignTemplate
    {
        private readonly IDesignRepository _designRepo;
        private readonly ILogger _logger;

        public DesignTemplate(IDesignRepository designRepo, ILogger logger)
        {
            _designRepo = designRepo;
            _logger = logger;
        }
        public async Task<DesignDataEntity> GetByIdAsync(int id)
        {
            _logger.LogInfo($"Service: Getting transformer by ID: {id}");
            return await _designRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Dropdown>> GetAllAsync()
        {
            _logger.LogInfo("Service: Getting all Template");
            var data =  await _designRepo.GetAllAsync();
            return AddSelectOne(
                    data.Select(x => new Dropdown
                    {
                      Id = x.DesignId,
                      Value = x.TemplateName
                     }).ToList(),
                  includeSelectOne: true
               );
        }

        public async Task<DesignDataEntity> CreateAsync(DesignDataEntity designData)
        {
            _logger.LogInfo($"Service: Creating transformer: {designData.DesignId}");
            return await _designRepo.AddAsync(designData);
        }

        public async Task UpdateAsync(DesignDataEntity transformer)
        {
            _logger.LogInfo($"Service: Updating transformer: {transformer.DesignId}");
            await _designRepo.UpdateAsync(transformer);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Service: Deleting transformer with ID: {id}");
            await _designRepo.DeleteAsync(id);
        }

        public async Task<string> GetTemplateNameBySerialNoAsync(string serialNo)
        {
            _logger.LogInfo($"Service: Getting template name for Serial No: {serialNo}");
            return await _designRepo.GetTemplateNameBySerialNoAsync(serialNo);
        }

        private List<Dropdown> AddSelectOne(
    List<Dropdown> list,
    bool includeSelectOne)
        {
            if (includeSelectOne)
            {
                list.Insert(0, new Dropdown
                {
                    Id = 0,
                    Value = "Select One"
                });
            }
            return list;
        }

    }
}

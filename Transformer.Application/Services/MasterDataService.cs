using Transformer.Applications.Interfaces;
using Transformer.Applications.DTOs;

namespace Transformer.Applications.Services
{
    public class MasterDataService
    {
        private readonly IMasterDataRepository _repository;
        private readonly ILogger _logger;

        public MasterDataService(IMasterDataRepository repository, ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Dropdown>> GetDropdownValuesAsync(string category)
        {
            _logger.LogInfo($"Service: Getting dropdown values for category: {category}");
            var data = await _repository.GetByCategoryAsync(category);
            return data.Select(x => new Dropdown
            {
                Id = x.Id,
                Value = x.Value
            }).ToList();
        }

        public async Task<IEnumerable<string>> GetDropdownValuesByKeywordAsync(string keyword)
        {
            _logger.LogInfo($"Service: Getting dropdown values for keyword: {keyword}");
            var data = await _repository.GetByKeywordAsync(keyword);
            return data.Select(x => x.Value);
        }

        public async Task<string> GetMasterValueById(int id)
        {
            _logger.LogInfo($"Service: Getting dropdown values for id: {id}");
            var data = await _repository.GetByIdAsync(id);
            return data ?? string.Empty; 
        }

        public async Task<Dictionary<int, string>> GetMasterValuesByIds(IEnumerable<int> ids)
        {
            _logger.LogInfo($"Service: Getting dropdown values for multiple ids");
            var result = new Dictionary<int, string>();
            foreach (var id in ids.Distinct())
            {
                var data = await _repository.GetByIdAsync(id);
                result[id] = data ?? string.Empty;
            }
            return result;
        }
    }
}
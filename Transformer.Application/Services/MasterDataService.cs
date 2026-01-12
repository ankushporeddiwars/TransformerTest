using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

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

        public async Task<IEnumerable<string>> GetDropdownValuesAsync(string category)
        {
            _logger.LogInfo($"Service: Getting dropdown values for category: {category}");
            var data = await _repository.GetByCategoryAsync(category);
            return data.Select(x => x.Value);
        }

        public async Task<IEnumerable<string>> GetDropdownValuesByKeywordAsync(string keyword)
        {
            _logger.LogInfo($"Service: Getting dropdown values for keyword: {keyword}");
            var data = await _repository.GetByKeywordAsync(keyword);
            return data.Select(x => x.Value);
        }
    }
}
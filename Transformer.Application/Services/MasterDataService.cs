using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;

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
            try
            {
                var data = await _repository.GetByCategoryAsync(category);
                return data.Select(x => new Dropdown { Id = x.Id, Value = x.Value }).ToList();
            }
            catch (Exception ex) { _logger.LogError($"MasterDataService: GetDropdownValuesAsync failed for Category={category}", ex); throw; }
        }

        public async Task<IEnumerable<string>> GetDropdownValuesByKeywordAsync(string keyword)
        {
            try
            {
                var data = await _repository.GetByKeywordAsync(keyword);
                return data.Select(x => x.Value);
            }
            catch (Exception ex) { _logger.LogError($"MasterDataService: GetDropdownValuesByKeywordAsync failed for Keyword={keyword}", ex); throw; }
        }

        public async Task<string> GetMasterValueById(int id)
        {
            try
            {
                var data = await _repository.GetByIdAsync(id);
                return data ?? string.Empty;
            }
            catch (Exception ex) { _logger.LogError($"MasterDataService: GetMasterValueById failed for ID={id}", ex); throw; }
        }

        public async Task<Dictionary<int, string>> GetMasterValuesByIds(IEnumerable<int> ids)
        {
            try
            {
                var result = new Dictionary<int, string>();
                foreach (var id in ids.Distinct())
                {
                    var data = await _repository.GetByIdAsync(id);
                    result[id] = data ?? string.Empty;
                }
                return result;
            }
            catch (Exception ex) { _logger.LogError("MasterDataService: GetMasterValuesByIds failed", ex); throw; }
        }

        public async Task<VectorConnectionDto> GetVectorConnectionsAsync(string vectorName)
        {
            try { return await _repository.GetVectorConnectionsAsync(vectorName); }
            catch (Exception ex) { _logger.LogError($"MasterDataService: GetVectorConnectionsAsync failed for VectorName={vectorName}", ex); throw; }
        }

        public async Task<double> GetMetalValAsync(string winding)
        {
            try { return await _repository.GetMetalValByNameAsync(winding); }
            catch (Exception ex) { _logger.LogError($"MasterDataService: GetMetalValAsync failed for MetalId={winding}", ex); throw; }
        }
    }
}

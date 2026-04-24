using Transformer.Applications.DTOs;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface IMasterDataRepository
    {
        Task<IEnumerable<MasterData>> GetByCategoryAsync(string category);
        Task<IEnumerable<MasterData>> GetByKeywordAsync(string keyword);
        Task<string> GetByIdAsync(int id);
        Task<MasterData> AddAsync(MasterData masterData);
        Task UpdateAsync(MasterData masterData);
        Task DeleteAsync(int id);
        Task<VectorConnectionDto> GetVectorConnectionsAsync(string vectorName);
        Task<double> GetMetalValByNameAsync(string winding);
    }
}
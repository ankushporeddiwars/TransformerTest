using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface ILotRepository
    {
        Task<Lot> GetByIdAsync(int lotId);
        Task<IEnumerable<Lot>> GetByMainIdAsync(int mainId);
        Task<IEnumerable<Lot>> GetAllAsync();
        Task<Lot> AddAsync(Lot lot);
        Task UpdateAsync(Lot lot);
        Task DeleteAsync(int id);
        Task<IEnumerable<LotTransformer>> GetLotTransformersAsync(int lotId);
        Task<LotTransformer> AddLotTransformerAsync(LotTransformer lotTransformer);
        Task<IEnumerable<LotTransformerDto>> GetLotTransformersByMainIdAsync(int mainId);
        Task<IEnumerable<AllTestDataDto>> GetAllTestDataAsync();
        Task SetTestCompletedAsync(string serialNumber, string lotNumber);
    }
}

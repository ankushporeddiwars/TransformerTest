using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface ITransformerRepository
    {
        Task<TransformerTest> GetByIdAsync(int id);
        Task<IEnumerable<TransformerTest>> GetAllAsync();
        Task<TransformerTest> AddAsync(TransformerTest transformer);
        Task UpdateAsync(TransformerTest transformer);
        Task DeleteAsync(int id);
        Task GetVoltageRatioBySerialNoAsync(int SerialNo);
    }
}

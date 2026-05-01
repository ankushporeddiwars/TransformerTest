using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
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
        Task<IEnumerable<VoltageVariationResult>> GetVoltageRatioBySerialNoAsync(string SerialNo);
        Task<IEnumerable<HeadersForVectorResult>> GetHeadersForVectorAsync(int bulkMainId);
        Task<RatedVoltageResult> GetRatedVoltageAsync(int bulkMainId, double tapNo, bool isThreePhase);
        Task<BulkMainDetailDto> GetBulkMainDetailAsync(int bulkMainId, string serialNo);
    }
}

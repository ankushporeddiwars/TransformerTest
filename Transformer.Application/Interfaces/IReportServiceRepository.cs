using Transformer.Applications.DTOs;

namespace Transformer.Applications.Interfaces
{
    public interface IReportServiceRepository
    {
        Task<IEnumerable<WindingResistanceReportDto>> GetWindingResistanceReportAsync(int mainId, string srNo);
    }
}
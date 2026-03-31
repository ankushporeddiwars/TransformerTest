using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;

namespace Transformer.Applications.Services
{
    public class ReportDataService
    {
        private readonly IReportServiceRepository _repository;
        private readonly ILogger _logger;

        public ReportDataService(ILogger logger, IReportServiceRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        public async Task<IEnumerable<WindingResistanceReportDto>> GetWindingResistanceReportAsync(int mainId, string srNo)
        {
            try
            {
                return await _repository.GetWindingResistanceReportAsync(mainId, srNo);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ReportDataService: GetWindingResistanceReportAsync failed for MainId={mainId}, SrNo={srNo}", ex);
                throw;
            }
        }
    }
}

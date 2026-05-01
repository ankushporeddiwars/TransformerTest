using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class TransformerService
    {
        private readonly ITransformerRepository _transformerRepo;
        private readonly ILogger _logger;

        public TransformerService(ITransformerRepository transformerRepo, ILogger logger)
        {
            _transformerRepo = transformerRepo;
            _logger = logger;
        }

        public async Task<TransformerTest> GetByIdAsync(int id)
        {
            try { return await _transformerRepo.GetByIdAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerService: GetByIdAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IEnumerable<TransformerTest>> GetAllAsync()
        {
            try { return await _transformerRepo.GetAllAsync(); }
            catch (Exception ex) { _logger.LogError("TransformerService: GetAllAsync failed", ex); throw; }
        }

        public async Task<TransformerTest> CreateAsync(TransformerTest transformer)
        {
            try { return await _transformerRepo.AddAsync(transformer); }
            catch (Exception ex) { _logger.LogError($"TransformerService: CreateAsync failed for Make={transformer.Make}", ex); throw; }
        }

        public async Task UpdateAsync(TransformerTest transformer)
        {
            try { await _transformerRepo.UpdateAsync(transformer); }
            catch (Exception ex) { _logger.LogError($"TransformerService: UpdateAsync failed for ID={transformer.Id}", ex); throw; }
        }

        public async Task DeleteAsync(int id)
        {
            try { await _transformerRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerService: DeleteAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IEnumerable<VoltageVariationResult>> GetVoltageRatioBySerialNoAsync(string serialNo)
        {
            try { return await _transformerRepo.GetVoltageRatioBySerialNoAsync(serialNo); }
            catch (Exception ex) { _logger.LogError($"TransformerService: GetVoltageRatioBySerialNoAsync failed for SerialNo={serialNo}", ex); throw; }
        }

        public async Task<IEnumerable<HeadersForVectorResult>> GetHeadersForVectorAsync(int bulkMainId)
        {
            try { return await _transformerRepo.GetHeadersForVectorAsync(bulkMainId); }
            catch (Exception ex) { _logger.LogError($"TransformerService: GetHeadersForVectorAsync failed for BulkMainId={bulkMainId}", ex); throw; }
        }

        public async Task<RatedVoltageResult> GetRatedVoltageAsync(int bulkMainId, double tapNo, bool isThreePhase)
        {
            try { return await _transformerRepo.GetRatedVoltageAsync(bulkMainId, tapNo, isThreePhase); }
            catch (Exception ex) { _logger.LogError($"TransformerService: GetRatedVoltageAsync failed for BulkMainId={bulkMainId}", ex); throw; }
        }

        public async Task<BulkMainDetailDto> GetBulkMainDetailAsync(int bulkMainId, string serialNo)
        {
            try { return await _transformerRepo.GetBulkMainDetailAsync(bulkMainId, serialNo); }
            catch (Exception ex) { _logger.LogError($"TransformerService: GetBulkMainDetailAsync failed for BulkMainId={bulkMainId}", ex); throw; }
        }
    }
}

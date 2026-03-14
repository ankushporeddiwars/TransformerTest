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
            _logger.LogInfo($"Service: Getting transformer by ID: {id}");
            return await _transformerRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TransformerTest>> GetAllAsync()
        {
            _logger.LogInfo("Service: Getting all transformers");
            return await _transformerRepo.GetAllAsync();
        }

        public async Task<TransformerTest> CreateAsync(TransformerTest transformer)
        {
            _logger.LogInfo($"Service: Creating transformer: {transformer.TemplateName}");
            return await _transformerRepo.AddAsync(transformer);
        }

        public async Task UpdateAsync(TransformerTest transformer)
        {
            _logger.LogInfo($"Service: Updating transformer: {transformer.TemplateName}");
            await _transformerRepo.UpdateAsync(transformer);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Service: Deleting transformer with ID: {id}");
            await _transformerRepo.DeleteAsync(id);
        }

        public async Task<IEnumerable<VoltageVariationResult>> GetVoltageRatioBySerialNoAsync(int SerialNo)
        {
            _logger.LogInfo($"Service: Getting voltage ratio for Serial No: {SerialNo}");
           return await _transformerRepo.GetVoltageRatioBySerialNoAsync(SerialNo);
        }
    }
}

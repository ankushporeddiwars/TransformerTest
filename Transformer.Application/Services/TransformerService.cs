using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class TransformerService
    {
        private readonly ITransformerRepository _transformerRepo;

        public TransformerService(ITransformerRepository transformerRepo)
        {
            _transformerRepo = transformerRepo;
        }

        public async Task<TransformerTest> GetByIdAsync(int id)
        {
            return await _transformerRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TransformerTest>> GetAllAsync()
        {
            return await _transformerRepo.GetAllAsync();
        }

        public async Task<TransformerTest> CreateAsync(TransformerTest transformer)
        {
            return await _transformerRepo.AddAsync(transformer);
        }

        public async Task UpdateAsync(TransformerTest transformer)
        {
            await _transformerRepo.UpdateAsync(transformer);
        }

        public async Task DeleteAsync(int id)
        {
            await _transformerRepo.DeleteAsync(id);
        }
    }
}

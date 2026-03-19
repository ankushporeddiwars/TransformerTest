using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class LotService
    {
        private readonly ILotRepository _lotRepo;
        private readonly ILogger _logger;

        public LotService(ILotRepository lotRepo, ILogger logger)
        {
            _lotRepo = lotRepo;
            _logger = logger;
        }

        public async Task<Lot> GetByIdAsync(int id)
        {
            _logger.LogInfo($"Service: Getting lot by ID: {id}");
            return await _lotRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Lot>> GetByMainIdAsync(int mainId)
        {
            _logger.LogInfo($"Service: Getting lot by ID: {mainId}");
            return await _lotRepo.GetByMainIdAsync(mainId);
        }

        public async Task<IEnumerable<Lot>> GetAllAsync()
        {
            _logger.LogInfo("Service: Getting all lots");
            return await _lotRepo.GetAllAsync();
        }

        public async Task<Lot> CreateAsync(Lot lot)
        {
            _logger.LogInfo($"Service: Creating lot: {lot.LotName}");
            return await _lotRepo.AddAsync(lot);
        }

        public async Task UpdateAsync(Lot lot)
        {
            _logger.LogInfo($"Service: Updating lot: {lot.LotName}");
            await _lotRepo.UpdateAsync(lot);
        }

        public async Task<IEnumerable<LotTransformer>> GetLotTransformersAsync(int lotId)
        {
            _logger.LogInfo($"Service: Getting transformers for lot: {lotId}");
            return await _lotRepo.GetLotTransformersAsync(lotId);
        }

        public async Task<IEnumerable<LotTransformerDto>> GetLotTransformersByMainIdAsync(int mainId = 0)
        {
            _logger.LogInfo($"Service: Getting lot transformers for MainID: {mainId}");
            return await _lotRepo.GetLotTransformersByMainIdAsync(mainId);
        }

        public async Task<LotTransformer> AddTransformerToLotAsync(LotTransformer lotTransformer)
        {
            _logger.LogInfo($"Service: Adding transformer to lot: {lotTransformer.LotId}");
            return await _lotRepo.AddLotTransformerAsync(lotTransformer);
        }
    }
}

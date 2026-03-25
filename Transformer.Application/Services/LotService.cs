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
            try { return await _lotRepo.GetByIdAsync(id); }
            catch (Exception ex) { _logger.LogError($"LotService: GetByIdAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IEnumerable<Lot>> GetByMainIdAsync(int mainId)
        {
            try { return await _lotRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"LotService: GetByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<Lot>> GetAllAsync()
        {
            try { return await _lotRepo.GetAllAsync(); }
            catch (Exception ex) { _logger.LogError("LotService: GetAllAsync failed", ex); throw; }
        }

        public async Task<Lot> CreateAsync(Lot lot)
        {
            try { return await _lotRepo.AddAsync(lot); }
            catch (Exception ex) { _logger.LogError($"LotService: CreateAsync failed for LotName={lot.LotName}", ex); throw; }
        }

        public async Task UpdateAsync(Lot lot)
        {
            try { await _lotRepo.UpdateAsync(lot); }
            catch (Exception ex) { _logger.LogError($"LotService: UpdateAsync failed for ID={lot.Id}", ex); throw; }
        }

        public async Task<IEnumerable<LotTransformer>> GetLotTransformersAsync(int lotId)
        {
            try { return await _lotRepo.GetLotTransformersAsync(lotId); }
            catch (Exception ex) { _logger.LogError($"LotService: GetLotTransformersAsync failed for LotId={lotId}", ex); throw; }
        }

        public async Task<IEnumerable<LotTransformerDto>> GetLotTransformersByMainIdAsync(int mainId = 0)
        {
            try { return await _lotRepo.GetLotTransformersByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"LotService: GetLotTransformersByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task<LotTransformer> AddTransformerToLotAsync(LotTransformer lotTransformer)
        {
            try { return await _lotRepo.AddLotTransformerAsync(lotTransformer); }
            catch (Exception ex) { _logger.LogError($"LotService: AddTransformerToLotAsync failed for LotId={lotTransformer.LotId}", ex); throw; }
        }

        public async Task<IEnumerable<AllTestDataDto>> GetAllTestDataAsync()
        {
            try { return await _lotRepo.GetAllTestDataAsync(); }
            catch (Exception ex) { _logger.LogError("LotService: GetAllTestDataAsync failed", ex); throw; }
        }

        public async Task SetTestCompletedAsync(string serialNumber, string lotNumber)
        {
            try { await _lotRepo.SetTestCompletedAsync(serialNumber, lotNumber); }
            catch (Exception ex) { _logger.LogError($"LotService: SetTestCompletedAsync failed for SerialNumber={serialNumber}", ex); throw; }
        }
    }
}

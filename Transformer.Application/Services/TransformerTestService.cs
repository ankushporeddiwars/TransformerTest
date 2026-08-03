using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class TransformerTestService
    {
        private readonly IWindingResistanceTestRepository _windingResistanceRepo;
        private readonly IVoltageRatioTestRepository _voltageRatioRepo;
        private readonly IInsulationTestRepository _insulationRepo;
        private readonly INoLoadLossTestRepository _noLoadLossRepo;
        private readonly ILoadLossTestRepository _loadLossRepo;
        private readonly IInducedOverVoltageTestRepository _inducedOverVoltageRepo;
        private readonly IHighVoltageTestRepository _highVoltageRepo;
        private readonly ITemperatureRiseTestRepository _temperatureRiseRepo;
        private readonly ILLTestResultRepository _llTestResultRepo;
        private readonly INLLTestResultRepository _nllTestResultRepo;
        private readonly IIOVTTestResultRepository _iovtTestResultRepo;
        private readonly IHVTestResultRepository _hvTestResultRepo;
        private readonly ILogger _logger;

        public TransformerTestService(
            IWindingResistanceTestRepository windingResistanceRepo,
            IVoltageRatioTestRepository voltageRatioRepo,
            IInsulationTestRepository insulationRepo,
            INoLoadLossTestRepository noLoadLossRepo,
            ILoadLossTestRepository loadLossRepo,
            IInducedOverVoltageTestRepository inducedOverVoltageRepo,
            IHighVoltageTestRepository highVoltageRepo,
            ITemperatureRiseTestRepository temperatureRiseRepo,
            ILLTestResultRepository llTestResultRepo,
            INLLTestResultRepository nllTestResultRepo,
            IIOVTTestResultRepository iovtTestResultRepo,
            IHVTestResultRepository hvTestResultRepo,
            ILogger logger)
        {
            _windingResistanceRepo = windingResistanceRepo;
            _voltageRatioRepo = voltageRatioRepo;
            _insulationRepo = insulationRepo;
            _noLoadLossRepo = noLoadLossRepo;
            _loadLossRepo = loadLossRepo;
            _inducedOverVoltageRepo = inducedOverVoltageRepo;
            _highVoltageRepo = highVoltageRepo;
            _temperatureRiseRepo = temperatureRiseRepo;
            _llTestResultRepo = llTestResultRepo;
            _nllTestResultRepo = nllTestResultRepo;
            _iovtTestResultRepo = iovtTestResultRepo;
            _hvTestResultRepo = hvTestResultRepo;
            _logger = logger;
        }

        public async Task<WindingResistanceTest> SaveWindingResistanceTestAsync(WindingResistanceTest test)
        {
            try
            {
                if (test.Id == 0) return await _windingResistanceRepo.AddAsync(test);
                await _windingResistanceRepo.UpdateAsync(test); return test;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveWindingResistanceTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<WindingResistanceTest?> GetWindingResistanceByTapWithLotAsync(int mainId, int lotId, string tap)
        {
            try { return await _windingResistanceRepo.GetByTapWithLotAsync(mainId, lotId, tap); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetWindingResistanceByTapWithLotAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<WindingResistanceTest>> GetWindingResistanceTestsAsync(int transformerTestId)
        {
            try { return await _windingResistanceRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetWindingResistanceTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<WindingResistanceTest>> GetWindingResistancesBySerialAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _windingResistanceRepo.GetAllBySerialAsync(mainId, lotId, serialNumber); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetWindingResistancesBySerialAsync failed", ex); throw; }
        }

        public async Task<VoltageRatioTest> SaveVoltageRatioTestAsync(VoltageRatioTest test)
        {
            try
            {
                if (test.Id == 0) return await _voltageRatioRepo.AddAsync(test);
                await _voltageRatioRepo.UpdateAsync(test); return test;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveVoltageRatioTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<VoltageRatioTest>> GetVoltageRatioTestsAsync(int transformerTestId)
        {
            try { return await _voltageRatioRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetVoltageRatioTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<InsulationTest> SaveInsulationTestAsync(InsulationTest test)
        {
            try
            {
                if (test.Id == 0) return await _insulationRepo.AddAsync(test);
                await _insulationRepo.UpdateAsync(test); return test;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveInsulationTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<InsulationTest>> GetInsulationTestsAsync(int transformerTestId)
        {
            try { return await _insulationRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetInsulationTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<NoLoadLossTest> SaveNoLoadLossTestAsync(NoLoadLossTest test)
        {
            try
            {
                var existing = await _noLoadLossRepo.GetByCompositeKeyAsync(test.TransformerTestId, test.LotId, test.SerialNumber);
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _noLoadLossRepo.UpdateAsync(test);
                    return test;
                }
                return await _noLoadLossRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveNoLoadLossTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<NoLoadLossTest>> GetNoLoadLossTestsAsync(int transformerTestId, int lotId, string serialNumber)
        {
            try
            { 
                return await _noLoadLossRepo.GetByTransformerTestNLLAsync(transformerTestId,lotId, serialNumber);
            }
            catch (Exception ex) 
            {
                _logger.LogError($"TransformerTestService: GetNoLoadLossTestsAsync failed for ID={transformerTestId}", ex);
                throw;
            }
        }

        public async Task<LoadLossTest> SaveLoadLossTestAsync(LoadLossTest test)
        {
            try
            {
                var existing = await _loadLossRepo.GetByCompositeKeyWithPercentageAsync(
                    test.TransformerTestId, test.LotId, test.SerialNumber, test.Percentage50_100);
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _loadLossRepo.UpdateAsync(test);
                    return test;
                }
                return await _loadLossRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveLoadLossTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<LoadLossTest>> GetLoadLossTestsAsync(int transformerTestId)
        {
            try { return await _loadLossRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetLoadLossTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<InducedOverVoltageTest> SaveInducedOverVoltageTestAsync(InducedOverVoltageTest test)
        {
            try
            {
                var existing = await _inducedOverVoltageRepo.GetByCompositeKeyAsync(test.TransformerTestId, test.LotId, test.SerialNumber);
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _inducedOverVoltageRepo.UpdateAsync(test);
                    return test;
                }
                return await _inducedOverVoltageRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveInducedOverVoltageTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<InducedOverVoltageTest>> GetInducedOverVoltageTestsAsync(int transformerTestId)
        {
            try { return await _inducedOverVoltageRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetInducedOverVoltageTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<HighVoltageTest> SaveHighVoltageTestAsync(HighVoltageTest test)
        {
            try
            {
                var existing = await _highVoltageRepo.GetByCompositeKeyAsync(test.TransformerTestId, test.LotId, test.SerialNumber);
                if (existing != null)
                {
                    test.Id = existing.Id;

                    // Remarks/LVRemarks are written by whichever side (HV/LV) is actually
                    // being tested this run — the other side's field comes in blank (reset
                    // at the start of LoadHVAsync/LoadLVAsync in the caller), so don't let a
                    // blank value here erase a previously saved narrative for the side that
                    // isn't currently under test.
                    if (string.IsNullOrWhiteSpace(test.Remarks))
                        test.Remarks = existing.Remarks;
                    if (string.IsNullOrWhiteSpace(test.LVRemarks))
                        test.LVRemarks = existing.LVRemarks;

                    await _highVoltageRepo.UpdateAsync(test);
                    return test;
                }
                return await _highVoltageRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveHighVoltageTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<HighVoltageTest>> GetHighVoltageTestsAsync(int transformerTestId)
        {
            try { return await _highVoltageRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetHighVoltageTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<TestData> LoadTestsByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try
            {
                return new TestData
                {
                    WindingResistanceTests   = new[] { await _windingResistanceRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    VoltageRatioTests        = new[] { await _voltageRatioRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    InsulationTests          = new[] { await _insulationRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    NoLoadLossTests          = new[] { await _noLoadLossRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    LoadLossTests            = new[] { await _loadLossRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    InducedOverVoltageTests  = new[] { await _inducedOverVoltageRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    HighVoltageTests         = new[] { await _highVoltageRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                };
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: LoadTestsByCompositeKeyAsync failed for MainId={mainId} LotId={lotId} Serial={serialNumber}", ex); throw; }
        }

        public async Task<TemperatureRiseTest> SaveTemperatureRiseTestAsync(TemperatureRiseTest test)
        {
            try
            {
                if (test.Id == 0) return await _temperatureRiseRepo.AddAsync(test);
                await _temperatureRiseRepo.UpdateAsync(test); return test;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveTemperatureRiseTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<TemperatureRiseTest>> GetTemperatureRiseTestsAsync(int transformerTestId)
        {
            try { return await _temperatureRiseRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetTemperatureRiseTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<TemperatureRiseTest?> GetTemperatureRiseTestByIdAsync(int id)
        {
            try { return await _temperatureRiseRepo.GetByIdAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetTemperatureRiseTestByIdAsync failed for ID={id}", ex); throw; }
        }

        public async Task DeleteTemperatureRiseTestAsync(int id)
        {
            try { await _temperatureRiseRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteTemperatureRiseTestAsync failed for ID={id}", ex); throw; }
        }

        public async Task<TemperatureRiseTestReading> SaveTemperatureRiseTestReadingAsync(TemperatureRiseTestReading reading)
        {
            try
            {
                return reading.Id == 0
                    ? await _temperatureRiseRepo.AddReadingAsync(reading)
                    : await UpdateReadingAndReturn(reading);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveTemperatureRiseTestReadingAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<TemperatureRiseTestReading>> GetTemperatureRiseTestReadingsAsync(int temperatureRiseTestId)
        {
            try { return await _temperatureRiseRepo.GetReadingsByTestIdAsync(temperatureRiseTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetTemperatureRiseTestReadingsAsync failed for ID={temperatureRiseTestId}", ex); throw; }
        }

        public async Task DeleteTemperatureRiseTestReadingAsync(int readingId)
        {
            try { await _temperatureRiseRepo.DeleteReadingAsync(readingId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteTemperatureRiseTestReadingAsync failed for ID={readingId}", ex); throw; }
        }

        private async Task<TemperatureRiseTestReading> UpdateReadingAndReturn(TemperatureRiseTestReading reading)
        {
            await _temperatureRiseRepo.UpdateReadingAsync(reading);
            return reading;
        }

        public async Task<LLTestResult> SaveLLTestResultAsync(LLTestResult result)
        {
            try
            {
                if (result.Id == 0) return await _llTestResultRepo.AddAsync(result);
                await _llTestResultRepo.UpdateAsync(result); return result;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveLLTestResultAsync failed for MainID={result.MainID}", ex); throw; }
        }
        public async Task<NLLTestResult> SaveNLLTestResultAsync(NLLTestResult result)
        {
            try
            {
                if (result.Id == 0) return await _nllTestResultRepo.AddAsync(result);
                await _nllTestResultRepo.UpdateAsync(result); return result;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveNLLTestResultAsync failed for MainID={result.MainID}", ex); throw; }
        }

        public async Task<IEnumerable<NLLTestResult>> GetNLLTestResultsByMainIdAsync(int mainId)
        {
            try { return await _nllTestResultRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetNLLTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteNLLTestResultAsync(int id)
        {
            try { await _nllTestResultRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteNLLTestResultAsync failed for ID={id}", ex); throw; }
        }
        public async Task<IEnumerable<LLTestResult>> GetLLTestResultsByMainIdAsync(int mainId)
        {
            try { return await _llTestResultRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetLLTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteLLTestResultAsync(int id)
        {
            try { await _llTestResultRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteLLTestResultAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IOVTTestResult> SaveIOVTTestResultAsync(IOVTTestResult result)
        {
            try
            {
                if (result.Id == 0) return await _iovtTestResultRepo.AddAsync(result);
                await _iovtTestResultRepo.UpdateAsync(result); return result;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveIOVTTestResultAsync failed for MainID={result.MainID}", ex); throw; }
        }

        public async Task<IEnumerable<IOVTTestResult>> GetIOVTTestResultsByMainIdAsync(int mainId)
        {
            try { return await _iovtTestResultRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetIOVTTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteIOVTTestResultAsync(int id)
        {
            try { await _iovtTestResultRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteIOVTTestResultAsync failed for ID={id}", ex); throw; }
        }

        public async Task<HVTestResult> SaveHVTestResultAsync(HVTestResult result)
        {
            try
            {
                await _hvTestResultRepo.DeleteByCompositeKeyAsync(result.TransformerTestID, result.Srno, result.Lot, result.TapNo, result.TestType);
                return await _hvTestResultRepo.AddAsync(result);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveHVTestResultAsync failed for MainID={result.TransformerTestID}", ex); throw; }
        }

        public async Task<IEnumerable<HVTestResult>> GetHVTestResultsByMainIdAsync(int mainId)
        {
            try { return await _hvTestResultRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetHVTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class TestManager
    {
        private readonly TransformerTestService _testService;
        private readonly ITOrderTATRepository _tatRepo;
        private readonly ILogger _logger;

        public TestManager(TransformerTestService testService, ITOrderTATRepository tatRepo, ILogger logger)
        {
            _testService = testService;
            _tatRepo = tatRepo;
            _logger = logger;
        }

        public async Task<WindingResistanceTest> SaveWindingResistanceAsync(int transformerTestId, int lotId, string serialNumber, WindingResistanceTest test)
        {
            try { test.TransformerTestId = transformerTestId; test.LotId = lotId; test.SerialNumber = serialNumber; return await _testService.SaveWindingResistanceTestAsync(test); }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveWindingResistanceAsync failed", ex); throw; }
        }

        public async Task<VoltageRatioTest> SaveVoltageRatioAsync(int transformerTestId, int lotId, string serialNumber, VoltageRatioTest test)
        {
            try { test.TransformerTestId = transformerTestId; test.LotId = lotId; test.SerialNumber = serialNumber; return await _testService.SaveVoltageRatioTestAsync(test); }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveVoltageRatioAsync failed", ex); throw; }
        }

        public async Task<InsulationTest> SaveInsulationAsync(int transformerTestId, int lotId, string serialNumber, InsulationTest test)
        {
            try { test.TransformerTestId = transformerTestId; test.LotId = lotId; test.SerialNumber = serialNumber; return await _testService.SaveInsulationTestAsync(test); }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveInsulationAsync failed", ex); throw; }
        }

        public async Task<NoLoadLossTest> SaveNoLoadLossAsync(int transformerTestId, int lotId, string serialNumber, NoLoadLossTest test)
        {
            try
            {
                test.TransformerTestId = transformerTestId;
                test.LotId = lotId;
                test.SerialNumber = serialNumber;
                return await _testService.SaveNoLoadLossTestAsync(test);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TestManager: SaveNoLoadLossAsync failed", ex);
                throw;
            }
        }
        public async Task<IEnumerable<NoLoadLossTest>> GetNoLoadLossTestsAsync(int transformerTestId, int lotId, string serialNumber)
        {
            try
            {
                return await _testService.GetNoLoadLossTestsAsync(transformerTestId, lotId, serialNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TestManager: GetNoLoadLossTestsAsync failed for TransformerTestId={transformerTestId}", ex);
                throw;
            }
        }

        public async Task<LoadLossTest> SaveLoadLossAsync(int transformerTestId, int lotId, string serialNumber, LoadLossTest test)
        {
            try { test.TransformerTestId = transformerTestId; test.LotId = lotId; test.SerialNumber = serialNumber; return await _testService.SaveLoadLossTestAsync(test); }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveLoadLossAsync failed", ex); throw; }
        }

        public async Task<InducedOverVoltageTest> SaveInducedOverVoltageAsync(int transformerTestId, int lotId, string serialNumber, InducedOverVoltageTest test)
        {
            try { test.TransformerTestId = transformerTestId; test.LotId = lotId; test.SerialNumber = serialNumber; return await _testService.SaveInducedOverVoltageTestAsync(test); }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveInducedOverVoltageAsync failed", ex); throw; }
        }

        public async Task<HighVoltageTest> SaveHighVoltageAsync(int transformerTestId, int lotId, string serialNumber, HighVoltageTest test)
        {
            try { test.TransformerTestId = transformerTestId; test.LotId = lotId; test.SerialNumber = serialNumber; return await _testService.SaveHighVoltageTestAsync(test); }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveHighVoltageAsync failed", ex); throw; }
        }

        public async Task SaveAllTestsAsync(int transformerTestId, int lotId, string serialNumber, TestData testData)
        {
            try
            {
                _logger.LogInfo($"TestManager: SaveAllTestsAsync for TransformerTestId={transformerTestId}");

                if (testData.WindingResistanceTest != null)
                    await SaveWindingResistanceAsync(transformerTestId, lotId, serialNumber, testData.WindingResistanceTest);
                if (testData.VoltageRatioTest != null)
                    await SaveVoltageRatioAsync(transformerTestId, lotId, serialNumber, testData.VoltageRatioTest);
                if (testData.InsulationTest != null)
                    await SaveInsulationAsync(transformerTestId, lotId, serialNumber, testData.InsulationTest);
                if (testData.NoLoadLossTest != null)
                    await SaveNoLoadLossAsync(transformerTestId, lotId, serialNumber, testData.NoLoadLossTest);
                if (testData.LoadLossTest != null)
                    await SaveLoadLossAsync(transformerTestId, lotId, serialNumber, testData.LoadLossTest);
                if (testData.InducedOverVoltageTest != null)
                    await SaveInducedOverVoltageAsync(transformerTestId, lotId, serialNumber, testData.InducedOverVoltageTest);
                if (testData.HighVoltageTest != null)
                    await SaveHighVoltageAsync(transformerTestId, lotId, serialNumber, testData.HighVoltageTest);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TestManager: SaveAllTestsAsync failed for TransformerTestId={transformerTestId}", ex);
                throw;
            }
        }

        public async Task<WindingResistanceTest?> GetWindingResistanceByTapWithLotAsync(int mainId, int lotId, string tap)
        {
            try { return await _testService.GetWindingResistanceByTapWithLotAsync(mainId, lotId, tap); }
            catch (Exception ex) { _logger.LogError($"TestManager: GetWindingResistanceByTapWithLotAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<WindingResistanceTest>> GetWindingResistancesBySerialAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _testService.GetWindingResistancesBySerialAsync(mainId, lotId, serialNumber); }
            catch (Exception ex) { _logger.LogError($"TestManager: GetWindingResistancesBySerialAsync failed", ex); throw; }
        }

        public async Task<TestData> LoadTestsByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try
            {
                _logger.LogInfo($"TestManager: LoadTestsByCompositeKeyAsync MainId={mainId} LotId={lotId} Serial={serialNumber}");
                return await _testService.LoadTestsByCompositeKeyAsync(mainId, lotId, serialNumber);
            }
            catch (Exception ex) { _logger.LogError($"TestManager: LoadTestsByCompositeKeyAsync failed", ex); throw; }
        }


        public async Task<NLLTestResult> SaveNLLTestResultAsync(int mainId, string srno, string lot, string testType, string tapNo, string result, string remark, string conclusion)
        {
            try
            {
                var nllResult = new NLLTestResult
                {
                    MainID     = mainId,
                    Srno       = srno,
                    Lot        = lot,
                    TestType   = testType,
                    TapNo      = tapNo,
                    Result     = result,
                    Remark     = remark,
                    Conclusion = conclusion
                };
                return await _testService.SaveNLLTestResultAsync(nllResult);
            }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveNLLTestResultAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<NLLTestResult>> GetNLLTestResultsByMainIdAsync(int mainId)
        {
            try { return await _testService.GetNLLTestResultsByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TestManager: GetNLLTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteNLLTestResultAsync(int id)
        {
            try { await _testService.DeleteNLLTestResultAsync(id); }
            catch (Exception ex) { _logger.LogError($"TestManager: DeleteNLLTestResultAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IOVTTestResult> SaveIOVTTestResultAsync(int mainId, string srno, string lot, string testType, string tapNo, string result, string remark, string conclusion)
        {
            try
            {
                var existing = (await _testService.GetIOVTTestResultsByMainIdAsync(mainId))
                    .FirstOrDefault(r => r.Srno == srno
                                      && r.Lot == lot
                                      && r.TapNo == tapNo
                                      && r.TestType == testType);

                var iovtResult = new IOVTTestResult
                {
                    Id         = existing?.Id ?? 0,
                    MainID     = mainId,
                    Srno       = srno,
                    Lot        = lot,
                    TestType   = testType,
                    TapNo      = tapNo,
                    Result     = result,
                    Remark     = remark,
                    Conclusion = conclusion
                };
                return await _testService.SaveIOVTTestResultAsync(iovtResult);
            }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveIOVTTestResultAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<IOVTTestResult>> GetIOVTTestResultsByMainIdAsync(int mainId)
        {
            try { return await _testService.GetIOVTTestResultsByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TestManager: GetIOVTTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteIOVTTestResultAsync(int id)
        {
            try { await _testService.DeleteIOVTTestResultAsync(id); }
            catch (Exception ex) { _logger.LogError($"TestManager: DeleteIOVTTestResultAsync failed for ID={id}", ex); throw; }
        }

        public async Task UpdateTATEndDateAsync(int mainId, string srno, string lot, string reportNo)
        {
            try
            {
                var tat = await _tatRepo.GetByKeyAsync(mainId, srno, lot);
                if (tat != null)
                {
                    tat.ToTestDate = DateTime.Now;
                    tat.WoId = reportNo;
                    await _tatRepo.UpdateAsync(tat);
                }
            }
            catch (Exception ex) { _logger.LogError($"TestManager: UpdateTATEndDateAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task<HVTestResult> SaveHVTestResultAsync(int mainId, string srno, string lot, string testType, string tapNo, string result, string remark, string conclusion)
        {
            try
            {
                var existing = (await _testService.GetHVTestResultsByMainIdAsync(mainId))
                    .FirstOrDefault(r => r.Srno == srno
                                      && r.Lot == lot
                                      && r.TapNo == tapNo
                                      && r.TestType == testType);

                // A recorded Fail is sticky: once this exact test/tap has failed, a later
                // retry that Passes must not silently overwrite/hide that earlier failure.
                // (SaveHVTestResultAsync below is a delete-then-insert, so without this check
                // every call — pass or fail — unconditionally replaces whatever was saved
                // before.)
                if (existing != null && string.Equals(existing.Result, "Fail", StringComparison.OrdinalIgnoreCase))
                    return existing;

                var hvResult = new HVTestResult
                {
                    TransformerTestID = mainId,
                    Srno              = srno,
                    Lot               = lot,
                    TestType          = testType,
                    TapNo             = tapNo,
                    Result            = result,
                    Remark            = remark,
                    Conclusion        = conclusion
                };
                return await _testService.SaveHVTestResultAsync(hvResult);
            }
            catch (Exception ex) { _logger.LogError($"TestManager: SaveHVTestResultAsync failed for MainID={mainId}", ex); throw; }
        }
    }

    public class TestData
    {
        public WindingResistanceTest WindingResistanceTest { get; set; }
        public VoltageRatioTest VoltageRatioTest { get; set; }
        public InsulationTest InsulationTest { get; set; }
        public NoLoadLossTest NoLoadLossTest { get; set; }
        public LoadLossTest LoadLossTest { get; set; }
        public InducedOverVoltageTest InducedOverVoltageTest { get; set; }
        public HighVoltageTest HighVoltageTest { get; set; }

        public IEnumerable<WindingResistanceTest> WindingResistanceTests { get; set; }
        public IEnumerable<VoltageRatioTest> VoltageRatioTests { get; set; }
        public IEnumerable<InsulationTest> InsulationTests { get; set; }
        public IEnumerable<NoLoadLossTest> NoLoadLossTests { get; set; }
        public IEnumerable<LoadLossTest> LoadLossTests { get; set; }
        public IEnumerable<InducedOverVoltageTest> InducedOverVoltageTests { get; set; }
        public IEnumerable<HighVoltageTest> HighVoltageTests { get; set; }
    }
}

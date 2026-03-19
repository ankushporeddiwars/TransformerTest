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
        private readonly ILogger _logger;

        public TestManager(TransformerTestService testService, ILogger logger)
        {
            _testService = testService;
            _logger = logger;
        }

        public async Task SaveAllTestsAsync(int transformerTestId, TestData testData)
        {
            try
            {
                _logger.LogInfo($"TestManager: SaveAllTestsAsync for TransformerTestId={transformerTestId}");

                if (testData.WindingResistanceTest != null)
                {
                    testData.WindingResistanceTest.TransformerTestId = transformerTestId;
                    await _testService.SaveWindingResistanceTestAsync(testData.WindingResistanceTest);
                }
                if (testData.VoltageRatioTest != null)
                {
                    testData.VoltageRatioTest.TransformerTestId = transformerTestId;
                    await _testService.SaveVoltageRatioTestAsync(testData.VoltageRatioTest);
                }
                if (testData.InsulationTest != null)
                {
                    testData.InsulationTest.TransformerTestId = transformerTestId;
                    await _testService.SaveInsulationTestAsync(testData.InsulationTest);
                }
                if (testData.NoLoadLossTest != null)
                {
                    testData.NoLoadLossTest.TransformerTestId = transformerTestId;
                    await _testService.SaveNoLoadLossTestAsync(testData.NoLoadLossTest);
                }
                if (testData.LoadLossTest != null)
                {
                    testData.LoadLossTest.TransformerTestId = transformerTestId;
                    await _testService.SaveLoadLossTestAsync(testData.LoadLossTest);
                }
                if (testData.InducedOverVoltageTest != null)
                {
                    testData.InducedOverVoltageTest.TransformerTestId = transformerTestId;
                    await _testService.SaveInducedOverVoltageTestAsync(testData.InducedOverVoltageTest);
                }
                if (testData.HighVoltageTest != null)
                {
                    testData.HighVoltageTest.TransformerTestId = transformerTestId;
                    await _testService.SaveHighVoltageTestAsync(testData.HighVoltageTest);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TestManager: SaveAllTestsAsync failed for TransformerTestId={transformerTestId}", ex);
                throw;
            }
        }

        public async Task<TestData> LoadAllTestsAsync(int transformerTestId)
        {
            try
            {
                _logger.LogInfo($"TestManager: LoadAllTestsAsync for TransformerTestId={transformerTestId}");
                return new TestData
                {
                    WindingResistanceTests   = await _testService.GetWindingResistanceTestsAsync(transformerTestId),
                    VoltageRatioTests        = await _testService.GetVoltageRatioTestsAsync(transformerTestId),
                    InsulationTests          = await _testService.GetInsulationTestsAsync(transformerTestId),
                    NoLoadLossTests          = await _testService.GetNoLoadLossTestsAsync(transformerTestId),
                    LoadLossTests            = await _testService.GetLoadLossTestsAsync(transformerTestId),
                    InducedOverVoltageTests  = await _testService.GetInducedOverVoltageTestsAsync(transformerTestId),
                    HighVoltageTests         = await _testService.GetHighVoltageTestsAsync(transformerTestId),
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"TestManager: LoadAllTestsAsync failed for TransformerTestId={transformerTestId}", ex);
                throw;
            }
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

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class TestManager
    {
        private readonly TransformerTestService _testService;

        public TestManager(TransformerTestService testService)
        {
            _testService = testService;
        }

        // Save all tests for a transformer
        public async Task SaveAllTestsAsync(int transformerTestId, TestData testData)
        {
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

        // Load all tests for a transformer
        public async Task<TestData> LoadAllTestsAsync(int transformerTestId)
        {
            var testData = new TestData();

            var windingTests = await _testService.GetWindingResistanceTestsAsync(transformerTestId);
            testData.WindingResistanceTests = windingTests;

            var voltageTests = await _testService.GetVoltageRatioTestsAsync(transformerTestId);
            testData.VoltageRatioTests = voltageTests;

            var insulationTests = await _testService.GetInsulationTestsAsync(transformerTestId);
            testData.InsulationTests = insulationTests;

            var noLoadTests = await _testService.GetNoLoadLossTestsAsync(transformerTestId);
            testData.NoLoadLossTests = noLoadTests;

            var loadTests = await _testService.GetLoadLossTestsAsync(transformerTestId);
            testData.LoadLossTests = loadTests;

            var inducedTests = await _testService.GetInducedOverVoltageTestsAsync(transformerTestId);
            testData.InducedOverVoltageTests = inducedTests;

            var highVoltageTests = await _testService.GetHighVoltageTestsAsync(transformerTestId);
            testData.HighVoltageTests = highVoltageTests;

            return testData;
        }
    }

    // Data transfer class for handling multiple tests
    public class TestData
    {
        public WindingResistanceTest WindingResistanceTest { get; set; }
        public VoltageRatioTest VoltageRatioTest { get; set; }
        public InsulationTest InsulationTest { get; set; }
        public NoLoadLossTest NoLoadLossTest { get; set; }
        public LoadLossTest LoadLossTest { get; set; }
        public InducedOverVoltageTest InducedOverVoltageTest { get; set; }
        public HighVoltageTest HighVoltageTest { get; set; }

        // Collections for multiple test records
        public IEnumerable<WindingResistanceTest> WindingResistanceTests { get; set; }
        public IEnumerable<VoltageRatioTest> VoltageRatioTests { get; set; }
        public IEnumerable<InsulationTest> InsulationTests { get; set; }
        public IEnumerable<NoLoadLossTest> NoLoadLossTests { get; set; }
        public IEnumerable<LoadLossTest> LoadLossTests { get; set; }
        public IEnumerable<InducedOverVoltageTest> InducedOverVoltageTests { get; set; }
        public IEnumerable<HighVoltageTest> HighVoltageTests { get; set; }
    }
}
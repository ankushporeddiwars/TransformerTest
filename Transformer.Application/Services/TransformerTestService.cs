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

        public TransformerTestService(
            IWindingResistanceTestRepository windingResistanceRepo,
            IVoltageRatioTestRepository voltageRatioRepo,
            IInsulationTestRepository insulationRepo,
            INoLoadLossTestRepository noLoadLossRepo,
            ILoadLossTestRepository loadLossRepo,
            IInducedOverVoltageTestRepository inducedOverVoltageRepo,
            IHighVoltageTestRepository highVoltageRepo)
        {
            _windingResistanceRepo = windingResistanceRepo;
            _voltageRatioRepo = voltageRatioRepo;
            _insulationRepo = insulationRepo;
            _noLoadLossRepo = noLoadLossRepo;
            _loadLossRepo = loadLossRepo;
            _inducedOverVoltageRepo = inducedOverVoltageRepo;
            _highVoltageRepo = highVoltageRepo;
        }

        // Winding Resistance Test Methods
        public async Task<WindingResistanceTest> SaveWindingResistanceTestAsync(WindingResistanceTest test)
        {
            if (test.Id == 0)
                return await _windingResistanceRepo.AddAsync(test);
            else
            {
                await _windingResistanceRepo.UpdateAsync(test);
                return test;
            }
        }

        public async Task<IEnumerable<WindingResistanceTest>> GetWindingResistanceTestsAsync(int transformerTestId)
        {
            return await _windingResistanceRepo.GetByTransformerTestIdAsync(transformerTestId);
        }

        // Voltage Ratio Test Methods
        public async Task<VoltageRatioTest> SaveVoltageRatioTestAsync(VoltageRatioTest test)
        {
            if (test.Id == 0)
                return await _voltageRatioRepo.AddAsync(test);
            else
            {
                await _voltageRatioRepo.UpdateAsync(test);
                return test;
            }
        }

        public async Task<IEnumerable<VoltageRatioTest>> GetVoltageRatioTestsAsync(int transformerTestId)
        {
            return await _voltageRatioRepo.GetByTransformerTestIdAsync(transformerTestId);
        }

        // Insulation Test Methods
        public async Task<InsulationTest> SaveInsulationTestAsync(InsulationTest test)
        {
            if (test.Id == 0)
                return await _insulationRepo.AddAsync(test);
            else
            {
                await _insulationRepo.UpdateAsync(test);
                return test;
            }
        }

        public async Task<IEnumerable<InsulationTest>> GetInsulationTestsAsync(int transformerTestId)
        {
            return await _insulationRepo.GetByTransformerTestIdAsync(transformerTestId);
        }

        // No Load Loss Test Methods
        public async Task<NoLoadLossTest> SaveNoLoadLossTestAsync(NoLoadLossTest test)
        {
            if (test.Id == 0)
                return await _noLoadLossRepo.AddAsync(test);
            else
            {
                await _noLoadLossRepo.UpdateAsync(test);
                return test;
            }
        }

        public async Task<IEnumerable<NoLoadLossTest>> GetNoLoadLossTestsAsync(int transformerTestId)
        {
            return await _noLoadLossRepo.GetByTransformerTestIdAsync(transformerTestId);
        }

        // Load Loss Test Methods
        public async Task<LoadLossTest> SaveLoadLossTestAsync(LoadLossTest test)
        {
            if (test.Id == 0)
                return await _loadLossRepo.AddAsync(test);
            else
            {
                await _loadLossRepo.UpdateAsync(test);
                return test;
            }
        }

        public async Task<IEnumerable<LoadLossTest>> GetLoadLossTestsAsync(int transformerTestId)
        {
            return await _loadLossRepo.GetByTransformerTestIdAsync(transformerTestId);
        }

        // Induced Over Voltage Test Methods
        public async Task<InducedOverVoltageTest> SaveInducedOverVoltageTestAsync(InducedOverVoltageTest test)
        {
            if (test.Id == 0)
                return await _inducedOverVoltageRepo.AddAsync(test);
            else
            {
                await _inducedOverVoltageRepo.UpdateAsync(test);
                return test;
            }
        }

        public async Task<IEnumerable<InducedOverVoltageTest>> GetInducedOverVoltageTestsAsync(int transformerTestId)
        {
            return await _inducedOverVoltageRepo.GetByTransformerTestIdAsync(transformerTestId);
        }

        // High Voltage Test Methods
        public async Task<HighVoltageTest> SaveHighVoltageTestAsync(HighVoltageTest test)
        {
            if (test.Id == 0)
                return await _highVoltageRepo.AddAsync(test);
            else
            {
                await _highVoltageRepo.UpdateAsync(test);
                return test;
            }
        }

        public async Task<IEnumerable<HighVoltageTest>> GetHighVoltageTestsAsync(int transformerTestId)
        {
            return await _highVoltageRepo.GetByTransformerTestIdAsync(transformerTestId);
        }
    }
}
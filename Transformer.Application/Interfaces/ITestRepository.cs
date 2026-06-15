using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface ITestRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetByTransformerTestIdAsync(int transformerTestId);
        Task<IEnumerable<T>> GetByTransformerTestNLLAsync(int transformerTestId, int lotId, string serialNumber);
        Task<T?> GetByCompositeKeyAsync(int mainId, int lotId, string serialNumber);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }

    public interface IWindingResistanceTestRepository : ITestRepository<WindingResistanceTest>
    {
        Task<WindingResistanceTest?> GetByTapWithLotAsync(int mainId, int lotId, string tap);
        Task<IEnumerable<WindingResistanceTest>> GetAllBySerialAsync(int mainId, int lotId, string serialNumber);
    }
    public interface IVoltageRatioTestRepository : ITestRepository<VoltageRatioTest> { }
    public interface IInsulationTestRepository : ITestRepository<InsulationTest> { }
    public interface INoLoadLossTestRepository : ITestRepository<NoLoadLossTest>
    {
        Task<NoLoadLossTest?> GetForTrtAsync(int mainId, int lotId, string serialNumber);
    }
    public interface ILoadLossTestRepository : ITestRepository<LoadLossTest>
    {
        Task<LoadLossTest?> GetByCompositeKeyWithPercentageAsync(int mainId, int lotId, string serialNumber, int percentage);
        Task<LoadLossTest?> GetAt100PercentAsync(int mainId, int lotId, string serialNumber);
        Task<IEnumerable<LoadLossTest>> GetAllBySerialAsync(int mainId, int lotId, string serialNumber);
    }
    public interface IInducedOverVoltageTestRepository : ITestRepository<InducedOverVoltageTest> { }
    public interface IHighVoltageTestRepository : ITestRepository<HighVoltageTest> { }
    public interface ILLTestResultRepository : ITestRepository<LLTestResult>
    {
        Task<IEnumerable<LLTestResult>> GetByMainIdAsync(int mainId);
    }
    public interface INLLTestResultRepository : ITestRepository<NLLTestResult>
    {
        Task<IEnumerable<NLLTestResult>> GetByMainIdAsync(int mainId);
    }
    public interface IIOVTTestResultRepository : ITestRepository<IOVTTestResult>
    {
        Task<IEnumerable<IOVTTestResult>> GetByMainIdAsync(int mainId);
    }
    public interface IHVTestResultRepository : ITestRepository<HVTestResult>
    {
        Task<IEnumerable<HVTestResult>> GetByMainIdAsync(int mainId);
        Task DeleteByCompositeKeyAsync(int mainId, string srno, string lot, string tapNo, string testType);
    }
}
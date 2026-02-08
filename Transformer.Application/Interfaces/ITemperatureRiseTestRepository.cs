using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface ITemperatureRiseTestRepository
    {
        Task<TemperatureRiseTest> AddAsync(TemperatureRiseTest test);
        Task UpdateAsync(TemperatureRiseTest test);
        Task DeleteAsync(int id);
        Task<TemperatureRiseTest?> GetByIdAsync(int id);
        Task<IEnumerable<TemperatureRiseTest>> GetByTransformerTestIdAsync(int transformerTestId);
        Task<IEnumerable<TemperatureRiseTest>> GetAllAsync();
        Task<bool> ExistsAsync(int id);
        
        // Test readings methods
        Task<TemperatureRiseTestReading> AddReadingAsync(TemperatureRiseTestReading reading);
        Task UpdateReadingAsync(TemperatureRiseTestReading reading);
        Task DeleteReadingAsync(int readingId);
        Task<IEnumerable<TemperatureRiseTestReading>> GetReadingsByTestIdAsync(int temperatureRiseTestId);
        Task<TemperatureRiseTestReading?> GetReadingByIdAsync(int readingId);
    }
}
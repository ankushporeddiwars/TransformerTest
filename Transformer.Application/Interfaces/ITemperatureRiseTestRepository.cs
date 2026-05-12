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

        // ResistanceMeasurement methods (Tab 2 — TRT resistance extrapolation)
        Task<ResistanceMeasurement?> GetResistanceMeasurementAsync(int testId, string winding, string phase);
        Task<ResistanceMeasurement> AddResistanceMeasurementAsync(ResistanceMeasurement rm);
        Task AddResistanceMeasurementReadingAsync(ResistanceMeasurementReading reading);
        Task DeleteResistanceMeasurementAsync(int testId, string winding, string phase);

        // TemperatureDetermination methods (Tab 3)
        Task<TemperatureDetermination?> GetTemperatureDeterminationAsync(int testId);
        Task<TemperatureDetermination> AddTemperatureDeterminationAsync(TemperatureDetermination det);
        Task UpdateTemperatureDeterminationAsync(TemperatureDetermination det);
        Task AddTemperatureDeterminationReadingAsync(TemperatureDeterminationReading reading);
        Task DeleteTemperatureDeterminationReadingsAsync(int determinationId);

        // Image upload
        Task<bool> UpdateImageAsync(int id, string fileName, byte[] imageData);
        Task<(string? FileName, byte[]? ImageData)> GetImageAsync(int id);
        Task<TemperatureRiseTest?> GetByTestKeyAsync(int transformerTestId, string testKey);
    }
}
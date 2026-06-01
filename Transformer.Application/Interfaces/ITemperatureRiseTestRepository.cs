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
        Task<IEnumerable<TemperatureRiseTest>> GetByKeyAsync(int transformerTestId, int lotId, string serialNo);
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

        // Image upload (TemperatureRiseTest.UploadedImage)
        Task<bool> UpdateImageAsync(int id, string fileName, byte[] imageData);
        Task<(string? FileName, byte[]? ImageData)> GetImageAsync(int id);
        Task<TemperatureRiseTest?> GetByTestKeyAsync(int transformerTestId, string testKey);

        // trt_cool_curve operations (legacy table, read by RDLS reports)
        Task DeleteCoolCurvesAsync(string serialNo, string supp, string shortCircuit,
            string coolType, string phase, IEnumerable<string> windings, string dry, bool filterByDry);
        Task AddCoolCurveAsync(TrtCoolCurve entry);
        Task<IEnumerable<TrtCoolCurve>> GetCoolCurvesAsync(string serialNo, string supp,
            string shortCircuit, string winding, string phase, string dry, string coolType);
        Task<TrtCoolCurve?> GetFirstSavedCoolCurveAsync(int mainId, int lotId, string serialNo);
        Task<IEnumerable<string>> GetDistinctPhasesAsync(int mainId, int lotId, string serialNo, string llkey);
        Task<string?> GetCoolCurveWindResAsync(string serialNo, string coolC,
            string supp, string shortCircuit, string phase);

        // Trt_image operations (legacy table, stores cooling-curve chart PNG)
        Task DeleteCoolCurveImageAsync(string serialNo, string llKey, string coolC, string phase);
        Task AddCoolCurveImageAsync(TrtImage img);
    }
}
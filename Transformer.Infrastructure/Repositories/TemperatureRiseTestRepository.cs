using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TemperatureRiseTestRepository : ITemperatureRiseTestRepository
    {
        private readonly AppDbContext _context;

        public TemperatureRiseTestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TemperatureRiseTest> AddAsync(TemperatureRiseTest test)
        {
            _context.TemperatureRiseTests.Add(test);
            await _context.SaveChangesAsync();
            return test;
        }

        public async Task UpdateAsync(TemperatureRiseTest test)
        {
            test.ModifiedDate = DateTime.Now;
            _context.Entry(test).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var test = await _context.TemperatureRiseTests.FindAsync(id);
            if (test != null)
            {
                _context.TemperatureRiseTests.Remove(test);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<TemperatureRiseTest?> GetByIdAsync(int id)
        {
            return await _context.TemperatureRiseTests
                .Include(t => t.TestReadings)
                .Include(t => t.TransformerTest)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TemperatureRiseTest>> GetByTransformerTestIdAsync(int transformerTestId)
        {
            return await _context.TemperatureRiseTests
                .Include(t => t.TestReadings)
                .Where(t => t.TransformerTestId == transformerTestId)
                .OrderBy(t => t.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<TemperatureRiseTest>> GetAllAsync()
        {
            return await _context.TemperatureRiseTests
                .Include(t => t.TestReadings)
                .Include(t => t.TransformerTest)
                .OrderBy(t => t.CreatedDate)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.TemperatureRiseTests.AnyAsync(t => t.Id == id);
        }

        // Test readings methods
        public async Task<TemperatureRiseTestReading> AddReadingAsync(TemperatureRiseTestReading reading)
        {
            _context.TemperatureRiseTestReadings.Add(reading);
            await _context.SaveChangesAsync();
            return reading;
        }

        public async Task UpdateReadingAsync(TemperatureRiseTestReading reading)
        {
            _context.Entry(reading).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteReadingAsync(int readingId)
        {
            var reading = await _context.TemperatureRiseTestReadings.FindAsync(readingId);
            if (reading != null)
            {
                _context.TemperatureRiseTestReadings.Remove(reading);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TemperatureRiseTestReading>> GetReadingsByTestIdAsync(int temperatureRiseTestId)
        {
            return await _context.TemperatureRiseTestReadings
                .Where(r => r.TemperatureRiseTestId == temperatureRiseTestId)
                .OrderBy(r => r.ReadingTime)
                .ToListAsync();
        }

        public async Task<TemperatureRiseTestReading?> GetReadingByIdAsync(int readingId)
        {
            return await _context.TemperatureRiseTestReadings
                .Include(r => r.TemperatureRiseTest)
                .FirstOrDefaultAsync(r => r.Id == readingId);
        }

        // ---- ResistanceMeasurement (Tab 2 — TRT resistance extrapolation) ----

        public async Task<ResistanceMeasurement?> GetResistanceMeasurementAsync(int testId, string winding, string phase)
        {
            return await _context.ResistanceMeasurements
                .Include(r => r.Readings)
                .FirstOrDefaultAsync(r =>
                    r.TemperatureRiseTestId == testId &&
                    r.Winding == winding &&
                    r.Phase == phase &&
                    r.MeasurementType == "TRT");
        }

        public async Task<ResistanceMeasurement> AddResistanceMeasurementAsync(ResistanceMeasurement rm)
        {
            _context.ResistanceMeasurements.Add(rm);
            await _context.SaveChangesAsync();
            return rm;
        }

        public async Task AddResistanceMeasurementReadingAsync(ResistanceMeasurementReading reading)
        {
            _context.ResistanceMeasurementReadings.Add(reading);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteResistanceMeasurementAsync(int testId, string winding, string phase)
        {
            var existing = await GetResistanceMeasurementAsync(testId, winding, phase);
            if (existing == null) return;

            _context.ResistanceMeasurementReadings.RemoveRange(existing.Readings);
            _context.ResistanceMeasurements.Remove(existing);
            await _context.SaveChangesAsync();
        }

        // ---- TemperatureDetermination (Tab 3) ----

        public async Task<TemperatureDetermination?> GetTemperatureDeterminationAsync(int testId)
        {
            return await _context.TemperatureDeterminations
                .Include(d => d.Readings)
                .FirstOrDefaultAsync(d => d.TemperatureRiseTestId == testId);
        }

        public async Task<TemperatureDetermination> AddTemperatureDeterminationAsync(TemperatureDetermination det)
        {
            _context.TemperatureDeterminations.Add(det);
            await _context.SaveChangesAsync();
            return det;
        }

        public async Task UpdateTemperatureDeterminationAsync(TemperatureDetermination det)
        {
            det.ModifiedDate = DateTime.Now;
            _context.Entry(det).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task AddTemperatureDeterminationReadingAsync(TemperatureDeterminationReading reading)
        {
            _context.TemperatureDeterminationReadings.Add(reading);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTemperatureDeterminationReadingsAsync(int determinationId)
        {
            var readings = _context.TemperatureDeterminationReadings
                .Where(r => r.TemperatureDeterminationId == determinationId);
            _context.TemperatureDeterminationReadings.RemoveRange(readings);
            await _context.SaveChangesAsync();
        }

        // ---- Image upload ----

        public async Task<bool> UpdateImageAsync(int id, string fileName, byte[] imageData)
        {
            var header = await _context.TemperatureRiseTests.FindAsync(id);
            if (header == null) return false;
            header.FileName = fileName;
            header.UploadedImage = imageData;
            header.ModifiedDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(string? FileName, byte[]? ImageData)> GetImageAsync(int id)
        {
            var header = await _context.TemperatureRiseTests
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new { t.FileName, t.UploadedImage })
                .FirstOrDefaultAsync();
            return (header?.FileName, header?.UploadedImage);
        }

        public async Task<TemperatureRiseTest?> GetByTestKeyAsync(int transformerTestId, string testKey)
        {
            return await _context.TemperatureRiseTests
                .FirstOrDefaultAsync(t =>
                    t.TransformerTestId == transformerTestId &&
                    t.TestKey == testKey);
        }
    }
}
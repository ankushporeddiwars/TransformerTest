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
    }
}
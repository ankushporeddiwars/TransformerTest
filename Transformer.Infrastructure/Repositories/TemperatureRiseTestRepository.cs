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

        public async Task<IEnumerable<TemperatureRiseTest>> GetByKeyAsync(int transformerTestId, int lotId, string serialNo)
        {
            return await _context.TemperatureRiseTests
                .Include(t => t.TestReadings)
                .Where(t => t.TransformerTestId == transformerTestId
                         && t.LotId == lotId
                         && t.SerialNumber == serialNo)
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
                .OrderBy(r => r.Id)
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

        // ---- trt_cool_curve ----

        public async Task DeleteCoolCurvesAsync(string serialNo, string supp, string shortCircuit,
            string coolType, string phase, IEnumerable<string> windings, string dry, bool filterByDry)
        {
            var windingList = windings.ToList();
            var query = _context.TrtCoolCurves.Where(c =>
                c.TrSrNo == serialNo &&
                c.Supp == supp &&
                c.Short == shortCircuit &&
                c.CoolType == coolType &&
                c.Phase == phase &&
                windingList.Contains(c.CoolC!));
            if (filterByDry)
                query = query.Where(c => c.Dry == dry);
            var rows = await query.ToListAsync();
            if (rows.Count > 0)
            {
                _context.TrtCoolCurves.RemoveRange(rows);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddCoolCurveAsync(TrtCoolCurve entry)
        {
            _context.TrtCoolCurves.Add(entry);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TrtCoolCurve>> GetCoolCurvesAsync(string serialNo, string supp,
            string shortCircuit, string winding, string phase, string dry, string coolType)
        {
            // VB used: coolc LIKE 'winding%' for the initial fetch, then an in-memory exact
            // filter on cool_type + coolc + phase. StartsWith matches that LIKE behaviour while
            // the remaining predicates replicate the secondary exact filter.
            return await _context.TrtCoolCurves
                .Where(c => c.TrSrNo == serialNo
                         && c.Supp == supp
                         && c.Short == shortCircuit
                         && c.CoolC != null && c.CoolC.StartsWith(winding)
                         && c.Phase == phase
                         && c.Dry == dry
                         && c.CoolType == coolType)
                .OrderBy(c => c.RIndex)
                .ToListAsync();
        }

        public async Task<TrtCoolCurve?> GetFirstSavedCoolCurveAsync(int mainId, int lotId, string serialNo)
        {
            return await _context.TrtCoolCurves
                .Where(c => c.MainId == mainId && c.LotId == lotId && c.TrSrNo == serialNo)
                .OrderBy(c => c.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<string>> GetDistinctPhasesAsync(int mainId, int lotId, string serialNo, string llkey)
        {
            return await _context.TrtCoolCurves
                .Where(c => c.MainId == mainId && c.LotId == lotId && c.TrSrNo == serialNo
                         && (string.IsNullOrEmpty(llkey) || c.LlKey == llkey)
                         && c.Phase != null && c.Phase != "")
                .Select(c => c.Phase!)
                .Distinct()
                .OrderBy(p => p)
                .ToListAsync();
        }

        public async Task<string?> GetCoolCurveWindResAsync(string serialNo, string coolC,
            string supp, string shortCircuit, string phase)
        {
            return await _context.TrtCoolCurves
                .Where(c => c.TrSrNo == serialNo && c.CoolC == coolC &&
                            c.Supp == supp && c.Short == shortCircuit && c.Phase == phase)
                .Select(c => c.WindRes)
                .FirstOrDefaultAsync();
        }

        // ---- Trt_image ----

        public async Task DeleteCoolCurveImageAsync(string serialNo, string llKey, string coolC, string phase)
        {
            var rows = await _context.TrtImages
                .Where(i => i.TrSrNo == serialNo && i.LlKey == llKey &&
                            i.CoolC == coolC && i.Phase == phase)
                .ToListAsync();
            if (rows.Count > 0)
            {
                _context.TrtImages.RemoveRange(rows);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddCoolCurveImageAsync(TrtImage img)
        {
            _context.TrtImages.Add(img);
            await _context.SaveChangesAsync();
        }
    }
}
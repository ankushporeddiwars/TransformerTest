using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class ReportHeaderRepository : IReportHeaderRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public ReportHeaderRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ReportHeader> GetByIdAsync(int id)
        {
            return await _context.ReportHeaders.FindAsync(id);
        }

        public async Task<IEnumerable<ReportHeader>> GetAllAsync()
        {
            return await _context.ReportHeaders.ToListAsync();
        }

        public async Task<ReportHeader> AddAsync(ReportHeader reportHeader)
        {
            _logger.LogInfo($"Adding new report header: {reportHeader.CompanyName}");
            await _context.ReportHeaders.AddAsync(reportHeader);
            await _context.SaveChangesAsync();
            return reportHeader;
        }

        public async Task UpdateAsync(ReportHeader reportHeader)
        {
            _logger.LogInfo($"Updating report header: {reportHeader.CompanyName}");
            reportHeader.ModifiedDate = System.DateTime.Now;
            _context.ReportHeaders.Update(reportHeader);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting report header with ID: {id}");
            var reportHeader = await GetByIdAsync(id);
            if (reportHeader != null)
            {
                _context.ReportHeaders.Remove(reportHeader);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class TrippingSettingsRepository : ITrippingSettingsRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public TrippingSettingsRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TrippingSettings> GetByIdAsync(int id)
        {
            return await _context.TrippingSettings.FindAsync(id);
        }

        public async Task<IEnumerable<TrippingSettings>> GetAllAsync()
        {
            return await _context.TrippingSettings.ToListAsync();
        }

        public async Task<TrippingSettings> AddAsync(TrippingSettings trippingSettings)
        {
            _logger.LogInfo($"Adding new tripping setting: {trippingSettings.TestType}");
            await _context.TrippingSettings.AddAsync(trippingSettings);
            await _context.SaveChangesAsync();
            return trippingSettings;
        }

        public async Task UpdateAsync(TrippingSettings trippingSettings)
        {
            _logger.LogInfo($"Updating tripping setting: {trippingSettings.TestType}");
            trippingSettings.ModifiedDate = System.DateTime.Now;
            _context.TrippingSettings.Update(trippingSettings);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting tripping setting with ID: {id}");
            var trippingSettings = await GetByIdAsync(id);
            if (trippingSettings != null)
            {
                _context.TrippingSettings.Remove(trippingSettings);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class InstrumentSettingsRepository : IInstrumentSettingsRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public InstrumentSettingsRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<InstrumentSettings> GetByIdAsync(int id)
        {
            return await _context.InstrumentSettings.FindAsync(id);
        }

        public async Task<IEnumerable<InstrumentSettings>> GetAllAsync()
        {
            return await _context.InstrumentSettings.ToListAsync();
        }

        public async Task<InstrumentSettings> AddAsync(InstrumentSettings instrumentSettings)
        {
            _logger.LogInfo($"Adding new instrument setting: {instrumentSettings.InstrumentName}");
            await _context.InstrumentSettings.AddAsync(instrumentSettings);
            await _context.SaveChangesAsync();
            return instrumentSettings;
        }

        public async Task UpdateAsync(InstrumentSettings instrumentSettings)
        {
            _logger.LogInfo($"Updating instrument setting: {instrumentSettings.InstrumentName}");
            instrumentSettings.ModifiedDate = System.DateTime.Now;
            _context.InstrumentSettings.Update(instrumentSettings);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting instrument setting with ID: {id}");
            var instrumentSettings = await GetByIdAsync(id);
            if (instrumentSettings != null)
            {
                _context.InstrumentSettings.Remove(instrumentSettings);
                await _context.SaveChangesAsync();
            }
        }
    }
}
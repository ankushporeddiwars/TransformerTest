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
            => await _context.TrippingSettings.FindAsync(id);

        public async Task<IEnumerable<TrippingSettings>> GetAllAsync()
            => await _context.TrippingSettings.ToListAsync();

        public async Task<TrippingSettings> AddAsync(TrippingSettings trippingSettings)
        {
            await _context.TrippingSettings.AddAsync(trippingSettings);
            await _context.SaveChangesAsync();
            return trippingSettings;
        }

        public async Task UpdateAsync(TrippingSettings trippingSettings)
        {
            _context.TrippingSettings.Update(trippingSettings);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.TrippingSettings.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<TblCTPanel> GetCTPanelAsync()
            => await _context.TblCTPanels.FirstOrDefaultAsync();

        public async Task UpdateCTPanelAsync(TblCTPanel ctPanel)
        {
            _context.TblCTPanels.Update(ctPanel);
            await _context.SaveChangesAsync();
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

    public class DTScannerRepository : IDTScannerRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public DTScannerRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TblScanner> GetByIdAsync(int id)
        {
            return await _context.DScanners.FindAsync(id);
        }

        public async Task<IEnumerable<TblScanner>> GetAllAsync()
        {
            return await _context.DScanners.ToListAsync();
        }

        public async Task<TblScanner> GetLatestAsync()
        {
            return await _context.DScanners
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<TblScanner> AddAsync(TblScanner dTScanner)
        {
            _logger.LogInfo($"Adding new DT scanner: {dTScanner.Instrument}");
            await _context.DScanners.AddAsync(dTScanner);
            await _context.SaveChangesAsync();
            return dTScanner;
        }

        public async Task UpdateAsync(TblScanner dTScanner)
        {
            _logger.LogInfo($"Updating DT scanner: {dTScanner.Instrument}");
            dTScanner.TimeStamp = System.DateTime.Now;
            _context.DScanners.Update(dTScanner);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting DT scanner with ID: {id}");
            var dTScanner = await GetByIdAsync(id);
            if (dTScanner != null)
            {
                _context.DScanners.Remove(dTScanner);
                await _context.SaveChangesAsync();
            }
        }
    }   
}

namespace Transformer.Infrastructure.Repositories
{
    public class FaultDataRepository : IFaultDataRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public FaultDataRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<FaultData> GetByIdAsync(int id)
        {
            try { return await _context.FaultData.FindAsync(id); }
            catch (Exception ex) { _logger.LogError($"FaultDataRepository: GetByIdAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IEnumerable<FaultData>> GetAllAsync()
        {
            try { return await _context.FaultData.OrderByDescending(x => x.FaultTime).ToListAsync(); }
            catch (Exception ex) { _logger.LogError("FaultDataRepository: GetAllAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<FaultData>> GetBySrnoAsync(string srno)
        {
            try { return await _context.FaultData.Where(x => x.Srno == srno).OrderByDescending(x => x.FaultTime).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"FaultDataRepository: GetBySrnoAsync failed for Srno={srno}", ex); throw; }
        }

        public async Task<IEnumerable<FaultData>> GetByFaultTypeAsync(string faultType)
        {
            try { return await _context.FaultData.Where(x => x.FaultType == faultType).OrderByDescending(x => x.FaultTime).ToListAsync(); }
            catch (Exception ex) { _logger.LogError($"FaultDataRepository: GetByFaultTypeAsync failed for FaultType={faultType}", ex); throw; }
        }

        public async Task<FaultData> AddAsync(FaultData faultData)
        {
            try
            {
                faultData.FaultTime = faultData.FaultTime ?? DateTime.Now;
                await _context.FaultData.AddAsync(faultData);
                await _context.SaveChangesAsync();
                return faultData;
            }
            catch (Exception ex) { _logger.LogError($"FaultDataRepository: AddAsync failed for Srno={faultData.Srno}", ex); throw; }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var entity = await GetByIdAsync(id);
                if (entity != null)
                {
                    _context.FaultData.Remove(entity);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex) { _logger.LogError($"FaultDataRepository: DeleteAsync failed for ID={id}", ex); throw; }
        }
    }
}

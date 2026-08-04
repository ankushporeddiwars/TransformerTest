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
            var tracked = _context.ChangeTracker.Entries<TrippingSettings>()
                .FirstOrDefault(e => e.Entity.Id == trippingSettings.Id);
            if (tracked != null)
                tracked.State = Microsoft.EntityFrameworkCore.EntityState.Detached;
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
            var tracked = _context.ChangeTracker.Entries<TblCTPanel>()
                .FirstOrDefault(e => e.Entity.Srno == ctPanel.Srno);
            if (tracked != null)
                tracked.State = Microsoft.EntityFrameworkCore.EntityState.Detached;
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
            catch (Exception ex) { _logger.LogError($"FaultDataRepository: GetBySrnoAsync failed for srno={srno}", ex); throw; }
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
            catch (Exception ex) { _logger.LogError($"FaultDataRepository: AddAsync failed for srno={faultData.Srno}", ex); throw; }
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

namespace Transformer.Infrastructure.Repositories
{
    public class TOrderTATRepository : ITOrderTATRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public TOrderTATRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TOrderTAT?> GetByKeyAsync(int mainId, string srno, string lot)
        {
            try
            {
                return await _context.TOrderTATs
                    .FirstOrDefaultAsync(x => x.MainID == mainId && x.Srno == srno && x.Lot == lot);
            }
            catch (Exception ex) { _logger.LogError($"TOrderTATRepository: GetByKeyAsync failed", ex); throw; }
        }

        public async Task<TOrderTAT> AddAsync(TOrderTAT entity)
        {
            try
            {
                await _context.TOrderTATs.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex) { _logger.LogError($"TOrderTATRepository: AddAsync failed", ex); throw; }
        }

        public async Task UpdateAsync(TOrderTAT entity)
        {
            try
            {
                _context.TOrderTATs.Update(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) { _logger.LogError($"TOrderTATRepository: UpdateAsync failed", ex); throw; }
        }

        public async Task DeleteByKeyAsync(int mainId, string srno, string lot)
        {
            try
            {
                var existing = await GetByKeyAsync(mainId, srno, lot);
                if (existing != null)
                {
                    _context.TOrderTATs.Remove(existing);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex) { _logger.LogError($"TOrderTATRepository: DeleteByKeyAsync failed", ex); throw; }
        }
    }
}

namespace Transformer.Infrastructure.Repositories
{
    public class OrderSampleDetailTATRepository : IOrderSampleDetailTATRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public OrderSampleDetailTATRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger  = logger;
        }

        public async Task<List<OrderSampleDetailTAT>> GetByKeyAsync(int mainId, string srno, string lot)
        {
            try
            {
                return await _context.OrderSampleDetails
                    .Where(x => x.MainID == mainId && x.Srno == srno && x.Lot == lot)
                    .OrderBy(x => x.SampleSrno)
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderSampleDetailTATRepository: GetByKeyAsync failed", ex); throw; }
        }

        public async Task<List<OrderSampleDetailTAT>> GetByMainIdAsync(int mainId)
        {
            try
            {
                // Most recently saved Lot/Srno group for this transformer (any lot/serial), used as a
                // fallback template when no exact Transformer+Lot+Srno match exists yet.
                var latestKey = await _context.OrderSampleDetails
                    .Where(x => x.MainID == mainId)
                    .OrderByDescending(x => x.Id)
                    .Select(x => new { x.Srno, x.Lot })
                    .FirstOrDefaultAsync();
                if (latestKey == null) return new List<OrderSampleDetailTAT>();

                return await _context.OrderSampleDetails
                    .Where(x => x.MainID == mainId && x.Srno == latestKey.Srno && x.Lot == latestKey.Lot)
                    .OrderBy(x => x.SampleSrno)
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderSampleDetailTATRepository: GetByMainIdAsync failed", ex); throw; }
        }

        public async Task DeleteByKeyAsync(int mainId, string srno, string lot)
        {
            try
            {
                var rows = _context.OrderSampleDetails
                    .Where(x => x.MainID == mainId && x.Srno == srno && x.Lot == lot);
                _context.OrderSampleDetails.RemoveRange(rows);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderSampleDetailTATRepository: DeleteByKeyAsync failed", ex); throw; }
        }

        public async Task AddRangeAsync(IEnumerable<OrderSampleDetailTAT> entities)
        {
            try
            {
                await _context.OrderSampleDetails.AddRangeAsync(entities);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderSampleDetailTATRepository: AddRangeAsync failed", ex); throw; }
        }
    }

    public class OrderTestDetailTATRepository : IOrderTestDetailTATRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public OrderTestDetailTATRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger  = logger;
        }

        public async Task<List<OrderTestDetailTAT>> GetByKeyAsync(int mainId, string srno, string lot)
        {
            try
            {
                return await _context.OrderTestDetails
                    .Where(x => x.MainID == mainId && x.Srno == srno && x.Lot == lot)
                    .OrderBy(x => x.TestSrno)
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderTestDetailTATRepository: GetByKeyAsync failed", ex); throw; }
        }

        public async Task<List<OrderTestDetailTAT>> GetByMainIdAsync(int mainId)
        {
            try
            {
                var latestKey = await _context.OrderTestDetails
                    .Where(x => x.MainID == mainId)
                    .OrderByDescending(x => x.Id)
                    .Select(x => new { x.Srno, x.Lot })
                    .FirstOrDefaultAsync();
                if (latestKey == null) return new List<OrderTestDetailTAT>();

                return await _context.OrderTestDetails
                    .Where(x => x.MainID == mainId && x.Srno == latestKey.Srno && x.Lot == latestKey.Lot)
                    .OrderBy(x => x.TestSrno)
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderTestDetailTATRepository: GetByMainIdAsync failed", ex); throw; }
        }

        public async Task DeleteByKeyAsync(int mainId, string srno, string lot)
        {
            try
            {
                var rows = _context.OrderTestDetails
                    .Where(x => x.MainID == mainId && x.Srno == srno && x.Lot == lot);
                _context.OrderTestDetails.RemoveRange(rows);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderTestDetailTATRepository: DeleteByKeyAsync failed", ex); throw; }
        }

        public async Task AddRangeAsync(IEnumerable<OrderTestDetailTAT> entities)
        {
            try
            {
                await _context.OrderTestDetails.AddRangeAsync(entities);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) { _logger.LogError("OrderTestDetailTATRepository: AddRangeAsync failed", ex); throw; }
        }
    }
}

namespace Transformer.Infrastructure.Repositories
{
    public class AllTestUploadImageTATRepository : IAllTestUploadImageTATRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public AllTestUploadImageTATRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger  = logger;
        }

        public async Task<AllTestUploadImageTAT?> GetByKeyAsync(int mainId, string srno, string lot, string fileName)
        {
            try
            {
                return await _context.AllTestUploadImages
                    .FirstOrDefaultAsync(x => x.MainID == mainId && x.SrNo == srno
                                           && x.Lot == lot && x.FileName == fileName);
            }
            catch (Exception ex) { _logger.LogError("AllTestUploadImageTATRepository: GetByKeyAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<AllTestUploadImageTAT>> GetAllByKeyAsync(int mainId, string srno, string lot)
        {
            try
            {
                return await _context.AllTestUploadImages
                    .Where(x => x.MainID == mainId && x.SrNo == srno && x.Lot == lot)
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("AllTestUploadImageTATRepository: GetAllByKeyAsync failed", ex); throw; }
        }

        public async Task DeleteByKeyAsync(int mainId, string srno, string lot, string fileName)
        {
            try
            {
                var rows = _context.AllTestUploadImages
                    .Where(x => x.MainID == mainId && x.SrNo == srno
                             && x.Lot == lot && x.FileName == fileName);
                _context.AllTestUploadImages.RemoveRange(rows);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) { _logger.LogError("AllTestUploadImageTATRepository: DeleteByKeyAsync failed", ex); throw; }
        }

        public async Task<AllTestUploadImageTAT> UpsertAsync(AllTestUploadImageTAT entity)
        {
            try
            {
                var existing = await GetByKeyAsync(
                    entity.MainID ?? 0, entity.SrNo ?? "", entity.Lot ?? "", entity.FileName ?? "");

                if (existing != null)
                {
                    existing.UploadedImage = entity.UploadedImage;
                    existing.TestName      = entity.TestName;
                    _context.AllTestUploadImages.Update(existing);
                }
                else
                {
                    await _context.AllTestUploadImages.AddAsync(entity);
                }

                await _context.SaveChangesAsync();
                return existing ?? entity;
            }
            catch (Exception ex) { _logger.LogError("AllTestUploadImageTATRepository: UpsertAsync failed", ex); throw; }
        }
    }
}

namespace Transformer.Infrastructure.Repositories
{
    public class TblChanelRepository : ITblChanelRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public TblChanelRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger  = logger;
        }

        public async Task<TblChanel?> GetByTestAsync(string? test)
        {
            try
            {
                if (string.IsNullOrEmpty(test))
                    return await _context.TblChanels
                        .FirstOrDefaultAsync(x => x.Test == null || x.Test == string.Empty);

                return await _context.TblChanels
                    .FirstOrDefaultAsync(x => x.Test == test);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TblChanelRepository: GetByTestAsync failed for test={test}", ex);
                throw;
            }
        }

        public async Task UpsertByTestAsync(TblChanel channel)
        {
            try
            {
                var existing = await GetByTestAsync(channel.Test);
                if (existing != null)
                {
                    existing.CH1  = channel.CH1;
                    existing.CH2  = channel.CH2;
                    existing.CH3  = channel.CH3;
                    existing.CH4  = channel.CH4;
                    existing.CH5  = channel.CH5;
                    existing.CH6  = channel.CH6;
                    existing.CH7  = channel.CH7;
                    existing.CH8  = channel.CH8;
                    existing.CH9  = channel.CH9;
                    existing.CH10 = channel.CH10;
                    existing.CH11 = channel.CH11;
                    existing.CH12 = channel.CH12;
                    existing.CH13 = channel.CH13;
                    existing.CH14 = channel.CH14;
                    existing.CH15 = channel.CH15;
                    _context.TblChanels.Update(existing);
                }
                else
                {
                    await _context.TblChanels.AddAsync(channel);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TblChanelRepository: UpsertByTestAsync failed for test={channel.Test}", ex);
                throw;
            }
        }
    }
}

namespace Transformer.Infrastructure.Repositories
{
    public class ExportTemplateRepository : IExportTemplateRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public ExportTemplateRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ExportTemplate> GetByIdAsync(int id)
        {
            return await _context.ExportTemplates.FindAsync(id);
        }

        public async Task<IEnumerable<ExportTemplate>> GetAllAsync()
        {
            return await _context.ExportTemplates.OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<ExportTemplate?> GetByNameAsync(string name)
        {
            return await _context.ExportTemplates.FirstOrDefaultAsync(x => x.Name == name);
        }

        public async Task<ExportTemplate> AddAsync(ExportTemplate template)
        {
            _logger.LogInfo($"Adding new export template: {template.Name}");
            await _context.ExportTemplates.AddAsync(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task UpdateAsync(ExportTemplate template)
        {
            _logger.LogInfo($"Updating export template: {template.Name}");
            template.ModifiedDate = DateTime.Now;
            _context.ExportTemplates.Update(template);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInfo($"Deleting export template with ID: {id}");
            var template = await GetByIdAsync(id);
            if (template != null)
            {
                _context.ExportTemplates.Remove(template);
                await _context.SaveChangesAsync();
            }
        }
    }
}

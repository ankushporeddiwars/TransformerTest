using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface IReportHeaderRepository
    {
        Task<ReportHeader> GetByIdAsync(int id);
        Task<IEnumerable<ReportHeader>> GetAllAsync();
        Task<ReportHeader> AddAsync(ReportHeader reportHeader);
        Task UpdateAsync(ReportHeader reportHeader);
        Task DeleteAsync(int id);
    }

    public interface ITrippingSettingsRepository
    {
        Task<TrippingSettings> GetByIdAsync(int id);
        Task<IEnumerable<TrippingSettings>> GetAllAsync();
        Task<TrippingSettings> AddAsync(TrippingSettings trippingSettings);
        Task UpdateAsync(TrippingSettings trippingSettings);
        Task DeleteAsync(int id);
        Task<TblCTPanel> GetCTPanelAsync();
        Task UpdateCTPanelAsync(TblCTPanel ctPanel);
    }

    public interface IInstrumentSettingsRepository
    {
        Task<InstrumentSettings> GetByIdAsync(int id);
        Task<IEnumerable<InstrumentSettings>> GetAllAsync();
        Task<InstrumentSettings> AddAsync(InstrumentSettings instrumentSettings);
        Task UpdateAsync(InstrumentSettings instrumentSettings);
        Task DeleteAsync(int id);
    }

    public interface IDTScannerRepository
    {
        Task<TblScanner> GetByIdAsync(int id);
        Task<IEnumerable<TblScanner>> GetAllAsync();
        Task<TblScanner> GetLatestAsync();
        Task<TblScanner> AddAsync(TblScanner scanner);
        Task UpdateAsync(TblScanner scanner);
        Task DeleteAsync(int id);
    }

    public interface IFaultDataRepository
    {
        Task<FaultData> GetByIdAsync(int id);
        Task<IEnumerable<FaultData>> GetAllAsync();
        Task<IEnumerable<FaultData>> GetBySrnoAsync(string srno);
        Task<IEnumerable<FaultData>> GetByFaultTypeAsync(string faultType);
        Task<FaultData> AddAsync(FaultData faultData);
        Task DeleteAsync(int id);
    }

    public interface ITOrderTATRepository
    {
        Task<TOrderTAT?> GetByKeyAsync(int mainId, string srno, string lot);
        Task<TOrderTAT> AddAsync(TOrderTAT entity);
        Task UpdateAsync(TOrderTAT entity);
        Task DeleteByKeyAsync(int mainId, string srno, string lot);
    }

    public interface IOrderSampleDetailTATRepository
    {
        Task<List<OrderSampleDetailTAT>> GetByKeyAsync(int mainId, string srno, string lot);
        Task<List<OrderSampleDetailTAT>> GetByMainIdAsync(int mainId);
        Task DeleteByKeyAsync(int mainId, string srno, string lot);
        Task AddRangeAsync(IEnumerable<OrderSampleDetailTAT> entities);
    }

    public interface IOrderTestDetailTATRepository
    {
        Task<List<OrderTestDetailTAT>> GetByKeyAsync(int mainId, string srno, string lot);
        Task<List<OrderTestDetailTAT>> GetByMainIdAsync(int mainId);
        Task DeleteByKeyAsync(int mainId, string srno, string lot);
        Task AddRangeAsync(IEnumerable<OrderTestDetailTAT> entities);
    }

    public interface IAllTestUploadImageTATRepository
    {
        Task<AllTestUploadImageTAT?> GetByKeyAsync(int mainId, string srno, string lot, string fileName);
        Task DeleteByKeyAsync(int mainId, string srno, string lot, string fileName);
        Task<AllTestUploadImageTAT> UpsertAsync(AllTestUploadImageTAT entity);
        Task<IEnumerable<AllTestUploadImageTAT>> GetAllByKeyAsync(int mainId, string srno, string lot);
    }

    public interface ITblChanelRepository
    {
        Task<TblChanel?> GetByTestAsync(string? test);
        Task UpsertByTestAsync(TblChanel channel);
    }

    public interface IExportTemplateRepository
    {
        Task<ExportTemplate> GetByIdAsync(int id);
        Task<IEnumerable<ExportTemplate>> GetAllAsync();
        Task<ExportTemplate?> GetByNameAsync(string name);
        Task<ExportTemplate> AddAsync(ExportTemplate template);
        Task UpdateAsync(ExportTemplate template);
        Task DeleteAsync(int id);
    }
}

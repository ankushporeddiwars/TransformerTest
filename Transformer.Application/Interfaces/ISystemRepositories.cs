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
}

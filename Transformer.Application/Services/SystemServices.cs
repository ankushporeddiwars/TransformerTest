using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class UserManagementService
    {
        private readonly IUserRepository _userRepository;

        public UserManagementService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Dropdown>> GetDropdownValuesAsync()
        {
            var data = await _userRepository.GetAllAsync();
            return data.Select(x => new Dropdown
            {
                Id = x.Id,
                Value = x.FullName
            }).ToList();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User> CreateUserAsync(User user)
        {
            // Hash password before saving
            user.PasswordHash = HashPassword(user.PasswordHash);
            return await _userRepository.AddAsync(user);
        }

        public async Task UpdateUserAsync(User user)
        {
            await _userRepository.UpdateAsync(user);
        }

        public async Task DeleteUserAsync(int id)
        {
            await _userRepository.DeleteAsync(id);
        }

        private string HashPassword(string password)
        {
            // Simple hash for demo - use proper hashing in production
            return System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }
    }

    public class ReportHeaderService
    {
        private readonly IReportHeaderRepository _reportHeaderRepository;

        public ReportHeaderService(IReportHeaderRepository reportHeaderRepository)
        {
            _reportHeaderRepository = reportHeaderRepository;
        }

        public async Task<IEnumerable<ReportHeader>> GetAllReportHeadersAsync()
        {
            return await _reportHeaderRepository.GetAllAsync();
        }

        public async Task<ReportHeader> GetReportHeaderByIdAsync(int id)
        {
            return await _reportHeaderRepository.GetByIdAsync(id);
        }

        public async Task<ReportHeader> CreateReportHeaderAsync(ReportHeader reportHeader)
        {
            return await _reportHeaderRepository.AddAsync(reportHeader);
        }

        public async Task UpdateReportHeaderAsync(ReportHeader reportHeader)
        {
            await _reportHeaderRepository.UpdateAsync(reportHeader);
        }

        public async Task DeleteReportHeaderAsync(int id)
        {
            await _reportHeaderRepository.DeleteAsync(id);
        }
    }

    public class TrippingSettingsService
    {
        private readonly ITrippingSettingsRepository _trippingSettingsRepository;

        public TrippingSettingsService(ITrippingSettingsRepository trippingSettingsRepository)
        {
            _trippingSettingsRepository = trippingSettingsRepository;
        }

        public async Task<IEnumerable<TrippingSettings>> GetAllTrippingSettingsAsync()
            => await _trippingSettingsRepository.GetAllAsync();

        public async Task<TrippingSettings> GetTrippingSettingsByIdAsync(int id)
            => await _trippingSettingsRepository.GetByIdAsync(id);

        public async Task<TrippingSettings> CreateTrippingSettingsAsync(TrippingSettings trippingSettings)
            => await _trippingSettingsRepository.AddAsync(trippingSettings);

        public async Task UpdateTrippingSettingsAsync(TrippingSettings trippingSettings)
            => await _trippingSettingsRepository.UpdateAsync(trippingSettings);

        public async Task DeleteTrippingSettingsAsync(int id)
            => await _trippingSettingsRepository.DeleteAsync(id);

        public async Task<TblCTPanel> GetCTPanelAsync()
            => await _trippingSettingsRepository.GetCTPanelAsync();

        public async Task UpdateCTPanelAsync(TblCTPanel ctPanel)
            => await _trippingSettingsRepository.UpdateCTPanelAsync(ctPanel);
    }

    public class InstrumentSettingsService
    {
        private readonly IInstrumentSettingsRepository _instrumentSettingsRepository;

        public InstrumentSettingsService(IInstrumentSettingsRepository instrumentSettingsRepository)
        {
            _instrumentSettingsRepository = instrumentSettingsRepository;
        }

        public async Task<IEnumerable<InstrumentSettings>> GetAllInstrumentSettingsAsync()
        {
            return await _instrumentSettingsRepository.GetAllAsync();
        }

        public async Task<InstrumentSettings> GetInstrumentSettingsByIdAsync(int id)
        {
            return await _instrumentSettingsRepository.GetByIdAsync(id);
        }

        public async Task<InstrumentSettings> CreateInstrumentSettingsAsync(InstrumentSettings instrumentSettings)
        {
            return await _instrumentSettingsRepository.AddAsync(instrumentSettings);
        }

        public async Task UpdateInstrumentSettingsAsync(InstrumentSettings instrumentSettings)
        {
            await _instrumentSettingsRepository.UpdateAsync(instrumentSettings);
        }

        public async Task DeleteInstrumentSettingsAsync(int id)
        {
            await _instrumentSettingsRepository.DeleteAsync(id);
        }
    }

    public class ScannerService
    {
        private readonly IDTScannerRepository _DTScannerRepository;

        public ScannerService(IDTScannerRepository DTScannerRepository)
        {
            _DTScannerRepository = DTScannerRepository;
        }

        public async Task<IEnumerable<TblScanner>> GetAllScannersAsync()
            => await _DTScannerRepository.GetAllAsync();

        public async Task<TblScanner> GetScannerByIdAsync(int id)
            => await _DTScannerRepository.GetByIdAsync(id);

        public async Task<TblScanner> CreateScannerAsync(TblScanner scanner)
            => await _DTScannerRepository.AddAsync(scanner);

        public async Task UpdateAsync(TblScanner dTScanner)
            => await _DTScannerRepository.UpdateAsync(dTScanner);

        public async Task DeleteAsync(int id)
            => await _DTScannerRepository.DeleteAsync(id);
    }
}

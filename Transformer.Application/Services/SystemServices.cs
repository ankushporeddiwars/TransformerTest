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
            using var sha = System.Security.Cryptography.SHA256.Create();
            return System.Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)));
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

        public async Task<TblScanner> GetLatestScannerAsync()
            => await _DTScannerRepository.GetLatestAsync();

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

namespace Transformer.Applications.Services
{
    public class FaultDataService
    {
        private readonly IFaultDataRepository _repository;
        private readonly ILogger _logger;

        public FaultDataService(IFaultDataRepository repository, ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<FaultData>> GetAllAsync()
        {
            try { return await _repository.GetAllAsync(); }
            catch (Exception ex) { _logger.LogError("FaultDataService: GetAllAsync failed", ex); throw; }
        }

        public async Task<FaultData> GetByIdAsync(int id)
        {
            try { return await _repository.GetByIdAsync(id); }
            catch (Exception ex) { _logger.LogError($"FaultDataService: GetByIdAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IEnumerable<FaultData>> GetBySrnoAsync(string srno)
        {
            try { return await _repository.GetBySrnoAsync(srno); }
            catch (Exception ex) { _logger.LogError($"FaultDataService: GetBySrnoAsync failed for srno={srno}", ex); throw; }
        }

        public async Task<IEnumerable<FaultData>> GetByFaultTypeAsync(string faultType)
        {
            try { return await _repository.GetByFaultTypeAsync(faultType); }
            catch (Exception ex) { _logger.LogError($"FaultDataService: GetByFaultTypeAsync failed for FaultType={faultType}", ex); throw; }
        }

        public async Task<FaultData> LogFaultAsync(string srno, string faultType, string faultDesc,
            string rating, string designValue, string overValue, double perError, string testName)
        {
            try
            {
                var fault = new FaultData
                {
                    FaultTime   = DateTime.Now,
                    Srno        = srno,
                    FaultType   = faultType,
                    FaultDesc   = faultDesc,
                    Rating      = rating,
                    DesignValue = designValue,
                    OverValue   = overValue,
                    PerError    = perError,
                    TestName    = testName
                };
                return await _repository.AddAsync(fault);
            }
            catch (Exception ex) { _logger.LogError($"FaultDataService: LogFaultAsync failed for srno={srno}", ex); throw; }
        }

        public async Task DeleteAsync(int id)
        {
            try { await _repository.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"FaultDataService: DeleteAsync failed for ID={id}", ex); throw; }
        }
    }
}

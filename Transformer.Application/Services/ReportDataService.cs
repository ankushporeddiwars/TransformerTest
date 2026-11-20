using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;

namespace Transformer.Applications.Services
{
    public class ReportDataService
    {
        private readonly IReportServiceRepository _repository;
        private readonly ILogger _logger;

        public ReportDataService(ILogger logger, IReportServiceRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        public async Task<IEnumerable<WindingResistanceReportDto>> GetWindingResistanceReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetWindingResistanceReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetWindingResistanceReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<WindingResistancePhaseDto?> GetWindingResistancePhaseAsync(int mainId)
        {
            try { return await _repository.GetWindingResistancePhaseAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetWindingResistancePhaseAsync failed for MainId={mainId}", ex); throw; }
        }

        public async Task<WindingResistancePanelDto?> GetWindingResistancePanelAsync()
        {
            try { return await _repository.GetWindingResistancePanelAsync(); }
            catch (Exception ex) { _logger.LogError("ReportDataService: GetWindingResistancePanelAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<CustomerInfoDto>> GetCustomerInfoAsync(int mainId, string srNo)
        {
            try { return await _repository.GetCustomerInfoAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetCustomerInfoAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<ReportHeaderDto>> GetReportHeadersAsync()
        {
            try { return await _repository.GetReportHeadersAsync(); }
            catch (Exception ex) { _logger.LogError("ReportDataService: GetReportHeadersAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<VoltageRatioReportDto>> GetVoltageRatioReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetVoltageRatioReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetVoltageRatioReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<InsulationReportDto>> GetInsulationReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetInsulationReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetInsulationReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<NoLoadLossReportDto>> GetNoLoadLossReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetNoLoadLossReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetNoLoadLossReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }
        public async Task<IEnumerable<NoLoadLossReportListDto>> GetNoLoadLossReportListAsync(int mainId, string srNo)
        {
            try { return await _repository.GetNoLoadLossReportListAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetNoLoadLossReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }
        public async Task<IEnumerable<LoadLossReportDto>> GetLoadLossReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetLoadLossReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetLoadLossReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<LoadLossTransformerDto?> GetLoadLossTransformerAsync(int mainId)
        {
            try { return await _repository.GetLoadLossTransformerAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetLoadLossTransformerAsync failed for MainId={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<TotalLossRemarkDto>> GetTotalLossRemarkAsync(int mainId, string srNo)
        {
            try { return await _repository.GetTotalLossRemarkAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTotalLossRemarkAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<TotalLossDataSet2Dto?> GetTotalLossDataSet2Async(int mainId)
        {
            try { return await _repository.GetTotalLossDataSet2Async(mainId); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTotalLossDataSet2Async failed for MainId={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<LoadLossReportDto>> GetCalEffLoadLossAsync(int mainId, string srNo)
        {
            try { return await _repository.GetCalEffLoadLossAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetCalEffLoadLossAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<CalEffRegulationDto>> GetCalEffRegulationAsync(int mainId, string srNo)
        {
            try { return await _repository.GetCalEffRegulationAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetCalEffRegulationAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<HighVoltageReportDto>> GetHighVoltageReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetHighVoltageReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetHighVoltageReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<HVTestResultDto>> GetHVTestResultAsync(int mainId, string srNo)
        {
            try { return await _repository.GetHVTestResultAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetHVTestResultAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<InducedOverVoltageReportDto>> GetInducedOverVoltageReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetInducedOverVoltageReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetInducedOverVoltageReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<RptVecDataSet2Dto?> GetRptVecDataSet2Async(int mainId)
        {
            try { return await _repository.GetRptVecDataSet2Async(mainId); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetRptVecDataSet2Async failed for MainId={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<TATReportDataSet1Dto>> GetTATReportDataSet1Async(int mainId)
        {
            try { return await _repository.GetTATReportDataSet1Async(mainId); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTATReportDataSet1Async failed for MainId={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<TATReportDataSet2Dto>> GetTATReportDataSet2Async(int mainId, string srNo)
        {
            try { return await _repository.GetTATReportDataSet2Async(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTATReportDataSet2Async failed for MainId={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<ReportHeaderDto>> GetTATReportDataSet3Async()
        {
            try { return await _repository.GetTATReportDataSet3Async(); }
            catch (Exception ex) { _logger.LogError("ReportDataService: GetTATReportDataSet3Async failed", ex); throw; }
        }

        // ── Single Report New methods ───────────────────────────────────────────────

        public async Task<CTpanelPrintDto?> GetCTPanelPrintAsync()
        {
            try { return await _repository.GetCTPanelPrintAsync(); }
            catch (Exception ex) { _logger.LogError("ReportDataService: GetCTPanelPrintAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<TOrderTATReportDto>> GetTOrderTATReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetTOrderTATReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTOrderTATReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<FreezeDataReportDto>> GetFreezeDataReportAsync(int mainId, string srNo)
        {
            try { return await _repository.GetFreezeDataReportAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetFreezeDataReportAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<GenerateULRnoDto>> GetGenerateULRnoAsync(int mainId, string srNo)
        {
            try { return await _repository.GetGenerateULRnoAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetGenerateULRnoAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<TOrderTATFullDto>> GetTOrderTATFullAsync(int mainId, string srNo)
        {
            try { return await _repository.GetTOrderTATFullAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTOrderTATFullAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<OrderSampleDetailTATDto>> GetOrderSampleDetailTATAsync(int mainId, string srNo)
        {
            try { return await _repository.GetOrderSampleDetailTATAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetOrderSampleDetailTATAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<OrderTestDetailTATDto>> GetOrderTestDetailTATAsync(int mainId, string srNo)
        {
            try { return await _repository.GetOrderTestDetailTATAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetOrderTestDetailTATAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<SampleRemarkDto>> GetSampleRemarkAsync(int mainId, string srNo)
        {
            try { return await _repository.GetSampleRemarkAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetSampleRemarkAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<AllTestDiagramImagesDto>> GetAllTestDiagramImagesAsync(int mainId, string srNo)
        {
            try { return await _repository.GetAllTestDiagramImagesAsync(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetAllTestDiagramImagesAsync failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        // ── trt3 sub-report ───────────────────────────────────────────────────

        public async Task<IEnumerable<Trt3DataSet1Dto>> GetTrt3DataSet1Async(int mainId, int lotId, string srNo)
        {
            try { return await _repository.GetTrt3DataSet1Async(mainId, lotId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTrt3DataSet1Async failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<Trt3DataSet5Dto>> GetTrt3DataSet5Async(int mainId, string srNo)
        {
            try { return await _repository.GetTrt3DataSet5Async(mainId, srNo); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTrt3DataSet5Async failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<Trt3ControlPanelDto?> GetTrt3ControlPanelAsync()
        {
            try { return await _repository.GetTrt3ControlPanelAsync(); }
            catch (Exception ex) { _logger.LogError("ReportDataService: GetTrt3ControlPanelAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<Trt3DataSet8Dto>> GetTrt3DataSet8Async(int mainId)
        {
            try { return await _repository.GetTrt3DataSet8Async(mainId); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTrt3DataSet8Async failed for MainId={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<ResistCurveDs1Dto>> GetResistCurveDs1Async(string srNo, string phase, List<string>? windings = null)
        {
            try { return await _repository.GetResistCurveDs1Async(srNo, phase, windings); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetResistCurveDs1Async failed for SrNo={srNo}, Phase={phase}", ex); throw; }
        }

        public async Task<IEnumerable<ResistCurveDs5Dto>> GetResistCurveDs5Async(int mainId, string srNo, string phase, string llKey, List<string>? windings = null)
        {
            try { return await _repository.GetResistCurveDs5Async(mainId, srNo, phase, llKey, windings); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetResistCurveDs5Async failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<IEnumerable<ResistCurveDs10Dto>> GetResistCurveDs10Async(int mainId)
        {
            try { return await _repository.GetResistCurveDs10Async(mainId); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetResistCurveDs10Async failed for MainId={mainId}", ex); throw; }
        }

        public async Task<IEnumerable<TrtDetHeaderDs1Dto>> GetTrtDetHeaderDs1Async(int mainId, int lotId, string srNo, string llKey)
        {
            try { return await _repository.GetTrtDetHeaderDs1Async(mainId, lotId, srNo, llKey); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetTrtDetHeaderDs1Async failed for MainId={mainId}, SrNo={srNo}", ex); throw; }
        }

        public async Task<TrtDetHeaderControlPanelDto?> GetTrtDetHeaderControlPanelAsync()
        {
            try { return await _repository.GetTrtDetHeaderControlPanelAsync(); }
            catch (Exception ex) { _logger.LogError("ReportDataService: GetTrtDetHeaderControlPanelAsync failed", ex); throw; }
        }

        public async Task<SubreportCountDto> GetSubreportCountsAsync(int mainId, int lotId, string srNo, string llKey, string phase)
        {
            try { return await _repository.GetSubreportCountsAsync(mainId, lotId, srNo, llKey, phase); }
            catch (Exception ex) { _logger.LogError($"ReportDataService: GetSubreportCountsAsync failed for MainId={mainId}", ex); throw; }
        }
    }
}

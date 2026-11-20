using Transformer.Applications.DTOs;

namespace Transformer.Applications.Interfaces
{
    public interface IReportServiceRepository
    {
        Task<IEnumerable<WindingResistanceReportDto>>  GetWindingResistanceReportAsync(int mainId, string srNo);
        Task<WindingResistancePhaseDto?>               GetWindingResistancePhaseAsync(int mainId);
        Task<WindingResistancePanelDto?>               GetWindingResistancePanelAsync();
        Task<IEnumerable<CustomerInfoDto>>             GetCustomerInfoAsync(int mainId, string srNo);
        Task<IEnumerable<ReportHeaderDto>>             GetReportHeadersAsync();
        Task<IEnumerable<VoltageRatioReportDto>>       GetVoltageRatioReportAsync(int mainId, string srNo);
        Task<IEnumerable<InsulationReportDto>>          GetInsulationReportAsync(int mainId, string srNo);
        Task<IEnumerable<NoLoadLossReportDto>>          GetNoLoadLossReportAsync(int mainId, string srNo);
        Task<IEnumerable<NoLoadLossReportListDto>>       GetNoLoadLossReportListAsync(int mainId, string srNo);
        Task<IEnumerable<LoadLossReportDto>>            GetLoadLossReportAsync(int mainId, string srNo);
        Task<LoadLossTransformerDto?>                   GetLoadLossTransformerAsync(int mainId);
        Task<IEnumerable<TotalLossRemarkDto>>           GetTotalLossRemarkAsync(int mainId, string srNo);
        Task<TotalLossDataSet2Dto?>                      GetTotalLossDataSet2Async(int mainId);
        Task<IEnumerable<LoadLossReportDto>>            GetCalEffLoadLossAsync(int mainId, string srNo);
        Task<IEnumerable<CalEffRegulationDto>>          GetCalEffRegulationAsync(int mainId, string srNo);
        Task<IEnumerable<HighVoltageReportDto>>         GetHighVoltageReportAsync(int mainId, string srNo);
        Task<IEnumerable<HVTestResultDto>>              GetHVTestResultAsync(int mainId, string srNo);
        Task<IEnumerable<InducedOverVoltageReportDto>>  GetInducedOverVoltageReportAsync(int mainId, string srNo);
        Task<RptVecDataSet2Dto?>                         GetRptVecDataSet2Async(int mainId);
        Task<IEnumerable<TATReportDataSet1Dto>>          GetTATReportDataSet1Async(int mainId);
        Task<IEnumerable<TATReportDataSet2Dto>>          GetTATReportDataSet2Async(int mainId, string srNo);
        Task<IEnumerable<ReportHeaderDto>>               GetTATReportDataSet3Async();

        // Single Report New queries
        Task<CTpanelPrintDto?>                            GetCTPanelPrintAsync();
        Task<IEnumerable<TOrderTATReportDto>>             GetTOrderTATReportAsync(int mainId, string srNo);
        Task<IEnumerable<FreezeDataReportDto>>            GetFreezeDataReportAsync(int mainId, string srNo);
        Task<IEnumerable<GenerateULRnoDto>>               GetGenerateULRnoAsync(int mainId, string srNo);
        Task<IEnumerable<TOrderTATFullDto>>               GetTOrderTATFullAsync(int mainId, string srNo);
        Task<IEnumerable<OrderSampleDetailTATDto>>        GetOrderSampleDetailTATAsync(int mainId, string srNo);
        Task<IEnumerable<OrderTestDetailTATDto>>          GetOrderTestDetailTATAsync(int mainId, string srNo);
        Task<IEnumerable<SampleRemarkDto>>                GetSampleRemarkAsync(int mainId, string srNo);
        Task<IEnumerable<AllTestDiagramImagesDto>>        GetAllTestDiagramImagesAsync(int mainId, string srNo);

        // trt3 sub-report datasets
        Task<IEnumerable<Trt3DataSet1Dto>>  GetTrt3DataSet1Async(int mainId, int lotId, string srNo);
        Task<IEnumerable<Trt3DataSet5Dto>>  GetTrt3DataSet5Async(int mainId, string srNo);
        Task<Trt3ControlPanelDto?>          GetTrt3ControlPanelAsync();
        Task<IEnumerable<Trt3DataSet8Dto>>  GetTrt3DataSet8Async(int mainId);

        // resistcurveHeader report datasets
        // windings: optional winding filter (e.g. ["HV"], ["LV"], or ["HV","LV"] for a
        // combined cmbWinding selection like "HV/LV"). Null/empty = no filter (all windings),
        // which keeps existing callers that don't have a winding selector unaffected.
        Task<IEnumerable<ResistCurveDs1Dto>>  GetResistCurveDs1Async(string srNo, string phase, List<string>? windings = null);
        Task<IEnumerable<ResistCurveDs5Dto>>  GetResistCurveDs5Async(int mainId, string srNo, string phase, string llKey, List<string>? windings = null);
        Task<IEnumerable<ResistCurveDs10Dto>> GetResistCurveDs10Async(int mainId);

        // trt_detHeader report datasets
        Task<IEnumerable<TrtDetHeaderDs1Dto>>     GetTrtDetHeaderDs1Async(int mainId, int lotId, string srNo, string llKey);
        Task<TrtDetHeaderControlPanelDto?>         GetTrtDetHeaderControlPanelAsync();

        // subreport visibility counts
        Task<SubreportCountDto> GetSubreportCountsAsync(int mainId, int lotId, string srNo, string llKey, string phase);
    }
}

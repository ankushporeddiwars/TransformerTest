using Microsoft.Reporting.WinForms;
using Microsoft.Extensions.DependencyInjection;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;

namespace Transformer
{
    public partial class FrmReportSelection : MaterialSkin.Controls.MaterialForm
    {
        private readonly TransformerService _transformerService;
        private readonly LotService _lotService;
        private readonly ReportDataService _reportDataService;
        private readonly ITemperatureRiseTestRepository _trtRepo;
        private readonly ILogger _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        private bool _formLoaded = false;
        private string _selectedSerialNo = string.Empty;
        private string _selectedTestKey = string.Empty;
        private string _selectedPhase = string.Empty;
        private int _selectedMainId = 0;
        private int _selectedLotId = 0;

        private SubReportDataCache? _cache;

        public FrmReportSelection(
            TransformerService transformerService,
            LotService lotService,
            ReportDataService reportDataService,
            ITemperatureRiseTestRepository trtRepo,
            ILogger logger,
            IServiceScopeFactory scopeFactory = null)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _transformerService = transformerService;
            _lotService = lotService;
            _reportDataService = reportDataService;
            _trtRepo = trtRepo;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        private async void FrmReportSelection_Load(object sender, EventArgs e)
        {
            try
            {
                _formLoaded = false;
                lstSrNo.Items.Clear();

                var transformers = await _transformerService.GetAllAsync();
                var list = transformers.ToList();
                list.Insert(0, new Domain.Entities.TransformerTest { Id = 0, Make = "Select One" });
                cmbCustomer.DataSource = list;
                cmbCustomer.DisplayMember = "Make";
                cmbCustomer.ValueMember = "Id";

                if (GlobalState.BulkMainID > 0)
                    cmbCustomer.SelectedValue = GlobalState.BulkMainID;

                _formLoaded = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error on load", ex);
            }
        }

        private async void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_formLoaded) return;
            if (cmbCustomer.SelectedValue == null || cmbCustomer.Text == "Select One") return;
            if (!int.TryParse(cmbCustomer.SelectedValue.ToString(), out int mainId) || mainId == 0) return;

            try
            {
                lstSrNo.Items.Clear();
                cmbLot.Items.Clear();
                cmbLot.Enabled = false;
                _selectedLotId = 0;
                _selectedTestKey = string.Empty;
                _selectedPhase = string.Empty;

                var lots = (await _lotService.GetByMainIdAsync(mainId)).ToList();
                if (lots.Count == 0) return;

                cmbLot.Items.Add(new LotItem(0, "— Select Lot —"));
                foreach (var lot in lots)
                    cmbLot.Items.Add(new LotItem(lot.Id, lot.LotName));

                cmbLot.DisplayMember = "Display";
                cmbLot.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbLot.SelectedIndex = 0;
                cmbLot.Enabled = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error loading lots", ex);
            }
        }

        private async void cmbLot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_formLoaded) return;
            if (cmbLot.SelectedItem is not LotItem selected || selected.Id == 0) return;
            if (!int.TryParse(cmbCustomer.SelectedValue?.ToString(), out int mainId) || mainId == 0) return;

            try
            {
                lstSrNo.Items.Clear();
                _selectedLotId = selected.Id;
                _selectedTestKey = string.Empty;
                _selectedPhase = string.Empty;

                var lotTransformers = await _lotService.GetLotTransformersAsync(selected.Id);
                foreach (var lt in lotTransformers)
                    lstSrNo.Items.Add(lt.SerialNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error loading serial numbers for lot", ex);
            }
        }

        private sealed record LotItem(int Id, string Display);

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCustomer.Text == "Select One" || string.IsNullOrEmpty(cmbCustomer.Text))
                {
                    MessageBox.Show("Please select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lstSrNo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a serial number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _selectedMainId = Convert.ToInt32(cmbCustomer.SelectedValue);
                _selectedSerialNo = lstSrNo.SelectedItem.ToString()!;
                GlobalState.BulkMainID = _selectedMainId;
                GlobalState.LotId = _selectedLotId;

                await OpenTATReportAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error on print", ex);
                MessageBox.Show($"Error opening report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task OpenTATReportAsync()
        {
            string reportPath = Path.Combine(Application.StartupPath, "Reports", "TATReport.rdl");
            try
            {
                var ciTask = _reportDataService.GetCustomerInfoAsync(_selectedMainId, _selectedSerialNo);
                var rhTask = _reportDataService.GetReportHeadersAsync();
                var wrTask = _reportDataService.GetWindingResistanceReportAsync(_selectedMainId, _selectedSerialNo);
                var phaseTask = _reportDataService.GetWindingResistancePhaseAsync(_selectedMainId);
                var panelTask = _reportDataService.GetWindingResistancePanelAsync();
                var vrTask = _reportDataService.GetVoltageRatioReportAsync(_selectedMainId, _selectedSerialNo);
                var insTask = _reportDataService.GetInsulationReportAsync(_selectedMainId, _selectedSerialNo);
                var nllTask = _reportDataService.GetNoLoadLossReportAsync(_selectedMainId, _selectedSerialNo);
                var nllListTask = _reportDataService.GetNoLoadLossReportListAsync(_selectedMainId, _selectedSerialNo);
                var llTask = _reportDataService.GetLoadLossReportAsync(_selectedMainId, _selectedSerialNo);
                var llTTask = _reportDataService.GetLoadLossTransformerAsync(_selectedMainId);
                var tlrTask    = _reportDataService.GetTotalLossRemarkAsync(_selectedMainId, _selectedSerialNo);
                var tlrDs2Task = _reportDataService.GetTotalLossDataSet2Async(_selectedMainId);
                var ceTask = _reportDataService.GetCalEffLoadLossAsync(_selectedMainId, _selectedSerialNo);
                var cerTask = _reportDataService.GetCalEffRegulationAsync(_selectedMainId, _selectedSerialNo);
                var hvTask = _reportDataService.GetHighVoltageReportAsync(_selectedMainId, _selectedSerialNo);
                var hvRTask = _reportDataService.GetHVTestResultAsync(_selectedMainId, _selectedSerialNo);
                var iovTask = _reportDataService.GetInducedOverVoltageReportAsync(_selectedMainId, _selectedSerialNo);
                var rptVec2Task = _reportDataService.GetRptVecDataSet2Async(_selectedMainId);
                var tatDs1Task = _reportDataService.GetTATReportDataSet1Async(_selectedMainId);
                var tatDs2Task = _reportDataService.GetTATReportDataSet2Async(_selectedMainId, _selectedSerialNo);
                var tatDs3Task = _reportDataService.GetTATReportDataSet3Async();
                var tatDs4Task = _reportDataService.GetCTPanelPrintAsync();
                var tatDs5Task = _reportDataService.GetTOrderTATReportAsync(_selectedMainId, _selectedSerialNo);
                var tatDs6Task = _reportDataService.GetFreezeDataReportAsync(_selectedMainId, _selectedSerialNo);
                var tatDs7Task = _reportDataService.GetGenerateULRnoAsync(_selectedMainId, _selectedSerialNo);
                var orderSet1Task = _reportDataService.GetTOrderTATFullAsync(_selectedMainId, _selectedSerialNo);
                var sampleDetailTask = _reportDataService.GetOrderSampleDetailTATAsync(_selectedMainId, _selectedSerialNo);
                var testDetailTask = _reportDataService.GetOrderTestDetailTATAsync(_selectedMainId, _selectedSerialNo);
                var sampleRemarkTask = _reportDataService.GetSampleRemarkAsync(_selectedMainId, _selectedSerialNo);
                var trt3Ds1Task = _reportDataService.GetTrt3DataSet1Async(_selectedMainId, GlobalState.LotId, _selectedSerialNo);
                var trt3Ds5Task = _reportDataService.GetTrt3DataSet5Async(_selectedMainId, _selectedSerialNo);
                var trt3CpTask = _reportDataService.GetTrt3ControlPanelAsync();
                var trt3Ds8Task = _reportDataService.GetTrt3DataSet8Async(_selectedMainId);
                var diagramImagesTask = _reportDataService.GetAllTestDiagramImagesAsync(_selectedMainId, _selectedSerialNo);
                var rcDs1Task      = _reportDataService.GetResistCurveDs1Async(_selectedSerialNo, _selectedPhase);
                var rcDs5Task      = _reportDataService.GetResistCurveDs5Async(_selectedMainId, _selectedSerialNo, _selectedPhase, _selectedTestKey);
                var rcDs10Task     = _reportDataService.GetResistCurveDs10Async(_selectedMainId);
                var trtDetDs1Task  = _reportDataService.GetTrtDetHeaderDs1Async(_selectedMainId, _selectedLotId, _selectedSerialNo, _selectedTestKey);
                var trtDetCpTask   = _reportDataService.GetTrtDetHeaderControlPanelAsync();
                var subreportCountTask = _reportDataService.GetSubreportCountsAsync(_selectedMainId, _selectedLotId, _selectedSerialNo, _selectedTestKey, _selectedPhase);
                await Task.WhenAll(ciTask, rhTask, wrTask, phaseTask, panelTask, vrTask, insTask,
                                   nllTask, nllListTask, llTask, llTTask, tlrTask, tlrDs2Task, ceTask, cerTask,
                                   hvTask, hvRTask, iovTask, rptVec2Task, tatDs1Task, tatDs2Task, tatDs3Task,
                                   tatDs4Task, tatDs5Task, tatDs6Task, tatDs7Task,
                                   orderSet1Task, sampleDetailTask, testDetailTask, sampleRemarkTask,
                                   trt3Ds1Task, trt3Ds5Task, trt3CpTask, trt3Ds8Task, diagramImagesTask,
                                   rcDs1Task, rcDs5Task, rcDs10Task,
                                   trtDetDs1Task, trtDetCpTask, subreportCountTask);

                _cache = await LoadSubReportDataAsync(_selectedMainId, _selectedSerialNo);
                _cache.CustomerInfoDto = ciTask.Result.ToList();

                var reportHeaders = rhTask.Result.ToList();
                foreach (var rh in reportHeaders)
                {
                    rh.Logo1Path = ResolveLogoUri(rh.Logo1Data, rh.Logo1Path);
                    rh.Logo2Path = ResolveLogoUri(rh.Logo2Data, rh.Logo2Path);
                }
                _cache.ReportHeaders = reportHeaders;

                _cache.VoltageRatioDto = vrTask.Result.ToList();
                _cache.InsulationDto = insTask.Result.ToList();
                _cache.NoLoadLossDto = nllTask.Result.ToList();
                _cache.NoLoadLossListDto = nllListTask.Result.ToList();
                _cache.LoadLossDto = llTask.Result.ToList();
                _cache.LoadLossTransformer = llTTask.Result != null ? new[] { llTTask.Result }.ToList() : new();
                _cache.TotalLossRemark    = tlrTask.Result.ToList();
                _cache.TotalLossDataSet2  = tlrDs2Task.Result != null ? new[] { tlrDs2Task.Result }.ToList() : new();
                _cache.CalEffLoadLoss = ceTask.Result.ToList();
                _cache.CalEffRegulation = cerTask.Result.ToList();
                _cache.HighVoltageDto = hvTask.Result.ToList();
                _cache.HVTestResult = hvRTask.Result.ToList();
                _cache.InducedOverVoltageDto = iovTask.Result.ToList();
                _cache.WindingResistanceDto = wrTask.Result.ToList();
                _cache.RptVecDataSet2 = rptVec2Task.Result != null ? new[] { rptVec2Task.Result }.ToList() : new();
                _cache.PanelDto = panelTask.Result != null ? new[] { panelTask.Result }.ToList() : new();
                _cache.TATDataSet1 = tatDs1Task.Result.ToList();
                _cache.TATDataSet2 = tatDs2Task.Result.ToList();
                _cache.TATDataSet3 = tatDs3Task.Result.ToList();
                _cache.TATDataSet4 = tatDs4Task.Result != null ? new[] { tatDs4Task.Result }.ToList() : new();
                _cache.TATDataSet5 = tatDs5Task.Result.ToList();
                _cache.TATDataSet6 = tatDs6Task.Result.ToList();
                _cache.TATDataSet7 = tatDs7Task.Result.ToList();
                _cache.Order = orderSet1Task.Result.ToList();
                _cache.OrderSampleDetail = sampleDetailTask.Result.ToList();
                _cache.OrderTestDetail = testDetailTask.Result.ToList();
                _cache.SampleRemark = sampleRemarkTask.Result.ToList();
                _cache.PhaseDto = phaseTask.Result != null ? new[] { phaseTask.Result }.ToList() : new();
                _cache.Trt3DataSet1 = trt3Ds1Task.Result.ToList();
                _cache.Trt3DataSet5 = trt3Ds5Task.Result.ToList();
                _cache.Trt3ControlPanel = trt3CpTask.Result != null ? new[] { trt3CpTask.Result }.ToList() : new();
                _cache.Trt3DataSet8 = trt3Ds8Task.Result.ToList();
                _cache.DiagramImages = diagramImagesTask.Result.ToList();
                _cache.ResistCurveDs1 = rcDs1Task.Result.ToList();
                _cache.ResistCurveDs5 = rcDs5Task.Result.ToList();
                _cache.ResistCurveDs10 = rcDs10Task.Result.ToList();
                _cache.TrtDetDs1 = trtDetDs1Task.Result.ToList();
                _cache.TrtDetControlPanel = trtDetCpTask.Result != null
                                             ? new[] { trtDetCpTask.Result }.ToList()
                                             : new();
                _cache.SubreportCounts     = subreportCountTask.Result != null
                                             ? new[] { subreportCountTask.Result }.ToList()
                                             : new();

                var dataSources = new List<ReportDataSource>
                {
                    new ReportDataSource("DataSet1",           _cache.TATDataSet1),
                    new ReportDataSource("DataSet2",           _cache.TATDataSet2),
                    new ReportDataSource("DataSet3",           _cache.TATDataSet3),
                    new ReportDataSource("DataSet4",           _cache.TATDataSet4),
                    new ReportDataSource("DataSet5",           _cache.TATDataSet5),
                    new ReportDataSource("DataSet6",           _cache.TATDataSet6),
                    new ReportDataSource("DataSet7",           _cache.TATDataSet7),
                    new ReportDataSource("DS_SubreportCounts", _cache.SubreportCounts),
                };
                if (string.IsNullOrEmpty(_selectedPhase))
                    _selectedPhase = "0";

                if (string.IsNullOrEmpty(_selectedTestKey))
                    _selectedTestKey = "0";

                var parameters = new List<ReportParameter>
                {
                    new("mainid", _selectedMainId.ToString()),
                    new("srno",   _selectedSerialNo),
                    new("llkey",  _selectedTestKey),
                    new("lotid",  _selectedLotId.ToString()),
                    new("phase",  _selectedPhase),
                };

                var preview = new ReportPreviewForm(reportPath, dataSources, parameters);
                preview.LocalReport.SubreportProcessing += OnSubreportProcessing;
                preview.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: OpenTATReportAsync failed", ex);
                MessageBox.Show($"Error opening report: {ex.Message}", "Report Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnSubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            if (_cache == null) return;

            // e.ReportPath may be just the name or a full path — strip extension and path, ignore case
            string name = Path.GetFileNameWithoutExtension(e.ReportPath ?? "").Trim();
            bool Is(string s) => name.Equals(s, StringComparison.OrdinalIgnoreCase);

            if (false) { }   // anchor — real branches follow
            else if (Is("Order"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.Order));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.TATDataSet6));
            }
            else if (Is("Order_SampleDetails"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.OrderSampleDetail));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.OrderTestDetail));
                e.DataSources.Add(new ReportDataSource("DataSet3", _cache.SampleRemark));
            }
            else if (Is("RptLL"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.LoadLossDto));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.LoadLossTransformer));
            }
            else if (Is("RptSeperate"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.HighVoltageDto));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.HVTestResult));
                e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
            }
            else if (Is("RptCaleffregulation"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.CalEffLoadLoss));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.CalEffRegulation));
            }
            else if (Is("RptTotalLossRemark"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.TotalLossRemark));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.TotalLossDataSet2));
                e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
            }
            else if (Is("Customerinfo"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.CustomerInfoDto));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.ReportHeaders));
            }
            else if (Is("MWR"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.WindingResistanceDto));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.PhaseDto));
                e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
            }
            else if (Is("RptInducedSeperate"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.InducedOverVoltageDto));
                e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
            }
            else if (Is("RptInsu"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.InsulationDto));
                e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
            }
            else if (Is("RptNL") || Is("RptNoLoadLoss"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.NoLoadLossDto));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.PhaseDto));
                e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                e.DataSources.Add(new ReportDataSource("DataSet3", _cache.NoLoadLossListDto));
            }
            else if (Is("RptVec"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.VoltageRatioDto));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.RptVecDataSet2));
                e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
            }
            else if (Is("trt3"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.Trt3DataSet1));
                e.DataSources.Add(new ReportDataSource("DataSet2", _cache.DiagramImages));
                e.DataSources.Add(new ReportDataSource("DataSet5", _cache.Trt3DataSet5));
                e.DataSources.Add(new ReportDataSource("DataSetControlPanel", _cache.Trt3ControlPanel));
                e.DataSources.Add(new ReportDataSource("DataSet8", _cache.Trt3DataSet8));
            }
            else if (Is("AllTest_DiagramImages"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.DiagramImages));
            }
            else if (Is("resistcurve"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.ResistCurveDs1));
                e.DataSources.Add(new ReportDataSource("DataSet5", _cache.ResistCurveDs5));
                e.DataSources.Add(new ReportDataSource("DataSet10", _cache.ResistCurveDs10));
            }
            else if (Is("trt_det"))
            {
                e.DataSources.Add(new ReportDataSource("DataSet1", _cache.TrtDetDs1));
                e.DataSources.Add(new ReportDataSource("DataSetControlPanel", _cache.TrtDetControlPanel));
                e.DataSources.Add(new ReportDataSource("DataSet10", _cache.ResistCurveDs10));
            }
            else
            {
                _logger.LogWarning($"OnSubreportProcessing: unhandled ReportPath='{e.ReportPath}' → name='{name}'");
            }
            return;

        }

        private async Task<SubReportDataCache> LoadSubReportDataAsync(int mainId, string srNo)
        {
            using var scope = _scopeFactory.CreateScope();
            var testManager = scope.ServiceProvider.GetRequiredService<TestManager>();

            var testData = await testManager.LoadTestsByCompositeKeyAsync(mainId, 0, srNo);

            return new SubReportDataCache
            {
                WindingResistance = testData.WindingResistanceTests?.ToList() ?? new(),
                VoltageRatio = testData.VoltageRatioTests?.ToList() ?? new(),
                Insulation = testData.InsulationTests?.ToList() ?? new(),
                NoLoadLoss = testData.NoLoadLossTests?.ToList() ?? new(),
                LoadLoss = testData.LoadLossTests?.ToList() ?? new(),
                InducedOverVoltage = testData.InducedOverVoltageTests?.ToList() ?? new(),
                HighVoltage = testData.HighVoltageTests?.ToList() ?? new(),
            };
        }

        private async void lstSrNo_Click(object sender, EventArgs e)
        {
            if (lstSrNo.SelectedItem == null) return;
            try
            {
                string srNo = lstSrNo.SelectedItem.ToString()!;
                int mainId = Convert.ToInt32(cmbCustomer.SelectedValue);

                var tests = (await _trtRepo.GetByKeyAsync(mainId, _selectedLotId, srNo)).ToList();
                var keys = tests.Select(t => t.TestKey).Where(k => !string.IsNullOrEmpty(k)).Distinct().ToList();
                // Auto-select when only 0 or 1 option exists
                _selectedTestKey = keys.Count == 1 ? keys[0]! : string.Empty;
                var phases = (await _trtRepo.GetDistinctPhasesAsync(mainId, _selectedLotId, srNo, _selectedTestKey)).ToList();

                _selectedPhase = phases.Count == 1 ? phases[0] : string.Empty;

                // Show unified popup when either has multiple values
                if (keys.Count > 1 || phases.Count > 1)
                {
                    using var popup = new FrmTestKeySelect(keys, phases);
                    if (popup.ShowDialog(this) == DialogResult.OK)
                    {
                        if (keys.Count > 1) _selectedTestKey = popup.SelectedKey;
                        if (phases.Count > 1) _selectedPhase = popup.SelectedPhase;
                    }
                    else
                    {
                        _selectedTestKey = string.Empty;
                        _selectedPhase = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error loading test keys", ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        // Writes logo bytes to a temp file and returns a file:/// URI.
        // Falls back to converting the stored path if no bytes are present.
        private static string? ResolveLogoUri(byte[]? data, string? path)
        {
            if (data != null && data.Length > 0)
            {
                try
                {
                    string tmp = Path.Combine(Path.GetTempPath(), $"logo_{Guid.NewGuid():N}.png");
                    File.WriteAllBytes(tmp, data);
                    return new Uri(tmp).AbsoluteUri;
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
                return new Uri(path).AbsoluteUri;
            return path;
        }
    }

    internal class SubReportDataCache
    {
        public List<Applications.DTOs.CustomerInfoDto> CustomerInfoDto { get; set; } = new();
        public List<Applications.DTOs.ReportHeaderDto> ReportHeaders { get; set; } = new();
        public List<Applications.DTOs.VoltageRatioReportDto> VoltageRatioDto { get; set; } = new();
        public List<Applications.DTOs.InsulationReportDto> InsulationDto { get; set; } = new();
        public List<Applications.DTOs.NoLoadLossReportDto> NoLoadLossDto { get; set; } = new();
        public List<Applications.DTOs.NoLoadLossReportListDto> NoLoadLossListDto { get; set; } = new();
        public List<Applications.DTOs.LoadLossReportDto> LoadLossDto { get; set; } = new();
        public List<Applications.DTOs.LoadLossTransformerDto> LoadLossTransformer { get; set; } = new();
        public List<Applications.DTOs.TotalLossRemarkDto> TotalLossRemark { get; set; } = new();
        public List<Applications.DTOs.TotalLossDataSet2Dto> TotalLossDataSet2 { get; set; } = new();
        public List<Applications.DTOs.LoadLossReportDto> CalEffLoadLoss { get; set; } = new();
        public List<Applications.DTOs.CalEffRegulationDto> CalEffRegulation { get; set; } = new();
        public List<Applications.DTOs.HighVoltageReportDto> HighVoltageDto { get; set; } = new();
        public List<Applications.DTOs.HVTestResultDto> HVTestResult { get; set; } = new();
        public List<Applications.DTOs.InducedOverVoltageReportDto> InducedOverVoltageDto { get; set; } = new();
        public List<Applications.DTOs.RptVecDataSet2Dto> RptVecDataSet2 { get; set; } = new();
        public List<Applications.DTOs.WindingResistancePanelDto> PanelDto { get; set; } = new();
        public List<Applications.DTOs.TATReportDataSet1Dto> TATDataSet1 { get; set; } = new();
        public List<Applications.DTOs.TATReportDataSet2Dto> TATDataSet2 { get; set; } = new();
        public List<Applications.DTOs.ReportHeaderDto> TATDataSet3 { get; set; } = new();
        public List<Applications.DTOs.WindingResistanceReportDto> WindingResistanceDto { get; set; } = new();
        public List<Applications.DTOs.WindingResistancePhaseDto> PhaseDto { get; set; } = new();
        public List<Domain.Entities.WindingResistanceTest> WindingResistance { get; set; } = new();
        public List<Domain.Entities.VoltageRatioTest> VoltageRatio { get; set; } = new();
        public List<Domain.Entities.InsulationTest> Insulation { get; set; } = new();
        public List<Domain.Entities.NoLoadLossTest> NoLoadLoss { get; set; } = new();
        public List<Domain.Entities.LoadLossTest> LoadLoss { get; set; } = new();
        public List<Domain.Entities.InducedOverVoltageTest> InducedOverVoltage { get; set; } = new();
        public List<Domain.Entities.HighVoltageTest> HighVoltage { get; set; } = new();
        public List<Applications.DTOs.CTpanelPrintDto> TATDataSet4 { get; set; } = new();
        public List<Applications.DTOs.TOrderTATReportDto> TATDataSet5 { get; set; } = new();
        public List<Applications.DTOs.FreezeDataReportDto> TATDataSet6 { get; set; } = new();
        public List<Applications.DTOs.GenerateULRnoDto> TATDataSet7 { get; set; } = new();
        public List<Applications.DTOs.OrderSampleDetailTATDto> OrderSampleDetail { get; set; } = new();
        public List<Applications.DTOs.OrderTestDetailTATDto> OrderTestDetail { get; set; } = new();
        public List<Applications.DTOs.SampleRemarkDto> SampleRemark { get; set; } = new();
        public List<Applications.DTOs.TOrderTATFullDto> Order { get; set; } = new();
        public List<Applications.DTOs.AllTestDiagramImagesDto> DiagramImages { get; set; } = new();

        // trt3 sub-report
        public List<Applications.DTOs.Trt3DataSet1Dto> Trt3DataSet1 { get; set; } = new();
        public List<Applications.DTOs.Trt3DataSet5Dto> Trt3DataSet5 { get; set; } = new();
        public List<Applications.DTOs.Trt3ControlPanelDto> Trt3ControlPanel { get; set; } = new();
        public List<Applications.DTOs.Trt3DataSet8Dto> Trt3DataSet8 { get; set; } = new();

        // resistcurve sub-report
        public List<Applications.DTOs.ResistCurveDs1Dto> ResistCurveDs1 { get; set; } = new();
        public List<Applications.DTOs.ResistCurveDs5Dto> ResistCurveDs5 { get; set; } = new();
        public List<Applications.DTOs.ResistCurveDs10Dto> ResistCurveDs10 { get; set; } = new();

        // trt_det sub-report (DataSet10 is shared with resistcurve)
        public List<Applications.DTOs.TrtDetHeaderDs1Dto> TrtDetDs1 { get; set; } = new();
        public List<Applications.DTOs.TrtDetHeaderControlPanelDto> TrtDetControlPanel { get; set; } = new();

        // subreport visibility counts
        public List<Applications.DTOs.SubreportCountDto> SubreportCounts { get; set; } = new();
    }
}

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
        private readonly ILogger _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        private bool _formLoaded = false;
        private string _selectedSerialNo = string.Empty;
        private int _selectedMainId = 0;

        private SubReportDataCache? _cache;

        public FrmReportSelection(
            TransformerService transformerService,
            LotService lotService,
            ReportDataService reportDataService,
            ILogger logger,
            IServiceScopeFactory scopeFactory = null)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _transformerService = transformerService;
            _lotService = lotService;
            _reportDataService = reportDataService;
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
                var lotTransformers = await _lotService.GetLotTransformersByMainIdAsync(mainId);
                foreach (var item in lotTransformers)
                    lstSrNo.Items.Add(item.SerialNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error loading serial numbers", ex);
            }
        }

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
                var ciTask       = _reportDataService.GetCustomerInfoAsync(_selectedMainId, _selectedSerialNo);
                var rhTask       = _reportDataService.GetReportHeadersAsync();
                var wrTask       = _reportDataService.GetWindingResistanceReportAsync(_selectedMainId, _selectedSerialNo);
                var phaseTask    = _reportDataService.GetWindingResistancePhaseAsync(_selectedMainId);
                var panelTask    = _reportDataService.GetWindingResistancePanelAsync();
                var vrTask       = _reportDataService.GetVoltageRatioReportAsync(_selectedMainId, _selectedSerialNo);
                var insTask      = _reportDataService.GetInsulationReportAsync(_selectedMainId, _selectedSerialNo);
                var nllTask      = _reportDataService.GetNoLoadLossReportAsync(_selectedMainId, _selectedSerialNo);
                var nllListTask  = _reportDataService.GetNoLoadLossReportListAsync(_selectedMainId, _selectedSerialNo);
                var llTask       = _reportDataService.GetLoadLossReportAsync(_selectedMainId, _selectedSerialNo);
                var llTTask      = _reportDataService.GetLoadLossTransformerAsync(_selectedMainId);
                var tlrTask      = _reportDataService.GetTotalLossRemarkAsync(_selectedMainId, _selectedSerialNo);
                var ceTask       = _reportDataService.GetCalEffLoadLossAsync(_selectedMainId, _selectedSerialNo);
                var cerTask      = _reportDataService.GetCalEffRegulationAsync(_selectedMainId, _selectedSerialNo);
                var hvTask       = _reportDataService.GetHighVoltageReportAsync(_selectedMainId, _selectedSerialNo);
                var hvRTask      = _reportDataService.GetHVTestResultAsync(_selectedMainId, _selectedSerialNo);
                var iovTask      = _reportDataService.GetInducedOverVoltageReportAsync(_selectedMainId, _selectedSerialNo);
                var rptVec2Task  = _reportDataService.GetRptVecDataSet2Async(_selectedMainId);
                var tatDs1Task   = _reportDataService.GetTATReportDataSet1Async(_selectedMainId);
                var tatDs2Task   = _reportDataService.GetTATReportDataSet2Async(_selectedMainId, _selectedSerialNo);
                var tatDs3Task   = _reportDataService.GetTATReportDataSet3Async();
                var trt3Ds1Task  = _reportDataService.GetTrt3DataSet1Async(_selectedMainId, GlobalState.LotId, _selectedSerialNo);
                var trt3Ds5Task  = _reportDataService.GetTrt3DataSet5Async(_selectedMainId, _selectedSerialNo);
                var trt3CpTask   = _reportDataService.GetTrt3ControlPanelAsync();
                var trt3Ds8Task  = _reportDataService.GetTrt3DataSet8Async(_selectedMainId);

                await Task.WhenAll(ciTask, rhTask, wrTask, phaseTask, panelTask, vrTask, insTask,
                                   nllTask, nllListTask, llTask, llTTask, tlrTask, ceTask, cerTask,
                                   hvTask, hvRTask, iovTask, rptVec2Task, tatDs1Task, tatDs2Task, tatDs3Task,
                                   trt3Ds1Task, trt3Ds5Task, trt3CpTask, trt3Ds8Task);

                _cache = await LoadSubReportDataAsync(_selectedMainId, _selectedSerialNo);
                _cache.CustomerInfoDto = ciTask.Result.ToList();

                var reportHeaders = rhTask.Result.ToList();
                foreach (var rh in reportHeaders)
                {
                    rh.Logo1Path = ResolveLogoUri(rh.Logo1Data, rh.Logo1Path);
                    rh.Logo2Path = ResolveLogoUri(rh.Logo2Data, rh.Logo2Path);
                }
                _cache.ReportHeaders = reportHeaders;

                _cache.VoltageRatioDto       = vrTask.Result.ToList();
                _cache.InsulationDto         = insTask.Result.ToList();
                _cache.NoLoadLossDto         = nllTask.Result.ToList();
                _cache.NoLoadLossListDto     = nllListTask.Result.ToList();
                _cache.LoadLossDto           = llTask.Result.ToList();
                _cache.LoadLossTransformer   = llTTask.Result != null ? new[] { llTTask.Result }.ToList() : new();
                _cache.TotalLossRemark       = tlrTask.Result.ToList();
                _cache.CalEffLoadLoss        = ceTask.Result.ToList();
                _cache.CalEffRegulation      = cerTask.Result.ToList();
                _cache.HighVoltageDto        = hvTask.Result.ToList();
                _cache.HVTestResult          = hvRTask.Result.ToList();
                _cache.InducedOverVoltageDto = iovTask.Result.ToList();
                _cache.WindingResistanceDto  = wrTask.Result.ToList();
                _cache.RptVecDataSet2        = rptVec2Task.Result != null ? new[] { rptVec2Task.Result }.ToList() : new();
                _cache.PanelDto             = panelTask.Result != null ? new[] { panelTask.Result }.ToList() : new();
                _cache.TATDataSet1           = tatDs1Task.Result.ToList();
                _cache.TATDataSet2           = tatDs2Task.Result.ToList();
                _cache.TATDataSet3           = tatDs3Task.Result.ToList();
                _cache.PhaseDto             = phaseTask.Result != null ? new[] { phaseTask.Result }.ToList() : new();
                _cache.Trt3DataSet1          = trt3Ds1Task.Result.ToList();
                _cache.Trt3DataSet5          = trt3Ds5Task.Result.ToList();
                _cache.Trt3ControlPanel      = trt3CpTask.Result != null ? new[] { trt3CpTask.Result }.ToList() : new();
                _cache.Trt3DataSet8          = trt3Ds8Task.Result.ToList();

                var dataSources = new List<ReportDataSource>
                {
                    new ReportDataSource("DataSet1", _cache.TATDataSet1),
                    new ReportDataSource("DataSet2", _cache.TATDataSet2),
                    new ReportDataSource("DataSet3", _cache.TATDataSet3)
                };

                var parameters = new List<ReportParameter>
                {
                    new("mainid", _selectedMainId.ToString()),
                    new("srno",   _selectedSerialNo)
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

            string name = Path.GetFileNameWithoutExtension(e.ReportPath);
            switch (name)
            {
                case "RptLL":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.LoadLossDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.LoadLossTransformer));
                    break;

                case "RptSeperate":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.HighVoltageDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.HVTestResult));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptCaleffregulation":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.CalEffLoadLoss));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.CalEffRegulation));
                    break;

                case "RptTotalLossRemark":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.TotalLossRemark));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "Customerinfo":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.CustomerInfoDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.ReportHeaders));
                    break;

                case "MWR":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.WindingResistanceDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.PhaseDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptInducedSeperate":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.InducedOverVoltageDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptInsu":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.InsulationDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptNL":
                case "RptNoLoadLoss":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.NoLoadLossDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.PhaseDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    e.DataSources.Add(new ReportDataSource("DataSet3", _cache.NoLoadLossListDto));
                    break;

                //case "RptMagbal":
                case "RptVec":
                    //case "RptVectorSingle":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.VoltageRatioDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.RptVecDataSet2));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "trt3":
                    e.DataSources.Add(new ReportDataSource("DataSet1",          _cache.Trt3DataSet1));
                    e.DataSources.Add(new ReportDataSource("DataSet5",          _cache.Trt3DataSet5));
                    e.DataSources.Add(new ReportDataSource("DataSetControlPanel", _cache.Trt3ControlPanel));
                    e.DataSources.Add(new ReportDataSource("DataSet8",          _cache.Trt3DataSet8));
                    break;

                default:
                    _logger.LogWarning($"Unknown sub-report requested: {name}");
                    break;
            }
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
                string selectedSrNo = lstSrNo.SelectedItem.ToString()!;
                var lotTransformers = await _lotService.GetLotTransformersByMainIdAsync(GlobalState.BulkMainID);
                var record = lotTransformers.FirstOrDefault(lt => lt.SerialNumber == selectedSrNo);
                if (record == null) return;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error loading serial details", ex);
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

        // trt3 sub-report
        public List<Applications.DTOs.Trt3DataSet1Dto>     Trt3DataSet1     { get; set; } = new();
        public List<Applications.DTOs.Trt3DataSet5Dto>     Trt3DataSet5     { get; set; } = new();
        public List<Applications.DTOs.Trt3ControlPanelDto> Trt3ControlPanel { get; set; } = new();
        public List<Applications.DTOs.Trt3DataSet8Dto>     Trt3DataSet8     { get; set; } = new();
    }
}

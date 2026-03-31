using Microsoft.Extensions.DependencyInjection;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Infrastructure.Data;

namespace Transformer
{
    public partial class FrmReportSelection : Form
    {
        private readonly TransformerService _transformerService;
        private readonly LotService _lotService;
        private readonly ReportDataService _reportDataService;
        private readonly ILogger _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        private bool _formLoaded = false;
        private string _selectedSerialNo = string.Empty;
        private string _reportName = string.Empty;

        // Report settings
        private bool _showResult = false;
        private int _pageNoStart = 0;
        private int _pageNoTotal = 0;

        public FrmReportSelection(
            TransformerService transformerService,
            LotService lotService,
            ReportDataService reportDataService,
            ILogger logger,
            IServiceScopeFactory scopeFactory = null)
        {
            InitializeComponent();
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

                // Load manufacturers into combo
                var transformers = await _transformerService.GetAllAsync();
                var list = transformers.ToList();
                list.Insert(0, new Domain.Entities.TransformerTest { Id = 0, Make = "Select One" });
                cmbCustomer.DataSource = list;
                cmbCustomer.DisplayMember = "Make";
                cmbCustomer.ValueMember = "Id";

                // Pre-select current customer if set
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCustomer.Text == "Select One" || string.IsNullOrEmpty(cmbCustomer.Text))
                {
                    MessageBox.Show("Please select customer from list.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCustomer.Focus();
                    return;
                }

                GlobalState.BulkMainID = Convert.ToInt32(cmbCustomer.SelectedValue);

                if (lstSrNo.SelectedItem == null)
                {
                    MessageBox.Show("Please select serial number from list.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Please select Print Report.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
                _selectedSerialNo = lstSrNo.SelectedItem.ToString();
                _reportName = "SingleReport";


                _ = OpenReportPreviewAsync();
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error on print", ex);
            }
        }

        private async Task OpenReportPreviewAsync()
        {
            try
            {
                string reportPath = Path.Combine(Application.StartupPath, "Reports", $"{_reportName}.rdlc");

                var data = await _reportDataService.GetWindingResistanceReportAsync(
                    GlobalState.BulkMainID, _selectedSerialNo);

                var dataSources = new List<Microsoft.Reporting.WinForms.ReportDataSource>
                {
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "WindingResistanceDataSet", data.ToList())
                };

                var parameters = new List<Microsoft.Reporting.WinForms.ReportParameter>
                {
                    new("MainID",      GlobalState.BulkMainID.ToString()),
                    new("SerialNo",    _selectedSerialNo)
                };

                var preview = new ReportPreviewForm(reportPath, dataSources, parameters);
                preview.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error opening report preview", ex);
            }
        }

        private async void lstSrNo_Click(object sender, EventArgs e)
        {
            if (lstSrNo.SelectedItem == null) return;

            try
            {
                string selectedSrNo = lstSrNo.SelectedItem.ToString();

                // Load dielectric test result for selected serial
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

    }
}

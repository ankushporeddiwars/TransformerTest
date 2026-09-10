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

        // Customer intelligent-search box (mirrors txtManufacturer in TransformerTestingForm):
        // a plain TextBox + dropdown button + floating filtered ListBox, in place of a
        // DropDownList ComboBox that only supports picking, not typing to search.
        private List<Domain.Entities.TransformerTest> _allCustomers = new();
        private Domain.Entities.TransformerTest? _selectedCustomer;
        private Panel? pnlCustomerSuggest;
        private ListBox? lstCustomerSuggest;
        private Button? btnCustomerDropdown;
        private bool _suppressCustomerHide = false;
        private IMessageFilter? _customerOutsideFilter;
        private int _customerHoverIndex = -1;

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
            InitializeCustomerSearchBox();
        }

        private async void FrmReportSelection_Load(object sender, EventArgs e)
        {
            try
            {
                _formLoaded = false;
                lstSrNo.Items.Clear();

                var transformers = await _transformerService.GetAllAsync();
                _allCustomers = transformers.ToList();

                // Restore the previously selected customer (if any) without cascading into the
                // lot-loading logic below — matches the original ComboBox restore, which set
                // SelectedValue while _formLoaded was still false.
                _selectedCustomer = null;
                txtCustomer.Text = "Select One";
                txtCustomer.ForeColor = Color.Silver;
                if (GlobalState.BulkMainID > 0)
                {
                    var match = _allCustomers.FirstOrDefault(c => c.Id == GlobalState.BulkMainID);
                    if (match != null)
                    {
                        _selectedCustomer = match;
                        txtCustomer.Text = match.Make ?? "";
                        txtCustomer.ForeColor = Color.Black;
                    }
                }

                _formLoaded = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmReportSelection: Error on load", ex);
            }
        }

        private async Task OnCustomerSelectedAsync()
        {
            if (_selectedCustomer == null || _selectedCustomer.Id == 0) return;
            int mainId = _selectedCustomer.Id;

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

        // ── Customer intelligent search box ─────────────────────────────────
        // Same TextBox + dropdown-button + floating filtered ListBox pattern as
        // txtManufacturer in TransformerTestingForm (see InitializeManufacturerDropdown
        // there); reuses that form's ManufacturerOutsideClickFilter for click-outside-to-close
        // since it's just a generic "hide this panel on an outside click" filter.
        private void InitializeCustomerSearchBox()
        {
            lstCustomerSuggest = new ListBox
            {
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F),
                IntegralHeight = false,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 22
            };
            lstCustomerSuggest.DrawItem += LstCustomerSuggest_DrawItem;
            lstCustomerSuggest.MouseMove += (s, e) =>
            {
                int idx = lstCustomerSuggest.IndexFromPoint(e.Location);
                if (idx != _customerHoverIndex)
                {
                    _customerHoverIndex = idx;
                    lstCustomerSuggest.Invalidate();
                }
            };
            lstCustomerSuggest.MouseLeave += (s, e) =>
            {
                if (_customerHoverIndex != -1)
                {
                    _customerHoverIndex = -1;
                    lstCustomerSuggest.Invalidate();
                }
            };

            pnlCustomerSuggest = new Panel
            {
                Visible = false,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(0)
            };
            pnlCustomerSuggest.Controls.Add(lstCustomerSuggest);
            Controls.Add(pnlCustomerSuggest);
            pnlCustomerSuggest.BringToFront();

            txtCustomer.ForeColor = Color.Silver;   // placeholder colour

            // Dropdown arrow button — sits flush at the right edge of txtCustomer inside grpCustomer
            const int arrowW = 20;
            txtCustomer.Width -= arrowW;

            btnCustomerDropdown = new Button
            {
                Text = "▼",
                Font = new Font("Segoe UI", 7F),
                Size = new Size(arrowW, txtCustomer.Height),
                Location = new Point(txtCustomer.Right, txtCustomer.Top),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnCustomerDropdown.FlatAppearance.BorderSize = 1;
            txtCustomer.Parent.Controls.Add(btnCustomerDropdown);
            btnCustomerDropdown.BringToFront();

            btnCustomerDropdown.Click += (s, e) =>
            {
                if (pnlCustomerSuggest.Visible)
                {
                    HideCustomerPanel();
                    return;
                }
                // Suppress the Leave-triggered hide that fires just before this Click
                _suppressCustomerHide = true;
                ShowAllCustomers();
                txtCustomer.TextChanged -= TxtCustomer_TextChanged;
                txtCustomer.Focus();
                txtCustomer.TextChanged += TxtCustomer_TextChanged;
            };

            // Placeholder behaviour
            txtCustomer.Enter += (s, e) =>
            {
                if (txtCustomer.Text == "Select One")
                {
                    txtCustomer.Text = "";
                    txtCustomer.ForeColor = Color.Black;
                }
            };

            txtCustomer.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtCustomer.Text))
                {
                    txtCustomer.Text = "Select One";
                    txtCustomer.ForeColor = Color.Silver;
                }
                // Delay so a ListBox click can register before we hide.
                // Arrow-button click sets _suppressCustomerHide to prevent racing hide.
                Task.Delay(200).ContinueWith(_ =>
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    try
                    {
                        Invoke(() =>
                        {
                            if (_suppressCustomerHide) { _suppressCustomerHide = false; return; }
                            HideCustomerPanel();
                        });
                    }
                    catch (ObjectDisposedException) { }
                    catch (InvalidOperationException) { }
                });
            };

            txtCustomer.TextChanged += TxtCustomer_TextChanged;
            txtCustomer.KeyDown += TxtCustomer_KeyDown;
            lstCustomerSuggest.MouseDown += LstCustomerSuggest_MouseDown;
            lstCustomerSuggest.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && lstCustomerSuggest.SelectedItem is Domain.Entities.TransformerTest c)
                    SelectCustomer(c);
            };
        }

        private void ShowAllCustomers()
        {
            if (_allCustomers.Count == 0) return;

            lstCustomerSuggest!.DataSource = null;
            lstCustomerSuggest.DataSource = _allCustomers;
            lstCustomerSuggest.DisplayMember = "Make";
            lstCustomerSuggest.ValueMember = "Id";

            if (_selectedCustomer != null)
            {
                var match = _allCustomers.FirstOrDefault(c => c.Id == _selectedCustomer.Id);
                if (match != null) lstCustomerSuggest.SelectedItem = match;
            }

            PositionAndShowCustomerSuggestPanel(_allCustomers.Count);
        }

        private void TxtCustomer_TextChanged(object sender, EventArgs e)
        {
            string search = txtCustomer.Text.Trim();

            if (string.IsNullOrEmpty(search) || _allCustomers.Count == 0)
            {
                HideCustomerPanel();
                return;
            }

            var filtered = _allCustomers
                .Where(c => c.Make != null && c.Make.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (filtered.Count == 0)
            {
                HideCustomerPanel();
                return;
            }

            lstCustomerSuggest!.DataSource = null;
            lstCustomerSuggest.DataSource = filtered;
            lstCustomerSuggest.DisplayMember = "Make";
            lstCustomerSuggest.ValueMember = "Id";

            PositionAndShowCustomerSuggestPanel(filtered.Count);
        }

        private void HideCustomerPanel()
        {
            if (pnlCustomerSuggest == null) return;
            pnlCustomerSuggest.Visible = false;
            lstCustomerSuggest!.Visible = false;
            if (_customerOutsideFilter != null)
            {
                Application.RemoveMessageFilter(_customerOutsideFilter);
                _customerOutsideFilter = null;
            }
        }

        private void PositionAndShowCustomerSuggestPanel(int itemCount)
        {
            int totalWidth = txtCustomer.Width + (btnCustomerDropdown?.Width ?? 0);

            Point screenPos = txtCustomer.PointToScreen(Point.Empty);
            Point formPos = PointToClient(screenPos);

            int dropHeight = Math.Min(itemCount * (lstCustomerSuggest!.ItemHeight + 2) + 4, 200);
            lstCustomerSuggest.Size = new Size(totalWidth, dropHeight);
            pnlCustomerSuggest!.Size = lstCustomerSuggest.Size;
            pnlCustomerSuggest.Location = new Point(formPos.X, formPos.Y + txtCustomer.Height);
            lstCustomerSuggest.Location = Point.Empty;

            pnlCustomerSuggest.Visible = true;
            lstCustomerSuggest.Visible = true;
            pnlCustomerSuggest.BringToFront();

            // Install a global message filter so any click outside the dropdown hides it
            if (_customerOutsideFilter == null)
            {
                _customerOutsideFilter = new ManufacturerOutsideClickFilter(
                    hidePanel: HideCustomerPanel,
                    inside: pt =>
                        txtCustomer.RectangleToScreen(txtCustomer.ClientRectangle).Contains(pt) ||
                        btnCustomerDropdown!.RectangleToScreen(btnCustomerDropdown.ClientRectangle).Contains(pt) ||
                        pnlCustomerSuggest.RectangleToScreen(pnlCustomerSuggest.ClientRectangle).Contains(pt)
                );
                Application.AddMessageFilter(_customerOutsideFilter);
            }
        }

        private void TxtCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (lstCustomerSuggest is not { Visible: true }) return;

            if (e.KeyCode == Keys.Down)
            {
                lstCustomerSuggest.Focus();
                if (lstCustomerSuggest.Items.Count > 0)
                    lstCustomerSuggest.SelectedIndex = 0;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                HideCustomerPanel();
                e.Handled = true;
            }
        }

        private void LstCustomerSuggest_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (lstCustomerSuggest == null || e.Index < 0 || e.Index >= lstCustomerSuggest.Items.Count) return;

            bool isHovered = e.Index == _customerHoverIndex;
            bool isSelected = (e.State & DrawItemState.Selected) != 0;

            Color backColor = isHovered ? Color.FromArgb(0, 120, 215)
                            : isSelected ? Color.FromArgb(0, 96, 180)
                            : Color.White;
            Color foreColor = (isHovered || isSelected) ? Color.White : Color.Black;

            using var backBrush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(backBrush, e.Bounds);

            string text = lstCustomerSuggest.Items[e.Index] is Domain.Entities.TransformerTest c ? (c.Make ?? "") : "";
            TextRenderer.DrawText(e.Graphics, text, e.Font, e.Bounds,
                foreColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding
                          | TextFormatFlags.SingleLine);
        }

        private void LstCustomerSuggest_MouseDown(object sender, MouseEventArgs e)
        {
            int index = lstCustomerSuggest!.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches && lstCustomerSuggest.Items[index] is Domain.Entities.TransformerTest c)
                SelectCustomer(c);
        }

        private async void SelectCustomer(Domain.Entities.TransformerTest c)
        {
            _selectedCustomer = c;
            txtCustomer.TextChanged -= TxtCustomer_TextChanged;
            txtCustomer.Text = c.Make ?? "";
            txtCustomer.ForeColor = Color.Black;
            txtCustomer.TextChanged += TxtCustomer_TextChanged;

            HideCustomerPanel();
            txtCustomer.Focus();

            await OnCustomerSelectedAsync();
        }

        private async void cmbLot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_formLoaded) return;
            if (cmbLot.SelectedItem is not LotItem selected || selected.Id == 0) return;
            if (_selectedCustomer == null || _selectedCustomer.Id == 0) return;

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
                if (_selectedCustomer == null || _selectedCustomer.Id == 0)
                {
                    MessageBox.Show("Please select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lstSrNo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a serial number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _selectedMainId = _selectedCustomer.Id;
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
                int mainId = _selectedCustomer?.Id ?? 0;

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

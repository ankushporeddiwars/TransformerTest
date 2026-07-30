using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.Extensions.DependencyInjection;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Repositories;

namespace Transformer
{
    /// <summary>
    /// ViewTransformer - Complete CRUD Implementation for TransformerTest Entity
    /// 
    /// Features:
    /// - CREATE: Add new transformer test records
    /// - READ: Load and display transformer data from database
    /// - UPDATE: Edit existing transformer test records
    /// - DELETE: Remove transformer test records (via context menu)
    /// - Data Binding: cmbTransformers dropdown populated from TransformerTest entity
    /// - Form Validation: Ensures data integrity before saving
    /// - Error Handling: Comprehensive error handling with user feedback
    /// - Logging: All operations are logged for debugging
    /// 
    /// Usage:
    /// 1. Select transformer from dropdown to view data
    /// 2. Click 'New' to create new transformer
    /// 3. Click 'Edit' to modify existing transformer
    /// 4. Click 'Save' to persist changes
    /// 5. Right-click dropdown to delete transformer
    /// </summary>
    public partial class ViewTransformer : MaterialForm
    {
        private readonly TransformerService _transformerService;
        private readonly LotService _lotService;
        private readonly TestManager _testManager;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger _logger;
        private TransformerTest _currentTransformer;
        private BulkMainDetailDto _currentBulkDetail;
        private bool _isEditMode = false;
        private bool _isLoading = false;
        private int _currentLotId = 0;
        private string _currentSerialNumber = string.Empty;

        // IDs of loaded test entities — 0 means no record exists yet (insert), >0 means update
        private int _wrId = 0, _vrId = 0, _irId = 0, _nlId = 0, _llId = 0, _llId2 = 0, _iovId = 0, _hvId = 0;

        public ViewTransformer(TransformerService transformerService, LotService lotService,
            TestManager testManager, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            SetupMaterialDesign();
            _transformerService = transformerService;
            _lotService         = lotService;
            _testManager        = testManager;
            _serviceProvider    = serviceProvider;
            _logger = new Transformer.Infrastructure.Services.FileLogger();
            _logger.LogInfo("ViewTransformer initialized");
            SetupEventHandlers();
        }

        private void SetupMaterialDesign()
        {
            var manager = MaterialSkinManager.Instance;
            manager.AddFormToManage(this);
            manager.Theme = MaterialSkinManager.Themes.LIGHT;
            manager.ColorScheme = new ColorScheme(
                Primary.Green600, Primary.Green700,
                Primary.Green200, Accent.Green200,
                TextShade.WHITE
            );

            // Title bar buttons — plain Buttons so BackColor is respected
            const int btnH = 26, btnW = 96, btnY0 = 10, gap = 6;

            Button MakeTitleBtn(string text, Color back) => new Button
            {
                Text = text,
                Size = new Size(btnW, btnH),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                UseVisualStyleBackColor = false,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.Transparent }
            };

            var hNew   = MakeTitleBtn("➕ New",   Color.FromArgb(16, 185, 129));
            var hEdit  = MakeTitleBtn("✏ Edit",   Color.FromArgb(255, 152, 0));
            var hSave  = MakeTitleBtn("💾 Save",   Color.FromArgb(67, 160, 71));
            var hClose = MakeTitleBtn("✖ Close",  Color.FromArgb(244, 67, 54));

            hNew.Click   += (s, e) => BtnNew_Click(s, e);
            hEdit.Click  += (s, e) => BtnEdit_Click(s, e);
            hSave.Click  += (s, e) => BtnSave_Click(s, e);
            hClose.Click += (s, e) => BtnClose_Click(s, e);

            void LayoutTitleBtns()
            {
                int x = this.ClientSize.Width - 100 - gap;
                foreach (var b in new Control[] { hClose, hSave, hEdit, hNew })
                {
                    x -= b.Width;
                    b.Location = new Point(x, 20);
                    x -= gap;
                }
            }

            this.Controls.AddRange(new Control[] { hNew, hEdit, hSave, hClose });
            foreach (var b in new Control[] { hNew, hEdit, hSave, hClose })
                b.BringToFront();
            this.Resize += (s, e) => LayoutTitleBtns();
            LayoutTitleBtns();
        }

        private void SetupEventHandlers()
        {
            btnNew.Click   += BtnNew_Click;
            btnEdit.Click  += BtnEdit_Click;
            btnSave.Click  += BtnSave_Click;
            btnClose.Click += BtnClose_Click;
            cmbTransformers.SelectedIndexChanged += CmbTransformers_SelectedIndexChanged;
            cmbSerialNo.SelectedIndexChanged     += CmbSerialNo_SelectedIndexChanged;

            var contextMenu = new ContextMenuStrip();
            var deleteItem  = contextMenu.Items.Add("🗑️ Delete Transformer");
            deleteItem.Click += DeleteItem_Click;
            cmbTransformers.ContextMenuStrip = contextMenu;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SetInputBackColorRecursive(this);
        }

        private static void SetInputBackColorRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RichTextBox)
                    c.BackColor = Color.White;
                if (c.HasChildren) SetInputBackColorRecursive(c);
            }
        }

        // Shows a whole number without a trailing ".0000" (decimal columns like
        // InducedOverVoltageTest.Time carry stored scale even for round values) while still
        // preserving genuinely fractional values.
        private static string FormatDecimalTrimmed(decimal value) =>
            value == decimal.Truncate(value) ? ((int)value).ToString() : value.ToString("0.####");

        private static void ApplyRowStyle(DataGridView dgv)
        {
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.RowTemplate.Height = 32;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                r.Height = 32;
                r.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private async void ModernMainForm_Load(object sender, EventArgs e)
        {
            if (_isLoading) return; // Exit if already running

            try
            {
                _isLoading = true;
                await LoadTransformersAsync();
                SetFormMode(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("ViewTransformer: Error loading data", ex);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task LoadTransformersAsync()
        {
            try
            {
                //dgvVoltageRatio.Rows.Add();
                dgvVoltageRatio.AllowUserToAddRows = false;
                dgvVoltageRatio.Columns[0].Width = label12.Width;
                dgvVoltageRatio.Columns[1].Width = label14.Width;
                dgvVoltageRatio.Columns[2].Width = label13.Width;
                dgvVoltageRatio.Columns[3].Width = label16.Width;
                dgvVoltageRatio.ScrollBars = ScrollBars.None;

                var temp = txtTemprature.Text;
                //
                lblResistance.Text = $"Avg Resi. @{temp} °C";
                dgvWindingResistance.AllowUserToAddRows = false;
                dgvWindingResistance.Columns[0].Width = label1.Width;
                dgvWindingResistance.Columns[1].Width = label2.Width;
                dgvWindingResistance.Columns[2].Width = label6.Width;
                dgvWindingResistance.Columns[3].Width = label11.Width;
                dgvWindingResistance.Columns[4].Width = lblResistance.Width;
                dgvWindingResistance.Columns[5].Width = label10.Width;
                dgvWindingResistance.ScrollBars = ScrollBars.None;

                lblLVmilliohms.Text = $"Avg Resi. @{temp} °C";
                dgvWindingLV.AllowUserToAddRows = false;
                dgvWindingLV.Columns[0].Width = label17.Width;
                dgvWindingLV.Columns[1].Width = label20.Width;
                dgvWindingLV.Columns[2].Width = label23.Width;
                dgvWindingLV.Columns[3].Width = label24.Width;
                dgvWindingLV.Columns[4].Width = lblLVmilliohms.Width;
                dgvWindingLV.Columns[5].Width = label21.Width;
                dgvWindingLV.ScrollBars = ScrollBars.None;


                dgvInsulationRes.AllowUserToAddRows = false;
                dgvInsulationRes.Columns[0].Width = label25.Width;
                dgvInsulationRes.Columns[1].Width = label26.Width;
                dgvInsulationRes.Columns[2].Width = label28.Width;
                dgvInsulationRes.Columns[3].Width = label29.Width;
                dgvInsulationRes.ScrollBars = ScrollBars.None;

                var vectorWidth = label30.Width;
                dgvVectorVoltage.AllowUserToAddRows = false;
                dgvVectorVoltage.Columns[0].Width = vectorWidth;
                dgvVectorVoltage.Columns[1].Width = vectorWidth;
                dgvVectorVoltage.Columns[2].Width = vectorWidth;
                dgvVectorVoltage.Columns[3].Width = vectorWidth;
                dgvVectorVoltage.Columns[4].Width = vectorWidth;
                dgvVectorVoltage.Columns[5].Width = vectorWidth;
                dgvVectorVoltage.Columns[6].Width = vectorWidth;
                dgvVectorVoltage.Columns[7].Width = vectorWidth;
                dgvVectorVoltage.Columns[8].Width = vectorWidth;
                dgvVectorVoltage.ScrollBars = ScrollBars.None;

                var noLoadLossWidth = label44.Width;
                dgvNoLoadLoss.AllowUserToAddRows = false;
                dgvNoLoadLoss.Columns[0].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[1].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[2].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[3].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[4].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[5].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[6].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[7].Width = noLoadLossWidth;
                dgvNoLoadLoss.Columns[8].Width = noLoadLossWidth;
                dgvNoLoadLoss.ScrollBars = ScrollBars.None;

                dgvLoadLoss.AllowUserToAddRows = false;
                dgvLoadLoss.Columns[0].Width = label63.Width;  // TAP
                dgvLoadLoss.Columns[1].Width = label58.Width;  // Temp
                dgvLoadLoss.Columns[2].Width = label56.Width;  // V
                dgvLoadLoss.Columns[3].Width = label64.Width;  // I1
                dgvLoadLoss.Columns[4].Width = label57.Width;  // I2
                dgvLoadLoss.Columns[5].Width = label62.Width;  // I3
                dgvLoadLoss.Columns[6].Width = label61.Width;  // W1
                dgvLoadLoss.Columns[7].Width = label60.Width;  // W2
                dgvLoadLoss.Columns[8].Width = label59.Width;  // W3
                dgvLoadLoss.ScrollBars = ScrollBars.None;


                _logger.LogInfo("Loading transformers into dropdown");

                // Show loading state
                cmbTransformers.Enabled = false;
                cmbTransformers.Text = "Loading...";

                var transformers = await _transformerService.GetAllAsync();
                var transformerList = transformers.ToList();
                transformerList.Insert(0, new TransformerTest { Id = 0, Make = "Select One" });

                cmbTransformers.DataSource = null;
                cmbTransformers.DisplayMember = "Make";
                cmbTransformers.ValueMember = "Id";
                cmbTransformers.DataSource = transformerList;

                if (cmbTransformers.Items.Count > 0)
                {
                    cmbTransformers.SelectedIndex = 0;
                }
                else
                {
                    cmbTransformers.Text = "No transformers found";
                }

                cmbTransformers.Enabled = true;
                _logger.LogInfo($"Loaded {transformers.Count()} transformers");
            }
            catch (Exception ex)
            {
                cmbTransformers.Enabled = true;
                cmbTransformers.Text = "Error loading data";
                _logger.LogError("ViewTransformer: Error loading transformers", ex);
            }
        }

        private async void CmbTransformers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTransformers.SelectedValue == null || cmbTransformers.Text == "Select One") return;
            if (!int.TryParse(cmbTransformers.SelectedValue.ToString(), out int transformerId) || transformerId == 0) return;

            _currentTransformer = await _transformerService.GetByIdAsync(transformerId);
            btnEdit.Enabled = _currentTransformer != null && _currentTransformer.Id > 0;

            // Load serial numbers for this transformer
            await LoadSerialNumbersAsync(transformerId);
        }

        private async Task LoadSerialNumbersAsync(int transformerId)
        {
            try
            {
                cmbSerialNo.SelectedIndexChanged -= CmbSerialNo_SelectedIndexChanged;
                cmbSerialNo.DataSource = null;
                ClearFormFields();

                var lots = await _lotService.GetByMainIdAsync(transformerId);
                var serials = new List<LotTransformerDto> { new LotTransformerDto { Id = 0, SerialNumber = "Select One" } };

                foreach (var lot in lots)
                {
                    var lotTransformers = await _lotService.GetLotTransformersAsync(lot.Id);
                    foreach (var lt in lotTransformers)
                    {
                        serials.Add(new LotTransformerDto { Id = lt.LotId, SerialNumber = lt.SerialNumber });
                        _currentLotId = lt.LotId;
                    }
                }

                cmbSerialNo.DisplayMember = "SerialNumber";
                cmbSerialNo.ValueMember   = "Id";
                cmbSerialNo.DataSource    = serials;
                cmbSerialNo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                _logger.LogError("ViewTransformer: LoadSerialNumbersAsync failed", ex);
            }
            finally
            {
                cmbSerialNo.SelectedIndexChanged += CmbSerialNo_SelectedIndexChanged;
            }
        }

        private async void CmbSerialNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSerialNo.SelectedItem is not LotTransformerDto selected || selected.Id == 0) return;
            _currentSerialNumber = selected.SerialNumber;
            _currentLotId        = selected.Id;
            await LoadTestDataAsync();
        }

        private async Task LoadTestDataAsync()
        {
            try
            {
                if (_currentTransformer == null || _currentLotId == 0 || string.IsNullOrEmpty(_currentSerialNumber)) return;

                var testData = await _testManager.LoadTestsByCompositeKeyAsync(
                    _currentTransformer.Id, _currentLotId, _currentSerialNumber);

                try { _currentBulkDetail = await _transformerService.GetBulkMainDetailAsync(_currentTransformer.Id, _currentSerialNumber); }
                catch { _currentBulkDetail = null; }

                ClearFormFields();
                await ResolveWindingDescriptionsAsync(testData);

                PopulateFormFields(_currentTransformer);
                PopulateGrids(testData, _currentBulkDetail);
            }
            catch (Exception ex)
            {
                _logger.LogError("ViewTransformer: LoadTestDataAsync failed", ex);
            }
        }

        private string   _hvTestTime          = "";
        private string   _hvNarrativeTemplate = "";
        private string   _lvNarrativeTemplate = "";
        private decimal? _hvLoadedTestVoltage  = null;
        private int?     _hvLoadedTestDuration = null;

        // Master-table IDs (saved to DB) and resolved display strings (shown in textboxes)
        private int?   _nlPtrId   = null; private string _nlPtrStr  = "";
        private int?   _nlCtrId   = null; private string _nlCtrStr  = "";
        private int?   _llPtrId   = null; private string _llPtrStr  = "";
        private int?   _llCtrId   = null; private string _llCtrStr  = "";
        private int?   _iovPtrId  = null; private string _iovPtrStr = "";
        private int?   _iovCtrId  = null; private string _iovCtrStr = "";

        private async Task ResolveWindingDescriptionsAsync(TestData testData = null)
        {
            if (_currentTransformer == null) return;
            if (_currentBulkDetail == null) _currentBulkDetail = new BulkMainDetailDto();

            _hvTestTime = "";
            _nlPtrStr = ""; _nlCtrStr = "";
            _llPtrStr = ""; _llCtrStr = "";
            _iovPtrStr = ""; _iovCtrStr = "";

            try
            {
                var mds = _serviceProvider.GetRequiredService<MasterDataService>();

                if (_currentTransformer.WindingPrimary != 0)
                    _currentBulkDetail.win_descg1 = await mds.GetMasterValueById(_currentTransformer.WindingPrimary);

                if (_currentTransformer.WindingSecondary != 0)
                    _currentBulkDetail.win_descg2 = await mds.GetMasterValueById(_currentTransformer.WindingSecondary);

                if (_currentTransformer.TimeVoltageTest != 0)
                    _hvTestTime = await mds.GetMasterValueById(_currentTransformer.TimeVoltageTest);

                // Determine IDs — test-entity value takes priority over transformer design value
                var nl  = testData?.NoLoadLossTests?.FirstOrDefault();
                var ll  = testData?.LoadLossTests?.OrderBy(l => l.Percentage50_100).FirstOrDefault();
                var iov = testData?.InducedOverVoltageTests?.FirstOrDefault();

                _nlPtrId  = nl?.PTRatio  ?? _currentTransformer.PTRatio;
                _nlCtrId  = nl?.CTRatio  ?? _currentTransformer.CTRatio;
                _llPtrId  = ll?.PTRatio  ?? (_currentTransformer.PTRatioLoadLoss != 0 ? _currentTransformer.PTRatioLoadLoss : (int?)null);
                _llCtrId  = ll?.CTRatio  ?? (_currentTransformer.CTRatioLoadLoss != 0 ? _currentTransformer.CTRatioLoadLoss : (int?)null);
                _iovPtrId = iov?.PTRatio ?? (_currentTransformer.PTRatioIOVT != 0 ? _currentTransformer.PTRatioIOVT : (int?)null);
                _iovCtrId = iov?.CTRatio ?? (_currentTransformer.CTRatioIOVT != 0 ? _currentTransformer.CTRatioIOVT : (int?)null);

                if (_nlPtrId > 0)  _nlPtrStr  = await mds.GetMasterValueById(_nlPtrId.Value);
                if (_nlCtrId > 0)  _nlCtrStr  = await mds.GetMasterValueById(_nlCtrId.Value);
                if (_llPtrId > 0)  _llPtrStr  = await mds.GetMasterValueById(_llPtrId.Value);
                if (_llCtrId > 0)  _llCtrStr  = await mds.GetMasterValueById(_llCtrId.Value);
                if (_iovPtrId > 0) _iovPtrStr = await mds.GetMasterValueById(_iovPtrId.Value);
                if (_iovCtrId > 0) _iovCtrStr = await mds.GetMasterValueById(_iovCtrId.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError("ViewTransformer: ResolveWindingDescriptionsAsync failed", ex);
            }
        }

        private void PopulateFormFields(TransformerTest transformer)
        {
            txtTemprature.Text          = transformer.RefTemprature.ToString() ?? "";
            txtNoLoadLossPTR.Text        = _nlPtrStr;
            txtNoLoadLossCTR.Text        = _nlCtrStr;
            txtNoLoadLossFrequency.Text  = transformer.Frequency.ToString();
            txtLoadLossPTR.Text          = _llPtrStr;
            txtLoadLossCTR.Text          = _llCtrStr;
            txtInducedPTR.Text           = _iovPtrStr;
            txtInducedCTR.Text           = _iovCtrStr;
            txtInducedOverVoltage.Text   = transformer.Notes                     ?? "";
            // HV/LV narrative text is set by PopulateGrids (requires resolved winding descriptions)
        }

        private void PopulateGrids(TestData testData, BulkMainDetailDto bulkDetail = null)
        {
            if (testData == null) return;

            // Winding Resistance (HV)
            var wr = testData.WindingResistanceTests?.FirstOrDefault();
            if (wr != null)
            {
                _wrId = wr.Id;
                dgvWindingResistance.Rows.Clear();
                dgvWindingResistance.Rows.Add(wr.Tap, wr.Temperature, wr.HV_1U, wr.HV_1V, wr.HV_1W, (wr.hv75 ?? 0).ToString("0.000"));
                dgvWindingLV.Rows.Clear();
                dgvWindingLV.Rows.Add(wr.Tap, wr.Temperature, wr.LV_1U, wr.LV_1V, wr.LV_1W, (wr.lv75 ?? 0).ToString("0.000"));
            }
            ApplyRowStyle(dgvWindingResistance);
            ApplyRowStyle(dgvWindingLV);

            // Voltage Ratio
            var vr = testData.VoltageRatioTests?.FirstOrDefault();
            if (vr != null)
            {
                _vrId = vr.Id;
                dgvVoltageRatio.Rows.Clear();
                dgvVoltageRatio.Rows.Add(vr.TapNumber, vr.UV, vr.VW, vr.WU);
            }
            ApplyRowStyle(dgvVoltageRatio);

            // Insulation Resistance
            var ir = testData.InsulationTests?.FirstOrDefault();
            if (ir != null)
            {
                _irId = ir.Id;
                dgvInsulationRes.Rows.Clear();
                dgvInsulationRes.Rows.Add(ir.InsulationTime, ir.HVE, ir.LVE, ir.HVLV,ir.Temp);
            }
            ApplyRowStyle(dgvInsulationRes);

            // No Load Loss
            var nl = testData.NoLoadLossTests?.FirstOrDefault();
            if (nl != null)
            {
                _nlId = nl.Id;
                dgvNoLoadLoss.Rows.Clear();
                dgvNoLoadLoss.Rows.Add(nl.Vms, nl.VMean, nl.I1, nl.I2, nl.I3, nl.IAvg, nl.W1, nl.W2, nl.W3);
                txtNoLoadLossPTR.Text       = _nlPtrStr;
                txtNoLoadLossCTR.Text       = _nlCtrStr;
                txtNoLoadLossFrequency.Text = nl.Frequency?.ToString() ?? "";
            }
            ApplyRowStyle(dgvNoLoadLoss);

            // Load Loss — row 0 = 50% (only when TotalLoss is true), last row = 100%
            var llTests    = testData.LoadLossTests?.OrderBy(l => l.Percentage50_100).ToList();
            bool wantsBoth = _currentTransformer?.TotalLoss == true;
            var ll50       = llTests?.FirstOrDefault(l => l.Percentage50_100 == 0);
            var ll100      = wantsBoth ? llTests?.FirstOrDefault(l => l.Percentage50_100 == 1) : ll50;

            dgvLoadLoss.Rows.Clear();

            if (wantsBoth)
            {
                if (ll50 != null)
                {
                    _llId = ll50.Id;
                    dgvLoadLoss.Rows.Add(ll50.Tap, ll50.Temprature, ll50.V, ll50.I1, ll50.I2, ll50.I3, ll50.W1, ll50.W2, ll50.W3);
                }
                else
                {
                    dgvLoadLoss.Rows.Add();
                }

                if (ll100 != null)
                {
                    _llId2 = ll100.Id;
                    dgvLoadLoss.Rows.Add(ll100.Tap, ll100.Temprature, ll100.V, ll100.I1, ll100.I2, ll100.I3, ll100.W1, ll100.W2, ll100.W3);
                }
                else
                {
                    dgvLoadLoss.Rows.Add();
                }
            }
            else if (ll100 != null)
            {
                _llId = ll100.Id;
                dgvLoadLoss.Rows.Add(ll100.Tap, ll100.Temprature, ll100.V, ll100.I1, ll100.I2, ll100.I3, ll100.W1, ll100.W2, ll100.W3);
            }

            txtLoadLossPTR.Text = _llPtrStr;
            txtLoadLossCTR.Text = _llCtrStr;

            SetLoadLossRowLabels(wantsBoth);
            ApplyRowStyle(dgvLoadLoss);

            // High Voltage
            var winDescG1 = bulkDetail?.win_descg1 ?? "";
            var winDescG2 = bulkDetail?.win_descg2 ?? "";
            var hvKv      = _currentTransformer?.HV_IOVT?.ToString() ?? "";
            var lvKv      = _currentTransformer?.LV_IOVT?.ToString() ?? "";

            var hv = testData.HighVoltageTests?.FirstOrDefault();

            // Build the auto-template from current design values (the "before" baseline)
            var hvTime = hv != null && hv.TestDuration > 0 ? hv.TestDuration.ToString() : _hvTestTime;
            _hvNarrativeTemplate = $"a) {hvKv} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {hvTime} seconds.";
            _lvNarrativeTemplate = $"b) {lvKv} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {hvTime} seconds.";

            if (hv != null)
            {
                _hvId                 = hv.Id;
                _hvLoadedTestVoltage  = hv.TestVoltage;
                _hvLoadedTestDuration = hv.TestDuration;
                // Show saved text only when it is a user-customised narrative (starts with marker AND differs from auto-template)
                txtHvVoltage.Text = (hv.Remarks?.TrimStart().StartsWith("a)") == true && hv.Remarks.Trim() != _hvNarrativeTemplate.Trim())
                    ? hv.Remarks
                    : _hvNarrativeTemplate;
                txtLVVoltage.Text = (hv.LVRemarks?.TrimStart().StartsWith("b)") == true && hv.LVRemarks.Trim() != _lvNarrativeTemplate.Trim())
                    ? hv.LVRemarks
                    : _lvNarrativeTemplate;
            }
            else
            {
                txtHvVoltage.Text = _hvNarrativeTemplate;
                txtLVVoltage.Text = _lvNarrativeTemplate;
            }

            // Induced Over Voltage
            var iov = testData.InducedOverVoltageTests?.FirstOrDefault();
            if (iov != null)
            {
                _iovId = iov.Id;
                txtInducedPTR.Text = _iovPtrStr;
                txtInducedCTR.Text = _iovCtrStr;

                var secVol    = (double)(_currentTransformer?.SecondaryVoltage ?? 0);
                var iovtFreq  = iov.Frequency?.ToString() ?? (_currentTransformer?.FrqIOVT?.ToString() ?? "");
                var iovtTime  = iov.Time.HasValue ? FormatDecimalTrimmed(iov.Time.Value) : "";
               // var winDescG1 = bulkDetail?.win_descg1 ?? "";
                //var winDescG2 = bulkDetail?.win_descg2 ?? "";
                txtInducedOverVoltage.Text = $"{secVol * 2} volts at {iovtFreq} HZ was applied on {winDescG1} side, keeping {winDescG2} side open for {iovtTime} seconds. Transformer Withstood the test.";
            }

            // Ensure every grid always has at least one row so user can enter fresh data
            if (dgvWindingResistance.Rows.Count == 0) { dgvWindingResistance.Rows.Add(); ApplyRowStyle(dgvWindingResistance); }
            if (dgvVoltageRatio.Rows.Count == 0)      { dgvVoltageRatio.Rows.Add();      ApplyRowStyle(dgvVoltageRatio); }
            if (dgvInsulationRes.Rows.Count == 0)     { dgvInsulationRes.Rows.Add();     ApplyRowStyle(dgvInsulationRes); }
            if (dgvVectorVoltage.Rows.Count == 0)     { dgvVectorVoltage.Rows.Add();     ApplyRowStyle(dgvVectorVoltage); }
            if (dgvNoLoadLoss.Rows.Count == 0)        { dgvNoLoadLoss.Rows.Add();        ApplyRowStyle(dgvNoLoadLoss); }
            if (dgvLoadLoss.Rows.Count == 0)
            {
                dgvLoadLoss.Rows.Add();
                if (_currentTransformer?.TotalLoss == true) dgvLoadLoss.Rows.Add();
                SetLoadLossRowLabels(_currentTransformer?.TotalLoss == true);
                ApplyRowStyle(dgvLoadLoss);
            }
        }

        private void SetLoadLossRowLabels(bool wantsBoth)
        {
            if (wantsBoth)
            {
                lbl50.Text  = "50%";
                lbl100.Text = "100%";
            }
            else
            {
                lbl50.Text  = "100%";
                lbl100.Text = "";
            }
            lbl50.Visible  = true;
            lbl100.Visible = true;
        }

        private void InitializeDataGridViews()
        {
            // Add empty editable rows — no dummy data
            if (dgvWindingResistance.Rows.Count == 0) dgvWindingResistance.Rows.Add();
            if (dgvWindingLV.Rows.Count == 0)         dgvWindingLV.Rows.Add();
            if (dgvVoltageRatio.Rows.Count == 0)      dgvVoltageRatio.Rows.Add();
            if (dgvInsulationRes.Rows.Count == 0)     dgvInsulationRes.Rows.Add();
            if (dgvVectorVoltage.Rows.Count == 0)     dgvVectorVoltage.Rows.Add();
            if (dgvNoLoadLoss.Rows.Count == 0)        dgvNoLoadLoss.Rows.Add();
            if (dgvLoadLoss.Rows.Count == 0)          dgvLoadLoss.Rows.Add();
        }

        private async void BtnNew_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("New transformer button clicked");
            _currentTransformer = new TransformerTest();
            ClearFormFields();
            SetFormMode(true);
            _isEditMode = false;
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (_currentTransformer != null)
            {
                _logger.LogInfo($"Edit transformer button clicked for ID: {_currentTransformer.Id}");
                SetFormMode(true);
                _isEditMode = true;
            }
            else
            {
                MessageBox.Show("Please select a transformer to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentTransformer == null)
                {
                    MessageBox.Show("No transformer data to save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _logger.LogInfo($"Save transformer button clicked. IsEdit: {_isEditMode}");

                // Save transformer master record
                CollectFormData(_currentTransformer);

                if (_isEditMode && _currentTransformer.Id > 0)
                {
                    await _transformerService.UpdateAsync(_currentTransformer);
                    _logger.LogInfo($"Transformer updated: {_currentTransformer.Id}");
                }
                else if (_currentTransformer.Id == 0)
                {
                    if (!ValidateFormData()) return;
                    var savedTransformer = await _transformerService.CreateAsync(_currentTransformer);
                    _currentTransformer = savedTransformer;
                    _logger.LogInfo($"Transformer created: {savedTransformer.Id}");
                }

                // Save test grid data if serial number is selected
                if (_currentTransformer.Id > 0 && _currentLotId > 0 && !string.IsNullOrEmpty(_currentSerialNumber))
                    await SaveTestGridDataAsync();

                MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadTransformersAsync();
                SetFormMode(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("ViewTransformer: Error saving data", ex);
                MessageBox.Show($"Error saving data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool HasGridData(DataGridView dgv)
        {
            if (dgv.Rows.Count == 0) return false;
            foreach (DataGridViewCell cell in dgv.Rows[0].Cells)
                if (cell.Value != null && !string.IsNullOrWhiteSpace(cell.Value.ToString())) return true;
            return false;
        }

        private static bool HasGridData(DataGridView _, DataGridViewRow row)
        {
            foreach (DataGridViewCell cell in row.Cells)
                if (cell.Value != null && !string.IsNullOrWhiteSpace(cell.Value.ToString())) return true;
            return false;
        }

        private decimal? ParseDecimal(object val)
            => decimal.TryParse(val?.ToString(), out var d) ? d : null;

        private int? ParseInt(object val)
            => int.TryParse(val?.ToString(), out var i) ? i : null;

        private async Task SaveTestGridDataAsync()
        {
            int mainId   = _currentTransformer.Id;
            int lotId    = _currentLotId;
            string srNo  = _currentSerialNumber;

            // Winding Resistance
            if (HasGridData(dgvWindingResistance))
            {
                var rHV = dgvWindingResistance.Rows[0];
                var test = new WindingResistanceTest
                {
                    Id                = _wrId,
                    TransformerTestId = mainId,
                    LotId             = lotId,
                    SerialNumber      = srNo,
                    Tap               = rHV.Cells[0].Value?.ToString() ?? "",
                    Temperature       = int.TryParse(rHV.Cells[1].Value?.ToString(), out int wrTemp) ? wrTemp : 0,
                    HV_1U             = rHV.Cells[2].Value?.ToString(),
                    HV_1V             = rHV.Cells[3].Value?.ToString(),
                    HV_1W             = rHV.Cells[4].Value?.ToString(),
                    ResistanceType    = "Ohms",
                    Result            = "Pass",
                };
                var saved = await _testManager.SaveWindingResistanceAsync(mainId, lotId, srNo, test);
                _wrId = saved.Id;
            }

            // Voltage Ratio
            if (HasGridData(dgvVoltageRatio))
            {
                var r = dgvVoltageRatio.Rows[0];
                var test = new VoltageRatioTest
                {
                    Id                = _vrId,
                    TransformerTestId = mainId,
                    LotId             = lotId,
                    SerialNumber      = srNo,
                    TapNumber         = r.Cells[0].Value?.ToString(),
                    UV                = ParseDecimal(r.Cells[1].Value),
                    VW                = ParseDecimal(r.Cells[2].Value),
                    WU                = ParseDecimal(r.Cells[3].Value),
                };
                var saved = await _testManager.SaveVoltageRatioAsync(mainId, lotId, srNo, test);
                _vrId = saved.Id;
            }

            // Insulation Resistance
            if (HasGridData(dgvInsulationRes))
            {
                var r = dgvInsulationRes.Rows[0];
                var test = new InsulationTest
                {
                    Id                = _irId,
                    TransformerTestId = mainId,
                    LotId             = lotId,
                    SerialNumber      = srNo,
                    InsulationTime    = ParseInt(r.Cells[0].Value),
                    HVE               = ParseDecimal(r.Cells[1].Value),
                    LVE               = ParseDecimal(r.Cells[2].Value),
                    HVLV              = ParseDecimal(r.Cells[3].Value),
                };
                var saved = await _testManager.SaveInsulationAsync(mainId, lotId, srNo, test);
                _irId = saved.Id;
            }

            // No Load Loss
            if (HasGridData(dgvNoLoadLoss))
            {
                var r = dgvNoLoadLoss.Rows[0];
                var test = new NoLoadLossTest
                {
                    Id                = _nlId,
                    TransformerTestId = mainId,
                    LotId             = lotId,
                    SerialNumber      = srNo,
                    Vms               = ParseDecimal(r.Cells[0].Value),
                    VMean             = ParseDecimal(r.Cells[1].Value),
                    I1                = ParseDecimal(r.Cells[2].Value),
                    I2                = ParseDecimal(r.Cells[3].Value),
                    I3                = ParseDecimal(r.Cells[4].Value),
                    IAvg              = ParseDecimal(r.Cells[5].Value),
                    W1                = ParseDecimal(r.Cells[6].Value),
                    W2                = ParseDecimal(r.Cells[7].Value),
                    W3                = ParseDecimal(r.Cells[8].Value),
                    PTRatio           = _nlPtrId,
                    CTRatio           = _nlCtrId,
                    Frequency         = ParseDecimal(txtNoLoadLossFrequency.Text),
                };
                var saved = await _testManager.SaveNoLoadLossAsync(mainId, lotId, srNo, test);
                _nlId = saved.Id;
            }

            // Load Loss — save each row; 2 rows when TotalLoss is true
            for (int k = 0; k < dgvLoadLoss.Rows.Count; k++)
            {
                var r = dgvLoadLoss.Rows[k];
                if (!HasGridData(dgvLoadLoss, r)) continue;

                var test = new LoadLossTest
                {
                    Id                = k == 0 ? _llId : _llId2,
                    TransformerTestId = mainId,
                    LotId             = lotId,
                    SerialNumber      = srNo,
                    Percentage50_100  = k,
                    Tap               = ParseInt(r.Cells[0].Value),
                    Temprature        = ParseDecimal(r.Cells[1].Value) ?? 0,
                    V                 = ParseDecimal(r.Cells[2].Value) ?? 0,
                    I1                = ParseDecimal(r.Cells[3].Value),
                    I2                = ParseDecimal(r.Cells[4].Value),
                    I3                = ParseDecimal(r.Cells[5].Value) ?? 0,
                    W1                = ParseDecimal(r.Cells[6].Value) ?? 0,
                    W2                = ParseDecimal(r.Cells[7].Value) ?? 0,
                    W3                = ParseDecimal(r.Cells[8].Value) ?? 0,
                    PTRatio           = _llPtrId,
                    CTRatio           = _llCtrId,
                };
                var saved = await _testManager.SaveLoadLossAsync(mainId, lotId, srNo, test);
                if (k == 0) _llId = saved.Id;
                else _llId2 = saved.Id;
            }

            // High Voltage
            if (!string.IsNullOrWhiteSpace(txtHvVoltage.Text) || !string.IsNullOrWhiteSpace(txtLVVoltage.Text))
            {
                // Before/after comparison: if the user left the auto-template untouched, save the template as-is.
                // If the text now differs from the template AND is a valid narrative, the user edited it — save theirs.
                string hvRemark = (txtHvVoltage.Text != _hvNarrativeTemplate && txtHvVoltage.Text.TrimStart().StartsWith("a)"))
                    ? txtHvVoltage.Text
                    : _hvNarrativeTemplate;

                string lvRemark = (txtLVVoltage.Text != _lvNarrativeTemplate && txtLVVoltage.Text.TrimStart().StartsWith("b)"))
                    ? txtLVVoltage.Text
                    : _lvNarrativeTemplate;

                var test = new HighVoltageTest
                {
                    Id                = _hvId,
                    TransformerTestId = mainId,
                    LotId             = lotId,
                    SerialNumber      = srNo,
                    Remarks           = hvRemark,
                    LVRemarks         = lvRemark,
                    TestType          = "AC",
                    Passed            = true,
                    TestVoltage       = _hvLoadedTestVoltage  ?? _currentTransformer?.HV_IOVT,
                    TestDuration      = _hvLoadedTestDuration ?? (int.TryParse(_hvTestTime, out var td) ? td : (int?)null),
                };
                var saved = await _testManager.SaveHighVoltageAsync(mainId, lotId, srNo, test);
                _hvId = saved.Id;
            }

            // Induced Over Voltage
            if (!string.IsNullOrWhiteSpace(txtInducedOverVoltage.Text))
            {
                var test = new InducedOverVoltageTest
                {
                    Id                = _iovId,
                    TransformerTestId = mainId,
                    LotId             = lotId,
                    SerialNumber      = srNo,
                    AppliedVoltage    = txtInducedOverVoltage.Text,
                    PTRatio           = _iovPtrId,
                    CTRatio           = _iovCtrId,
                };
                var saved = await _testManager.SaveInducedOverVoltageAsync(mainId, lotId, srNo, test);
                _iovId = saved.Id;
            }
        }

        private bool ValidateFormData()
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtNoLoadLossFrequency.Text))
            {
                MessageBox.Show("Frequency is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoLoadLossFrequency.Focus();
                return false;
            }

            if (!decimal.TryParse(txtNoLoadLossFrequency.Text, out decimal freq) || freq <= 0)
            {
                MessageBox.Show("Please enter a valid frequency value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoLoadLossFrequency.Focus();
                return false;
            }

            return true;
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Close button clicked");
            if (!_isEditMode)
            {
                this.Close();
                return;
            }
            // Cancel edit — reload original data
            _isEditMode = false;
            if (_currentTransformer != null && _currentTransformer.Id > 0)
                PopulateFormFields(_currentTransformer);
            else
                ClearFormFields();
            SetFormMode(false);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Logout button clicked");
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void CollectFormData(TransformerTest transformer)
        {
            // Collect basic field data
            if (int.TryParse(txtTemprature.Text, out int temp))
                transformer.RefTemprature = temp;

            transformer.PTRatio = _nlPtrId ?? 0;
            transformer.CTRatio = _nlCtrId ?? 0;

            if (decimal.TryParse(txtNoLoadLossFrequency.Text, out decimal freq))
                transformer.Frequency = freq;

            if (_llPtrId.HasValue)  transformer.PTRatioLoadLoss = _llPtrId.Value;
            if (_llCtrId.HasValue)  transformer.CTRatioLoadLoss = _llCtrId.Value;
            if (_iovPtrId.HasValue) transformer.PTRatioIOVT     = _iovPtrId.Value;
            if (_iovCtrId.HasValue) transformer.CTRatioIOVT     = _iovCtrId.Value;

            transformer.Notes = txtInducedOverVoltage.Text;

            // Set template name if new
            if (string.IsNullOrEmpty(transformer.TemplateName))
            {
                transformer.TemplateName = $"Transformer_{DateTime.Now:yyyyMMdd_HHmmss}";
            }
        }

        private void ClearFormFields()
        {
            txtTemprature.Clear();
            txtNoLoadLossPTR.Clear();
            txtNoLoadLossCTR.Clear();
            txtNoLoadLossFrequency.Clear();
            txtLoadLossPTR.Clear();
            txtLoadLossCTR.Clear();
            txtInducedPTR.Clear();
            txtInducedCTR.Clear();
            txtInducedOverVoltage.Clear();
            txtHvVoltage.Clear();
            txtLVVoltage.Clear();

            dgvWindingResistance.Rows.Clear();
            dgvWindingLV.Rows.Clear();
            dgvVoltageRatio.Rows.Clear();
            dgvInsulationRes.Rows.Clear();
            dgvVectorVoltage.Rows.Clear();
            dgvNoLoadLoss.Rows.Clear();
            dgvLoadLoss.Rows.Clear();

            _wrId = 0; _vrId = 0; _irId = 0; _nlId = 0; _llId = 0; _llId2 = 0; _iovId = 0; _hvId = 0;
            _hvNarrativeTemplate  = ""; _lvNarrativeTemplate  = "";
            _hvLoadedTestVoltage  = null; _hvLoadedTestDuration = null;
            _nlPtrId  = null; _nlCtrId  = null; _nlPtrStr  = ""; _nlCtrStr  = "";
            _llPtrId  = null; _llCtrId  = null; _llPtrStr  = ""; _llCtrStr  = "";
            _iovPtrId = null; _iovCtrId = null; _iovPtrStr = ""; _iovCtrStr = "";
        }

        private async void DeleteItem_Click(object sender, EventArgs e)
        {
            if (_currentTransformer != null)
            {
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete transformer '{_currentTransformer.TemplateName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _logger.LogInfo($"Deleting transformer: {_currentTransformer.Id}");
                        await _transformerService.DeleteAsync(_currentTransformer.Id);
                        _logger.LogInfo("Transformer deleted successfully");
                        MessageBox.Show("Transformer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        _currentTransformer = null;
                        await LoadTransformersAsync();
                        ClearFormFields();
                        SetFormMode(false);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("ViewTransformer: Error deleting transformer", ex);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a transformer to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetFormMode(bool editMode)
        {
            txtTemprature.Enabled          = editMode;
            txtNoLoadLossPTR.Enabled        = editMode;
            txtNoLoadLossCTR.Enabled        = editMode;
            txtNoLoadLossFrequency.Enabled  = editMode;
            txtLoadLossPTR.Enabled          = editMode;
            txtLoadLossCTR.Enabled          = editMode;
            txtInducedPTR.Enabled           = editMode;
            txtInducedCTR.Enabled           = editMode;
            txtInducedOverVoltage.Enabled   = editMode;
            txtHvVoltage.Enabled            = editMode;
            txtLVVoltage.Enabled            = editMode;

            dgvWindingResistance.Enabled    = editMode;
            dgvWindingLV.Enabled            = editMode;
            dgvVoltageRatio.Enabled         = editMode;
            dgvInsulationRes.Enabled        = editMode;
            dgvVectorVoltage.Enabled        = editMode;
            dgvNoLoadLoss.Enabled           = editMode;
            dgvLoadLoss.Enabled             = editMode;

            btnNew.Enabled          = !editMode;
            btnEdit.Enabled         = !editMode && _currentTransformer != null && _currentTransformer.Id > 0;
            btnSave.Enabled         = editMode;
            btnClose.Enabled        = true;   // always enabled — cancels edit or closes form
            cmbTransformers.Enabled = !editMode;
        }
    }
}
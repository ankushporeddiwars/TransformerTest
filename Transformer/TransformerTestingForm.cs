using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using System.Data;
using Transformer.Utility;
using System.Reflection;
using System.Windows.Forms;

namespace Transformer
{
    public enum UnitType
    {
        Ohms = 116,
        milliOhms = 117
    }
    public partial class TransformerTestingForm : Form
    {
        private readonly TransformerService _transformerService;
        private readonly MasterDataService _masterDataService;
        private readonly InstrumentSettingsService _instrumentSettingsService;
        private readonly LotService _lotService;
        private readonly TestManager _testManager;
        private readonly DesignTemplate _designDataService;
        private Button _selectedTestButton;
        private System.Windows.Forms.Timer _slideTimer;
        private System.Windows.Forms.Timer _slideTimerRight;
        private int _targetWidth;
        private bool _isExpanding;
        private int _currentTransformerTestId = 1; // Default for demo
        private int no_of_test;
        private string TapChanger;
        private string Phase_lV;
        private string Phase_hv;
        private decimal rated_frq;
        private bool PanelOn = false;
        private bool StartTest_1 =false;
        private bool StartTest_2 = false;
        public TransformerTestingForm(TransformerService transformerService,
            MasterDataService masterDataService, TestManager testManager, LotService lotService,
            InstrumentSettingsService instrumentSettingsService, DesignTemplate designDataService)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _masterDataService = masterDataService;
            _testManager = testManager;
            _lotService = lotService;
            _instrumentSettingsService = instrumentSettingsService;
            _designDataService = designDataService;
            InitializeSlideAnimation();
            InitializeEvents();
            LoadDefaultData();
        }

        private void InitializeSlideAnimation()
        {
            _slideTimer = new System.Windows.Forms.Timer { Interval = 10 };
            _slideTimer.Tick += SlideTimer_Tick;
            _slideTimerRight = new System.Windows.Forms.Timer { Interval = 10 };
            _slideTimerRight.Tick += SlideTimerRight_Tick;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        private void InitializeEvents()
        {
            // Header button events
            btnClose.Click += BtnClose_Click;
            btnEditTransformer.Click += BtnEditTransformer_Click;
            btnGenerateLot.Click += BtnGenerateLot_Click;
            btnPrint.Click += BtnPrint_Click;
            cmbManufacturer.SelectedIndexChanged += CmbManufacturer_SelectedIndexChanged;

            // Navigation button events
            btnWindingResistance.Click += (s, e) => SelectTest(btnWindingResistance, "Winding Resistance");
            btnVoltageRatio.Click += (s, e) => SelectTest(btnVoltageRatio, "Voltage Ratio");
            btnInsulationResistance.Click += (s, e) => SelectTest(btnInsulationResistance, "Insulation Resistance");
            btnNoLoadLoss.Click += (s, e) => SelectTest(btnNoLoadLoss, "No Load Loss");
            btnLoadLoss.Click += (s, e) => SelectTest(btnLoadLoss, "Load Loss");
            btnIOVTest.Click += (s, e) => SelectTest(btnIOVTest, "IOV Test");
            btnHVTest.Click += (s, e) => SelectTest(btnHVTest, "HV Test");

            // Slider toggles
            btnToggleSplitter.Click += BtnToggleSplitter_Click;
            btnRightSlider.Click += BtnRightSlider_Click;

            // Default selection
            // SelectTest(btnWindingResistance, "Winding Resistance");

            // Save button events
            btnSave.Click += async (s, e) => await SaveWindingResistanceTestAsync();
            button2.Click += async (s, e) => await SaveVoltageRatioTestAsync();
            btnSaveIR.Click += async (s, e) => await SaveInsulationTestAsync();

            // Load data on form load
            this.Load += async (s, e) => await LoadAllTestDataAsync();
        }

        private async void LoadDefaultData()
        {
            try
            {
                HVCurrentAdd(cmbHvCurrent);
                LVCurrentAdd(cmbLvCurrent);
                Label26_LV.Visible = true;
                cmbTapLV.Visible = true;

                string plcIp = UtilityClass.GetConfig("PlcIP");
                var plcload = new PLCEthernetReadWrite(plcIp, "502");
                no_of_test = 4;
                ChkWinding_CheckedChanged(ChkWinding, new EventArgs());
                var manufacturers = await _transformerService.GetAllAsync();
                cmbManufacturer.DataSource = manufacturers.ToList();
                cmbManufacturer.DisplayMember = "Make";
                cmbManufacturer.ValueMember = "Id";

                var lotNumbers = await _masterDataService.GetDropdownValuesAsync("LotNumber");
                cmbLotNo.Items.AddRange(lotNumbers.ToArray());
                GlobalState.BulkMainID = Convert.ToInt32(cmbManufacturer.SelectedValue);
                plcload.WriteWord("40010", 0);
                this.PanelOn = true;
                plcload.modcom.TCPClose();
                plcload.Dispose();
            }
            catch (Exception ex)
            {
                // Fallback data
                cmbManufacturer.Items.AddRange(new[] { "ABB", "Siemens", "Schneider Electric", "GE" });
                cmbLotNo.Items.AddRange(new[] { "LOT001", "LOT002", "LOT003" });
            }
        }

        private void SelectTest(System.Windows.Forms.Button selectedButton, string testName)
        {
            // Reset all navigation buttons
            ResetNavigationButtons();

            // Highlight selected button
            selectedButton.BackColor = Color.FromArgb(76, 175, 80);
            _selectedTestButton = selectedButton;

            // Load test content (placeholder)
            LoadTestContent(testName);
        }

        private void ResetNavigationButtons()
        {
            var navigationButtons = new[] { btnWindingResistance, btnVoltageRatio, btnInsulationResistance,
                                          btnNoLoadLoss, btnLoadLoss, btnIOVTest, btnHVTest };

            foreach (var btn in navigationButtons)
            {
                btn.BackColor = Color.FromArgb(33, 150, 243);
            }
        }

        private void LoadTestContent(string testName)
        {
            // Clear existing content
            //pnlLeft.Controls.Clear();
            //pnlRight.Controls.Clear();

            // Left panel - Test Parameters with Image Selection
            //var lblTestTitle = new Label
            //{
            //    Text = $"{testName} - Input Configuration",
            //    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            //    ForeColor = Color.FromArgb(76, 175, 80),
            //    Location = new Point(10, 10),
            //    AutoSize = true
            //};
            //pnlLeft.Controls.Add(lblTestTitle);



            //// Right panel - Results
            //var lblResults = new Label
            //{
            //    Text = $"{testName} - Results & Parameters",
            //    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            //    ForeColor = Color.FromArgb(76, 175, 80),
            //    Location = new Point(10, 10),
            //    AutoSize = true
            //};
            //pnlRight.Controls.Add(lblResults);
            dgvWindingResistance.Rows.Add();
            dgvWindingResistance.AllowUserToAddRows = false;
            int padding = 4;
            dgvWindingResistance.Columns[0].Width = label1.Width - padding;
            dgvWindingResistance.Columns[1].Width = label2.Width;
            dgvWindingResistance.Columns[2].Width = label4.Width;
            dgvWindingResistance.Columns[3].Width = label5.Width;
            dgvWindingResistance.Columns[4].Width = label6.Width;
            dgvWindingResistance.Columns[5].Width = label8.Width;
            dgvWindingResistance.Columns[6].Width = label9.Width;
            dgvWindingResistance.Columns[7].Width = label10.Width;
            dgvWindingResistance.ScrollBars = ScrollBars.None;

            dgvVoltageRatio.Rows.Add();
            dgvVoltageRatio.AllowUserToAddRows = false;
            dgvVoltageRatio.Columns[0].Width = label12.Width - padding;
            dgvVoltageRatio.Columns[1].Width = label13.Width;
            dgvVoltageRatio.Columns[2].Width = label15.Width;
            dgvVoltageRatio.Columns[3].Width = label16.Width;
            dgvVoltageRatio.Columns[4].Width = lblhvVoltage.Width;
            dgvVoltageRatio.Columns[5].Width = lbllvVoltage.Width;
            dgvVoltageRatio.Columns[6].Width = lblRatio.Width;
            dgvVoltageRatio.ScrollBars = ScrollBars.None;

            dgvInsulationResistance.Rows.Add();
            dgvInsulationResistance.AllowUserToAddRows = false;
            dgvInsulationResistance.Columns[0].Width = label34.Width - padding;
            dgvInsulationResistance.Columns[1].Width = label36.Width;
            dgvInsulationResistance.Columns[2].Width = label36.Width;
            dgvInsulationResistance.Columns[3].Width = label42.Width;
            dgvInsulationResistance.ScrollBars = ScrollBars.None;

            dgvNoloadLoss.Rows.Add();
            dgvNoloadLoss.AllowUserToAddRows = false;
            int width = label52.Width;
            int NoloadLossPadding = 3;
            //dgvNoloadLoss.Width = dgvNoloadLoss.Width + 3;
            dgvNoloadLoss.Columns[0].Width = label52.Width; //- 2;
            dgvNoloadLoss.Columns[1].Width = label48.Width;
            dgvNoloadLoss.Columns[2].Width = label51.Width;
            dgvNoloadLoss.Columns[3].Width = label54.Width;
            dgvNoloadLoss.Columns[4].Width = label55.Width;
            dgvNoloadLoss.Columns[5].Width = label57.Width;
            dgvNoloadLoss.Columns[6].Width = label86.Width;
            dgvNoloadLoss.Columns[7].Width = label87.Width;
            dgvNoloadLoss.Columns[8].Width = label88.Width;
            dgvNoloadLoss.Columns[9].Width = label89.Width;
            dgvNoloadLoss.ScrollBars = ScrollBars.None;

            dgvLoadLoss.Columns[0].Width = label65.Width;
            dgvLoadLoss.Columns[1].Width = label96.Width;
            dgvLoadLoss.Columns[2].Width = label95.Width;
            dgvLoadLoss.Columns[3].Width = label94.Width;
            dgvLoadLoss.Columns[4].Width = label93.Width;
            dgvLoadLoss.Columns[5].Width = label91.Width;
            dgvLoadLoss.Columns[6].Width = label68.Width;
            dgvLoadLoss.Columns[7].Width = label60.Width;
            dgvLoadLoss.Columns[8].Width = label59.Width;
            dgvLoadLoss.ScrollBars = ScrollBars.None;
        }

        private ImageTile _selectedImageTile;
        private void ImageTile_Selected(object sender, string imageCode)
        {
            // Deselect previous
            if (_selectedImageTile != null)
                _selectedImageTile.SetSelected(false);

            // Select new
            _selectedImageTile = sender as ImageTile;
            _selectedImageTile?.SetSelected(true);

            // Store selected image code
            var selectedCode = imageCode;
        }

        private void SlideTimerRight_Tick(object sender, EventArgs e)
        {
            int step = 3;
            if (_isExpanding)
            {
                if (pnlRightSlider.Width < _targetWidth)
                {
                    pnlRightSlider.Width += step;
                    btnRightSlider.Left = pnlRightSlider.Width;
                }
                else
                {
                    pnlRightSlider.Width = _targetWidth;
                    btnRightSlider.Left = _targetWidth;
                    _slideTimerRight.Stop();
                }
            }
            else
            {
                if (pnlRightSlider.Width > _targetWidth)
                {
                    pnlRightSlider.Width -= step;
                    btnRightSlider.Left = pnlRightSlider.Width;
                }
                else
                {
                    pnlRightSlider.Width = _targetWidth;
                    btnRightSlider.Left = _targetWidth;
                    _slideTimerRight.Stop();
                }
            }
        }

        // Save Methods
        private async Task SaveWindingResistanceTestAsync()
        {
            try
            {
                var test = new WindingResistanceTest
                {
                    TransformerTestId = _currentTransformerTestId,
                    HV_1U = dgvWindingResistance.Rows[0].Cells["HVU"].Value?.ToString(),
                    HV_1V = dgvWindingResistance.Rows[0].Cells["HVVW"].Value?.ToString(),
                    HV_1W = dgvWindingResistance.Rows[0].Cells["HVWU"].Value?.ToString(),
                    LV_1U = dgvWindingResistance.Rows[0].Cells["LVUN"].Value?.ToString(),
                    LV_1V = dgvWindingResistance.Rows[0].Cells["LVVN"].Value?.ToString(),
                    LV_1W = dgvWindingResistance.Rows[0].Cells["LVWN"].Value?.ToString(),
                    ResistanceType = "DC"
                };

                await _testManager.SaveAllTestsAsync(_currentTransformerTestId, new TestData { WindingResistanceTest = test });
                MessageBox.Show("Winding Resistance Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving Winding Resistance Test: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SaveVoltageRatioTestAsync()
        {
            try
            {
                var test = new VoltageRatioTest
                {
                    TransformerTestId = _currentTransformerTestId,
                    AcceptanceCriteria = "±0.5%",
                    HVVoltage = decimal.TryParse(dgvVoltageRatio.Rows[0].Cells["dataGridViewTextBoxColumn5"].Value?.ToString(), out var hv) ? hv : 0,
                    LVVoltage = decimal.TryParse(dgvVoltageRatio.Rows[0].Cells["dataGridViewTextBoxColumn6"].Value?.ToString(), out var lv) ? lv : 0,
                    Ratio = decimal.TryParse(dgvVoltageRatio.Rows[0].Cells["dataGridViewTextBoxColumn7"].Value?.ToString(), out var ratio) ? ratio : 0
                };

                await _testManager.SaveAllTestsAsync(_currentTransformerTestId, new TestData { VoltageRatioTest = test });
                MessageBox.Show("Voltage Ratio Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving Voltage Ratio Test: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SaveInsulationTestAsync()
        {
            try
            {
                var test = new InsulationTest
                {
                    TransformerTestId = _currentTransformerTestId,
                    InsulationTime = int.TryParse(cmbTime.Text, out var time) ? time : 60,
                    HV_AcceptanceLimit = "1000 MΩ",
                    AcceptanceTolerance = "±10%",
                    ResistanceValue = decimal.TryParse(dgvInsulationResistance.Rows[0].Cells["dataGridViewTextBoxColumn17"].Value?.ToString(), out var resistance) ? resistance : 0
                };

                await _testManager.SaveAllTestsAsync(_currentTransformerTestId, new TestData { InsulationTest = test });
                MessageBox.Show("Insulation Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving Insulation Test: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load Methods
        private async Task LoadAllTestDataAsync()
        {
            try
            {
                var testData = await _testManager.LoadAllTestsAsync(_currentTransformerTestId);
                PopulateFormWithTestData(testData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading test data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFormWithTestData(TestData testData)
        {
            // Populate Winding Resistance Test
            if (testData.WindingResistanceTests?.Any() == true)
            {
                var windingTest = testData.WindingResistanceTests.First();
                if (dgvWindingResistance.Rows.Count > 0)
                {
                    dgvWindingResistance.Rows[0].Cells["HVU"].Value = windingTest.HV_1U;
                    dgvWindingResistance.Rows[0].Cells["HVVW"].Value = windingTest.HV_1V;
                    dgvWindingResistance.Rows[0].Cells["HVWU"].Value = windingTest.HV_1W;
                    dgvWindingResistance.Rows[0].Cells["LVUN"].Value = windingTest.LV_1U;
                    dgvWindingResistance.Rows[0].Cells["LVVN"].Value = windingTest.LV_1V;
                    dgvWindingResistance.Rows[0].Cells["LVWN"].Value = windingTest.LV_1W;
                }
            }

            // Populate Voltage Ratio Test
            if (testData.VoltageRatioTests?.Any() == true)
            {
                var voltageTest = testData.VoltageRatioTests.First();
                if (dgvVoltageRatio.Rows.Count > 0)
                {
                    dgvVoltageRatio.Rows[0].Cells["dataGridViewTextBoxColumn5"].Value = voltageTest.HVVoltage;
                    dgvVoltageRatio.Rows[0].Cells["dataGridViewTextBoxColumn6"].Value = voltageTest.LVVoltage;
                    dgvVoltageRatio.Rows[0].Cells["dataGridViewTextBoxColumn7"].Value = voltageTest.Ratio;
                }
            }

            // Populate Insulation Test
            if (testData.InsulationTests?.Any() == true)
            {
                var insulationTest = testData.InsulationTests.First();
                cmbTime.Text = insulationTest.InsulationTime?.ToString();
                if (dgvInsulationResistance.Rows.Count > 0)
                {
                    dgvInsulationResistance.Rows[0].Cells["dataGridViewTextBoxColumn17"].Value = insulationTest.ResistanceValue;
                }
            }

            // Populate No Load Loss Test
            if (testData.NoLoadLossTests?.Any() == true)
            {
                var noLoadTest = testData.NoLoadLossTests.First();
                txtptr.Text = noLoadTest.PTRatio?.ToString();
                txtctr.Text = noLoadTest.CTRatio?.ToString();
                if (dgvNoloadLoss.Rows.Count > 0)
                {
                    dgvNoloadLoss.Rows[0].Cells["dataGridViewTextBoxColumn10"].Value = noLoadTest.Voltage;
                    dgvNoloadLoss.Rows[0].Cells["dataGridViewTextBoxColumn11"].Value = noLoadTest.Current;
                    dgvNoloadLoss.Rows[0].Cells["dataGridViewTextBoxColumn12"].Value = noLoadTest.Power;
                }
            }

            // Populate Load Loss Test
            if (testData.LoadLossTests?.Any() == true)
            {
                var loadTest = testData.LoadLossTests.First();
                txtLoadLossptr.Text = loadTest.PTRatio?.ToString();
                txtLoadLossctr.Text = loadTest.CTRatio?.ToString();
                if (dgvLoadLoss.Rows.Count > 0)
                {
                    dgvLoadLoss.Rows[0].Cells["dataGridViewTextBoxColumn23"].Value = loadTest.MeasuredLoss;
                    dgvLoadLoss.Rows[0].Cells["dataGridViewTextBoxColumn24"].Value = loadTest.MeasuredImpedance;
                }
            }

            // Populate Induced Over Voltage Test
            if (testData.InducedOverVoltageTests?.Any() == true)
            {
                var inducedTest = testData.InducedOverVoltageTests.First();
                txtInducedFreq.Text = inducedTest.Frequency?.ToString();
                txtInducedTime.Text = inducedTest.Time?.ToString();
                cmbctRatioInduced.Text = inducedTest.CTRatio?.ToString();
                cmbptRatioInduced.Text = inducedTest.PTRatio?.ToString();
            }

            // Populate High Voltage Test
            if (testData.HighVoltageTests?.Any() == true)
            {
                var hvTest = testData.HighVoltageTests.First();
                richTextBox1.Text = hvTest.Remarks;
            }
        }
        private void SlideTimer_Tick(object sender, EventArgs e)
        {
            int step = 3;
            if (_isExpanding)
            {
                if (pnlLeftSlider.Width < _targetWidth)
                {
                    pnlLeftSlider.Width += step;
                    btnToggleSplitter.Left = pnlLeftSlider.Width;
                }
                else
                {
                    pnlLeftSlider.Width = _targetWidth;
                    btnToggleSplitter.Left = _targetWidth;
                    _slideTimer.Stop();
                }
            }
            else
            {
                if (pnlLeftSlider.Width > _targetWidth)
                {
                    pnlLeftSlider.Width -= step;
                    btnToggleSplitter.Left = pnlLeftSlider.Width;
                }
                else
                {
                    pnlLeftSlider.Width = _targetWidth;
                    btnToggleSplitter.Left = _targetWidth;
                    _slideTimer.Stop();
                }
            }
        }

        private void BtnToggleSplitter_Click(object sender, EventArgs e)
        {
            if (pnlLeftSlider.Width > 50)
            {
                _targetWidth = 0;
                _isExpanding = false;
                btnToggleSplitter.Text = "▶";
            }
            else
            {
                _targetWidth = 108;
                _isExpanding = true;
                btnToggleSplitter.Text = "◀";
            }
            _slideTimer.Start();
        }

        private void BtnRightSlider_Click(object sender, EventArgs e)
        {
            if (pnlRightSlider.Width > 50)
            {
                _targetWidth = 0;
                _isExpanding = false;
                btnRightSlider.Text = "▶";
            }
            else
            {
                _targetWidth = 108;
                _isExpanding = true;
                btnRightSlider.Text = "◀";
            }
            _slideTimerRight.Start();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnEditTransformer_Click(object sender, EventArgs e)
        {
            // Open transformer edit form
            MessageBox.Show("Edit Transformer functionality", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CmbManufacturer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbManufacturer.SelectedValue != null && int.TryParse(cmbManufacturer.SelectedValue.ToString(), out int mainId))
            {
                GlobalState.BulkMainID = mainId;
            }
        }

        private void BtnGenerateLot_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cmbManufacturer.Text) || cmbManufacturer.Text == "Select One")
                {
                    MessageBox.Show("Select Customer", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbManufacturer.Focus();
                    return;
                }

                var frmLot = new FrmLot(_lotService);
                frmLot.StartPosition = FormStartPosition.CenterScreen;
                frmLot.Size = (new Size(1000, 500));
                frmLot.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Lot form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            // Print report logic
            MessageBox.Show("Print Report functionality", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void cmbLotNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GlobalState.BulkMainID = Convert.ToInt32(cmbManufacturer.SelectedValue);
                int selectedLotId = Convert.ToInt32(cmbLotNo.SelectedValue);
                int selectedMainId = Convert.ToInt32(cmbManufacturer.SelectedValue);

                var lot = await _lotService.GetByIdAsync(selectedLotId);
                if (lot == null || lot.MainID != selectedMainId)
                    return;

                var lotTransformers = await _lotService.GetLotTransformersAsync(selectedLotId);
                var incompleteTransformers = lotTransformers.Where(lt => !lt.IsCompleted && lt.LotNumber == lot.LotName);

                var completeTransformers = lotTransformers.Where(lt => lt.IsCompleted && lt.LotNumber == lot.LotName);
                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = false;
                pnlLvTests.Visible = false;
                pnlTestParameter.Visible = false;

                pnlLeftSlider.Items.Clear();
                pnlRightSlider.Items.Clear();

                foreach (var transformer in incompleteTransformers)
                {
                    pnlLeftSlider.Items.Add(transformer.SerialNumber, 0);
                }
                foreach (var transformer in completeTransformers)
                {
                    pnlRightSlider.Items.Add(transformer.SerialNumber, 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTestingParameter_Click(object sender, EventArgs e)
        {
            pnlTestParameter.Visible = true;
            pnlTestParameter.BringToFront();
        }

        private void btnSelectTest_Click(object sender, EventArgs e)
        {
            pnlSelectTest.Visible = true;
            pnlSelectTest.BringToFront();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            pnlSelectTest.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlTestParameter.Visible = false;
        }

        // Additional save methods for remaining tests
        private async Task SaveNoLoadLossTestAsync()
        {
            try
            {
                var test = new NoLoadLossTest
                {
                    TransformerTestId = _currentTransformerTestId,
                    PTRatio = int.TryParse(txtptr.Text, out var ptr) ? ptr : null,
                    CTRatio = int.TryParse(txtctr.Text, out var ctr) ? ctr : null,
                    Voltage = decimal.TryParse(dgvNoloadLoss.Rows[0].Cells["dataGridViewTextBoxColumn10"].Value?.ToString(), out var voltage) ? voltage : null,
                    Current = decimal.TryParse(dgvNoloadLoss.Rows[0].Cells["dataGridViewTextBoxColumn11"].Value?.ToString(), out var current) ? current : null,
                    Power = decimal.TryParse(dgvNoloadLoss.Rows[0].Cells["dataGridViewTextBoxColumn12"].Value?.ToString(), out var power) ? power : null
                };

                await _testManager.SaveAllTestsAsync(_currentTransformerTestId, new TestData { NoLoadLossTest = test });
                MessageBox.Show("No Load Loss Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving No Load Loss Test: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SaveLoadLossTestAsync()
        {
            try
            {
                var test = new LoadLossTest
                {
                    TransformerTestId = _currentTransformerTestId,
                    PTRatio = int.TryParse(txtLoadLossptr.Text, out var ptr) ? ptr : null,
                    CTRatio = int.TryParse(txtLoadLossctr.Text, out var ctr) ? ctr : null,
                    MeasuredLoss = decimal.TryParse(dgvLoadLoss.Rows[0].Cells["dataGridViewTextBoxColumn23"].Value?.ToString(), out var loss) ? loss : null,
                    MeasuredImpedance = decimal.TryParse(dgvLoadLoss.Rows[0].Cells["dataGridViewTextBoxColumn24"].Value?.ToString(), out var impedance) ? impedance : null,
                    TotalLossCheckBox100 = true,
                    TotalLossCheckBox75 = false
                };

                await _testManager.SaveAllTestsAsync(_currentTransformerTestId, new TestData { LoadLossTest = test });
                MessageBox.Show("Load Loss Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving Load Loss Test: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SaveInducedOverVoltageTestAsync()
        {
            try
            {
                var test = new InducedOverVoltageTest
                {
                    TransformerTestId = _currentTransformerTestId,
                    Frequency = decimal.TryParse(txtInducedFreq.Text, out var freq) ? freq : null,
                    Time = decimal.TryParse(txtInducedTime.Text, out var time) ? time : null,
                    CTRatio = int.TryParse(cmbctRatioInduced.Text, out var ctr) ? ctr : null,
                    PTRatio = int.TryParse(cmbptRatioInduced.Text, out var ptr) ? ptr : null
                };

                await _testManager.SaveAllTestsAsync(_currentTransformerTestId, new TestData { InducedOverVoltageTest = test });
                MessageBox.Show("Induced Over Voltage Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving Induced Over Voltage Test: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SaveHighVoltageTestAsync()
        {
            try
            {
                var test = new HighVoltageTest
                {
                    TransformerTestId = _currentTransformerTestId,
                    TestType = "AC",
                    TestDuration = 60,
                    Passed = true,
                    Remarks = richTextBox1.Text
                };

                await _testManager.SaveAllTestsAsync(_currentTransformerTestId, new TestData { HighVoltageTest = test });
                MessageBox.Show("High Voltage Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving High Voltage Test: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to save all tests at once
        private async Task SaveAllTestsAsync()
        {
            try
            {
                await SaveWindingResistanceTestAsync();
                await SaveVoltageRatioTestAsync();
                await SaveInsulationTestAsync();
                await SaveNoLoadLossTestAsync();
                await SaveLoadLossTestAsync();
                await SaveInducedOverVoltageTestAsync();
                await SaveHighVoltageTestAsync();

                MessageBox.Show("All tests saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving tests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLvStart_Click(object sender, EventArgs e)
        {
            pnlLvTests.Visible = true;
            pnlLvTests.BringToFront();
        }
        public void HVCurrentAdd(System.Windows.Forms.ComboBox cmb)
        {
            try
            {
                // --Motwane Resistance Meter Range Selection
                cmb.Items.Clear();

                cmb.Items.Add("100mA-2 Ohm");
                cmb.Items.Add("100mA-20 Ohm");
                cmb.Items.Add("100mA-200 Ohm");
                cmb.Items.Add("100mA-200m Ohm");

                cmb.Items.Add("10mA-2 Ohm");
                cmb.Items.Add("10mA-20 Ohm");
                cmb.Items.Add("10mA-200 Ohm");
                cmb.Items.Add("10mA-2K Ohm");

                cmb.Items.Add("10A-2 Ohm");
                cmb.Items.Add("10A-2m Ohm");
                cmb.Items.Add("10A-20m Ohm");
                cmb.Items.Add("10A-200m Ohm");

                cmb.Items.Add("1A-2 Ohm");
                cmb.Items.Add("1A-20 Ohm");
                cmb.Items.Add("1A-20m Ohm");
                cmb.Items.Add("1A-200m Ohm");
            }
            catch (Exception ex)
            {
                // Added by Rohini on 18-4-2019
                MessageBox.Show(Convert.ToString(ex.Message));
            }
        }
        public void LVCurrentAdd(System.Windows.Forms.ComboBox cmb)
        {
            try
            {
                cmb.Items.Clear();

                cmb.Items.Add("100mA-2 Ohm");
                cmb.Items.Add("100mA-20 Ohm");
                cmb.Items.Add("100mA-200 Ohm");
                cmb.Items.Add("100mA-200m Ohm");

                cmb.Items.Add("10mA-2 Ohm");
                cmb.Items.Add("10mA-20 Ohm");
                cmb.Items.Add("10mA-200 Ohm");
                cmb.Items.Add("10mA-2K Ohm");

                cmb.Items.Add("10A-2 Ohm");
                cmb.Items.Add("10A-2m Ohm");
                cmb.Items.Add("10A-20m Ohm");
                cmb.Items.Add("10A-200m Ohm");

                cmb.Items.Add("1A-2 Ohm");
                cmb.Items.Add("1A-20 Ohm");
                cmb.Items.Add("1A-20m Ohm");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        #region CheckBox Events
        private void ChkWinding_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int i = 0;
                foreach (Control cnt in PnlSelectTest1.Controls)
                {
                    if (cnt is CheckBox cb)
                    {
                        // Note: C# is case-sensitive for string comparisons
                        if (cb.Name != "ChkVector_1")
                        {
                            if (cb.Checked)
                            {
                                i++;
                            }
                        }
                    }
                }

                // Update the 'Check All' state based on the count
                if (i == no_of_test)
                {
                    ChkAll1.CheckState = CheckState.Checked;
                }
                else if (i == 0)
                {
                    ChkAll1.CheckState = CheckState.Unchecked;
                }
                else
                {
                    ChkAll1.CheckState = CheckState.Indeterminate;
                }

                i = 0; // Reset i as per original logic

                if (ChkVoltage.Checked)
                {
                    if (Phase_lV == "Three")
                    {
                        Instrumentsetting();
                    }
                }
                else
                {
                    ChkVector.Enabled = true;
                    ChkVector.Checked = true;
                }

                if (chkVector_1.Checked)
                {
                    ChkVector.CheckState = CheckState.Checked;
                    ChkVoltage.Enabled = false;
                    ChkVoltage.Checked = false;
                }
                else
                {
                    ChkVoltage.Enabled = true;
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void ChkAll1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                // Check if the state is Checked
                if (ChkAll1.CheckState == CheckState.Checked)
                {
                    foreach (Control cnt in PnlSelectTest1.Controls)
                    {
                        // Pattern matching checks type and casts in one step
                        if (cnt is CheckBox cb && cb.Enabled)
                        {
                            cb.Checked = true;
                        }
                    }
                }
                // Check if the state is Unchecked
                else if (ChkAll1.CheckState == CheckState.Unchecked)
                {
                    foreach (Control cnt in PnlSelectTest1.Controls)
                    {
                        if (cnt is CheckBox cb && cb.Enabled)
                        {
                            cb.Checked = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Module1.WriteLog(ex, "FrmBulkMain");
            }
        }
        #endregion
        #region TopFocusButtons

        #endregion


        #region Private Methods
        private async Task fil_Test_paramter(string _partno, string str)
        {
            try
            {
                var allData = await _transformerService.GetAllAsync();

                var template = allData.FirstOrDefault(a => a.Id == GlobalState.BulkMainID);
                var masterIds = new[] { (int)template.TapChanger, (int)template.Phase, (int)template.CTRatio,
                        (int)template.PTRatio,(int)template.CTRatioLoadLoss,(int)template.PTRatioLoadLoss,(int)template.CTRatioIOVT,
                        (int) template.PTRatioIOVT,template.TimeVoltageTest}.Distinct();
                if (template != null)
                {
                    // Batch fetch master data values


                    var masterValues = await _masterDataService.GetMasterValuesByIds((IEnumerable<int>)masterIds);

                    TapChanger = masterValues[(int)template.TapChanger];
                    Phase_lV = masterValues[(int)template.Phase];
                    Phase_hv = masterValues[(int)template.Phase];

                    // --- LV Side Details ---

                    // Winding Resistance Test
                    label17.Text = $"Resis. {template.WindingPrimary} {(template.HV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                    label46.Text = $"Resis. {template.WindingSecondary} {(template.LV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                    txtHVResis.Text = template.HV_1U;
                    txtLVResis.Text = template.LV_1U;
                    cmbHvCurrent.Text = template.HV_TestCurrent != 0 ? template.HV_TestCurrent.ToString() : _Set_Current_Range(decimal.TryParse(template.HV_1U, out var hvVal) ? hvVal : 0m, (UnitType)template.HV_Unit);
                    cmbLvCurrent.Text = template.LV_TestCurrent != 0 ? template.LV_TestCurrent.ToString() : _Set_Current_Range(decimal.TryParse(template.LV_1U, out var lvVal) ? lvVal : 0m, (UnitType)template.LV_Unit);
                    txtTolerence.Text = template.AcceptanceTolerence;

                    // Voltage Ratio Test
                    //cmbVoltage.Text = template.volappvolt?.ToString();

                    // Insulation Resistance Test
                    cmbTime.Text = template.InsulationTime?.ToString();
                    cmb_prim_e.SelectedIndex = template.HvtoE ?? 0;
                    Cmb_sec_e.SelectedIndex = template.LVtoE ?? 0;
                    cmb_prim_sec.SelectedIndex = template.HVtoLV ?? 0;

                    // --- HV Side Details ---

                    // No Load Loss Test
                    chkctpt.CheckState = template.CTRatio == 0 ? CheckState.Unchecked : CheckState.Checked;
                    cmbctRatio.Text = masterValues[(int)template.CTRatio];
                    cmbptRatio.Text = masterValues[(int)template.PTRatio];
                    txtGuarNoLoadLoss.Text = template.NoLoadLoass;
                    txtGuarNoLoadLossCurr.Text = template.NoLoadCurrent;

                    // Load Loss Test
                    chkctptLoadLoss.CheckState = template.CTRatioLoadLoss == 0 ? CheckState.Unchecked : CheckState.Checked;
                    cmbctRatioLoadLoss.Text = masterValues[(int)template.CTRatioLoadLoss];
                    cmbptRatioLoadLoss.Text = masterValues[(int)template.PTRatioLoadLoss];
                    txtLoadLossGuar.Text = template.GuaranteedLoadLoss100.ToString();

                    // IOVT Test
                    chkctptInduced.CheckState = template.CTRatioIOVT == null ? CheckState.Unchecked : CheckState.Checked;
                    cmbctRatioInduced.Text = masterValues[(int)template.CTRatioIOVT];
                    cmbptRatioInduced.Text = masterValues[(int)template.PTRatioIOVT];
                    txtInducedFreq.Text = template.FrqIOVT.ToString();
                    txtInducedTime.Text = template.Time.ToString();

                    // High Voltage Test
                    cmbTimeSourceTest.Text = masterValues[(int)template.TimeVoltageTest];
                    txtSourcehv.Text = template.HV_IOVT.ToString();
                    txtSourcelv.Text = template.LV_IOVT.ToString();

                    // Assuming this is inside an async method
                    if (str == "LV")
                    {
                        btnTestingParameter.Visible = true;

                        cmbIteration.Items.Clear();

                        // Using your Service and Entity properties instead of GetDataTable
                        // We filter by InstrumentType 'RE' (Resistance) as per your original SQL
                        var instrumentSettings = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();
                        var activeInstrument = instrumentSettings.FirstOrDefault(x => x.IsEnabled && x.InstrumentType == "RE");

                        if (activeInstrument != null)
                        {
                            int instid = activeInstrument.Id;

                            // C# Switch statement replaces the VB Select Case
                            switch (instid)
                            {
                                case 30:
                                    cmbIteration.Items.AddRange(new object[] { "30", "35" });
                                    break;
                                default:
                                    cmbIteration.Items.AddRange(new object[] { "10", "15", "20", "25", "30", "35" });
                                    break;
                            }

                            // Common items added regardless of Case
                            string[] commonIterations = { "40", "45", "50", "55", "60", "65", "70", "75", "80" };
                            cmbIteration.Items.AddRange(commonIterations);
                            cmbIteration.SelectedIndex = 0;
                        }
                    }
                    else if (str == "HV")
                    {
                        // Assuming dt_template is a List<TemplateEntity> from a previous EF call
                        rated_frq = template.Frequency;
                        btnTestingParameter.Visible = true;
                    }
                }
                else
                {
                    var templateData = await _designDataService.GetByIdAsync(GlobalState.BulkMainID);
                    var masterValues = await _masterDataService.GetMasterValuesByIds((IEnumerable<int>)masterIds);
                    if (templateData != null)
                    {
                        // Added By Rohini on 26-4-2019
                        Phase_lV = masterValues[(int)template.Phase];
                        Phase_hv = masterValues[(int)template.Phase];

                        // --- LV Side Details ---
                        // Winding Resistance Test
                        label17.Text = $"Resis. {template.WindingPrimary} {(template.HV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                        label46.Text = $"Resis. {template.WindingSecondary} {(template.LV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                        txtHVResis.Text = template.HV_1U;
                        txtLVResis.Text = template.LV_1U;
                        cmbHvCurrent.Text = template.HV_TestCurrent != 0 ? template.HV_TestCurrent.ToString() : _Set_Current_Range(decimal.TryParse(template.HV_1U, out var hvVal) ? hvVal : 0m, (UnitType)template.HV_Unit);
                        cmbLvCurrent.Text = template.LV_TestCurrent != 0 ? template.LV_TestCurrent.ToString() : _Set_Current_Range(decimal.TryParse(template.LV_1U, out var lvVal) ? lvVal : 0m, (UnitType)template.LV_Unit);
                        txtTolerence.Text = template.AcceptanceTolerence;

                        // Voltage Ratio Test
                        // Volt_app.Text = templateData.volappvolt.ToString();

                        /// Insulation Resistance Test
                        cmbTime.Text = template.InsulationTime?.ToString();
                        cmb_prim_e.SelectedIndex = template.HvtoE ?? 0;
                        Cmb_sec_e.SelectedIndex = template.LVtoE ?? 0;
                        cmb_prim_sec.SelectedIndex = template.HVtoLV ?? 0;

                        // No Load Loss Test
                        chkctpt.CheckState = template.CTRatio == 0 ? CheckState.Unchecked : CheckState.Checked;
                        cmbctRatio.Text = masterValues[(int)template.CTRatio];
                        cmbptRatio.Text = masterValues[(int)template.PTRatio];
                        txtGuarNoLoadLoss.Text = template.NoLoadLoass;
                        txtGuarNoLoadLossCurr.Text = template.NoLoadCurrent;

                        // Load Loss Test
                        chkctptLoadLoss.CheckState = template.CTRatioLoadLoss == 0 ? CheckState.Unchecked : CheckState.Checked;
                        cmbctRatioLoadLoss.Text = masterValues[(int)template.CTRatioLoadLoss];
                        cmbptRatioLoadLoss.Text = masterValues[(int)template.PTRatioLoadLoss];
                        txtLoadLossGuar.Text = template.GuaranteedLoadLoss100.ToString();

                        // IOVT Test
                        chkctptInduced.CheckState = template.CTRatioIOVT == null ? CheckState.Unchecked : CheckState.Checked;
                        cmbctRatioInduced.Text = masterValues[(int)template.CTRatioIOVT];
                        cmbptRatioInduced.Text = masterValues[(int)template.PTRatioIOVT];
                        txtInducedFreq.Text = template.FrqIOVT.ToString();
                        txtInducedTime.Text = template.Time.ToString();

                        // High Voltage Test
                        cmbTimeSourceTest.Text = masterValues[(int)template.TimeVoltageTest];
                        txtSourcehv.Text = template.HV_IOVT.ToString();
                        txtSourcelv.Text = template.LV_IOVT.ToString();

                        if (str == "LV")
                        {
                            btnTestingParameter.Visible = true;
                        }
                        else if (str == "HV")
                        {
                            rated_frq = templateData.Frequency;
                            btnTestingParameter1.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        private string _Set_Current_Range(decimal _value, UnitType _unit)
        {
            try
            {
                // Handle milliOhms logic first
                if (_unit == UnitType.milliOhms)
                {
                    return "10.0";
                }

                // Handle Ohms logic
                if (_unit == UnitType.Ohms)
                {
                    if (_value <= 2.5m)
                        return "10.0";

                    if (_value >= 2.6m && _value <= 4.9999m)
                        return "5.0";

                    if (_value >= 5.0m && _value <= 9.9999m)
                        return "2.0";

                    if (_value >= 10.0m && _value <= 14.9999m)
                        return "1.0";

                    if (_value >= 15.0m && _value <= 24.9999m)
                        return "0.5";

                    if (_value >= 25.0m && _value <= 200.0m)
                        return "0.100";

                    return "10.0"; // Default within Ohms if no range matches
                }

                return "10.0"; // Final fallback if Unit is undefined
            }
            catch (Exception ex)
            {
                return "10.0"; // Ensure a value is returned even on error
            }
        }
        private async Task Instrumentsetting()
        {
            try
            {
                var instrumentSettings = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();

                if (instrumentSettings != null && instrumentSettings.Any())
                {
                    foreach (var instrument in instrumentSettings)
                    {
                        switch (instrument.InstrumentType)
                        {
                            case "RO":
                                if (instrument.Id == 31)
                                {
                                    ChkVector.Enabled = true;
                                }
                                else
                                {
                                    ChkVector.Enabled = true;
                                }
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        #region LVSide Start Test
        private async Task StartTest()
        {
            try
            {
                // 1. Check for Freezed Data using Entity Framework logic
                // Assuming _freezeDataService is your EF-based service
                //var freezeDataList = await _freezeDataService.GetByMainIdAndSerialAsync(BulkMainID, SerialNo);

                //if (freezeDataList != null && freezeDataList.Any())
                //{
                //    MessageBox.Show($"You have already frozen data for serial number '{SerialNo}'.\nUnable to take test.");
                //    grptestparatmers2.Visible = false;
                //    return; // C# equivalent of Exit Sub
                //}
                //else
                //{
                //    grptestparatmers2.Visible = true;
                //}

                // 2. PLC Operation
                if (PanelOn)
                {
                    // Use 'using' block to ensure the PLC connection closes even if an error occurs
                    var plcIp = UtilityClass.GetConfig("PlcIP");
                    using (var st1 = new PLCEthernetReadWrite(plcIp))
                    {
                        st1.WriteWord("40101", 0);
                        st1.WriteWord("40102", 0);
                        st1.WriteWord("40003", 0);
                        st1.WriteWord("40004", 0);

                        st1.modcom.TCPClose();
                    }

                    StartTest_1 = true;

                    // 3. Form Navigation
                    // Check if form exists before closing to avoid NullReferenceException
                    //Application.OpenForms["FrmLVManual"]?.Close();

                    FunActiveForm(PLCAuto);
                }
            }
            catch (Exception ex)
            {
                // Log the error (Modified by Rohini)
                Module1.WriteLog(ex, "FrmBulkMain");
                MessageBox.Show("An error occurred during StartTest. Please check the logs.");
            }
        }
        #endregion
    }
}
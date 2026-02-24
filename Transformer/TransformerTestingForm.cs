using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Transformer
{
    public partial class TransformerTestingForm : Form
    {
        private readonly TransformerService _transformerService;
        private readonly MasterDataService _masterDataService;
        private readonly LotService _lotService;
        private readonly TestManager _testManager;
        //private Button _selectedTestButton;
        private System.Windows.Forms.Timer _slideTimer;
        private System.Windows.Forms.Timer _slideTimerRight;
        private int _targetWidth;
        private bool _isExpanding;
        private int _currentTransformerTestId = 1; // Default for demo

        public TransformerTestingForm(TransformerService transformerService, 
            MasterDataService masterDataService, TestManager testManager,LotService lotService)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _masterDataService = masterDataService;
            _testManager = testManager;
            _lotService = lotService;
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

            // Navigation button events
            //btnWindingResistance.Click += (s, e) => SelectTest(btnWindingResistance, "Winding Resistance");
            //btnVoltageRatio.Click += (s, e) => SelectTest(btnVoltageRatio, "Voltage Ratio");
            //btnInsulationResistance.Click += (s, e) => SelectTest(btnInsulationResistance, "Insulation Resistance");
            //btnNoLoadLoss.Click += (s, e) => SelectTest(btnNoLoadLoss, "No Load Loss");
            //btnLoadLoss.Click += (s, e) => SelectTest(btnLoadLoss, "Load Loss");
            //btnIOVTest.Click += (s, e) => SelectTest(btnIOVTest, "IOV Test");
            //btnHVTest.Click += (s, e) => SelectTest(btnHVTest, "HV Test");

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
                Label26_LV.Visible=true;
                cmbTapLV.Visible = true;
                var manufacturers = await _transformerService.GetAllAsync();
                cmbManufacturer.DataSource = manufacturers.ToList();
                cmbManufacturer.DisplayMember = "Make";
                cmbManufacturer.ValueMember = "Id";

                var lotNumbers = await _masterDataService.GetDropdownValuesAsync("LotNumber");
                cmbLotNo.Items.AddRange(lotNumbers.ToArray());
            }
            catch (Exception ex)
            {
                // Fallback data
                cmbManufacturer.Items.AddRange(new[] { "ABB", "Siemens", "Schneider Electric", "GE" });
                cmbLotNo.Items.AddRange(new[] { "LOT001", "LOT002", "LOT003" });
            }
        }

        //private void SelectTest(System.Windows.Forms.Button selectedButton, string testName)
        //{
        //    // Reset all navigation buttons
        //    ResetNavigationButtons();

        //    // Highlight selected button
        //    selectedButton.BackColor = Color.FromArgb(76, 175, 80);
        //    _selectedTestButton = selectedButton;

        //    // Load test content (placeholder)
        //    LoadTestContent(testName);
        //}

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

                var frmLot = new FrmLot(_masterDataService, _transformerService);
                frmLot.StartPosition = FormStartPosition.CenterScreen;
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
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using Transformer.Applications.Services;

namespace Transformer
{
    public partial class TransformerTestingForm : Form
    {
        private readonly TransformerService _transformerService;
        private readonly MasterDataService _masterDataService;
        private Button _selectedTestButton;
        private System.Windows.Forms.Timer _slideTimer;
        private System.Windows.Forms.Timer _slideTimerRight;
        private int _targetWidth;
        private bool _isExpanding;

        public TransformerTestingForm(TransformerService transformerService, MasterDataService masterDataService)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _masterDataService = masterDataService;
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
            SelectTest(btnWindingResistance, "Winding Resistance");
        }

        private async void LoadDefaultData()
        {
            try
            {
                var manufacturers = await _masterDataService.GetDropdownValuesAsync("Manufacturer");
                cmbManufacturer.Items.AddRange(manufacturers.ToArray());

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

        private void SelectTest(Button selectedButton, string testName)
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

            dgvVoltageRatio.Columns[0].Width = label12.Width - padding;
            dgvVoltageRatio.Columns[1].Width = label13.Width;
            dgvVoltageRatio.Columns[2].Width = label15.Width;
            dgvVoltageRatio.Columns[3].Width = label16.Width;
            dgvVoltageRatio.Columns[4].Width = lblhvVoltage.Width;
            dgvVoltageRatio.Columns[5].Width = lbllvVoltage.Width;
            dgvVoltageRatio.Columns[6].Width = lblRatio.Width;
            dgvVoltageRatio.ScrollBars = ScrollBars.None;

            dgvInsulationResistance.Columns[0].Width = label34.Width - padding;
            dgvInsulationResistance.Columns[1].Width = label36.Width;
            dgvInsulationResistance.Columns[2].Width = label36.Width;
            dgvInsulationResistance.Columns[3].Width = label42.Width;
            dgvInsulationResistance.ScrollBars = ScrollBars.None;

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
            // Generate new lot logic
            MessageBox.Show("Generate Lot functionality", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            // Print report logic
            MessageBox.Show("Print Report functionality", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbLotNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Image selection area
            var pnlImages = new FlowLayoutPanel
            {
                Location = new Point(10, 50),
                Size = new Size(560, 480),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = true,
                BackgroundImage = (Image)Properties.Resources.ResourceManager.GetObject("Transfor"),   // 👈 resource image
                BackgroundImageLayout = ImageLayout.Stretch        // or Zoom
            };
            pnlImages.BackgroundImage = (Image)Properties.Resources.ResourceManager.GetObject("Transfor");
            int lot = Convert.ToInt32(cmbLotNo.Text);

            // Add sample images
            for (int i = 1; i <= lot; i++)
            {
                var sampleImage = new Bitmap(100, 100);
                using (var g = Graphics.FromImage(sampleImage))
                {
                    g.FillRectangle(Brushes.LightGray, 0, 0, 100, 100);
                    g.DrawString($"IMG {i}", new Font("Arial", 12), Brushes.Black, 25, 40);
                }
                var testName = "ABC";
                var imageTile = new ImageTile($"IMG-{testName.Substring(0, 2).ToUpper()}-{i:D3}", sampleImage);
                imageTile.ImageSelected += ImageTile_Selected;
                pnlImages.Controls.Add(imageTile);
            }

            pnlLeftSlider.Controls.Add(pnlImages);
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

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
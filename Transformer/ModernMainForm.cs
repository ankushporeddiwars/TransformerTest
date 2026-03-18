using Microsoft.Extensions.DependencyInjection;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Repositories;

namespace Transformer
{
    /// <summary>
    /// ModernMainForm - Complete CRUD Implementation for TransformerTest Entity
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
    public partial class ModernMainForm : Form
    {
        private readonly TransformerService _transformerService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger _logger;
        private TransformerTest _currentTransformer;
        private bool _isEditMode = false;
        private bool _isLoading = false; // Class-level flag
        public ModernMainForm(TransformerService transformerService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _serviceProvider = serviceProvider;
            _logger = new Transformer.Infrastructure.Services.FileLogger();
            _logger.LogInfo("ModernMainForm initialized");
            SetupModernStyling();
            SetupEventHandlers();
        }

        private void SetupModernStyling()
        {
            // Add rounded corners and shadows to panels
            pnlDesignData.Paint += Panel_Paint;
            //pnlActions.Paint += Panel_Paint;

            // Add hover effects to buttons
            AddButtonHoverEffects();
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            Rectangle rect = new Rectangle(0, 0, panel.Width, panel.Height);

            using (GraphicsPath path = GetRoundedRectangle(rect, 12))
            {
                // Draw shadow
                Rectangle shadowRect = new Rectangle(3, 3, rect.Width, rect.Height);
                using (GraphicsPath shadowPath = GetRoundedRectangle(shadowRect, 12))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    e.Graphics.FillPath(shadowBrush, shadowPath);
                }

                // Draw panel background
                using (SolidBrush panelBrush = new SolidBrush(panel.BackColor))
                {
                    e.Graphics.FillPath(panelBrush, path);
                }
            }
        }

        private void AddButtonHoverEffects()
        {
            foreach (Control control in this.Controls)
            {
                AddHoverEffectsToContainer(control);
            }
        }

        private void AddHoverEffectsToContainer(Control container)
        {
            foreach (Control control in container.Controls)
            {
                if (control is Button btn)
                {
                    Color originalColor = btn.BackColor;
                    btn.MouseEnter += (s, e) => btn.BackColor = LightenColor(originalColor, 20);
                    btn.MouseLeave += (s, e) => btn.BackColor = originalColor;
                }

                if (control.HasChildren)
                {
                    AddHoverEffectsToContainer(control);
                }
            }
        }

        private Color LightenColor(Color color, int amount)
        {
            return Color.FromArgb(
                Math.Min(255, color.R + amount),
                Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount)
            );
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Main button clicked - showing context menu");
            ContextMenuStrip menu = new ContextMenuStrip();
            var newItem = menu.Items.Add("➕ New Transformer");
            var editItem = menu.Items.Add("✏️ Edit Transformer");
            var test = menu.Items.Add("✏️ Test Transformer");
            var Tempraturetest = menu.Items.Add("🌡️ Temperature Rise Test");

            newItem.Click += (s, args) =>
            {
                _logger.LogInfo("New Transformer menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var designDataService = _serviceProvider.GetRequiredService<DesignTemplate>();
                var userManagementService = _serviceProvider.GetRequiredService<UserManagementService>();                 
                OpenChildForm(new NewTransformerForm(_transformerService, masterDataService, designDataService, "New Transformer - Entry", userManagementService));
            };
            Tempraturetest.Click += (s, args) =>
            {
                _logger.LogInfo("Temperature Rise Test menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var transformerRepository = _serviceProvider.GetRequiredService<TransformerRepository>();
                var tempratureRiseTestRepository = _serviceProvider.GetRequiredService<TemperatureRiseTestRepository>();
                OpenChildForm(new TemperatureRiseTestForm(tempratureRiseTestRepository, transformerRepository, masterDataService));
            };
            test.Click += (gs, gargs) =>
            {
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var testManager = _serviceProvider.GetRequiredService<TestManager>();
                var lot = _serviceProvider.GetRequiredService<LotService>();
                var instrumentService = _serviceProvider.GetRequiredService<InstrumentSettingsService>();
                var designTemplate = _serviceProvider.GetRequiredService<DesignTemplate>();
                var trippingSettingsService = _serviceProvider.GetRequiredService<TrippingSettingsService>();
                var dbContext = _serviceProvider.GetRequiredService<Transformer.Infrastructure.Data.AppDbContext>();
                var logger = _serviceProvider.GetRequiredService<Transformer.Applications.Interfaces.ILogger>();
                var user = _serviceProvider.GetRequiredService<UserManagementService>();
                OpenChildForm(new TransformerTestingForm(_transformerService, masterDataService, testManager, lot, instrumentService, designTemplate, trippingSettingsService, dbContext, logger, user));
            };
            menu.Show(btnMain, new Point(0, btnMain.Height));
        }

        private void OpenChildForm(Form childForm)
        {
            // Hide existing content
            pnlDesignData.Visible = false;
            //tabControl.Visible = false;
            //pnlActions.Visible = false;
            // Set up child form
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.Margin = new Padding(0, 100, 0, 0);

            // Add to main form below header
            this.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();

            // Handle child form closing
            childForm.FormClosed += (s, e) =>
            {
                pnlDesignData.Visible = true;
                //tabControl.Visible = true;
                // pnlActions.Visible = true;
            };
        }

        private void btnInstruments_Click(object sender, EventArgs e)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            var instrumentSettings = menu.Items.Add("🔧 Instrument Settings");
            var multimeter = menu.Items.Add("🔌 Multimeter");
            menu.Items.Add("⚡ Power Analyzer");
            menu.Items.Add("🔋 Oscilloscope");

            instrumentSettings.Click += (s, args) =>
            {
                var instrumentService = _serviceProvider.GetRequiredService<InstrumentSettingsService>();
                OpenChildForm(new InstrumentSettingsForm(instrumentService));
            };

            multimeter.Click += (s, args) => OpenChildForm(new MaterialDesignForm());
            menu.Show(btnInstruments, new Point(0, btnInstruments.Height));
        }

        private void btnUtility_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("Utilities button clicked - showing context menu");
            ContextMenuStrip menu = new ContextMenuStrip();
            var reportDetails = menu.Items.Add("📄 Report Header");
            var userManagement = menu.Items.Add("👥 User Management");
            var trippingSettings = menu.Items.Add("⚠️ Tripping Settings");
            var designData = menu.Items.Add("📊 Design Data");

            reportDetails.Click += (s, args) =>
            {
                _logger.LogInfo("Report Header menu item selected");
                var reportHeaderService = _serviceProvider.GetRequiredService<ReportHeaderService>();
                OpenChildForm(new ReportDetails(reportHeaderService));
            };

            userManagement.Click += (s, args) =>
            {
                _logger.LogInfo("User Management menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var userService = _serviceProvider.GetRequiredService<UserManagementService>();
                OpenChildForm(new UserManagementForm(userService, masterDataService));
            };

            trippingSettings.Click += (s, args) =>
            {
                _logger.LogInfo("Tripping Settings menu item selected");
                var trippingService = _serviceProvider.GetRequiredService<TrippingSettingsService>();
                OpenChildForm(new TrippingSettingsForm(trippingService));
            };

            designData.Click += (s, args) =>
            {
                _logger.LogInfo("Design Data menu item selected");
                var masterDataService = _serviceProvider.GetRequiredService<MasterDataService>();
                var designTemplateService = _serviceProvider.GetRequiredService<DesignTemplate>();
                OpenChildForm(new TransformerDesign(designTemplateService, masterDataService));
            };
            menu.Show(btnUtility, new Point(0, btnUtility.Height));
        }

        private void SetupEventHandlers()
        {
            btnNew.Click += BtnNew_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnClose.Click += BtnClose_Click;
            cmbTransformers.SelectedIndexChanged += CmbTransformers_SelectedIndexChanged;

            // Add context menu for delete functionality
            var contextMenu = new ContextMenuStrip();
            var deleteItem = contextMenu.Items.Add("🗑️ Delete Transformer");
            deleteItem.Click += DeleteItem_Click;
            cmbTransformers.ContextMenuStrip = contextMenu;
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
                // Always wrap async void in try-catch!
                MessageBox.Show($"Error loading data: {ex.Message}");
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
                dgvVoltageRatio.Columns[2].Width = label14.Width;
                dgvVoltageRatio.Columns[3].Width = label14.Width;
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


                //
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

                var loadLossWidth = label63.Width;
                dgvLoadLoss.AllowUserToAddRows = false;
                dgvLoadLoss.Columns[0].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[1].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[2].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[3].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[4].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[5].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[6].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[7].Width = noLoadLossWidth;
                dgvLoadLoss.Columns[8].Width = noLoadLossWidth;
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
                _logger.LogError($"Error loading transformers: {ex.Message}");
                MessageBox.Show($"Error loading transformers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void CmbTransformers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTransformers.SelectedValue == null || cmbTransformers.Text == "Select One") return;
            if (!int.TryParse(cmbTransformers.SelectedValue.ToString(), out int transformerId) || transformerId == 0) return;

            await LoadTransformerDataAsync(transformerId);
        }

        private async Task LoadTransformerDataAsync(int transformerId)
        {
            try
            {
                _logger.LogInfo($"Loading transformer data for ID: {transformerId}");
                _currentTransformer = await _transformerService.GetByIdAsync(transformerId);

                if (_currentTransformer != null)
                {
                    PopulateFormFields(_currentTransformer);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading transformer data: {ex.Message}");
                MessageBox.Show($"Error loading transformer data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFormFields(TransformerTest transformer)
        {
            // Populate basic fields
            txtTemprature.Text = transformer.RefTemprature?.ToString() ?? "";
            txtNoLoadLossPTR.Text = transformer.PTRatio?.ToString() ?? "";
            txtNoLoadLossCTR.Text = transformer.CTRatio?.ToString() ?? "";
            txtNoLoadLossFrequency.Text = transformer.Frequency.ToString();
            txtInducedPTR.Text = transformer.PTRatioIOVT?.ToString() ?? "";
            txtInducedCTR.Text = transformer.CTRatioIOVT?.ToString() ?? "";
            txtInducedOverVoltage.Text = transformer.Notes ?? "";
            txtHvVoltage.Text = transformer.HV_IOVT?.ToString() ?? "";
            txtLVVoltage.Text = transformer.LV_IOVT?.ToString() ?? "";

            // Initialize DataGridViews with sample data
            InitializeDataGridViews();
        }

        private void InitializeDataGridViews()
        {
            // Initialize Winding Resistance DataGridView
            if (dgvWindingResistance.Rows.Count == 0)
            {
                dgvWindingResistance.Rows.Add("1", "25", "0.0", "0.0", "0.0", "0.0");
            }

            // Initialize Voltage Ratio DataGridView
            if (dgvVoltageRatio.Rows.Count == 0)
            {
                dgvVoltageRatio.Rows.Add("1", "25", "0.0", "0.0");
            }

            // Initialize No Load Loss DataGridView
            if (dgvNoLoadLoss.Rows.Count == 0)
            {
                dgvNoLoadLoss.Rows.Add("1", "25", "0.0", "0.0", "0.0", "0.0", "0.0", "0.0", "0.0");
            }

            // Initialize Load Loss DataGridView
            if (dgvLoadLoss.Rows.Count == 0)
            {
                dgvLoadLoss.Rows.Add("1", "25", "0.0", "0.0", "0.0", "0.0", "0.0", "0.0", "0.0");
            }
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

                // Validate required fields
                if (!ValidateFormData())
                {
                    return;
                }

                _logger.LogInfo($"Save transformer button clicked. IsEdit: {_isEditMode}");

                // Collect data from form fields
                CollectFormData(_currentTransformer);

                if (_isEditMode)
                {
                    await _transformerService.UpdateAsync(_currentTransformer);
                    _logger.LogInfo($"Transformer updated successfully: {_currentTransformer.Id}");
                    MessageBox.Show("Transformer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var savedTransformer = await _transformerService.CreateAsync(_currentTransformer);
                    _currentTransformer = savedTransformer;
                    _logger.LogInfo($"Transformer created successfully: {savedTransformer.Id}");
                    MessageBox.Show("Transformer created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadTransformersAsync();
                SetFormMode(false);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving transformer: {ex.Message}");
                MessageBox.Show($"Error saving transformer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (int.TryParse(txtNoLoadLossPTR.Text, out int ptrNoLoad))
                transformer.PTRatio = ptrNoLoad;

            if (int.TryParse(txtNoLoadLossCTR.Text, out int ctrNoLoad))
                transformer.CTRatio = ctrNoLoad;

            if (decimal.TryParse(txtNoLoadLossFrequency.Text, out decimal freq))
                transformer.Frequency = freq;

            if (int.TryParse(txtInducedPTR.Text, out int ptrInduced))
                transformer.PTRatioIOVT = ptrInduced;

            if (int.TryParse(txtInducedCTR.Text, out int ctrInduced))
                transformer.CTRatioIOVT = ctrInduced;

            transformer.Notes = txtInducedOverVoltage.Text;

            if (decimal.TryParse(txtHvVoltage.Text, out decimal hvVolt))
                transformer.HV_IOVT = hvVolt;

            if (decimal.TryParse(txtLVVoltage.Text, out decimal lvVolt))
                transformer.LV_IOVT = lvVolt;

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
            txtInducedPTR.Clear();
            txtInducedCTR.Clear();
            txtInducedOverVoltage.Clear();
            txtHvVoltage.Clear();
            txtLVVoltage.Clear();

            // Clear DataGridViews
            dgvWindingResistance.Rows.Clear();
            dgvVoltageRatio.Rows.Clear();
            dgvNoLoadLoss.Rows.Clear();
            dgvLoadLoss.Rows.Clear();

            InitializeDataGridViews();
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
                        _logger.LogError($"Error deleting transformer: {ex.Message}");
                        MessageBox.Show($"Error deleting transformer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            // Enable/disable form controls based on mode
            txtTemprature.Enabled = editMode;
            txtNoLoadLossPTR.Enabled = editMode;
            txtNoLoadLossCTR.Enabled = editMode;
            txtNoLoadLossFrequency.Enabled = editMode;
            txtInducedPTR.Enabled = editMode;
            txtInducedCTR.Enabled = editMode;
            txtInducedOverVoltage.Enabled = editMode;
            txtHvVoltage.Enabled = editMode;
            txtLVVoltage.Enabled = editMode;

            // Enable/disable DataGridViews
            dgvWindingResistance.Enabled = editMode;
            dgvVoltageRatio.Enabled = editMode;
            dgvNoLoadLoss.Enabled = editMode;
            dgvLoadLoss.Enabled = editMode;

            // Control button states
            btnNew.Enabled = !editMode;
            btnEdit.Enabled = !editMode && _currentTransformer != null;
            btnSave.Enabled = editMode;
            btnClose.Enabled = editMode;
            cmbTransformers.Enabled = !editMode;
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
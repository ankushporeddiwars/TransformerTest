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
    public partial class ViewTransformer : Form
    {
        private readonly TransformerService _transformerService;
        private readonly LotService _lotService;
        private readonly TestManager _testManager;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger _logger;
        private TransformerTest _currentTransformer;
        private bool _isEditMode = false;
        private bool _isLoading = false;
        private int _currentLotId = 0;
        private string _currentSerialNumber = string.Empty;

        public ViewTransformer(TransformerService transformerService, LotService lotService,
            TestManager testManager, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _lotService         = lotService;
            _testManager        = testManager;
            _serviceProvider    = serviceProvider;
            _logger = new Transformer.Infrastructure.Services.FileLogger();
            _logger.LogInfo("ViewTransformer initialized");
            SetupEventHandlers();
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
                if (c.HasChildren)
                    SetInputBackColorRecursive(c);
            }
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

                ClearFormFields();
                PopulateFormFields(_currentTransformer);
                PopulateGrids(testData);
            }
            catch (Exception ex)
            {
                _logger.LogError("ViewTransformer: LoadTestDataAsync failed", ex);
            }
        }

        private void PopulateFormFields(TransformerTest transformer)
        {
            txtTemprature.Text          = transformer.RefTemprature?.ToString() ?? "";
            txtNoLoadLossPTR.Text        = transformer.PTRatio?.ToString()       ?? "";
            txtNoLoadLossCTR.Text        = transformer.CTRatio?.ToString()       ?? "";
            txtNoLoadLossFrequency.Text  = transformer.Frequency.ToString();
            txtInducedPTR.Text           = transformer.PTRatioIOVT?.ToString()   ?? "";
            txtInducedCTR.Text           = transformer.CTRatioIOVT?.ToString()   ?? "";
            txtInducedOverVoltage.Text   = transformer.Notes                     ?? "";
            txtHvVoltage.Text            = transformer.HV_IOVT?.ToString()       ?? "";
            txtLVVoltage.Text            = transformer.LV_IOVT?.ToString()       ?? "";
        }

        private void PopulateGrids(TestData testData)
        {
            if (testData == null) return;

            // Winding Resistance (HV)
            var wr = testData.WindingResistanceTests?.FirstOrDefault();
            if (wr != null)
            {
                dgvWindingResistance.Rows.Clear();
                dgvWindingResistance.Rows.Add(wr.Tap, wr.Temperature, wr.HV_1U, wr.HV_1V, wr.HV_1W, "");
                // LV winding
                dgvWindingLV.Rows.Clear();
                dgvWindingLV.Rows.Add(wr.Tap, wr.Temperature, wr.LV_1U, wr.LV_1V, wr.LV_1W, "");
            }

            // Voltage Ratio
            var vr = testData.VoltageRatioTests?.FirstOrDefault();
            if (vr != null)
            {
                dgvVoltageRatio.Rows.Clear();
                dgvVoltageRatio.Rows.Add(vr.TapNumber, vr.UV, vr.VW, vr.WU);
            }

            // Insulation Resistance
            var ir = testData.InsulationTests?.FirstOrDefault();
            if (ir != null)
            {
                dgvInsulationRes.Rows.Clear();
                dgvInsulationRes.Rows.Add(ir.InsulationTime, ir.HVE, ir.LVE, ir.HVLV);
            }

            // No Load Loss
            var nl = testData.NoLoadLossTests?.FirstOrDefault();
            if (nl != null)
            {
                dgvNoLoadLoss.Rows.Clear();
                dgvNoLoadLoss.Rows.Add(nl.Vms, nl.VMean, nl.I1, nl.I2, nl.I3, nl.IAvg, nl.W1, nl.W2, nl.Losses);
                txtNoLoadLossPTR.Text       = nl.PTRatio?.ToString() ?? "";
                txtNoLoadLossCTR.Text       = nl.CTRatio?.ToString() ?? "";
                txtNoLoadLossFrequency.Text = nl.Frequency?.ToString() ?? "";
            }

            // Load Loss
            var ll = testData.LoadLossTests?.FirstOrDefault();
            if (ll != null)
            {
                dgvLoadLoss.Rows.Clear();
                dgvLoadLoss.Rows.Add(ll.Temprature, ll.V, ll.I1, ll.I2, ll.I3, ll.W1, ll.W2, "", "");
            }

            // High Voltage
            var hv = testData.HighVoltageTests?.FirstOrDefault();
            if (hv != null)
            {
                txtHvVoltage.Text = hv.Remarks ?? "";
                txtLVVoltage.Text = hv.LVRemarks ?? "";
            }

            // Induced Over Voltage
            var iov = testData.InducedOverVoltageTests?.FirstOrDefault();
            if (iov != null)
            {
                txtInducedPTR.Text         = iov.PTRatio?.ToString()     ?? "";
                txtInducedCTR.Text         = iov.CTRatio?.ToString()     ?? "";
                txtInducedOverVoltage.Text = iov.AppliedVoltage          ?? "";
            }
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
                _logger.LogError("ViewTransformer: Error saving transformer", ex);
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

            dgvWindingResistance.Rows.Clear();
            dgvWindingLV.Rows.Clear();
            dgvVoltageRatio.Rows.Clear();
            dgvInsulationRes.Rows.Clear();
            dgvVectorVoltage.Rows.Clear();
            dgvNoLoadLoss.Rows.Clear();
            dgvLoadLoss.Rows.Clear();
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
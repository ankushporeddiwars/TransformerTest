using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class TrippingSettingsForm : MaterialSkin.Controls.MaterialForm
    {
        private readonly TrippingSettingsService _trippingSettingsService;
        private readonly ILogger _logger;
        private TrippingSettings _currentTrippingSettings;
        private bool _isEditMode = false;

        public TrippingSettingsForm(TrippingSettingsService trippingSettingsService, ILogger logger)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _trippingSettingsService = trippingSettingsService;
            _logger = logger;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Load += TrippingSettingsForm_Load;
            btnNew.Click += BtnNew_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
            dgvTrippingSettings.SelectionChanged += DgvTrippingSettings_SelectionChanged;
            
            SetButtonStates(false);
            LoadTestTypes();
            LoadUnits();
        }

        private void LoadTestTypes()
        {
            cmbTestType.Items.AddRange(new string[] {
                "Winding Resistance",
                "Voltage Ratio",
                "Insulation Resistance",
                "No Load Loss",
                "Load Loss",
                "Induced Over Voltage",
                "High Voltage"
            });
        }

        private void LoadUnits()
        {
            cmbUnit.Items.AddRange(new string[] {
                "Ω", "mΩ", "kΩ", "MΩ",
                "V", "kV", "mV",
                "A", "mA", "kA",
                "W", "kW", "MW",
                "%", "Hz", "s"
            });
        }

        private async void TrippingSettingsForm_Load(object sender, EventArgs e)
        {
            await LoadTrippingSettingsAsync();
        }

        private async Task LoadTrippingSettingsAsync()
        {
            try
            {
                var settings = await _trippingSettingsService.GetAllTrippingSettingsAsync();
                dgvTrippingSettings.DataSource = settings.ToList();
                
                // Configure DataGridView columns
                if (dgvTrippingSettings.Columns.Count > 0)
                {
                    dgvTrippingSettings.Columns["Id"].Visible = false;
                    dgvTrippingSettings.Columns["CreatedDate"].HeaderText = "Created";
                    dgvTrippingSettings.Columns["ModifiedDate"].HeaderText = "Modified";
                    dgvTrippingSettings.Columns["TestType"].HeaderText = "Test Type";
                    dgvTrippingSettings.Columns["MinValue"].HeaderText = "Min Value";
                    dgvTrippingSettings.Columns["MaxValue"].HeaderText = "Max Value";
                    dgvTrippingSettings.Columns["Unit"].HeaderText = "Unit";
                    dgvTrippingSettings.Columns["IsEnabled"].HeaderText = "Enabled";
                    dgvTrippingSettings.Columns["Description"].HeaderText = "Description";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TrippingSettingsForm: Error loading tripping settings", ex);
            }
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentTrippingSettings = new TrippingSettings();
            ClearForm();
            SetButtonStates(true);
            cmbTestType.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTrippingSettings.SelectedRows.Count > 0)
            {
                _isEditMode = true;
                var selectedSettings = (TrippingSettings)dgvTrippingSettings.SelectedRows[0].DataBoundItem;
                _currentTrippingSettings = selectedSettings;
                PopulateForm(selectedSettings);
                SetButtonStates(true);
                cmbTestType.Focus();
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                _currentTrippingSettings.TestType = cmbTestType.Text;
                _currentTrippingSettings.MinValue = decimal.Parse(txtMinValue.Text);
                _currentTrippingSettings.MaxValue = decimal.Parse(txtMaxValue.Text);
                _currentTrippingSettings.Unit = cmbUnit.Text;
                _currentTrippingSettings.IsEnabled = chkIsEnabled.Checked;
                _currentTrippingSettings.Description = txtDescription.Text.Trim();

                if (_isEditMode)
                {
                    await _trippingSettingsService.UpdateTrippingSettingsAsync(_currentTrippingSettings);
                    MessageBox.Show("Tripping settings updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _trippingSettingsService.CreateTrippingSettingsAsync(_currentTrippingSettings);
                    MessageBox.Show("Tripping settings created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadTrippingSettingsAsync();
                ClearForm();
                SetButtonStates(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("TrippingSettingsForm: Error saving tripping settings", ex);
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTrippingSettings.SelectedRows.Count > 0)
            {
                var selectedSettings = (TrippingSettings)dgvTrippingSettings.SelectedRows[0].DataBoundItem;
                
                var result = MessageBox.Show($"Are you sure you want to delete tripping setting for '{selectedSettings.TestType}'?", 
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        await _trippingSettingsService.DeleteTrippingSettingsAsync(selectedSettings.Id);
                        MessageBox.Show("Tripping settings deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadTrippingSettingsAsync();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("TrippingSettingsForm: Error deleting tripping settings", ex);
                    }
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetButtonStates(false);
        }

        private void DgvTrippingSettings_SelectionChanged(object sender, EventArgs e)
        {
            btnEdit.Enabled = dgvTrippingSettings.SelectedRows.Count > 0;
            btnDelete.Enabled = dgvTrippingSettings.SelectedRows.Count > 0;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(cmbTestType.Text))
            {
                MessageBox.Show("Test Type is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTestType.Focus();
                return false;
            }

            if (!decimal.TryParse(txtMinValue.Text, out _))
            {
                MessageBox.Show("Min Value must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMinValue.Focus();
                return false;
            }

            if (!decimal.TryParse(txtMaxValue.Text, out _))
            {
                MessageBox.Show("Max Value must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaxValue.Focus();
                return false;
            }

            if (decimal.Parse(txtMinValue.Text) >= decimal.Parse(txtMaxValue.Text))
            {
                MessageBox.Show("Min Value must be less than Max Value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMinValue.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbUnit.Text))
            {
                MessageBox.Show("Unit is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbUnit.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            cmbTestType.SelectedIndex = -1;
            txtMinValue.Clear();
            txtMaxValue.Clear();
            cmbUnit.SelectedIndex = -1;
            chkIsEnabled.Checked = true;
            txtDescription.Clear();
        }

        private void PopulateForm(TrippingSettings settings)
        {
            cmbTestType.Text = settings.TestType;
            txtMinValue.Text = settings.MinValue.ToString();
            txtMaxValue.Text = settings.MaxValue.ToString();
            cmbUnit.Text = settings.Unit;
            chkIsEnabled.Checked = settings.IsEnabled;
            txtDescription.Text = settings.Description;
        }

        private void SetButtonStates(bool isEditing)
        {
            btnNew.Enabled = !isEditing;
            btnEdit.Enabled = !isEditing && dgvTrippingSettings.SelectedRows.Count > 0;
            btnSave.Enabled = isEditing;
            btnCancel.Enabled = isEditing;
            btnDelete.Enabled = !isEditing && dgvTrippingSettings.SelectedRows.Count > 0;
            
            // Enable/disable form controls
            cmbTestType.Enabled = isEditing;
            txtMinValue.Enabled = isEditing;
            txtMaxValue.Enabled = isEditing;
            cmbUnit.Enabled = isEditing;
            chkIsEnabled.Enabled = isEditing;
            txtDescription.Enabled = isEditing;
        }
    }
}
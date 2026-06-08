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
    public partial class InstrumentSettingsForm : MaterialSkin.Controls.MaterialForm
    {
        private readonly InstrumentSettingsService _instrumentSettingsService;
        private readonly ILogger _logger;
        private InstrumentSettings _currentInstrumentSettings;
        private bool _isEditMode = false;

        public InstrumentSettingsForm(InstrumentSettingsService instrumentSettingsService, ILogger logger)
        {
            InitializeComponent();
            _instrumentSettingsService = instrumentSettingsService;
            _logger = logger;
            SetupMaterialDesign();
            SetupForm();
        }

        private void SetupMaterialDesign()
        {
            var manager = MaterialSkin.MaterialSkinManager.Instance;
            manager.AddFormToManage(this);
            manager.Theme = MaterialSkin.MaterialSkinManager.Themes.LIGHT;
            manager.ColorScheme = new MaterialSkin.ColorScheme(
                MaterialSkin.Primary.Green600, MaterialSkin.Primary.Green700,
                MaterialSkin.Primary.Green200, MaterialSkin.Accent.Green200,
                MaterialSkin.TextShade.WHITE
            );
            SetFontRecursive(this, 10F);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Restore button BackColors overridden by MaterialSkin
            btnNew.BackColor = Color.FromArgb(168, 85, 247);
            btnEdit.BackColor = Color.FromArgb(59, 130, 246);
            btnSave.BackColor = Color.FromArgb(67, 160, 71);
            btnDelete.BackColor = Color.FromArgb(244, 67, 54);
            btnCancel.BackColor = Color.FromArgb(107, 114, 128);
            foreach (var btn in new[] { btnNew, btnEdit, btnSave, btnDelete, btnCancel })
            {
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.UseVisualStyleBackColor = false;
            }
            // White background for inputs, black text for labels
            SetInputBackColorRecursive(this);
        }

        private static void SetFontRecursive(Control parent, float size)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MaterialSkin.Controls.MaterialButton ||
                    c is MaterialSkin.Controls.MaterialLabel ||
                    c is MaterialSkin.Controls.MaterialTextBox)
                    continue;
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle)
                    continue;
                var savedSize = c.Size;
                c.Font = new Font(c.Font.FontFamily, size, c.Font.Style);
                c.Size = savedSize;
                if (c.HasChildren) SetFontRecursive(c, size);
            }
        }

        private static void SetInputBackColorRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RichTextBox)
                    c.BackColor = Color.White;
                else if (c is Label lbl && lbl.ForeColor != Color.White)
                    lbl.ForeColor = Color.Black;
                if (c.HasChildren) SetInputBackColorRecursive(c);
            }
        }

        private void SetupForm()
        {
            this.Load += InstrumentSettingsForm_Load;
            btnNew.Click += BtnNew_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
            dgvInstrumentSettings.SelectionChanged += DgvInstrumentSettings_SelectionChanged;

            SetButtonStates(false);
            LoadInstrumentTypes();
            LoadComPorts();
            LoadBaudRates();
            LoadParityOptions();
            LoadStopBitsOptions();
        }

        private void LoadInstrumentTypes()
        {
            cmbInstrumentType.Items.AddRange(new string[] {
                "Winding Resistance",
                "Power Analyzer",
                "Ratio meter",
                "Insulation Resistance",
                "PLC"
            });
        }

        private void LoadComPorts()
        {
            cmbComPort.Items.AddRange(new string[] {
                "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8"
            });
        }

        private void LoadBaudRates()
        {
            cmbBaudRate.Items.AddRange(new string[] {
                "9600", "19200", "38400", "57600", "115200"
            });
        }

        private void LoadParityOptions()
        {
            cmbParity.Items.AddRange(new string[] {
                "None", "Odd", "Even", "Mark", "Space"
            });
        }

        private void LoadStopBitsOptions()
        {
            cmbStopBits.Items.AddRange(new string[] {
                "1", "1.5", "2"
            });
        }

        private async void InstrumentSettingsForm_Load(object sender, EventArgs e)
        {
            await LoadInstrumentSettingsAsync();
        }

        private async Task LoadInstrumentSettingsAsync()
        {
            try
            {
                var settings = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();
                dgvInstrumentSettings.DataSource = settings.ToList();

                // Configure DataGridView columns
                if (dgvInstrumentSettings.Columns.Count > 0)
                {
                    dgvInstrumentSettings.Columns["Id"].Visible = false;
                    dgvInstrumentSettings.Columns["ConnectionString"].Visible = false;
                    dgvInstrumentSettings.Columns["Scanners"].Visible = false;
                    dgvInstrumentSettings.Columns["CreatedDate"].HeaderText = "Created";
                    dgvInstrumentSettings.Columns["ModifiedDate"].HeaderText = "Modified";
                    dgvInstrumentSettings.Columns["InstrumentName"].HeaderText = "Name";
                    dgvInstrumentSettings.Columns["InstrumentType"].HeaderText = "Type";
                    dgvInstrumentSettings.Columns["ComPort"].HeaderText = "Port";
                    dgvInstrumentSettings.Columns["BaudRate"].HeaderText = "Baud";
                    dgvInstrumentSettings.Columns["IsEnabled"].HeaderText = "Enabled";
                    dgvInstrumentSettings.Columns["MeterSerialNumber"].HeaderText = "Meter S/N";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("InstrumentSettingsForm: Error loading instrument settings", ex);
            }
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            _isEditMode = false;
            _currentInstrumentSettings = new InstrumentSettings();
            ClearForm();
            SetButtonStates(true);
            txtInstrumentName.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvInstrumentSettings.SelectedRows.Count > 0)
            {
                _isEditMode = true;
                var selectedSettings = (InstrumentSettings)dgvInstrumentSettings.SelectedRows[0].DataBoundItem;
                _currentInstrumentSettings = selectedSettings;
                PopulateForm(selectedSettings);
                SetButtonStates(true);
                txtInstrumentName.Focus();
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                _currentInstrumentSettings.InstrumentName = txtInstrumentName.Text.Trim();
                _currentInstrumentSettings.InstrumentType = cmbInstrumentType.Text;
                _currentInstrumentSettings.ConnectionString = cmbConnectionString.Text;
                _currentInstrumentSettings.ComPort = cmbComPort.Text;
                _currentInstrumentSettings.BaudRate = int.Parse(cmbBaudRate.Text);
                _currentInstrumentSettings.DataBits = int.Parse(txtDataBits.Text);
                _currentInstrumentSettings.Parity = cmbParity.Text;
                _currentInstrumentSettings.StopBits = cmbStopBits.Text;
                _currentInstrumentSettings.Timeout = int.Parse(txtTimeout.Text);
                _currentInstrumentSettings.IsEnabled = chkIsEnabled.Checked;
                _currentInstrumentSettings.CalibrationDate = dtpCalibrationDate.Value.ToShortDateString();
                _currentInstrumentSettings.CalibrationDueDate = dtpCalibrationDue.Value.ToShortDateString();
                _currentInstrumentSettings.MeterSerialNumber = string.IsNullOrWhiteSpace(txtMeterSerialNumber.Text)
                    ? null
                    : txtMeterSerialNumber.Text.Trim();

                if (_isEditMode)
                {
                    await _instrumentSettingsService.UpdateInstrumentSettingsAsync(_currentInstrumentSettings);
                    MessageBox.Show("Instrument settings updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _instrumentSettingsService.CreateInstrumentSettingsAsync(_currentInstrumentSettings);
                    MessageBox.Show("Instrument settings created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadInstrumentSettingsAsync();
                ClearForm();
                SetButtonStates(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("InstrumentSettingsForm: Error saving instrument settings", ex);
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInstrumentSettings.SelectedRows.Count > 0)
            {
                var selectedSettings = (InstrumentSettings)dgvInstrumentSettings.SelectedRows[0].DataBoundItem;

                var result = MessageBox.Show($"Are you sure you want to delete instrument '{selectedSettings.InstrumentName}'?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        await _instrumentSettingsService.DeleteInstrumentSettingsAsync(selectedSettings.Id);
                        MessageBox.Show("Instrument settings deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadInstrumentSettingsAsync();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("InstrumentSettingsForm: Error deleting instrument settings", ex);
                    }
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetButtonStates(false);
        }

        private void DgvInstrumentSettings_SelectionChanged(object sender, EventArgs e)
        {
            btnEdit.Enabled = dgvInstrumentSettings.SelectedRows.Count > 0;
            btnDelete.Enabled = dgvInstrumentSettings.SelectedRows.Count > 0;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtInstrumentName.Text))
            {
                MessageBox.Show("Instrument Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInstrumentName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbInstrumentType.Text))
            {
                MessageBox.Show("Instrument Type is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbInstrumentType.Focus();
                return false;
            }

            if (!int.TryParse(txtDataBits.Text, out int dataBits) || dataBits < 5 || dataBits > 8)
            {
                MessageBox.Show("Data Bits must be between 5 and 8.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDataBits.Focus();
                return false;
            }

            if (!int.TryParse(txtTimeout.Text, out int timeout) || timeout <= 0)
            {
                MessageBox.Show("Timeout must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTimeout.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtInstrumentName.Clear();
            cmbInstrumentType.SelectedIndex = -1;
            cmbConnectionString.SelectedIndex = -1;
            cmbComPort.SelectedIndex = -1;
            cmbBaudRate.SelectedIndex = 0; // Default to 9600
            txtDataBits.Text = "8";
            cmbParity.SelectedIndex = 0; // Default to None
            cmbStopBits.SelectedIndex = 0; // Default to 1
            txtTimeout.Text = "5000";
            chkIsEnabled.Checked = true;
            dtpCalibrationDate.Value = DateTime.Now;
            dtpCalibrationDue.Value = DateTime.Now.AddYears(1);
            txtMeterSerialNumber.Clear();
        }

        private void PopulateForm(InstrumentSettings settings)
        {
            txtInstrumentName.Text = settings.InstrumentName;
            cmbInstrumentType.Text = settings.InstrumentType;
            cmbConnectionString.Text = settings.ConnectionString;
            cmbComPort.Text = settings.ComPort;
            cmbBaudRate.Text = settings.BaudRate.ToString();
            txtDataBits.Text = settings.DataBits.ToString();
            cmbParity.Text = settings.Parity;
            cmbStopBits.Text = settings.StopBits;
            txtTimeout.Text = settings.Timeout.ToString();
            chkIsEnabled.Checked = settings.IsEnabled;

            if (DateTime.TryParse(settings.CalibrationDate, out DateTime calDate))
                dtpCalibrationDate.Value = calDate;

            if (DateTime.TryParse(settings.CalibrationDueDate, out DateTime calDueDate))
                dtpCalibrationDue.Value = calDueDate;

            txtMeterSerialNumber.Text = settings.MeterSerialNumber ?? "";
        }

        private void SetButtonStates(bool isEditing)
        {
            btnNew.Enabled = !isEditing;
            btnEdit.Enabled = !isEditing && dgvInstrumentSettings.SelectedRows.Count > 0;
            btnSave.Enabled = isEditing;
            btnCancel.Enabled = isEditing;
            btnDelete.Enabled = !isEditing && dgvInstrumentSettings.SelectedRows.Count > 0;

            // Enable/disable form controls
            txtInstrumentName.Enabled = isEditing;
            cmbInstrumentType.Enabled = isEditing;
            cmbConnectionString.Enabled = isEditing;
            cmbComPort.Enabled = isEditing;
            cmbBaudRate.Enabled = isEditing;
            txtDataBits.Enabled = isEditing;
            cmbParity.Enabled = isEditing;
            cmbStopBits.Enabled = isEditing;
            txtTimeout.Enabled = isEditing;
            chkIsEnabled.Enabled = isEditing;
            dtpCalibrationDate.Enabled = isEditing;
            dtpCalibrationDue.Enabled = isEditing;
            txtMeterSerialNumber.Enabled = isEditing;
        }

        private void cmbConnectionString_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbConnectionString.Text == "USB")
            {
                cmbComPort.Items.Add(1);
            }
            else if (cmbConnectionString.Text == "Ethernet")
            {
                cmbComPort.Items.Add("190.100.100.1");
                cmbComPort.Items.Add("190.100.100.2");
                cmbComPort.Items.Add("190.100.100.3");
            }
            else
            {
                if (cmbComPort.Items.Contains(1))
                {
                    cmbComPort.Items.Remove(1);
                }
            }

        }
    }
}
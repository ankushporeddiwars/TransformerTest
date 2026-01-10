using System;
using System.Data;
using System.Windows.Forms;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class NewTransformerForm : Form
    {
        private readonly TransformerService _transformerService;
        private int? _currentTransformerId;
        private string _titleName;
        private bool isDesignPage = false;

        public NewTransformerForm(TransformerService transformerService,string titleName )
        {
            InitializeComponent();
            _transformerService = transformerService;
            _titleName = titleName;
            lblTitle.Text = _titleName;
            if(_titleName == "Design Data")
            {
                isDesignPage = true;
            }
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            // Set default values for dropdowns
            cmbTransformerType.SelectedIndex = 0;
            cmbFrequency.SelectedIndex = 0;
            cmbPhase.SelectedIndex = 1;
            cmbWinding.SelectedIndex = 0;
            cmbCondition.SelectedIndex = 0;

            // Set default date - TODO: Add date pickers to designer
            // dtpPODate.Value = DateTime.Now;
            // dtpTestDate.Value = DateTime.Now;

            //Manage Design Data & New Transformer Entry visibility
            if (isDesignPage)
            {
                // Hide pnlFirst
                pnlFirst.Visible = false;
                
                // Center pnlSecond and pnlThird vertically
                int totalHeight = pnlSecond.Height + pnlThird.Height;
                int startY = (pnlMain.Height - totalHeight) / 2;
                
                pnlSecond.Location = new Point(pnlSecond.Location.X, startY);
                pnlThird.Location = new Point(pnlThird.Location.X, startY + pnlSecond.Height);
            }
            else
            {
                // Show all panels
                pnlFirst.Visible = true;
                pnlSecond.Visible = true;
                pnlThird.Visible = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var transformer = new TransformerTest
                {
                    // TransformerName = txtTransformerName.Text, // TODO: Add control
                    // SerialNumber = txtSerialNo.Text, // TODO: Add control
                    Make = txtManufacturer.Text,
                    // ManufacturingYear = int.TryParse(txtYear.Text, out var year) ? year : DateTime.Now.Year, // TODO: Add control
                    Rating = decimal.TryParse(txtJobRating.Text, out var rating) ? rating : 0,
                    // RatingUnit = cmbRatingUnit.SelectedItem?.ToString(), // TODO: Add control
                    Type = cmbTransformerType.SelectedItem?.ToString(),
                    Cooling = cmbCoolingType.SelectedItem?.ToString(),
                    HVVoltage = int.TryParse(txtPrimaryVoltage.Text, out var hv) ? hv : 0,
                    LVVoltage = int.TryParse(txtSecondaryVoltage.Text, out var lv) ? lv : 0,
                    Vector = cmbVectorGroup.SelectedItem?.ToString(),
                    Frequency = decimal.TryParse(cmbFrequency.SelectedItem?.ToString(), out var freq) ? freq : 50,
                    // Taps = int.TryParse(txtTaps.Text, out var taps) ? taps : 0, // TODO: Add control
                    HV_1U = decimal.TryParse(txthv1u.Text, out var hv1u) ? hv1u : (decimal?)null,
                    HV_1V = decimal.TryParse(txthv1v.Text, out var hv1v) ? hv1v : (decimal?)null,
                    HV_1W = decimal.TryParse(txthv1w.Text, out var hv1w) ? hv1w : (decimal?)null,
                    LV_1U = decimal.TryParse(txtlv1u.Text, out var lv1u) ? lv1u : (decimal?)null,
                    LV_1V = decimal.TryParse(txtlv1v.Text, out var lv1v) ? lv1v : (decimal?)null,
                    LV_1W = decimal.TryParse(txtlv1w.Text, out var lv1w) ? lv1w : (decimal?)null,
                    HV_AcceptanceLimit = decimal.TryParse(textBox4.Text, out var hvLimit) ? hvLimit : (decimal?)null,
                    LV_AcceptanceLimit = decimal.TryParse(textBox11.Text, out var lvLimit) ? lvLimit : (decimal?)null,
                    HV_TestCurrent = cmbhvCurrent.SelectedItem?.ToString(),
                    LV_TestCurrent = cmblvCurrent.SelectedItem?.ToString(),
                    ResistanceType = radioButton1.Checked ? "Ph-Ph" : "Ph-N"
                };

                if (_currentTransformerId.HasValue)
                {
                    transformer.Id = _currentTransformerId.Value;
                    await _transformerService.UpdateAsync(transformer);
                    MessageBox.Show("Transformer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var result = await _transformerService.CreateAsync(transformer);
                    _currentTransformerId = result.Id;
                    MessageBox.Show("Transformer saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving transformer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async void LoadTransformer(int id)
        {
            try
            {
                var transformer = await _transformerService.GetByIdAsync(id);
                if (transformer != null)
                {
                    _currentTransformerId = transformer.Id;
                    // txtTransformerName.Text = transformer.TransformerName; // TODO: Add control
                    // txtSerialNo.Text = transformer.SerialNumber; // TODO: Add control
                    txtManufacturer.Text = transformer.Make;
                    // txtYear.Text = transformer.ManufacturingYear.ToString(); // TODO: Add control
                    txtJobRating.Text = transformer.Rating.ToString();
                    // cmbRatingUnit.SelectedItem = transformer.RatingUnit; // TODO: Add control
                    cmbTransformerType.SelectedItem = transformer.Type;
                    cmbCoolingType.SelectedItem = transformer.Cooling;
                    txtPrimaryVoltage.Text = transformer.HVVoltage.ToString();
                    txtSecondaryVoltage.Text = transformer.LVVoltage.ToString();
                    cmbVectorGroup.SelectedItem = transformer.Vector;
                    cmbFrequency.SelectedItem = transformer.Frequency.ToString();
                    // txtTaps.Text = transformer.Taps.ToString(); // TODO: Add control
                    txthv1u.Text = transformer.HV_1U?.ToString();
                    txthv1v.Text = transformer.HV_1V?.ToString();
                    txthv1w.Text = transformer.HV_1W?.ToString();
                    txtlv1w.Text = transformer.LV_1W?.ToString();
                    txtlv1v.Text = transformer.LV_1V?.ToString();
                    txtlv1u.Text = transformer.LV_1U?.ToString();
                    textBox4.Text = transformer.HV_AcceptanceLimit?.ToString();
                    textBox11.Text = transformer.LV_AcceptanceLimit?.ToString();
                    cmbhvCurrent.SelectedItem = transformer.HV_TestCurrent;
                    cmblvCurrent.SelectedItem = transformer.LV_TestCurrent;
                    radioButton1.Checked = transformer.ResistanceType == "Ph-Ph";
                    radioButton2.Checked = transformer.ResistanceType == "Ph-N";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transformer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async void DeleteTransformer(int id)
        {
            try
            {
                var result = MessageBox.Show("Are you sure you want to delete this transformer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    await _transformerService.DeleteAsync(id);
                    MessageBox.Show("Transformer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting transformer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Move to next tab or form
            if (tabControl.SelectedIndex < tabControl.TabCount - 1)
            {
                tabControl.SelectedIndex++;
            }
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle transformer type change
        }

        private void cmbTransformerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update related fields based on transformer type
            string selectedType = cmbTransformerType.SelectedItem?.ToString();

            switch (selectedType)
            {
                case "Distribution":
                    cmbRefStandard.SelectedIndex = 0;
                    break;
                case "Power":
                    cmbRefStandard.SelectedIndex = 1;
                    break;
                case "Auto":
                    cmbRefStandard.SelectedIndex = 2;
                    break;
            }
        }
    }
}
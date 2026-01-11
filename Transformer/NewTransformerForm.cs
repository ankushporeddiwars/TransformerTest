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

        public NewTransformerForm(TransformerService transformerService, string titleName)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _titleName = titleName;
            lblTitle.Text = _titleName;
            if (_titleName == "Design Data")
            {
                isDesignPage = true;
                txtTemplateName.Visible = true;
                lblTemplateName.Visible = true;
            }
            else
            {
                isDesignPage = false;
                txtTemplateName.Visible = false;
                lblTemplateName.Visible = false;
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
                    //Section 1
                    //if (isDesignPage)
                    //          {
                    Make = txtManufacturer.Text,
                    PoNumber = txtPONo.Text,
                    PODate = DateOnly.FromDateTime(dtpPODate.Value),
                    TestDate = DateOnly.FromDateTime(dtpTestDate.Value),
                    TransfomerQty = numTransformers.Value,
                    SerialNumber = chkAutoSerial.Checked ? true : false,
                    DesignData = cmbDesignData.Text,
                    Conditions = cmbCondition.Text,
                    ReviewedBy = cmbReviewedBy.Text,
                    Efficiency = chkEfficiencyReg.Checked ? true : false,
                    TotalLoss = chkTotalLoss.Checked ? true : false,
                    // }
                    // TransformerName = txtTransformerName.Text, // TODO: Add control
                    // SerialNumber = txtSerialNo.Text, // TODO: Add control
                    // ManufacturingYear = int.TryParse(txtYear.Text, out var year) ? year : DateTime.Now.Year, // TODO: Add control

                    //Section 2

                    Type = cmbTransformerType.SelectedItem?.ToString(),
                    ReferenceStandard = cmbRefStandard.SelectedItem?.ToString(),
                    Rating = int.TryParse(txtJobRating.Text, out var rating) ? rating : 0,
                    StarRating = cmbStarRating.SelectedItem?.ToString(),
                    Frequency = decimal.TryParse(cmbFrequency.SelectedItem?.ToString(), out var freq) ? freq : 50,
                    Phase = int.TryParse(cmbPhase.SelectedItem?.ToString(), out var phase) ? phase : 0,
                    Winding = cmbWinding.SelectedItem?.ToString(),
                    Vector = cmbVectorGroup.SelectedItem?.ToString(),
                    // RatingUnit = cmbRatingUnit.SelectedItem?.ToString(), // TODO: Add control
                    Cooling = cmbCoolingType.SelectedItem?.ToString(),

                    WindingPrimary = cmbwindingPrimary.SelectedItem?.ToString(),
                    PrimaryOne = decimal.TryParse(txtPrimaryOne.Text, out var primary1) ? primary1 : (decimal?)null,
                    PrimaryTwo = decimal.TryParse(txtPrimaryTwo.Text, out var primary2) ? primary2 : (decimal?)null,
                    PrimaryThree = decimal.TryParse(txtPrimaryThree.Text, out var primary3) ? primary3 : (decimal?)null,
                    PrimaryFour = decimal.TryParse(txtPrimaryFour.Text, out var primary4) ? primary4 : (decimal?)null,

                    WindingSecondary = cmbwindingSecondary.SelectedItem?.ToString(),
                    SecondaryOne = decimal.TryParse(txtPrimaryOne.Text, out var secondary1) ? secondary1 : (decimal?)null,
                    SecondaryTwo = decimal.TryParse(txtPrimaryTwo.Text, out var secondary2) ? secondary2 : (decimal?)null,
                    SecondaryThree = decimal.TryParse(txtPrimaryThree.Text, out var secondary3) ? secondary3 : (decimal?)null,
                    SecondaryFour = decimal.TryParse(txtPrimaryFour.Text, out var secondary4) ? secondary4 : (decimal?)null,

                    Root = cmbRoot.SelectedItem?.ToString(),
                    WindingMaterial = cmbWindingMaterial.SelectedItem?.ToString(),
                    TempRise = txtTempRise.Text,
                    TemperatureWinding = txtWinding.Text,
                    RefTemprature = cmbRefTemp.SelectedItem?.ToString(),

                    //Primary
                    KVA = decimal.TryParse(txtPrimaryKVA.Text, out var kva) ? kva : 0,
                    PrimaryVoltage = decimal.TryParse(txtPrimaryVoltage.Text, out var primaryVoltage) ? primaryVoltage : 0,
                    PrimaryCurrent = decimal.TryParse(txtPrimaryCurrent.Text, out var primaryCurrent) ? primaryCurrent : 0,

                    //Secondary
                    SecondaryKVA = decimal.TryParse(txtSecondaryKVA.Text, out var skva) ? skva : 0,
                    SecondaryVoltage = decimal.TryParse(txtSecondaryVoltage.Text, out var secondaryVoltage) ? secondaryVoltage : 0,
                    SecondaryCurrent = decimal.TryParse(txtSecondaryCurrent.Text, out var secondaryCurrent) ? secondaryCurrent : 0,

                    OilQuantity = txtOilQty.Text,
                    TapChanger = cmbTapChanger.SelectedItem?.ToString(),
                    TapProvided = cmbTapProvided.SelectedItem?.ToString(),
                    WindingVariation = cmbWindingVariation.SelectedItem?.ToString(),
                    Voltage = txtVoltage.Text,
                    VoltageTo = txtVoltageto.Text,
                    VoltageIn = txtVoltageIn.Text,
                    VoltageSteps = txtVoltageSteps.Text,

                    //Section 3

                    //Winding Resistance
                    HV_1U = decimal.TryParse(txthv1u.Text, out var hv1u) ? hv1u : (decimal?)null,
                    HV_1V = decimal.TryParse(txthv1v.Text, out var hv1v) ? hv1v : (decimal?)null,
                    HV_1W = decimal.TryParse(txthv1w.Text, out var hv1w) ? hv1w : (decimal?)null,
                    HV_Unit = cmbHvUnit.SelectedItem?.ToString(),
                    LV_1U = decimal.TryParse(txtlv1u.Text, out var lv1u) ? lv1u : (decimal?)null,
                    LV_1V = decimal.TryParse(txtlv1v.Text, out var lv1v) ? lv1v : (decimal?)null,
                    LV_1W = decimal.TryParse(txtlv1w.Text, out var lv1w) ? lv1w : (decimal?)null,
                    LV_Unit = cmbLvUnit.SelectedItem?.ToString(),
                    AcceptanceTolerence = decimal.TryParse(txtAcceptanceLimitTolerence.Text, out var lvLimit) ? lvLimit : (decimal?)null,
                    HV_TestCurrent = cmbhvCurrent.SelectedItem?.ToString(),
                    LV_TestCurrent = cmblvCurrent.SelectedItem?.ToString(),
                    ResistanceType = rdbPh.Checked ? "Ph-Ph" : "Ph-N",

                    //Insulation Resistance
                    InsulationTime = decimal.TryParse(cmbTime.Text, out var time) ? time : (decimal?)null,

                    //Voltage Ratio
                    AcceptanceCriteriavoltageRatio = decimal.TryParse(txtAcceptanceCriteria.Text, out var voltageRatio) ? voltageRatio : (decimal?)null,

                    //No Load Loss
                    NoLoadLoass = decimal.TryParse(txtNoLoadLoss.Text, out var noLoadLoss) ? noLoadLoss : (decimal?)null,
                    NoLoadCurrent = decimal.TryParse(txtNoLoadCurrent.Text, out var noLoadCurrent) ? noLoadCurrent : (decimal?)null,
                    CTRatio = cmbCTRatio.SelectedItem?.ToString(),
                    PTRatio = cmbPTRatio.SelectedItem?.ToString(),

                    //Load Loss
                    GuaranteedLoadLoss50= decimal.TryParse(txtGuaranteedLoadLoss50.Text,out var LoadLoss50)?LoadLoss50:null,
                    GuaranteedLoadLoss100= decimal.TryParse(txtGuaranteedLoadLoss100.Text, out var LoadLoss100) ? LoadLoss100 : null,
                    GuaranteedImpedence = decimal.TryParse(txtGuaranteedImpedence.Text, out var Impedence) ? Impedence : null,
                    TolerenceImpedence = decimal.TryParse(txtTolerenceImpedence.Text, out var TolerenceImpedence) ? TolerenceImpedence : null,
                    CTRatioLoadLoss= cmbCTRatioLoadLoss.SelectedItem?.ToString(),
                    PTRatioLoadLoss = cmbCTRatioLoadLoss.SelectedItem?.ToString(),
                    TotalLossCheckBox100 = chkTotalLoss100.Checked ? true : false,
                    TotalLossCheckBox75 = chkTotalLoss75.Checked ? true : false,

                    //IOVT
                    FrqIOVT = decimal.TryParse(txtFreqiovt.Text, out var Freq) ? Freq : null,
                    Time = decimal.TryParse(txtTimeiovt.Text, out var TimeIovt) ? TimeIovt : null,
                    CTRatioIOVT = cmbCtRatioiovt.SelectedItem?.ToString(),
                    PTRatioIOVT = cmbPtRatioiovt.SelectedItem?.ToString(),
                    TimeVoltageTest = cmbTimeiovt.SelectedItem?.ToString(),
                    HV_IOVT= decimal.TryParse(txtHviovt.Text, out var HViovt) ? HViovt : null,
                    LV_IOVT = decimal.TryParse(txtHviovt.Text, out var LViovt) ? HViovt : null,

                    //Notes
                    Notes = txtNotes.Text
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
                    txtPrimaryVoltage.Text = transformer.WindingPrimary.ToString();
                   /// txtSecondaryVoltage.Text = transformer.LVVoltage.ToString();
                    cmbVectorGroup.SelectedItem = transformer.Vector;
                    cmbFrequency.SelectedItem = transformer.Frequency.ToString();
                    // txtTaps.Text = transformer.Taps.ToString(); // TODO: Add control
                    txthv1u.Text = transformer.HV_1U?.ToString();
                    txthv1v.Text = transformer.HV_1V?.ToString();
                    txthv1w.Text = transformer.HV_1W?.ToString();
                    txtlv1w.Text = transformer.LV_1W?.ToString();
                    txtlv1v.Text = transformer.LV_1V?.ToString();
                    txtlv1u.Text = transformer.LV_1U?.ToString();
                    txtVoltageSteps.Text = transformer.HV_AcceptanceLimit?.ToString();
                    txtAcceptanceLimitTolerence.Text = transformer.AcceptanceTolerence?.ToString();
                    cmbhvCurrent.SelectedItem = transformer.HV_TestCurrent;
                    cmblvCurrent.SelectedItem = transformer.LV_TestCurrent;
                    rdbPh.Checked = transformer.ResistanceType == "Ph-Ph";
                    rdbPhn.Checked = transformer.ResistanceType == "Ph-N";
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
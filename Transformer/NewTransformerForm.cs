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
        private readonly MasterDataService _masterDataService;
        private int? _currentTransformerId;
        private string _titleName;
        private bool isDesignPage = false;

        public NewTransformerForm(TransformerService transformerService, MasterDataService masterDataService, string titleName)
        {
            InitializeComponent();
            _transformerService = transformerService;
            _masterDataService = masterDataService;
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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadDefaultValues();
            materialButton1.Click += btnSave_Click;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void LoadDefaultValues()
        {
            try
            {
                // Load dropdown items from master data
                var transformerTypes = await _masterDataService.GetDropdownValuesAsync("TransformerType");
                cmbTransformerType.Items.AddRange(transformerTypes.ToArray());
                
                var frequencies = await _masterDataService.GetDropdownValuesAsync("Frequency");
                cmbFrequency.Items.AddRange(frequencies.ToArray());
                
                var phases = await _masterDataService.GetDropdownValuesAsync("Phase");
                cmbPhase.Items.AddRange(phases.ToArray());
                
                var windings = await _masterDataService.GetDropdownValuesAsync("Winding");
                cmbWinding.Items.AddRange(windings.ToArray());
                
                var conditions = await _masterDataService.GetDropdownValuesAsync("Condition");
                cmbCondition.Items.AddRange(conditions.ToArray());
                
                var standards = await _masterDataService.GetDropdownValuesAsync("RefStandard");
                cmbRefStandard.Items.AddRange(standards.ToArray());
                
                var starRatings = await _masterDataService.GetDropdownValuesAsync("StarRating");
                cmbStarRating.Items.AddRange(starRatings.ToArray());
                
                var coolingTypes = await _masterDataService.GetDropdownValuesAsync("CoolingType");
                cmbCoolingType.Items.AddRange(coolingTypes.ToArray());
                
                var vectorGroups = await _masterDataService.GetDropdownValuesAsync("VectorGroup");
                cmbVectorGroup.Items.AddRange(vectorGroups.ToArray());
                
                var units = await _masterDataService.GetDropdownValuesAsync("Unit");
                cmbHvUnit.Items.AddRange(units.ToArray());
                cmbLvUnit.Items.AddRange(units.ToArray());
                
                var testCurrents = await _masterDataService.GetDropdownValuesAsync("TestCurrent");
                cmbhvCurrent.Items.AddRange(testCurrents.ToArray());
                cmblvCurrent.Items.AddRange(testCurrents.ToArray());
            }
            catch (Exception ex)
            {
                // Fallback to hardcoded values if master data fails
                cmbTransformerType.Items.AddRange(new[] { "Distribution", "Power", "Auto" });
                cmbFrequency.Items.AddRange(new[] { "50", "60" });
                cmbPhase.Items.AddRange(new[] { "Single", "Three" });
                cmbWinding.Items.AddRange(new[] { "Two", "Three" });
                cmbCondition.Items.AddRange(new[] { "New", "Old", "Repaired" });
            }
        }
        private void SetDefaultValues()
        {
            // Set default values for dropdowns
            if (cmbTransformerType.Items.Count > 0) cmbTransformerType.SelectedIndex = 0;
            if (cmbFrequency.Items.Count > 0) cmbFrequency.SelectedIndex = 0;
            if (cmbPhase.Items.Count > 1) cmbPhase.SelectedIndex = 1;
            if (cmbWinding.Items.Count > 0) cmbWinding.SelectedIndex = 0;
            if (cmbCondition.Items.Count > 0) cmbCondition.SelectedIndex = 0;

            // Set default dates
            dtpPODate.Value = DateTime.Now;
            dtpTestDate.Value = DateTime.Now;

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
                    TransfomerQty = (int)numTransformers.Value,
                    SerialNumber = chkAutoSerial.Checked,
                    DesignData = cmbDesignData.Text,
                    Conditions = cmbCondition.Text,
                    ReviewedBy = cmbReviewedBy.Text,
                    Efficiency = chkEfficiencyReg.Checked,
                    TotalLoss = chkTotalLoss.Checked,
                    // }
                    // TransformerName = txtTransformerName.Text, // TODO: Add control
                    // SerialNumber = txtSerialNo.Text, // TODO: Add control
                    // ManufacturingYear = int.TryParse(txtYear.Text, out var year) ? year : DateTime.Now.Year, // TODO: Add control

                    //Section 2

                    Type = cmbTransformerType.SelectedItem?.ToString(),
                    ReferenceStandard = cmbRefStandard.SelectedItem?.ToString(),
                    Rating = int.TryParse(txtJobRating.Text, out var rating) ? rating : 0,
                    StarRating = cmbStarRating.SelectedItem?.ToString(),
                    Frequency = decimal.TryParse(cmbFrequency.SelectedItem?.ToString()?.Replace(" Hz", ""), out var freq) ? freq : 50,
                    Phase = cmbPhase.SelectedItem?.ToString() == "Three" ? 3 : 1,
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
                    SecondaryOne = decimal.TryParse(txtSecondaryOne.Text, out var secondary1) ? secondary1 : (decimal?)null,
                    SecondaryTwo = decimal.TryParse(txtSecondaryTwo.Text, out var secondary2) ? secondary2 : (decimal?)null,
                    SecondaryThree = decimal.TryParse(txtSecondaryThree.Text, out var secondary3) ? secondary3 : (decimal?)null,
                    SecondaryFour = decimal.TryParse(txtSecondaryFour.Text, out var secondary4) ? secondary4 : (decimal?)null,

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
                    GuaranteedLoadLoss50 = decimal.TryParse(txtGuaranteedLoadLoss50.Text, out var LoadLoss50) ? LoadLoss50 : null,
                    GuaranteedLoadLoss100 = decimal.TryParse(txtGuaranteedLoadLoss100.Text, out var LoadLoss100) ? LoadLoss100 : null,
                    GuaranteedImpedence = decimal.TryParse(txtGuaranteedImpedence.Text, out var Impedence) ? Impedence : null,
                    TolerenceImpedence = decimal.TryParse(txtTolerenceImpedence.Text, out var TolerenceImpedence) ? TolerenceImpedence : null,
                    CTRatioLoadLoss = cmbCTRatioLoadLoss.SelectedItem?.ToString(),
                    PTRatioLoadLoss = cmbCTRatioLoadLoss.SelectedItem?.ToString(),
                    TotalLossCheckBox100 = chkTotalLoss100.Checked,
                    TotalLossCheckBox75 = chkTotalLoss75.Checked,

                    //IOVT
                    FrqIOVT = decimal.TryParse(txtFreqiovt.Text, out var Freq) ? Freq : null,
                    Time = decimal.TryParse(txtTimeiovt.Text, out var TimeIovt) ? TimeIovt : null,
                    CTRatioIOVT = cmbCtRatioiovt.SelectedItem?.ToString(),
                    PTRatioIOVT = cmbPtRatioiovt.SelectedItem?.ToString(),
                    TimeVoltageTest = cmbTimeiovt.SelectedItem?.ToString(),
                    HV_IOVT = decimal.TryParse(txtHviovt.Text, out var HViovt) ? HViovt : null,
                    LV_IOVT = decimal.TryParse(txtLviovt.Text, out var LViovt) ? LViovt : null,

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

        public async Task LoadTransformerAsync(int id)
        {
            try
            {
                var transformer = await _transformerService.GetByIdAsync(id);
                if (transformer != null)
                {
                    _currentTransformerId = transformer.Id;

                    // Section 1
                    txtManufacturer.Text = transformer.Make ?? "";
                    txtPONo.Text = transformer.PoNumber ?? "";
                    if (transformer.PODate != null)
                        dtpPODate.Value = transformer.PODate.ToDateTime(TimeOnly.MinValue);
                    if (transformer.TestDate != null)
                        dtpTestDate.Value = transformer.TestDate.ToDateTime(TimeOnly.MinValue);

                    numTransformers.Value = transformer.TransfomerQty;
                    chkAutoSerial.Checked = transformer.SerialNumber == true ? true : false;
                    cmbDesignData.Text = transformer.DesignData ?? "";
                    cmbCondition.Text = transformer.Conditions ?? "";
                    cmbReviewedBy.Text = transformer.ReviewedBy ?? "";
                    chkEfficiencyReg.Checked = transformer.Efficiency == true ? true : false;
                    chkTotalLoss.Checked = transformer.TotalLoss == true ? true : false;

                    // Section 2
                    cmbTransformerType.Text = transformer.Type ?? "";
                    cmbRefStandard.Text = transformer.ReferenceStandard ?? "";
                    txtJobRating.Text = transformer.Rating.ToString();
                    cmbStarRating.Text = transformer.StarRating ?? "";
                    cmbFrequency.Text = transformer.Frequency.ToString();
                    cmbPhase.Text = transformer.Phase.ToString();
                    cmbWinding.Text = transformer.Winding ?? "";
                    cmbVectorGroup.Text = transformer.Vector ?? "";
                    cmbCoolingType.Text = transformer.Cooling ?? "";

                    cmbwindingPrimary.Text = transformer.WindingPrimary ?? "";
                    txtPrimaryOne.Text = transformer.PrimaryOne?.ToString() ?? "";
                    txtPrimaryTwo.Text = transformer.PrimaryTwo?.ToString() ?? "";
                    txtPrimaryThree.Text = transformer.PrimaryThree?.ToString() ?? "";
                    txtPrimaryFour.Text = transformer.PrimaryFour?.ToString() ?? "";

                    cmbwindingSecondary.Text = transformer.WindingSecondary ?? "";
                    txtSecondaryOne.Text = transformer.SecondaryOne?.ToString() ?? "";
                    txtSecondaryTwo.Text = transformer.SecondaryTwo?.ToString() ?? "";
                    txtSecondaryThree.Text = transformer.SecondaryThree?.ToString() ?? "";
                    txtSecondaryFour.Text = transformer.SecondaryFour?.ToString() ?? "";

                    txtPrimaryKVA.Text = transformer.KVA.ToString();
                    txtPrimaryVoltage.Text = transformer.PrimaryVoltage.ToString();
                    txtPrimaryCurrent.Text = transformer.PrimaryCurrent.ToString();

                    txtSecondaryKVA.Text = transformer.SecondaryKVA.ToString();
                    txtSecondaryVoltage.Text = transformer.SecondaryVoltage.ToString();
                    txtSecondaryCurrent.Text = transformer.SecondaryCurrent.ToString();

                    // Section 3 - Winding Resistance
                    txthv1u.Text = transformer.HV_1U?.ToString() ?? "";
                    txthv1v.Text = transformer.HV_1V?.ToString() ?? "";
                    txthv1w.Text = transformer.HV_1W?.ToString() ?? "";
                    cmbHvUnit.Text = (string)transformer.HV_Unit;
                    txtlv1u.Text = transformer.LV_1U?.ToString() ?? "";
                    txtlv1v.Text = transformer.LV_1V?.ToString() ?? "";
                    txtlv1w.Text = transformer.LV_1W?.ToString() ?? "";
                    cmbLvUnit.Text = (string)transformer.LV_Unit;
                    txtAcceptanceLimitTolerence.Text = transformer.AcceptanceTolerence?.ToString() ?? "";
                    cmbhvCurrent.Text = transformer.HV_TestCurrent ?? "";
                    cmblvCurrent.Text = transformer.LV_TestCurrent ?? "";
                    rdbPh.Checked = transformer.ResistanceType == "Ph-Ph";
                    rdbPhn.Checked = transformer.ResistanceType == "Ph-N";

                    // Other tabs
                    txtAcceptanceCriteria.Text = transformer.AcceptanceCriteriavoltageRatio?.ToString() ?? "";
                    txtNoLoadLoss.Text = transformer.NoLoadLoass?.ToString() ?? "";
                    txtNoLoadCurrent.Text = transformer.NoLoadCurrent?.ToString() ?? "";
                    txtNotes.Text = transformer.Notes ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transformer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task DeleteTransformerAsync(int id)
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
            if (tabControl.SelectedIndex < tabControl.TabCount - 1)
            {
                tabControl.SelectedIndex++;
            }
            else
            {
                MessageBox.Show("You are on the last tab.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Handle transformer type change
        //string? selectedType = cmbTransformerType.SelectedItem?.ToString();

        //    if (cmbRefStandard.Items.Count > 0)
        //    {
        //        switch (selectedType)
        //        {
        //            case "Distribution":
        //                cmbRefStandard.SelectedIndex = 0;
        //                break;
        //            case "Power":
        //                cmbRefStandard.SelectedIndex = 1;
        //                break;
        //            case "Auto":
        //                cmbRefStandard.SelectedIndex = 2;
        //                break;
        //        }        
    }
}
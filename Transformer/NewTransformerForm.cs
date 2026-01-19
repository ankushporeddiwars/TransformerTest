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
        }

        private void NewTransformerForm_Load(object sender, EventArgs e)
        {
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

                var frequencies = await _masterDataService.GetDropdownValuesAsync("Freq");
                cmbFrequency.Items.AddRange(frequencies.ToArray());

                var phases = await _masterDataService.GetDropdownValuesAsync("Phase");
                cmbPhase.Items.AddRange(phases.ToArray());

                var windings = await _masterDataService.GetDropdownValuesAsync("Winding");
                cmbWinding.Items.AddRange(windings.ToArray());

                var windingPri = await _masterDataService.GetDropdownValuesAsync("WindingPri");
                cmbwindingPrimary.Items.AddRange(windingPri.ToArray());

                var windingSec = await _masterDataService.GetDropdownValuesAsync("WindingSec");
                cmbwindingSecondary.Items.AddRange(windingSec.ToArray());

                var conditions = await _masterDataService.GetDropdownValuesAsync("TransformerCondition");
                cmbCondition.Items.AddRange(conditions.ToArray());

                var standards = await _masterDataService.GetDropdownValuesAsync("RefStandard");
                cmbRefStandard.Items.AddRange(standards.ToArray());

                //var starRatings = await _masterDataService.GetDropdownValuesAsync("StarRating");
                //txtStarRating.Items.AddRange(starRatings.ToArray());

                var coolingTypes = await _masterDataService.GetDropdownValuesAsync("CoolingType");
                cmbCoolingType.Items.AddRange(coolingTypes.ToArray());

                var vectorGroups = await _masterDataService.GetDropdownValuesAsync("VectorGroup");
                cmbVectorGroup.Items.AddRange(vectorGroups.ToArray());

                var TapProvided = await _masterDataService.GetDropdownValuesAsync("Tap");
                cmbTapProvided.Items.AddRange(TapProvided.ToArray());
                cmbWindingVariation.Items.AddRange(TapProvided.ToArray());

                var tapCHanger = await _masterDataService.GetDropdownValuesAsync("TapChanger");
                cmbTapChanger.Items.AddRange(tapCHanger.ToArray());

                var root = await _masterDataService.GetDropdownValuesAsync("Root3");
                cmbRoot.Items.AddRange(root.ToArray());

                var WindingMaterial = await _masterDataService.GetDropdownValuesAsync("WindingMaterial");
                cmbWindingMaterial.Items.AddRange(WindingMaterial.ToArray());

                var RefTemp = await _masterDataService.GetDropdownValuesAsync("RefTemp");
                cmbRefTemp.Items.AddRange(RefTemp.ToArray());

                var units = await _masterDataService.GetDropdownValuesAsync("Unit");
                cmbHvUnit.Items.AddRange(units.ToArray());
                cmbLvUnit.Items.AddRange(units.ToArray());

                var testCurrents = await _masterDataService.GetDropdownValuesAsync("HVCurrent");
                cmbhvCurrent.Items.AddRange(testCurrents.ToArray());
                cmblvCurrent.Items.AddRange(testCurrents.ToArray());

                var time = await _masterDataService.GetDropdownValuesAsync("Time");
                cmbTime.Items.AddRange(time.ToArray());

                var cTRatioLoadLoss = await _masterDataService.GetDropdownValuesAsync("CTLoadLoss");
                cmbCTRatio.Items.AddRange(cTRatioLoadLoss.ToArray());

                var pTRatio = await _masterDataService.GetDropdownValuesAsync("PT");
                cmbPTRatio.Items.AddRange(pTRatio.ToArray());

                var cTRatio = await _masterDataService.GetDropdownValuesAsync("CT");
                cmbCTRatioLoadLoss.Items.AddRange(cTRatio.ToArray());

                var pTRatioLoadLoss = await _masterDataService.GetDropdownValuesAsync("PT");
                cmbPTRatioLoadLoss.Items.AddRange(pTRatioLoadLoss.ToArray());

                var timeiovt = await _masterDataService.GetDropdownValuesAsync("Time");
                cmbTimeiovt.Items.AddRange(timeiovt.ToArray());

                var ptRatioiovt = await _masterDataService.GetDropdownValuesAsync("PT");
                cmbPtRatioiovt.Items.AddRange(ptRatioiovt.ToArray());

                var CtRatioiovt = await _masterDataService.GetDropdownValuesAsync("CT");
                cmbCtRatioiovt.Items.AddRange(CtRatioiovt.ToArray());

                var designData = await _masterDataService.GetDropdownValuesAsync("DesignData");
                cmbDesignData.Items.AddRange(designData.ToArray());

                var reviewedBy = await _masterDataService.GetDropdownValuesAsync("ReviewedBy");
                cmbReviewedBy.Items.AddRange(reviewedBy.ToArray());

                var testedBy = await _masterDataService.GetDropdownValuesAsync("TestedBy");
                cmbTestedBy.Items.AddRange(testedBy.ToArray());

                SetDefaultValues();
            }
            catch (Exception ex)
            {
                // Fallback to hardcoded values if master data fails
                cmbTransformerType.Items.AddRange(new[] { "Distribution", "Power", "Auto" });
                cmbFrequency.Items.AddRange(new[] { "50", "60" });
                cmbPhase.Items.AddRange(new[] { "Single", "Three" });
                cmbWinding.Items.AddRange(new[] { "Two", "Three" });
                cmbCondition.Items.AddRange(new[] { "New", "Old", "Repaired" });
                SetDefaultValues();
            }
        }
        private void SetDefaultValues()
        {
            // Set default values for all dropdowns
            if (cmbTransformerType.Items.Count > 0) cmbTransformerType.SelectedIndex = 0;
            if (cmbFrequency.Items.Count > 0) cmbFrequency.SelectedIndex = 0;
            if (cmbPhase.Items.Count > 0) cmbPhase.SelectedIndex = 0;
            if (cmbWinding.Items.Count > 0) cmbWinding.SelectedIndex = 0;
            if (cmbwindingPrimary.Items.Count > 0) cmbwindingPrimary.SelectedIndex = 0;
            if (cmbwindingSecondary.Items.Count > 0) cmbwindingSecondary.SelectedIndex = 0;
            if (cmbCondition.Items.Count > 0) cmbCondition.SelectedIndex = 0;
            if (cmbRefStandard.Items.Count > 0) cmbRefStandard.SelectedIndex = 0;
            if (cmbCoolingType.Items.Count > 0) cmbCoolingType.SelectedIndex = 1;
            if (cmbVectorGroup.Items.Count > 0) cmbVectorGroup.SelectedIndex = 0;
            if (cmbTapProvided.Items.Count > 0) cmbTapProvided.SelectedIndex = 0;
            if (cmbWindingVariation.Items.Count > 0) cmbWindingVariation.SelectedIndex = 0;
            if (cmbTapChanger.Items.Count > 0) cmbTapChanger.SelectedIndex = 0;
            if (cmbRoot.Items.Count > 0) cmbRoot.SelectedIndex = 0;
            if (cmbWindingMaterial.Items.Count > 0) cmbWindingMaterial.SelectedIndex = 0;
            if (cmbRefTemp.Items.Count > 0) cmbRefTemp.SelectedIndex = 0;
            if (cmbHvUnit.Items.Count > 0) cmbHvUnit.SelectedIndex = 0;
            if (cmbLvUnit.Items.Count > 0) cmbLvUnit.SelectedIndex = 0;
            if (cmbhvCurrent.Items.Count > 0) cmbhvCurrent.SelectedIndex = 0;
            if (cmblvCurrent.Items.Count > 0) cmblvCurrent.SelectedIndex = 0;
            if (cmbTime.Items.Count > 0) cmbTime.SelectedIndex = 0;
            if (cmbCTRatio.Items.Count > 0) cmbCTRatio.SelectedIndex = 0;
            if (cmbPTRatio.Items.Count > 0) cmbPTRatio.SelectedIndex = 0;
            if (cmbCTRatioLoadLoss.Items.Count > 0) cmbCTRatioLoadLoss.SelectedIndex = 0;
            if (cmbPTRatioLoadLoss.Items.Count > 0) cmbPTRatioLoadLoss.SelectedIndex = 0;
            if (cmbTimeiovt.Items.Count > 0) cmbTimeiovt.SelectedIndex = 0;
            if (cmbPtRatioiovt.Items.Count > 0) cmbPtRatioiovt.SelectedIndex = 0;
            if (cmbCtRatioiovt.Items.Count > 0) cmbCtRatioiovt.SelectedIndex = 0;
            if (cmbDesignData.Items.Count > 0) cmbDesignData.SelectedIndex = 0;
            if (cmbReviewedBy.Items.Count > 0) cmbReviewedBy.SelectedIndex = 0;
            if (cmbTestedBy.Items.Count > 0) cmbTestedBy.SelectedIndex = 0;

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

        private bool ValidateForm()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtManufacturer.Text)) errors.Add("Manufacturer");
            if (string.IsNullOrWhiteSpace(txtPONo.Text)) errors.Add("PO Number");
            if (cmbTransformerType.SelectedIndex == -1) errors.Add("Transformer Type");
            if (cmbRefStandard.SelectedIndex == -1) errors.Add("Reference Standard");
            if (string.IsNullOrWhiteSpace(txtJobRating.Text)) errors.Add("Job Rating");
            if (cmbFrequency.SelectedIndex == -1) errors.Add("Frequency");
            if (cmbPhase.SelectedIndex == -1) errors.Add("Phase");
            if (cmbWinding.SelectedIndex == -1) errors.Add("Winding");
            if (cmbCondition.SelectedIndex == -1) errors.Add("Condition");

            if (errors.Count > 0)
            {
                MessageBox.Show($"Please fill the following required fields:\n\n• {string.Join("\n• ", errors)}",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var transformer = new TransformerTest();
                #region Section 1
                if (isDesignPage)
                {
                    transformer.Make = txtManufacturer.Text;
                    transformer.PoNumber = txtPONo.Text;
                    transformer.PODate = DateOnly.FromDateTime(dtpPODate.Value);
                    transformer.TestDate = DateOnly.FromDateTime(dtpTestDate.Value);
                    transformer.TransfomerQty = (int)numTransformers.Value;
                    transformer.SerialNumber = chkAutoSerial.Checked;
                    transformer.DesignData = cmbDesignData.Text;
                    transformer.Conditions = cmbCondition.Text;
                    transformer.ReviewedBy = cmbReviewedBy.Text;
                    transformer.Efficiency = chkEfficiencyReg.Checked;
                    transformer.TotalLoss = chkTotalLoss.Checked;
                }
                #endregion

                #region Section 2

                transformer.Type = cmbTransformerType.SelectedItem?.ToString();
                transformer.ReferenceStandard = cmbRefStandard.SelectedItem?.ToString();
                transformer.Rating = int.TryParse(txtJobRating.Text, out var rating) ? rating : 0;
                transformer.StarRating = txtStarRating.Text;
                transformer.Frequency = decimal.TryParse(cmbFrequency.SelectedItem?.ToString()?.Replace(" Hz", ""), out var freq) ? freq : 50;
                transformer.Phase = cmbPhase.SelectedItem?.ToString() == "Three" ? 3 : 1;
                transformer.Winding = cmbWinding.SelectedItem?.ToString();
                transformer.Vector = cmbVectorGroup.SelectedItem?.ToString();
                // RatingUnit = cmbRatingUnit.SelectedItem?.ToString(), // TODO: Add control
                transformer.Cooling = cmbCoolingType.SelectedItem?.ToString();

                transformer.WindingPrimary = cmbwindingPrimary.SelectedItem?.ToString();
                transformer.PrimaryOne = decimal.TryParse(txtPrimaryOne.Text, out var primary1) ? primary1 : (decimal?)null;
                transformer.PrimaryTwo = decimal.TryParse(txtPrimaryTwo.Text, out var primary2) ? primary2 : (decimal?)null;
                transformer.PrimaryThree = decimal.TryParse(txtPrimaryThree.Text, out var primary3) ? primary3 : (decimal?)null;
                transformer.PrimaryFour = decimal.TryParse(txtPrimaryFour.Text, out var primary4) ? primary4 : (decimal?)null;

                transformer.WindingSecondary = cmbwindingSecondary.SelectedItem?.ToString();
                transformer.SecondaryOne = decimal.TryParse(txtSecondaryOne.Text, out var secondary1) ? secondary1 : (decimal?)null;
                transformer.SecondaryTwo = decimal.TryParse(txtSecondaryTwo.Text, out var secondary2) ? secondary2 : (decimal?)null;
                transformer.SecondaryThree = decimal.TryParse(txtSecondaryThree.Text, out var secondary3) ? secondary3 : (decimal?)null;
                transformer.SecondaryFour = decimal.TryParse(txtSecondaryFour.Text, out var secondary4) ? secondary4 : (decimal?)null;

                transformer.Root = cmbRoot.SelectedItem?.ToString();
                transformer.WindingMaterial = cmbWindingMaterial.SelectedItem?.ToString();
                transformer.TempRise = txtTempRise.Text;
                transformer.TemperatureWinding = txtWinding.Text;
                transformer.RefTemprature = cmbRefTemp.SelectedItem?.ToString();

                //Primary
                transformer.KVA = decimal.TryParse(txtPrimaryKVA.Text, out var kva) ? kva : 0;
                transformer.PrimaryVoltage = decimal.TryParse(txtPrimaryVoltage.Text, out var primaryVoltage) ? primaryVoltage : 0;
                transformer.PrimaryCurrent = decimal.TryParse(txtPrimaryCurrent.Text, out var primaryCurrent) ? primaryCurrent : 0;

                //Secondary
                transformer.SecondaryKVA = decimal.TryParse(txtSecondaryKVA.Text, out var skva) ? skva : 0;
                transformer.SecondaryVoltage = decimal.TryParse(txtSecondaryVoltage.Text, out var secondaryVoltage) ? secondaryVoltage : 0;
                transformer.SecondaryCurrent = decimal.TryParse(txtSecondaryCurrent.Text, out var secondaryCurrent) ? secondaryCurrent : 0;

                transformer.OilQuantity = txtOilQty.Text;
                transformer.TapChanger = cmbTapChanger.SelectedItem?.ToString();
                transformer.TapProvided = cmbTapProvided.SelectedItem?.ToString();
                transformer.WindingVariation = cmbWindingVariation.SelectedItem?.ToString();
                transformer.Voltage = txtVoltage.Text;
                transformer.VoltageTo = txtVoltageto.Text;
                transformer.VoltageIn = txtVoltageIn.Text;
                transformer.VoltageSteps = txtVoltageSteps.Text;
                #endregion

                #region Section 3

                //Winding Resistance
                transformer.HV_1U = decimal.TryParse(txthv1u.Text, out var hv1u) ? hv1u : (decimal?)null;
                transformer.HV_1V = decimal.TryParse(txthv1v.Text, out var hv1v) ? hv1v : (decimal?)null;
                transformer.HV_1W = decimal.TryParse(txthv1w.Text, out var hv1w) ? hv1w : (decimal?)null;
                transformer.HV_Unit = cmbHvUnit.SelectedItem?.ToString();
                transformer.LV_1U = decimal.TryParse(txtlv1u.Text, out var lv1u) ? lv1u : (decimal?)null;
                transformer.LV_1V = decimal.TryParse(txtlv1v.Text, out var lv1v) ? lv1v : (decimal?)null;
                transformer.LV_1W = decimal.TryParse(txtlv1w.Text, out var lv1w) ? lv1w : (decimal?)null;
                transformer.LV_Unit = cmbLvUnit.SelectedItem?.ToString();
                transformer.AcceptanceTolerence = decimal.TryParse(txtAcceptanceLimitTolerence.Text, out var lvLimit) ? lvLimit : (decimal?)null;
                    transformer.HV_TestCurrent = cmbhvCurrent.SelectedItem?.ToString();
                transformer.LV_TestCurrent = cmblvCurrent.SelectedItem?.ToString();
                transformer.ResistanceType = rdbPh.Checked ? "Ph-Ph" : "Ph-N";

                //Insulation Resistance
                transformer.InsulationTime = decimal.TryParse(cmbTime.Text, out var time) ? time : (decimal?)null;

                //Voltage Ratio
                transformer.AcceptanceCriteriavoltageRatio = decimal.TryParse(txtAcceptanceCriteria.Text, out var voltageRatio) ? voltageRatio : (decimal?)null;

                //No Load Loss
                transformer.NoLoadLoass = decimal.TryParse(txtNoLoadLoss.Text, out var noLoadLoss) ? noLoadLoss : (decimal?)null;
                transformer.NoLoadCurrent = decimal.TryParse(txtNoLoadCurrent.Text, out var noLoadCurrent) ? noLoadCurrent : (decimal?)null;
                transformer.CTRatio = cmbCTRatio.SelectedItem?.ToString();
                transformer.PTRatio = cmbPTRatio.SelectedItem?.ToString();

                //Load Loss
                transformer.GuaranteedLoadLoss50 = decimal.TryParse(txtGuaranteedLoadLoss50.Text, out var LoadLoss50) ? LoadLoss50 : null;
                transformer.GuaranteedLoadLoss100 = decimal.TryParse(txtGuaranteedLoadLoss100.Text, out var LoadLoss100) ? LoadLoss100 : null;
                transformer.GuaranteedImpedence = decimal.TryParse(txtGuaranteedImpedence.Text, out var Impedence) ? Impedence : null;
                transformer.TolerenceImpedence = decimal.TryParse(txtTolerenceImpedence.Text, out var TolerenceImpedence) ? TolerenceImpedence : null;
                transformer.CTRatioLoadLoss = cmbCTRatioLoadLoss.SelectedItem?.ToString();
                transformer.PTRatioLoadLoss = cmbCTRatioLoadLoss.SelectedItem?.ToString();
                transformer.TotalLossCheckBox100 = chkTotalLoss100.Checked;
                transformer.TotalLossCheckBox75 = chkTotalLoss75.Checked;

                //IOVT
                transformer.FrqIOVT = decimal.TryParse(txtFreqiovt.Text, out var Freq) ? Freq : null;
                transformer.Time = decimal.TryParse(txtTimeiovt.Text, out var TimeIovt) ? TimeIovt : null;
                transformer.CTRatioIOVT = cmbCtRatioiovt.SelectedItem?.ToString();
                transformer.PTRatioIOVT = cmbPtRatioiovt.SelectedItem?.ToString();
                transformer.TimeVoltageTest = cmbTimeiovt.SelectedItem?.ToString();
                transformer.HV_IOVT = decimal.TryParse(txtHviovt.Text, out var HViovt) ? HViovt : null;
                transformer.LV_IOVT = decimal.TryParse(txtLviovt.Text, out var LViovt) ? LViovt : null;

                //Notes
                transformer.Notes = txtNotes.Text;

                #endregion

                if (isDesignPage)
                    transformer.TemplateName = txtTemplateName.Text;
                if (isDesignPage)
                {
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
                else
                {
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
                    txtStarRating.Text = transformer.StarRating ?? "";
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
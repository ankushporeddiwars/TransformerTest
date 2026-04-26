using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using MaterialSkin;
using MaterialSkin.Controls;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class NewTransformerForm : MaterialForm
    {
        private readonly TransformerService _transformerService;
        private readonly DesignTemplate _designDataService;
        private readonly MasterDataService _masterDataService;
        private readonly UserManagementService _userManagementService;
        private readonly ILogger _logger;
        private int? _currentTransformerId;
        private string _titleName;
        private bool isDesignPage = false;
        private bool isFormLoaded = false;
        private bool ChngTemplate = false;

        public NewTransformerForm(TransformerService transformerService,
                MasterDataService masterDataService, DesignTemplate designDataService, string titleName,
                UserManagementService userManagementService, ILogger logger)
        {
            InitializeComponent();
            SetupMaterialDesign();
            _transformerService = transformerService;
            _masterDataService = masterDataService;
            _titleName = titleName;
            lblTitle.Text = _titleName;
            _designDataService = designDataService;
            _userManagementService = userManagementService;
            _logger = logger;
        }

        private void SetupMaterialDesign()
        {
            var manager = MaterialSkinManager.Instance;
            manager.AddFormToManage(this);
            manager.Theme = MaterialSkinManager.Themes.LIGHT;
            manager.ColorScheme = new ColorScheme(
                Primary.Green600, Primary.Green700,
                Primary.Green200, Accent.Green200,
                TextShade.WHITE
            );

            // ── TITLE BAR BUTTONS ──
            // Use regular Buttons so BackColor is respected (MaterialButton ignores it).
            int btnH  = 30;
            int btnW  = 90;
            int btnY0 = 27;  // aligns top edge with the title text
            int gap   = 6;

            Button MakeTitleBtn(string text, Color back) => new Button
            {
                Text                     = text,
                Size                     = new Size(btnW, btnH),
                BackColor                = back,
                ForeColor                = Color.White,
                FlatStyle                = FlatStyle.Flat,
                Font                     = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor                   = Cursors.Hand,
                Anchor                   = AnchorStyles.Top | AnchorStyles.Right,
                UseVisualStyleBackColor  = false,
                FlatAppearance           = { BorderSize = 0, MouseOverBackColor = Color.Transparent }
            };

            var hSave  = MakeTitleBtn("💾 Save",  Color.FromArgb(67, 160, 71));    // Primary.Green600 - matches btnSubmit
            var hNext  = MakeTitleBtn("▶ Next",   Color.FromArgb(33, 150, 243));   // MaterialSkin default blue
            var hClose = MakeTitleBtn("✖ Close",  Color.FromArgb(244, 67, 54));    // MaterialSkin default red

            hSave.Click  += (s, e) => btnSave_Click(s, e);
            hNext.Click  += (s, e) => btnNext_Click(s, e);
            hClose.Click += (s, e) => Close();

            // System buttons (minimize + close) occupy ~100px on the right
            void LayoutTitleBtns()
            {
                int x = this.ClientSize.Width - 100 - gap;
                foreach (var b in new Control[] { hClose, hNext, hSave })
                {
                    x -= b.Width;
                    b.Location = new Point(x, btnY0);
                    x -= gap;
                }
            }

            this.Controls.AddRange(new Control[] { hSave, hNext, hClose });
            this.Resize += (s, e) => LayoutTitleBtns();
            LayoutTitleBtns();

            // ── BOTTOM BUTTONS ──
            int btnWb = 120, btnHb = 44;
            materialButton1.Text       = "Save";
            materialButton1.Size       = new Size(btnWb, btnHb);
            materialButton1.MouseState = MaterialSkin.MouseState.HOVER;
            materialButton1.Visible    = true;

            btnNext.Size       = new Size(btnWb, btnHb);
            btnNext.MouseState = MaterialSkin.MouseState.HOVER;
            btnNext.Visible    = true;

            btnClose.Size       = new Size(btnWb, btnHb);
            btnClose.MouseState = MaterialSkin.MouseState.HOVER;
            btnClose.Visible    = true;

            // Re-stack content panels
            pnlFirst.Location  = new Point(pnlFirst.Location.X,  6);
            pnlSecond.Location = new Point(pnlSecond.Location.X, pnlFirst.Bottom  + 6);
            pnlThird.Location  = new Point(pnlThird.Location.X,  pnlSecond.Bottom + 6);

            int btnY = pnlThird.Bottom + 16;

            void LayoutBottomBtns()
            {
                int right = pnlMain.Width - gap;
                int y     = btnY;
                foreach (var b in new Control[] { btnClose, btnNext, materialButton1 })
                {
                    right -= b.Width;
                    b.Location = new Point(right, y);
                    right -= gap;
                }
            }

            pnlMain.Dock   = DockStyle.Fill;
            pnlMain.Height = btnY + btnHb + 16;
            LayoutBottomBtns();
            pnlMain.Resize += (s, e) => LayoutBottomBtns();

            SetFontRecursive(pnlMain, 10F);
        }

        private static void SetFontRecursive(Control parent, float size)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MaterialSkin.Controls.MaterialButton ||
                    c is MaterialSkin.Controls.MaterialLabel  ||
                    c is MaterialSkin.Controls.MaterialTextBox)
                    continue;

                // Preserve Bold/Italic style, only change size
                var savedSize = c.Size;
                c.Font = new Font(c.Font.FontFamily, size, c.Font.Style);
                c.Size = savedSize;
                if (c.HasChildren) SetFontRecursive(c, size);
            }
        }

        private async void NewTransformerForm_Load(object sender, EventArgs e)
        {
            isFormLoaded = false;
            await LoadDefaultValues();
            isFormLoaded = true;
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
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async Task LoadDefaultValues()
        {
            try
            {
                // Load dropdown items from master data
                BindComboBox<Dropdown>(cmbTransformerType,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("TransformerType"),
                    "Value", "Id");

                BindComboBox<Dropdown>(cmbFrequency,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Freq"),
                   "Value", "Id");

                BindComboBox<Dropdown>(cmbReviewedBy,
                   (IList<Dropdown>)await _userManagementService.GetDropdownValuesAsync(),
                   "Value", "Id");

                BindComboBox<Dropdown>(cmbTestedBy,
                 (IList<Dropdown>)await _userManagementService.GetDropdownValuesAsync(),
                 "Value", "Id");

                BindComboBox<Dropdown>(cmbPhase,
                 (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Phase"),
                 "Value", "Id");

                BindComboBox<Dropdown>(cmbWinding,
                 (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Winding"),
                 "Value", "Id");

                BindComboBox<Dropdown>(cmbwindingPrimary,
                (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("WindingPri"),
                "Value", "Id");

                BindComboBox<Dropdown>(cmbwindingSecondary,
                     (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("WindingSec"),
                    "Value",
                     "Id"
                );

                BindComboBox<Dropdown>(
                    cmbCondition,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("TransformerCondition"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbRefStandard,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("RefStandard"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbCoolingType,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("CoolingType"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbVectorGroup,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("VectorGroup"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbTapProvided,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Tap"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                   cmbWindingVariation,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Tap"),
                   "Value",
                   "Id"
               );

                BindComboBox<Dropdown>(
                    cmbTapChanger,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("TapChanger"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbRoot,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Root3"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbWindingMaterial,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("WindingMaterial"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbRefTemp,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("RefTemp"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbHvUnit,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Unit"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbLvUnit,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Unit"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbhvCurrent,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("HVCurrent"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmblvCurrent,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("HVCurrent"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbTime,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Time"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbCTRatio,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("CT"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                    cmbPTRatio,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("PT"),
                    "Value",
                    "Id"
                );


                BindComboBox<Dropdown>(
                  CmbHVtoE,
                  (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("IR"),
                  "Value",
                  "Id"
              );

                BindComboBox<Dropdown>(
                  CmbLVtoE,
                  (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("IR"),
                  "Value",
                  "Id"
              );

                BindComboBox<Dropdown>(
                  CmbHVtoLV,
                  (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("IR"),
                  "Value",
                  "Id"
              );

                BindComboBox<Dropdown>(
                    cmbCTRatioLoadLoss,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("CTLoadLoss"),
                    "Value",
                    "Id"
                );

                BindComboBox<Dropdown>(
                   cmbPTRatioLoadLoss,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("PT"),
                   "Value",
                   "Id"
               );

                BindComboBox<Dropdown>(
                   cmbTimeiovt,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Time"),
                   "Value",
                   "Id"
               );

                BindComboBox<Dropdown>(
                  cmbPtRatioiovt,
                  (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("PT"),
                  "Value",
                  "Id"
              );

                BindComboBox<Dropdown>(
                  cmbCtRatioiovt,
                  (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("CT"),
                  "Value",
                  "Id"
              );

                BindComboBox<Dropdown>(cmbDesignData,
                   (IList<Dropdown>)await _designDataService.GetAllAsync(),
                   "Value", "Id"
             );

                BindComboBox<Dropdown>(
                 cmbReviewedBy,
                 (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("ReviewedBy"),
                 "Value",
                 "Id"
             );
                BindComboBox<Dropdown>(
                cmbTestedBy,
                (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("TestedBy"),
                "Value",
                "Id"
            );
                SetDefaultValues();
            }
            catch (Exception ex)
            {

            }
        }
        private void SetDefaultValues()
        {
            // Set default values for all dropdowns
            //if (cmbTransformerType.Items.Count > 0) cmbTransformerType.SelectedIndex = 0;
            //if (cmbFrequency.Items.Count > 0) cmbFrequency.SelectedIndex = 0;
            //if (cmbPhase.Items.Count > 0) cmbPhase.SelectedIndex = 1;
            //if (cmbWinding.Items.Count > 0) cmbWinding.SelectedIndex = 0;
            //if (cmbwindingPrimary.Items.Count > 0) cmbwindingPrimary.SelectedIndex = 1;
            //if (cmbwindingSecondary.Items.Count > 0) cmbwindingSecondary.SelectedIndex = 2;
            //if (cmbCondition.Items.Count > 0) cmbCondition.SelectedIndex = 0;
            //if (cmbRefStandard.Items.Count > 0) cmbRefStandard.SelectedIndex = 0;
            //if (cmbCoolingType.Items.Count > 0) cmbCoolingType.SelectedIndex = 1;
            //if (cmbVectorGroup.Items.Count > 0) cmbVectorGroup.SelectedIndex = 0;
            //if (cmbTapProvided.Items.Count > 0) cmbTapProvided.SelectedIndex = 0;
            //if (cmbWindingVariation.Items.Count > 0) cmbWindingVariation.SelectedIndex = 0;
            //if (cmbTapChanger.Items.Count > 0) cmbTapChanger.SelectedIndex = 0;
            //if (cmbRoot.Items.Count > 0) cmbRoot.SelectedIndex = 0;
            //if (cmbWindingMaterial.Items.Count > 0) cmbWindingMaterial.SelectedIndex = 0;
            //if (cmbRefTemp.Items.Count > 0) cmbRefTemp.SelectedIndex = 0;
            //if (cmbHvUnit.Items.Count > 0) cmbHvUnit.SelectedIndex = 0;
            //if (cmbLvUnit.Items.Count > 0) cmbLvUnit.SelectedIndex = 0;
            //if (cmbhvCurrent.Items.Count > 0) cmbhvCurrent.SelectedIndex = 0;
            //if (cmblvCurrent.Items.Count > 0) cmblvCurrent.SelectedIndex = 0;
            //if (cmbTime.Items.Count > 0) cmbTime.SelectedIndex = 0;
            //if (cmbCTRatio.Items.Count > 0) cmbCTRatio.SelectedIndex = 0;
            //if (cmbPTRatio.Items.Count > 0) cmbPTRatio.SelectedIndex = 0;
            //if (cmbCTRatioLoadLoss.Items.Count > 0) cmbCTRatioLoadLoss.SelectedIndex = 0;
            //if (cmbPTRatioLoadLoss.Items.Count > 0) cmbPTRatioLoadLoss.SelectedIndex = 0;
            //if (cmbTimeiovt.Items.Count > 0) cmbTimeiovt.SelectedIndex = 0;
            //if (cmbPtRatioiovt.Items.Count > 0) cmbPtRatioiovt.SelectedIndex = 0;
            //if (cmbCtRatioiovt.Items.Count > 0) cmbCtRatioiovt.SelectedIndex = 0;
            //if (cmbDesignData.Items.Count > 0) cmbDesignData.SelectedIndex = 0;
            //if (cmbReviewedBy.Items.Count > 0) cmbReviewedBy.SelectedIndex = 0;
            //if (cmbTestedBy.Items.Count > 0) cmbTestedBy.SelectedIndex = 0;

            // Set default dates
            dtpPODate.Value = DateTime.Now;
            dtpTestDate.Value = DateTime.Now;

            txtPrimaryOne.Text = "1U";
            txtPrimaryTwo.Text = "1V";
            txtPrimaryThree.Text = "1W";
            txtPrimaryFour.Text = "-";

            txtSecondaryOne.Text = "2U";
            txtSecondaryTwo.Text = "2V";
            txtSecondaryThree.Text = "2W";
            txtSecondaryFour.Text = "2N";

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
                if (!isDesignPage)
                {
                    transformer.Make = txtManufacturer.Text;
                    transformer.PoNumber = txtPONo.Text;
                    transformer.PODate = DateOnly.FromDateTime(dtpPODate.Value);
                    transformer.TestDate = DateOnly.FromDateTime(dtpTestDate.Value);
                    transformer.TransfomerQty = numTransformers.Value;
                    transformer.SerialNumber = chkAutoSerial.Checked;
                    transformer.DesignData = cmbDesignData.Text;
                    transformer.Conditions = Convert.ToInt32(cmbCondition.SelectedValue);
                    transformer.ReviewedBy = Convert.ToInt32(cmbReviewedBy.SelectedValue);
                    transformer.TestedBy = Convert.ToInt32(cmbTestedBy.SelectedValue);
                    transformer.Witness1 = txtWitness1.Text;
                    transformer.Efficiency = chkEfficiencyReg.Checked;
                    transformer.TotalLoss = chkTotalLoss.Checked;
                }
                #endregion

                #region Section 2

                transformer.Type = Convert.ToInt32(cmbTransformerType.SelectedValue);
                transformer.ReferenceStandard = Convert.ToInt32(cmbRefStandard.SelectedValue);
                transformer.Rating = int.TryParse(txtJobRating.Text, out var rating) ? rating : 0;
                transformer.StarRating = txtStarRating.Text;
                transformer.Frequency = Convert.ToDecimal(cmbFrequency.SelectedValue);
                transformer.Phase = Convert.ToInt32(cmbPhase.SelectedValue);
                transformer.Winding = Convert.ToInt32(cmbWinding.SelectedValue);
                transformer.Vector = Convert.ToInt32(cmbVectorGroup.SelectedValue);
                // RatingUnit = cmbRatingUnit.SelectedItem?.ToString(), // TODO: Add control
                transformer.Cooling = Convert.ToInt32(cmbCoolingType.SelectedValue);

                transformer.WindingPrimary = Convert.ToInt32(cmbwindingPrimary.SelectedValue);
                transformer.PrimaryOne = txtPrimaryOne.Text;
                transformer.PrimaryTwo = txtPrimaryTwo.Text;
                transformer.PrimaryThree = txtPrimaryThree.Text;
                transformer.PrimaryFour = txtPrimaryFour.Text;

                transformer.WindingSecondary = Convert.ToInt32(cmbwindingSecondary.SelectedValue);
                transformer.SecondaryOne = txtSecondaryOne.Text;
                transformer.SecondaryTwo = txtSecondaryTwo.Text;
                transformer.SecondaryThree = txtSecondaryThree.Text;
                transformer.SecondaryFour = txtSecondaryFour.Text;

                transformer.Root = Convert.ToInt32(cmbRoot.SelectedValue);
                transformer.WindingMaterial = Convert.ToInt32(cmbWindingMaterial.SelectedValue);
                transformer.TempRise = txtTempRise.Text;
                transformer.TemperatureWinding = txtWinding.Text;
                transformer.RefTemprature = Convert.ToInt32(cmbRefTemp.SelectedValue);

                //Primary
                transformer.KVA = Convert.ToDecimal(txtPrimaryKVA.Text);
                transformer.PrimaryVoltage = Convert.ToDecimal(txtPrimaryVoltage.Text);
                transformer.PrimaryCurrent = Convert.ToDecimal(txtPrimaryCurrent.Text);

                //Secondary
                transformer.SecondaryKVA = Convert.ToDecimal(txtSecondaryKVA.Text);
                transformer.SecondaryVoltage = Convert.ToDecimal(txtSecondaryVoltage.Text);
                transformer.SecondaryCurrent = Convert.ToDecimal(txtSecondaryCurrent.Text);

                transformer.OilQuantity = txtOilQty.Text;
                transformer.TapChanger = Convert.ToInt32(cmbTapChanger.SelectedValue);
                transformer.TapProvided = Convert.ToInt32(cmbTapProvided.SelectedValue);
                transformer.WindingVariation = Convert.ToInt32(cmbWindingVariation.SelectedValue);
                transformer.Voltage = txtVoltage.Text;
                transformer.VoltageTo = txtVoltageto.Text;
                transformer.VoltageIn = txtVoltageIn.Text;
                transformer.VoltageSteps = txtVoltageSteps.Text;
                #endregion

                #region Section 3

                //Winding cmbwindingPrimary
                transformer.HV_1U = txthv1u.Text;
                transformer.HV_1V = txthv1v.Text;
                transformer.HV_1W = txthv1w.Text;
                transformer.HV_Unit = Convert.ToInt32(cmbHvUnit.SelectedValue);
                transformer.LV_1U = txtlv1u.Text;
                transformer.LV_1V = txtlv1v.Text;
                transformer.LV_1W = txtlv1w.Text;
                transformer.LV_Unit = Convert.ToInt32(cmbLvUnit.SelectedValue);
                transformer.AcceptanceTolerence = txtAcceptanceLimitTolerence.Text;
                transformer.HV_TestCurrent = Convert.ToInt32(cmbhvCurrent.SelectedValue);
                transformer.LV_TestCurrent = Convert.ToInt32(cmblvCurrent.SelectedValue);
                transformer.ResistanceType = rdbPh.Checked ? "Ph-Ph" : "Ph-N";

                //Insulation Resistance
                transformer.InsulationTime = Convert.ToInt32(cmbTime.SelectedValue);
                transformer.HvtoE = Convert.ToInt32(CmbHVtoE.SelectedValue);
                transformer.LVtoE = Convert.ToInt32(CmbLVtoE.SelectedValue);
                transformer.HVtoLV = Convert.ToInt32(CmbHVtoLV.SelectedValue);

                //Voltage Ratio
                transformer.AcceptanceCriteriavoltageRatio = txtAcceptanceCriteria.Text;
                transformer.VectorVoltageRatio = vector.Checked;
                transformer.VectorSingle = Convert.ToInt32(CmbVectorSingle.SelectedValue);
                //No Load Loss
                transformer.NoLoadLoass = txtNoLoadLoss.Text;
                transformer.NoLoadCurrent = txtNoLoadCurrent.Text;
                transformer.CTRatio = Convert.ToInt32(cmbCTRatio.SelectedValue);
                transformer.PTRatio = Convert.ToInt32(cmbPTRatio.SelectedValue);

                //Load Loss
                transformer.CalculationMethod = Rdo1.Checked ? 1 : radioButton2.Checked ? 2 : 3;
                transformer.LLTrip_U = txtlltrip_U.Text;
                transformer.LLTrip_V = txtlltrip_V.Text;
                transformer.LLTrip_W = txtlltrip_W.Text;
                transformer.GuaranteedLoadLoss50 = Convert.ToDecimal(txtGuaranteedLoadLoss50.Text);
                transformer.GuaranteedLoadLoss100 = Convert.ToDecimal(txtGuaranteedLoadLoss100.Text);
                transformer.GuaranteedImpedence = Convert.ToDecimal(txtGuaranteedImpedence.Text);
                transformer.TolerenceImpedence = Convert.ToDecimal(txtTolerenceImpedence.Text);
                transformer.CTRatioLoadLoss = Convert.ToInt32(cmbCTRatioLoadLoss.SelectedValue);
                transformer.PTRatioLoadLoss = Convert.ToInt32(cmbPTRatioLoadLoss.SelectedValue);
                transformer.TotalLossCheckBox100 = chkTotalLoss100.Checked;
                transformer.TotalLossCheckBox75 = chkTotalLoss75.Checked;

                //IOVT
                transformer.FrqIOVT = Convert.ToDecimal(txtFreqiovt.Text);
                transformer.Time = Convert.ToDecimal(txtTimeiovt.Text);
                transformer.CTRatioIOVT = Convert.ToInt32(cmbCtRatioiovt.SelectedValue);
                transformer.PTRatioIOVT = Convert.ToInt32(cmbPtRatioiovt.SelectedValue);
                transformer.TimeVoltageTest = Convert.ToInt32(cmbTimeiovt.SelectedValue);
                transformer.HV_IOVT = Convert.ToDecimal(txtHviovt.Text);
                transformer.LV_IOVT = Convert.ToDecimal(txtLviovt.Text);

                //Notes
                transformer.Notes = txtNotes.Text;

                //Labels
                transformer.lblPrim      = lblPrim.Text;
                transformer.lblSecondary = lblSecondary.Text;

                #endregion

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
                _logger.LogError("NewTransformerForm: Error saving transformer", ex);
            }
        }

        public async Task LoadTransformerAsync(int id)
        {
            try
            {
                var transformer = await _designDataService.GetByIdAsync(id);
                if (transformer != null)
                {
                    //_currentTransformerId = transformer;

                    // Section 1
                    // txtManufacturer.Text = transformer.Make ?? "";
                    // txtPONo.Text = transformer.PoNumber ?? "";
                    //if (transformer.PODate != null)
                    //    dtpPODate.Value = transformer.PODate.ToDateTime(TimeOnly.MinValue);
                    //if (transformer.TestDate != null)
                    //    dtpTestDate.Value = transformer.TestDate.ToDateTime(TimeOnly.MinValue);

                    //numTransformers.Value = transformer.TransfomerQty;
                    //chkAutoSerial.Checked = transformer.SerialNumber == true ? true : false;
                    //cmbDesignData.Text = transformer.DesignData;
                    //cmbCondition.SelectedValue = transformer.Conditions;
                    //cmbReviewedBy.SelectedValue = transformer.ReviewedBy;
                    //chkEfficiencyReg.Checked = transformer.Efficiency == true ? true : false;
                    //chkTotalLoss.Checked = transformer.TotalLoss == true ? true : false;

                    // Section 2
                    cmbTransformerType.SelectedValue = transformer.Type;
                    cmbRefStandard.SelectedValue = transformer.ReferenceStandard;
                    txtJobRating.Text = transformer.Rating.ToString();
                    txtStarRating.Text = transformer.StarRating ?? "";
                    cmbFrequency.SelectedValue = (int)transformer.Frequency;
                    cmbPhase.SelectedValue = transformer.Phase;
                    cmbWinding.SelectedValue = transformer.Winding;
                    cmbVectorGroup.SelectedValue = transformer.Vector;
                    cmbCoolingType.SelectedValue = transformer.Cooling;

                    cmbwindingPrimary.SelectedValue = transformer.WindingPrimary;
                    txtPrimaryOne.Text = transformer.PrimaryOne?.ToString() ?? "1U";
                    txtPrimaryTwo.Text = transformer.PrimaryTwo?.ToString() ?? "1V";
                    txtPrimaryThree.Text = transformer.PrimaryThree?.ToString() ?? "1W";
                    txtPrimaryFour.Text = transformer.PrimaryFour?.ToString() ?? "-";

                    cmbwindingSecondary.SelectedValue = transformer.WindingSecondary;
                    txtSecondaryOne.Text = transformer.SecondaryOne?.ToString() ?? "2U";
                    txtSecondaryTwo.Text = transformer.SecondaryTwo?.ToString() ?? "2V";
                    txtSecondaryThree.Text = transformer.SecondaryThree?.ToString() ?? "2W";
                    txtSecondaryFour.Text = transformer.SecondaryFour?.ToString() ?? "2N";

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
                    cmbHvUnit.SelectedValue = transformer.HV_Unit;
                    txtlv1u.Text = transformer.LV_1U?.ToString() ?? "";
                    txtlv1v.Text = transformer.LV_1V?.ToString() ?? "";
                    txtlv1w.Text = transformer.LV_1W?.ToString() ?? "";
                    cmbLvUnit.SelectedValue = transformer.LV_Unit;
                    txtAcceptanceLimitTolerence.Text = transformer.AcceptanceTolerence?.ToString() ?? "";
                    cmbhvCurrent.SelectedValue = transformer.HV_TestCurrent;
                    cmblvCurrent.SelectedValue = transformer.LV_TestCurrent;
                    rdbPh.Checked = transformer.ResistanceType == "Ph-Ph";
                    rdbPhn.Checked = transformer.ResistanceType == "Ph-N";

                    cmbRoot.SelectedValue = transformer.Root;
                    cmbWindingMaterial.SelectedValue = transformer.WindingMaterial;
                    txtTempRise.Text = transformer.TempRise ?? "";
                    txtWinding.Text = transformer.TemperatureWinding ?? "";
                    cmbRefTemp.SelectedValue = transformer.RefTemprature;

                    txtOilQty.Text = transformer.OilQuantity ?? "";
                    cmbTapChanger.SelectedValue = transformer.TapChanger;
                    cmbTapProvided.SelectedValue = transformer.TapProvided;
                    cmbWindingVariation.SelectedValue = transformer.WindingVariation;
                    txtVoltage.Text = transformer.Voltage ?? "";
                    txtVoltageto.Text = transformer.VoltageTo ?? "";
                    txtVoltageIn.Text = transformer.VoltageIn ?? "";
                    txtVoltageSteps.Text = transformer.VoltageSteps ?? "";

                    // Insulation Resistance
                    cmbTime.SelectedValue = transformer.InsulationTime;
                    CmbHVtoE.SelectedValue = transformer.HvtoE;
                    CmbLVtoE.SelectedValue = transformer.LVtoE;
                    CmbHVtoLV.SelectedValue = transformer.HVtoLV;

                    // Voltage Ratio
                    txtAcceptanceCriteria.Text = transformer.AcceptanceCriteriavoltageRatio ?? "";
                    vector.Checked = transformer.VectorVoltageRatio.HasValue && transformer.VectorVoltageRatio.Value;
                    CmbVectorSingle.SelectedValue = transformer.VectorSingle;

                    // No Load Loss
                    txtNoLoadLoss.Text = transformer.NoLoadLoass ?? "";
                    txtNoLoadCurrent.Text = transformer.NoLoadCurrent ?? "";
                    cmbCTRatio.SelectedValue = transformer.CTRatio;
                    cmbPTRatio.SelectedValue = transformer.PTRatio;

                    // Load Loss
                    Rdo1.Checked         = transformer.CalculationMethod == 1;
                    radioButton2.Checked = transformer.CalculationMethod == 2;
                    Rdo3.Checked         = transformer.CalculationMethod == 3;
                    txtlltrip_U.Text = transformer.LLTrip_U ?? "";
                    txtlltrip_V.Text = transformer.LLTrip_V ?? "";
                    txtlltrip_W.Text = transformer.LLTrip_W ?? "";
                    txtGuaranteedLoadLoss50.Text = transformer.GuaranteedLoadLoss50.ToString();
                    txtGuaranteedLoadLoss100.Text = transformer.GuaranteedLoadLoss100.ToString();
                    txtGuaranteedImpedence.Text = transformer.GuaranteedImpedence.ToString();
                    txtTolerenceImpedence.Text = transformer.TolerenceImpedence.ToString();
                    cmbCTRatioLoadLoss.SelectedValue = transformer.CTRatioLoadLoss;
                    cmbPTRatioLoadLoss.SelectedValue = transformer.PTRatioLoadLoss;
                    chkTotalLoss100.Checked = transformer.TotalLossCheckBox100;
                    chkTotalLoss75.Checked = transformer.TotalLossCheckBox75;

                    // IOVT
                    txtFreqiovt.Text = transformer.FrqIOVT.ToString();
                    txtTimeiovt.Text = transformer.Time.ToString();
                    cmbCtRatioiovt.SelectedValue = transformer.CTRatioIOVT;
                    cmbPtRatioiovt.SelectedValue = transformer.PTRatioIOVT;
                    cmbTimeiovt.SelectedValue = transformer.TimeVoltageTest;
                    txtHviovt.Text = transformer.HV_IOVT.ToString();
                    txtLviovt.Text = transformer.LV_IOVT.ToString();

                    // Notes
                    txtNotes.Text = transformer.Notes ?? "";

                    // Labels
                    lblPrim.Text      = transformer.lblPrim      ?? "-";
                    lblSecondary.Text = transformer.lblSecondary ?? "-";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("NewTransformerForm: Error loading transformer", ex);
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
                _logger.LogError("NewTransformerForm: Error deleting transformer", ex);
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

        private void chkAutoSerial_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoSerial.Checked)
            {
                txtSerialNumber.Visible = true;
                btngenerate.Visible = true;
            }
            else
            {
                txtSerialNumber.Visible = false;
                btngenerate.Visible = false;
            }
        }

        private async void cmbPhase_SelectedValueChanged(object sender, EventArgs e)
        {
            IEnumerable<string> vectorGroups = Enumerable.Empty<string>(); // Initialize with an empty enumerable  
                                                                           //if (isFormLoaded)
                                                                           //{
                                                                           //    if (cmbPhase.Text == "Single")
                                                                           //    {
                                                                           //        BindComboBox<Dropdown>(
                                                                           //          cmbCtRatioiovt,
                                                                           //          (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("VectorGroupSinglePhase"),
                                                                           //          "Value",
                                                                           //          "Id"
                                                                           //      );
                                                                           //    }
                                                                           //    else
                                                                           //    {
                                                                           //        BindComboBox<Dropdown>(
                                                                           //          cmbCtRatioiovt,
                                                                           //          (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("VectorGroup"),
                                                                           //          "Value",
                                                                           //          "Id"
                                                                           //      );
                                                                           //    }
                                                                           //cmbVectorGroup.Items.Add("Select One");
                                                                           //cmbVectorGroup.Items.AddRange(vectorGroups.ToArray());
                                                                           //if (cmbVectorGroup.Items.Count > 0) cmbVectorGroup.SelectedIndex = 1;
                                                                           //}
        }

        private async void cmbVectorGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            var vectorName = (cmbVectorGroup.SelectedItem as Dropdown)?.Value;
            if (string.IsNullOrEmpty(vectorName) || vectorName == "Select One")
            {
                lblPrim.Text      = "-";
                lblSecondary.Text = "-";
                return;
            }
            try
            {
                var result = await _masterDataService.GetVectorConnectionsAsync(vectorName);
                lblPrim.Text      = result?.Conn1 ?? "-";
                lblSecondary.Text = result?.Conn2 ?? "-";
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading vector connections", ex);
            }
        }

        public void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void cmbDesignData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDesignData == null || cmbDesignData.Items.Count <= 0) return;
            if (cmbDesignData.SelectedItem is not Dropdown selected || selected.Id == 0) return;
            LoadTransformerAsync(selected.Id);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (Control cnt in pnlSecond.Controls)
                {
                    if (cnt is TextBox || cnt is ComboBox)
                        cnt.Text = "";
                    if (cnt is CheckBox chk)
                        chk.Checked = false;
                }
                foreach (Control cnt in groupBox2.Controls)
                {
                    if (cnt is TextBox)
                        cnt.Text = "";
                }
                foreach (Control cnt in groupBox3.Controls)
                {
                    if (cnt is TextBox)
                        cnt.Text = "";
                }
                ChngTemplate = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("btnClear_Click", ex);
            }
        }

        private void cmbReviewedBy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public static void BindComboBox<T>(ComboBox comboBox, IList<T> data, string displayMember, string valueMember)
        {
            //if (addDefaultItem)
            //{
            if (data != null && data.Any())
            {
                var list = data.ToList();

                //var defaultItem = Activator.CreateInstance<T>();

                ////typeof(T).GetProperty(displayMember)?.SetValue(defaultItem, defaultText);
                //typeof(T).GetProperty(valueMember)?.SetValue(defaultItem, 0);

                //list.Insert(0, defaultItem);
                comboBox.DataSource = list;
                //}
                //else
                //{
                //    comboBox.DataSource = data;
                //}

                comboBox.DisplayMember = displayMember;
                comboBox.ValueMember = valueMember;
                if (comboBox.Items.Count > 1)
                    comboBox.SelectedIndex = 1;
                else
                    comboBox.SelectedIndex = 0;
            }
        }
    }
}
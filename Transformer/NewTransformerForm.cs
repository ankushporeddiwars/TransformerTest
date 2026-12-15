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
        private bool _isEditMode = false;
        public int? TransformerIdToLoad { get; set; }
        private MaterialSkin.Controls.MaterialButton _btnEditBottom;
        private Button _hEdit;
        private const int _btnHb = 44;
        private const int _gap = 6;

        private void LayoutBottomBtns()
        {
            if (_btnEditBottom == null) return;
            int right = pnlMain.Width - _gap;
            int y = pnlMain.Height - _btnHb - 8;
            foreach (var b in new Control[] { btnClose, btnNext, _btnEditBottom, materialButton1 })
            {
                right -= b.Width;
                b.Location = new Point(right, y);
                right -= _gap;
            }
        }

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
            int btnH = 26;   // fits inside the 30px title bar (Padding.Top = 30)
            int btnW = 90;
            int btnY0 = 2;   // centres within the 30px title bar
            int gap = 6;

            Button MakeTitleBtn(string text, Color back) => new Button
            {
                Text = text,
                Size = new Size(btnW, btnH),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                UseVisualStyleBackColor = false,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.Transparent }
            };

            var hSave  = MakeTitleBtn("💾 Save",   Color.FromArgb(67, 160, 71));
            _hEdit     = MakeTitleBtn("✏ Edit",   Color.FromArgb(255, 152, 0));
            var hNext  = MakeTitleBtn("▶ Next",   Color.FromArgb(33, 150, 243));
            var hClose = MakeTitleBtn("✖ Close",  Color.FromArgb(244, 67, 54));
            _hEdit.Enabled = false;

            hSave.Click  += (s, e) => btnSave_Click(s, e);
            _hEdit.Click += (s, e) => btnEdit_Click(s, e);
            hNext.Click  += (s, e) => btnNext_Click(s, e);
            hClose.Click += (s, e) => Close();

            void LayoutTitleBtns()
            {
                int x = this.ClientSize.Width - 100 - gap;
                foreach (var b in new Control[] { hClose, hNext, _hEdit, hSave })
                {
                    x -= b.Width;
                    b.Location = new Point(x, btnY0);
                    x -= gap;
                }
            }

            this.Controls.AddRange(new Control[] { hSave, _hEdit, hNext, hClose });
            foreach (var b in new Control[] { hSave, _hEdit, hNext, hClose })
                b.BringToFront();
            this.Resize += (s, e) => LayoutTitleBtns();
            LayoutTitleBtns();

            // ── BOTTOM BUTTONS ──
            int btnWb = 120;

            materialButton1.Text       = "Save";
            materialButton1.Size       = new Size(btnWb, _btnHb);
            materialButton1.MouseState = MaterialSkin.MouseState.HOVER;
            materialButton1.Visible    = true;
            materialButton1.Click     += (s, e) => btnSave_Click(s, e);

            btnNext.Size       = new Size(btnWb, _btnHb);
            btnNext.MouseState = MaterialSkin.MouseState.HOVER;
            btnNext.Visible    = true;

            btnClose.Size       = new Size(btnWb, _btnHb);
            btnClose.MouseState = MaterialSkin.MouseState.HOVER;
            btnClose.Visible    = true;

            // Edit button for the bottom bar
            _btnEditBottom = new MaterialSkin.Controls.MaterialButton
            {
                Text                 = "Edit",
                Size                 = new Size(btnWb, _btnHb),
                HighEmphasis         = true,
                Type                 = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained,
                UseAccentColor       = false,
                UseVisualStyleBackColor = true,
                NoAccentTextColor    = Color.FromArgb(255, 152, 0),
                MouseState           = MaterialSkin.MouseState.HOVER,
                Enabled              = false,
                Name                 = "btnEditBottom",
            };
            _btnEditBottom.Click += btnEdit_Click;
            pnlMain.Controls.Add(_btnEditBottom);

            // Re-stack content panels
            pnlFirst.Location  = new Point(pnlFirst.Location.X, 6);
            pnlSecond.Location = new Point(pnlSecond.Location.X, pnlFirst.Bottom + 6);
            pnlThird.Location  = new Point(pnlThird.Location.X, pnlSecond.Bottom + 6);

            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Resize += (s, e) => LayoutBottomBtns();
            LayoutBottomBtns();

            SetFontRecursive(this, 10F);
        }

        private static void SetFontRecursive(Control parent, float size)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MaterialSkin.Controls.MaterialButton ||
                    c is MaterialSkin.Controls.MaterialLabel ||
                    c is MaterialSkin.Controls.MaterialTextBox)
                    continue;
                if (c is Label headerLbl && headerLbl.BorderStyle == BorderStyle.FixedSingle)
                    continue;
                if (c.Tag is string tag && tag == "fixed-font")
                    continue;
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

            if (TransformerIdToLoad.HasValue)
                await LoadTransformerAsync(TransformerIdToLoad.Value);

            await ApplyVectorConnectionsAsync();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SetInputBackColorRecursive(this);
            LayoutBottomBtns();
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
                (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("testedby"),
                "Value",
                "Id"
            );
                var allTransformers = await _transformerService.GetAllAsync();
                cmbPONo.Items.Clear();
                cmbManufacturer.Items.Clear();
                foreach (var t in allTransformers)
                {
                    if (!string.IsNullOrWhiteSpace(t.PoNumber) && !cmbPONo.Items.Contains(t.PoNumber))
                        cmbPONo.Items.Add(t.PoNumber);
                    if (!string.IsNullOrWhiteSpace(t.Make) && !cmbManufacturer.Items.Contains(t.Make))
                        cmbManufacturer.Items.Add(t.Make);
                }

                SetDefaultValues();
            }
            catch (Exception ex)
            {

            }
        }
        private void SetDefaultValues()
        {
            cmbHvUnit.SelectedIndex = 0;
            cmbLvUnit.SelectedIndex = 1;
            _isEditMode = false;
            cmbPONo.Text = "";
            cmbManufacturer.Text = "";
            SetEditLock(locked: false);

            if (_btnEditBottom != null) 
            { 
                _btnEditBottom.Enabled = false; 
                _btnEditBottom.Text = "Edit"; 
            }
            if (_hEdit != null)         
            {
                _hEdit.Enabled = false;  
                _hEdit.Text = "✏ Edit";
            }

            // Set default values for all dropdowns
            //if (cmbTransformerType.Items.Count > 0) cmbTransformerType.SelectedIndex = 0;
            //if (cmbFrequency.Items.Count > 0) cmbFrequency.SelectedIndex = 0;
            //if (cmbPhase.Items.Count > 0) cmbPhase.SelectedIndex = 1;
            //if (cmbWinding.Items.Count > 0) cmbWinding.SelectedIndex = 0;
            //if (cmbwindingPrimary.Items.Count > 0) cmbwindingPrimary.SelectedIndex = 1;
            if (cmbwindingSecondary.Items.Count > 0) cmbwindingSecondary.SelectedIndex = 2;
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

            if (string.IsNullOrWhiteSpace(cmbManufacturer.Text)) errors.Add("Manufacturer");
            if (string.IsNullOrWhiteSpace(cmbPONo.Text)) errors.Add("PO Number");
            if (cmbTransformerType.SelectedIndex == -1) errors.Add("Transformer Type");
            if (cmbRefStandard.SelectedIndex == -1) errors.Add("Reference Standard");
            if (!int.TryParse(txtJobRating.Text.Trim(), out var jobRating) || jobRating <= 0) errors.Add("Job Rating (must be a valid whole number)");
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
                    transformer.Make = cmbManufacturer.Text;
                    transformer.PoNumber = cmbPONo.Text;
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
                transformer.Rating = int.Parse(txtJobRating.Text.Trim());
                transformer.StarRating = cmbStarRating.Text;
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
                transformer.lblPrim = lblPrim.Text;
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
            bool wasLoaded = isFormLoaded;
            isFormLoaded = false;
            try
            {
                // Load from TransformerService (full entity) not DesignTemplate
                var transformer = await _transformerService.GetByIdAsync(id);
                if (transformer == null) return;

                _currentTransformerId = transformer.Id;

                // Section 1 — Order / Customer details
                cmbManufacturer.Text = transformer.Make ?? "";
                cmbPONo.Text = transformer.PoNumber ?? "";
                if (transformer.PODate != default) dtpPODate.Value = transformer.PODate.ToDateTime(TimeOnly.MinValue);
                if (transformer.TestDate != default) dtpTestDate.Value = transformer.TestDate.ToDateTime(TimeOnly.MinValue);
                numTransformers.Value = transformer.TransfomerQty > 0 ? transformer.TransfomerQty : 1;
                chkAutoSerial.Checked = transformer.SerialNumber;
                cmbDesignData.Text = transformer.DesignData ?? "";
                if (transformer.Conditions != 0) cmbCondition.SelectedValue = transformer.Conditions;
                if (transformer.ReviewedBy != 0) cmbReviewedBy.SelectedValue = transformer.ReviewedBy;
                if (transformer.TestedBy != 0) cmbTestedBy.SelectedValue = transformer.TestedBy;
                txtWitness1.Text = transformer.Witness1 ?? "";
                chkEfficiencyReg.Checked = transformer.Efficiency;
                chkTotalLoss.Checked = transformer.TotalLoss;

                // Section 2
                cmbTransformerType.SelectedValue = transformer.Type;
                cmbRefStandard.SelectedValue = transformer.ReferenceStandard;
                txtJobRating.Text = transformer.Rating.ToString();
                cmbStarRating.Text = transformer.StarRating ?? "";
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
                SetCalculationMethod(transformer.CalculationMethod);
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
                lblPrim.Text = transformer.lblPrim ?? "-";
                lblSecondary.Text = transformer.lblSecondary ?? "-";

                _isEditMode = true;
                SetEditLock(locked: true);
                if (_btnEditBottom != null) { _btnEditBottom.Enabled = true; _btnEditBottom.Text = "Edit"; }
                if (_hEdit != null)         { _hEdit.Enabled = true;         _hEdit.Text = "✏ Edit"; }
            }
            catch (Exception ex)
            {
                _logger.LogError("NewTransformerForm: Error loading transformer", ex);
            }
            finally
            {
                isFormLoaded = wasLoaded;
                await ApplyVectorConnectionsAsync();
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

        private void cmbPhase_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";

            if (phase == "Three")
            {
                txthv1v.Text = txthv1u.Text;
                txthv1w.Text = txthv1u.Text;
                txtlv1v.Text = txtlv1u.Text;
                txtlv1w.Text = txtlv1u.Text;
            }
            else
            {
                txthv1v.Text = "";
                txthv1w.Text = "";
                txtlv1v.Text = "";
                txtlv1w.Text = "";
            }

            cmbwindingPrimary_SelectedIndexChanged(sender, e);
            cmbwindingSecondary_SelectedIndexChanged(sender, e);
        }

        private async void cmbVectorGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            await ApplyVectorConnectionsAsync();
        }

        private async Task ApplyVectorConnectionsAsync()
        {
            var vectorName = (cmbVectorGroup.SelectedItem as Dropdown)?.Value;
            if (string.IsNullOrEmpty(vectorName) || vectorName == "Select One")
            {
                lblPrim.Text = "-";
                lblSecondary.Text = "-";
                return;
            }
            try
            {
                var result = await _masterDataService.GetVectorConnectionsAsync(vectorName);
                lblPrim.Text = result?.Conn1 ?? "-";
                lblSecondary.Text = result?.Conn2 ?? "-";
                cmbwindingPrimary_SelectedIndexChanged(this, EventArgs.Empty);
                cmbwindingSecondary_SelectedIndexChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading vector connections", ex);
            }
        }

        private void cmbwindingPrimary_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            string conn = lblPrim.Text;

            if (phase == "Single")
            {
                txtPrimaryOne.Text = "A1";
                txtPrimaryTwo.Text = "-";
                txtPrimaryThree.Text = "-";
                txtPrimaryFour.Text = "A2";
                txtPrimaryTwo.Enabled = false;
                txtPrimaryThree.Enabled = false;
            }
            else if (phase == "Three")
            {
                txtPrimaryOne.Text = "1U";
                txtPrimaryTwo.Text = "1V";
                txtPrimaryThree.Text = "1W";
                txtPrimaryFour.Text = (conn == "DELTA") ? "-" : "1N";
                txtPrimaryTwo.Enabled = true;
                txtPrimaryThree.Enabled = true;
            }
        }

        private void cmbwindingSecondary_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            string conn = lblSecondary.Text;

            if (phase == "Single")
            {
                txtSecondaryOne.Text = "a1";
                txtSecondaryTwo.Text = "-";
                txtSecondaryThree.Text = "-";
                txtSecondaryFour.Text = "a2";
                txtSecondaryTwo.Enabled = false;
                txtSecondaryThree.Enabled = false;
            }
            else if (phase == "Three")
            {
                txtSecondaryOne.Text = "2U";
                txtSecondaryTwo.Text = "2V";
                txtSecondaryThree.Text = "2W";
                txtSecondaryFour.Text = (conn == "DELTA") ? "-" : "2N";
                txtSecondaryTwo.Enabled = true;
                txtSecondaryThree.Enabled = true;
            }
        }

        private void txtPrimaryKVA_TextChanged(object sender, EventArgs e)
        {
            txtSecondaryKVA.Text = txtPrimaryKVA.Text;
            RecalcPrimaryCurrent();
        }

        private void txtPrimaryVoltage_TextChanged(object sender, EventArgs e)
        {
            RecalcPrimaryCurrent();
        }

        private void txtSecondaryKVA_TextChanged(object sender, EventArgs e)
        {
            RecalcSecondaryCurrent();
        }

        private void txtSecondaryVoltage_TextChanged(object sender, EventArgs e)
        {
            RecalcSecondaryCurrent();
        }

        private void RecalcPrimaryCurrent()
        {
            if (!double.TryParse(txtPrimaryKVA.Text, out double kva) ||
                !double.TryParse(txtPrimaryVoltage.Text, out double volt) || volt == 0)
                return;

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            double root = (cmbRoot.SelectedItem as Dropdown) != null &&
                          double.TryParse((cmbRoot.SelectedItem as Dropdown).Value, out double r) ? r : 1.0;

            double current = (phase == "Three")
                ? Math.Round((1000 * kva) / (volt * root), 2)
                : Math.Round((1000 * kva) / volt, 2);

            txtPrimaryCurrent.Text = current.ToString();
        }

        private void RecalcSecondaryCurrent()
        {
            if (!double.TryParse(txtSecondaryKVA.Text, out double kva) ||
                !double.TryParse(txtSecondaryVoltage.Text, out double volt) || volt == 0)
                return;

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            double root = (cmbRoot.SelectedItem as Dropdown) != null &&
                          double.TryParse((cmbRoot.SelectedItem as Dropdown).Value, out double r) ? r : 1.0;

            double current = (phase == "Three")
                ? Math.Round((1000 * kva) / (volt * root), 2)
                : Math.Round((1000 * kva) / volt, 2);

            txtSecondaryCurrent.Text = current.ToString();
        }

        private void txtVoltageIn_Leave(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVoltageIn.Text))
                    return;

                double varRV = 0;
                string variationText = cmbWindingVariation.Text.Trim();
                string primText      = cmbwindingPrimary.Text.Trim();
                string secText       = cmbwindingSecondary.Text.Trim();

                if (variationText == primText)
                    double.TryParse(txtPrimaryVoltage.Text, out varRV);
                else if (variationText == secText)
                    double.TryParse(txtSecondaryVoltage.Text, out varRV);

                double.TryParse(txtVoltage.Text,   out double volts1);
                double.TryParse(txtVoltageto.Text,  out double volts2);
                double.TryParse(txtVoltageIn.Text,  out double perSteps);

                double varVP1 = varRV * (1 + volts1 / 100);
                double varVP2 = varRV * (1 + volts2 / 100);

                if (perSteps != 0 && varRV != 0)
                    txtVoltageSteps.Text = Math.Round(((Math.Abs(varVP1 - varVP2) / perSteps) / varRV) * 100, 0).ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError("NewTransformerForm.txtVoltageIn_Leave", ex);
            }
        }

        private void txthv1u_TextChanged(object sender, EventArgs e)
        {
            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            if (phase == "Three")
            {
                txthv1v.Text = txthv1u.Text;
                txthv1w.Text = txthv1u.Text;
            }
            else
            {
                txthv1v.Text = "";
                txthv1w.Text = "";
            }
        }

        private void txtlv1u_TextChanged(object sender, EventArgs e)
        {
            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            if (phase == "Three")
            {
                txtlv1v.Text = txtlv1u.Text;
                txtlv1w.Text = txtlv1u.Text;
            }
            else
            {
                txtlv1v.Text = "";
                txtlv1w.Text = "";
            }
        }

        private void txtTempRise_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtTempRise.Text, out double val) && val > 100)
            {
                MessageBox.Show("Invalid Temperature", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTempRise.Text = "";
            }
        }

        private void txtWinding_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtWinding.Text, out double val) && val > 100)
            {
                MessageBox.Show("Invalid Temperature", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWinding.Text = "";
            }
        }

        private void txtFreqiovt_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(txtFreqiovt.Text, out double iovtFreq) || iovtFreq == 0) return;

            if (cmbFrequency.SelectedItem is Dropdown freqItem &&
                double.TryParse(freqItem.Value, out double mainFreq))
            {
                txtTimeiovt.Text = Math.Round((120 * mainFreq) / iovtFreq, 0).ToString();
            }
        }

        private void cmbTapChanger_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            string tapChangerText = (cmbTapChanger.SelectedItem as Dropdown)?.Value ?? "";
            bool isNone = tapChangerText.Equals("NONE", StringComparison.OrdinalIgnoreCase);

            groupBox1.Visible = !isNone;

            if (isNone)
            {
                cmbWindingVariation.SelectedIndex = -1;
                cmbTapProvided.SelectedIndex = -1;
                txtVoltage.Text = "0";
                txtVoltageto.Text = "0";
                txtVoltageIn.Text = "0";
                txtVoltageSteps.Text = "0";
            }

            cmbwindingPrimary_SelectedIndexChanged(sender, e);
            cmbwindingSecondary_SelectedIndexChanged(sender, e);
        }

        public void btnEdit_Click(object sender, EventArgs e)
        {
            if (!_isEditMode) return;

            bool locked = !cmbPONo.Enabled; // current state before toggle
            SetEditLock(locked: !locked);

            // locked=true → just unlocked (editing) → show "Cancel"
            // locked=false → just locked (cancelled) → show "Edit"
            string label       = locked ? "Cancel" : "Edit";
            string titleLabel  = locked ? "✖ Cancel" : "✏ Edit";
            if (_btnEditBottom != null) _btnEditBottom.Text = label;
            if (_hEdit != null)         _hEdit.Text         = titleLabel;
        }

        private void SetEditLock(bool locked)
        {
            cmbPONo.Enabled         = !locked;
            cmbManufacturer.Enabled = !locked;
            dtpPODate.Enabled       = !locked;
            numTransformers.Enabled = !locked;
        }

        private async void cmbPONo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            if (string.IsNullOrWhiteSpace(cmbPONo.Text)) return;

            var all = await _transformerService.GetAllAsync();
            var match = all.FirstOrDefault(t =>
                string.Equals(t.PoNumber, cmbPONo.Text, StringComparison.OrdinalIgnoreCase));

            //if (match != null)
            //    await LoadTransformerAsync(match.Id);
        }

        private void cmbPONo_TextChanged(object sender, EventArgs e)
        {
            string clean = cmbPONo.Text
                .Replace("(", "").Replace(")", "")
                .Replace("'", "").Replace("\"", "");

            if (clean != cmbPONo.Text)
            {
                int pos = cmbPONo.SelectionStart;
                cmbPONo.Text = clean;
                cmbPONo.SelectionStart = Math.Max(0, pos - 1);
            }
        }

        private void cmbManufacturer_TextChanged(object sender, EventArgs e)
        {
            string clean = cmbManufacturer.Text
                .Replace("(", "").Replace(")", "")
                .Replace("'", "").Replace("\"", "");

            if (clean != cmbManufacturer.Text)
            {
                int pos = cmbManufacturer.SelectionStart;
                cmbManufacturer.Text = clean;
                cmbManufacturer.SelectionStart = Math.Max(0, pos - 1);
            }
        }

        private void cmbDesignData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            if (cmbDesignData == null || cmbDesignData.Items.Count <= 0) return;
            if (cmbDesignData.SelectedItem is not Dropdown selected || selected.Id == 0) return;
            _ = FillFromTemplateAsync(selected.Id);
        }

        // Default is radioButton2 (method 2) — design templates never store a method,
        // and Rdo1/Rdo3 are hidden, so only an explicit 1 or 3 selects those.
        private void SetCalculationMethod(int? method)
        {
            if (method == 1)      Rdo1.Checked = true;
            else if (method == 3) Rdo3.Checked = true;
            else                  radioButton2.Checked = true;
        }

        private async Task FillFromTemplateAsync(int templateId)
        {
            bool wasLoaded = isFormLoaded;
            isFormLoaded = false;
            try
            {
                var t = await _designDataService.GetByIdAsync(templateId);
                if (t == null) return;

                // Section 2
                cmbTransformerType.SelectedValue   = t.Type;
                cmbRefStandard.SelectedValue        = t.ReferenceStandard;
                txtJobRating.Text                   = t.Rating > 0 ? t.Rating.ToString() : "";
                cmbStarRating.Text                  = t.StarRating ?? "";
                cmbFrequency.SelectedValue          = (int)t.Frequency;
                cmbPhase.SelectedValue              = t.Phase;
                if (t.Winding.HasValue)  cmbWinding.SelectedValue = t.Winding;
                cmbVectorGroup.SelectedValue        = t.Vector;
                cmbCoolingType.SelectedValue        = t.Cooling;

                cmbwindingPrimary.SelectedValue     = t.WindingPrimary;
                txtPrimaryOne.Text                  = t.PrimaryOne   ?? "1U";
                txtPrimaryTwo.Text                  = t.PrimaryTwo   ?? "1V";
                txtPrimaryThree.Text                = t.PrimaryThree ?? "1W";
                txtPrimaryFour.Text                 = t.PrimaryFour  ?? "-";

                cmbwindingSecondary.SelectedValue   = t.WindingSecondary;
                txtSecondaryOne.Text                = t.SecondaryOne   ?? "2U";
                txtSecondaryTwo.Text                = t.SecondaryTwo   ?? "2V";
                txtSecondaryThree.Text              = t.SecondaryThree ?? "2W";
                txtSecondaryFour.Text               = t.SecondaryFour  ?? "2N";

                txtPrimaryKVA.Text      = t.KVA > 0             ? t.KVA.ToString()             : "";
                txtPrimaryVoltage.Text  = t.PrimaryVoltage > 0  ? t.PrimaryVoltage.ToString()  : "";
                txtPrimaryCurrent.Text  = t.PrimaryCurrent > 0  ? t.PrimaryCurrent.ToString()  : "";
                txtSecondaryKVA.Text    = t.SecondaryKVA > 0    ? t.SecondaryKVA.ToString()    : "";
                txtSecondaryVoltage.Text= t.SecondaryVoltage > 0? t.SecondaryVoltage.ToString(): "";
                txtSecondaryCurrent.Text= t.SecondaryCurrent > 0? t.SecondaryCurrent.ToString(): "";

                // Section 3 — Winding Resistance
                txthv1u.Text = t.HV_1U ?? "";
                txthv1v.Text = t.HV_1V ?? "";
                txthv1w.Text = t.HV_1W ?? "";
                if (t.HV_Unit.HasValue)       cmbHvUnit.SelectedValue   = t.HV_Unit;
                txtlv1u.Text = t.LV_1U ?? "";
                txtlv1v.Text = t.LV_1V ?? "";
                txtlv1w.Text = t.LV_1W ?? "";
                if (t.LV_Unit.HasValue)       cmbLvUnit.SelectedValue   = t.LV_Unit;
                txtAcceptanceLimitTolerence.Text = t.AcceptanceTolerence ?? "";
                if (t.HV_TestCurrent > 0)     cmbhvCurrent.SelectedValue = t.HV_TestCurrent;
                if (t.LV_TestCurrent > 0)     cmblvCurrent.SelectedValue = t.LV_TestCurrent;
                rdbPh.Checked  = t.ResistanceType == "Ph-Ph";
                rdbPhn.Checked = t.ResistanceType == "Ph-N";

                if (t.Root.HasValue)           cmbRoot.SelectedValue           = t.Root;
                if (t.WindingMaterial.HasValue) cmbWindingMaterial.SelectedValue = t.WindingMaterial;
                txtTempRise.Text  = t.TempRise            ?? "";
                txtWinding.Text   = t.TemperatureWinding  ?? "";
                if (t.RefTemprature.HasValue)  cmbRefTemp.SelectedValue        = t.RefTemprature;

                txtOilQty.Text = t.OilQuantity ?? "";
                if (t.TapChanger.HasValue)      cmbTapChanger.SelectedValue      = t.TapChanger;
                if (t.TapProvided.HasValue)     cmbTapProvided.SelectedValue     = t.TapProvided;
                if (t.WindingVariation.HasValue) cmbWindingVariation.SelectedValue = t.WindingVariation;
                txtVoltage.Text      = t.Voltage      ?? "";
                txtVoltageto.Text    = t.VoltageTo    ?? "";
                txtVoltageIn.Text    = t.VoltageIn    ?? "";
                txtVoltageSteps.Text = t.VoltageSteps ?? "";

                // Insulation Resistance
                if (t.InsulationTime.HasValue) cmbTime.SelectedValue   = t.InsulationTime;
                if (t.HvtoE.HasValue)          CmbHVtoE.SelectedValue  = t.HvtoE;
                if (t.LVtoE.HasValue)          CmbLVtoE.SelectedValue  = t.LVtoE;
                if (t.HVtoLV.HasValue)         CmbHVtoLV.SelectedValue = t.HVtoLV;

                // Voltage Ratio
                txtAcceptanceCriteria.Text = t.AcceptanceCriteriavoltageRatio ?? "";
                vector.Checked             = t.VectorVoltageRatio ?? false;
                if (t.VectorSingle.HasValue) CmbVectorSingle.SelectedValue = t.VectorSingle;

                // No Load Loss
                txtNoLoadLoss.Text    = t.NoLoadLoass    ?? "";
                txtNoLoadCurrent.Text = t.NoLoadCurrent  ?? "";
                if (t.CTRatio.HasValue) cmbCTRatio.SelectedValue = t.CTRatio;
                if (t.PTRatio.HasValue) cmbPTRatio.SelectedValue = t.PTRatio;

                // Load Loss
                SetCalculationMethod(t.CalculationMethod);
                txtlltrip_U.Text    = t.LLTrip_U ?? "";
                txtlltrip_V.Text    = t.LLTrip_V ?? "";
                txtlltrip_W.Text    = t.LLTrip_W ?? "";
                txtGuaranteedLoadLoss50.Text  = t.GuaranteedLoadLoss50?.ToString()  ?? "";
                txtGuaranteedLoadLoss100.Text = t.GuaranteedLoadLoss100?.ToString() ?? "";
                txtGuaranteedImpedence.Text   = t.GuaranteedImpedence?.ToString()   ?? "";
                txtTolerenceImpedence.Text    = t.TolerenceImpedence?.ToString()    ?? "";
                if (t.CTRatioLoadLoss.HasValue) cmbCTRatioLoadLoss.SelectedValue = t.CTRatioLoadLoss;
                if (t.PTRatioLoadLoss.HasValue) cmbPTRatioLoadLoss.SelectedValue = t.PTRatioLoadLoss;
                chkTotalLoss100.Checked = t.TotalLossCheckBox100;
                chkTotalLoss75.Checked  = t.TotalLossCheckBox75;

                // IOVT
                txtFreqiovt.Text = t.FrqIOVT?.ToString() ?? "";
                txtTimeiovt.Text = t.Time?.ToString()    ?? "";
                if (t.CTRatioIOVT.HasValue)      cmbCtRatioiovt.SelectedValue = t.CTRatioIOVT;
                if (t.PTRatioIOVT.HasValue)      cmbPtRatioiovt.SelectedValue = t.PTRatioIOVT;
                if (t.TimeVoltageTest.HasValue)  cmbTimeiovt.SelectedValue    = t.TimeVoltageTest;
                txtHviovt.Text = t.HV_IOVT?.ToString() ?? "";
                txtLviovt.Text = t.LV_IOVT?.ToString() ?? "";

                // Notes & labels
                txtNotes.Text         = t.Notes         ?? "";
                lblPrim.Text          = t.lblPrim        ?? "-";
                lblSecondary.Text     = t.lblSecondary   ?? "-";
            }
            catch (Exception ex)
            {
                _logger.LogError("NewTransformerForm: Error filling from template", ex);
            }
            finally
            {
                isFormLoaded = wasLoaded;
                await ApplyVectorConnectionsAsync();
            }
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
using System.Security.Cryptography.Xml;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class TransformerDesign : MaterialSkin.Controls.MaterialForm
    {
        private readonly DesignTemplate _designDataService;
        private readonly MasterDataService _masterDataService;
        private readonly ILogger _logger;
        private int? _currentDesignId;
        private bool isFormLoaded = false;
        private Button _hEdit;
        private MaterialSkin.Controls.MaterialButton _mbEdit;

        // Template-name intelligent search (mirrors txtManufacturer in TransformerTestingForm)
        private List<Dropdown> _allTemplates = new();
        private Panel pnlTemplateSuggest;
        private ListBox lstTemplateSuggest;
        private ManufacturerOutsideClickFilter? _templateOutsideFilter;
        private int _templateHoverIndex = -1;
        private bool _suppressTemplateSearch;

        public TransformerDesign(DesignTemplate designDataService, MasterDataService masterDataService, ILogger logger)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _designDataService = designDataService;
            _masterDataService = masterDataService;
            _logger = logger;
        }
        private void cmbFrequency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void TransformerDesign_Load(object sender, EventArgs e)
        {
            SetupMaterialDesign();
            isFormLoaded = false;
            await LoadDefaultValues();
            InitializeTemplateAutocomplete();
            await LoadTemplatesAsync();
            isFormLoaded = true;
            // Defaults were assigned while isFormLoaded was false, so the Tap Changer
            // handler never ran — run it now so a default of NONE hides its controls.
            cmbTapChanger_SelectedIndexChanged(this, EventArgs.Empty);
            await ApplyVectorConnectionsAsync();
        }

        /// <summary>
        /// Applies visibility / enabled state that depends on Tap Changer and Phase,
        /// WITHOUT changing any values. Used after loading a saved design, where the
        /// SelectedIndexChanged handlers are suppressed (they would overwrite loaded data).
        /// </summary>
        private void ApplyDependentControlStates()
        {
            string tapChangerText = (cmbTapChanger.SelectedItem as Dropdown)?.Value ?? "";
            groupBox1.Visible = !tapChangerText.Equals("NONE", StringComparison.OrdinalIgnoreCase);

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            bool multiTerminal = phase != "Single";
            txtPrimaryTwo.Enabled     = multiTerminal;
            txtPrimaryThree.Enabled   = multiTerminal;
            txtSecondaryTwo.Enabled   = multiTerminal;
            txtSecondaryThree.Enabled = multiTerminal;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SetInputBackColorRecursive(this);
            SetTextBoxBorderRecursive(this);
        }

        private void SetupMaterialDesign()
        {
            // ── MaterialSkin green theme ──
            var mgr = MaterialSkin.MaterialSkinManager.Instance;
            mgr.Theme = MaterialSkin.MaterialSkinManager.Themes.LIGHT;
            mgr.ColorScheme = new MaterialSkin.ColorScheme(
                MaterialSkin.Primary.Green600, MaterialSkin.Primary.Green700,
                MaterialSkin.Primary.Green200, MaterialSkin.Accent.Green200,
                MaterialSkin.TextShade.WHITE);

            // ── Title bar buttons — fit inside the 30 px title band ──
            int btnW = 90, btnH = 26, btnY = 2, gap = 6;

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

            var hSave = MakeTitleBtn("💾 Save", Color.FromArgb(67, 160, 71));
            _hEdit    = MakeTitleBtn("✏️ Edit", Color.FromArgb(33, 150, 243));
            var hClose = MakeTitleBtn("✖ Close", Color.FromArgb(244, 67, 54));
            _hEdit.Enabled = false;

            hSave.Click  += btnSave_Click;
            _hEdit.Click += btnEdit_Click;
            hClose.Click += btnClose_Click;

            void LayoutTitleBtns()
            {
                int x = this.ClientSize.Width - 100 - gap;
                foreach (var b in new Control[] { hClose, _hEdit, hSave })
                {
                    x -= b.Width;
                    b.Location = new Point(x, btnY);
                    x -= gap;
                }
            }

            this.Controls.AddRange(new Control[] { hSave, _hEdit, hClose });
            foreach (var b in new Control[] { hSave, _hEdit, hClose })
                b.BringToFront();
            this.Resize += (s, e) => LayoutTitleBtns();
            LayoutTitleBtns();

            // ── Shrink the header band — it was 103 px, 55 px is enough ──
            pnlHeader.Height = 55;

            // ── pnlMain: fills everything below pnlHeader, like NewTransformerForm ──
            var pnlMain = new Panel
            {
                BackColor = Color.FromArgb(248, 250, 252),
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Name = "pnlMain"
            };

            // Move pnlSecond and pnlThird from the form into pnlMain
            this.Controls.Remove(pnlSecond);
            this.Controls.Remove(pnlThird);

            // Fix pnlThird height — was 0 in the designer
           // pnlThird.Height = 420;

            // Place panels inside pnlMain (widths set by ResizeContent below)
            pnlSecond.Location = new Point(9, 6);
            pnlThird.Location = new Point(9, pnlSecond.Bottom + 6);

            pnlMain.Controls.Add(pnlSecond);
            pnlMain.Controls.Add(pnlThird);

            this.Controls.Add(pnlMain);
            pnlMain.BringToFront();

            // ── Bottom MaterialButtons inside pnlMain ──
            int btnWb = 120, btnHb = 44, gapB = 6;

            var mbSave = new MaterialSkin.Controls.MaterialButton
            {
                Text = "Save",
                Size = new Size(btnWb, btnHb),
                HighEmphasis = true,
                Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained,
                UseAccentColor = false,
                MouseState = MaterialSkin.MouseState.HOVER,
                Visible = true
            };
            _mbEdit = new MaterialSkin.Controls.MaterialButton
            {
                Text = "Edit",
                Size = new Size(btnWb, btnHb),
                HighEmphasis = true,
                Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained,
                UseAccentColor = false,
                MouseState = MaterialSkin.MouseState.HOVER,
                Enabled = false,
                Visible = true
            };
            var mbClose = new MaterialSkin.Controls.MaterialButton
            {
                Text = "Close",
                Size = new Size(btnWb, btnHb),
                HighEmphasis = true,
                Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained,
                UseAccentColor = false,
                MouseState = MaterialSkin.MouseState.HOVER,
                Visible = true
            };

            mbSave.Click  += btnSave_Click;
            _mbEdit.Click += btnEdit_Click;
            mbClose.Click += btnClose_Click;

            pnlMain.Controls.AddRange(new Control[] { mbSave, _mbEdit, mbClose });

            // ── Resize helper — keeps panels and bottom buttons fitted to pnlMain ──
            void ResizeContent()
            {
                if (pnlMain.ClientSize.Width < 10) return;

                int w = pnlMain.ClientSize.Width - 18; // 9 px margin each side
                pnlSecond.Width = w;
                pnlThird.Width = w;
                pnlThird.Location = new Point(9, pnlSecond.Bottom + 6);

                int right = pnlMain.ClientSize.Width - gapB;
                int y = pnlThird.Bottom + 16;
                foreach (var b in new Control[] { mbClose, _mbEdit, mbSave })
                {
                    right -= b.Width;
                    b.Location = new Point(right, y);
                    right -= gapB;
                }
            }

            pnlMain.Resize += (s, e) => ResizeContent();
            this.Shown += (s, e) => ResizeContent(); // fires after maximize takes effect

            // ── Font ──
            SetFontRecursive(pnlSecond, 10F);
            SetFontRecursive(pnlThird, 10F);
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

        private static void SetInputBackColorRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RichTextBox)
                    c.BackColor = Color.White;
                if (c.HasChildren) SetInputBackColorRecursive(c);
            }
        }

        private static void SetTextBoxBorderRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox txt)
                    txt.BorderStyle = BorderStyle.FixedSingle;
                if (c.HasChildren) SetTextBoxBorderRecursive(c);
            }
        }
        private async Task LoadDefaultValues()
        {
            try
            {
                // Load dropdown items from master data
                BindComboBox<Dropdown>(cmbTemplateList,
                   (IList<Dropdown>)await _designDataService.GetAllAsync(),
                   "Value", "Id");

                BindComboBox<Dropdown>(cmbTransformerType,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("TransformerType"),
                    "Value", "Id");

                BindComboBox<Dropdown>(cmbFrequency,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("Freq"),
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
                    cmbCTRatio,
                   (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("CTLoadLoss"),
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
                    cmbCTRatioLoadLoss,
                    (IList<Dropdown>)await _masterDataService.GetDropdownValuesAsync("CT"),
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

                SetDefaultValues();
            }
            catch (Exception ex)
            {
                // Fallback to hardcoded values if master data fails
                //cmbTransformerType.Items.AddRange(new[] { "Distribution", "Power", "Auto" });
                //cmbFrequency.Items.AddRange(new[] { "50", "60" });
                //cmbPhase.Items.AddRange(new[] { "Single", "Three" });
                //cmbWinding.Items.AddRange(new[] { "Two", "Three" });
                SetDefaultValues();
            }
        }
        private void SetDefaultValues()
        {
            cmbVectorGroup.SelectedIndex = 0;
            cmbwindingSecondary.SelectedIndex = 2;
            cmbRefStandard.SelectedIndex = 0;
            cmbFrequency.SelectedIndex = 0;
            cmbTimeiovt.SelectedIndex = 2;
            cmbHvUnit.SelectedIndex = 0;
            cmbLvUnit.SelectedIndex = 1;
            txtPrimaryOne.Text = "1U";
            txtPrimaryTwo.Text = "1V";
            txtPrimaryThree.Text = "1W";
            txtPrimaryFour.Text = "-";

            txtSecondaryOne.Text = "2U";
            txtSecondaryTwo.Text = "2V";
            txtSecondaryThree.Text = "2W";
            txtSecondaryFour.Text = "2N";
        }
        private bool ValidateForm()
        {
            var errors = new List<string>();

            if (cmbTransformerType.SelectedIndex == -1) errors.Add("Transformer Type");
            if (cmbRefStandard.SelectedIndex == -1) errors.Add("Reference Standard");
            if (!int.TryParse(txtJobRating.Text.Trim(), out var jobRating) || jobRating <= 0) errors.Add("Job Rating (must be a valid whole number)");
            if (cmbFrequency.SelectedIndex == -1) errors.Add("Frequency");
            if (cmbPhase.SelectedIndex == -1) errors.Add("Phase");
            if (cmbWinding.SelectedIndex == -1) errors.Add("Winding");

            if (errors.Count > 0)
            {
                MessageBox.Show($"Please fill the following required fields:\n\n• {string.Join("\n• ", errors)}",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        public async Task LoadTransformerAsync(int id)
        {
            bool wasLoaded = isFormLoaded;
            isFormLoaded = false;
            try
            {
                var designData = await _designDataService.GetByIdAsync(id);
                if (designData != null)
                {
                    _currentDesignId = designData.DesignId;

                    // Section 2
                    cmbTransformerType.SelectedValue = designData.Type;
                    cmbRefStandard.SelectedValue = designData.ReferenceStandard;
                    _suppressTemplateSearch = true;
                    txtTemplateName.Text = designData.TemplateName;
                    _suppressTemplateSearch = false;
                    txtJobRating.Text = designData.Rating.ToString();
                    cmbStarRating.Text = designData.StarRating ?? "";
                    cmbFrequency.SelectedValue = (int)designData.Frequency;
                    cmbPhase.SelectedValue = designData.Phase;
                    cmbWinding.SelectedValue = designData.Winding;
                    cmbVectorGroup.SelectedValue = designData.Vector;
                    cmbCoolingType.SelectedValue = designData.Cooling;

                    cmbwindingPrimary.SelectedValue = designData.WindingPrimary;
                    txtPrimaryOne.Text = designData.PrimaryOne?.ToString() ?? "1U";
                    txtPrimaryTwo.Text = designData.PrimaryTwo?.ToString() ?? "1V";
                    txtPrimaryThree.Text = designData.PrimaryThree?.ToString() ?? "1W";
                    txtPrimaryFour.Text = designData.PrimaryFour?.ToString() ?? "-";

                    cmbwindingSecondary.SelectedValue = designData.WindingSecondary;
                    txtSecondaryOne.Text = designData.SecondaryOne?.ToString() ?? "2U";
                    txtSecondaryTwo.Text = designData.SecondaryTwo?.ToString() ?? "2V";
                    txtSecondaryThree.Text = designData.SecondaryThree?.ToString() ?? "2W";
                    txtSecondaryFour.Text = designData.SecondaryFour?.ToString() ?? "2N";

                    txtPrimaryKVA.Text = designData.KVA.ToString();
                    txtPrimaryVoltage.Text = designData.PrimaryVoltage.ToString();
                    txtPrimaryCurrent.Text = designData.PrimaryCurrent.ToString();

                    txtSecondaryKVA.Text = designData.SecondaryKVA.ToString();
                    txtSecondaryVoltage.Text = designData.SecondaryVoltage.ToString();
                    txtSecondaryCurrent.Text = designData.SecondaryCurrent.ToString();

                    cmbRoot.SelectedValue = designData.Root;
                    cmbWindingMaterial.SelectedValue = designData.WindingMaterial;
                    txtTempRise.Text = designData.TempRise ?? "";
                    txtWinding.Text = designData.TemperatureWinding ?? "";
                    cmbRefTemp.SelectedValue = designData.RefTemprature;
                    txtOilQty.Text = designData.OilQuantity ?? "";
                    cmbTapChanger.SelectedValue = designData.TapChanger;
                    cmbTapProvided.SelectedValue = designData.TapProvided;
                    cmbWindingVariation.SelectedValue = designData.WindingVariation;
                    txtVoltage.Text = designData.Voltage ?? "";
                    txtVoltageto.Text = designData.VoltageTo ?? "";
                    txtVoltageIn.Text = designData.VoltageIn ?? "";
                    txtVoltageSteps.Text = designData.VoltageSteps ?? "";

                    // Section 3 - Winding Resistance
                    txthv1u.Text = designData.HV_1U?.ToString() ?? "";
                    txthv1v.Text = designData.HV_1V?.ToString() ?? "";
                    txthv1w.Text = designData.HV_1W?.ToString() ?? "";
                    cmbHvUnit.SelectedValue = designData.HV_Unit;
                    txtlv1u.Text = designData.LV_1U?.ToString() ?? "";
                    txtlv1v.Text = designData.LV_1V?.ToString() ?? "";
                    txtlv1w.Text = designData.LV_1W?.ToString() ?? "";
                    cmbLvUnit.SelectedValue = designData.LV_Unit;
                    txtAcceptanceLimitTolerence.Text = designData.AcceptanceTolerence?.ToString() ?? "";
                    cmbhvCurrent.SelectedValue = designData.HV_TestCurrent;
                    cmblvCurrent.SelectedValue = designData.LV_TestCurrent;
                    rdbPh.Checked = designData.ResistanceType == "Ph-Ph";
                    rdbPhn.Checked = designData.ResistanceType == "Ph-N";

                    // Insulation Resistance
                    cmbTime.SelectedValue = designData.InsulationTime;
                    CmbHVtoE.SelectedValue = designData.HvtoE;
                    CmbLVtoE.SelectedValue = designData.LVtoE;
                    CmbHVtoLV.SelectedValue = designData.HVtoLV;

                    // Voltage Ratio
                    txtAcceptanceCriteria.Text = designData.AcceptanceCriteriavoltageRatio?.ToString() ?? "";
                    vector.Checked = designData.VectorVoltageRatio == true;

                    // No Load Loss
                    txtNoLoadLoss.Text = designData.NoLoadLoass?.ToString() ?? "";
                    txtNoLoadCurrent.Text = designData.NoLoadCurrent?.ToString() ?? "";
                    cmbCTRatio.SelectedValue = designData.CTRatio;
                    cmbPTRatio.SelectedValue = designData.PTRatio;
                    txtA.Text = designData.NllA ?? "";
                    txtB.Text = designData.NllB ?? "";
                    txtC.Text = designData.NllC ?? "";
                    CmbNLLEnergised.Text = designData.NllEnergised;
                    chkNllCT.Checked = designData.NllCT;

                    // Load Loss
                    txtGuaranteedLoadLoss50.Text = designData.GuaranteedLoadLoss50.ToString();
                    txtGuaranteedLoadLoss100.Text = designData.GuaranteedLoadLoss100.ToString();
                    txtGuaranteedImpedence.Text = designData.GuaranteedImpedence.ToString();
                    txtTolerenceImpedence.Text = designData.TolerenceImpedence.ToString();
                    cmbCTRatioLoadLoss.SelectedValue = designData.CTRatioLoadLoss;
                    cmbPTRatioLoadLoss.SelectedValue = designData.PTRatioLoadLoss;
                    chkTotalLoss100.Checked = designData.TotalLossCheckBox100;
                    chkTotalLoss75.Checked = designData.TotalLossCheckBox75;

                    // IOVT
                    txtFreqiovt.Text = designData.FrqIOVT.ToString();
                    txtTimeiovt.Text = designData.Time.ToString();
                    cmbCtRatioiovt.SelectedValue = designData.CTRatioIOVT;
                    cmbPtRatioiovt.SelectedValue = designData.PTRatioIOVT;
                    cmbTimeiovt.SelectedValue = designData.TimeVoltageTest;
                    txtHviovt.Text = designData.HV_IOVT.ToString();
                    txtLviovt.Text = designData.LV_IOVT.ToString();

                    // Notes
                    txtNotes.Text = designData.Notes ?? "";

                    // Labels
                    lblPrim.Text = designData.lblPrim ?? "-";
                    lblSecondary.Text = designData.lblSecondary ?? "-";

                    if (_mbEdit != null) _mbEdit.Enabled = true;
                    if (_hEdit  != null) _hEdit.Enabled  = true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerDesign: Error loading designData", ex);
            }
            finally
            {
                ApplyDependentControlStates();
                isFormLoaded = wasLoaded;
                // Refresh connection labels only — don't reset the loaded terminal names
                await ApplyVectorConnectionsAsync(applyWindingDefaults: false);
            }
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var designData = new DesignDataEntity();

                #region Section 2

                designData.Type = Convert.ToInt32(cmbTransformerType.SelectedValue);
                designData.TemplateName = txtTemplateName.Text;
                designData.ReferenceStandard = Convert.ToInt32(cmbRefStandard.SelectedValue);
                designData.Rating = int.Parse(txtJobRating.Text.Trim());
                designData.StarRating = cmbStarRating.Text;
                designData.Frequency = Convert.ToInt32(cmbFrequency.SelectedValue);
                designData.Phase = Convert.ToInt32(cmbPhase.SelectedValue);
                designData.Winding = Convert.ToInt32(cmbWinding.SelectedValue);
                designData.Vector = Convert.ToInt32(cmbVectorGroup.SelectedValue);
                // RatingUnit = cmbRatingUnit.SelectedItem?.ToString(), // TODO: Add control
                designData.Cooling = Convert.ToInt32(cmbCoolingType.SelectedValue);

                designData.WindingPrimary = Convert.ToInt32(cmbwindingPrimary.SelectedValue);
                designData.PrimaryOne = txtPrimaryOne.Text;
                designData.PrimaryTwo = txtPrimaryTwo.Text;
                designData.PrimaryThree = txtPrimaryThree.Text;
                designData.PrimaryFour = txtPrimaryFour.Text;

                designData.WindingSecondary = Convert.ToInt32(cmbwindingSecondary.SelectedValue);
                designData.SecondaryOne = txtSecondaryOne.Text;
                designData.SecondaryTwo = txtSecondaryTwo.Text;
                designData.SecondaryThree = txtSecondaryThree.Text;
                designData.SecondaryFour = txtSecondaryFour.Text;

                designData.Root = Convert.ToInt32(cmbRoot.SelectedValue);
                designData.WindingMaterial = Convert.ToInt32(cmbWindingMaterial.SelectedValue);
                designData.TempRise = txtTempRise.Text;
                designData.TemperatureWinding = txtWinding.Text;
                designData.RefTemprature = Convert.ToInt32(cmbRefTemp.SelectedValue);

                //Primary
                designData.KVA = Convert.ToDecimal(txtPrimaryKVA.Text);
                designData.PrimaryVoltage = Convert.ToDecimal(txtPrimaryVoltage.Text);
                designData.PrimaryCurrent = Convert.ToDecimal(txtPrimaryCurrent.Text);

                //Secondary
                designData.SecondaryKVA = Convert.ToDecimal(txtSecondaryKVA.Text);
                designData.SecondaryVoltage = Convert.ToDecimal(txtSecondaryVoltage.Text);
                designData.SecondaryCurrent = Convert.ToDecimal(txtSecondaryCurrent.Text);

                designData.OilQuantity = txtOilQty.Text;
                designData.TapChanger = Convert.ToInt32(cmbTapChanger.SelectedValue);
                designData.TapProvided = Convert.ToInt32(cmbTapProvided.SelectedValue);
                designData.WindingVariation = Convert.ToInt32(cmbWindingVariation.SelectedValue);
                designData.Voltage = txtVoltage.Text;
                designData.VoltageTo = txtVoltageto.Text;
                designData.VoltageIn = txtVoltageIn.Text;
                designData.VoltageSteps = txtVoltageSteps.Text;
                #endregion

                #region Section 3

                //Winding Resistance
                designData.HV_1U = txthv1u.Text;
                designData.HV_1V = txthv1v.Text;
                designData.HV_1W = txthv1w.Text;
                designData.HV_Unit = Convert.ToInt32(cmbHvUnit.SelectedValue);
                designData.LV_1U = txtlv1u.Text;
                designData.LV_1V = txtlv1v.Text;
                designData.LV_1W = txtlv1w.Text;
                designData.LV_Unit = Convert.ToInt32(cmbLvUnit.SelectedValue);
                designData.AcceptanceTolerence = txtAcceptanceLimitTolerence.Text;
                designData.HV_TestCurrent = Convert.ToInt32(cmbhvCurrent.SelectedValue);
                designData.LV_TestCurrent = Convert.ToInt32(cmblvCurrent.SelectedValue);
                designData.ResistanceType = rdbPh.Checked ? "Ph-Ph" : "Ph-N";

                //Insulation Resistance
                designData.InsulationTime = Convert.ToInt32(cmbTime.SelectedValue);
                designData.HvtoE = Convert.ToInt32(CmbHVtoE.SelectedValue);
                designData.LVtoE = Convert.ToInt32(CmbLVtoE.SelectedValue);
                designData.HVtoLV = Convert.ToInt32(CmbHVtoLV.SelectedValue);

                //Voltage Ratio
                designData.AcceptanceCriteriavoltageRatio = txtAcceptanceCriteria.Text;
                designData.VectorVoltageRatio = vector.Checked;

                //No Load Loss
                designData.NoLoadLoass = txtNoLoadLoss.Text;
                designData.NoLoadCurrent = txtNoLoadCurrent.Text;
                designData.CTRatio = Convert.ToInt32(cmbCTRatio.SelectedValue);
                designData.PTRatio = Convert.ToInt32(cmbPTRatio.SelectedValue);
                designData.NllA = txtA.Text;
                designData.NllB = txtB.Text;
                designData.NllC = txtC.Text;
                designData.NllEnergised = CmbNLLEnergised.SelectedItem?.ToString() ?? "Select One";
                designData.NllCT = chkNllCT.Checked ? true : false;

                //Load Loss
                designData.GuaranteedLoadLoss50 = Convert.ToDecimal(txtGuaranteedLoadLoss50.Text);
                designData.GuaranteedLoadLoss100 = Convert.ToDecimal(txtGuaranteedLoadLoss100.Text);
                designData.GuaranteedImpedence = Convert.ToDecimal(txtGuaranteedImpedence.Text);
                designData.TolerenceImpedence = Convert.ToDecimal(txtTolerenceImpedence.Text);
                designData.CTRatioLoadLoss = Convert.ToInt32(cmbCTRatioLoadLoss.SelectedValue);
                designData.PTRatioLoadLoss = Convert.ToInt32(cmbPTRatioLoadLoss.SelectedValue);
                designData.TotalLossCheckBox100 = chkTotalLoss100.Checked;
                designData.TotalLossCheckBox75 = chkTotalLoss75.Checked;

                //IOVT
                designData.FrqIOVT = Convert.ToDecimal(txtFreqiovt.Text);
                designData.Time = Convert.ToDecimal(txtTimeiovt.Text);
                designData.CTRatioIOVT = Convert.ToInt32(cmbCtRatioiovt.SelectedValue);
                designData.PTRatioIOVT = Convert.ToInt32(cmbPtRatioiovt.SelectedValue);
                designData.TimeVoltageTest = Convert.ToInt32(cmbTimeiovt.SelectedValue);
                designData.HV_IOVT = Convert.ToDecimal(txtHviovt.Text);
                designData.LV_IOVT = Convert.ToDecimal(txtLviovt.Text);

                //Notes
                designData.Notes = txtNotes.Text;

                //Labels
                designData.lblPrim = lblPrim.Text;
                designData.lblSecondary = lblSecondary.Text;

                #endregion
                if (_currentDesignId.HasValue)
                {
                    designData.DesignId = _currentDesignId.Value;
                    await _designDataService.UpdateAsync(designData);
                    MessageBox.Show("Design updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var result = await _designDataService.CreateAsync(designData);
                    _currentDesignId = result.DesignId;
                    MessageBox.Show("Design saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                // Refresh the suggestion list so new/renamed templates show up
                await LoadTemplatesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerDesign: Error saving designData", ex);
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            txtTemplateName.Visible = false;
            cmbTemplateList.Visible = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region Template name intelligent search

        private async Task LoadTemplatesAsync()
        {
            try
            {
                var data = await _designDataService.GetAllAsync();
                _allTemplates = data
                    .Where(t => t.Id != 0 && !string.IsNullOrWhiteSpace(t.Value))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerDesign: Error loading templates", ex);
            }
        }

        private void InitializeTemplateAutocomplete()
        {
            lstTemplateSuggest = new ListBox
            {
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F),
                IntegralHeight = false,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 22
            };
            lstTemplateSuggest.DrawItem += LstTemplateSuggest_DrawItem;
            lstTemplateSuggest.MouseMove += (s, e) =>
            {
                int idx = lstTemplateSuggest.IndexFromPoint(e.Location);
                if (idx != _templateHoverIndex)
                {
                    _templateHoverIndex = idx;
                    lstTemplateSuggest.Invalidate();
                }
            };
            lstTemplateSuggest.MouseLeave += (s, e) =>
            {
                if (_templateHoverIndex != -1)
                {
                    _templateHoverIndex = -1;
                    lstTemplateSuggest.Invalidate();
                }
            };
            lstTemplateSuggest.MouseDown += (s, e) =>
            {
                int index = lstTemplateSuggest.IndexFromPoint(e.Location);
                if (index != ListBox.NoMatches && lstTemplateSuggest.Items[index] is Dropdown d)
                    SelectTemplate(d);
            };
            lstTemplateSuggest.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && lstTemplateSuggest.SelectedItem is Dropdown d)
                {
                    SelectTemplate(d);
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    HideTemplatePanel();
                    txtTemplateName.Focus();
                    e.Handled = true;
                }
            };

            // Parented to the form so it can float over the panels below the textbox
            pnlTemplateSuggest = new Panel { Visible = false, BorderStyle = BorderStyle.None, Padding = new Padding(0) };
            pnlTemplateSuggest.Controls.Add(lstTemplateSuggest);
            Controls.Add(pnlTemplateSuggest);
            pnlTemplateSuggest.BringToFront();

            txtTemplateName.TextChanged += TxtTemplateName_TextChanged;
            txtTemplateName.KeyDown += TxtTemplateName_KeyDown;
            txtTemplateName.Leave += (s, e) =>
            {
                // Delay so a ListBox click can register before we hide
                Task.Delay(200).ContinueWith(_ =>
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    try
                    {
                        Invoke(() =>
                        {
                            if (!lstTemplateSuggest.Focused) HideTemplatePanel();
                        });
                    }
                    catch (ObjectDisposedException) { }
                    catch (InvalidOperationException) { }
                });
            };

            // Hide if the scrollable area moves under the floating list
            if (pnlSecond.Parent is ScrollableControl scroller)
                scroller.Scroll += (s, e) => HideTemplatePanel();
        }

        private void TxtTemplateName_TextChanged(object? sender, EventArgs e)
        {
            if (_suppressTemplateSearch || !isFormLoaded || !txtTemplateName.Focused) return;

            string search = txtTemplateName.Text.Trim();
            if (string.IsNullOrEmpty(search) || _allTemplates.Count == 0)
            {
                HideTemplatePanel();
                return;
            }

            var filtered = _allTemplates
                .Where(t => t.Value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (filtered.Count == 0)
            {
                HideTemplatePanel();
                return;
            }

            lstTemplateSuggest.DataSource = null;
            lstTemplateSuggest.DataSource = filtered;
            lstTemplateSuggest.DisplayMember = "Value";
            lstTemplateSuggest.ValueMember = "Id";
            lstTemplateSuggest.SelectedIndex = -1;

            PositionAndShowTemplatePanel(filtered.Count);
        }

        private void TxtTemplateName_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!lstTemplateSuggest.Visible) return;

            if (e.KeyCode == Keys.Down)
            {
                lstTemplateSuggest.Focus();
                if (lstTemplateSuggest.Items.Count > 0)
                    lstTemplateSuggest.SelectedIndex = 0;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                HideTemplatePanel();
                e.Handled = true;
            }
        }

        private void PositionAndShowTemplatePanel(int itemCount)
        {
            Point formPos = PointToClient(txtTemplateName.PointToScreen(Point.Empty));

            int dropHeight = Math.Min(itemCount * (lstTemplateSuggest.ItemHeight + 2) + 4, 200);
            lstTemplateSuggest.Size = new Size(txtTemplateName.Width, dropHeight);
            pnlTemplateSuggest.Size = lstTemplateSuggest.Size;
            pnlTemplateSuggest.Location = new Point(formPos.X, formPos.Y + txtTemplateName.Height);
            lstTemplateSuggest.Location = Point.Empty;

            pnlTemplateSuggest.Visible = true;
            lstTemplateSuggest.Visible = true;
            pnlTemplateSuggest.BringToFront();

            // Any click outside the textbox / list hides the list
            if (_templateOutsideFilter == null)
            {
                _templateOutsideFilter = new ManufacturerOutsideClickFilter(
                    hidePanel: HideTemplatePanel,
                    inside: pt =>
                        txtTemplateName.RectangleToScreen(txtTemplateName.ClientRectangle).Contains(pt) ||
                        pnlTemplateSuggest.RectangleToScreen(pnlTemplateSuggest.ClientRectangle).Contains(pt));
                Application.AddMessageFilter(_templateOutsideFilter);
            }
        }

        private void HideTemplatePanel()
        {
            if (pnlTemplateSuggest == null) return;
            pnlTemplateSuggest.Visible = false;
            lstTemplateSuggest.Visible = false;
            if (_templateOutsideFilter != null)
            {
                Application.RemoveMessageFilter(_templateOutsideFilter);
                _templateOutsideFilter = null;
            }
        }

        private void LstTemplateSuggest_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstTemplateSuggest.Items.Count) return;

            bool isHovered = e.Index == _templateHoverIndex;
            bool isSelected = (e.State & DrawItemState.Selected) != 0;

            Color backColor = isHovered ? Color.FromArgb(0, 120, 215)
                            : isSelected ? Color.FromArgb(0, 96, 180)
                            : Color.White;
            Color foreColor = (isHovered || isSelected) ? Color.White : Color.Black;

            using var backBrush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(backBrush, e.Bounds);

            string text = lstTemplateSuggest.Items[e.Index] is Dropdown d ? d.Value : "";
            TextRenderer.DrawText(e.Graphics, text, e.Font, e.Bounds, foreColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        private async void SelectTemplate(Dropdown template)
        {
            HideTemplatePanel();

            _suppressTemplateSearch = true;
            txtTemplateName.Text = template.Value;
            _suppressTemplateSearch = false;
            txtTemplateName.Focus();
            txtTemplateName.SelectionStart = txtTemplateName.Text.Length;

            // Fills every control and enables the Edit buttons
            await LoadTransformerAsync(template.Id);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            HideTemplatePanel(); // make sure the global message filter is removed
            base.OnFormClosed(e);
        }

        #endregion

        private void cmbTemplateList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            if (cmbTemplateList.Visible && cmbTemplateList.SelectedValue is int id && id != 0)
                LoadTransformerAsync(id);
        }

        private async void cmbVectorGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            await ApplyVectorConnectionsAsync();
        }

        private async Task ApplyVectorConnectionsAsync(bool applyWindingDefaults = true)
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
                if (applyWindingDefaults)
                {
                    cmbwindingPrimary_SelectedIndexChanged(this, EventArgs.Empty);
                    cmbwindingSecondary_SelectedIndexChanged(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading vector connections", ex);
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {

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

        private void cmbwindingPrimary_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            string conn  = lblPrim.Text;

            if (phase == "Single")
            {
                txtPrimaryOne.Text   = "A1";
                txtPrimaryTwo.Text   = "-";
                txtPrimaryThree.Text = "-";
                txtPrimaryFour.Text  = "A2";
                txtPrimaryTwo.Enabled   = false;
                txtPrimaryThree.Enabled = false;
            }
            else if (phase == "Three")
            {
                txtPrimaryOne.Text   = "1U";
                txtPrimaryTwo.Text   = "1V";
                txtPrimaryThree.Text = "1W";
                txtPrimaryFour.Text  = (conn == "DELTA") ? "-" : "1N";
                txtPrimaryTwo.Enabled   = true;
                txtPrimaryThree.Enabled = true;
            }
        }

        private void cmbwindingSecondary_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;

            string phase = (cmbPhase.SelectedItem as Dropdown)?.Value ?? "";
            string conn  = lblSecondary.Text;

            if (phase == "Single")
            {
                txtSecondaryOne.Text   = "a1";
                txtSecondaryTwo.Text   = "-";
                txtSecondaryThree.Text = "-";
                txtSecondaryFour.Text  = "a2";
                txtSecondaryTwo.Enabled   = false;
                txtSecondaryThree.Enabled = false;
            }
            else if (phase == "Three")
            {
                txtSecondaryOne.Text   = "2U";
                txtSecondaryTwo.Text   = "2V";
                txtSecondaryThree.Text = "2W";
                txtSecondaryFour.Text  = (conn == "DELTA") ? "-" : "2N";
                txtSecondaryTwo.Enabled   = true;
                txtSecondaryThree.Enabled = true;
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
                cmbTapProvided.SelectedIndex      = -1;
                txtVoltage.Text      = "0";
                txtVoltageto.Text    = "0";
                txtVoltageIn.Text    = "0";
                txtVoltageSteps.Text = "0";
            }

            cmbwindingPrimary_SelectedIndexChanged(sender, e);
            cmbwindingSecondary_SelectedIndexChanged(sender, e);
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
            double root  = (cmbRoot.SelectedItem as Dropdown) != null &&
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
            double root  = (cmbRoot.SelectedItem as Dropdown) != null &&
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

                double.TryParse(txtVoltage.Text,  out double volts1);
                double.TryParse(txtVoltageto.Text, out double volts2);
                double.TryParse(txtVoltageIn.Text, out double perSteps);

                double varVP1 = varRV * (1 + volts1 / 100);
                double varVP2 = varRV * (1 + volts2 / 100);

                if (perSteps != 0 && varRV != 0)
                    txtVoltageSteps.Text = Math.Round(((Math.Abs(varVP1 - varVP2) / perSteps) / varRV) * 100, 0).ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerDesign.txtVoltageIn_Leave", ex);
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

        public static void BindComboBox<T>(ComboBox comboBox, IList<T> data, string displayMember, string valueMember)
        {
            if (data != null && data.Any())
            {
                // Clear existing DataSource and Items first to avoid
                // "Items collection cannot be modified when DataSource is set"
                comboBox.DataSource = null;
                comboBox.Items.Clear();

                comboBox.DataSource = data.ToList();
                comboBox.DisplayMember = displayMember;
                comboBox.ValueMember = valueMember;

                if (comboBox.Items.Count == 1)
                    comboBox.SelectedIndex = 0;
                else if (comboBox.Items.Count > 1)
                    comboBox.SelectedIndex = 1;
            }
        }
    }
}

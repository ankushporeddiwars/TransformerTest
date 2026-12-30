using MaterialSkin;
using MaterialSkin.Controls;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Applications.DTOs;
using Transformer.Domain.Entities;
using Microsoft.VisualBasic.Logging;
using static System.Net.Mime.MediaTypeNames;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Image = System.Drawing.Image;
using static System.Windows.Forms.AxHost;
using System.Data;
using Font = System.Drawing.Font;
using System.Threading.Tasks;
using Microsoft.Reporting.WinForms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Transformer.Infrastructure.Data;
using Transformer.Utility;

namespace Transformer
{
    public partial class FrmOtherDetailsNew : MaterialForm
    {
        private readonly UserManagementService _userManagementService;
        private readonly ITOrderTATRepository _orderTATRepo;
        private readonly TrippingSettingsService _trippingSettingsService;
        private readonly TransformerService _transformerService;
        private readonly IOrderSampleDetailTATRepository _sampleDetailRepo;
        private readonly IOrderTestDetailTATRepository _testDetailRepo;
        private readonly IAllTestUploadImageTATRepository _uploadImageRepo;
        private readonly ReportDataService _reportDataService;
        private readonly ILogger _logger;
        private bool _formLoaded = false;
        private byte[]? _imageBytes = null;
        private List<AllTestUploadImageTAT>? _cachedImages = null;
        private int _imageIndex = 0;
        private bool _imageIsZero = false;
        private SubReportDataCache? _cache;
        // Set by caller before showing the form
        public int BulkMainID { get; set; }
        public string LotNo { get; set; } = string.Empty;
        private readonly IServiceScopeFactory _scopeFactory;

        public FrmOtherDetailsNew(UserManagementService userManagementService,
                                  ITOrderTATRepository orderTATRepo,
                                  TrippingSettingsService trippingSettingsService,
                                  TransformerService transformerService,
                                  IOrderSampleDetailTATRepository sampleDetailRepo,
                                  IOrderTestDetailTATRepository testDetailRepo,
                                  IAllTestUploadImageTATRepository uploadImageRepo,
                                  ReportDataService reportDataService,
                                  ILogger logger,
                                  IServiceScopeFactory scopeFactory = null)
        {
            InitializeComponent();
            SetupMaterialDesign();
            _userManagementService = userManagementService;
            _orderTATRepo = orderTATRepo;
            _trippingSettingsService = trippingSettingsService;
            _transformerService = transformerService;
            _sampleDetailRepo = sampleDetailRepo;
            _testDetailRepo = testDetailRepo;
            _uploadImageRepo = uploadImageRepo;
            _reportDataService = reportDataService;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        private void SetupMaterialDesign()
        {
            var manager = MaterialSkin.MaterialSkinManager.Instance;
            // Do NOT call AddFormToManage \u2014 registering with the singleton MaterialSkinManager causes it to
            // re-apply its theme to ALL managed forms (including TransformerTestingForm) when this dialog
            // closes, which resets ComboBox fonts on the parent form.
            // Theme and ColorScheme are already set by TransformerTestingForm on the singleton MaterialSkinManager.
            // Setting them here would broadcast a theme-changed event to all managed forms, changing their fonts.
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
                // Skip grid-header labels - their font is managed by setLVGridColumns/setHVGridColumns
                if (c is Label headerLbl && headerLbl.BorderStyle == BorderStyle.FixedSingle)
                    continue;
                // Skip controls explicitly tagged to preserve their designer font
                if (c.Tag is string tag && tag == "fixed-font")
                    continue;
                var savedSize = c.Size;
                c.Font = new Font(c.Font.FontFamily, size, c.Font.Style);
                c.Size = savedSize;
                if (c.HasChildren) SetFontRecursive(c, size);
            }
        }
        // Shows a whole number without a trailing ".00" (KVA/PrimaryVoltage/SecondaryVoltage
        // are decimal columns) while still preserving genuinely fractional values.
        private static string FormatDecimalTrimmed(decimal value) =>
            value == decimal.Truncate(value) ? ((int)value).ToString() : value.ToString("0.####");

        private async void FrmOtherDetailsNew_Load(object sender, EventArgs e)
        {
            try
            {
                _formLoaded = false;

                // VB: Me.Visible = False -- hide during load
                this.Visible = false;

                BtnDeleteOrder.Visible = false;
                txtReportNo.Enabled = false;
                BtnBackImage.Visible = false;
                BtnBackSample.Visible = false;

                // VB: LblSrno.Text = "Testing Serial Number : " & SerialNo1
                LblSrno.Text = $"Testing Serial Number : {GlobalState.SerialNo1}";

                // VB: Me.MdiParent / Width / Height -- MDI not in current architecture; skip

                // ── Section 1: Order Details ─────────────────────────────────
                // VB: DTHeader = GetDataTable("select * from header")
                // header table / lbl1-lbl4 -- not in current architecture; commented out
                // lbl1.Text = ...; lbl2.Text = ...; lbl3.Text = ...; lbl4.Text = ...;

                // Date format from TblCTPanel
                var ctPanel = await _trippingSettingsService.GetCTPanelAsync();
                if (ctPanel != null && !string.IsNullOrEmpty(ctPanel.DateFormat))
                {
                    DtpIssueDate.CustomFormat = ctPanel.DateFormat;
                    DtpIssueDateTAT.CustomFormat = ctPanel.DateFormat;
                    DtpFromDate.CustomFormat = ctPanel.DateFormat;
                    DtpToDate.CustomFormat = ctPanel.DateFormat;
                    DtpIssueDate.Format = DtpIssueDateTAT.Format =
                    DtpFromDate.Format = DtpToDate.Format = DateTimePickerFormat.Custom;
                }

                // Populate combos from UserManagementService (VB: ComboFill from emptab)
                var users = (IList<Dropdown>)await _userManagementService.GetDropdownValuesAsync();
                BindComboBox(CmbTestedBy, users, "Value", "Id");
                BindComboBox(CmbApprovedBy, users, "Value", "Id");

                // Load transformer master data (VB: DTBulkMainOrder from bulkMain)
                var bulkMain = await _transformerService.GetByIdAsync(BulkMainID);

                // Load existing torder_TAT record
                var tat = await _orderTATRepo.GetByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);

                if (tat != null)
                {
                    DtpFromDate.Value = tat.FromTestDate ?? DateTime.Now;
                    DtpToDate.Value = tat.ToTestDate ?? DateTime.Now;
                    DtpIssueDate.Value = tat.WoIdate ?? DateTime.Now;
                    DtpIssueDateTAT.Value = tat.WoIssueDate ?? DateTime.Now;

                    txtReportNo.Text = tat.WoId ?? string.Empty;
                    TxtSampleCode.Text = tat.SampleCode ?? string.Empty;
                    CmbApprovedBy.Text = tat.ApprovedBy ?? string.Empty;
                    CmbTestedBy.Text = tat.TestedBy ?? string.Empty;
                    TxtWitness1.Text = tat.WitnessBy ?? string.Empty;
                    TxtHOL.Text = tat.HeadOfLab ?? string.Empty;
                    TxtApprovedDesg.Text = tat.ApprovedByDesg ?? string.Empty;
                    TxtTestedBydesg.Text = tat.TestedByDesg ?? string.Empty;
                    txtWitnessDesg.Text = tat.WitnessByDesg ?? string.Empty;
                    TxtHOLdesg.Text = tat.HeadOfLabDesg ?? string.Empty;
                    TxtWitN1.Text = tat.WitnessName1 ?? string.Empty;
                    TxtWitD1.Text = tat.WitnessDesg1 ?? string.Empty;
                    TxtWitN2.Text = tat.WitnessName2 ?? string.Empty;
                    TxtWitD2.Text = tat.WitnessDesg2 ?? string.Empty;
                    TxtWitN3.Text = tat.WitnessName3 ?? string.Empty;
                    TxtWitD3.Text = tat.WitnessDesg3 ?? string.Empty;
                    TxtWitN4.Text = tat.WitnessName4 ?? string.Empty;
                    TxtWitD4.Text = tat.WitnessDesg4 ?? string.Empty;
                    TxtCustomerAddr.Text = tat.CustAddr ?? string.Empty;
                    TxtNote1.Text = tat.Note1 ?? string.Empty;
                    TxtNote2.Text = tat.Note2 ?? string.Empty;
                    TxtNote3.Text = tat.Note3 ?? string.Empty;
                    TxtNote4.Text = tat.Note4 ?? string.Empty;
                    TxtNote5.Text = tat.Note5 ?? string.Empty;
                }
                else
                {
                    // VB: DTStartEndDate from bulkmaindet -- LotTransformer equivalent
                    // DtpFromDate / DtpToDate from testdate/enddate -- not directly available; default to Now
                    DtpFromDate.Value = DateTime.Now;
                    DtpToDate.Value = DateTime.Now;
                    DtpIssueDate.Value = bulkMain != null ? bulkMain.TestDate.ToDateTime(TimeOnly.MinValue) : DateTime.Now;
                    DtpIssueDateTAT.Value = DateTime.Now;

                    // Defaults from transformer master — ReviewedBy/TestedBy are user Ids
                    // into the same "users" list CmbApprovedBy/CmbTestedBy are bound to
                    // (see BindComboBox calls above), so they need SelectedValue, not Text.
                    CmbApprovedBy.SelectedValue = bulkMain?.ReviewedBy ?? 0;
                    CmbTestedBy.SelectedValue = bulkMain?.TestedBy ?? 0;
                    TxtWitness1.Text = bulkMain?.Witness1 ?? string.Empty;
                    TxtHOL.Text = string.Empty;
                    TxtApprovedDesg.Text = "Quality Manager";
                    TxtTestedBydesg.Text = "Testing Assistant";
                    txtWitnessDesg.Text = "Technical Manager";
                    TxtHOLdesg.Text = "Head of Laboratory";
                    TxtWitN1.Text = TxtWitD1.Text = string.Empty;
                    TxtWitN2.Text = TxtWitD2.Text = string.Empty;
                    TxtWitN3.Text = TxtWitD3.Text = string.Empty;
                    TxtWitN4.Text = TxtWitD4.Text = string.Empty;
                    TxtCustomerAddr.Text = string.Empty;
                    TxtSampleCode.Text = string.Empty;

                    string note5Default = $" *These information are provided by the customer. {UtilityClass.GetConfig("LabName")} is not responsible for validity of these information.";

                    // Location-based notes from CTPanel
                    if (ctPanel != null)
                    {
                        string loc = ctPanel.Location ?? string.Empty;
                        string exactLoc = loc.Contains(",") ? loc.Split(',')[1].Trim() : loc.Trim();
                        string locUpper = loc.ToUpper();

                        if (locUpper.Contains("INDORE"))
                        {
                            TxtNote1.Text = $"1) Testing Laboratory {loc.Trim()} is responsible for all information provided in the test report, except for information supplied by the customer, and this report relates only to the specific sample(s) received in satisfactory condition at the Testing Laboratory, MPPKVVCL, {loc.Trim()}.";
                            TxtNote2.Text = $"2) This report cannot be reproduce in part under any circumstances, publication of this report requires prior permission from testing laboratory {loc.Trim()}.";
                            TxtNote3.Text = $"3) Only the test asked for by the customer have been carried out.";
                            TxtNote4.Text = $"4) In case of dispute, {exactLoc} will be the exclusive jurisdiction & shall be construed as where the cause has arised.";
                            TxtNote5.Text = $"5) Location of test performance:- Lab Testing Laboratory MPPKVVCL, {exactLoc} ";
                        }
                        else if (locUpper.Contains("JABALPUR"))
                        {
                            TxtNote1.Text = $"1) This report relates only to particular sample(s) received for testing in good condition at NTL MPMKVVCL {loc.Trim()}.";
                            TxtNote2.Text = "2) The test results reported in this report are valid at the time of & the tested condition of measurement.";
                            TxtNote3.Text = $"3) This report cannot be reproduce in part under any circumstances, publication of this report requires prior permission from NTL MPMKVVCL {loc.Trim()}.";
                            TxtNote4.Text = $"4) Only the test asked for by the customer have been carried out.\n5) In case of dispute, {exactLoc} will be the exclusive jurisdiction & shall be construed as where the cause has arised.";
                            TxtNote5.Text = note5Default;
                        }
                        else if (locUpper.Contains("GWALIOR"))
                        {
                            TxtNote1.Text = $"1) This report relates only to particular sample(s) received for testing in good condition at GTL MPMKVVCL {loc.Trim()}.";
                            TxtNote2.Text = $"2) This report cannot be reproduce in part under any circumstances, publication of this report requires prior permission from GTL MPMKVVCL {loc.Trim()}.";
                            TxtNote3.Text = "3) Only the test asked for by the customer have been carried out. Laboratory is responsible for the reported results only, rest information received from the customer.";
                            TxtNote4.Text = $"4) In case of dispute, {exactLoc} will be the exclusive jurisdiction & shall be construed as where the cause has arised.";
                            TxtNote5.Text = $"5) The laboratory is responsible for all the information provided in the test report, except information provided by the customer.\r\n6) Any discrepancy(if observed) may kindly be intimated (to this lab) within 15 days from issue of the report.";
                        }
                        else // Bhopal
                        {
                            TxtNote1.Text = $"1) This report relates only to particular sample(s) received for testing in good condition at NTL MPMKVVCL {loc.Trim()}.";
                            TxtNote2.Text = $"2) This report cannot be reproduce in part under any circumstances, publication of this report requires prior permission from NTL MPMKVVCL {loc.Trim()}.";
                            TxtNote3.Text = "3) Only the test asked for by the customer have been carried out. Laboratory is responsible for the reported results only, rest information received from the customer.";
                            TxtNote4.Text = $"4) In case of dispute, {exactLoc} will be the exclusive jurisdiction & shall be construed as where the cause has arised.";
                            TxtNote5.Text = note5Default;
                        }

                        // Report No is no longer generated on load — it's generated (and
                        // saved) once, at Freeze time, so it reflects the freeze date
                        // rather than whatever date the form happened to be opened on.
                        txtReportNo.Text = string.Empty;
                    }
                    else
                    {
                        txtReportNo.Text = string.Empty;
                        TxtNote1.Text = "1) This report relates only to particular sample(s) received for testing in good condition at MPPKVVCL, Jabalpur.";
                        TxtNote2.Text = "2) This report cannot be reproduce in part under any circumstances, publication of this report requires prior permission from MPPKVVCL, Jabalpur.";
                        TxtNote3.Text = "3) Only the test asked for by the customer have been carried out.";
                        TxtNote4.Text = "4) In case of dispute, Jabalpur will be the exclusive jurisdiction & shall be construed as where the cause has arised.";
                        TxtNote5.Text = note5Default;
                    }
                }

                // ── Section 2: Sample Details grid ───────────────────────────
                // VB: DgvSampleDetail / DgvTestDetail column readonly settings
                DgvSampleDetail.Columns[0].ReadOnly = true;
                DgvSampleDetail.Columns[1].ReadOnly = false;
                DgvSampleDetail.Columns[2].ReadOnly = false;
                DgvTestDetail.Columns[0].ReadOnly = true;
                DgvTestDetail.Columns[1].ReadOnly = false;
                DgvTestDetail.Columns[2].ReadOnly = false;
                DgvTestDetail.Columns[3].ReadOnly = false;

                // Fallback chain: exact Transformer+Lot+Srno match -> any prior save for this
                // Transformer (any Lot/Srno) -> hardcoded defaults (first time for this transformer).
                var sampleRowsExisting = await _sampleDetailRepo.GetByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                if (!sampleRowsExisting.Any())
                    sampleRowsExisting = await _sampleDetailRepo.GetByMainIdAsync(BulkMainID);

                if (sampleRowsExisting.Any())
                    PopulateSampleGridFromData(sampleRowsExisting);
                else
                    PopulateDefaultSampleGrid(bulkMain, ctPanel?.Location);

                var testRowsExisting = await _testDetailRepo.GetByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                if (!testRowsExisting.Any())
                    testRowsExisting = await _testDetailRepo.GetByMainIdAsync(BulkMainID);

                if (testRowsExisting.Any())
                    PopulateTestGridFromData(testRowsExisting);
                else
                    PopulateDefaultTestGrid();

                if (tat != null)
                {
                    txtRemark.Text = tat.SampleRemark ?? string.Empty;
                    txtRemark2.Text = tat.SampleRemark2 ?? string.Empty;
                }

                // ── Section 3: Image Upload ───────────────────────────────────
                // VB: AllTest_UploadImage_TAT -- not in current architecture; commented out
                // DtTemp = GetDataTable("Select UploadedImage,FileName from AllTest_UploadImage_TAT...");
                // if (DtTemp.Rows.Count > 0) { ImageLoad(); ... PtxImage.Image = Image.FromStream(...); }
                DgvImageUploaded.ReadOnly = true;
                BtnDeleteImage.Visible = true;
                BtnDeleteImage.Enabled = true;

                // ── ULR No. ───────────────────────────────────────────────────
                await LoadULRNoAsync(ctPanel?.ULRNo);

                _formLoaded = true;
                this.Visible = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: FrmOtherDetailsNew_Load failed", ex);
                MessageBox.Show(ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Visible = true;
            }
        }

        // ULR format: CT Panel prefix + 9-digit running number + "F" (NABL accredited)
        private static string BuildULRNo(string prefix, int number)
            => prefix + number.ToString().PadLeft(9, '0') + "F";

        /// <summary>
        /// Keeps this year's ULR counter in step with a ULR that was frozen/edited, so the
        /// next proposed number doesn't collide. If the ULR follows the prefix + 9 digits + "F"
        /// format the counter is raised to its running number (never lowered); otherwise it is
        /// incremented by 1 when <paramref name="incrementIfUnparsed"/> is true.
        /// Caller must call SaveChangesAsync.
        /// </summary>
        private static async Task SyncULRCounterAsync(AppDbContext context, string ulrNo, string ulrPrefix, bool incrementIfUnparsed)
        {
            int year = DateTime.Now.Year;
            var ulrAutoRow = await context.GenerateULRnoAutos.FirstOrDefaultAsync(r => r.Year == year);
            if (ulrAutoRow == null)
            {
                ulrAutoRow = new GenerateULRnoAuto { StartULRNo = "1", CurrentULRNo = 0, Year = year };
                context.GenerateULRnoAutos.Add(ulrAutoRow);
            }

            string runPart = !string.IsNullOrEmpty(ulrPrefix) &&
                             ulrNo.Length == ulrPrefix.Length + 10 &&
                             ulrNo.StartsWith(ulrPrefix, StringComparison.OrdinalIgnoreCase) &&
                             ulrNo.EndsWith("F", StringComparison.OrdinalIgnoreCase)
                ? ulrNo.Substring(ulrPrefix.Length, 9)
                : string.Empty;

            if (int.TryParse(runPart, out int usedNo))
                ulrAutoRow.CurrentULRNo = Math.Max(ulrAutoRow.CurrentULRNo, usedNo);
            else if (incrementIfUnparsed)
                ulrAutoRow.CurrentULRNo++;
        }

        /// <summary>
        /// Shows the saved ULR No. (editable) if this serial already has one; otherwise
        /// proposes the next number (last counter for this year + 1), which the user may edit
        /// before Freeze.
        /// </summary>
        private async Task LoadULRNoAsync(string? prefix)
        {
            using var scope = _scopeFactory!.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            string? savedULR = await context.GenerateULRnos.AsNoTracking()
                .Where(u => u.Mainid == BulkMainID && u.Srno == GlobalState.SerialNo1)
                .Select(u => u.ULRno)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrWhiteSpace(savedULR))
            {
                TxtULRNo.Text = savedULR;   // stays editable; changes are saved via Save button
                return;
            }

            if (string.IsNullOrWhiteSpace(prefix))
            {
                TxtULRNo.Text = string.Empty;
                return;
            }

            int year = DateTime.Now.Year;
            int lastULR = await context.GenerateULRnoAutos.AsNoTracking()
                .Where(r => r.Year == year)
                .Select(r => (int?)r.CurrentULRNo)
                .FirstOrDefaultAsync() ?? 0;

            TxtULRNo.Text = BuildULRNo(prefix.Trim(), lastULR + 1);
        }

        private void PopulateDefaultSampleGrid(TransformerTest? bulkMain, string? location)
        {
            string locUpper = (location ?? string.Empty).ToUpper();
            DgvSampleDetail.Rows.Clear();
            DgvSampleDetail.RowCount = 16;

            for (int i = 0; i < DgvSampleDetail.Rows.Count; i++)
            {
                DgvSampleDetail.Rows[i].Cells[0].Value = i + 1;
                DgvSampleDetail.Rows[i].Cells[2].Value = string.Empty;
            }

            DgvSampleDetail.Rows[0].Cells[1].Value = "Name Of Manufacture*";
            DgvSampleDetail.Rows[0].Cells[2].Value = bulkMain?.Make ?? string.Empty;
            DgvSampleDetail.Rows[1].Cells[1].Value = "Particular of Sample Tested";
            DgvSampleDetail.Rows[1].Cells[2].Value = "Distribution Transformer";
            DgvSampleDetail.Rows[2].Cells[1].Value = "Condition of Sample";
            DgvSampleDetail.Rows[2].Cells[2].Value = "Good";
            DgvSampleDetail.Rows[3].Cells[1].Value = "Description of Sample*";
            DgvSampleDetail.Rows[3].Cells[2].Value = bulkMain != null
                ? $"{FormatDecimalTrimmed(bulkMain.KVA)} KVA,{FormatDecimalTrimmed(bulkMain.PrimaryVoltage / 1000)}/{bulkMain.SecondaryVoltage / 1000} KV"
                : string.Empty;
            DgvSampleDetail.Rows[4].Cells[1].Value = "ENERGY Efficiency Level*";
            DgvSampleDetail.Rows[4].Cells[2].Value = bulkMain?.StarRating switch
            {
                "1 Star" => "I",
                "2 Star" => "II",
                "3 Star" => "III",
                "4 Star" => "IV",
                "5 Star" => "V",
                "None" => "None",
                _ => string.Empty
            };
            DgvSampleDetail.Rows[5].Cells[1].Value = "Winding Material*";
            DgvSampleDetail.Rows[5].Cells[2].Value = bulkMain.WindingMaterial == 109 ? "Copper": "Aluminium";
            DgvSampleDetail.Rows[6].Cells[1].Value = "Rated Basic Insulation Level in kV";
            DgvSampleDetail.Rows[7].Cells[1].Value = "Weight of Oil";
            DgvSampleDetail.Rows[8].Cells[1].Value = "Weight of Core & Winding";
            DgvSampleDetail.Rows[9].Cells[1].Value = "Total Weight in Kg";
            DgvSampleDetail.Rows[10].Cells[1].Value = "Year of Manufacturing";
            DgvSampleDetail.Rows[11].Cells[1].Value = "Number of Sample Tested";
            DgvSampleDetail.Rows[11].Cells[2].Value = "1";
            DgvSampleDetail.Rows[12].Cells[1].Value = "Sample Code No.";
            DgvSampleDetail.Rows[13].Cells[1].Value = "Lab Code No.";
            if (locUpper.Contains("INDORE"))
            {
                DgvSampleDetail.Rows[14].Cells[1].Value = "PO NO";
                DgvSampleDetail.Rows[15].Cells[1].Value = "QCC letter  No.";
                DgvSampleDetail.Rows[13].Cells[2].Value = "T-6159";
            }
            else
            {
                DgvSampleDetail.Rows[14].Cells[1].Value = "Sampling Plan/ Customer Requirement/ Deviation of Any";
                DgvSampleDetail.Rows[15].Cells[1].Value = "Attachment Report if Any";
            }
        }

        private void PopulateSampleGridFromData(List<OrderSampleDetailTAT> rows)
        {
            DgvSampleDetail.Rows.Clear();
            DgvSampleDetail.RowCount = rows.Count;
            for (int i = 0; i < rows.Count; i++)
            {
                DgvSampleDetail.Rows[i].Cells[0].Value = rows[i].SampleSrno ?? i + 1;
                DgvSampleDetail.Rows[i].Cells[1].Value = rows[i].SampleDetails ?? string.Empty;
                DgvSampleDetail.Rows[i].Cells[2].Value = rows[i].SampleSpec ?? string.Empty;
            }
        }

        private void PopulateTestGridFromData(List<OrderTestDetailTAT> rows)
        {
            DgvTestDetail.Rows.Clear();
            DgvTestDetail.RowCount = rows.Count;
            for (int i = 0; i < rows.Count; i++)
            {
                DgvTestDetail.Rows[i].Cells[0].Value = rows[i].TestSrno ?? i + 1;
                DgvTestDetail.Rows[i].Cells[1].Value = rows[i].TestDetails ?? string.Empty;
                DgvTestDetail.Rows[i].Cells[2].Value = rows[i].TestSpec ?? string.Empty;
                DgvTestDetail.Rows[i].Cells[3].Value = rows[i].Showdata ?? true;
            }
        }

        private void PopulateDefaultTestGrid()
        {
            DgvTestDetail.Rows.Clear();
            DgvTestDetail.RowCount = 11;

            string[] clNos = {
                "As per Cl. No. 21.2 a of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.2 e of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.2 b of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.2 b of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.2 d of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.2 c of IS 1180 (PART-1):2014",
                "As per Cl. No. 6.8 of IS 1180 (PART-1):2014",
                "As per Cl. No. 6.8 of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.2 f of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.2 g of IS 1180 (PART-1):2014",
                "As per Cl. No. 21.3 b of IS 1180 (PART-1):2014"
            };
            string[] particulars = {
                "Measurement of Winding Resistance",
                "Measurement of Insulation Resistance",
                "Measurement of Voltage Ratio",
                "Checking of Vector Relationship",
                "Measurement of No Load Loss & No Load Current",
                "Measurement Of Load Loss And Impedance Voltage",
                "Total Loss At 50 % Load",
                "Total Loss At 100 % Load",
                "Induced Overvoltage Withstand Test",
                "Seperate Source Voltage Withstand Test",
                "Temperature Rise Test"
            };

            for (int i = 0; i < DgvTestDetail.Rows.Count; i++)
            {
                DgvTestDetail.Rows[i].Cells[0].Value = i + 1;
                DgvTestDetail.Rows[i].Cells[1].Value = clNos[i];
                DgvTestDetail.Rows[i].Cells[2].Value = particulars[i];
                // VB: show=True for all except last 2
                DgvTestDetail.Rows[i].Cells[3].Value = i <= DgvTestDetail.Rows.Count - 3;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SetInputBackColorRecursive(this);
            ApplyMaterialButtonStyle();

            // Nudge the popup up slightly from its default position so it doesn't sit as
            // low on screen relative to the owner window.
            Top = Math.Max(0, Top - 12);
        }

        private void ApplyMaterialButtonStyle()
        {
            // Green for Save/Print/Back/New/Next
            var green = Color.FromArgb(67, 160, 71);
            // Red for Delete/Close
            var red = Color.FromArgb(244, 67, 54);
            // Blue for Freeze/Send
            var blue = Color.FromArgb(33, 150, 243);

            var btnColors = new (MaterialSkin.Controls.MaterialButton btn, Color color)[]
            {
                (BtnSaveOrder,   green), (BtnSaveSample,  green), (BtnSaveImage,  green),
                (BtnPrint,       green), (BtnBackSample,  green), (BtnBackImage,  green),
                (BtnNewImage,    green), (BtnNextImage,   green),
                (BtnAddSDetail,  green), (BtnAddTestDetail, green),
                (BtnCloseOrder,  red),   (BtnCloseSample, red),   (BtnCloseImage, red),
                (BtnDeleteOrder, red),   (BtnDeleteSample,red),   (BtnDeleteImage,red),
                (BtnDelSDetail,  red),   (BtnDelTestDetail, red),
                (BtnFreeze,      blue),  (BtnSendToAPI,   blue),
            };

            foreach (var (btn, color) in btnColors)
            {
                btn.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
                btn.HighEmphasis = true;
                btn.UseAccentColor = false;
                btn.NoAccentTextColor = color;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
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

        private static void BindComboBox<T>(ComboBox cmb, IList<T> data, string display, string value)
        {
            if (data == null || !data.Any()) return;
            cmb.DataSource = data.ToList();
            cmb.DisplayMember = display;
            cmb.ValueMember = value;
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
        }

        // ── Tab 1 — Save ─────────────────────────────────────────────────────
        private async void BtnSaveOrder_Click(object sender, EventArgs e)
        {
            try
            {
                // ── ULR No. validation (before anything is saved) ─────────────────
                using var ulrScope = _scopeFactory!.CreateScope();
                var ulrContext = ulrScope.ServiceProvider.GetRequiredService<AppDbContext>();

                string ulrNo = TxtULRNo.Text.Trim();
                var savedULRRow = await ulrContext.GenerateULRnos
                    .FirstOrDefaultAsync(u => u.Mainid == BulkMainID && u.Srno == GlobalState.SerialNo1);

                if (savedULRRow != null && string.IsNullOrEmpty(ulrNo))
                {
                    MessageBox.Show("ULR No. cannot be empty.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    TxtULRNo.Focus();
                    return;
                }

                if (!string.IsNullOrEmpty(ulrNo) &&
                    await ulrContext.GenerateULRnos.AnyAsync(u => u.ULRno == ulrNo &&
                        !(u.Mainid == BulkMainID && u.Srno == GlobalState.SerialNo1)))
                {
                    MessageBox.Show($"ULR No. {ulrNo} is already used for another transformer. Please enter a different ULR No.",
                        "Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    TxtULRNo.Focus();
                    return;
                }

                LblStatus.BackColor = Color.YellowGreen;
                LblStatus.Text = "Data Saving...";
                LblStatus.Visible = true;
                LblStatus.BringToFront();
                Thread.Sleep(1000);
                System.Windows.Forms.Application.DoEvents();

                // Delete existing record then insert (mirrors VB delete+insert pattern)
                await _orderTATRepo.DeleteByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);

                var record = new TOrderTAT
                {
                    MainID = BulkMainID,
                    Srno = GlobalState.SerialNo1,
                    Lot = LotNo,
                    WoId = txtReportNo.Text.Trim(),
                    SampleCode = TxtSampleCode.Text.Trim(),
                    SampleRemark = txtRemark.Text.Trim(),
                    SampleRemark2 = txtRemark2.Text.Trim(),
                    FromTestDate = DtpFromDate.Value,
                    ToTestDate = DtpToDate.Value,
                    WoIdate = DtpIssueDate.Value,
                    WoIssueDate = DtpIssueDateTAT.Value,
                    ApprovedBy = CmbApprovedBy.Text.Trim(),
                    ApprovedByDesg = TxtApprovedDesg.Text.Trim(),
                    TestedBy = CmbTestedBy.Text.Trim(),
                    TestedByDesg = TxtTestedBydesg.Text.Trim(),
                    WitnessBy = TxtWitness1.Text.Trim(),
                    WitnessByDesg = txtWitnessDesg.Text.Trim(),
                    HeadOfLab = TxtHOL.Text.Trim(),
                    HeadOfLabDesg = TxtHOLdesg.Text.Trim(),
                    WitnessName1 = TxtWitN1.Text.Trim(),
                    WitnessDesg1 = TxtWitD1.Text.Trim(),
                    WitnessName2 = TxtWitN2.Text.Trim(),
                    WitnessDesg2 = TxtWitD2.Text.Trim(),
                    WitnessName3 = TxtWitN3.Text.Trim(),
                    WitnessDesg3 = TxtWitD3.Text.Trim(),
                    WitnessName4 = TxtWitN4.Text.Trim(),
                    WitnessDesg4 = TxtWitD4.Text.Trim(),
                    CustAddr = TxtCustomerAddr.Text.Trim(),
                    Note1 = TxtNote1.Text.Trim(),
                    Note2 = TxtNote2.Text.Trim(),
                    Note3 = TxtNote3.Text.Trim(),
                    Note4 = TxtNote4.Text.Trim(),
                    Note5 = TxtNote5.Text.Trim()
                };

                await _orderTATRepo.AddAsync(record);

                // ── Update the ULR No. if it was already frozen and the user changed it ──
                // (Before Freeze there is no ULR row yet; Freeze creates it from the textbox.)
                if (savedULRRow != null && !string.Equals(savedULRRow.ULRno, ulrNo, StringComparison.Ordinal))
                {
                    var ctPanel = await _trippingSettingsService.GetCTPanelAsync();
                    savedULRRow.ULRno = ulrNo;
                    await SyncULRCounterAsync(ulrContext, ulrNo, (ctPanel?.ULRNo ?? string.Empty).Trim(), incrementIfUnparsed: false);
                    await ulrContext.SaveChangesAsync();
                }

                LblStatus.Text = "Data Saved Successfully.";
                System.Windows.Forms.Application.DoEvents();
                await Task.Delay(1500);
                LblStatus.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnSaveOrder_Click failed", ex);
                LblStatus.BackColor = Color.Red;
                LblStatus.Text = "Data Not Saved.";
                LblStatus.Visible = true;
                System.Windows.Forms.Application.DoEvents();
                await Task.Delay(1000);
                LblStatus.Visible = false;
                LblStatus.BackColor = Color.YellowGreen;
            }
        }

        private void BtnCloseOrder_Click(object sender, EventArgs e) => Close();

        private async void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                // Update CTPanel print settings
                var ctPanel = await _trippingSettingsService.GetCTPanelAsync();
                if (ctPanel != null)
                {
                    ctPanel.ChkShowResult = 1;
                    ctPanel.PageNoStart = "1";
                    ctPanel.PageNoTotal = "0";
                    ctPanel.PrintType = "With Image";
                    await _trippingSettingsService.UpdateCTPanelAsync(ctPanel);
                }

                string reportPath = Path.Combine(System.Windows.Forms.Application.StartupPath, "Reports", "SingleReportNew.rdl");

                if (!File.Exists(reportPath))
                {
                    MessageBox.Show($"Report not found: {reportPath}", "Report Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var ciTask = _reportDataService.GetCustomerInfoAsync(BulkMainID, GlobalState.SerialNo1);
                var rhTask = _reportDataService.GetReportHeadersAsync();
                var wrTask = _reportDataService.GetWindingResistanceReportAsync(BulkMainID, GlobalState.SerialNo1);
                var phaseTask = _reportDataService.GetWindingResistancePhaseAsync(BulkMainID);
                var panelTask = _reportDataService.GetWindingResistancePanelAsync();
                var vrTask = _reportDataService.GetVoltageRatioReportAsync(BulkMainID, GlobalState.SerialNo1);
                var insTask = _reportDataService.GetInsulationReportAsync(BulkMainID, GlobalState.SerialNo1);
                var nllTask = _reportDataService.GetNoLoadLossReportAsync(BulkMainID, GlobalState.SerialNo1);
                var nllListTask = _reportDataService.GetNoLoadLossReportListAsync(BulkMainID, GlobalState.SerialNo1);
                var llTask = _reportDataService.GetLoadLossReportAsync(BulkMainID, GlobalState.SerialNo1);
                var llTTask = _reportDataService.GetLoadLossTransformerAsync(BulkMainID);
                var tlrTask = _reportDataService.GetTotalLossRemarkAsync(BulkMainID, GlobalState.SerialNo1);
                var tlrDs2Task = _reportDataService.GetTotalLossDataSet2Async(BulkMainID);
                var ceTask = _reportDataService.GetCalEffLoadLossAsync(BulkMainID, GlobalState.SerialNo1);
                var cerTask = _reportDataService.GetCalEffRegulationAsync(BulkMainID, GlobalState.SerialNo1);
                var hvTask = _reportDataService.GetHighVoltageReportAsync(BulkMainID, GlobalState.SerialNo1);
                var hvRTask = _reportDataService.GetHVTestResultAsync(BulkMainID, GlobalState.SerialNo1);
                var iovTask = _reportDataService.GetInducedOverVoltageReportAsync(BulkMainID, GlobalState.SerialNo1);
                var rptVec2Task = _reportDataService.GetRptVecDataSet2Async(BulkMainID);
                var tatDs1Task = _reportDataService.GetTATReportDataSet1Async(BulkMainID);
                var tatDs2Task = _reportDataService.GetTATReportDataSet2Async(BulkMainID, GlobalState.SerialNo1);
                var tatDs3Task = _reportDataService.GetTATReportDataSet3Async();
                var tatDs4 = _reportDataService.GetCTPanelPrintAsync();
                var tatDs5 = _reportDataService.GetTOrderTATReportAsync(BulkMainID, GlobalState.SerialNo1);
                var tatDs6 = _reportDataService.GetFreezeDataReportAsync(BulkMainID, GlobalState.SerialNo1);
                var tatDs7 = _reportDataService.GetGenerateULRnoAsync(BulkMainID, GlobalState.SerialNo1);
                var orderSet1 = _reportDataService.GetTOrderTATFullAsync(BulkMainID, GlobalState.SerialNo1);
                var sampleDetailTask = _reportDataService.GetOrderSampleDetailTATAsync(BulkMainID, GlobalState.SerialNo1);
                var testDetailTask = _reportDataService.GetOrderTestDetailTATAsync(BulkMainID, GlobalState.SerialNo1);
                var sampleRemarkTask = _reportDataService.GetSampleRemarkAsync(BulkMainID, GlobalState.SerialNo1);
                var diagramImagesTask = _reportDataService.GetAllTestDiagramImagesAsync(BulkMainID, GlobalState.SerialNo1);
                //var trt3Ds1Task  = _reportDataService.GetTrt3DataSet1Async(BulkMainID, GlobalState.LotId, GlobalState.SerialNo1);
                //var trt3Ds5Task  = _reportDataService.GetTrt3DataSet5Async(BulkMainID, GlobalState.SerialNo1);
                //var trt3CpTask   = _reportDataService.GetTrt3ControlPanelAsync();
                //var trt3Ds8Task  = _reportDataService.GetTrt3DataSet8Async(BulkMainID);

                await Task.WhenAll(ciTask, rhTask, wrTask, phaseTask, panelTask, vrTask, insTask,
                                   nllTask, nllListTask, llTask, llTTask, tlrTask, tlrDs2Task, ceTask, cerTask,
                                   hvTask, hvRTask, iovTask, rptVec2Task, tatDs1Task, tatDs2Task,
                                   tatDs3Task, tatDs4, tatDs5, tatDs6, tatDs7, orderSet1,
                                   sampleDetailTask, testDetailTask, sampleRemarkTask, diagramImagesTask);
                //trt3Ds1Task, trt3Ds5Task, trt3CpTask, trt3Ds8Task);

                _cache = await LoadSubReportDataAsync(BulkMainID, GlobalState.SerialNo1);
                _cache.CustomerInfoDto = ciTask.Result.ToList();

                var reportHeaders = rhTask.Result.ToList();
                foreach (var rh in reportHeaders)
                {
                    rh.Logo1Path = ResolveLogoUri(rh.Logo1Data, rh.Logo1Path);
                    rh.Logo2Path = ResolveLogoUri(rh.Logo2Data, rh.Logo2Path);
                }
                _cache.ReportHeaders = reportHeaders;

                _cache.VoltageRatioDto = vrTask.Result.ToList();
                _cache.InsulationDto = insTask.Result.ToList();
                _cache.NoLoadLossDto = nllTask.Result.ToList();
                _cache.NoLoadLossListDto = nllListTask.Result.ToList();
                _cache.LoadLossDto = llTask.Result.ToList();
                _cache.LoadLossTransformer = llTTask.Result != null ? new[] { llTTask.Result }.ToList() : new();
                _cache.TotalLossRemark = tlrTask.Result.ToList();
                _cache.TotalLossDataSet2 = tlrDs2Task.Result != null ? new[] { tlrDs2Task.Result }.ToList() : new();
                _cache.CalEffLoadLoss = ceTask.Result.ToList();
                _cache.CalEffRegulation = cerTask.Result.ToList();
                _cache.HighVoltageDto = hvTask.Result.ToList();
                _cache.HVTestResult = hvRTask.Result.ToList();
                _cache.InducedOverVoltageDto = iovTask.Result.ToList();
                _cache.WindingResistanceDto = wrTask.Result.ToList();
                _cache.RptVecDataSet2 = rptVec2Task.Result != null ? new[] { rptVec2Task.Result }.ToList() : new();
                _cache.PanelDto = panelTask.Result != null ? new[] { panelTask.Result }.ToList() : new();
                _cache.PhaseDto = phaseTask.Result != null ? new[] { phaseTask.Result }.ToList() : new();
                _cache.TATDataSet1 = tatDs1Task.Result.ToList();
                _cache.TATDataSet2 = tatDs2Task.Result.ToList();
                _cache.TATDataSet3 = tatDs3Task.Result.ToList();
                _cache.TATDataSet4 = tatDs4.Result != null ? new[] { tatDs4.Result }.ToList() : new();
                _cache.TATDataSet5 = tatDs5.Result.ToList();
                _cache.TATDataSet6 = tatDs6.Result.ToList();
                _cache.TATDataSet7 = tatDs7.Result.ToList();
                _cache.Order = orderSet1.Result.ToList();
                _cache.OrderSampleDetail = sampleDetailTask.Result.ToList();
                _cache.OrderTestDetail = testDetailTask.Result.ToList();
                _cache.SampleRemark = sampleRemarkTask.Result.ToList();
                _cache.DiagramImages = diagramImagesTask.Result.ToList();
                //_cache.Trt3DataSet1          = trt3Ds1Task.Result.ToList();
                //_cache.Trt3DataSet5          = trt3Ds5Task.Result.ToList();
                //_cache.Trt3ControlPanel      = trt3CpTask.Result != null ? new[] { trt3CpTask.Result }.ToList() : new();
                //_cache.Trt3DataSet8          = trt3Ds8Task.Result.ToList();

                var dataSources = new List<ReportDataSource>
                {
                    new ReportDataSource("DataSet1", _cache.TATDataSet1),
                    new ReportDataSource("DataSet2", _cache.TATDataSet2),
                    new ReportDataSource("DataSet3", _cache.TATDataSet3),
                    new ReportDataSource("DataSet4", _cache.TATDataSet4),
                    new ReportDataSource("DataSet5", _cache.TATDataSet5),
                    new ReportDataSource("DataSet6", _cache.TATDataSet6),
                    new ReportDataSource("DataSet7", _cache.TATDataSet7)
                };

                var parameters = new List<ReportParameter>
                {
                    new("mainid", BulkMainID.ToString()),
                    new("srno",   GlobalState.SerialNo1)
                };

                var preview = new ReportPreviewForm(reportPath, dataSources, parameters);
                preview.LocalReport.SubreportProcessing += OnSubreportProcessing;
                preview.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnPrint_Click failed", ex);
                MessageBox.Show(ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task<SubReportDataCache> LoadSubReportDataAsync(int mainId, string srNo)
        {
            using var scope = _scopeFactory.CreateScope();
            var testManager = scope.ServiceProvider.GetRequiredService<TestManager>();

            var testData = await testManager.LoadTestsByCompositeKeyAsync(mainId, 0, srNo);

            return new SubReportDataCache
            {
                WindingResistance = testData.WindingResistanceTests?.ToList() ?? new(),
                VoltageRatio = testData.VoltageRatioTests?.ToList() ?? new(),
                Insulation = testData.InsulationTests?.ToList() ?? new(),
                NoLoadLoss = testData.NoLoadLossTests?.ToList() ?? new(),
                LoadLoss = testData.LoadLossTests?.ToList() ?? new(),
                InducedOverVoltage = testData.InducedOverVoltageTests?.ToList() ?? new(),
                HighVoltage = testData.HighVoltageTests?.ToList() ?? new(),
            };
        }

        private async void BtnFreeze_Click(object sender, EventArgs e)
        {
            try
            {
                // ── Guard 1: order details must be saved first ────────────────────
                var tat = await _orderTATRepo.GetByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                if (tat == null)
                {
                    MessageBox.Show("Please save order details first.");
                    return;
                }

                using var scope = _scopeFactory!.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // ── Guard 2: already frozen ───────────────────────────────────────
                bool alreadyFrozen = await context.FreezeData
                    .AnyAsync(f => f.MainId == BulkMainID && f.SrNo == GlobalState.SerialNo1);
                if (alreadyFrozen)
                {
                    MessageBox.Show("You are already freezed data & generated Report No..");
                    return;
                }

                var ctPanel = await _trippingSettingsService.GetCTPanelAsync();
                string ulrPrefix = (ctPanel?.ULRNo ?? string.Empty).Trim();

                // ── Guard 3: validate ULR No. from the textbox (before anything is frozen) ──
                bool ulrExists = await context.GenerateULRnos
                    .AnyAsync(u => u.Mainid == BulkMainID && u.Srno == GlobalState.SerialNo1);
                string ulrNo = TxtULRNo.Text.Trim();

                if (!ulrExists)
                {
                    if (string.IsNullOrEmpty(ulrNo) && !string.IsNullOrEmpty(ulrPrefix))
                    {
                        MessageBox.Show("Please enter ULR No.", "Freeze", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        TxtULRNo.Focus();
                        return;
                    }

                    if (!string.IsNullOrEmpty(ulrNo) &&
                        await context.GenerateULRnos.AnyAsync(u => u.ULRno == ulrNo))
                    {
                        MessageBox.Show($"ULR No. {ulrNo} is already used. Please enter a different ULR No.",
                            "Freeze", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        TxtULRNo.Focus();
                        return;
                    }
                }

                // ── Double confirmation ───────────────────────────────────────────
                if (MessageBox.Show(
                        "Do you want to generate Report & ULR No.?\nYes: Test data will freeze permanently. Unable to retest serial number.",
                        "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;

                if (MessageBox.Show("Are you sure about freeze data?",
                        "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;

                // ── ULR Number: save the (possibly user-edited) value from the textbox ──
                if (ulrExists)
                {
                    MessageBox.Show("You are already Generated ULR Number.");
                    // VB does NOT exit here — falls through to report number generation
                }
                else if (!string.IsNullOrEmpty(ulrNo))
                {
                    // Re-check just before saving in case another station used it meanwhile
                    if (await context.GenerateULRnos.AnyAsync(u => u.ULRno == ulrNo))
                    {
                        MessageBox.Show($"ULR No. {ulrNo} is already used. Please enter a different ULR No.",
                            "Freeze", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    await SyncULRCounterAsync(context, ulrNo, ulrPrefix, incrementIfUnparsed: true);

                    context.GenerateULRnos.Add(new GenerateULRno
                    {
                        ULRno = ulrNo,
                        Mainid = BulkMainID,
                        Srno = GlobalState.SerialNo1,
                        Lot = LotNo,
                        Testdate = DateOnly.FromDateTime(DateTime.Now)
                    });
                    await context.SaveChangesAsync();
                }

                // ── Generate the report number now (same ReportNo/YY/MM logic that used
                // to run at page-load) so it reflects the freeze date, and persist it ────
                string rptNoBase = ctPanel?.ReportNo ?? string.Empty;
                string yy = DateTime.Now.Year.ToString().Substring(2);
                string mm = DateTime.Now.Month.ToString().PadLeft(2, '0');
                txtReportNo.Text = $"{rptNoBase}/{yy}/{mm}";
                tat.WoId = txtReportNo.Text.Trim();

                // ── Report Number generation ──────────────────────────────────────
                int rptYear = DateTime.Now.Year;

                var rptAutoRow = await context.GenerateReportNoAutos
                    .FirstOrDefaultAsync(r => r.Year == rptYear);

                if (rptAutoRow == null)
                {
                    rptAutoRow = new GenerateReportNoAuto
                    {
                        StartReportNo = "1",
                        CurrentReportNo = 0,
                        Year = rptYear
                    };
                    context.GenerateReportNoAutos.Add(rptAutoRow);
                    await context.SaveChangesAsync();
                }

                rptAutoRow.CurrentReportNo++;
                await context.SaveChangesAsync();

                int freezeReportNum = rptAutoRow.CurrentReportNo;

                // Pad to 5 digits
                string freezeReportNo = freezeReportNum.ToString().PadLeft(5, '0');

                context.FreezeData.Add(new FreezeData
                {
                    ReportNo = freezeReportNo,
                    MainId = BulkMainID,
                    SrNo = GlobalState.SerialNo1,
                    Lot = LotNo,
                    TestDate = DateTime.Now
                });
                await context.SaveChangesAsync();

                // ── Update issue date ─────────────────────────────────────────────
                DtpIssueDateTAT.Value = DateTime.Now;
                tat.WoIssueDate = DtpIssueDateTAT.Value;
                await _orderTATRepo.UpdateAsync(tat);

                MessageBox.Show("Data frozen and Report No. generated successfully.", "Freeze",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("BtnFreeze_Click", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSendToAPI_Click(object sender, EventArgs e)
        {
            try { MessageBox.Show("Sent to API.", "API", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { _logger.LogError("BtnSendToAPI_Click", ex); }
        }

        private async void BtnDeleteOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you want to Delete Record?", "TTP",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                // VB: double delete was a copy-paste bug -- single DeleteByKeyAsync covers it
                var existing = await _orderTATRepo.GetByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                if (existing != null)
                {
                    await _orderTATRepo.DeleteByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                    MessageBox.Show("Record deleted successfully.", "TTP",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No Records Deleted.", "TTP",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // VB: Me.Hide() : Me.Close() then show FrmOtherDetails
                // FrmOtherDetails -- not in current architecture; close this form
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnDeleteOrder_Click failed", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSaveSample_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate: torder_TAT record must exist before saving sample details
                var tat = await _orderTATRepo.GetByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                if (tat == null)
                {
                    MessageBox.Show("Please save order details first.");
                    return;
                }
                LblStatus.BringToFront();
                LblStatus.BackColor = Color.YellowGreen;
                LblStatus.Text = "Data Saving...";
                LblStatus.Visible = true;
                Thread.Sleep(200);
                // Check if any data entered in either grid
                bool hasData = false;
                for (int i = 0; i < DgvSampleDetail.RowCount && !hasData; i++)
                    if (!string.IsNullOrEmpty(DgvSampleDetail.Rows[i].Cells[1].Value?.ToString()))
                        hasData = true;
                for (int i = 0; i < DgvTestDetail.RowCount && !hasData; i++)
                    if (!string.IsNullOrEmpty(DgvTestDetail.Rows[i].Cells[1].Value?.ToString()))
                        hasData = true;

                if (!hasData)
                {
                    LblStatus.BackColor = Color.Red;
                    LblStatus.Text = "No Data Entered. Kindly Entered Data.";
                    LblStatus.Visible = true;
                    await Task.Delay(3000);
                    LblStatus.Visible = false;
                    return;
                }

                // Delete + re-insert OrderSampleDetail_TAT
                await _sampleDetailRepo.DeleteByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                var sampleRows = new List<OrderSampleDetailTAT>();
                for (int i = 0; i < DgvSampleDetail.RowCount; i++)
                {
                    string cellVal = DgvSampleDetail.Rows[i].Cells[1].Value?.ToString() ?? string.Empty;
                    if (!string.IsNullOrEmpty(cellVal))
                    {
                        sampleRows.Add(new OrderSampleDetailTAT
                        {
                            MainID = BulkMainID,
                            Srno = GlobalState.SerialNo1,
                            Lot = LotNo,
                            SampleSrno = Convert.ToInt32(DgvSampleDetail.Rows[i].Cells[0].Value ?? i + 1),
                            SampleDetails = cellVal,
                            SampleSpec = DgvSampleDetail.Rows[i].Cells[2].Value?.ToString() ?? string.Empty
                        });
                    }
                }
                if (sampleRows.Any())
                    await _sampleDetailRepo.AddRangeAsync(sampleRows);

                // Delete + re-insert OrderTestDetail_TAT
                await _testDetailRepo.DeleteByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                var testRows = new List<OrderTestDetailTAT>();
                for (int i = 0; i < DgvTestDetail.RowCount; i++)
                {
                    string cellVal = DgvTestDetail.Rows[i].Cells[1].Value?.ToString() ?? string.Empty;
                    if (!string.IsNullOrEmpty(cellVal))
                    {
                        bool showData = Convert.ToString(DgvTestDetail.Rows[i].Cells[3].Value)
                                            .Equals("True", StringComparison.OrdinalIgnoreCase);
                        testRows.Add(new OrderTestDetailTAT
                        {
                            MainID = BulkMainID,
                            Srno = GlobalState.SerialNo1,
                            Lot = LotNo,
                            TestSrno = Convert.ToInt32(DgvTestDetail.Rows[i].Cells[0].Value ?? i + 1),
                            TestDetails = cellVal,
                            TestSpec = DgvTestDetail.Rows[i].Cells[2].Value?.ToString() ?? string.Empty,
                            Showdata = showData
                        });
                    }
                }
                if (testRows.Any())
                    await _testDetailRepo.AddRangeAsync(testRows);

                // Update SampleRemark in torder_TAT
                tat.SampleRemark = txtRemark.Text.Trim();
                tat.SampleRemark2 = txtRemark2.Text.Trim();
                await _orderTATRepo.UpdateAsync(tat);

                LblStatus.Text = "Data Saved Successfully.";
                await Task.Delay(1500);
                LblStatus.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnSaveSample_Click failed", ex);
                LblStatus.BackColor = Color.Red;
                LblStatus.Text = "Data Not Saved.";
                LblStatus.Visible = true;
                await Task.Delay(1000);
                LblStatus.Visible = false;
                LblStatus.BackColor = Color.YellowGreen;
            }
        }

        private void BtnCloseSample_Click(object sender, EventArgs e) => Close();
        private void BtnBackSample_Click(object sender, EventArgs e) => TabControl1.SelectedIndex = 0;

        private async void BtnDeleteSample_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you want to Delete Record?", "TTP",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                // Delete both sample and test detail records for this key
                bool sampleDeleted = false;
                bool testDeleted = false;

                var existingSample = await Task.Run(async () =>
                {
                    await _sampleDetailRepo.DeleteByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                    return true;
                });
                sampleDeleted = existingSample;

                var existingTest = await Task.Run(async () =>
                {
                    await _testDetailRepo.DeleteByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                    return true;
                });
                testDeleted = existingTest;

                if (sampleDeleted || testDeleted)
                {
                    MessageBox.Show("Record deleted successfully.", "TTP",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DgvSampleDetail.Rows.Clear();
                    DgvTestDetail.Rows.Clear();
                }
                else
                {
                    MessageBox.Show("No Records Deleted.", "TTP",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // VB: Me.Hide() : Me.Close() then show FrmOtherDetails
                // FrmOtherDetails -- not in current architecture; close this form
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnDeleteSample_Click failed", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Tab 3 ─────────────────────────────────────────────────────────────
        private void BtnNewImage_Click(object sender, EventArgs e)
        {
            try
            {
                TxtImageName.Text = string.Empty;

                // Dispose existing image to free resources
                if (PtxImage.Image != null)
                {
                    PtxImage.Image.Dispose();
                    PtxImage.Image = null;
                }

                using var dlg = new OpenFileDialog
                {
                    Title = "Select a Image File",
                    Filter = "JPEG|*.jpeg;*.jpg;*.jpe;*.jfif|PNG|*.png|GIF|*.gif|BITMAP|*.bmp|TIFF|*.tif;*.tiff|HEIC|*.heic"
                };

                if (dlg.ShowDialog() == DialogResult.Cancel)
                    return;

                if (!string.IsNullOrEmpty(dlg.FileName))
                {
                    // Load image into PictureBox
                    PtxImage.Load(dlg.FileName);

                    // Read raw bytes for DB storage (VB: byteBLOBData)
                    _imageBytes = File.ReadAllBytes(dlg.FileName);
                    TxtImageName.Text = Path.GetFileName(dlg.FileName);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnNewImage_Click failed", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void BtnSaveImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (PtxImage.Image == null)
                {
                    MessageBox.Show("Please Select An Image.", "GTPro",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (string.IsNullOrEmpty(TxtImageName.Text))
                {
                    MessageBox.Show("Please Enter Image Title.", "GTPro",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TxtImageName.Focus();
                    return;
                }

                // _imageBytes loaded by BtnNewImage_Click via File.ReadAllBytes
                if (_imageBytes == null || _imageBytes.Length == 0)
                {
                    MessageBox.Show("Please select proper Image.", "GTPro",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LblStatus.BackColor = Color.YellowGreen;
                LblStatus.Text = "Data Saving...";
                LblStatus.Visible = true;
                await Task.Delay(1000);

                // VB: delete + insert into AllTest_UploadImage_TAT
                var entity = new AllTestUploadImageTAT
                {
                    MainID = BulkMainID,
                    SrNo = GlobalState.SerialNo1,
                    Lot = LotNo,
                    TestName = "DiagramUpload",
                    FileName = TxtImageName.Text.Trim(),
                    UploadedImage = _imageBytes
                };
                await _uploadImageRepo.UpsertAsync(entity);

                // Reload image grid (VB: ImageLoad())
                await LoadImageGridAsync();

                LblStatus.Text = "Data Saved Successfully.";
                await Task.Delay(1000);
                LblStatus.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnSaveImage_Click failed", ex);
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LblStatus.BackColor = Color.Red;
                LblStatus.Text = "Data Not Saved.";
                LblStatus.Visible = true;
                await Task.Delay(1000);
                LblStatus.Visible = false;
                LblStatus.BackColor = Color.YellowGreen;
            }
        }

        private async Task LoadImageGridAsync()
        {
            try
            {
                var images = await _uploadImageRepo.GetAllByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo);
                DgvImageUploaded.Rows.Clear();
                int i = 1;
                foreach (var img in images)
                    DgvImageUploaded.Rows.Add(i++, img.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: LoadImageGridAsync failed", ex);
            }
        }

        private async void BtnDeleteImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (PtxImage.Image == null)
                {
                    MessageBox.Show("No Image to Delete", "GTPro",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                PtxImage.Image.Dispose();
                PtxImage.Image = null;

                await _uploadImageRepo.DeleteByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo, TxtImageName.Text.Trim());

                TxtImageName.Text = string.Empty;
                _imageBytes = null;
                _cachedImages = null;
                _imageIndex = 0;

                await LoadImageGridAsync();
                MessageBox.Show("Image Deleted Successfully.", "GTPro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmOtherDetailsNew: BtnDeleteImage_Click failed", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnNextImage_Click(object sender, EventArgs e)
        {
            try
            {
                // Lazy-load image list from DB (VB: DtTemp)
                if (_cachedImages == null)
                    _cachedImages = (await _uploadImageRepo.GetAllByKeyAsync(BulkMainID, GlobalState.SerialNo1, LotNo)).ToList();

                if (_cachedImages.Count == 0)
                    return;

                // VB: iszero/incr_count cycling logic
                if (_imageIsZero)
                {
                    _imageIndex = 0;
                    _imageIsZero = false;
                }
                else
                {
                    _imageIndex++;
                }

                if (_imageIndex >= _cachedImages.Count)
                    _imageIndex = 0;

                var img = _cachedImages[_imageIndex];
                if (img.UploadedImage != null)
                {
                    using var ms = new MemoryStream(img.UploadedImage);
                    PtxImage.Image = Image.FromStream(ms);
                    TxtImageName.Text = img.FileName ?? string.Empty;
                }

                if (_imageIndex == _cachedImages.Count - 1)
                {
                    _imageIndex = 0;
                    _imageIsZero = true;
                }
            }
            catch (Exception ex)
            {
                _imageIndex = 0;
                _imageIsZero = true;
                _logger.LogError("FrmOtherDetailsNew: BtnNextImage_Click failed", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddSDetail_Click(object sender, EventArgs e)
        {
            try
            {
                DgvSampleDetail.Rows.Add();
                int i = DgvSampleDetail.Rows.Count - 1;
                DgvSampleDetail.Rows[i].Cells[0].Value = i + 1;
                DgvSampleDetail.Rows[i].Cells[1].Value = string.Empty;
                DgvSampleDetail.Rows[i].Cells[2].Value = string.Empty;
            }
            catch (Exception ex) { _logger.LogError("BtnAddSDetail_Click", ex); }
        }

        private void BtnDelSDetail_Click(object sender, EventArgs e)
        {
            try
            {
                if (DgvSampleDetail.RowCount <= 0)
                {
                    MessageBox.Show("No Data Found for Delete Operation", "TTP",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Do you want to Delete Selected Row?", "Confirmation",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                if (DgvSampleDetail.CurrentRow != null)
                    DgvSampleDetail.Rows.Remove(DgvSampleDetail.CurrentRow);

                for (int i = 0; i < DgvSampleDetail.Rows.Count; i++)
                    DgvSampleDetail.Rows[i].Cells[0].Value = i + 1;
            }
            catch (Exception ex) { _logger.LogError("BtnDelSDetail_Click", ex); }
        }

        private void BtnAddTestDetail_Click(object sender, EventArgs e)
        {
            try
            {
                DgvTestDetail.Rows.Add();
                int i = DgvTestDetail.Rows.Count - 1;
                DgvTestDetail.Rows[i].Cells[0].Value = i + 1;
                DgvTestDetail.Rows[i].Cells[1].Value = i > 0
                    ? DgvTestDetail.Rows[i - 1].Cells[1].Value
                    : string.Empty;
                DgvTestDetail.Rows[i].Cells[2].Value = string.Empty;
                DgvTestDetail.Rows[i].Cells[3].Value = true;
            }
            catch (Exception ex) { _logger.LogError("BtnAddTestDetail_Click", ex); }
        }

        private void BtnDelTestDetail_Click(object sender, EventArgs e)
        {
            try
            {
                if (DgvTestDetail.RowCount <= 0)
                {
                    MessageBox.Show("No Data Found for Delete Operation", "TTP",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Do you want to Delete Selected Row?", "Confirmation",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                if (DgvTestDetail.CurrentRow != null)
                    DgvTestDetail.Rows.Remove(DgvTestDetail.CurrentRow);

                for (int i = 0; i < DgvTestDetail.Rows.Count; i++)
                    DgvTestDetail.Rows[i].Cells[0].Value = i + 1;
            }
            catch (Exception ex) { _logger.LogError("BtnDelTestDetail_Click", ex); }
        }
        private void OnSubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            if (_cache == null) return;

            string name = Path.GetFileNameWithoutExtension(e.ReportPath);
            switch (name)
            {
                case "Order":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.Order));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.TATDataSet6));
                    break;
                case "Order_SampleDetails":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.OrderSampleDetail));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.OrderTestDetail));
                    e.DataSources.Add(new ReportDataSource("DataSet3", _cache.SampleRemark));
                    break;

                case "AllTest_DiagramImages":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.DiagramImages));
                    break;
                case "RptLL":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.LoadLossDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.LoadLossTransformer));
                    break;

                case "RptSeperate":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.HighVoltageDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.HVTestResult));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptCaleffregulation":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.CalEffLoadLoss));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.CalEffRegulation));
                    break;

                case "RptTotalLossRemark":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.TotalLossRemark));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.TotalLossDataSet2));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "Customerinfo":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.CustomerInfoDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.ReportHeaders));
                    break;

                case "MWR":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.WindingResistanceDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.PhaseDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptInducedSeperate":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.InducedOverVoltageDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptInsu":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.InsulationDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                case "RptNL":
                case "RptNoLoadLoss":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.NoLoadLossDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.PhaseDto));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    e.DataSources.Add(new ReportDataSource("DataSet3", _cache.NoLoadLossListDto));
                    break;

                //case "RptMagbal":
                case "RptVec":
                    //case "RptVectorSingle":
                    e.DataSources.Add(new ReportDataSource("DataSet1", _cache.VoltageRatioDto));
                    e.DataSources.Add(new ReportDataSource("DataSet2", _cache.RptVecDataSet2));
                    e.DataSources.Add(new ReportDataSource("TblCTPanel", _cache.PanelDto));
                    break;

                //case "trt3":
                //    e.DataSources.Add(new ReportDataSource("DataSet1",            _cache.Trt3DataSet1));
                //    e.DataSources.Add(new ReportDataSource("DataSet5",            _cache.Trt3DataSet5));
                //    e.DataSources.Add(new ReportDataSource("DataSetControlPanel", _cache.Trt3ControlPanel));
                //    e.DataSources.Add(new ReportDataSource("DataSet8",            _cache.Trt3DataSet8));
                //    break;

                default:
                    _logger.LogWarning($"Unknown sub-report requested: {name}");
                    break;
            }
        }

        // Writes logo bytes to a temp file and returns a file:/// URI.
        // Falls back to converting the stored path if no bytes are present.
        private static string? ResolveLogoUri(byte[]? data, string? path)
        {
            if (data != null && data.Length > 0)
            {
                try
                {
                    string tmp = Path.Combine(Path.GetTempPath(), $"logo_{Guid.NewGuid():N}.png");
                    File.WriteAllBytes(tmp, data);
                    return new Uri(tmp).AbsoluteUri;
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
                return new Uri(path).AbsoluteUri;
            return path;
        }
    }
}


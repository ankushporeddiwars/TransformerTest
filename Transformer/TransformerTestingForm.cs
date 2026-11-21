using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using System.Data;
using Transformer.Utility;
using Microsoft.EntityFrameworkCore;
using Transformer.Infrastructure.Data;
using Transformer.Applications.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Transformer.Infrastructure.Repositories;
using Microsoft.Data.SqlClient;
using Communication;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Reflection;
using System.Drawing;
using Transformer.Applications.Interfaces;
using System.Windows.Forms;
using System;

namespace Transformer
{
    public enum UnitType
    {
        Ohms = 116,
        milliOhms = 117
    }
    public partial class TransformerTestingForm : MaterialSkin.Controls.MaterialForm
    {
        private readonly TransformerService _transformerService;
        private readonly MasterDataService _masterDataService;
        private readonly InstrumentSettingsService _instrumentSettingsService;
        private readonly UserManagementService _userManagementService;
        private readonly LotService _lotService;
        private readonly TestManager _testManager;
        private readonly DesignTemplate _designDataService;
        private readonly TrippingSettingsService _trippingSettingsService;
        private readonly AppDbContext _context;
        private readonly Applications.Interfaces.ILogger _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ScannerService _scannerService;
        private System.Windows.Forms.Button _selectedTestButton;
        private System.Windows.Forms.Timer _slideTimer;
        private System.Windows.Forms.Timer _slideTimerRight;
        private bool formloaded = false;
        private int _targetWidth;
        private bool _isExpanding;
        private int _currentTransformerTestId = 1; // Default for demo
        private int no_of_test;
        private bool _loadingHv;
        private string TapChanger;
        private string Phase_lV;
        private string PTRatioLL;
        private string CTRatioLL;
        private string PTIOVT;
        private string CTIOVT;
        private string Phase_hv;
        private bool PanelOn = false;
        private bool StartTest_1 = false;
        private bool StartTest_2 = false;
        private IEnumerable<TransformerTest> manufacturers;
        private List<TransformerTest> _allManufacturers = new();
        private TransformerTest _selectedManufacturer;
        private Panel pnlManufacturerSuggest;
        private ListBox lstManufacturerSuggest;
        private Button btnManufacturerDropdown;
        private bool _suppressManufacturerHide = false;
        private IMessageFilter _manufacturerOutsideFilter;
        private int _manufacturerHoverIndex = -1;
        private int index_select1;
        private int index_select2;
        private int MainID;
        private bool maintimecompleted;
        private string MainIDForEdit;
        private bool FlagEdit;
        private bool ChngTemplate;
        private bool vect_group;
        private string _vectorGrp = string.Empty;
        private string _vectorSingle = string.Empty;
        private string _Winding = string.Empty;
        private double _RefTemprature;
        private bool _insulation;
        private bool tapchng;
        private int rated_frq = 50;
        private bool _isSaving = false;
        private bool _isFrozenLV = false;
        private bool _isFrozenHV = false;
        private int _savedWindingResistanceId = 0;
        private int _savedVoltageRatioId = 0;
        private int _savedInsulationId = 0;
        private int _savedNoLoadLossId = 0;
        private int _savedLoadLossId = 0;
        private int _savedInducedOverVoltageId = 0;
        private int _savedHighVoltageId = 0;
        private int _currentLotId = 0;
        private string _currentSerialNumber = string.Empty;
        private bool Part2 = false;
        private bool Part1 = false;
        public static SortedList<int, DataGridView> HTLT = new SortedList<int, DataGridView>();
        public static SortedList<int, DataGridView> HTHT = new SortedList<int, DataGridView>();
        private bool auto = false;
        private string _testName;
        private bool emer, dead_switch, _con1, _con2 = false;
        private bool _system_curr = false;
        private bool _system_volt = false;
        private bool _system_Volt_Decreasing = false;
        private bool _system_over_temp = false;
        private int _overload_no = 0;
        private int _isolator_no = 0;
        private int _contactor_no = 0;
        private bool meter_start = false;
        private bool workcomp = false;
        private string Curr_Windng = "";
        private bool _contactor = false;
        private bool _barricade = false;
        private bool _Crane = false;
        private bool _over_load = false;
        private bool _isolator = false;
        private bool _partition = false;
        private bool _mastercurrent = false;
        private bool _mcbcurrent = false;
        private int Teststarted = 0;
        private object _lvpartno;
        private string _tempsrno1;
        public SortedDictionary<int, DataGridView> htauto = new SortedDictionary<int, DataGridView>();
        public bool booster_lv = false;
        public bool booster_hv = false;
        private ImageTile _selectedImageTile;
        private string? nomnl2_lv;
        private double _Tap_Normal;
        public bool _isexist = false;
        private RatedVoltageResult DTRatedVolValue;
        private decimal u1dt;
        private decimal u2dt;
        private string calratio;
        private decimal VarTolerance;
        private string _accCritData = string.Empty;
        // VB: ValTolMin / ValTolMax — the live acceptance band computed alongside VarTolerance/accCritData
        // in LoadRatedVoltageForTapAsync. VB's CellFormatting handler compares the raw measured ratio
        // directly against these (not a % deviation) — see DgvVoltageRatio_CellValueChanged / SaveVoltageRatioTestAsync.
        private double _valTolMin;
        private double _valTolMax;
        private double root3;
        private const string DecimalPlaces = "0.0000";
        private double HVratedCurrA;
        private double LVratedCurrA;
        private double LVavgResNormaltap;
        private double currenttrip_U100, currenttrip_V100, currenttrip_W100;
        private double currenttrip_U50, currenttrip_V50, currenttrip_W50;
        private double? valmaterial;
        private int llid;
        private bool llcompleted = false;
        private double _topOil;
        private double _btmOil;
        private int DGVLLRowNO;
        private TransformerTest transformer;
        private bool workcompleted = false;
        private int index;
        private bool _discharge_HV = false;
        private TblCTPanel _tblPanel;
        private CancellationTokenSource _llCts;
        private CancellationTokenSource _nllCts;
        private CancellationTokenSource _iovt;
        private CancellationTokenSource _hv;
        private CancellationTokenSource _hvLv;
        private System.Windows.Forms.Timer TimerPLC_IOVT = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer timer3 = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer _timerIOVTWatch = new System.Windows.Forms.Timer(); // VB: FrmBulkIOVSSVW second timer polling flags in parallel
        private System.Windows.Forms.Timer timerDischarge = new System.Windows.Forms.Timer { Interval = 1000 };
        // Insulation meter fields
        private int MeterTime = 0;
        private string MT_metrelstring = string.Empty;
        private string buff1 = string.Empty;
        private double Volt1 = 0;
        private string _iunit = string.Empty;
        private bool insulationcomplted = false;
        private int dgvindex1 = 0;
        private List<object?> CurrentData = new();
        private readonly StopWatch _stopWatchIR = new StopWatch();
        private Label _lblLvStatus;
        private Label _lblHvStatus;
        private double frq;
        private double secRatedVol;
        private double voltagetrip_U;
        private double voltagetrip_V;
        private double voltagetrip_W;
        private double voltagetrip_AvgVolt;
        private double Current_U;
        private double Current_V;
        private double Current_W;
        private double rated_power;
        private bool nllcompleted;
        private double overvalue = 0;
        private bool Nllthreadcompleted = false;
        private bool NLLPageLoadCalled = false;
        private int nllint = 0;
        private double PTR = 1;
        private double CTR = 1;
        private double Root3 = 1;
        private double nll_voltage = 0;
        private SqlConnection connection;
        private string windng;
        private string hvCUrrent = string.Empty;
        private string lvCUrrent = string.Empty;
        private string LV_Unit;
        private string HV_Unit;
        private string VectorDetected;
        private bool valuechk;
        private double _losses;
        private FaultDataService _faultDataService;
        //Instrument Intialization
        private ResistanceMeter RM;
        private RatioMeter Ra;
        private InsulationTester IT;
        private FrmHVMessageBox hvmsgBox;
        private FrmLVMessgaeBox msgbox;
        private int tcount;
        private Label lblHvTestFailed;
        private string _hvTestError = null;
        private string _WindingPrimary;
        private string _WindingSecondary;

        // strsql -- VB: used for raw SQL inserts into faultdata; UpdateData not in current project
        // private string strsql = string.Empty;

        public TransformerTestingForm(TransformerService transformerService,
            MasterDataService masterDataService, TestManager testManager, LotService lotService,
            InstrumentSettingsService instrumentSettingsService, DesignTemplate designDataService,
            TrippingSettingsService trippingSettingsService, AppDbContext context, Applications.Interfaces.ILogger logger, UserManagementService userManagementService,
            ScannerService scannerService, IServiceScopeFactory scopeFactory = null)
        {
            InitializeComponent();
            // Designer only defined hidden columns "Column14" and "Column15" at indices 13-14.
            // Code expects named hidden columns at indices 13-16 for NLL 100% current / PCorr storage.
            dgvNoloadLoss.Columns["Column14"].Name = "Current100Phase1";
            dgvNoloadLoss.Columns["Column15"].Name = "Current100Phase2";
            dgvNoloadLoss.Columns.Add(new DataGridViewTextBoxColumn { Name = "Current100Phase3", HeaderText = "Current100Phase3", Visible = false, MinimumWidth = 10, Width = 200 });
            dgvNoloadLoss.Columns.Add(new DataGridViewTextBoxColumn { Name = "PCorr", HeaderText = "PCorr", Visible = false, MinimumWidth = 10, Width = 200 });
            SetupMaterialDesign();
            // LV side "Test In Progress" label — positioned below label44 inside pnlLvTests
            lblmsg3 = lblmsg3 ?? new LabelMsg
            {
                Visible = false,
                Msg = "Test In Progress",
                AutoSize = true,
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(label44.Left, label44.Bottom + 2)
            };
            pnlLvTests.Controls.Add(lblmsg3);

            // "Test In Progress" indicator — lives inside pnlHV, shown for the full duration of NLL/LL/IOVT/HV tests
            lblmsg2 = lblmsg2 ?? new LabelMsg
            {
                Visible = false,
                Msg = "Test In Progress",
                AutoSize = false,
                Size = new Size(200, 28),
                Location = new Point(label120.Left, label120.Bottom + 2),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHV.Controls.Add(lblmsg2);

            // Failure label shown on Test Selection screen when an HV test aborts with an exception
            lblHvTestFailed = new Label
            {
                Visible = false,
                AutoSize = false,
                Size = new Size(417, 36),
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Location = new Point(109, 376)  // just below GrpSelectHV (109,137 + height 237 = 374)
            };
            pnlRight.Controls.Add(lblHvTestFailed);
            lblHvTestFailed.BringToFront();

            _transformerService = transformerService;
            _masterDataService = masterDataService;
            _testManager = testManager;
            _lotService = lotService;
            _instrumentSettingsService = instrumentSettingsService;
            _designDataService = designDataService;
            _trippingSettingsService = trippingSettingsService;
            _context = context;
            _logger = logger;
            _scopeFactory = scopeFactory;
            InitializeSlideAnimation();
            InitializeEvents();
            InitializeManufacturerDropdown();
            _userManagementService = userManagementService;
            _scannerService = scannerService;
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
            ConfigureMaterialButtons();
            pnlLeftSlider.BackColor = Color.White;
            pnlRightSlider.BackColor = Color.White;
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            panel11.BackColor = Color.FromArgb(15, 23, 42);
            lblManufacturer.BackColor = Color.FromArgb(15, 23, 42);
            lblLotNo.BackColor = Color.FromArgb(15, 23, 42);
            lblManufacturer.ForeColor = Color.White;
            lblLotNo.ForeColor = Color.White;
            SetInputBackColorRecursive(this);
            pnlTestParameter.VisibleChanged += (s, ev) => { if (pnlTestParameter.Visible) SetInputBackColorRecursive(pnlTestParameter); };
            pnlHvTestParameters.VisibleChanged += (s, ev) => { if (pnlHvTestParameters.Visible) SetInputBackColorRecursive(pnlHvTestParameters); };
            // Set splitter to 40% left / 60% right and keep ratio on resize
            splitContainer.SplitterDistance = (int)(splitContainer.Width * 0.40);
            splitContainer.SplitterMoved += (s, ev) => { }; // allow manual drag
            this.Resize += (s, ev) =>
            {
                if (splitContainer.Width > 0)
                    splitContainer.SplitterDistance = (int)(splitContainer.Width * 0.40);
            };
        }

        private static void SetInputBackColorRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RichTextBox)
                    c.BackColor = Color.White;
                else if (c is Label lbl && lbl.ForeColor != Color.White)
                    lbl.ForeColor = Color.Black;
                if (c.HasChildren)
                    SetInputBackColorRecursive(c);
            }
        }

        private void ConfigureMaterialButtons()
        {
            // Header buttons with specific accent colors via NoAccentTextColor trick
            SetMaterialBtn(btnClose, Color.FromArgb(244, 67, 54));
            SetMaterialBtn(btnEditTransformer, Color.FromArgb(33, 150, 243));
            SetMaterialBtn(btnGenerateLot, Color.FromArgb(67, 160, 71));
            SetMaterialBtn(btnPrint, Color.FromArgb(168, 85, 247));
            // Nav + all other MaterialButtons — green
            foreach (Control c in this.Controls)
                ApplyMaterialBtnsRecursive(c);

            btnLvStart.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnHvStart.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        }

        private static void SetMaterialBtn(MaterialSkin.Controls.MaterialButton btn, Color accent)
        {
            btn.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btn.HighEmphasis = true;
            btn.UseAccentColor = false;
            btn.NoAccentTextColor = accent;   // MaterialSkin uses this as the contained bg when UseAccentColor=false
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private static void ApplyMaterialBtnsRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MaterialSkin.Controls.MaterialButton mb)
                {
                    mb.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
                    mb.HighEmphasis = true;
                    mb.UseAccentColor = false;
                    mb.NoAccentTextColor = Color.FromArgb(67, 160, 71);
                    mb.ForeColor = Color.White;
                    mb.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                if (c.HasChildren) ApplyMaterialBtnsRecursive(c);
            }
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

        private void InitializeSlideAnimation()
        {
            _slideTimer = new System.Windows.Forms.Timer { Interval = 10 };
            _slideTimer.Tick += SlideTimer_Tick;
            _slideTimerRight = new System.Windows.Forms.Timer { Interval = 10 };
            _slideTimerRight.Tick += SlideTimerRight_Tick;
            timer3.Interval = 1000;
            timer3.Tick += Timer3_Tick;
            timerDischarge.Tick += TimerDischarge_Tick;
            // VB: FrmBulkIOVSSVW second timer — polls IOVT flags in parallel with TimerPLC_IOVT
            _timerIOVTWatch.Interval = 500;
            _timerIOVTWatch.Tick += TimerIOVTWatch_Tick;
        }

        private async void TimerDischarge_Tick(object? sender, EventArgs e)
        {
            lblTime.Visible = true;

            if (tcount >= 12)   // keep "Discharging ..." on screen ~12 s from when it appears
            {
                //lblTime.Text = "Discharging ...";
                //lblTime.Visible = false;
                if (_lblDischarging != null) _lblDischarging.Visible = false;
                timerDischarge.Stop();
                tcount = 0;
            }

            tcount++;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Constrain form to working area so bottom border stays visible
            this.MaximumSize = Screen.GetWorkingArea(this).Size;
            this.MinimumSize = new Size(1280, 720);
            _ = InitializeFormAsync();
            hvmsgBox = Application.OpenForms.OfType<FrmHVMessageBox>().FirstOrDefault();
            if (hvmsgBox == null)
            {
                hvmsgBox = new FrmHVMessageBox();
            }

            msgbox = Application.OpenForms.OfType<FrmLVMessgaeBox>().FirstOrDefault();
            if (msgbox == null)
            {
                msgbox = new FrmLVMessgaeBox();
            }
        }

        private async Task InitializeFormAsync()
        {
            await LoadManufacturersAsync();
            await LoadDefaultDataAsync();
            await LoadPhaseAndRatedVoltageAsync();
            //await LoadAllTestDataAsync();
        }

        private async Task LoadPhaseAndRatedVoltageAsync()
        {
            try
            {

                // SqlConnection using app config connection string
                connection = new SqlConnection(UtilityClass.GetConfig("ConnectionString"));

                if (GlobalState.BulkMainID == 0) return;

                transformer = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(GlobalState.BulkMainID));
                if (transformer == null) return;

                if (transformer.Phase != 0)
                {
                    var phaseValue = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.Phase));
                    Phase_lV = phaseValue;
                    Phase_hv = phaseValue;
                }

                if (transformer.PTRatioLoadLoss != 0)
                {
                    var PTRatio = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.PTRatioLoadLoss));
                    PTRatioLL = PTRatio;
                }

                if (transformer.CTRatioLoadLoss != 0)
                {
                    var CTRatio = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.CTRatioLoadLoss));
                    CTRatioLL = CTRatio;
                }
                if (transformer.PTRatioIOVT != 0)
                {
                    var PTRatio = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.PTRatioIOVT));
                    PTIOVT = PTRatio;
                }

                if (transformer.CTRatioIOVT != 0)
                {
                    var CTRatio = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.CTRatioIOVT));
                    CTIOVT = CTRatio;
                }

                if (transformer.Vector != 0)
                {
                    var vectorValue = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.Vector));
                    _vectorGrp = vectorValue;
                }
                if (transformer.Vector != 0)
                {
                    var vectorValue = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.VectorSingle));
                    _vectorSingle = vectorValue;
                }
                if (transformer.WindingMaterial != 0)
                {
                    var winding = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.WindingMaterial));
                    _Winding = winding;
                }
                if (transformer.WindingPrimary != 0)
                {
                    var windingP = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.WindingPrimary));
                    _WindingPrimary = windingP;
                }
                if (transformer.WindingSecondary != 0)
                {
                    var windingS = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.WindingSecondary));
                    _WindingSecondary = windingS;
                }
                if (transformer.RefTemprature != 0)
                {
                    var Temprature = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.RefTemprature));
                    _RefTemprature = Convert.ToDouble(Temprature);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in LoadPhaseAndRatedVoltageAsync", ex);
            }
        }

        private async Task LoadRatedVoltageForTapAsync()
        {
            try
            {
                if (GlobalState.BulkMainID == 0 || transformer == null) return;

                bool isThreePhase = Phase_hv != "Single";
                DTRatedVolValue = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetRatedVoltageAsync(GlobalState.BulkMainID, GlobalState._TapNo1, isThreePhase));
                var rootValue = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                            .GetMasterValueById(transformer.Root ?? 0));
                root3 = Convert.ToDouble(rootValue);
                if (DTRatedVolValue != null)
                {
                    u1dt = (decimal)((DTRatedVolValue.RatedVolP1 ?? 0) / 1000);
                    u2dt = (decimal)((DTRatedVolValue.RatedVolS1 ?? 0) / 1000);

                    var bulkDetail = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                            .GetBulkMainDetailAsync(GlobalState.BulkMainID, GlobalState.SerialNo));

                    if (bulkDetail != null)
                    {
                        string primConn = bulkDetail.lblPrim ?? "";
                        string secConn = bulkDetail.lblSecondary ?? "";
                        string primNot4 = bulkDetail.PrimaryFour ?? "";
                        string secNot4 = bulkDetail.SecondaryFour ?? "";

                        if (primConn.Contains("STAR") && secConn.Contains("STAR"))
                        {
                            calratio = (u1dt / u2dt).ToString(DecimalPlaces);
                            VarTolerance = u1dt / u2dt;
                        }
                        else if (primConn.Contains("DELTA-STAR"))
                        {
                            calratio = (u1dt / u2dt).ToString(DecimalPlaces);
                            VarTolerance = u1dt / u2dt;
                        }
                        else if (primConn.Contains("STAR") && secConn.Contains("DELTA") && primNot4 == "")
                        {
                            calratio = (u1dt / (u2dt / (decimal)root3)).ToString(DecimalPlaces);
                            VarTolerance = u1dt / (u2dt / (decimal)root3);
                        }
                        else if (primConn.Contains("STAR"))
                        {
                            calratio = ((u1dt / (decimal)root3) / u2dt).ToString(DecimalPlaces);
                            VarTolerance = (u1dt / (decimal)root3) / u2dt;
                        }
                        else if (secConn.Contains("STAR") && secNot4.Length > 0)
                        {
                            calratio = (u1dt / (u2dt / (decimal)root3)).ToString(DecimalPlaces);
                            VarTolerance = u1dt / (u2dt / (decimal)root3);
                        }
                        else if (primConn.Contains("DELTA") && secConn.Contains("STAR") && secNot4.Length == 0)
                        {
                            calratio = (u1dt / (u2dt / (decimal)root3)).ToString(DecimalPlaces);
                            VarTolerance = u1dt / (u2dt / (decimal)root3);
                        }
                        else
                        {
                            calratio = (u1dt / u2dt).ToString(DecimalPlaces);
                            VarTolerance = u1dt / u2dt;
                        }

                        double voltAcctCri = double.TryParse(transformer?.AcceptanceCriteriavoltageRatio, out double ac) ? ac : 0;
                        double varTolDbl = (double)VarTolerance;
                        double passLimit1 = varTolDbl - ((-voltAcctCri * varTolDbl) / 100);
                        double passLimit2 = varTolDbl - ((voltAcctCri * varTolDbl) / 100);
                        double valTolMin, valTolMax;
                        if (passLimit1 < passLimit2)
                        {
                            valTolMin = passLimit1;
                            valTolMax = passLimit2;
                        }
                        else
                        {
                            valTolMin = passLimit2;
                            valTolMax = passLimit1;
                        }
                        _accCritData = valTolMin.ToString("0.00") + " TO " + valTolMax.ToString("0.00");
                        _valTolMin = valTolMin;
                        _valTolMax = valTolMax;
                    }

                    if (dgvVoltageRatio.Rows.Count > 0)
                    {
                        // u1dt/u2dt are kV (used above for calratio/VarTolerance, which is scale-invariant).
                        // Grid/HVVoltage/LVVoltage need full volts to match the NONE-tapchanger path
                        // ("11000"/"433") and TransformerTests.PrimaryVoltage/SecondaryVoltage, which the
                        // voltage-ratio report joins against directly.
                        dgvVoltageRatio.Rows[0].Cells[4].Value = (u1dt * 1000).ToString("0");
                        dgvVoltageRatio.Rows[0].Cells[5].Value = (u2dt * 1000).ToString("0");
                        dgvVoltageRatio.Rows[0].Cells[6].Value = calratio;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in LoadRatedVoltageForTapAsync", ex);
            }
        }

        private void InitializeManufacturerDropdown()
        {
            // Floating suggestion list — parented to form so it can overlap pnlHeader
            lstManufacturerSuggest = new ListBox
            {
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F),
                IntegralHeight = false,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 22
            };
            lstManufacturerSuggest.DrawItem += LstManufacturerSuggest_DrawItem;
            lstManufacturerSuggest.MouseMove += (s, e) =>
            {
                int idx = lstManufacturerSuggest.IndexFromPoint(e.Location);
                if (idx != _manufacturerHoverIndex)
                {
                    _manufacturerHoverIndex = idx;
                    lstManufacturerSuggest.Invalidate();
                }
            };
            lstManufacturerSuggest.MouseLeave += (s, e) =>
            {
                if (_manufacturerHoverIndex != -1)
                {
                    _manufacturerHoverIndex = -1;
                    lstManufacturerSuggest.Invalidate();
                }
            };

            pnlManufacturerSuggest = new Panel
            {
                Visible = false,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(0)
            };
            pnlManufacturerSuggest.Controls.Add(lstManufacturerSuggest);
            Controls.Add(pnlManufacturerSuggest);
            pnlManufacturerSuggest.BringToFront();

            // Fix text visibility: dark background so white typed text shows clearly
            txtManufacturer.BackColor = Color.FromArgb(30, 42, 68);
            txtManufacturer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtManufacturer.ForeColor = Color.Silver;   // placeholder colour

            // Dropdown arrow button — sits flush at the right edge of txtManufacturer inside pnlHeader
            const int arrowW = 20;
            txtManufacturer.Width -= arrowW;

            btnManufacturerDropdown = new Button
            {
                Text = "▼",
                Font = new Font("Segoe UI", 7F),
                Size = new Size(arrowW, txtManufacturer.Height),
                Location = new Point(txtManufacturer.Right, txtManufacturer.Top),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(50, 60, 82),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnManufacturerDropdown.FlatAppearance.BorderColor = Color.FromArgb(80, 90, 110);
            btnManufacturerDropdown.FlatAppearance.BorderSize = 1;
            txtManufacturer.Parent.Controls.Add(btnManufacturerDropdown);
            btnManufacturerDropdown.BringToFront();

            btnManufacturerDropdown.Click += (s, e) =>
            {
                if (pnlManufacturerSuggest.Visible)
                {
                    HideManufacturerPanel();
                    return;
                }
                // Suppress the Leave-triggered hide that fires just before this Click
                _suppressManufacturerHide = true;
                ShowAllManufacturers();
                // Detach TextChanged so the Enter-event placeholder-clear doesn't
                // fire an empty-search and immediately collapse the panel we just opened
                txtManufacturer.TextChanged -= TxtManufacturer_TextChanged;
                txtManufacturer.Focus();
                txtManufacturer.TextChanged += TxtManufacturer_TextChanged;
            };

            // Placeholder behaviour
            txtManufacturer.Enter += (s, e) =>
            {
                if (txtManufacturer.Text == "Select One")
                {
                    txtManufacturer.Text = "";
                    txtManufacturer.ForeColor = Color.Black;
                }
            };

            txtManufacturer.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtManufacturer.Text))
                {
                    txtManufacturer.Text = "Select One";
                    txtManufacturer.ForeColor = Color.Silver;
                }
                // Delay so a ListBox click can register before we hide.
                // Arrow-button click sets _suppressManufacturerHide to prevent racing hide.
                Task.Delay(200).ContinueWith(_ =>
                {
                    // The form may have been closed/disposed (e.g. user navigated away)
                    // while this delay was pending, in which case Invoke would throw.
                    if (IsDisposed || !IsHandleCreated) return;
                    try
                    {
                        Invoke(() =>
                        {
                            if (_suppressManufacturerHide) { _suppressManufacturerHide = false; return; }
                            HideManufacturerPanel();
                        });
                    }
                    catch (ObjectDisposedException) { }
                    catch (InvalidOperationException) { }
                });
            };

            txtManufacturer.TextChanged += TxtManufacturer_TextChanged;
            txtManufacturer.KeyDown += TxtManufacturer_KeyDown;
            lstManufacturerSuggest.MouseDown += LstManufacturerSuggest_MouseDown;
            lstManufacturerSuggest.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && lstManufacturerSuggest.SelectedItem is TransformerTest m)
                    SelectManufacturer(m);
            };
        }

        private void ShowAllManufacturers()
        {
            if (_allManufacturers.Count == 0) return;

            lstManufacturerSuggest.DataSource = null;
            lstManufacturerSuggest.DataSource = _allManufacturers;
            lstManufacturerSuggest.DisplayMember = "Make";
            lstManufacturerSuggest.ValueMember = "Id";

            // Pre-select the currently chosen item so the user sees where they are
            if (_selectedManufacturer != null)
            {
                var match = _allManufacturers.FirstOrDefault(m => m.Id == _selectedManufacturer.Id);
                if (match != null) lstManufacturerSuggest.SelectedItem = match;
            }

            PositionAndShowSuggestPanel(_allManufacturers.Count);
        }

        private void TxtManufacturer_TextChanged(object sender, EventArgs e)
        {
            string search = txtManufacturer.Text.Trim();

            if (string.IsNullOrEmpty(search) || _allManufacturers.Count == 0)
            {
                HideManufacturerPanel();
                return;
            }

            var filtered = _allManufacturers
                .Where(m => m.Make != null && m.Make.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (filtered.Count == 0)
            {
                HideManufacturerPanel();
                return;
            }

            lstManufacturerSuggest.DataSource = null;
            lstManufacturerSuggest.DataSource = filtered;
            lstManufacturerSuggest.DisplayMember = "Make";
            lstManufacturerSuggest.ValueMember = "Id";

            PositionAndShowSuggestPanel(filtered.Count);
        }

        private void HideManufacturerPanel()
        {
            pnlManufacturerSuggest.Visible = false;
            lstManufacturerSuggest.Visible = false;
            if (_manufacturerOutsideFilter != null)
            {
                Application.RemoveMessageFilter(_manufacturerOutsideFilter);
                _manufacturerOutsideFilter = null;
            }
        }

        private void PositionAndShowSuggestPanel(int itemCount)
        {
            // Full width = TextBox + arrow button so list aligns with the combined control
            int totalWidth = txtManufacturer.Width + (btnManufacturerDropdown?.Width ?? 0);

            Point screenPos = txtManufacturer.PointToScreen(Point.Empty);
            Point formPos = PointToClient(screenPos);

            int dropHeight = Math.Min(itemCount * (lstManufacturerSuggest.ItemHeight + 2) + 4, 200);
            lstManufacturerSuggest.Size = new Size(totalWidth, dropHeight);
            pnlManufacturerSuggest.Size = lstManufacturerSuggest.Size;
            pnlManufacturerSuggest.Location = new Point(formPos.X, formPos.Y + txtManufacturer.Height);
            lstManufacturerSuggest.Location = Point.Empty;

            pnlManufacturerSuggest.Visible = true;
            lstManufacturerSuggest.Visible = true;
            pnlManufacturerSuggest.BringToFront();

            // Install a global message filter so any click outside the dropdown hides it
            if (_manufacturerOutsideFilter == null)
            {
                _manufacturerOutsideFilter = new ManufacturerOutsideClickFilter(
                    hidePanel: HideManufacturerPanel,
                    inside: pt =>
                        txtManufacturer.RectangleToScreen(txtManufacturer.ClientRectangle).Contains(pt) ||
                        btnManufacturerDropdown.RectangleToScreen(btnManufacturerDropdown.ClientRectangle).Contains(pt) ||
                        pnlManufacturerSuggest.RectangleToScreen(pnlManufacturerSuggest.ClientRectangle).Contains(pt)
                );
                Application.AddMessageFilter(_manufacturerOutsideFilter);
            }
        }

        private void TxtManufacturer_KeyDown(object sender, KeyEventArgs e)
        {
            if (!lstManufacturerSuggest.Visible) return;

            if (e.KeyCode == Keys.Down)
            {
                lstManufacturerSuggest.Focus();
                if (lstManufacturerSuggest.Items.Count > 0)
                    lstManufacturerSuggest.SelectedIndex = 0;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                HideManufacturerPanel();
                e.Handled = true;
            }
        }

        private void LstManufacturerSuggest_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstManufacturerSuggest.Items.Count) return;

            bool isHovered = e.Index == _manufacturerHoverIndex;
            bool isSelected = (e.State & DrawItemState.Selected) != 0;

            Color backColor = isHovered ? Color.FromArgb(0, 120, 215)   // blue highlight on hover
                            : isSelected ? Color.FromArgb(0, 96, 180)
                            : Color.White;
            Color foreColor = (isHovered || isSelected) ? Color.White : Color.Black;

            using var backBrush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(backBrush, e.Bounds);

            string text = lstManufacturerSuggest.Items[e.Index] is TransformerTest t ? FormatManufacturerDisplay(t) : "";
            TextRenderer.DrawText(e.Graphics, text, e.Font, e.Bounds,
                foreColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding
                          | TextFormatFlags.SingleLine);
        }

        private void LstManufacturerSuggest_MouseDown(object sender, MouseEventArgs e)
        {
            int index = lstManufacturerSuggest.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches && lstManufacturerSuggest.Items[index] is TransformerTest m)
                SelectManufacturer(m);
        }

        // Shared by the selected-value text box and the dropdown/suggestion list so both
        // show the same "Make - PoNumber" format.
        private static string FormatManufacturerDisplay(TransformerTest m) =>
            string.IsNullOrWhiteSpace(m.PoNumber) ? (m.Make ?? "") : $"{m.Make} - {m.PoNumber}";

        private void SelectManufacturer(TransformerTest m)
        {
            _selectedManufacturer = m;
            txtManufacturer.TextChanged -= TxtManufacturer_TextChanged;
            txtManufacturer.Text = FormatManufacturerDisplay(m);
            txtManufacturer.ForeColor = Color.Black;
            txtManufacturer.TextChanged += TxtManufacturer_TextChanged;

            HideManufacturerPanel();
            txtManufacturer.Focus();

            // Fire the same logic as the old SelectedIndexChanged
            CmbManufacturer_SelectedIndexChanged(this, EventArgs.Empty);
        }

        private async Task LoadManufacturersAsync()
        {
            try
            {
                manufacturers = await _transformerService.GetAllAsync();
                _allManufacturers = manufacturers.ToList();
                _selectedManufacturer = null;
                txtManufacturer.Text = "Select One";
                txtManufacturer.ForeColor = Color.Silver;
                GlobalState.BulkMainID = 0;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading manufacturers", ex);
            }
        }

        private void InitializeEvents()
        {
            // Header button events
            btnClose.Click += BtnClose_Click;
            btnGenerateLot.Click += BtnGenerateLot_Click;
            btnPrint.Click += BtnPrint_Click;
            // Manufacturer autocomplete is wired in InitializeManufacturerDropdown()

            // Navigation button events
            btnWindingResistance.Click += (s, e) => SelectTest(btnWindingResistance, "Winding Resistance");
            btnVoltageRatio.Click += (s, e) => SelectTest(btnVoltageRatio, "Voltage Ratio");
            btnInsulationResistance.Click += (s, e) => SelectTest(btnInsulationResistance, "Insulation Resistance");
            btnNoLoadLoss.Click += (s, e) => SelectTest(btnNoLoadLoss, "No Load Loss");
            btnLoadLoss.Click += (s, e) => SelectTest(btnLoadLoss, "Load Loss");
            btnIOVTest.Click += (s, e) => SelectTest(btnIOVTest, "IOV Test");
            btnHVTest.Click += (s, e) => SelectTest(btnHVTest, "HV Test");

            // Slider toggles
            btnToggleSplitter.Click += BtnToggleSplitter_Click;
            btnRightSlider.Click += BtnRightSlider_Click;

            // Default selection
            // SelectTest(btnWindingResistance, "Winding Resistance");

            // Smooth scroll on pnlHV
            pnlHV.MouseWheel += (s, e) =>
            {
                int delta = e.Delta > 0 ? -40 : 40;
                int newVal = Math.Max(pnlHV.VerticalScroll.Minimum,
                             Math.Min(pnlHV.VerticalScroll.Maximum, pnlHV.VerticalScroll.Value + delta));
                pnlHV.VerticalScroll.Value = newVal;
                pnlHV.PerformLayout();
            };

            // Save button events
            btnSave.Click += async (s, e) => await SaveWindingResistanceTestAsync();
            btnRatioSave.Click += async (s, e) => await SaveVoltageRatioTestAsync();
            btnSaveIR.Click += async (s, e) => await SaveInsulationTestAsync();
            // btnSaveLL.Click += btnSaveLoadLoss_Click;
            btnCloseLV.Click += (s, e) =>
            {
                pnlLvTests.Visible = false;
                pnlTestParameter.Visible = true;
                pnlTestParameter.BringToFront();
            };
            InitializeCheckboxPanelEvents();
        }

        private async Task LoadDefaultDataAsync()
        {
            try
            {
                HVCurrentAdd(cmbHvCurrent);
                LVCurrentAdd(cmbLvCurrent);
                MasterDataService MDS() => _scopeFactory?.CreateScope().ServiceProvider.GetRequiredService<MasterDataService>() ?? _masterDataService;

                UtilityClass.BindComboBox<Dropdown>(cmbTime, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("Time"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbHvCurrent, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("HVCurrent"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbLvCurrent, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("HVCurrent"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbctRatio, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("CT"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbptRatio, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("PT"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbctRatioLoadLoss, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("CTLoadLoss"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbptRatioLoadLoss, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("PT"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbctRatioInduced, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("CT"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbptRatioInduced, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("PT"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmbTimeSourceTest, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("Time"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmb_prim_e, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("IR"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(Cmb_sec_e, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("IR"), "Value", "Id");
                UtilityClass.BindComboBox<Dropdown>(cmb_prim_sec, (IList<Dropdown>)await MDS().GetDropdownValuesAsync("IR"), "Value", "Id");
                var lotResults = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<LotService>() ?? _lotService).GetLotTransformersByMainIdAsync());
                var lotList = lotResults.ToList();
                lotList.Insert(0, new LotTransformerDto { Id = 0, SerialNumber = "Select One" });
                cmbHVsrno.DataSource = lotList;
                cmbHVsrno.DisplayMember = "SerialNumber";
                cmbHVsrno.ValueMember = "Id";

                Label26_LV.Visible = true;
                cmbTapLV.Visible = true;

                no_of_test = 4;
                if (UtilityClass.IsPlcConnected())
                {
                    string plcIp = UtilityClass.GetConfig("PlcIP");
                    var plcload = new PLCEthernetReadWrite(plcIp, "502");
                    plcload.writeword("40010", 0);
                    plcload.modcom.TCPClose();
                }
                ChkWinding_CheckedChanged(ChkWinding, new EventArgs());
                formloaded = true;
                this.PanelOn = true;
                htable();
                HTLT.Clear();
                HTHT.Clear();

                foreach (Control cnt in PnlSelectTest1.Controls)
                {
                    if (cnt is System.Windows.Forms.CheckBox chk && chk.Checked && htauto.ContainsKey(cnt.TabIndex))
                        HTLT.Add(cnt.TabIndex, htauto[cnt.TabIndex]);
                }

                foreach (Control cnt in PnlHvSelectedTest2.Controls)
                {
                    if (cnt is System.Windows.Forms.CheckBox chk && chk.Checked && htauto.ContainsKey(cnt.TabIndex))
                        HTHT.Add(cnt.TabIndex, htauto[cnt.TabIndex]);
                }

                _insulation = false;
                if (!ChkVoltage.Checked && ChkInsulation.Checked)
                    _insulation = true;

                GlobalState._TestNo1 = 0;
                GlobalState._TestNo2 = 0;

                //timer1.Enabled = true;
                //backgroundWorker1.RunWorkerAsync();

                cmbTime.Text = "60";
                _tblPanel = await _trippingSettingsService.GetCTPanelAsync();

            }
            catch (Exception ex)
            {
            }
        }

        private void SelectTest(MaterialSkin.Controls.MaterialButton selectedButton, string testName)
        {
            // Reset all navigation buttons
            ResetNavigationButtons();

            // Highlight selected button
            selectedButton.NoAccentTextColor = Color.FromArgb(76, 175, 80);
            _selectedTestButton = selectedButton;

            // Load test content (placeholder)
            LoadTestContent(testName);
        }

        private void ResetNavigationButtons()
        {
            var navigationButtons = new[] { btnWindingResistance, btnVoltageRatio, btnInsulationResistance,
                                          btnNoLoadLoss, btnLoadLoss, btnIOVTest, btnHVTest };

            foreach (var btn in navigationButtons)
            {
                btn.NoAccentTextColor = Color.FromArgb(33, 150, 243);
            }
        }

        private void LoadTestContent(string testName)
        {
            // Clear existing content
            //pnlLeft.Controls.Clear();
            //pnlRight.Controls.Clear();

            //Left panel -Test Parameters with Image Selection
            var lblTestTitle = new Label
            {
                Text = $"{testName} - Input Configuration",
                Font = new System.Drawing.Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                Location = new Point(10, 10),
                AutoSize = true
            };
            pnlLeft.Controls.Add(lblTestTitle);



            // Right panel - Results
            var lblResults = new Label
            {
                Text = $"{testName} - Results & Parameters",
                Font = new System.Drawing.Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                Location = new Point(10, 10),
                AutoSize = true
            };
            //pnlRight.Controls.Add(lblResults);           
        }
        private void setLVGridColumns()
        {
            // Match header label fonts to grid DefaultCellStyle font
            var gridFont = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            foreach (Control c in panel1.Controls)
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle) lbl.Font = gridFont;
            foreach (Control c in panel2.Controls)
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle) lbl.Font = gridFont;
            foreach (Control c in panel4.Controls)
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle) lbl.Font = gridFont;

            dgvWindingResistance.Rows.Add();
            dgvWindingResistance.AllowUserToAddRows = false;
            dgvWindingResistance.CellValueChanged += DgvWindingResistance_CellValueChanged;
            int padding = 4;
            dgvWindingResistance.Columns[0].Width = label1.Width - padding;
            dgvWindingResistance.Columns[1].Width = label2.Width;
            dgvWindingResistance.Columns[2].Width = label4.Width;
            dgvWindingResistance.Columns[3].Width = label5.Width;
            dgvWindingResistance.Columns[4].Width = label6.Width;
            dgvWindingResistance.Columns[5].Width = label8.Width;
            dgvWindingResistance.Columns[6].Width = label9.Width;
            dgvWindingResistance.Columns[7].Width = label10.Width;
            dgvWindingResistance.ScrollBars = ScrollBars.None;

            dgvVoltageRatio.Rows.Add();
            dgvVoltageRatio.AllowUserToAddRows = false;
            dgvVoltageRatio.CellValueChanged += DgvVoltageRatio_CellValueChanged;
            dgvVoltageRatio.Columns[0].Width = label12.Width - padding;
            dgvVoltageRatio.Columns[1].Width = label13.Width;
            dgvVoltageRatio.Columns[2].Width = label15.Width;
            dgvVoltageRatio.Columns[3].Width = label16.Width;
            dgvVoltageRatio.Columns[4].Width = lblhvVoltage.Width;
            dgvVoltageRatio.Columns[5].Width = lbllvVoltage.Width;
            dgvVoltageRatio.Columns[6].Width = lblRatio.Width;
            dgvVoltageRatio.ScrollBars = ScrollBars.None;

            dgvInsulationResistance.Rows.Add();
            dgvInsulationResistance.AllowUserToAddRows = false;
            dgvInsulationResistance.Columns[0].Width = label34.Width - padding;
            dgvInsulationResistance.Columns[1].Width = LblLV_E_Volt.Width;
            dgvInsulationResistance.Columns[1].DefaultCellStyle.Format = "0.##";   // HV/E: no trailing ".00" (e.g. 5600.00 → 5600, 0.5 stays 0.5)
            dgvInsulationResistance.Columns[2].Width = LblLV_E_Volt.Width;
            dgvInsulationResistance.Columns[3].Width = label42.Width;
            dgvInsulationResistance.ScrollBars = ScrollBars.None;

        }

        private void setHVGridColumns()
        {
            // Match header label fonts to grid DefaultCellStyle font
            var gridFont = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            foreach (Control c in panel3.Controls)
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle) lbl.Font = gridFont;
            foreach (Control c in panel10.Controls)
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle) lbl.Font = gridFont;
            foreach (Control c in panel5.Controls)
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle) lbl.Font = gridFont;
            foreach (Control c in panel6.Controls)
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle) lbl.Font = gridFont;


            int padding = 2;
            if (dgvHVWindingResistance.Rows.Count == 0)
            {
                dgvHVWindingResistance.Rows.Add();
                dgvHVWindingResistance.AllowUserToAddRows = false;
                dgvHVWindingResistance.Columns[0].Width = label125.Width - padding;  // Tap No.
                dgvHVWindingResistance.Columns[1].Width = label128.Width - padding;  // Temp
                dgvHVWindingResistance.Columns[2].Width = label127.Width - padding;  // 1U-1V
                dgvHVWindingResistance.Columns[3].Width = label131.Width - padding;  // 1V-1W
                dgvHVWindingResistance.Columns[4].Width = label133.Width - padding;  // 1W-1U
                dgvHVWindingResistance.Columns[5].Width = label132.Width - padding;  // 2U-2N
                dgvHVWindingResistance.Columns[6].Width = label124.Width - padding;  // 2V-2N
                dgvHVWindingResistance.Columns[7].Width = label130.Width - padding;  // 2W-2N
            }
            if (dgvHVVoltRatio.Rows.Count == 0)
            {
                dgvHVVoltRatio.Rows.Add();
                dgvHVVoltRatio.AllowUserToAddRows = false;
                dgvHVVoltRatio.Columns[0].Width = label134.Width - padding;
                dgvHVVoltRatio.Columns[1].Width = label138.Width - padding;
                dgvHVVoltRatio.Columns[2].Width = label137.Width - padding;
                dgvHVVoltRatio.Columns[3].Width = label139.Width - padding;
            }
            if (dgvHVIR.Rows.Count == 0)
            {
                dgvHVIR.Rows.Add();
                dgvHVIR.AllowUserToAddRows = false;
                dgvHVIR.Columns[0].Width = label151.Width - padding;  // Winding
                dgvHVIR.Columns[1].Width = label150.Width - padding;  // HV/E
                dgvHVIR.Columns[2].Width = label149.Width - padding;  // LV/E
                dgvHVIR.Columns[3].Width = label143.Width - padding;  // HV/LV
                dgvHVIR.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHVIR.Columns[4].Width = label141.Width - padding;  // Temp
            }
            if (dgvNoloadLoss.Rows.Count == 0)
            {
                dgvNoloadLoss.Rows.Add();
                dgvNoloadLoss.AllowUserToAddRows = false;
                dgvNoloadLoss.Columns[0].Width = label52.Width - padding;
                dgvNoloadLoss.Columns[1].Width = label48.Width - padding;
                dgvNoloadLoss.Columns[2].Width = label51.Width - padding;
                dgvNoloadLoss.Columns[3].Width = label54.Width - padding;
                dgvNoloadLoss.Columns[4].Width = label55.Width - padding;
                dgvNoloadLoss.Columns[5].Width = label57.Width - padding;
                dgvNoloadLoss.Columns[6].Width = label86.Width - padding;
                dgvNoloadLoss.Columns[7].Width = label87.Width - padding;
                dgvNoloadLoss.Columns[8].Width = label88.Width - padding;
                dgvNoloadLoss.Columns[9].Width = label89.Width - padding;
                dgvNoloadLoss.ScrollBars = ScrollBars.Horizontal;
            }
            if (dgvLoadLoss.Rows.Count == 0)
            {
                dgvLoadLoss.Rows.Add();
                dgvLoadLoss.AllowUserToAddRows = false;
                dgvLoadLoss.Columns[0].Width = label65.Width - padding;
                dgvLoadLoss.Columns[1].Width = label96.Width - padding;
                dgvLoadLoss.Columns[2].Width = label95.Width - padding;
                dgvLoadLoss.Columns[3].Width = label94.Width - padding;
                dgvLoadLoss.Columns[4].Width = label93.Width - padding;
                dgvLoadLoss.Columns[5].Width = label91.Width - padding;
                dgvLoadLoss.Columns[6].Width = label68.Width - padding;
                dgvLoadLoss.Columns[7].Width = label60.Width - padding;
                dgvLoadLoss.Columns[8].Width = label59.Width - padding;
                dgvLoadLoss.ScrollBars = ScrollBars.Horizontal;
            }
        }
        private void ImageTile_Selected(object sender, string imageCode)
        {
            // Deselect previous
            if (_selectedImageTile != null)
                _selectedImageTile.SetSelected(false);

            // Select new
            _selectedImageTile = sender as ImageTile;
            _selectedImageTile?.SetSelected(true);

            // Store selected image code
            var selectedCode = imageCode;
        }

        private void SlideTimerRight_Tick(object sender, EventArgs e)
        {
            int step = 3;
            if (_isExpanding)
            {
                if (pnlRightSlider.Width < _targetWidth)
                {
                    pnlRightSlider.Width += step;
                    btnRightSlider.Left = pnlRightSlider.Width;
                }
                else
                {
                    pnlRightSlider.Width = _targetWidth;
                    btnRightSlider.Left = _targetWidth;
                    _slideTimerRight.Stop();
                }
            }
            else
            {
                if (pnlRightSlider.Width > _targetWidth)
                {
                    pnlRightSlider.Width -= step;
                    btnRightSlider.Left = pnlRightSlider.Width;
                }
                else
                {
                    pnlRightSlider.Width = _targetWidth;
                    btnRightSlider.Left = _targetWidth;
                    _slideTimerRight.Stop();
                }
            }
        }

        // Save Methods
        // Dedicated "Discharging ..." banner — orange, centred on the form.
        private Label? _lblDischarging;
        private void ShowDischarging()
        {
            if (_lblDischarging == null)
            {
                _lblDischarging = new Label
                {
                    AutoSize = false,
                    Size = new Size(360, 70),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = "Discharging ...",
                    Visible = false
                };
                this.Controls.Add(_lblDischarging);
            }
            // Set AFTER adding to the form (and on every show): MaterialSkin re-themes labels added
            // directly to a MaterialForm, which overwrote the orange background / white text.
            _lblDischarging.BackColor = Color.FromArgb(249, 115, 22);   // orange
            _lblDischarging.ForeColor = Color.White;
            _lblDischarging.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblDischarging.Location = new Point(
                (ClientSize.Width - _lblDischarging.Width) / 2,
                (ClientSize.Height - _lblDischarging.Height) / 2);
            _lblDischarging.Visible = true;
            _lblDischarging.BringToFront();
        }

        private void ShowLvStatus(string text, Color backColor)
        {
            if (_lblLvStatus == null)
            {
                _lblLvStatus = new Label
                {
                    AutoSize = false,
                    Size = new Size(220, 28),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Visible = false
                };
                pnlLvTests.Controls.Add(_lblLvStatus);
            }
            // Always place the label centred in the gap between panel1 (WR) and panel2 (VR)
            int gapCenterY = (panel1.Bottom + panel2.Top) / 2;
            int centerX = (Math.Min(panel1.Left, panel2.Left) + Math.Max(panel1.Right, panel2.Right)) / 2;
            _lblLvStatus.Location = new Point(
                centerX - _lblLvStatus.Width / 2,
                gapCenterY - _lblLvStatus.Height / 2);

            _lblLvStatus.Text = text;
            _lblLvStatus.BackColor = backColor;
            _lblLvStatus.Visible = true;
            _lblLvStatus.BringToFront();
        }

        private async Task HideLvStatusAsync(int delayMs = 2000)
        {
            await Task.Delay(delayMs);
            if (_lblLvStatus != null) _lblLvStatus.Visible = false;
        }

        private void ShowHvStatus(string text, Color backColor)
        {
            if (_lblHvStatus == null)
            {
                _lblHvStatus = new Label
                {
                    AutoSize = false,
                    Size = new Size(320, 34),
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Visible = false
                };
                pnlHV.Controls.Add(_lblHvStatus);
            }
            // Always place the label centred in the gap between panel5 (NLL) and panel6 (LL)
            int gapCenterY = (panel5.Bottom + panel6.Top) / 2;
            int centerX = (Math.Min(panel5.Left, panel6.Left) + Math.Max(panel5.Right, panel6.Right)) / 2;
            _lblHvStatus.Location = new Point(
                centerX - _lblHvStatus.Width / 2,
                gapCenterY - _lblHvStatus.Height / 2);

            _lblHvStatus.Text = text;
            _lblHvStatus.BackColor = backColor;
            _lblHvStatus.Visible = true;
            _lblHvStatus.BringToFront();
        }

        private void HideHvStatus()
        {
            if (_lblHvStatus != null)
                _lblHvStatus.Visible = false;
        }

        private async Task<bool> CheckFreezeStateAsync(string serialNo)
        {
            try
            {
                return await _context.FreezeData
                    .AnyAsync(f => f.MainId == GlobalState.BulkMainID && f.SrNo == serialNo);
            }
            catch { return false; }
        }

        private void ApplyLvFreezeUI(bool frozen)
        {
            _isFrozenLV = frozen;
            if (frozen)
                MessageBox.Show(
                    $"Serial number '{GlobalState.SerialNo}' is frozen.\nWinding Resistance, Voltage Ratio and Insulation Resistance test data cannot be edited.",
                    "Design Frozen", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvWindingResistance.ReadOnly = frozen;
            dgvVoltageRatio.ReadOnly = frozen;
            dgvInsulationResistance.ReadOnly = frozen;
            btnSave.Enabled = !frozen;
            btnRatioSave.Enabled = !frozen;
            btnSaveIR.Enabled = !frozen;
            btnSelectTest.Enabled = !frozen;
        }

        private void ApplyHvFreezeUI(bool frozen)
        {
            _isFrozenHV = frozen;
            if (frozen)
                MessageBox.Show(
                    $"Serial number '{GlobalState.SerialNo1}' is frozen.\nNo Load Loss, Load Loss, IOVT and HV/LV test data cannot be edited.",
                    "Design Frozen", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvHVWindingResistance.ReadOnly = frozen;
            dgvHVVoltRatio.ReadOnly = frozen;
            dgvHVIR.ReadOnly = frozen;
            dgvNoloadLoss.ReadOnly = frozen;
            dgvLoadLoss.ReadOnly = frozen;
            btnSaveHV.Enabled = !frozen;
            btnSelectTestHv.Enabled = !frozen;
            // btnShifttoLv_Click already blocks the actual transfer-to-LV write when frozen (checks
            // FreezeData directly), but the button itself stayed enabled/clickable — disable it here too
            // so a frozen serial number can't even be sent back to the LV queue in the first place.
            btnShifttoLv.Enabled = !frozen;
        }

        private async Task SaveWindingResistanceTestAsync()
        {
            if (_isFrozenLV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                if (dgvWindingResistance.Rows.Count == 0)
                {
                    ShowLvStatus("No winding resistance data to save.", Color.FromArgb(220, 38, 38));
                    await HideLvStatusAsync();
                    return;
                }

                for (int i = 0; i < dgvWindingResistance.RowCount; i++)
                {
                    double cell2 = double.TryParse(dgvWindingResistance.Rows[i].Cells[1].Value?.ToString(), out var v1) ? v1 : 0;
                    if (cell2 != 0)
                    {
                        double c2 = double.TryParse(dgvWindingResistance.Rows[i].Cells[2].Value?.ToString(), out var v2) ? v2 : 0;
                        double c3 = double.TryParse(dgvWindingResistance.Rows[i].Cells[3].Value?.ToString(), out var v3) ? v3 : 0;
                        double c4 = double.TryParse(dgvWindingResistance.Rows[i].Cells[4].Value?.ToString(), out var v4) ? v4 : 0;
                        double c5 = double.TryParse(dgvWindingResistance.Rows[i].Cells[5].Value?.ToString(), out var v5) ? v5 : 0;
                        double c6 = double.TryParse(dgvWindingResistance.Rows[i].Cells[6].Value?.ToString(), out var v6) ? v6 : 0;
                        double c7 = double.TryParse(dgvWindingResistance.Rows[i].Cells[7].Value?.ToString(), out var v7) ? v7 : 0;
                        //if (Phase_lV == "Single" && (c2 == 0 || c5 == 0))
                        //{
                        //    ShowLvStatus("Enter Resistance Values", Color.FromArgb(220, 38, 38));
                        //    await HideLvStatusAsync();
                        //    return;
                        //}
                        //else if (Phase_lV == "Three" && (c2 == 0 || c3 == 0 || c4 == 0 || c5 == 0 || c6 == 0 || c7 == 0))
                        //{
                        //    ShowLvStatus("Enter Resistance Values", Color.FromArgb(220, 38, 38));
                        //    await HideLvStatusAsync();
                        //    return;
                        //}
                    }
                }

                string result = "Pass";
                for (int i = 0; i < dgvWindingResistance.RowCount; i++)
                {
                    for (int j = 2; j <= 6; j++)
                    {
                        if (Phase_lV == "Single" && j != 2 && j != 5) continue;
                        if (!string.IsNullOrEmpty(dgvWindingResistance.Rows[i].Cells[j].Value?.ToString()))
                            if (dgvWindingResistance.Rows[i].Cells[j].Style.BackColor == Color.Red)
                            {
                                result = "Fail";
                                break;
                            }
                    }
                    if (result == "Fail") break;
                }

                var headers = await _transformerService.GetHeadersForVectorAsync(GlobalState.BulkMainID);
                var headersList = headers.ToList();
                var bulkDetail = await _transformerService.GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber);

                double temp = double.TryParse(dgvWindingResistance.Rows[0].Cells[1].Value?.ToString(), out var t0) ? t0 : 0;
                double hvavg, lvavg;
                if (Phase_lV == "Single")
                {
                    hvavg = double.TryParse(dgvWindingResistance.Rows[0].Cells[2].Value?.ToString(), out var h) ? h : 0;
                    lvavg = double.TryParse(dgvWindingResistance.Rows[0].Cells[5].Value?.ToString(), out var l) ? l : 0;
                }
                else
                {
                    double h2 = double.TryParse(dgvWindingResistance.Rows[0].Cells[2].Value?.ToString(), out var a1) ? a1 : 0;
                    double h3 = double.TryParse(dgvWindingResistance.Rows[0].Cells[3].Value?.ToString(), out var a) ? a : 0;
                    double h4 = double.TryParse(dgvWindingResistance.Rows[0].Cells[4].Value?.ToString(), out var b) ? b : 0;
                    double l5 = double.TryParse(dgvWindingResistance.Rows[0].Cells[5].Value?.ToString(), out var c) ? c : 0;
                    double l6 = double.TryParse(dgvWindingResistance.Rows[0].Cells[6].Value?.ToString(), out var d) ? d : 0;
                    double l7 = double.TryParse(dgvWindingResistance.Rows[0].Cells[7].Value?.ToString(), out var e2) ? e2 : 0;
                    //double l8 = double.TryParse(dgvWindingResistance.Rows[0].Cells[8].Value?.ToString(), out var f) ? f : 0;
                    hvavg = Math.Round((h2 + h3 + h4) / 3, 3);
                    lvavg = Math.Round((l5 + l6 + l7) / 3, 3);
                }

                double metalPrim = bulkDetail?.MetalvalPrim ?? 234.5;
                double metalSec = bulkDetail?.MetalvalSec ?? 234.5;
                double refTemp = bulkDetail?.RefTemp ?? 75.0;
                string windPhConn = (bulkDetail?.WindPhConn ?? "").Trim();
                string primConn = (bulkDetail?.lblPrim ?? "").Trim();
                string secConn = (bulkDetail?.lblSecondary ?? "").Trim();

                // Normalize windPhConn: collapse spaces/dashes so "Ph - Ph", "phtoph", "Ph-Ph"
                // and "Ph-N", "phton", "Ph - N" all resolve to the same canonical token.
                string windPhNorm = windPhConn.Replace(" ", "").Replace("-", "").ToUpperInvariant();
                bool isPhPh = windPhNorm == "PHTOPH" || windPhNorm == "PHPH";
                bool isPhN = windPhNorm == "PHTON" || windPhNorm == "PHN";

                double hv75 = ((metalPrim + refTemp) / (metalPrim + temp)) * hvavg;
                if (Phase_lV == "Single")
                {
                    if (isPhPh) hv75 = Math.Round(hv75 / 2, 4);
                    else if (isPhN) hv75 = Math.Round(hv75, 4);
                    if (primConn.Equals("DELTA", StringComparison.OrdinalIgnoreCase))
                        hv75 = Math.Round(hv75 * 1.5, 4);
                }
                else
                {
                    if (primConn.Equals("DELTA", StringComparison.OrdinalIgnoreCase))
                        hv75 = Math.Round(hv75 * 1.5, 4);
                    else if (primConn.Equals("OPEN DELTA", StringComparison.OrdinalIgnoreCase))
                        hv75 = Math.Round(hv75 * 1.5 * 2, 4);
                    else if (primConn.Contains("STAR", StringComparison.OrdinalIgnoreCase))
                    {
                        if (isPhPh) hv75 = Math.Round(hv75 / 2, 4);
                        else if (isPhN) hv75 = Math.Round(hv75, 4);
                    }
                }

                double lv75 = ((metalSec + refTemp) / (metalSec + temp)) * lvavg;
                if (Phase_lV == "Single")
                {
                    if (isPhPh) lv75 = Math.Round(lv75 / 2, 4);
                    else if (isPhN) lv75 = Math.Round(lv75, 4);
                    if (secConn.Equals("DELTA", StringComparison.OrdinalIgnoreCase))
                        lv75 = Math.Round(lv75 * 1.5, 4);
                }
                else
                {
                    if (secConn.Equals("DELTA", StringComparison.OrdinalIgnoreCase))
                        lv75 = Math.Round(lv75 * 1.5, 4);
                    else if (secConn.Equals("OPEN DELTA", StringComparison.OrdinalIgnoreCase))
                        lv75 = Math.Round(lv75 * 1.5 * 2, 4);
                    else if (secConn.Contains("STAR", StringComparison.OrdinalIgnoreCase))
                    {
                        if (isPhPh) lv75 = Math.Round(lv75 / 2, 4);
                        else if (isPhN) lv75 = Math.Round(lv75, 4);
                    }
                }

                var test = new WindingResistanceTest
                {
                    Id = _savedWindingResistanceId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    Tap = NormalizeTap(dgvWindingResistance.Rows[0].Cells[0].Value?.ToString()),
                    Temperature = (decimal)temp,
                    HV_1U = dgvWindingResistance.Rows[0].Cells[2].Value?.ToString(),
                    HV_1V = dgvWindingResistance.Rows[0].Cells[3].Value?.ToString(),
                    HV_1W = dgvWindingResistance.Rows[0].Cells[4].Value?.ToString(),
                    LV_1U = dgvWindingResistance.Rows[0].Cells[5].Value?.ToString(),
                    LV_1V = dgvWindingResistance.Rows[0].Cells[6].Value?.ToString(),
                    LV_1W = dgvWindingResistance.Rows[0].Cells[7].Value?.ToString(),
                    ResistanceType = "Ohms",
                    HV_Unit = 116, //"Ohms"
                    LV_Unit = 117,// "milliOhms"
                    hvuphaseinput = headersList.Count > 0 ? headersList[0].Header1 : null,
                    hvvphaseinput = headersList.Count > 0 ? headersList[0].Header2 : null,
                    hvwphaseinput = headersList.Count > 0 ? headersList[0].Header3 : null,
                    lvuphaseinput = headersList.Count > 1 ? headersList[1].Header1 : null,
                    lvvphaseinput = headersList.Count > 1 ? headersList[1].Header2 : null,
                    lvwphaseinput = headersList.Count > 1 ? headersList[1].Header3 : null,
                    LV_TestCurrent = GetSelectedId(cmbLvCurrent),
                    HV_TestCurrent = GetSelectedId(cmbHvCurrent),
                    hvavg = hvavg,
                    lvavg = lvavg,
                    hv75 = hv75,
                    lv75 = lv75,
                    Result = result
                };

                ShowLvStatus("Data Saving...", Color.FromArgb(234, 179, 8));
                bool tapChangerActive = !string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE";
                var saved = await _testManager.SaveWindingResistanceAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test, tapChangerActive);
                _savedWindingResistanceId = saved.Id;
                ShowLvStatus("Data Saved Successfully", Color.FromArgb(34, 197, 94));
                await HideLvStatusAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving Winding Resistance Test", ex);
                ShowLvStatus($"Save failed: {ex.Message}", Color.FromArgb(220, 38, 38));
                await HideLvStatusAsync(3000);
            }
            finally { _isSaving = false; }
        }
        private async Task SaveVoltageRatioTestAsync()
        {
            if (_isFrozenLV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                // Build VectorDetected string from VectorGrp
                string vectorDetectedStr = string.Empty;
                //if (!string.IsNullOrEmpty(_vectorGrp))
                //{
                //    if (_vectorGrp == "Ph0") vectorDetectedStr = "Substractive Polarily detected.";
                //    else if (_vectorGrp == "Ph6") vectorDetectedStr = "Additive Polarily detected.";
                //    else vectorDetectedStr = $"Vectorgroup {_vectorGrp} Found & Confirmed.";
                //}

                // txtRevPolarity holds the editable, user-facing copy of this text (defaulted in
                // btnLvStart_Click). Prefer whatever's currently in the textbox — including user
                // edits — and only fall back to the auto-computed string when it's untouched/empty.
                if (!string.IsNullOrEmpty(txtRevPolarity.Text))
                    vectorDetectedStr = txtRevPolarity.Text;

                // Determine result using the same acceptance formula applied during cell validation
                // VB: If ValTolMax >= DgCl.Value And ValTolMin <= DgCl.Value Then Pass Else Fail
                string result = "Pass";
                {
                    for (int i = 0; i < dgvVoltageRatio.RowCount; i++)
                    {
                        int colStart = 1, colEnd = Phase_lV == "Single" ? 1 : 3;
                        for (int j = colStart; j <= colEnd; j++)
                        {
                            string val = dgvVoltageRatio.Rows[i].Cells[j].Value?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(val) && double.TryParse(val, out double measured))
                            {
                                if (!(measured >= _valTolMin && measured <= _valTolMax)) { result = "Fail"; break; }
                            }
                        }
                        if (result == "Fail") break;
                    }
                }

                var headers = await _transformerService.GetHeadersForVectorAsync(GlobalState.BulkMainID);
                var headersList = headers.ToList();

                //var transformer = await DbScopeAsync(sp =>
                //    (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(GlobalState.BulkMainID));

                var test = new VoltageRatioTest
                {
                    Id = _savedVoltageRatioId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    TapNumber = NormalizeTap(dgvVoltageRatio.Rows[0].Cells[0].Value?.ToString()),
                    UV = Convert.ToDecimal(dgvVoltageRatio.Rows[0].Cells[1].Value),
                    VW = Convert.ToDecimal(dgvVoltageRatio.Rows[0].Cells[2].Value),
                    WU = Convert.ToDecimal(dgvVoltageRatio.Rows[0].Cells[3].Value),
                    HVVoltage = decimal.TryParse(dgvVoltageRatio.Rows[0].Cells[4].Value?.ToString(), out var hv) ? hv : 0,
                    LVVoltage = decimal.TryParse(dgvVoltageRatio.Rows[0].Cells[5].Value?.ToString(), out var lv) ? lv : 0,
                    Ratio = decimal.TryParse(dgvVoltageRatio.Rows[0].Cells[6].Value?.ToString(), out var ratio) ? ratio : 0,
                    UPhaseInput = (headersList.Count > 0 ? headersList[0].Header1 : null) ?? string.Empty,
                    VPhaseInput = (headersList.Count > 0 ? headersList[0].Header2 : null) ?? string.Empty,
                    WPhaseInput = (headersList.Count > 0 ? headersList[0].Header3 : null) ?? string.Empty,
                    CalRatio = calratio ?? string.Empty,
                    accCritData = _accCritData,
                    Result = result,
                    VectorDetected = vectorDetectedStr
                };

                ShowLvStatus("Data Saving...", Color.FromArgb(234, 179, 8));
                var saved = await _testManager.SaveVoltageRatioAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedVoltageRatioId = saved.Id;
                ShowLvStatus("Data Saved Successfully", Color.FromArgb(34, 197, 94));
                await HideLvStatusAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving Voltage Ratio Test", ex);
                ShowLvStatus($"Save failed: {ex.Message}", Color.FromArgb(220, 38, 38));
                await HideLvStatusAsync(3000);
            }
            finally { _isSaving = false; }
        }

        private async Task LoadVoltageRatioForTapAsync(string tap)
        {
            if (dgvVoltageRatio.Rows.Count == 0) return;
            try
            {
                var vrTests = (await DbScopeAsync(sp =>
                    sp!.GetRequiredService<TransformerTestService>()
                        .GetVoltageRatioTestsAsync(GlobalState.BulkMainID)))
                    ?.Where(t => t.SerialNumber == _currentSerialNumber)
                    .ToList();

                var vrTest = vrTests?.FirstOrDefault(t => NormalizeTap(t.TapNumber) == NormalizeTap(tap));

                if (vrTest != null)
                {
                    dgvVoltageRatio.Rows[0].Cells[0].Value = vrTest.TapNumber;
                    dgvVoltageRatio.Rows[0].Cells[1].Value = vrTest.UV;
                    dgvVoltageRatio.Rows[0].Cells[2].Value = vrTest.VW;
                    dgvVoltageRatio.Rows[0].Cells[3].Value = vrTest.WU;
                    dgvVoltageRatio.Rows[0].Cells[4].Value = vrTest.HVVoltage;
                    dgvVoltageRatio.Rows[0].Cells[5].Value = vrTest.LVVoltage;
                    dgvVoltageRatio.Rows[0].Cells[6].Value = vrTest.Ratio;
                    txtRevPolarity.Text = vrTest.VectorDetected ?? string.Empty;
                    _savedVoltageRatioId = vrTest.Id;
                }
                else
                {
                    dgvVoltageRatio.Rows[0].Cells[0].Value = tap;
                    txtRevPolarity.Text = string.Empty;
                    for (int c = 1; c <= 6; c++)
                        dgvVoltageRatio.Rows[0].Cells[c].Value = null;
                    _savedVoltageRatioId = 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.LoadVoltageRatioForTapAsync", ex);
            }
        }

        private async Task SaveInsulationTestAsync()
        {
            if (_isFrozenLV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                // Validate: if IRtime != 0 then HVE/LVE/HVLV must not be 0
                for (int i = 0; i < dgvInsulationResistance.RowCount; i++)
                {
                    double irTime = double.TryParse(dgvInsulationResistance.Rows[i].Cells[0].Value?.ToString(), out var t) ? t : 0;
                    if (irTime != 0)
                    {
                        double hve = double.TryParse(dgvInsulationResistance.Rows[i].Cells[1].Value?.ToString(), out var h) ? h : 0;
                        double lve = double.TryParse(dgvInsulationResistance.Rows[i].Cells[2].Value?.ToString(), out var l) ? l : 0;
                        double hvlv = double.TryParse(dgvInsulationResistance.Rows[i].Cells[3].Value?.ToString(), out var v) ? v : 0;
                        //if (hve == 0 || lve == 0 || hvlv == 0)
                        //{
                        //    //ShowLvStatus("Enter IR Values", Color.FromArgb(220, 38, 38));
                        //    //await HideLvStatusAsync();
                        //    return;
                        //}
                    }
                }

                // Determine result from cell back colors
                string result = "Pass";
                for (int i = 0; i < dgvInsulationResistance.RowCount; i++)
                {
                    int colEnd = Phase_lV == "Single" ? 1 : 3;
                    for (int j = 1; j <= colEnd; j++)
                    {
                        if (!string.IsNullOrEmpty(dgvInsulationResistance.Rows[i].Cells[j].Value?.ToString()))
                            if (dgvInsulationResistance.Rows[i].Cells[j].Style.BackColor == Color.Red) { result = "Fail"; break; }
                    }
                    if (result == "Fail") break;
                }

                var test = new InsulationTest
                {
                    Id = _savedInsulationId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    InsulationTime = Convert.ToInt32(dgvInsulationResistance.Rows[0].Cells[0].Value),
                    HVE = Convert.ToDecimal(dgvInsulationResistance.Rows[0].Cells[1].Value),
                    LVE = Convert.ToDecimal(dgvInsulationResistance.Rows[0].Cells[2].Value),
                    HVLV = Convert.ToDecimal(dgvInsulationResistance.Rows[0].Cells[3].Value),
                    Temp = double.TryParse(dgvInsulationResistance.Rows[0].Cells[4].Value?.ToString(), out var irTemp) ? irTemp : (double?)null,
                    HV_E_Volt = LblHV_E_Volt.Text,
                    LV_E_Volt = LblLV_E_Volt.Text,
                    HV_LV_Volt = LblHV_LV_Volt.Text,
                    Result = result
                };

                ShowLvStatus("Data Saving...", Color.FromArgb(234, 179, 8));
                var saved = await _testManager.SaveInsulationAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedInsulationId = saved.Id;
                ShowLvStatus("Data Saved Successfully", Color.FromArgb(34, 197, 94));
                await HideLvStatusAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving Insulation Test", ex);
                ShowLvStatus($"Save failed: {ex.Message}", Color.FromArgb(220, 38, 38));
                await HideLvStatusAsync(3000);
            }
            finally { _isSaving = false; }
        }
        private void ResetSavedTestIds()
        {
            _savedWindingResistanceId = 0;
            _savedVoltageRatioId = 0;
            _savedInsulationId = 0;
            _savedNoLoadLossId = 0;
            _savedLoadLossId = 0;
            _savedInducedOverVoltageId = 0;
            _savedHighVoltageId = 0;
            _currentLotId = 0;
            _currentSerialNumber = string.Empty;
        }

        private void ClearLVGridRows()
        {
            foreach (DataGridViewRow row in dgvWindingResistance.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
            foreach (DataGridViewRow row in dgvVoltageRatio.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
            foreach (DataGridViewRow row in dgvInsulationResistance.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
        }
        private void ClearHVGridRows()
        {
            foreach (DataGridViewRow row in dgvHVWindingResistance.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
            foreach (DataGridViewRow row in dgvHVVoltRatio.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
            foreach (DataGridViewRow row in dgvHVIR.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
            foreach (DataGridViewRow row in dgvNoloadLoss.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
            foreach (DataGridViewRow row in dgvLoadLoss.Rows)
                foreach (DataGridViewCell cell in row.Cells) cell.Value = null;
        }

        private void ClearAllGridRows()
        {
            ClearLVGridRows();
            ClearHVGridRows();
        }

        private async Task Load_LLData()
        {
            try
            {
                bool isThreePhase = Phase_hv != "Single";
                index = 0;
                llcompleted = false;
                PanelOn = true;
                string plcIp = "";
                //PLCEthernetReadWrite plcload;
                if (UtilityClass.IsPlcConnected())
                {
                    plcIp = UtilityClass.GetConfig("PlcIP");

                }
                var plcload = new PLCEthernetReadWrite(plcIp, "502");
                var transformer = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(GlobalState.BulkMainID));
                if (transformer == null) return;

                // Get normal tap
                var voltageVariations = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetVoltageRatioBySerialNoAsync(GlobalState.SerialNo));

                var tapChangerValue = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                        .GetMasterValueById(transformer.TapChanger));

                var root = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                        .GetMasterValueById(transformer.Root ?? 0));

                if (tapChangerValue == "NONE")
                    _Tap_Normal = 0;
                else
                {
                    var normalTap = voltageVariations?.FirstOrDefault(v => Convert.ToInt32(v.VolVariation) == 0);
                    _Tap_Normal = normalTap?.TapNo ?? 0;
                }

                // Get rated voltages at current tap                
                DTRatedVolValue = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetRatedVoltageAsync(GlobalState.BulkMainID, GlobalState._TapNo2, isThreePhase));
                // Get winding resistance at normal tap
                //var testData = await _testManager.LoadTestsByCompositeKeyAsync(
                //    GlobalState.BulkMainID, _currentLotId, _currentSerialNumber);

                //var windResNormalTap = testData.WindingResistanceTests
                //    ?.FirstOrDefault(w => w.Tap == (int)_Tap_Normal);
                //LVavgResNormaltap = (double)(windResNormalTap?.lvavg ?? 0);

                // Validate winding resistance at current tap exists
                var sTap = GlobalState._TapNo2.ToString();
                var windResTapData = await _testManager.GetWindingResistanceByTapWithLotAsync(
                    (int)GlobalState.BulkMainID, _currentLotId, sTap);

                root3 = Convert.ToDouble(1.732);

                double hvRatedKv = 0, lvRatedKv = 0;
                if (DTRatedVolValue != null)
                {
                    hvRatedKv = (DTRatedVolValue.RatedVolP1 ?? 0) / 1000.0;
                    lvRatedKv = (DTRatedVolValue.RatedVolS1 ?? 0) / 1000.0;
                }

                // Calculate rated currents
                double primMva = (double)transformer.KVA;
                double secMva = (double)transformer.SecondaryCurrent;

                if (Phase_hv == "Three")
                {
                    HVratedCurrA = hvRatedKv > 0 ? primMva / (hvRatedKv * Math.Sqrt(3)) : 0;
                    LVratedCurrA = lvRatedKv > 0 ? primMva / (lvRatedKv * Math.Sqrt(3)) : 0;
                }
                else
                {
                    HVratedCurrA = hvRatedKv > 0 ? primMva / hvRatedKv : 0;
                    LVratedCurrA = lvRatedKv > 0 ? primMva / lvRatedKv : 0;
                }


                // Get trip settings
                var tripSettings = (await _trippingSettingsService.GetAllTrippingSettingsAsync()).FirstOrDefault();
                if (tripSettings != null)
                {
                    double llU = double.TryParse(tripSettings.Ll_U_Curr, out var u) ? u : 0;
                    double llV = double.TryParse(tripSettings.Ll_V_Curr, out var v) ? v : 0;
                    double llW = double.TryParse(tripSettings.LL_W_Curr, out var w) ? w : 0;
                    currenttrip_U100 = (HVratedCurrA * llU / 100) + HVratedCurrA;
                    currenttrip_V100 = (HVratedCurrA * llV / 100) + HVratedCurrA;
                    currenttrip_W100 = (HVratedCurrA * llW / 100) + HVratedCurrA;
                    currenttrip_U50 = (HVratedCurrA / 2.0 * llU / 100) + HVratedCurrA / 2.0;
                    currenttrip_V50 = (HVratedCurrA / 2.0 * llV / 100) + HVratedCurrA / 2.0;
                    currenttrip_W50 = (HVratedCurrA / 2.0 * llW / 100) + HVratedCurrA / 2.0;
                }
                //reuired
                if (transformer.CalculationMethod.HasValue)
                    llid = (int)transformer.CalculationMethod;
                else
                    llid = 0;

                if (windResTapData == null)
                {
                    MessageBox.Show("Please Perform Winding Resistance Test");
                    plcload.writeword("40005", 0);
                    //_discharge_HV = false;
                    workcompleted = false;
                    llcompleted = true;
                    return;
                }

                if (transformer.TotalLoss)
                {
                    dgvLoadLoss.RowCount = 2;
                    lbl50.Text = "50%";
                    lbl100.Text = "100%";
                    lbl50.Visible = true;
                    lbl100.Visible = true;
                }
                else
                {
                    dgvLoadLoss.RowCount = 1;
                    lbl50.Text = "100%";
                    lbl100.Text = "";
                    lbl50.Visible = true;
                    lbl100.Visible = true;
                }

                // Fetch MetalVal from METALMASTER using transformer.WindingMaterial
                if (!string.IsNullOrEmpty(_Winding))
                {
                    var metalVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMetalValAsync(_Winding));
                    valmaterial = metalVal;
                }

                // Setup dgvLoadLoss rows
                bool totalLoss = transformer.TotalLoss;
                int rowCount = totalLoss ? 2 : 1;

                dgvLoadLoss.Rows.Clear();
                for (int i = 0; i < rowCount; i++) dgvLoadLoss.Rows.Add();
                dgvLoadLoss.AllowUserToAddRows = false;

                for (int i = 0; i < dgvLoadLoss.RowCount; i++)
                    dgvLoadLoss.Rows[i].Cells[0].Value = i + 1;

                if (Phase_hv == "Single")
                {
                    // Disable I2 (Col 3), I3 (Col 4), W2 (Col 6), W3 (Col 7) for single-phase
                    dgvLoadLoss.Columns[3].ReadOnly = true;
                    dgvLoadLoss.Columns[4].ReadOnly = true;
                    dgvLoadLoss.Columns[6].ReadOnly = true;
                    dgvLoadLoss.Columns[7].ReadOnly = true;
                }

                // Set CTR / PTR
                if (transformer.PTRatioLoadLoss != 0)
                {
                    var ptVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.PTRatioLoadLoss));
                    txtLoadLossptr.Text = ptVal ?? "";
                }
                TxtRating.Text = transformer.Rating.ToString();
                // Tap-specific rated primary voltage (FunVoltageRatio_TAT via GetRatedVoltageAsync,
                // fetched above for GlobalState._TapNo2) instead of the transformer's base/Normal-tap
                // PrimaryVoltage - falls back to PrimaryVoltage when no tap-specific row exists (e.g. NONE tap changer).
                TxtVoltage.Text = DTRatedVolValue?.RatedVolP1?.ToString("0") ?? transformer.PrimaryVoltage.ToString();
                if (transformer.CTRatioLoadLoss != 0)
                {
                    var ctVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.CTRatioLoadLoss));
                    txtLoadLossctr.Text = ctVal ?? "";
                }
                if (PanelOn)
                {
                    // 1. Read Temperature from PLC
                    // Note: plc.ReadWord returns a value; we cast and divide by 100.0 to ensure double precision.
                    double tempTop = Convert.ToDouble(plcload.ReadWord("40026"));
                    double tempBtm = Convert.ToDouble(plcload.ReadWord("40027"));

                    _topOil = tempTop > 0 ? tempTop / 100.0 : 0;
                    _btmOil = tempBtm > 0 ? tempBtm / 100.0 : 0;

                    // 2. Update DataGridView Rows
                    for (int i = 0; i < dgvLoadLoss.Rows.Count; i++)
                    {
                        if (_topOil == 0)
                        {
                            dgvLoadLoss.Rows[i].Cells[0].Value = _btmOil;
                        }
                        else
                        {
                            // Calculating Average Oil Temperature:
                            // Value = (_btmOil + _topOil) / 2
                            dgvLoadLoss.Rows[i].Cells[0].Value = (_btmOil + _topOil) / 2.0;
                        }
                    }

                    // 3. Prepare PLC Data
                    // Retrieve Primary Rated Voltage variation from DB
                    // 3. Prepare PLC Data
                    double primRatedVol5Pct = (double)transformer.PrimaryVoltage * 0.05;
                    plcload.writeword("40031", (int)primRatedVol5Pct);
                    plcload.writeword("40014", (int)(HVratedCurrA * 100.0));
                    plcload.writeword("40005", 4);

                    int plcCTValue = CTRatioLL switch
                    {
                        "5/5" => 8,
                        "10/5" => 16,
                        "20/5" => 32,
                        "40/5" => 64,
                        _ => 0
                    };
                    plcload.writeword("40008", plcCTValue);

                    // 5. Close PLC connection and cleanup
                    plcload.modcom.TCPClose();
                    plcload = null;
                    lblmsg2.Visible = true;
                    lblmsg2.Start = true;
                }
                formloaded = true;
            }
            catch (Exception ex)
            {
                formloaded = true;
                _logger.LogError("TransformerTestingForm.Load_LLData", ex);
            }
        }
        private async Task Load_NLLData()
        {
            nllcompleted = false;
            int count = 0;
            PLCEthernetReadWrite plc = null;
            try
            {
                string plcIp = UtilityClass.GetConfig("PlcIP");
                plc = new PLCEthernetReadWrite(plcIp, "502");
                // CurrentTest1 = "a6";

                formloaded = true;

            recheck:
                var voltageVariations = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetVoltageRatioBySerialNoAsync(GlobalState.SerialNo));

                var tapChangerMasterValue = transformer?.TapChanger != 0
                    ? await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                            .GetMasterValueById(transformer.TapChanger))
                    : "NONE";

                // VB: If Dtmain.Rows(0)("tap_changer") = "NONE" Then _Tap_Normal = 0
                if (tapChangerMasterValue == "NONE")
                {
                    _Tap_Normal = 0;
                }
                else
                {
                    var normalTap = voltageVariations?.FirstOrDefault(v => Convert.ToInt32(v.VolVariation) == 0);
                    _Tap_Normal = normalTap?.TapNo ?? 0;
                }

                var bulkDetail = await _transformerService.GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber);

                if (transformer != null)
                {
                    secRatedVol = Convert.ToDouble(transformer.SecondaryVoltage);

                    var tripSettings = (await _trippingSettingsService.GetAllTrippingSettingsAsync()).FirstOrDefault();

                    if (tripSettings != null)
                    {
                        double nllUVol = double.TryParse(tripSettings.Nll_U_Vol, out var uv) ? uv : 0;
                        double nllVVol = double.TryParse(tripSettings.Nll_V_Vol, out var vv) ? vv : 0;
                        double nllWVol = double.TryParse(tripSettings.Nll_W_Vol, out var wv) ? wv : 0;
                        double nllavgVolt = double.TryParse(tripSettings.NLLAvgVolt, out var avgVolt) ? uv : 0;

                        voltagetrip_U = ((secRatedVol * nllUVol) / 100) + secRatedVol;
                        voltagetrip_V = ((secRatedVol * nllVVol) / 100) + secRatedVol;
                        voltagetrip_W = ((secRatedVol * nllWVol) / 100) + secRatedVol;

                        voltagetrip_AvgVolt = ((secRatedVol * nllavgVolt) / 100) + secRatedVol;

                        // VB: current = (Sec_Ratedcur * 0.02) -- Sec_Ratedcur not in current project, using LVratedCurrA
                        LVratedCurrA = 33;
                        double current = LVratedCurrA * 0.02;

                        double nllUCurr = double.TryParse(tripSettings.Nll_U_Curr, out var uc) ? uc : 0;
                        double nllVCurr = double.TryParse(tripSettings.Nll_V_Curr, out var vc) ? vc : 0;
                        double nllWCurr = double.TryParse(tripSettings.Nll_W_Curr, out var wc) ? wc : 0;

                        Current_U = (current * (nllUCurr / 100)) + current;
                        Current_V = (current * (nllVCurr / 100)) + current;
                        Current_W = (current * (nllWCurr / 100)) + current;
                    }
                    rated_power = secRatedVol;

                    var rootValue = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                            .GetMasterValueById(transformer.Root ?? 0));
                    root3 = Convert.ToDouble(rootValue);

                    if (transformer.Phase != 0)
                    {
                        var phaseValue = await DbScopeAsync(sp =>
                            (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                                .GetMasterValueById(transformer.Phase));
                        Phase_hv = phaseValue;
                    }

                    if (Phase_hv == "Single")
                    {
                        if (dgvNoloadLoss.Columns.Count > 15)
                        {
                            dgvNoloadLoss.Columns[4].ReadOnly = true;
                            dgvNoloadLoss.Columns[5].ReadOnly = true;
                            dgvNoloadLoss.Columns[10].ReadOnly = true;
                            dgvNoloadLoss.Columns[11].ReadOnly = true;
                            dgvNoloadLoss.Columns[14].ReadOnly = true;
                            dgvNoloadLoss.Columns[15].ReadOnly = true;
                        }
                    }

                    index = 0;
                    await LoadHVTestDataAsync();

                    // VB: GetIndex(dgvNoloadLoss, 1) -- GetIndex not found in current project
                    // GetIndex(dgvNoloadLoss, 1);

                    formloaded = true;
                    _discharge_HV = false;

                    if (transformer.CTRatio > 0)
                    {
                        var ctVal = await DbScopeAsync(sp =>
                            (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.CTRatio));
                        txtctr.Text = ctVal;
                    }

                    if (transformer.PTRatio > 0)
                    {
                        var ptVal = await DbScopeAsync(sp =>
                            (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.PTRatio));
                        txtptr.Text = ptVal;
                    }

                    if (PanelOn)
                    {
                        plc.writeword("40013", (int)secRatedVol);

                        string nllct = txtctr.Text;
                        int plcCtValue = nllct == "5/5" ? 1 : nllct == "10/5" ? 2 : nllct == "20/5" ? 4 : transformer.CTRatio;
                        plc.writeword("40008", plcCtValue);

                        lblmsg2.Visible = true;
                        lblmsg2.Start = true;

                        plc.writeword("40005", 1);
                        plc.modcom.TCPClose();
                        plc = null;

                        // VB: ThrdNoload.Start() -- ThrdNoload maps to Thrdload
                        // Thrdload = new Thread(() => TimerPLC_Tick_NLL());
                        // Thrdload.Start();
                    }
                }
                else
                {
                    if (count <= 5)
                    {
                        count++;
                        goto recheck;
                    }
                    else
                    {
                        count = 0;
                        if (plc != null)
                        {
                            plc.writeword("40005", 2);
                            plc.writeword("40005", 0);
                            plc.modcom.TCPClose();
                            plc = null;
                        }

                        nllcompleted = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmBulkNLL - Load_NLLData", ex);

                if (plc != null)
                {
                    try { plc.modcom.TCPClose(); } catch { }
                    plc = null;
                }
            }
        }
        private async Task LoadLVTestDataAsync()
        {
            try
            {
                ClearLVGridRows();
                if (_currentLotId == 0 || string.IsNullOrEmpty(_currentSerialNumber)) return;
                var testData = await _testManager.LoadTestsByCompositeKeyAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber);
                string? tap = ActiveTapFilter == null ? "" : ActiveTapFilter;
                _savedWindingResistanceId = (tap != null
                    ? testData.WindingResistanceTests?.FirstOrDefault(t => NormalizeTap(t.Tap) == NormalizeTap(tap))
                    : testData.WindingResistanceTests?.FirstOrDefault())?.Id ?? 0;
                _savedVoltageRatioId = (tap != null
                    ? testData.VoltageRatioTests?.FirstOrDefault(t => NormalizeTap(t.TapNumber) == NormalizeTap(tap))
                    : testData.VoltageRatioTests?.FirstOrDefault())?.Id ?? 0;
                _savedInsulationId = testData.InsulationTests?.FirstOrDefault()?.Id ?? 0;
                PopulateLVGrids(testData);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading LV test data", ex);
            }
        }

        private async Task LoadHVTestDataAsync()
        {
            try
            {
                ClearHVGridRows();
                if (_currentLotId == 0 || string.IsNullOrEmpty(_currentSerialNumber)) return;
                var testData = await _testManager.LoadTestsByCompositeKeyAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber);
                string? hvTapId = ActiveTapFilterHV == null ? "" : ActiveTapFilterHV;
                _savedWindingResistanceId = (hvTapId != null
                    ? testData.WindingResistanceTests?.FirstOrDefault(t => NormalizeTap(t.Tap) == NormalizeTap(hvTapId))
                    : testData.WindingResistanceTests?.FirstOrDefault())?.Id ?? 0;
                _savedVoltageRatioId = (hvTapId != null
                    ? testData.VoltageRatioTests?.FirstOrDefault(t => NormalizeTap(t.TapNumber) == NormalizeTap(hvTapId))
                    : testData.VoltageRatioTests?.FirstOrDefault())?.Id ?? 0;
                _savedInsulationId = testData.InsulationTests?.FirstOrDefault()?.Id ?? 0;
                _savedNoLoadLossId = testData.NoLoadLossTests?.FirstOrDefault()?.Id ?? 0;
                // SaveHVLoadLossAsync reuses this Id only for its k==0 row, which is saved with
                // Percentage50_100 = (transformer.TotalLoss ? 0 : 1) — match that here too, or
                // this can grab the *other* percentage row's Id (same tap, different row) and
                // hand it to AddAsync as a stale/foreign Id when the actual k==0 row doesn't
                // exist yet, which EF rejects since that Id is already tracked from the load above.
                int loadLossPercentageForSavedId = (transformer?.TotalLoss == true) ? 0 : 1;
                _savedLoadLossId = (hvTapId != null
                    ? testData.LoadLossTests?.FirstOrDefault(t => NormalizeTap(t.Tap?.ToString()) == NormalizeTap(hvTapId)
                                                                 && t.Percentage50_100 == loadLossPercentageForSavedId)
                    : testData.LoadLossTests?.FirstOrDefault(t => t.Percentage50_100 == loadLossPercentageForSavedId))?.Id ?? 0;
                _savedInducedOverVoltageId = testData.InducedOverVoltageTests?.FirstOrDefault()?.Id ?? 0;
                _savedHighVoltageId = testData.HighVoltageTests?.FirstOrDefault()?.Id ?? 0;

                // Fetch NoLoadLoss records by composite key for page load
                var nllTests = await DbScopeAsync(sp =>
                    (_testManager).GetNoLoadLossTestsAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber));
                var nllTest = nllTests?.FirstOrDefault();
                if (nllTest != null)
                {
                    _savedNoLoadLossId = nllTest.Id;
                    _losses = (double)nllTest.Losses;
                    testData.NoLoadLossTests = nllTests;
                }

                await PopulateHVGrids(testData);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading HV test data", ex);
            }
        }

        private async Task LoadAllTestDataAsync()
        {
            try
            {
                ClearAllGridRows();
                if (_currentLotId == 0 || string.IsNullOrEmpty(_currentSerialNumber)) return;
                var testData = await _testManager.LoadTestsByCompositeKeyAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber);
                string? tapAll = ActiveTapFilter;
                string? hvTapAll = ActiveTapFilterHV;
                _savedWindingResistanceId = (tapAll != null
                    ? testData.WindingResistanceTests?.FirstOrDefault(t => NormalizeTap(t.Tap) == NormalizeTap(tapAll))
                    : testData.WindingResistanceTests?.FirstOrDefault())?.Id ?? 0;
                _savedVoltageRatioId = (tapAll != null
                    ? testData.VoltageRatioTests?.FirstOrDefault(t => NormalizeTap(t.TapNumber) == NormalizeTap(tapAll))
                    : testData.VoltageRatioTests?.FirstOrDefault())?.Id ?? 0;
                _savedInsulationId = testData.InsulationTests?.FirstOrDefault()?.Id ?? 0;
                _savedNoLoadLossId = testData.NoLoadLossTests?.FirstOrDefault()?.Id ?? 0;
                // See matching comment in LoadHVTestDataAsync — must match on Percentage50_100 too,
                // or this can hand SaveHVLoadLossAsync's k==0 row a foreign/stale Id from the other
                // percentage's row at the same tap.
                int loadLossPercentageForSavedIdAll = (transformer?.TotalLoss == true) ? 0 : 1;
                _savedLoadLossId = (hvTapAll != null
                    ? testData.LoadLossTests?.FirstOrDefault(t => NormalizeTap(t.Tap?.ToString()) == NormalizeTap(hvTapAll)
                                                                 && t.Percentage50_100 == loadLossPercentageForSavedIdAll)
                    : testData.LoadLossTests?.FirstOrDefault(t => t.Percentage50_100 == loadLossPercentageForSavedIdAll))?.Id ?? 0;
                _savedInducedOverVoltageId = testData.InducedOverVoltageTests?.FirstOrDefault()?.Id ?? 0;
                _savedHighVoltageId = testData.HighVoltageTests?.FirstOrDefault()?.Id ?? 0;
                await PopulateFormWithTestData(testData);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading test data", ex);
            }
        }

        private async Task PopulateFormWithTestData(TestData testData)
        {
            PopulateLVGrids(testData);
            await PopulateHVGrids(testData);
        }

        // Returns the LV tap filter when a tap changer is active, otherwise null.
        private string? ActiveTapFilter =>
            (!string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE" && !string.IsNullOrEmpty(cmbTapLV.Text))
                ? cmbTapLV.Text : "";

        // Returns the HV tap filter when a tap changer is active, otherwise null.
        private string? ActiveTapFilterHV =>
            (!string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE" && !string.IsNullOrEmpty(CmbTapHV.Text))
                ? CmbTapHV.Text : "";

        // "-", "0", and "N (NOR)" all represent the neutral/no-tap or normal tap; normalize to a clean numeric string.
        private static string NormalizeTap(string? tap)
        {
            if (string.IsNullOrWhiteSpace(tap)) return "0";
            string t = tap.Trim().Replace("(NOR)", "").Trim();
            return (t == "-" || t == "") ? "0" : t;
        }

        private void PopulateLVGrids(TestData testData)
        {
            string? tap = ActiveTapFilter == null ? "" : ActiveTapFilter;

            // ── Winding Resistance ────────────────────────────────────────────
            // Tap "3" (a.k.a. "3(NOR)") is the normal tap — it's the only row where LV
            // readings are actually recorded. Every other tap only ever records its own
            // HV readings, so its LV cells must always be pulled from the Tap 3 row —
            // not from "any other saved tap" — and that pull must happen whether or not
            // a record already exists for the current tap (previously, once a record
            // existed for a non-normal tap, the LV-from-Tap-3 pull was skipped entirely).
            bool isNormalTap = tap == null || NormalizeTap(tap) == "3";

            var wrTest = tap != null
                ? testData.WindingResistanceTests?.FirstOrDefault(t => NormalizeTap(t.Tap) == NormalizeTap(tap))
                : testData.WindingResistanceTests?.FirstOrDefault();

            // If Tap 3 hasn't been saved yet (e.g. user started acquiring data on Tap 1),
            // this is null and the LV cells are simply left blank until Tap 3 exists.
            var tap3Test = isNormalTap
                ? wrTest
                : testData.WindingResistanceTests?.FirstOrDefault();

            if (dgvWindingResistance.Rows.Count > 0)
            {
                dgvWindingResistance.Rows[0].Cells[0].Value = wrTest?.Tap ?? tap;
                dgvWindingResistance.Rows[0].Cells[1].Value = wrTest?.Temperature;
                dgvWindingResistance.Rows[0].Cells[2].Value = wrTest?.HV_1U;
                dgvWindingResistance.Rows[0].Cells[3].Value = wrTest?.HV_1V;
                dgvWindingResistance.Rows[0].Cells[4].Value = wrTest?.HV_1W;
                dgvWindingResistance.Rows[0].Cells[5].Value = tap3Test?.LV_1U;
                dgvWindingResistance.Rows[0].Cells[6].Value = tap3Test?.LV_1V;
                dgvWindingResistance.Rows[0].Cells[7].Value = tap3Test?.LV_1W;
                ApplyHvWindingColors(0);
            }

            // ── Voltage Ratio ─────────────────────────────────────────────────
            var vrTest = tap != null
                ? testData.VoltageRatioTests?.FirstOrDefault(t => NormalizeTap(t.TapNumber) == NormalizeTap(tap))
                : testData.VoltageRatioTests?.FirstOrDefault();

            if (vrTest != null && dgvVoltageRatio.Rows.Count > 0)
            {
                dgvVoltageRatio.Rows[0].Cells[0].Value = vrTest.TapNumber;
                dgvVoltageRatio.Rows[0].Cells[1].Value = vrTest.UV;
                dgvVoltageRatio.Rows[0].Cells[2].Value = vrTest.VW;
                dgvVoltageRatio.Rows[0].Cells[3].Value = vrTest.WU;
                dgvVoltageRatio.Rows[0].Cells[4].Value = vrTest.HVVoltage;
                dgvVoltageRatio.Rows[0].Cells[5].Value = vrTest.LVVoltage;
                dgvVoltageRatio.Rows[0].Cells[6].Value = vrTest.Ratio;
            }
            else if (tap != null && dgvVoltageRatio.Rows.Count > 0)
            {
                dgvVoltageRatio.Rows[0].Cells[0].Value = tap;
            }

            if (testData.InsulationTests?.Any() == true && dgvInsulationResistance.Rows.Count > 0)
            {
                var insulationTest = testData.InsulationTests.First();
                dgvInsulationResistance.Rows[0].Cells[0].Value = insulationTest.InsulationTime;
                dgvInsulationResistance.Rows[0].Cells[1].Value = insulationTest.HVE;
                dgvInsulationResistance.Rows[0].Cells[2].Value = insulationTest.LVE;
                dgvInsulationResistance.Rows[0].Cells[3].Value = insulationTest.HVLV;
                dgvInsulationResistance.Rows[0].Cells[4].Value = insulationTest.Temp;
            }
        }

        private async Task PopulateHVGrids(TestData testData)
        {
            string? hvTap = ActiveTapFilterHV == null ? "" : ActiveTapFilterHV;

            // Winding Resistance — filter by current HV tap when tap changer is active
            var windingTest = hvTap != null
                ? testData.WindingResistanceTests?.FirstOrDefault(t => NormalizeTap(t.Tap) == NormalizeTap(hvTap))
                : testData.WindingResistanceTests?.FirstOrDefault();
            if (windingTest != null && dgvHVWindingResistance.Rows.Count > 0)
            {
                dgvHVWindingResistance.Rows[0].Cells[0].Value = windingTest.Tap;
                dgvHVWindingResistance.Rows[0].Cells[1].Value = windingTest.Temperature;
                dgvHVWindingResistance.Rows[0].Cells[2].Value = windingTest.HV_1U;
                dgvHVWindingResistance.Rows[0].Cells[3].Value = windingTest.HV_1V;
                dgvHVWindingResistance.Rows[0].Cells[4].Value = windingTest.HV_1W;
                dgvHVWindingResistance.Rows[0].Cells[5].Value = windingTest.LV_1U;
                dgvHVWindingResistance.Rows[0].Cells[6].Value = windingTest.LV_1V;
                dgvHVWindingResistance.Rows[0].Cells[7].Value = windingTest.LV_1W;
            }

            // Voltage Ratio — filter by current HV tap when tap changer is active
            var voltageTest = hvTap != null
                ? testData.VoltageRatioTests?.FirstOrDefault(t => NormalizeTap(t.TapNumber) == NormalizeTap(hvTap))
                : testData.VoltageRatioTests?.FirstOrDefault();
            if (voltageTest != null && dgvHVVoltRatio.Rows.Count > 0)
            {
                dgvHVVoltRatio.Rows[0].Cells[0].Value = voltageTest.TapNumber;
                dgvHVVoltRatio.Rows[0].Cells[1].Value = voltageTest.UV;
                dgvHVVoltRatio.Rows[0].Cells[2].Value = voltageTest.VW;
                dgvHVVoltRatio.Rows[0].Cells[3].Value = voltageTest.WU;
            }

            // Insulation Resistance — not tap-dependent, always use first record
            if (testData.InsulationTests?.Any() == true)
            {
                var insulationTest = testData.InsulationTests.First();
                if (dgvHVIR.Rows.Count > 0)
                {
                    dgvHVIR.Rows[0].Cells[0].Value = insulationTest.InsulationTime;
                    dgvHVIR.Rows[0].Cells[1].Value = insulationTest.HVE;
                    dgvHVIR.Rows[0].Cells[2].Value = insulationTest.LVE;
                    dgvHVIR.Rows[0].Cells[3].Value = insulationTest.HVLV;
                    dgvHVIR.Rows[0].Cells[4].Value = insulationTest.Temp;
                }
            }

            if (testData.NoLoadLossTests?.Any() == true)
            {
                var noLoadTest = testData.NoLoadLossTests.First();
                // Input/config fields always restored regardless of re-test
                int? nllPtrId = noLoadTest.PTRatio ?? (this.transformer?.PTRatio);
                if (nllPtrId.HasValue && nllPtrId.Value != 0)
                {
                    var ptVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(nllPtrId.Value));
                    txtptr.Text = ptVal;
                }
                int? nllCtrId = noLoadTest.CTRatio ?? (this.transformer?.CTRatio);
                if (nllCtrId.HasValue && nllCtrId.Value != 0)
                {
                    var ctVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(nllCtrId.Value));
                    txtctr.Text = ctVal;
                }
                txtTapNo.Text = noLoadTest.TapNo?.ToString();
                txtFrequency.Text = noLoadTest.Frequency.HasValue
                    ? noLoadTest.Frequency.Value.ToString("0.##")
                    : this.transformer?.Frequency.ToString();
                // Device measurement grid: clear for re-test, restore otherwise
                if (chkNoLoadLoss.Checked)
                {
                    foreach (DataGridViewRow row in dgvNoloadLoss.Rows)
                        foreach (DataGridViewCell cell in row.Cells)
                            cell.Value = null;
                }
                else if (dgvNoloadLoss.Rows.Count > 0)
                {
                    var row = dgvNoloadLoss.Rows[0];
                    row.Cells[0].Value = noLoadTest.Vms;
                    row.Cells[1].Value = noLoadTest.VMean;
                    row.Cells[2].Value = noLoadTest.I1;
                    row.Cells[3].Value = noLoadTest.I2;
                    row.Cells[4].Value = noLoadTest.I3;
                    row.Cells[5].Value = noLoadTest.IAvg;
                    row.Cells[6].Value = noLoadTest.W1;
                    row.Cells[7].Value = noLoadTest.W2;
                    row.Cells[8].Value = noLoadTest.W3;
                    row.Cells[9].Value = noLoadTest.Losses;
                    row.Cells[10].Value = noLoadTest.CurrentInput1;
                    row.Cells[11].Value = noLoadTest.CurrentInput2;
                    row.Cells[12].Value = noLoadTest.Volts;
                    row.Cells[13].Value = noLoadTest.Current100Phase1;
                    row.Cells[14].Value = noLoadTest.Current100Phase2;
                    row.Cells[15].Value = noLoadTest.Current100Phase3;
                    row.Cells[16].Value = noLoadTest.PCorr;
                }
            }

            if (testData.LoadLossTests?.Any() == true)
            {
                var loadTest = hvTap != null
                    ? testData.LoadLossTests.FirstOrDefault(t => t.Tap?.ToString() == hvTap)
                    : testData.LoadLossTests.First();
                if (loadTest == null)
                {
                    txtLoadLossTap.Text = hvTap;
                    goto skipLoadLoss;
                }
                // Input/config fields always restored regardless of re-test
                int? llPtrId = loadTest.PTRatio ?? (this.transformer?.PTRatioLoadLoss != 0 ? (int?)this.transformer.PTRatioLoadLoss : null);
                if (llPtrId.HasValue && llPtrId.Value != 0)
                {
                    var ptVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(llPtrId.Value));
                    txtLoadLossptr.Text = ptVal;
                }
                TxtRating.Text = this.transformer?.Rating.ToString() ?? "";
                // Tap-specific rated primary voltage (FunVoltageRatio_TAT via GetRatedVoltageAsync)
                // for the tap this saved Load Loss row belongs to, instead of the transformer's
                // base/Normal-tap PrimaryVoltage - falls back when no tap-specific row exists.
                double llRowTapNo = double.TryParse(loadTest.Tap?.ToString(), out var parsedLlTap) ? parsedLlTap : (double)GlobalState._TapNo2;
                bool isThreePhaseLL = Phase_hv != "Single";
                var ratedVolForLlTap = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetRatedVoltageAsync(GlobalState.BulkMainID, llRowTapNo, isThreePhaseLL));
                TxtVoltage.Text = ratedVolForLlTap?.RatedVolP1?.ToString("0") ?? this.transformer?.PrimaryVoltage.ToString() ?? "";
                int? llCtrId = loadTest.CTRatio ?? (this.transformer?.CTRatioLoadLoss != 0 ? (int?)this.transformer.CTRatioLoadLoss : null);
                if (llCtrId.HasValue && llCtrId.Value != 0)
                {
                    var ctVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(llCtrId.Value));
                    txtLoadLossctr.Text = ctVal;
                }
                txtLoadLossTap.Text = loadTest.Tap?.ToString();
                txtLoadLossFreq.Text = loadTest.Freq?.ToString();
                // Device measurement grid: clear for re-test, restore otherwise
                if (chkll.Checked)
                {
                    foreach (DataGridViewRow row in dgvLoadLoss.Rows)
                        foreach (DataGridViewCell cell in row.Cells)
                            cell.Value = null;
                }
                else if (dgvLoadLoss.Rows.Count > 0)
                {
                    var loadTest50 = hvTap != null
                        ? testData.LoadLossTests.FirstOrDefault(t => t.Tap?.ToString() == hvTap && t.Percentage50_100 == 0)
                        : testData.LoadLossTests.FirstOrDefault(t => t.Percentage50_100 == 0);
                    loadTest50 ??= loadTest;

                    void FillRow(DataGridViewRow r, LoadLossTest lt)
                    {
                        r.Cells[0].Value = lt.Temprature;
                        r.Cells[1].Value = lt.V;
                        r.Cells[2].Value = lt.I1;
                        r.Cells[3].Value = lt.I2;
                        r.Cells[4].Value = lt.I3;
                        r.Cells[5].Value = lt.W1;
                        r.Cells[6].Value = lt.W2;
                        r.Cells[7].Value = lt.W3;
                    }

                    if (loadTest50 != null)
                        FillRow(dgvLoadLoss.Rows[0], loadTest50);

                    if (dgvLoadLoss.Rows.Count > 1)
                    {
                        var loadTest100 = hvTap != null
                            ? testData.LoadLossTests.FirstOrDefault(t => t.Tap?.ToString() == hvTap && t.Percentage50_100 == 1)
                            : testData.LoadLossTests.FirstOrDefault(t => t.Percentage50_100 == 1);
                        if (loadTest100 != null)
                            FillRow(dgvLoadLoss.Rows[1], loadTest100);
                    }
                }
            }
        skipLoadLoss:

            if (testData.InducedOverVoltageTests?.Any() == true)
            {
                // All IOV fields are user inputs — always restore, nothing to clear
                var inducedTest = testData.InducedOverVoltageTests.First();
                txtInducedFreq.Text = inducedTest.Frequency?.ToString();
                txtInducedTime.Text = inducedTest.Time?.ToString();
                int? iovtCtrId = inducedTest.CTRatio ?? (this.transformer?.CTRatioIOVT != 0 ? (int?)this.transformer.CTRatioIOVT : null);
                if (iovtCtrId.HasValue && iovtCtrId.Value != 0)
                {
                    var ctVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(iovtCtrId.Value));
                    txtinducedctr.Text = ctVal;
                }
                int? iovtPtrId = inducedTest.PTRatio ?? (this.transformer?.PTRatioIOVT != 0 ? (int?)this.transformer.PTRatioIOVT : null);
                if (iovtPtrId.HasValue && iovtPtrId.Value != 0)
                {
                    var ptVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(iovtPtrId.Value));
                    txtinducedptr.Text = ptVal;
                }
                txtInducedVoltage.Text = inducedTest.AppliedVoltage;
            }

            if (testData.HighVoltageTests?.Any() == true)
            {
                var firstHv = testData.HighVoltageTests.First();
                // Clear for re-test; restore saved remarks otherwise
                TxtHV.Text = ChkHV.Checked ? string.Empty : firstHv.Remarks;
                TxtLV.Text = chkLV.Checked ? string.Empty : firstHv.LVRemarks;
            }
        }
        private void SlideTimer_Tick(object sender, EventArgs e)
        {
            int step = 3;
            if (_isExpanding)
            {
                if (pnlLeftSlider.Width < _targetWidth)
                {
                    pnlLeftSlider.Width += step;
                    btnToggleSplitter.Left = pnlLeftSlider.Width;
                }
                else
                {
                    pnlLeftSlider.Width = _targetWidth;
                    btnToggleSplitter.Left = _targetWidth;
                    _slideTimer.Stop();
                }
            }
            else
            {
                if (pnlLeftSlider.Width > _targetWidth)
                {
                    pnlLeftSlider.Width -= step;
                    btnToggleSplitter.Left = pnlLeftSlider.Width;
                }
                else
                {
                    pnlLeftSlider.Width = _targetWidth;
                    btnToggleSplitter.Left = _targetWidth;
                    _slideTimer.Stop();
                }
            }
        }

        private void BtnToggleSplitter_Click(object sender, EventArgs e)
        {
            if (pnlLeftSlider.Width > 50)
            {
                _targetWidth = 0;
                _isExpanding = false;
                btnToggleSplitter.Text = "▶";
            }
            else
            {
                _targetWidth = 108;
                _isExpanding = true;
                btnToggleSplitter.Text = "◀";
            }
            _slideTimer.Start();
        }

        private void BtnRightSlider_Click(object sender, EventArgs e)
        {
            if (pnlRightSlider.Width > 50)
            {
                _targetWidth = 0;
                _isExpanding = false;
                btnRightSlider.Text = "▶";
            }
            else
            {
                _targetWidth = 108;
                _isExpanding = true;
                btnRightSlider.Text = "◀";
            }
            _slideTimerRight.Start();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void CmbManufacturer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cmbLotNo.SelectedIndexChanged -= cmbLotNo_SelectedIndexChanged;
                if (_selectedManufacturer == null || _selectedManufacturer.Id == 0)
                {
                    return;
                }

                int mainId = _selectedManufacturer.Id;
                GlobalState.BulkMainID = mainId;
                LoadPhaseAndRatedVoltageAsync();
                // Hide test panels
                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = false;
                pnlTestParameter.Visible = false;
                pnlSelectTest.Visible = false;

                // Clear list views
                pnlLeftSlider.Items.Clear();
                pnlRightSlider.Items.Clear();

                // Set global state
                GlobalState.BulkMainID = mainId;
                MainID = mainId;

                // Reset saved IDs and reload test data for the new MainID
                ResetSavedTestIds();
                //await LoadAllTestDataAsync();

                // Fetch transformer data
                var transformer = await DbScopeAsync(sp => (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(mainId));
                if (transformer == null)
                {
                    MessageBox.Show("Please, Select a Customer", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Clear and populate lot numbers
                await LoadLotsForManufacturerAsync(mainId);

                // Set phase information
                if (transformer.Phase != 0)
                {
                    var phaseValue = await DbScopeAsync(sp => (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.Phase));
                    Phase_lV = phaseValue;
                    Phase_hv = phaseValue;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in CmbManufacturer_SelectedIndexChanged", ex);
            }
        }

        // Re-binds cmbLotNo from the DB for the given manufacturer and, if a lot ends up
        // selected, fires the selection-changed handler so the slider lists populate.
        // Shared by CmbManufacturer_SelectedIndexChanged and BtnGenerateLot_Click (the latter
        // so lots created in FrmLot show up without having to reopen this form).
        private async Task LoadLotsForManufacturerAsync(int mainId)
        {
            cmbLotNo.SelectedIndexChanged -= cmbLotNo_SelectedIndexChanged;
            try
            {
                cmbLotNo.DataSource = null;
                var lots = await DbScopeAsync(sp => (sp?.GetRequiredService<LotService>() ?? _lotService).GetByMainIdAsync(mainId));
                var dataSource = lots
                                .Where(l => !string.IsNullOrEmpty(l.LotName))
                                .Select(l => new { l.Id, l.LotName }).ToList();

                cmbLotNo.DataSource = dataSource;
                cmbLotNo.DisplayMember = "LotName";
                cmbLotNo.ValueMember = "Id";
            }
            finally
            {
                cmbLotNo.SelectedIndexChanged += cmbLotNo_SelectedIndexChanged;
            }

            // DataSource binding above auto-selects the first lot, but since the handler
            // was detached at that point, the slider lists never got populated for it.
            if (cmbLotNo.SelectedIndex >= 0)
                cmbLotNo_SelectedIndexChanged(cmbLotNo, EventArgs.Empty);
        }

        private async void BtnGenerateLot_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedManufacturer == null || _selectedManufacturer.Id == 0)
                {
                    MessageBox.Show("Select Customer", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtManufacturer.Focus();
                    return;
                }

                var frmLot = new FrmLot(_lotService, _logger);
                frmLot.StartPosition = FormStartPosition.CenterScreen;
                frmLot.Size = new Size(1495, 1074);
                frmLot.ShowDialog(this);

                // Refresh cmbLotNo in case a new lot was created/saved in FrmLot.
                await LoadLotsForManufacturerAsync(_selectedManufacturer.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error opening Lot form", ex);
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                var scope = _scopeFactory?.CreateScope();
                var sp = scope?.ServiceProvider;

                var reportDataService = sp?.GetRequiredService<ReportDataService>()
                    ?? new ReportDataService(_logger, sp?.GetRequiredService<ReportServiceRepository>());

                var frm = new FrmReportSelection(
                    sp?.GetRequiredService<TransformerService>() ?? _transformerService,
                    sp?.GetRequiredService<LotService>() ?? _lotService,
                    reportDataService,
                    sp?.GetRequiredService<ITemperatureRiseTestRepository>()!,
                    _logger,
                    _scopeFactory);

                frm.ShowDialog(this);
                scope?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error opening report selection", ex);
            }
        }

        private async void cmbLotNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GlobalState.BulkMainID = _selectedManufacturer?.Id ?? 0;
                int selectedLotId = Convert.ToInt32(cmbLotNo.SelectedValue);
                int selectedMainId = _selectedManufacturer?.Id ?? 0;

                // Reset serial context when lot changes
                _savedWindingResistanceId = 0;
                _savedVoltageRatioId = 0;
                _savedInsulationId = 0;
                _savedNoLoadLossId = 0;
                _savedLoadLossId = 0;
                _savedInducedOverVoltageId = 0;
                _savedHighVoltageId = 0;
                _currentLotId = selectedLotId;
                _currentSerialNumber = string.Empty;
                ClearAllGridRows();

                var lot = await DbScopeAsync(sp => (sp?.GetRequiredService<LotService>() ?? _lotService).GetByIdAsync(selectedLotId));
                if (lot == null)
                    return;

                var lotTransformers = await DbScopeAsync(sp => (sp?.GetRequiredService<LotService>() ?? _lotService).GetLotTransformersAsync(selectedLotId));
                var incompleteTransformers = lotTransformers.Where(lt => !lt.IsCompleted && lt.LotNumber == lot.LotName);

                var completeTransformers = lotTransformers.Where(lt => lt.IsCompleted && lt.LotNumber == lot.LotName);
                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = false;
                pnlSelectTest.Visible = false;
                pnlTestParameter.Visible = false;

                pnlLeftSlider.Items.Clear();
                pnlRightSlider.Items.Clear();

                foreach (var transformer in incompleteTransformers)
                {
                    pnlLeftSlider.Items.Add(transformer.SerialNumber, 0);
                }
                foreach (var transformer in completeTransformers)
                {
                    pnlRightSlider.Items.Add(transformer.SerialNumber, 0);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in cmbLotNo_SelectedIndexChanged", ex);
            }
        }

        private void btnTestingParameter_Click(object sender, EventArgs e)
        {
            pnlTestParameter.Visible = true;
            pnlTestParameter.BringToFront();
        }

        private void btnSelectTest_Click(object sender, EventArgs e)
        {
            pnlSelectTest.Visible = true;
            pnlSelectTest.BringToFront();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                HTLT.Clear();

                // 1. Filter and Add selected tests to the SortedList
                foreach (Control cnt in PnlSelectTest1.Controls)
                {
                    if (cnt is System.Windows.Forms.CheckBox chk && chk.Checked)
                    {
                        if (chk.Name != "ChkVector")
                        {
                            HTLT.Add(chk.TabIndex, (DataGridView)GlobalState.htauto[chk.TabIndex]);
                        }
                    }
                }

                // 2. Set Test Flags
                vect_group = ChkVector.Checked;
                GlobalState._TestNo1 = 0;
                pnlSelectTest.Visible = false;
                _insulation = false;
                pnlStartLVTest.Visible = true;
                // Logical check for insulation test
                if (!ChkVoltage.Checked && ChkInsulation.Checked)
                {
                    _insulation = true;
                }
                if (!PanelOn)
                {
                    pnlLvTests.Visible = false;
                    pnlStartLVTest.Visible = true;
                }

                // Write selected LV tap value into the first column of both test grids
                string lvTapVal = !string.IsNullOrEmpty(cmbTapLV.Text)
                    ? cmbTapLV.Text
                    : (GlobalState._TapNo1 > 0 ? GlobalState._TapNo1.ToString() : string.Empty);
                if (!string.IsNullOrEmpty(lvTapVal))
                {
                    if (dgvWindingResistance.Rows.Count > 0)
                        dgvWindingResistance.Rows[0].Cells[0].Value = lvTapVal;
                    if (dgvVoltageRatio.Rows.Count > 0)
                        dgvVoltageRatio.Rows[0].Cells[0].Value = lvTapVal;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cmbHvCurrent.Text))
                {
                    cmbHvCurrent.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cmbLvCurrent.Text))
                {
                    cmbLvCurrent.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtHVResis.Text))
                {
                    txtHVResis.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtLVResis.Text))
                {
                    txtLVResis.Focus();
                    return;
                }

                var transformer = await _transformerService.GetByIdAsync(GlobalState.BulkMainID);
                if (transformer != null)
                {
                    transformer.HV_1U = txtHVResis.Text;
                    transformer.HV_1V = txtHVResis.Text;
                    transformer.HV_1W = txtHVResis.Text;
                    transformer.LV_1U = txtLVResis.Text;
                    transformer.LV_1V = txtLVResis.Text;
                    transformer.LV_1W = txtLVResis.Text;
                    transformer.HV_TestCurrent = GetSelectedId(cmbHvCurrent);
                    transformer.LV_TestCurrent = GetSelectedId(cmbLvCurrent);
                    transformer.HvtoE = GetSelectedId(cmb_prim_e);
                    transformer.LVtoE = GetSelectedId(Cmb_sec_e);
                    transformer.HVtoLV = GetSelectedId(cmb_prim_sec);
                    transformer.AcceptanceTolerence = txtTolerence.Text;
                    transformer.InsulationTime = GetSelectedId(cmbTime);

                    await _transformerService.UpdateAsync(transformer);
                }

                pnlTestParameter.Visible = false;
                pnlSelectTest.Visible = true;
                //ChkVector.Checked = false;
            }
            catch (Exception ex)
            {
            }
        }

        // HV Panel Save Methods
        private async Task SaveHVNoLoadLossAsync()
        {
            if (_isFrozenHV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                string ptrText = "", ctrText = "", tapNoText = "", freqText = "";
                string[] nllCells = new string[17];
                if (InvokeRequired)
                {
                    this.Invoke((Action)(() =>
                    {
                        ptrText = txtptr.Text;
                        ctrText = txtctr.Text;
                        tapNoText = txtTapNo.Text;
                        freqText = txtFrequency.Text;
                        int colCount = Math.Min(dgvNoloadLoss.Columns.Count, 17);
                        for (int i = 0; i < colCount; i++)
                            nllCells[i] = dgvNoloadLoss.Rows[0].Cells[i].Value?.ToString() ?? "";
                    }));
                }
                else
                {
                    ptrText = txtptr.Text;
                    ctrText = txtctr.Text;
                    tapNoText = txtTapNo.Text;
                    freqText = txtFrequency.Text;
                    int colCount = Math.Min(dgvNoloadLoss.Columns.Count, 17);
                    for (int i = 0; i < colCount; i++)
                        nllCells[i] = dgvNoloadLoss.Rows[0].Cells[i].Value?.ToString() ?? "";
                }

                // Corrected loss calculation (ported from VB, 29-Oct-2020):
                //   pc_corr = Nll / (0.5 + 0.5 * (Vrms / Vmean)^2)
                // Cell[0]=Vms(Vrms), Cell[1]=VMean, Cell[9]=Losses(Nll)
                double dVrms = double.TryParse(nllCells[0], out double rVr) ? rVr : 0;
                double dVmean = double.TryParse(nllCells[1], out double rVm) ? rVm : 0;
                double dNll = double.TryParse(nllCells[9], out double rNl) ? rNl : 0;
                double pcCorr = dVmean != 0
                    ? dNll / (0.5 + (0.5 * Math.Pow(dVrms / dVmean, 2)))
                    : 0;
                string pcCorrStr = pcCorr.ToString("0.0000");

                // Write computed value back to grid cell[16] for display
                if (InvokeRequired)
                    this.Invoke((Action)(() => { if (dgvNoloadLoss.Columns.Count > 16) dgvNoloadLoss.Rows[0].Cells[16].Value = pcCorrStr; }));
                else
                    if (dgvNoloadLoss.Columns.Count > 16) dgvNoloadLoss.Rows[0].Cells[16].Value = pcCorrStr;

                var test = new NoLoadLossTest
                {
                    Id = _savedNoLoadLossId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    PTRatio = transformer?.PTRatio,
                    CTRatio = transformer?.CTRatio,
                    TapNo = int.TryParse(tapNoText, out var tapNo) ? tapNo : null,
                    Frequency = decimal.TryParse(freqText, out var freq) ? freq : null,
                    Vms = decimal.TryParse(nllCells[0], out var vms) ? vms : 0,
                    VMean = decimal.TryParse(nllCells[1], out var vmeanD) ? vmeanD : 0,
                    I1 = decimal.TryParse(nllCells[2], out var i1) ? i1 : 0,
                    I2 = decimal.TryParse(nllCells[3], out var i2) ? i2 : 0,
                    I3 = decimal.TryParse(nllCells[4], out var i3) ? i3 : 0,
                    IAvg = decimal.TryParse(nllCells[5], out var iavg) ? iavg : 0,
                    W1 = decimal.TryParse(nllCells[6], out var w1) ? w1 : 0,
                    W2 = decimal.TryParse(nllCells[7], out var w2) ? w2 : 0,
                    W3 = decimal.TryParse(nllCells[8], out var w3) ? w3 : 0,
                    Losses = decimal.TryParse(nllCells[9], out var losses) ? losses : 0,
                    CurrentInput1 = float.TryParse(nllCells[10], out var ci1) ? ci1 : null,
                    CurrentInput2 = float.TryParse(nllCells[11], out var ci2) ? ci2 : null,
                    Volts = float.TryParse(nllCells[12], out var vlt) ? vlt : null,
                    Current100Phase1 = float.TryParse(nllCells[13], out var cp1) ? cp1 : null,
                    Current100Phase2 = float.TryParse(nllCells[14], out var cp2) ? cp2 : null,
                    Current100Phase3 = float.TryParse(nllCells[15], out var cp3) ? cp3 : null,
                    PCorr = pcCorrStr,
                };
                var saved = await _testManager.SaveNoLoadLossAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedNoLoadLossId = saved.Id;
            }
            catch (Exception ex) { _logger.LogError("Error saving HV No Load Loss", ex); }
            finally { _isSaving = false; }
        }

        private async Task SaveHVLoadLossAsync()
        {
            if (_isFrozenHV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                // VB: If PanelLoadOn = True Then
                if (!PanelOn) return;

                // Snapshot all UI values on the UI thread before any await
                int llRowCount = 0;
                string llPtrText = "", llCtrText = "";
                List<string[]> llRowData = new List<string[]>();
                if (InvokeRequired)
                {
                    this.Invoke((Action)(() =>
                    {
                        llRowCount = dgvLoadLoss.Rows.Count;
                        llPtrText = txtLoadLossptr.Text;
                        llCtrText = txtLoadLossctr.Text;
                        for (int i = 0; i < llRowCount; i++)
                        {
                            var cells = new string[14];
                            for (int j = 0; j < 14; j++)
                                cells[j] = dgvLoadLoss.Rows[i].Cells[j].Value?.ToString() ?? "";
                            llRowData.Add(cells);
                        }
                    }));
                }
                else
                {
                    llRowCount = dgvLoadLoss.Rows.Count;
                    llPtrText = txtLoadLossptr.Text;
                    llCtrText = txtLoadLossctr.Text;
                    for (int i = 0; i < llRowCount; i++)
                    {
                        var cells = new string[14];
                        for (int j = 0; j < 14; j++)
                            cells[j] = dgvLoadLoss.Rows[i].Cells[j].Value?.ToString() ?? "";
                        llRowData.Add(cells);
                    }
                }

                var transformer = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(GlobalState.BulkMainID));
                if (transformer == null) return;

                var bulkDetail = await _transformerService.GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber);

                // Load winding resistance at current tap (DTWindingResTapData)
                var testData = await _testManager.LoadTestsByCompositeKeyAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber);
                // NormalizeTap (strips "(NOR)" suffix, blank/"-" -> "0") to match every other
                // tap lookup in this file - a raw string compare here missed tap-suffixed rows
                // (e.g. "3 (NOR)"), silently falling back to the generic/no-tap row for every
                // tap whose stored value didn't happen to equal GlobalState._TapNo2.ToString() exactly.
                string tapNo2Text = GlobalState._TapNo2.ToString();
                var DTWindingResTapData = testData.WindingResistanceTests?.FirstOrDefault(w => NormalizeTap(w.Tap) == NormalizeTap(tapNo2Text));
                if (DTWindingResTapData == null)
                    DTWindingResTapData = testData.WindingResistanceTests?.FirstOrDefault(w => NormalizeTap(w.Tap) == "0");

                // VB: thirdpartyserver branch � both branches had identical SQL, so one path is used.
                // VB: strsql = "Delete from bulkload where mainid=..." � handled by SaveLoadLossAsync (upsert by Id)

                for (int k = 0; k < llRowCount; k++)
                {
                    // VB: PanelLoadOn = False (per-row reset, kept as comment � PanelOn is form-level)
                    DGVLLRowNO = k;

                    double ll75 = 0;
                    double varZamb = 0, varRamb = 0, varx = 0, varR75 = 0, varZ75 = 0;
                    double I2RHV = 0, I2RLV = 0, TotalI2R = 0, I2RRef = 0, Strayamb = 0, Strayref = 0;

                    var row = llRowData[k];
                    // Col 0=Temp, Col 1=V(VAvg), Col 2=I1, Col 3=I2, Col 4=I3,
                    // Col 5=W1, Col 6=W2, Col 7=W3, Col 8=W Amb (LoadLoss), Col 9=LL75
                    double temp = double.TryParse(row[0], out var t) ? t : 0;
                    double w1val = double.TryParse(row[5], out var w1p) ? w1p : 0;
                    double w2val = double.TryParse(row[6], out var w2p) ? w2p : 0;
                    double w3val = double.TryParse(row[7], out var w3p) ? w3p : 0;
                    double cell14 = double.TryParse(row[8], out var c14) ? c14 : 0;  // LoadLoss (W Amb)
                    double cell15 = double.TryParse(row[9], out var c15) ? c15 : 0;  // LL at 75°C
                    double cell7 = double.TryParse(row[1], out var c7) ? c7 : 0;  // VAvg (voltage for Zamb)
                    double frq = GetLoadLossFrequency();  // persisted (txtLoadLossFreq) preferred over live scanner field

                    double metalVal = (double)(bulkDetail?.MetalvalPrim ?? 234.5);
                    double refTemp = (double)(bulkDetail?.RefTemp ?? 75.0);
                    string primConn = bulkDetail?.lblPrim ?? "";
                    string secConn = bulkDetail?.lblSecondary ?? "";
                    string windPhConn = bulkDetail?.WindPhConn ?? "";
                    double primMva = (double)transformer.KVA;
                    double primRatedVol = (double)transformer.PrimaryVoltage;

                    string hvUnit = transformer.HV_Unit == (int)UnitType.milliOhms ? "milliOhms" : "Ohms";
                    string lvUnit = transformer.LV_Unit == (int)UnitType.milliOhms ? "milliOhms" : "Ohms";
                    double hvavg = DTWindingResTapData != null ? (DTWindingResTapData.hvavg ?? 0.0) : 0.0;

                    switch (llid)
                    {
                        case 1:
                            // VB Case 1: Direct Method
                            ll75 = ((metalVal + refTemp) / (metalVal + temp)) * cell14;

                            if (primRatedVol != 0.0)
                            {
                                varZamb = Phase_hv == "Three"
                                    ? ((cell7 * root3) / primRatedVol) * 100
                                    : (cell7 / primRatedVol) * 100;
                            }
                            if (primMva != 0)
                                varRamb = (cell14 / (primMva * 1000)) * 100;

                            varx = Math.Sqrt(Math.Abs((varZamb * varZamb) - (varRamb * varRamb)));

                            if (primMva != 0)
                            {
                                varR75 = (cell15 / (primMva * 1000)) * 100;
                                varZ75 = Math.Sqrt((varx * varx) + (varR75 * varR75));
                            }
                            break;

                        case 2:
                            // VB Case 2: I�R Method based on Power Analyzer (PMTAT)
                            ll75 = Math.Round(CalcPMTAT(k, bulkDetail, transformer, DTWindingResTapData,
                                out varZamb, out varRamb, out varx, out varR75, out varZ75), 2);
                            break;

                        case 3:
                            // VB Case 3: I�R Method
                            double primRatedCur = HVratedCurrA;
                            double secRatedCur = LVratedCurrA;

                            if (primConn == "DELTA")
                            {
                                I2RHV = Math.Pow(primRatedCur, 2)
                                    * (hvUnit == "milliOhms" ? hvavg / 1000.0 : hvavg) * 1.5;
                            }
                            else
                            {
                                I2RHV = windPhConn == "phton" || windPhConn == "Ph-N"
                                    ? 3 * Math.Pow(primRatedCur, 2) * (hvUnit == "milliOhms" ? hvavg / 1000.0 : hvavg)
                                    : 3 * Math.Pow(primRatedCur, 2) * (hvUnit == "milliOhms" ? hvavg / 1000.0 : hvavg) * 1.5;
                            }

                            double lvavgRounded = Math.Round(LVavgResNormaltap, 6);
                            if (secConn == "DELTA")
                            {
                                I2RLV = 3 * Math.Pow(secRatedCur, 2)
                                    * (lvUnit == "milliOhms" ? lvavgRounded / 1000.0 : lvavgRounded) * 1.5;
                            }
                            else
                            {
                                I2RLV = windPhConn == "phton" || windPhConn == "Ph-N"
                                    ? 3 * Math.Pow(secRatedCur, 2) * (lvUnit == "milliOhms" ? lvavgRounded / 1000.0 : lvavgRounded)
                                    : 3 * Math.Pow(secRatedCur, 2) * (lvUnit == "milliOhms" ? lvavgRounded / 1000.0 : lvavgRounded) * 1.5;
                            }

                            TotalI2R = I2RHV + I2RLV;
                            I2RRef = ((metalVal + refTemp) / (metalVal + temp)) * TotalI2R;
                            Strayamb = cell14 - TotalI2R;
                            Strayref = ((metalVal + temp) / (metalVal + refTemp)) * Strayamb;
                            ll75 = I2RRef + Strayref;

                            if (primRatedVol != 0.0)
                            {
                                varZamb = Phase_hv == "Three"
                                    ? ((cell7 * root3) / primRatedVol) * 100
                                    : (cell7 / primRatedVol) * 100;
                            }
                            if (primMva != 0)
                                varRamb = (cell14 / (primMva * 1000)) * 100;

                            varx = Math.Sqrt(Math.Abs((varZamb * varZamb) - (varRamb * varRamb)));

                            if (primMva != 0)
                            {
                                varR75 = (ll75 / (primMva * 1000)) * 100;
                                varZ75 = Math.Sqrt((varx * varx) + (varR75 * varR75));
                            }
                            break;
                    }

                    // VB: total_loss + llid==2 special case for ll75 at 50%
                    double ll75Final = ll75;
                    if (transformer.TotalLoss && llid == 2)
                    {
                        // VB: both k==0 and k!=0 used ll75 directly (strsql += ll75.ToString())
                        ll75Final = ll75;
                    }

                    // Map VB DgvLL columns to dgvLoadLoss columns:
                    // Cells[1]=srno, [2]=temp, [3]=freq, [4]=voltage50, [5]=v1, [6]=v2, [7]=v3(voltage50 alt),
                    // [8]=w1, [9]=w2, [10]=w3, [11]=loadlossat100, [12]=?, [13]=?, [14]=loadloss(W), [15]=I2Rref, [16]=TLat100
                    var test = new LoadLossTest
                    {
                        Id = k == 0 ? _savedLoadLossId : 0,
                        TransformerTestId = GlobalState.BulkMainID,
                        LotId = _currentLotId,
                        SerialNumber = _currentSerialNumber,
                        PTRatio = transformer?.PTRatioLoadLoss != 0 ? (int?)transformer.PTRatioLoadLoss : null,
                        CTRatio = transformer?.CTRatioLoadLoss != 0 ? (int?)transformer.CTRatioLoadLoss : null,
                        Tap = (int)GlobalState._TapNo2,
                        Freq = SafeDecimal(frq),
                        Temprature = SafeDecimal(temp),
                        V = decimal.TryParse(row[1], out var v) ? v : 0,
                        I1 = decimal.TryParse(row[2], out var i1) ? i1 : null,
                        I2 = decimal.TryParse(row[3], out var i2) ? i2 : null,
                        I3 = decimal.TryParse(row[4], out var i3) ? i3 : null,
                        W1 = SafeDecimal(w1val),
                        W2 = SafeDecimal(w2val),
                        W3 = SafeDecimal(w3val),
                        LoadLossAt100 = SafeDecimal(cell14),
                        LL1At75 = SafeDecimal(ll75Final),
                        LL2At75 = SafeDecimal(ll75),
                        TLAt100 = decimal.TryParse(row[10], out var tl100) ? tl100 : null,
                        Zamb = SafeDecimal(varZamb),
                        Ramb = SafeDecimal(varRamb),
                        Xamb = SafeDecimal(varx),
                        R75 = SafeDecimal(varR75),
                        Z75 = SafeDecimal(varZ75),
                        Voltage1 = decimal.TryParse(row[1], out var vol1) ? vol1 : null,
                        Voltage2 = decimal.TryParse(row[12], out var vol2) ? vol2 : null,
                        Voltage3 = decimal.TryParse(row[13], out var vol3) ? vol3 : null,
                        Percentage50_100 = transformer.TotalLoss ? k : 1,
                        Rating = SafeDecimal(primMva),
                        RatedVolt = SafeDecimal(primRatedVol),
                    };

                    var saved = await _testManager.SaveLoadLossAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                    if (k == 0) _savedLoadLossId = saved.Id;
                }

                // VB: UpdateData("update bulkmaindet set enddate=...") � update lot transformer completion
                // VB: UpdateData("update torder_TAT set totestdate=...") � TAT update (torder_TAT not in current project, commented out)
                // await _lotService.SetTestCompletedAsync(_currentSerialNumber, cmbLotNo.Text);
            }
            catch (Exception ex) { _logger.LogError("Error saving HV Load Loss", ex); }
            finally { _isSaving = false; }
        }

        private async Task SaveHVInducedOverVoltageAsync()
        {
            if (_isFrozenHV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                string freqText = "", timeText = "", ctrText = "", ptrText = "", voltageText = "";
                if (InvokeRequired)
                {
                    this.Invoke((Action)(() =>
                    {
                        freqText = txtInducedFreq.Text;
                        timeText = txtInducedTime.Text;
                        ctrText = txtinducedctr.Text;
                        ptrText = txtinducedptr.Text;
                        voltageText = txtInducedVoltage.Text;
                    }));
                }
                else
                {
                    freqText = txtInducedFreq.Text;
                    timeText = txtInducedTime.Text;
                    ctrText = txtinducedctr.Text;
                    ptrText = txtinducedptr.Text;
                    voltageText = txtInducedVoltage.Text;
                }

                var test = new InducedOverVoltageTest
                {
                    Id = _savedInducedOverVoltageId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    Frequency = decimal.TryParse(freqText, out var freq) ? freq : null,
                    Time = decimal.TryParse(timeText, out var time) ? time : null,
                    CTRatio = this.transformer?.CTRatioIOVT != 0 ? (int?)this.transformer.CTRatioIOVT : null,
                    PTRatio = this.transformer?.PTRatioIOVT != 0 ? (int?)this.transformer.PTRatioIOVT : null,
                    AppliedVoltage = voltageText
                };
                var saved = await _testManager.SaveInducedOverVoltageAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedInducedOverVoltageId = saved.Id;
            }
            catch (Exception ex) { _logger.LogError("Error saving HV Induced Over Voltage", ex); }
            finally { _isSaving = false; }
        }

        private async void btnSaveHV_Click(object sender, EventArgs e)
        {
            try
            {
                await SaveHVNoLoadLossAsync();
                await SaveHVLoadLossAsync();
                await SaveHVInducedOverVoltageAsync();
                await SaveHVHighVoltageAsync();
                MessageBox.Show("HV test data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving HV test data", ex);
            }
        }

        // Additional save methods for remaining tests
        private async Task SaveNoLoadLossTestAsync()
        {
            if (_isFrozenLV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                var test = new NoLoadLossTest
                {
                    Id = _savedNoLoadLossId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    PTRatio = this.transformer?.PTRatio,
                    CTRatio = this.transformer?.CTRatio,
                    TapNo = int.TryParse(txtTapNo.Text, out var tapNo) ? tapNo : null,
                    Frequency = decimal.TryParse(txtFrequency.Text, out var nllFreq) ? nllFreq : null,

                    Vms = (decimal)dgvNoloadLoss.Rows[0].Cells[0].Value,
                    VMean = (decimal)dgvNoloadLoss.Rows[0].Cells[1].Value,
                    I1 = (decimal)dgvNoloadLoss.Rows[0].Cells[2].Value,
                    I2 = (decimal)dgvNoloadLoss.Rows[0].Cells[3].Value,
                    I3 = (decimal)dgvNoloadLoss.Rows[0].Cells[4].Value,
                    IAvg = (decimal)dgvNoloadLoss.Rows[0].Cells[5].Value,
                    W1 = (decimal)dgvNoloadLoss.Rows[0].Cells[6].Value,
                    W2 = (decimal)dgvNoloadLoss.Rows[0].Cells[7].Value,
                    W3 = (decimal)dgvNoloadLoss.Rows[0].Cells[8].Value,
                    Losses = (decimal)dgvNoloadLoss.Rows[0].Cells[9].Value,
                    GuarNoLoadLossCurr = txtGuarNoLoadLossCurr.Text,
                    CurrentInput1 = float.TryParse(dgvNoloadLoss.Rows[0].Cells["CurrentInput1"].Value?.ToString(), out var ci1) ? ci1 : null,
                    CurrentInput2 = float.TryParse(dgvNoloadLoss.Rows[0].Cells["CurrentInput2"].Value?.ToString(), out var ci2) ? ci2 : null,
                    Volts = float.TryParse(dgvNoloadLoss.Rows[0].Cells["Volts"].Value?.ToString(), out var vlt) ? vlt : null,
                    Current100Phase1 = float.TryParse(dgvNoloadLoss.Rows[0].Cells["Current100Phase1"].Value?.ToString(), out var cp1) ? cp1 : null,
                    Current100Phase2 = float.TryParse(dgvNoloadLoss.Rows[0].Cells["Current100Phase2"].Value?.ToString(), out var cp2) ? cp2 : null,
                    Current100Phase3 = float.TryParse(dgvNoloadLoss.Rows[0].Cells["Current100Phase3"].Value?.ToString(), out var cp3) ? cp3 : null,
                    PCorr = dgvNoloadLoss.Rows[0].Cells["PCorr"].Value?.ToString(),
                };

                var saved = await _testManager.SaveNoLoadLossAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedNoLoadLossId = saved.Id;
                MessageBox.Show("No Load Loss Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving No Load Loss Test", ex);
            }
            finally { _isSaving = false; }
        }

        /// <summary>
        /// Per-tap Save / Update for Load Loss grid.
        ///
        /// Behaviour:
        ///   • Reads the current HV tap from CmbTapHV (same source as ActiveTapFilterHV).
        ///   • Looks up any previously saved record for THAT tap so the correct Id is used
        ///     for an upsert (insert on first save, update on subsequent saves for same tap).
        ///   • Each tap is stored as a separate row in the database, so saving Tap 1 never
        ///     overwrites Tap 2 data and vice-versa.
        ///   • Supports multi-row grids (TotalLoss = true → rows 0 & 1 for 50% / 100%).
        /// </summary>
        private async Task SaveLoadLossTestAsync()
        {
            if (_isFrozenLV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                // ── 1. Determine current tap (captured on UI thread) ─────────────────────
                string currentTapText;
                int currentTapInt;
                {
                    string cmbTapText = InvokeRequired
                        ? (string)Invoke(new Func<string>(() =>
                            CmbTapHV.Visible && !string.IsNullOrEmpty(CmbTapHV.Text)
                                ? CmbTapHV.Text.Replace("(NOR)", "").Trim()
                                : GlobalState._TapNo2.ToString()))
                        : (CmbTapHV.Visible && !string.IsNullOrEmpty(CmbTapHV.Text)
                                ? CmbTapHV.Text.Replace("(NOR)", "").Trim()
                                : GlobalState._TapNo2.ToString());
                    currentTapText = ActiveTapFilterHV ?? cmbTapText;
                    currentTapInt = int.TryParse(cmbTapText, out int parsedTap) ? parsedTap : (int)GlobalState._TapNo2;
                }

                // ── 2. Resolve the saved Id for THIS tap (0 = new insert) ─────────────
                //      We re-query instead of trusting _savedLoadLossId because the user
                //      may have switched taps since the last save.
                if (_currentLotId > 0 && !string.IsNullOrEmpty(_currentSerialNumber))
                {
                    var existingData = await _testManager.LoadTestsByCompositeKeyAsync(
                        GlobalState.BulkMainID, _currentLotId, _currentSerialNumber);

                    _savedLoadLossId = existingData.LoadLossTests
                        ?.FirstOrDefault(t => t.Tap?.ToString() == currentTapInt.ToString())
                        ?.Id ?? 0;
                }

                // ── 3. Validate: at least one row with data ──────────────────────────────
                if (dgvLoadLoss.Rows.Count == 0)
                {
                    ShowHvStatus("No Load Loss data to save.", Color.FromArgb(220, 38, 38));
                    return;
                }

                // ── 4. Snapshot all grid rows on the UI thread ──────────────────────────
                int rowCount = dgvLoadLoss.Rows.Count;
                List<string[]> llRowData = new List<string[]>();
                string llPtrText = "", llCtrText = "";

                if (InvokeRequired)
                {
                    this.Invoke((Action)(() =>
                    {
                        rowCount = dgvLoadLoss.Rows.Count;
                        llPtrText = txtLoadLossptr.Text;
                        llCtrText = txtLoadLossctr.Text;
                        for (int i = 0; i < rowCount; i++)
                        {
                            var cells = new string[14];
                            for (int j = 0; j < 14 && j < dgvLoadLoss.Columns.Count; j++)
                                cells[j] = dgvLoadLoss.Rows[i].Cells[j].Value?.ToString() ?? "";
                            llRowData.Add(cells);
                        }
                    }));
                }
                else
                {
                    llPtrText = txtLoadLossptr.Text;
                    llCtrText = txtLoadLossctr.Text;
                    for (int i = 0; i < rowCount; i++)
                    {
                        var cells = new string[14];
                        for (int j = 0; j < 14 && j < dgvLoadLoss.Columns.Count; j++)
                            cells[j] = dgvLoadLoss.Rows[i].Cells[j].Value?.ToString() ?? "";
                        llRowData.Add(cells);
                    }
                }

                ShowHvStatus("Saving Load Loss...", Color.FromArgb(234, 179, 8));

                // ── 5. Save each row (50% = row 0, 100% = row 1 when TotalLoss) ─────────
                for (int k = 0; k < llRowData.Count; k++)
                {
                    var row = llRowData[k];

                    // Id: row 0 reuses _savedLoadLossId (upsert for this tap),
                    //     row 1+ always inserts as a new record linked to same tap.
                    int rowId = (k == 0) ? _savedLoadLossId : 0;

                    var test = new LoadLossTest
                    {
                        Id = rowId,
                        TransformerTestId = GlobalState.BulkMainID,
                        LotId = _currentLotId,
                        SerialNumber = _currentSerialNumber,
                        PTRatio = this.transformer?.PTRatioLoadLoss != 0
                                               ? (int?)this.transformer.PTRatioLoadLoss : null,
                        CTRatio = this.transformer?.CTRatioLoadLoss != 0
                                               ? (int?)this.transformer.CTRatioLoadLoss : null,
                        // Tap comes from the combobox, not from the grid cell (grid Col 0 = Temp/SrNo)
                        Tap = currentTapInt,
                        Freq = int.TryParse(txtLoadLossFreq.Text, out var freq) ? freq : null,
                        Temprature = decimal.TryParse(row[0], out var temp) ? temp : 0,
                        V = decimal.TryParse(row[1], out var v) ? v : 0,
                        I1 = decimal.TryParse(row[2], out var i1) ? i1 : null,
                        I2 = decimal.TryParse(row[3], out var i2) ? i2 : null,
                        I3 = decimal.TryParse(row[4], out var i3) ? i3 : null,
                        W1 = decimal.TryParse(row[5], out var w1) ? w1 : 0,
                        W2 = decimal.TryParse(row[6], out var w2) ? w2 : 0,
                        W3 = decimal.TryParse(row[7], out var w3) ? w3 : 0,
                        LoadLossAt100 = decimal.TryParse(row[8], out var ll100) ? ll100 : null,
                        LL1At75 = decimal.TryParse(row[9], out var ll75) ? ll75 : null,
                        Percentage50_100 = this.transformer.TotalLoss ? k : 1,
                    };

                    var saved = await _testManager.SaveLoadLossAsync(
                        GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);

                    if (k == 0)
                        _savedLoadLossId = saved.Id;   // persist upsert Id for this tap
                }

                ShowHvStatus($"Load Loss Tap {currentTapInt} Saved ✓", Color.FromArgb(34, 197, 94));
                await Task.Delay(2500);
                HideHvStatus();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving Load Loss Test", ex);
                ShowHvStatus($"Save failed: {ex.Message}", Color.FromArgb(220, 38, 38));
                await Task.Delay(3000);
                HideHvStatus();
            }
            finally { _isSaving = false; }
        }

        /// <summary>
        /// Button handler — wire this to btnSaveLoadLoss.Click in InitializeEvents or the designer.
        /// </summary>
        private async void btnSaveLoadLoss_Click(object sender, EventArgs e)
        {
            await SaveLoadLossTestAsync();
        }

        private async Task SaveInducedOverVoltageTestAsync()
        {
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                var test = new InducedOverVoltageTest
                {
                    Id = _savedInducedOverVoltageId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    Frequency = decimal.TryParse(txtInducedFreq.Text, out var freq) ? freq : null,
                    Time = decimal.TryParse(txtInducedTime.Text, out var time) ? time : null,
                    CTRatio = int.TryParse(cmbctRatioInduced.Text, out var ctr) ? ctr : null,
                    PTRatio = int.TryParse(cmbptRatioInduced.Text, out var ptr) ? ptr : null
                };

                var saved = await _testManager.SaveInducedOverVoltageAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedInducedOverVoltageId = saved.Id;
                MessageBox.Show("Induced Over Voltage Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving Induced Over Voltage Test", ex);
            }
            finally { _isSaving = false; }
        }

        private async Task SaveHighVoltageTestAsync()
        {
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                var test = new HighVoltageTest
                {
                    Id = _savedHighVoltageId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    TestType = "AC",
                    TestDuration = (int)HVTestTime,
                    Passed = true,
                    Remarks = TxtHV.Text
                };

                var saved = await _testManager.SaveHighVoltageAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedHighVoltageId = saved.Id;
                MessageBox.Show("High Voltage Test saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving High Voltage Test", ex);
            }
            finally { _isSaving = false; }
        }

        // Method to save all tests at once
        private async Task SaveAllTestsAsync()
        {
            try
            {
                await SaveWindingResistanceTestAsync();
                await SaveVoltageRatioTestAsync();
                await SaveInsulationTestAsync();
                await SaveNoLoadLossTestAsync();
                await SaveLoadLossTestAsync();
                await SaveInducedOverVoltageTestAsync();
                await SaveHighVoltageTestAsync();

                MessageBox.Show("All tests saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving all tests", ex);
            }
        }

        private async void btnLvStart_Click(object sender, EventArgs e)
        {
            pnlStartLVTest.Visible = false;
            setLVGridColumns();
            await LoadLVTestDataAsync();
            try
            {
                var transformer = await _transformerService.GetByIdAsync(GlobalState.BulkMainID);
                if (transformer != null)
                {
                    if (transformer.HvtoE.HasValue && transformer.HvtoE.Value != 0)
                        LblHV_E_Volt.Text = await DbScopeAsync(sp =>
                            (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.HvtoE.Value));

                    if (transformer.LVtoE.HasValue && transformer.LVtoE.Value != 0)
                        LblLV_E_Volt.Text = await DbScopeAsync(sp =>
                            (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.LVtoE.Value));

                    if (transformer.HVtoLV.HasValue && transformer.HVtoLV.Value != 0)
                        LblHV_LV_Volt.Text = await DbScopeAsync(sp =>
                            (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.HVtoLV.Value));
                }
            }
            catch (Exception ex) { }


            if (ChkVector.Checked)
            {
                if (dgvVoltageRatio.Rows.Count == 0)
                    dgvVoltageRatio.Rows.Add();

                if (string.IsNullOrEmpty(TapChanger) || TapChanger == "NONE")
                {
                    // No tap changer — fixed ratio transformer, rated voltages don't vary by tap.
                    dgvVoltageRatio.Rows[index].Cells[4].Value = "11000";
                    dgvVoltageRatio.Rows[index].Cells[5].Value = "433";
                    dgvVoltageRatio.Rows[index].Cells[6].Value = calratio;
                }
                else
                {
                    // Tap changer present — pull rated_vol_p1/rated_vol_s1 for the currently
                    // selected LV tap (GlobalState._TapNo1, set by cmbTapLV) via FunVoltageRatio_TAT,
                    // same lookup used by cmbTapLV_SelectedIndexChanged.
                    await LoadRatedVoltageForTapAsync();
                }
                txtRevPolarity.Text = $"Vectorgroup {_vectorGrp} Found & Confirmed.";
            }
            if (ChkInsulation.Checked)
            {
                if (dgvInsulationResistance.Rows.Count == 0)
                    dgvInsulationResistance.Rows.Add();
                dgvInsulationResistance.Rows[0].Cells[0].Value = cmbTime.Text.ToString();
            }
            ///*************Mistakenly added COde ***********
            //pnlStartLVTest.Visible = false;
            //GlobalState._TestNo2 = 0;
            //pnlLvTests.Visible = true;
            //if (!Part2)
            //{
            //    System.Threading.Thread.Sleep(450);
            //    cmbHVsrno.Enabled = false;
            //    Part2 = true;
            //}

            //if (HTHT.Count == 0)
            //{
            //    btnSelectTestHv_Click(sender, e);
            //    return; // Exit Sub equivalent
            //}

            //GC.Collect();

            //var plcIp = UtilityClass.GetConfig("PlcIP");
            //if (UtilityClass.IsPlcConnected())
            //{
            //    PLCEthernetReadWrite plc_con = new PLCEthernetReadWrite(plcIp);
            //    plc_con.writeword("40061", Phase_hv == "Single" ? 1 : 3);
            //    plc_con.modcom.TCPClose();
            //    plc_con = null;
            //}

            //if (SerialNo1.Length > 0)
            //{
            //    //_Dttripsettings = GetDataTable("Select * from trip_settings");
            //    // await _trippingSettingsService.GetAllTrippingSettingsAsync();
            //    PLCEthernetReadWrite plc2 = UtilityClass.IsPlcConnected() ? new PLCEthernetReadWrite(plcIp) : null;

            //    Teststarted += 1;
            //    maintimecompleted = true;

            //    // UI Updates on Main Form
            //    btnSelectTestHv.Visible = false;
            //    btnTestingParameter2.Visible = false;
            //    //Label32.Visible = true; Sr.No
            //    //lblsrno_1.Visible = true;
            //    //lblsrno_1.Text = SerialNo1;

            //    //if (FrmBulkMain.Button4.ImageIndex == 4)
            //    //{
            //    //    FrmBulkMain.Button4_Click(FrmBulkMain.Button4, new EventArgs());
            //    //}

            //    auto = true;

            //    string testKeyCode = HTHT.Keys[GlobalState._TestNo2].ToString();
            //    if (testKeyCode == "12")
            //    {
            //        _testName = "IOV"; // Induced Overvoltage
            //    }
            //    else if (testKeyCode == "14")
            //    {
            //        _testName = "HV";  // High Voltage Test
            //    }

            //    // Launch the Active Form
            //    //FunActiveForm2((Form)HTHT.Values[_TestNo2]);

            //    // Embed the display into the Main Form's SplitContainer
            //    //MainDisplay1.TopLevel = false;
            //    //FrmBulkMain.SplitContainer2.Panel2.Controls.Add(MainDisplay1);
            //    //MainDisplay1.Show();

            //    plc2?.modcom.TCPClose();
            //    plc2 = null;
            //*********************************
            // }

            var lvDetail = await _transformerService.GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber);
            string lvWindPhConn = (lvDetail?.WindPhConn ?? "").Trim();
            string lvWindPhNorm = lvWindPhConn.Replace(" ", "").Replace("-", "").ToUpperInvariant();
            if (lvWindPhNorm == "PHTOPH" || lvWindPhNorm == "PHPH")
            {
                label8.Text = "2U-2V";
                label9.Text = "2V-2W";
                label10.Text = "2W-2U";
            }
            else
            {
                label8.Text = "2U-2N";
                label9.Text = "2V-2N";
                label10.Text = "2W-2N";
            }

            pnlLvTests.Visible = true;
        }
        public void HVCurrentAdd(System.Windows.Forms.ComboBox cmb)
        {
            try
            {
                // --Motwane Resistance Meter Range Selection
                cmb.Items.Clear();

                cmb.Items.Add("100mA-2 Ohm");
                cmb.Items.Add("100mA-20 Ohm");
                cmb.Items.Add("100mA-200 Ohm");
                cmb.Items.Add("100mA-200m Ohm");

                cmb.Items.Add("10mA-2 Ohm");
                cmb.Items.Add("10mA-20 Ohm");
                cmb.Items.Add("10mA-200 Ohm");
                cmb.Items.Add("10mA-2K Ohm");

                cmb.Items.Add("10A-2 Ohm");
                cmb.Items.Add("10A-2m Ohm");
                cmb.Items.Add("10A-20m Ohm");
                cmb.Items.Add("10A-200m Ohm");

                cmb.Items.Add("1A-2 Ohm");
                cmb.Items.Add("1A-20 Ohm");
                cmb.Items.Add("1A-20m Ohm");
                cmb.Items.Add("1A-200m Ohm");
            }
            catch (Exception ex)
            {
                _logger.LogError("HVCurrentAdd", ex);
            }
        }
        public void LVCurrentAdd(System.Windows.Forms.ComboBox cmb)
        {
            try
            {
                cmb.Items.Clear();

                cmb.Items.Add("100mA-2 Ohm");
                cmb.Items.Add("100mA-20 Ohm");
                cmb.Items.Add("100mA-200 Ohm");
                cmb.Items.Add("100mA-200m Ohm");

                cmb.Items.Add("10mA-2 Ohm");
                cmb.Items.Add("10mA-20 Ohm");
                cmb.Items.Add("10mA-200 Ohm");
                cmb.Items.Add("10mA-2K Ohm");

                cmb.Items.Add("10A-2 Ohm");
                cmb.Items.Add("10A-2m Ohm");
                cmb.Items.Add("10A-20m Ohm");
                cmb.Items.Add("10A-200m Ohm");

                cmb.Items.Add("1A-2 Ohm");
                cmb.Items.Add("1A-20 Ohm");
                cmb.Items.Add("1A-20m Ohm");
            }
            catch (Exception ex)
            {
                _logger.LogError("LVCurrentAdd", ex);
            }
        }

        #region CheckBox Events
        private void ChkWinding_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int i = 0;
                foreach (Control cnt in PnlSelectTest1.Controls)
                {
                    if (cnt is System.Windows.Forms.CheckBox cb)
                    {
                        // Note: C# is case-sensitive for string comparisons
                        if (cb.Name != "ChkVector_1")
                        {
                            if (cb.Checked)
                            {
                                i++;
                            }
                        }
                    }
                }

                // Update the 'Check All' state based on the count
                if (i == no_of_test)
                {
                    ChkAll1.CheckState = CheckState.Checked;
                }
                else if (i == 0)
                {
                    ChkAll1.CheckState = CheckState.Unchecked;
                }
                else
                {
                    ChkAll1.CheckState = CheckState.Indeterminate;
                }

                i = 0; // Reset i as per original logic

                if (ChkVoltage.Checked)
                {
                    if (Phase_lV == "Three")
                    {
                        Instrumentsetting();
                    }
                }
                else
                {
                    ChkVector.Enabled = true;
                    ChkVector.Checked = true;
                }

                if (chkVector_1.Checked)
                {
                    ChkVector.CheckState = CheckState.Checked;
                    ChkVoltage.Enabled = false;
                    ChkVoltage.Checked = false;
                }
                else
                {
                    ChkVoltage.Enabled = true;
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void ChkAll1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                // Check if the state is Checked
                if (ChkAll1.CheckState == CheckState.Checked)
                {
                    foreach (Control cnt in PnlSelectTest1.Controls)
                    {
                        // Pattern matching checks type and casts in one step
                        if (cnt is System.Windows.Forms.CheckBox cb && cb.Enabled)
                        {
                            cb.Checked = true;
                        }
                    }
                }
                // Check if the state is Unchecked
                else if (ChkAll1.CheckState == CheckState.Unchecked)
                {
                    foreach (Control cnt in PnlSelectTest1.Controls)
                    {
                        if (cnt is System.Windows.Forms.CheckBox cb && cb.Enabled)
                        {
                            cb.Checked = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Module1.WriteLog(ex, "FrmBulkMain");
            }
        }

        private void chkNoLoadLoss_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int i = 0, total = 0;
                foreach (Control cnt in PnlHvSelectedTest2.Controls)
                {
                    if (cnt is System.Windows.Forms.CheckBox chk)
                    {
                        total++;
                        if (chk.Checked) i++;
                    }
                }

                chkAll2.CheckState = i == total ? CheckState.Checked
                                   : i == 0 ? CheckState.Unchecked
                                                : CheckState.Indeterminate;
            }
            catch (Exception ex)
            {
            }
        }

        private void chkAll2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                // C# uses == for comparison and else if (two words)
                if (chkAll2.CheckState == CheckState.Checked)
                {
                    foreach (Control cnt in PnlHvSelectedTest2.Controls)
                    {
                        // 'is CheckBox chk' handles both the TypeOf check and the CType cast
                        if (cnt is System.Windows.Forms.CheckBox chk && chk.Enabled)
                        {
                            chk.Checked = true;
                        }
                    }
                }
                else if (chkAll2.CheckState == CheckState.Unchecked)
                {
                    foreach (Control cnt in PnlHvSelectedTest2.Controls)
                    {
                        if (cnt is System.Windows.Forms.CheckBox chk && chk.Enabled)
                        {
                            chk.Checked = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion
        #region TopFocusButtons

        #endregion


        #region Private Methods
        private async Task fil_Test_paramter(string _partno, string str)
        {
            try
            {
                var allData = await DbScopeAsync(sp => (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetAllAsync());
                var template = allData.FirstOrDefault(a => a.Id == GlobalState.BulkMainID);
                var masterIds = new[] { (int)template.TapChanger, (int)template.Phase, (int)template.CTRatio,
                        (int)template.PTRatio,(int)template.CTRatioLoadLoss,(int)template.PTRatioLoadLoss,(int)template.CTRatioIOVT,
                        (int)template.PTRatioIOVT,(int)template.TimeVoltageTest}.Distinct();
                if (template != null)
                {
                    var masterValues = await DbScopeAsync(sp => (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValuesByIds(masterIds));

                    TapChanger = masterValues[(int)template.TapChanger];
                    Phase_lV = masterValues[(int)template.Phase];
                    Phase_hv = masterValues[(int)template.Phase];

                    // --- LV Side Details ---

                    // Winding Resistance Test
                    label17.Text = $"Resis. {template.WindingPrimary} {(template.HV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                    label46.Text = $"Resis. {template.WindingSecondary} {(template.LV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                    txtHVResis.Text = template.HV_1U;
                    txtLVResis.Text = template.LV_1U;
                    await BindDropdown(cmbHvCurrent, "HVCurrent", template.HV_TestCurrent != 0 ? template.HV_TestCurrent : (int?)null);
                    await BindDropdown(cmbLvCurrent, "HVCurrent", template.LV_TestCurrent != 0 ? template.LV_TestCurrent : (int?)null);
                    txtTolerence.Text = template.AcceptanceTolerence;

                    // Voltage Ratio Test
                    //cmbVoltage.Text = template.volappvolt?.ToString();

                    // Insulation Resistance Test
                    await BindDropdown(cmbTime, "Time", template.InsulationTime);
                    await BindDropdown(cmb_prim_e, "IR", template.HvtoE);
                    await BindDropdown(Cmb_sec_e, "IR", template.LVtoE);
                    await BindDropdown(cmb_prim_sec, "IR", template.HVtoLV);

                    // --- HV Side Details ---

                    // No Load Loss Test
                    chkctpt.CheckState = template.CTRatio == 0 ? CheckState.Unchecked : CheckState.Checked;
                    await BindDropdown(cmbctRatio, "CT", template.CTRatio);
                    await BindDropdown(cmbptRatio, "PT", template.PTRatio);
                    txtGuarNoLoadLoss.Text = template.NoLoadLoass;
                    txtGuarNoLoadLossCurr.Text = template.NoLoadCurrent;

                    // Load Loss Test
                    chkctptLoadLoss.CheckState = template.CTRatioLoadLoss == 0 ? CheckState.Unchecked : CheckState.Checked;
                    await BindDropdown(cmbctRatioLoadLoss, "CTLoadLoss", template.CTRatioLoadLoss);
                    await BindDropdown(cmbptRatioLoadLoss, "PT", template.PTRatioLoadLoss);
                    txtLoadLossGuar.Text = template.GuaranteedLoadLoss100.ToString();

                    // IOVT Test
                    chkctptInduced.CheckState = template.CTRatioIOVT == null ? CheckState.Unchecked : CheckState.Checked;
                    await BindDropdown(cmbctRatioInduced, "CT", template.CTRatioIOVT);
                    await BindDropdown(cmbptRatioInduced, "PT", template.PTRatioIOVT);
                    txtInducedFreq.Text = template.FrqIOVT.ToString();
                    txtInducedTime.Text = template.Time.ToString();

                    // High Voltage Test
                    await BindDropdown(cmbTimeSourceTest, "Time", template.TimeVoltageTest);
                    txtSourcehv.Text = template.HV_IOVT.ToString();
                    txtSourcelv.Text = template.LV_IOVT.ToString();

                    // Assuming this is inside an async method
                    if (str == "LV")
                    {
                        btnTestingParameter.Visible = true;

                        cmbIteration.Items.Clear();

                        // Using your Service and Entity properties instead of GetDataTable
                        // We filter by InstrumentType 'RE' (Resistance) as per your original SQL
                        var instrumentSettings = await DbScopeAsync(sp => (sp?.GetRequiredService<InstrumentSettingsService>() ?? _instrumentSettingsService).GetAllInstrumentSettingsAsync());
                        var activeInstrument = instrumentSettings.FirstOrDefault(x => x.IsEnabled && x.InstrumentType == "RE");

                        if (activeInstrument != null)
                        {
                            int instid = activeInstrument.Id;

                            // C# Switch statement replaces the VB Select Case
                            switch (instid)
                            {
                                case 30:
                                    cmbIteration.Items.AddRange(new object[] { "30", "35" });
                                    break;
                                default:
                                    cmbIteration.Items.AddRange(new object[] { "10", "15", "20", "25", "30", "35" });
                                    break;
                            }

                            // Common items added regardless of Case
                            string[] commonIterations = { "40", "45", "50", "55", "60", "65", "70", "75", "80" };
                            cmbIteration.Items.AddRange(commonIterations);
                            cmbIteration.SelectedIndex = 0;
                        }
                    }
                    else if (str == "HV")
                    {
                        // Assuming dt_template is a List<TemplateEntity> from a previous EF call
                        rated_frq = (int)template.Frequency;
                        btnTestingParameter.Visible = true;
                    }
                }
                else
                {
                    var templateData2 = await DbScopeAsync(sp => (sp?.GetRequiredService<DesignTemplate>() ?? _designDataService).GetByIdAsync(GlobalState.BulkMainID));
                    var masterValues2 = await DbScopeAsync(sp => (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValuesByIds(masterIds));
                    if (templateData2 != null)
                    {
                        Phase_lV = masterValues2[(int)template.Phase];
                        Phase_hv = masterValues2[(int)template.Phase];

                        // --- LV Side Details ---
                        // Winding Resistance Test
                        label17.Text = $"Resis. {template.WindingPrimary} {(template.HV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                        label46.Text = $"Resis. {template.WindingSecondary} {(template.LV_Unit == (int)UnitType.Ohms ? "(O)" : "(mO)")}";
                        txtHVResis.Text = template.HV_1U;
                        txtLVResis.Text = template.LV_1U;
                        await BindDropdown(cmbHvCurrent, "HVCurrent", template.HV_TestCurrent != 0 ? template.HV_TestCurrent : (int?)null);
                        await BindDropdown(cmbLvCurrent, "HVCurrent", template.LV_TestCurrent != 0 ? template.LV_TestCurrent : (int?)null);
                        txtTolerence.Text = template.AcceptanceTolerence;

                        // Voltage Ratio Test
                        // Volt_app.Text = templateData.volappvolt.ToString();

                        /// Insulation Resistance Test
                        await BindDropdown(cmbTime, "Time", template.InsulationTime);
                        await BindDropdown(cmb_prim_e, "IR", template.HvtoE);
                        await BindDropdown(Cmb_sec_e, "IR", template.LVtoE);
                        await BindDropdown(cmb_prim_sec, "IR", template.HVtoLV);

                        // No Load Loss Test
                        chkctpt.CheckState = template.CTRatio == 0 ? CheckState.Unchecked : CheckState.Checked;
                        await BindDropdown(cmbctRatio, "CT", template.CTRatio);
                        await BindDropdown(cmbptRatio, "PT", template.PTRatio);
                        txtGuarNoLoadLoss.Text = template.NoLoadLoass;
                        txtGuarNoLoadLossCurr.Text = template.NoLoadCurrent;

                        // Load Loss Test
                        chkctptLoadLoss.CheckState = template.CTRatioLoadLoss == 0 ? CheckState.Unchecked : CheckState.Checked;
                        await BindDropdown(cmbctRatioLoadLoss, "CTLoadLoss", template.CTRatioLoadLoss);
                        await BindDropdown(cmbptRatioLoadLoss, "PT", template.PTRatioLoadLoss);
                        txtLoadLossGuar.Text = template.GuaranteedLoadLoss100.ToString();

                        // IOVT Test
                        chkctptInduced.CheckState = template.CTRatioIOVT == null ? CheckState.Unchecked : CheckState.Checked;
                        await BindDropdown(cmbctRatioInduced, "CT", template.CTRatioIOVT);
                        await BindDropdown(cmbptRatioInduced, "PT", template.PTRatioIOVT);
                        txtInducedFreq.Text = template.FrqIOVT.ToString();
                        txtInducedTime.Text = template.Time.ToString();

                        // High Voltage Test
                        await BindDropdown(cmbTimeSourceTest, "Time", template.TimeVoltageTest);
                        txtSourcehv.Text = template.HV_IOVT.ToString();
                        txtSourcelv.Text = template.LV_IOVT.ToString();

                        if (str == "LV")
                        {
                            btnTestingParameter.Visible = true;
                        }
                        else if (str == "HV")
                        {
                            rated_frq = (int)template.Frequency;
                            btnTestingParameter2.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        private string _Set_Current_Range(decimal _value, UnitType _unit)
        {
            try
            {
                // Handle milliOhms logic first
                if (_unit == UnitType.milliOhms)
                {
                    return "10.0";
                }

                // Handle Ohms logic
                if (_unit == UnitType.Ohms)
                {
                    if (_value <= 2.5m)
                        return "10.0";

                    if (_value >= 2.6m && _value <= 4.9999m)
                        return "5.0";

                    if (_value >= 5.0m && _value <= 9.9999m)
                        return "2.0";

                    if (_value >= 10.0m && _value <= 14.9999m)
                        return "1.0";

                    if (_value >= 15.0m && _value <= 24.9999m)
                        return "0.5";

                    if (_value >= 25.0m && _value <= 200.0m)
                        return "0.100";

                    return "10.0"; // Default within Ohms if no range matches
                }

                return "10.0"; // Final fallback if Unit is undefined
            }
            catch (Exception ex)
            {
                return "10.0"; // Ensure a value is returned even on error
            }
        }
        private async Task Instrumentsetting()
        {
            try
            {
                var instrumentSettings = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();

                if (instrumentSettings != null && instrumentSettings.Any())
                {
                    foreach (var instrument in instrumentSettings)
                    {
                        switch (instrument.InstrumentType)
                        {
                            case "RO":
                                if (instrument.Id == 31)
                                {
                                    ChkVector.Enabled = true;
                                }
                                else
                                {
                                    ChkVector.Enabled = true;
                                }
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        #region LVSide Start Test
        private async Task StartTest()
        {
            try
            {
                // 1. Block frozen designs from LV testing
                if (_isFrozenLV)
                {
                    MessageBox.Show(
                        $"Design is frozen for serial number '{GlobalState.SerialNo}'.\nTest data editing is not allowed.",
                        "Design Frozen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. PLC Operation
                if (PanelOn)
                {
                    if (UtilityClass.IsPlcConnected())
                    {
                        var plcIp = UtilityClass.GetConfig("PlcIP");
                        var st1 = new PLCEthernetReadWrite(plcIp);
                        if (st1 != null)
                        {
                            st1.writeword("40101", 0);
                            st1.writeword("40102", 0);
                            st1.writeword("40003", 0);
                            st1.writeword("40004", 0);
                            st1.modcom.TCPClose();
                        }
                    }

                    StartTest_1 = true;
                    //pnlStartLVTest.Visible = true;
                    GC.Collect();

                    //if (Maindisplayclose)
                    //{
                    //    FrmBulkMain.BtnEditCust.Enabled = true;
                    //    FrmBulkMain.BtnPrint.Enabled = true;
                    //    FrmBulkMain.BtnClose.Enabled = true;
                    //    FrmBulkMain.CmbCustmor.Enabled = true;
                    //    FrmBulkMain.Button1.Enabled = true;
                    //    FrmBulkMain.BtnGenLOT.Enabled = true;
                    //    Teststarted = 0;
                    //}

                    btnToggleSplitter.Enabled = true;


                    htable();

                    // Programmatic click of Button2
                    BtnToggleSplitter_Click(btnToggleSplitter, new EventArgs());

                    _isexist = false;
                    _tempsrno1 = GlobalState.SerialNo; // FrmBulkMain.cmbHVsrno.Text (Commented on 8-April-2021)

                    // Re-fill the ComboBox and restore the selected serial number
                    //ComboFill(FrmBulkMain.cmbHVsrno, "select MainDETID,srno from BulkMainDET where test_flag=1", "srno", "maindetid");
                    cmbHVsrno.Text = _tempsrno1;
                    _isexist = true;

                    if (Part1 == true)
                    {
                        if (Part2 == false)
                        {
                            timer1.Enabled = true;
                        }
                        Part1 = false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("StartTest", ex);
            }
        }
        private async void ListView1_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    //pnlLeftSlider  is a ListView
            //    if (pnlLeftSlider.SelectedItems.Count == 0) return;

            //    var selectedItem = pnlLeftSlider.SelectedItems[0];
            //    SerialNo = selectedItem.Text;

            //    // 2. Update Image Indexes for ListView1
            //    foreach (ListViewItem L in pnlLeftSlider.Items)
            //    {
            //        if (L.ImageIndex == 4)
            //        {
            //            L.ImageIndex = 5;
            //        }
            //        else
            //        {
            //            // In C#, string comparison is ==
            //            L.ImageIndex = (L.Text == SerialNo) ? 5 : 3;
            //        }
            //    }

            //    // 3. Logic for ListView2 synchronization
            //    if (SerialNo == SerialNo1)
            //    {
            //        pnlRightSlider.SelectedItems.Clear();
            //        SerialNo1 = "";
            //        foreach (ListViewItem L in pnlRightSlider.Items)
            //        {
            //            L.ImageIndex = 3;
            //        }
            //    }

            //    // 4. Tap Changer Logic
            if (pnlLeftSlider.FocusedItem != null)
                GlobalState.SerialNo = pnlLeftSlider.FocusedItem.Text;

            // Check LV freeze state and apply UI
            if (!string.IsNullOrEmpty(GlobalState.SerialNo))
            {
                bool lvFrozen = await CheckFreezeStateAsync(GlobalState.SerialNo);
                ApplyLvFreezeUI(lvFrozen);
            }

            if (!string.IsNullOrEmpty(GlobalState.SerialNo))
            {
                // Replace GetDataTable with your async service/repository
                var tapChangerId = manufacturers.FirstOrDefault(m => m.Id == GlobalState.BulkMainID)?.TapChanger;
                if (tapChangerId.HasValue) // Ensure tapChangerId is not null  
                {
                    var tapChangerType = await _masterDataService.GetMasterValueById(tapChangerId.Value);
                    TapChanger = tapChangerType;

                    if (tapChangerType != "NONE")
                    {
                        Label26_LV.Visible = true;
                        cmbTapLV.Visible = true;
                        cmbTapLV.Items.Clear();

                        int serialNo = GlobalState.BulkMainID;
                        // Fetch tap details
                        var tapList = (await _transformerService.GetVoltageRatioBySerialNoAsync(GlobalState.SerialNo)).ToList();

                        for (int i = 0; i < tapList.Count; i++)
                        {
                            var row = tapList[i];

                            if (row.VolVariation == "0")
                            {
                                index_select1 = i;
                                cmbTapLV.Items.Add($"{row.TapNo} (NOR)");
                            }
                            else
                            {
                                cmbTapLV.Items.Add(row.TapNo.ToString());
                            }
                        }

                        if (cmbTapLV.Items.Count > 0)
                            cmbTapLV.SelectedIndex = index_select1;
                    }
                    else
                    {
                        GlobalState._TapNo1 = 3;
                        Label26_LV.Visible = false;
                        cmbTapLV.Visible = false;
                        if (dgvWindingResistance.Rows.Count > 0)
                            dgvWindingResistance.Rows[0].Cells[0].Value = "3";
                        if (dgvVoltageRatio.Rows.Count > 0)
                            dgvVoltageRatio.Rows[0].Cells[0].Value = "3";
                    }

                    // cmbTapLV stays hidden and never fires SelectedIndexChanged when there's
                    // no tap changer, so the LV read-only state has to be (re)applied here too.
                    // ApplyLVResDisableState() computes fresh from TapChanger/current tap each
                    // call, so this is always correct regardless of what ran before it.
                    ApplyLVResDisableState();
                }
            }
            btnSelectTest.Visible = true;
            //}
            //catch (Exception ex)
            //{
            //}
        }

        private async void pnlLeftSlider_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (pnlLeftSlider.FocusedItem == null) return;

                maintimecompleted = false;
                chkVector_1.Enabled = false;
                formloaded = false;
                pnlTestParameter.Visible = true;
                MainID = _selectedManufacturer?.Id ?? 0;
                GlobalState.SerialNo = pnlLeftSlider.FocusedItem.Text;
                Txt_Trafosrno.Text = GlobalState.SerialNo;

                // Set composite key context and reload grids for this serial
                _savedWindingResistanceId = 0;
                _savedVoltageRatioId = 0;
                _savedInsulationId = 0;
                _savedNoLoadLossId = 0;
                _savedLoadLossId = 0;
                _savedInducedOverVoltageId = 0;
                _savedHighVoltageId = 0;
                _currentLotId = Convert.ToInt32(cmbLotNo.SelectedValue);
                _currentSerialNumber = GlobalState.SerialNo;
                label45.Text = _currentSerialNumber;

                foreach (ListViewItem L in pnlLeftSlider.Items)
                    L.ImageIndex = (L.Text == GlobalState.SerialNo) ? 1 : 0;

                // TemplateMaster (DesignDataEntity) -> populate Cmbpartno
                var templates = (await _designDataService.GetAllAsync()).ToList();
                Cmbpartno.DataSource = templates;
                Cmbpartno.DisplayMember = "Value";
                Cmbpartno.ValueMember = "Id";
                formloaded = true;
                Txt_Trafosrno.Text = pnlLeftSlider.SelectedItems[0].Text;
                var templateName = await _designDataService.GetTemplateNameBySerialNoAsync(GlobalState.SerialNo);
                if (!string.IsNullOrEmpty(templateName))
                {
                    Cmbpartno.Text = templateName;
                }
                Cmbpartno_SelectedIndexChanged(Cmbpartno, EventArgs.Empty);

                await StartTest();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in pnlLeftSlider_DoubleClick", ex);
            }
        }

        private async void pnlLeftSlider_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                // AscW(e.KeyChar) = 13 is the 'Enter' key
                if (e.KeyChar == (char)Keys.Enter)
                {
                    // Awaiting StartTest since it was previously converted to an async Task
                    await StartTest();
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        #region HVSide Start Test
        private async Task StartTest1()
        {
            try
            {
                // Block frozen designs from (re-)entering HV testing — mirrors StartTest()'s LV-side
                // guard. _isFrozenHV is refreshed for the current GlobalState.SerialNo1 by whichever
                // handler ran just before this (pnlRightSlider_Click/_DoubleClick, cmbHVsrno_SelectedIndexChanged).
                if (_isFrozenHV)
                {
                    MessageBox.Show(
                        $"Design is frozen for serial number '{GlobalState.SerialNo1}'.\nTest data editing is not allowed.",
                        "Design Frozen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    pnlHvTestParameters.Visible = false;
                    return;
                }

                // 2. PLC Operation
                if (PanelOn)
                {
                    if (!string.IsNullOrEmpty(GlobalState.SerialNo1))
                    {
                        if (UtilityClass.IsPlcConnected())
                        {
                            var plcIp = UtilityClass.GetConfig("PlcIP");
                            var plcfirst = new PLCEthernetReadWrite(plcIp);
                            if (plcfirst != null)
                            {
                                plcfirst.writeword("40004", 0);
                                plcfirst.writeword("40005", 0);
                                plcfirst.modcom.TCPClose();
                            }
                        }

                        StartTest_2 = true;
                        //btnHvStart.Visible = true;
                        //if (Maindisplay1close)
                        //{
                        //    FrmBulkMain.BtnEditCust.Enabled = true;
                        //    FrmBulkMain.BtnPrint.Enabled = true;
                        //    FrmBulkMain.BtnClose.Enabled = true;
                        //    FrmBulkMain.CmbCustmor.Enabled = true;
                        //    FrmBulkMain.Button1.Enabled = true;
                        //    FrmBulkMain.BtnGenLOT.Enabled = true;
                        //    Teststarted = 0;
                        //}

                        //FrmBulkMain.Button4.Enabled = true;

                        //MyBtnMagBal.Image = Properties.Resources.BluePng;
                        //MyBtnNoLoad.Image = Properties.Resources.BluePng;
                        //MyBtnLoadLoss.Image = Properties.Resources.BluePng;
                        //MyBtnIOVT.Image = Properties.Resources.BluePng;
                        //MyBtnHV.Image = Properties.Resources.BluePng;

                        htable();

                        // Triggering the Button4 click event
                        BtnRightSlider_Click(btnRightSlider, new EventArgs());

                        if (Part2 == true)
                        {
                            if (Part1 == false)
                            {
                                timer1.Enabled = true;
                            }
                            Part2 = false;
                            cmbHVsrno.Enabled = true;
                        }
                        else
                        {
                            cmbHVsrno.Text = GlobalState.SerialNo1;
                        }

                        //_formopen = true;
                        //btnHvStart.BringToFront();
                    }
                }
                pnlHvTestParameters.Visible = true;
            }
            catch (Exception ex)
            {
            }
        }
        private async void pnlRightSlider_Click(object sender, EventArgs e)
        {
            try
            {
                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = false;
                btnHvStart.Visible = false;

                pnlHvTestParameters.Visible = true;
                pnlHvTestParameters.BringToFront();
                // Safety check: Ensure an item is selected
                if (pnlRightSlider.SelectedItems.Count > 0)
                {
                    GlobalState.SerialNo1 = pnlRightSlider.SelectedItems[0].Text;
                    _currentSerialNumber = GlobalState.SerialNo1;

                    bool hvSliderFrozen = await CheckFreezeStateAsync(GlobalState.SerialNo1);
                    ApplyHvFreezeUI(hvSliderFrozen);

                    // Update ListView2 Image Indexes
                    foreach (ListViewItem L in pnlRightSlider.Items)
                    {
                        if (L.ImageIndex == 0)
                        {
                            L.ImageIndex = 1;
                        }
                        else
                        {
                            L.ImageIndex = (L.Text == GlobalState.SerialNo1) ? 1 : 2;
                        }
                    }

                    // Logic to clear ListView1 if the same Serial Number is found
                    if (GlobalState.SerialNo1 == GlobalState.SerialNo)
                    {
                        pnlLeftSlider.SelectedItems.Clear();
                        GlobalState.SerialNo = "";
                        foreach (ListViewItem L in pnlLeftSlider.Items)
                        {
                            L.ImageIndex = 3;
                        }
                    }
                }

                // Process Tap Changer Logic
                if (!string.IsNullOrEmpty(GlobalState.SerialNo1))
                {
                    var tapChangerId = manufacturers.FirstOrDefault(m => m.Id == GlobalState.BulkMainID)?.TapChanger;
                    if (!tapChangerId.HasValue || tapChangerId.Value == 0)
                    {
                        label114.Visible = false;
                        CmbTapHV.Visible = false;
                        TapChanger = "NONE";
                    }
                    else
                    {
                        var tapChangerType = await DbScopeAsync(sp => (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(tapChangerId.Value));
                        TapChanger = tapChangerType;

                        if (tapChangerType != "NONE")
                        {
                            label114.Visible = true;
                            CmbTapHV.Visible = true;
                            CmbTapHV.Items.Clear();
                            index_select2 = 0;

                            var tapData = await DbScopeAsync(sp => (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetVoltageRatioBySerialNoAsync(GlobalState.SerialNo1));
                            var tapList = tapData.ToList();

                            // Only show taps that have winding resistance test data
                            var wrTests = await DbScopeAsync(sp =>
                                (_testManager).GetWindingResistancesBySerialAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber));
                            var wrTapSet = new HashSet<string>(
                                (wrTests ?? Enumerable.Empty<WindingResistanceTest>())
                                    .Select(w => w.Tap?.Trim() ?? ""),
                                StringComparer.OrdinalIgnoreCase);

                            for (int i = 0; i < tapList.Count; i++)
                            {
                                string tapNoStr = tapList[i].TapNo.ToString();
                                if (!wrTapSet.Contains(tapNoStr)) continue;
                                // HV tap changer testing only ever runs off-normal taps 1 and 7 plus
                                // the normal tap 3 — no other tap positions belong in this combo.
                                if (tapNoStr != "1" && tapNoStr != "3" && tapNoStr != "5" && tapNoStr != "7") continue;

                                if ((tapList[i].VolVariation).ToString() == "0")
                                {
                                    index_select2 = CmbTapHV.Items.Count;
                                    CmbTapHV.Items.Add($"{tapNoStr} (NOR)");
                                }
                                else
                                {
                                    CmbTapHV.Items.Add(tapNoStr);
                                }
                            }
                            if (CmbTapHV.Items.Count > 0)
                                CmbTapHV.SelectedIndex = index_select2;
                        }
                        else
                        {
                            GlobalState._TapNo2 = 0;
                            label114.Visible = false;
                            CmbTapHV.Visible = false;
                            txtTapNo.Text = "0";
                            txtLoadLossTap.Text = "0";
                        }
                    }

                    // CmbTapHV stays hidden and never fires SelectedIndexChanged when there's
                    // no tap changer, so the LV read-only state has to be (re)applied here too.
                    // ApplyLVResDisableState() computes fresh from TapChanger/current tap each
                    // call, so this is always correct regardless of what ran before it.
                    ApplyLVResDisableState();
                }
                // btnSelectTestHv.Visible = true;
            }
            catch (Exception ex)
            {
            }
        }
        #endregion


        private async void pnlRightSlider_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = false;
                btnHvStart.Visible = false;

                pnlHvTestParameters.Visible = false;
                //pnlHvTestParameters.BringToFront();
                formloaded = false;

                // Check if FocusedItem exists to avoid NullReferenceException
                if (pnlRightSlider.FocusedItem != null)
                {
                    // Equivalent to: SerialNo1 = ListView2.FocusedItem.Text
                    GlobalState.SerialNo1 = pnlRightSlider.FocusedItem.Text;
                    cmbHVsrno.Text = GlobalState.SerialNo1;
                    _currentSerialNumber = GlobalState.SerialNo1;
                    // Manually trigger the SelectedIndexChanged logic and wait for it to finish
                    // (previously fired-and-forgot, which raced GrpSelectHV/CmbTapHV visibility
                    // against btnOKhv_Click — see LoadHvSerialAsync).
                    await LoadHvSerialAsync();

                    maintimecompleted = true;
                    formloaded = true;

                    await StartTest1();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private async void pnlRightSlider_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                // Check if the 'Enter' key was pressed (ASCII 13)
                if (e.KeyChar == (char)Keys.Enter)
                {
                    await StartTest1();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private async void btnEditTransformer_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (GlobalState.BulkMainID == 0)
                {
                    MessageBox.Show("Please select a Customer first.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Build the form with all required services
                var frmEdit = new NewTransformerForm(
                    _transformerService,
                    _masterDataService,
                    _designDataService,
                    "Edit Transformer",
                    _userManagementService,
                    _logger);

                // Fit to working area (same as TransformerTestingForm)
                var workArea = Screen.GetWorkingArea(this);
                frmEdit.StartPosition = FormStartPosition.Manual;
                frmEdit.Size = workArea.Size;
                frmEdit.Location = workArea.Location;
                frmEdit.WindowState = FormWindowState.Maximized;

                // Load existing transformer data after defaults finish (set before Show so Load event sequences correctly)
                frmEdit.TransformerIdToLoad = GlobalState.BulkMainID;

                // When edit form closes, bring TransformerTestingForm back to front
                frmEdit.FormClosed += (s, ev) =>
                {
                    this.Enabled = true;
                    this.WindowState = FormWindowState.Maximized;
                    SetFontRecursive(this, 10F);
                    this.BringToFront();
                    this.Activate();
                };

                // Disable this form while edit is open (keeps it in background, same mode)
                this.Enabled = false;
                frmEdit.Show();
            }
            catch (Exception ex)
            {
                this.Enabled = true;
                _logger.LogError("TransformerTestingForm.btnEditTransformer_Click_1", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSelectTestUseHV_Click(object sender, EventArgs e)
        {
            try
            {
                HTHT.Clear();

                foreach (Control cnt in PnlSelectTest1.Controls)
                {
                    if (cnt is System.Windows.Forms.CheckBox chk && chk.Checked && htauto.ContainsKey(cnt.TabIndex))
                        HTHT.Add(cnt.TabIndex, htauto[cnt.TabIndex]);
                }

                fil_Test_paramter(txthv_templatename.Text, "HV");

                // Write selected HV tap value into tap textboxes
                if (CmbTapHV.Visible && !string.IsNullOrEmpty(CmbTapHV.Text))
                {
                    string tapVal = CmbTapHV.Text;
                    txtTapNo.Text = tapVal;
                    txtLoadLossTap.Text = tapVal;
                }
                else
                {
                    txtTapNo.Text = GlobalState._TapNo2.ToString();
                    txtLoadLossTap.Text = GlobalState._TapNo2.ToString();
                }

                GlobalState._TestNo2 = 0;
                GrpSelectHV.Visible = false;
                btnHvStart.Visible = true;
                btnHvStart.BringToFront();
                timer1.Enabled = true;
                if (!backgroundWorker1.IsBusy)
                    backgroundWorker1.RunWorkerAsync();

            }
            catch (Exception ex)
            {
                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = false;
                pnlHvTestParameters.Visible = false;
                btnHvStart.Visible = true;
                btnHvStart.BringToFront();
            }
        }

        // Treats "NOR" as the Normal tap marker, plus a bare numeric match against the
        // resolved Normal tap number — covers items saved without any suffix (e.g. plain "3").
        private bool IsNorTapText(string text) =>
            !string.IsNullOrEmpty(text) &&
            (text.Contains("NOR") || VBVal.Val(text) == _Tap_Normal);

        // LV resistance columns (LVUN, LVVN, LVWN) are always editable when there's no tap
        // changer, and editable only on the Normal ("3 (NOR)") tap when there is one.
        // Computed fresh from TapChanger + the current tap combos on every call — nothing is
        // cached — so this is correct no matter which load path or event handler calls it,
        // and it works even for combos that are hidden (no tap changer) and never fire
        // SelectedIndexChanged.
        private void ApplyLVResDisableState()
        {
            bool tapChangerActive = !string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE";
            bool isNorTap = IsNorTapText(cmbTapLV.Text) || IsNorTapText(CmbTapHV.Text);
            bool disable = tapChangerActive && !isNorTap;

            if (dgvWindingResistance.Columns.Count > 7)
            {
                dgvWindingResistance.Columns[5].ReadOnly = disable;
                dgvWindingResistance.Columns[6].ReadOnly = disable;
                dgvWindingResistance.Columns[7].ReadOnly = disable;
            }
        }

        private async void cmbTapLV_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var voltageVariations = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetVoltageRatioBySerialNoAsync(GlobalState.SerialNo));

                var tapChangerValue = await DbScopeAsync(sp =>
                  (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                      .GetMasterValueById(transformer.TapChanger));
                TapChanger = tapChangerValue;

                if (tapChangerValue == "NONE")
                    _Tap_Normal = 0;
                else
                {
                    var normalTap = voltageVariations?.FirstOrDefault(v => v.VolVariation == "0");
                    _Tap_Normal = normalTap?.TapNo ?? 0;
                }

                GlobalState._TapNo1 = VBVal.Val(cmbTapLV.Text);
                // Resolve the NOR tap number from items (e.g. "3 (NOR)" or bare "3" → 3)
                //for (int i = 0; i < cmbTapLV.Items.Count; i++)
                //{
                //    var itemText = cmbTapLV.Items[i].ToString()!;
                //    if (itemText.Contains("NOR") || VBVal.Val(itemText) == 3)
                //        _Tap_Normal = VBVal.Val(itemText);
                //}

                // Reset HV column colors when tap changes
                if (dgvWindingResistance.Rows.Count > 0)
                {
                    foreach (DataGridViewCell cell in dgvWindingResistance.Rows[0].Cells)
                    {
                        if (cell.ColumnIndex is 2 or 3 or 4)
                            cell.Style.BackColor = Color.Empty;
                    }
                }

                // --- Tap Selection & Resistance Disable Logic ---
                ApplyLVResDisableState();

                // --- Detailed UI & Phase Logic ---
                if (!IsNorTapText(cmbTapLV.Text))
                {
                    GlobalState._TapNo1 = VBVal.Val(cmbTapLV.Text);

                    // Update tap column in winding grid; load saved VR row for this tap (or clear for new tap)
                    string tapText = cmbTapLV.Text;
                    if (dgvWindingResistance.Rows.Count > 0)
                        dgvWindingResistance.Rows[0].Cells[0].Value = tapText;
                    await LoadVoltageRatioForTapAsync(tapText);

                    // null TapChanger treated same as "NONE"
                    if (string.IsNullOrEmpty(TapChanger) || TapChanger == "NONE")
                    {
                        ChkInsulation.Enabled = true;
                        ChkInsulation.CheckState = CheckState.Checked;
                    }
                    else
                    {
                        ChkInsulation.Enabled = false;
                        ChkInsulation.CheckState = CheckState.Unchecked;
                    }
                    if (Phase_lV == "Three")
                    {
                        //if (thirdpartyserver)
                        //{
                        //    ChkAll1.Enabled = false;
                        //    chkVector_1.Checked = false;
                        //    ChkInsulation.Checked = false;
                        //    chkVector_1.Enabled = false;
                        //    ChkInsulation.Enabled = false;
                        //    ChkWinding.CheckState = CheckState.Unchecked;
                        //}
                    }
                    else if (Phase_lV == "Single")
                    {
                        ChkVoltage.CheckState = CheckState.Checked;
                        if (tapchng)
                        {
                            ChkWinding.CheckState = CheckState.Checked;
                            ChkInsulation.Enabled = false;
                            ChkInsulation.CheckState = CheckState.Unchecked;
                        }
                        else
                        {
                            if (booster_lv) { GlobalState._TapNo1 = 0; }
                            if (!string.IsNullOrEmpty(nomnl2_lv)) { GlobalState._TapNo1 = 0; }

                            ChkWinding.CheckState = CheckState.Checked;
                            ChkInsulation.Enabled = true;
                            ChkInsulation.CheckState = CheckState.Checked;
                        }
                        chkVector_1.Enabled = false;
                        ChkVector.Enabled = true;
                        ChkVector.CheckState = CheckState.Checked;
                        chkVector_1.CheckState = CheckState.Unchecked;
                    }

                    // Disable insulation for non-NOR taps only when a tap changer is active
                    //if (!string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE")
                    //{
                    //    ChkInsulation.Enabled = false;
                    //    ChkInsulation.CheckState = CheckState.Unchecked;
                    //    panel4.Enabled = false;
                    //}
                    //else
                    //{
                    //    panel4.Enabled = true;
                    //}
                }
                else
                {
                    // Logic for "NOR" (Normal) Tap
                    GlobalState._TapNo1 = VBVal.Val(cmbTapLV.Text);
                    ChkAll1.Enabled = true;
                    ChkInsulation.Enabled = true;
                    ChkInsulation.Checked = true;
                    panel4.Enabled = true;
                    ChkWinding.CheckState = CheckState.Checked;

                    string norTapText = GlobalState._TapNo1.ToString();
                    if (dgvWindingResistance.Rows.Count > 0)
                        dgvWindingResistance.Rows[0].Cells[0].Value = norTapText;
                    await LoadVoltageRatioForTapAsync(norTapText);

                    if (Phase_lV == "Single")
                    {
                        if (!tapchng)
                        {
                            GlobalState._TapNo1 = 3;
                        }
                        else if (booster_lv)
                        {
                            GlobalState._TapNo1 = 3;
                        }
                        chkVector_1.Enabled = false;
                        ChkVector.Enabled = true;
                        ChkVector.CheckState = CheckState.Checked;
                        chkVector_1.CheckState = CheckState.Unchecked;
                    }
                }

                await LoadRatedVoltageForTapAsync();

                // Reload LV grid data for the newly selected tap (per-tap data isolation)
                if (!string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE"
                    && _currentLotId > 0 && !string.IsNullOrEmpty(_currentSerialNumber))
                {
                    await LoadLVTestDataAsync();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private async void CmbTapHV_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GlobalState._TapNo2 = VBVal.Val(CmbTapHV.Text);

                if (!string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE")
                {
                    // Tap changer active: NOR tap → all tests enabled; any other tap → Load Loss only
                    bool isNorTap = CmbTapHV.Text.Contains("NOR") || CmbTapHV.Text.Contains("3");
                    chkNoLoadLoss.Enabled = isNorTap;
                    chkiov.Enabled = isNorTap;
                    ChkHV.Enabled = isNorTap;
                    chkLV.Enabled = isNorTap;
                    chkll.Enabled = true;
                    chkAll2.Enabled = true;
                    if (!isNorTap)
                    {
                        chkNoLoadLoss.Checked = false;
                        chkiov.Checked = false;
                        ChkHV.Checked = false;
                        chkLV.Checked = false;
                    }
                }
                else
                {
                    // TapChanger == NONE: default tap 0, hide combo, all tests enabled
                    GlobalState._TapNo2 = 0;
                    CmbTapHV.Visible = false;
                    label114.Visible = false;
                    chkNoLoadLoss.Enabled = true;
                    chkiov.Enabled = true;
                    ChkHV.Enabled = true;
                    chkLV.Enabled = true;
                    chkll.Enabled = true;
                    chkAll2.Enabled = true;
                }
                ApplyLVResDisableState();

                // Reflect selected HV tap into the tap textboxes
                string hvTapText = GlobalState._TapNo2.ToString();
                txtTapNo.Text = hvTapText;
                txtLoadLossTap.Text = hvTapText;

                // Reload HV grid data for the newly selected tap (per-tap data isolation)
                if (!string.IsNullOrEmpty(TapChanger) && TapChanger != "NONE"
                    && _currentLotId > 0 && !string.IsNullOrEmpty(_currentSerialNumber))
                {
                    await LoadHVTestDataAsync();
                }
            }
            catch (Exception ex)
            {
            }
        }
        private async void btnOKhv_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cmbctRatio.Text))
                {
                    MessageBox.Show("Please Select CT & PT For All Test");
                    return;
                }

                if (UtilityClass.IsPlcConnected())
                {
                    var plcIp = UtilityClass.GetConfig("PlcIP");
                    var deadManSWBypassLV = new PLCEthernetReadWrite(plcIp);
                    if (deadManSWBypassLV != null)
                    {
                        deadManSWBypassLV.writeword("40005", 4096);
                        deadManSWBypassLV.modcom.TCPClose();
                    }
                }

                var _transformer = await _transformerService.GetByIdAsync(GlobalState.BulkMainID);
                if (_transformer != null)
                {
                    _transformer.NoLoadLoass = txtGuarNoLoadLoss.Text;
                    _transformer.NoLoadCurrent = txtGuarNoLoadLossCurr.Text;
                    _transformer.CTRatio = chkctpt.Checked ? GetSelectedId(cmbctRatio) : 0;
                    _transformer.PTRatio = chkctpt.Checked ? GetSelectedId(cmbptRatio) : 0;
                    _transformer.GuaranteedLoadLoss100 = decimal.Parse(txtLoadLossGuar.Text);
                    _transformer.CTRatioLoadLoss = chkctptLoadLoss.Checked ? GetSelectedId(cmbctRatioLoadLoss) : 0;
                    _transformer.PTRatioLoadLoss = chkctptLoadLoss.Checked ? GetSelectedId(cmbptRatioLoadLoss) : 0;
                    _transformer.CTRatioIOVT = chkctptInduced.Checked ? GetSelectedId(cmbctRatioInduced) : 0;
                    _transformer.PTRatioIOVT = chkctptInduced.Checked ? GetSelectedId(cmbptRatioInduced) : 0;
                    _transformer.FrqIOVT = decimal.Parse(txtInducedFreq.Text);
                    _transformer.Time = decimal.Parse(txtInducedTime.Text);
                    _transformer.TimeVoltageTest = GetSelectedId(cmbTimeSourceTest);
                    _transformer.HV_IOVT = decimal.Parse(txtSourcehv.Text);
                    _transformer.LV_IOVT = decimal.Parse(txtSourcelv.Text);

                    await _transformerService.UpdateAsync(_transformer);
                }
                var updatedData = await DbScopeAsync(sp =>
                  (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(GlobalState.BulkMainID));
                if (updatedData != null)
                {
                    transformer = updatedData;
                }

                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = true;
            }
            catch (Exception ex)
            {
            }
        }

        private void btnTestingParameter2_Click(object sender, EventArgs e)
        {
            try
            {
                pnlHvTestParameters.Visible = true;
            }
            catch (Exception ex)
            {
            }
        }

        private void txtInducedFreq_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (double.TryParse(txtInducedFreq.Text, out double frequency) && frequency != 0)
                {
                    // Formula: (120 * Rated Frequency) / Applied Frequency
                    // Math.Round(value, decimals) returns a double; .ToString() converts it back for the TextBox
                    double result = Math.Round((120 * rated_frq) / frequency, 0);
                    txtInducedTime.Text = result.ToString();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void chkctpt_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkctpt.Checked)
                {
                    cmbctRatio.Enabled = true;
                    cmbptRatio.Enabled = true;
                }
                else
                {
                    cmbctRatio.Enabled = false;
                    cmbptRatio.Enabled = false;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void chkctptLoadLoss_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkctptLoadLoss.Checked)
                {
                    cmbctRatioLoadLoss.Enabled = true;
                    cmbptRatioLoadLoss.Enabled = true;
                }
                else
                {
                    cmbctRatioLoadLoss.Enabled = false;
                    cmbptRatioLoadLoss.Enabled = false;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void chkctptInduced_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkctptInduced.Checked)
                {
                    cmbctRatioInduced.Enabled = true;
                    cmbptRatioInduced.Enabled = true;
                }
                else
                {
                    cmbctRatioInduced.Enabled = false;
                    cmbptRatioInduced.Enabled = false;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void txtHVResis_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtHVResis.Text))
                {
                    cmbHvCurrent.Text = _Set_Current_Range(decimal.Parse(txtHVResis.Text), UnitType.Ohms);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void txtLVResis_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtLVResis.Text))
                {
                    cmbLvCurrent.Text = _Set_Current_Range(decimal.Parse(txtLVResis.Text), UnitType.Ohms);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                // --- 1. Emergency Stop / Connection Status ---
                if (emer)
                {
                    ShowHvStatus("⚠ Emergency Stopped", Color.Red);
                    pnlHvTestParameters.Visible = false;
                    GrpSelectHV.Visible = false;
                }
                else if (_con1 || _con2)
                {
                    ShowHvStatus("Connection Open", Color.DarkOrange);
                }
                else
                {
                    HideHvStatus();
                }

                // --- 2. Meter & Panel Status ---
                // SplitContainer2.Panel1.Enabled = true; // Set to true as per your VB comment

                // --- 3. Safety Interlocks & Error Messages (Flattened) ---
                string errorMsg = "";
                bool shouldDisable = true;

                if (dead_switch)
                {
                    errorMsg = "Dead Man Switch Open";
                }
                else if (GlobalState.RTDMsgDisplay)
                {
                    // VB: neither RTD case sets Me.Enabled = False
                    shouldDisable = false;
                    if (GlobalState.RTDMsgDisplayMsg == 1)
                    {
                        errorMsg = "Make sure about RTD is not connected on TUT.";
                    }
                    else
                    {
                        errorMsg = "Please Remove The RTD.";
                    }
                }
                else if (_partition) { errorMsg = "Partition Closed"; }
                else if (_Crane) { errorMsg = "Crane In Tetsing Area"; }
                else if (_system_curr) { errorMsg = "System Over Current Trip"; }
                else if (_system_Volt_Decreasing)
                {
                    ShowHvStatus("Decreasing Voltage......", Color.DarkOrange);
                    return;
                }
                else if (_system_over_temp) { errorMsg = "External Emergency Pressed"; }
                else if (_system_volt) { errorMsg = "System Over Voltage Trip"; }
                else if (_over_load) { errorMsg = $"Over load Relay No. {_overload_no} Trip"; }
                else if (_contactor) { errorMsg = $"Contactor No. {_contactor_no} Faulty"; }
                else if (_isolator) { errorMsg = $"Isolator Switch No. {_isolator_no} Faulty"; }
                else if (_barricade) { errorMsg = "Barricades Open"; }
                else if (_mastercurrent) { errorMsg = "Master Over Current Trip"; }
                else if (_mcbcurrent || GlobalState._HVTrip || GlobalState._LVTrip)
                {
                    errorMsg = GlobalState._LVTrip ? "LV Over Current Trip" : "HV Over Current Trip";
                }
                else
                {
                    // No errors found — hide popup if open
                    this.Enabled = true;
                    var openMsg = Application.OpenForms.OfType<FrmLVMessgaeBox>().FirstOrDefault();
                    if (openMsg != null && openMsg.Visible)
                        openMsg.Hide();
                    shouldDisable = false;
                }

                HideHvStatus();

                // --- 4. Apply UI Updates ---
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    this.Enabled = !shouldDisable;

                    if (msgbox == null || msgbox.IsDisposed)
                        msgbox = new FrmLVMessgaeBox();
                    msgbox.lblMessage.Text = errorMsg;
                    if (!msgbox.Visible)
                        msgbox.Show(this);
                    msgbox.BringToFront();
                }


            }
            catch (Exception ex)
            {
                //Module1.WriteLog(ex, "FrmBulkMain");
            }
        }


        private void btnSelectTestHv_Click(object sender, EventArgs e)
        {
            try
            {
                GrpSelectHV.Visible = true;
            }
            catch (Exception ex)
            {
                //MsgBox(Convert.ToString(ex.Message))
            }
        }

        private void backgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            try
            {
                do
                {
                    System.Windows.Forms.Application.DoEvents();
                    if (!UtilityClass.IsPlcConnected()) { System.Threading.Thread.Sleep(500); continue; }
                    var plcIp = UtilityClass.GetConfig("PlcIP");
                    PLCEthernetReadWrite plc_emer = new PLCEthernetReadWrite(plcIp);

                    int val40101 = Convert.ToInt32(plc_emer.ReadWord("40101"));
                    if (val40101 == 1)
                    {
                        emer = true;
                    }
                    else
                    {
                        emer = false;
                        int val40182 = Convert.ToInt32(plc_emer.ReadWord("40182"));
                        if (val40182 == 1)
                        {
                            _con1 = true;
                        }
                        else
                        {
                            _con1 = false;
                        }
                        int val40183 = Convert.ToInt32(plc_emer.ReadWord("40183"));
                        if (val40183 == 1)
                        {
                            _con2 = true;
                        }
                        else
                        {
                            _con2 = false;
                        }
                    }

                    int val40102 = Convert.ToInt32(plc_emer.ReadWord("40102"));
                    if (_system_Volt_Decreasing)
                    {
                        Thread.Sleep(2000);
                        val40102 = Convert.ToInt32(plc_emer.ReadWord("40102"));
                    }
                    if (val40102 == 0)
                    {
                        dead_switch = true;
                    }
                    else
                    {
                        dead_switch = false;
                    }

                    int val40114 = Convert.ToInt32(plc_emer.ReadWord("40114"));
                    if (val40114 == 1)
                    {
                        _system_curr = true;
                    }
                    else
                    {
                        _system_curr = false;
                    }

                    int val40115 = Convert.ToInt32(plc_emer.ReadWord("40115"));
                    if (val40115 == 1)
                    {
                        _system_volt = true;
                    }
                    else
                    {
                        _system_volt = false;
                    }

                    int val40116 = Convert.ToInt32(plc_emer.ReadWord("40116"));
                    if (val40116 >= 1 && val40116 <= 60)
                    {
                        _contactor = true;
                        _contactor_no = val40116;
                    }
                    else
                    {
                        _contactor = false;
                    }

                    int val40117 = Convert.ToInt32(plc_emer.ReadWord("40117"));
                    if (val40117 >= 1 && val40117 <= 8)
                    {
                        _over_load = true;
                        _overload_no = val40117;
                    }
                    else
                    {
                        _over_load = false;
                    }

                    int val40118 = Convert.ToInt32(plc_emer.ReadWord("40118"));
                    if (val40118 >= 1 && val40118 <= 6)
                    {
                        _isolator = true;
                        _isolator_no = val40118;
                    }
                    else
                    {
                        _isolator = false;
                    }

                    int val40120 = Convert.ToInt32(plc_emer.ReadWord("40120"));
                    if (val40120 == 1)
                    {
                        _system_Volt_Decreasing = true;
                    }
                    else
                    {
                        _system_Volt_Decreasing = false;
                    }

                    int val40121 = Convert.ToInt32(plc_emer.ReadWord("40121"));
                    if (val40121 == 1)
                    {
                        _system_over_temp = true;
                    }
                    else
                    {
                        _system_over_temp = false;
                    }

                    int val40123 = Convert.ToInt32(plc_emer.ReadWord("40123"));
                    if (val40123 == 1)
                    {
                        _Crane = true;
                    }
                    else
                    {
                        _Crane = false;
                    }

                    int val40124 = Convert.ToInt32(plc_emer.ReadWord("40124"));
                    if (val40124 == 1)
                    {
                        meter_start = true;
                    }
                    else
                    {
                        meter_start = false;
                    }

                    int val40127 = Convert.ToInt32(plc_emer.ReadWord("40127"));
                    if (val40127 == 1)
                    {
                        _partition = true;
                    }
                    else
                    {
                        _partition = false;
                    }

                    int val40129 = Convert.ToInt32(plc_emer.ReadWord("40129"));
                    if (val40129 == 1)
                    {
                        _mastercurrent = true;
                    }
                    else
                    {
                        _mastercurrent = false;
                    }

                    int val40130 = Convert.ToInt32(plc_emer.ReadWord("40130"));
                    if (val40130 == 1)
                    {
                        if (Curr_Windng == "HV")
                        {
                            GlobalState._HVTrip = true;
                            GlobalState._LVTrip = false;
                        }
                        else if (Curr_Windng == "LV")
                        {
                            GlobalState._HVTrip = false;
                            GlobalState._LVTrip = true;
                        }
                    }
                    else
                    {
                        GlobalState._HVTrip = false;
                        GlobalState._LVTrip = false;
                        _mcbcurrent = false;
                    }

                    int val40113 = Convert.ToInt32(plc_emer.ReadWord("40113"));
                    if (val40113 == 1 && StartTest_2 == true)
                    {
                        if (dead_switch == true || emer == true || _system_curr == true || _system_volt == true)
                        {
                            _barricade = false;
                        }
                        else
                        {
                            _barricade = true;
                        }
                    }
                    else
                    {
                        _barricade = false;
                    }

                    plc_emer.modcom.TCPClose();
                    plc_emer = null;
                } while (!workcomp);
                workcomp = false;
            }
            catch (Exception ex)
            {
                //Module1.WriteLog(ex, "FrmBulkMain");
            }
        }

        private async void btnShifttoLv_Click(object sender, EventArgs e)
        {
            try
            {
                var lotTransformers = await _lotService.GetLotTransformersAsync(_currentLotId);
                var lotTransformer = lotTransformers.FirstOrDefault(lt => lt.SerialNumber == GlobalState.SerialNo1);

                if (lotTransformer == null)
                {
                    MessageBox.Show("Please select manufacturer and serial number once again.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if freeze data exists
                var freezeDataExists = await _context.Database
                    .SqlQuery<int>($"SELECT COUNT(*) AS Value FROM FreezeData WHERE MainID = {GlobalState.BulkMainID} AND SrNo = '{GlobalState.SerialNo1}'")
                    .FirstOrDefaultAsync() > 0;

                if (freezeDataExists)
                {
                    MessageBox.Show("You are already freezed data. Unable to transfer data to LV test.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Check if test flag exists. AsNoTracking() + ExecuteUpdateAsync below are
                // deliberate: _context is held for the whole form's lifetime, so a
                // LotTransformers row queried earlier (e.g. via _lotService) can already be
                // sitting in its change tracker. A tracked query for the same primary key
                // returns that cached instance instead of the current DB row — which is how
                // this could read IsCompleted = false here even though SSMS shows 1, if the
                // flag was flipped to true elsewhere (e.g. LotRepository.SetTestCompletedAsync
                // via a different DbContext/scope) after this context first loaded the row.
                var testFlagExists = await _context.LotTransformers
                    .AsNoTracking()
                    .AnyAsync(lt => lt.SerialNumber == GlobalState.SerialNo1 && lt.IsCompleted);

                if (testFlagExists)
                {
                    // ExecuteUpdateAsync issues the UPDATE directly against the database and
                    // never materializes/tracks an entity, so it can't be fooled by a stale
                    // tracked instance the way a fetch-then-SaveChanges round trip could be.
                    await _context.LotTransformers
                        .Where(lt => lt.SerialNumber == GlobalState.SerialNo1 && lt.LotNumber == cmbLotNo.Text)
                        .ExecuteUpdateAsync(s => s.SetProperty(lt => lt.IsCompleted, false));
                }

                pnlHvTestParameters.Visible = false;
                GrpSelectHV.Visible = false;

                cmbLotNo_SelectedIndexChanged(cmbLotNo, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in btnShifttoLv_Click", ex);
            }
        }
        private async void cmbHVsrno_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadHvSerialAsync();
        }

        /// <summary>
        /// Loads the HV serial's template/tap-changer data and updates the related UI
        /// (CmbTapHV, label114, btnSelectTestHv, HV test parameters, etc.).
        /// Extracted out of cmbHVsrno_SelectedIndexChanged so callers (the SelectedIndexChanged
        /// event handler and pnlRightSlider_DoubleClick) can await the same logic instead of
        /// firing it off unawaited. Guarded by _loadingHv so overlapping callers (e.g. Click and
        /// DoubleClick both firing off one double-click gesture) don't race each other.
        /// </summary>
        private async Task LoadHvSerialAsync()
        {
            if (_loadingHv) return;
            _loadingHv = true;
            try
            {
                // VB: If cmbHVsrno.Text = "Select One" Then ... Exit Sub
                if (string.IsNullOrEmpty(cmbHVsrno.Text) || cmbHVsrno.Text == "Select One")
                    if (string.IsNullOrEmpty(cmbHVsrno.Text) || cmbHVsrno.Text == "Select One")
                    {
                        btnSelectTestHv.Visible = false;
                        btnTestingParameter2.Visible = false;
                        return;
                    }

                // VB: bulkmain JOIN TemplateMaster ON a.TemplateID=b.TemplateID WHERE c.SrNo=cmbHVsrno.Text
                // bulkmain -> TransformerService, TemplateMaster -> DesignTemplate
                var transformer = await DbScopeAsync(sp => (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(GlobalState.BulkMainID));
                if (transformer == null) return;

                DesignDataEntity templateData = null;
                if (transformer.TemplateID.HasValue && transformer.TemplateID.Value > 0)
                    templateData = await DbScopeAsync(sp => (sp?.GetRequiredService<DesignTemplate>() ?? _designDataService).GetByIdAsync(transformer.TemplateID.Value));

                bool booster_hv = templateData?.Booster == "B";
                string nomnl2_hv = string.IsNullOrEmpty(templateData?.Nomnl2) ? "" : templateData.Nomnl2;

                if (transformer.Phase != 0)
                {
                    var phaseValue = await DbScopeAsync(sp => (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.Phase));
                    Phase_lV = phaseValue;
                    Phase_hv = phaseValue;
                }

                txthv_templatename.Enabled = false;
                txthv_templatename.Text = templateData?.TemplateName ?? "";

                GlobalState.SerialNo1 = cmbHVsrno.Text;
                _currentSerialNumber = cmbHVsrno.Text;
                //if (cmbHVsrno.SelectedValue is int hvLotId && hvLotId != 0)
                //    _currentLotId = hvLotId;

                // Check HV freeze state and apply UI
                bool hvFrozen = await CheckFreezeStateAsync(GlobalState.SerialNo1);
                ApplyHvFreezeUI(hvFrozen);

                // VB: If Not GlobalState.SerialNo1 = "" Then / If Not txthv_templatename.Text = "" Then
                if (!string.IsNullOrEmpty(GlobalState.SerialNo1))
                {
                    if (!string.IsNullOrEmpty(txthv_templatename.Text))
                    {
                        // VB: If nomnl2_hv = "0" Or nomnl2_hv = "" Then  (outer nested if)
                        if (nomnl2_hv == "0" || nomnl2_hv == "")
                        {
                            // VB: tap_changer from bulkmain (TransformerTest.TapChanger -> master value)
                            var tapChangerValue = transformer.TapChanger != 0
                                ? await DbScopeAsync(sp => (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.TapChanger))
                                : "NONE";
                            TapChanger = tapChangerValue;

                            if (tapChangerValue != "NONE")
                            {
                                label114.Visible = true;
                                CmbTapHV.Visible = true;
                                CmbTapHV.Items.Clear();

                                var tapData = await DbScopeAsync(sp => (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetVoltageRatioBySerialNoAsync(GlobalState.SerialNo1));
                                var tapList = tapData.ToList();
                                for (int i = 0; i < tapList.Count; i++)
                                {
                                    string tapNoStr = tapList[i].TapNo.ToString();
                                    // HV tap changer testing only ever runs off-normal taps 1 and 7 plus
                                    // the normal tap 3 — no other tap positions belong in this combo.
                                    if (tapNoStr != "1" && tapNoStr != "3" && tapNoStr != "5" && tapNoStr != "7") continue;

                                    if (Convert.ToInt32(tapList[i].VolVariation) == 0)
                                    {
                                        index_select2 = CmbTapHV.Items.Count;
                                        CmbTapHV.Items.Add($"{tapNoStr} (NOR)");
                                    }
                                    else
                                    {
                                        CmbTapHV.Items.Add(tapNoStr);
                                    }
                                }
                                if (CmbTapHV.Items.Count > 0)
                                    CmbTapHV.SelectedIndex = index_select2;
                            }
                            else
                            {
                                // VB: Label30.Visible = False / CmbTapHV.Visible = False / _TapNo2 = 0
                                label114.Visible = false;
                                CmbTapHV.Visible = false;
                                GlobalState._TapNo2 = 0;
                                txtTapNo.Text = "0";
                                txtLoadLossTap.Text = "0";
                            }
                        }
                        else
                        {
                            // VB: Else (nomnl2 not "0"/"") -> Label30.Visible = False / CmbTapHV.Visible = False / _TapNo2 = 0
                            label114.Visible = false;
                            CmbTapHV.Visible = false;
                            GlobalState._TapNo2 = 0;
                            txtTapNo.Text = "0";
                            txtLoadLossTap.Text = "0";
                        }

                        // CmbTapHV stays hidden and never fires SelectedIndexChanged when
                        // there's no tap changer, so apply the LV read-only state here too.
                        ApplyLVResDisableState();
                    }
                    btnSelectTestHv.Visible = true;
                    await fil_Test_paramter(txthv_templatename.Text, "HV");
                    // fil_Test_paramter refreshes TapChanger from the template; re-apply now
                    // that it's authoritative for this transformer.
                    ApplyLVResDisableState();
                    //btnTestingParameter2_Click(btnTestingParameter2, EventArgs.Empty);
                    chkAll2.CheckState = CheckState.Unchecked;
                    chkAll2.CheckState = CheckState.Checked;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in LoadHvSerialAsync", ex);
            }
            finally
            {
                _loadingHv = false;
            }
        }

        private async void Cmbpartno_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (formloaded)
                {
                    if (!PanelOn) return;
                    if (string.IsNullOrEmpty(Cmbpartno.Text) || Cmbpartno.Text == "Select One") return;

                    // VB: _lvpartno = Cmbpartno.SelectedValue
                    _lvpartno = Cmbpartno.SelectedValue;
                    maintimecompleted = false;

                    // VB: _tempsrno1 = SerialNo (save previous before overwrite)
                    _tempsrno1 = GlobalState.SerialNo;
                    GlobalState.SerialNo = Txt_Trafosrno.Text;

                    // VB: select booster,nomnl2 from TemplateMaster where TemplateName=Cmbpartno.Text
                    // TemplateMaster -> _designDataService (DesignTemplate)
                    if (!int.TryParse(Cmbpartno.SelectedValue?.ToString(), out int templateId)) return;
                    var templateData = await _designDataService.GetByIdAsync(templateId);

                    // VB: If Not IsDBNull(dt.Rows(0)("booster")) Then ... Else booster_lv=False, nomnl2_lv=0
                    if (templateData?.Booster != null)
                    {
                        booster_lv = templateData.Booster == "B";
                        // VB: IIf(nomnl2 = "", 0, nomnl2) — empty string becomes "0"
                        nomnl2_lv = string.IsNullOrEmpty(templateData.Nomnl2) ? "0" : templateData.Nomnl2;
                    }
                    else
                    {
                        booster_lv = false;
                        nomnl2_lv = "0";
                    }

                    // VB: If Not GlobalState.SerialNo = "" Then
                    if (!string.IsNullOrEmpty(GlobalState.SerialNo))
                    {
                        // VB: If Not Cmbpartno.Text = "Select One" Then (already guarded at top)
                        //// VB: If nomnl2_lv = "0" Or nomnl2_lv = "" Then
                        //if (nomnl2_lv == "0" || nomnl2_lv == "")
                        //{
                        //    // VB: select tap_changer from bulkmain JOIN TemplateMaster JOIN bulkmaindet WHERE SrNo=Txt_Trafosrno.Text
                        //    var transformer = await DbScopeAsync(sp => (sp?.GetRequiredService<TransformerService>() ?? _transformerService).GetByIdAsync(GlobalState.BulkMainID));
                        //    var tapChangerValue2 = transformer?.TapChanger != 0
                        //        ? await DbScopeAsync(sp => (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.TapChanger))
                        //        : "NONE";

                        //    if (tapChangerValue2 != "NONE")
                        //    {
                        //        tapchng = true;
                        //        Label26_LV.Visible = true;
                        //        cmbTapLV.Visible = true;
                        //        cmbTapLV.Items.Clear();

                        //        int steps = int.TryParse(transformer?.VoltageSteps, out int vs) ? vs : 0;
                        //        for (int i = 1; i <= steps; i++)
                        //            cmbTapLV.Items.Add(i.ToString());
                        //        if (cmbTapLV.Items.Count > 0)
                        //            cmbTapLV.SelectedIndex = 0;
                        //    }
                        //    else
                        //    {
                        //        // VB: tapchng=False, Label26_LV.Visible=False, cmbTapLV.Visible=False, _TapNo1=0
                        //        tapchng = false;
                        //        Label26_LV.Visible = false;
                        //        cmbTapLV.Visible = false;
                        //        GlobalState._TapNo1 = 3;
                        //        if (dgvWindingResistance.Rows.Count > 0)
                        //            dgvWindingResistance.Rows[0].Cells[0].Value = "3";
                        //        if (dgvVoltageRatio.Rows.Count > 0)
                        //            dgvVoltageRatio.Rows[0].Cells[0].Value = "3";
                        //    }
                        //}
                        //else
                        //{
                        //    // VB: Else (nomnl2 not "0"/"") -> tapchng=False, hide tap controls
                        //    tapchng = false;
                        //    Label26_LV.Visible = false;
                        //    cmbTapLV.Visible = false;
                        //    GlobalState._TapNo1 = 3;
                        //    if (dgvWindingResistance.Rows.Count > 0)
                        //        dgvWindingResistance.Rows[0].Cells[0].Value = "3";
                        //    if (dgvVoltageRatio.Rows.Count > 0)
                        //        dgvVoltageRatio.Rows[0].Cells[0].Value = "3";
                        //}

                        // VB: BtnSelectTestLV.Visible = True
                        btnSelectTest.Visible = true;
                    }

                    fil_Test_paramter(Cmbpartno.Text, "LV");

                    btnTestingParameter_Click(btnTestingParameter, EventArgs.Empty);

                    cmbTapLV_SelectedIndexChanged(cmbTapLV, EventArgs.Empty);

                    // VB: If Phase_lV = "Single" Then ... Else
                    if (Phase_lV == "Single")
                    {
                        chkVector_1.CheckState = CheckState.Unchecked;
                        ChkVector.CheckState = CheckState.Checked;
                        ChkVector.Enabled = true;
                        chkVector_1.Enabled = false;
                        cmbVoltage.Text = "40";
                    }
                    else
                    {
                        cmbVoltage.Text = "Auto";
                        chkVector_1.CheckState = CheckState.Unchecked;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in Cmbpartno_SelectedIndexChanged", ex);
            }
        }
        private static int GetSelectedId(System.Windows.Forms.ComboBox cmb)
            => cmb.SelectedValue is int id ? id : 0;

        private async Task<T> DbScopeAsync<T>(Func<IServiceProvider, Task<T>> action)
        {
            if (_scopeFactory == null) return await action(null);
            using var scope = _scopeFactory.CreateScope();
            return await action(scope.ServiceProvider);
        }

        private async Task BindDropdown(System.Windows.Forms.ComboBox cmb, string category, int? selectedId)
        {
            var items = await DbScopeAsync(sp =>
                (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                    .GetDropdownValuesAsync(category));
            cmb.DataSource = items.ToList();
            cmb.DisplayMember = "Value";
            cmb.ValueMember = "Id";
            if (selectedId.HasValue && selectedId.Value != 0)
                cmb.SelectedValue = selectedId.Value;
        }
        public SortedDictionary<int, DataGridView> htable()
        {
            htauto.Clear();
            htauto.Add(5, dgvWindingResistance);
            htauto.Add(6, dgvVoltageRatio);
            htauto.Add(7, dgvInsulationResistance);
            //htauto.Add(8, dgvVector);
            htauto.Add(10, dgvNoloadLoss);
            htauto.Add(11, dgvLoadLoss);
            //htauto.Add(11, "InduceOver");
            //htauto.Add(12, "HighVoltage");
            //htauto.Add(13, dgvEfficiencyRegulation);
            //htauto.Add(14, dgvLVManual);
            return htauto;
        }

        private async void btnTransfer_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<LotService>() ?? _lotService).GetAllTestDataAsync());

                if (data.Any())
                {
                    using var scope = _scopeFactory?.CreateScope();
                    var lotService = scope?.ServiceProvider.GetRequiredService<LotService>() ?? _lotService;
                    await lotService.SetTestCompletedAsync(_tempsrno1, cmbLotNo.Text);
                }
                cmbLotNo_SelectedIndexChanged(cmbLotNo.Text, new EventArgs());
                pnlLvTests.Visible = false;
                pnlStartLVTest.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in btnTransfer_Click", ex);
            }
        }

        private async void btnHvStart_Click(object sender, EventArgs e)
        {
            try
            {
                _hvTestError = null;
                lblHvTestFailed.Visible = false;

                setHVGridColumns();
                await LoadHVTestDataAsync();
                GlobalState._TestNo2 = 0;
                if (Part2 == false)
                {
                    cmbHVsrno.Enabled = false;
                    Part2 = true;
                }
                if (HTHT.Count == 0)
                {
                    GrpSelectHV.Visible = true;
                    return;
                }
                GC.Collect();
                var plcIp = UtilityClass.GetConfig("PlcIP");
                if (UtilityClass.IsPlcConnected())
                {
                    var plc_con = new PLCEthernetReadWrite(plcIp, "502");
                    if (Phase_hv == "Single")
                    {
                        if (booster_hv)
                        {
                            plc_con.writeword("40061", 1);
                        }
                        else
                        {
                            plc_con.writeword("40061", 1);
                        }
                    }
                    else
                    {
                        plc_con.writeword("40061", 3);
                    }
                    plc_con.modcom.TCPClose();
                }
                //plc_con = Nothing
                if (GlobalState.SerialNo1.Length > 0)
                {
                    //_Dttripsettings = GetDataTable("Select * from trip_settings");

                    // Note: Ensure 'app' is accessible in this scope
                    string plcip = UtilityClass.GetConfig("PlcIP");
                    var plc2 = new PLCEthernetReadWrite(plcIp, "502");

                    Teststarted += 1;
                    maintimecompleted = true;

                    // UI Updates
                    _stopWatch1.Visible = false;
                    btnSelectTestHv.Visible = false;
                    btnTestingParameter2.Visible = false;
                    label120.Visible = true;
                    lblsrno_1.Visible = true;
                    lblsrno_1.Text = GlobalState.SerialNo1;

                    if (btnRightSlider.Text == "?")
                    {
                        BtnRightSlider_Click(sender, e);
                    }

                    auto = true;

                    btnHvStart.Visible = false;

                    // Handling the test name mapping
                    if (HTHT.Keys[GlobalState._TestNo2].ToString() == "11")
                    {
                        _testName = "IOV";
                    }
                    else if (HTHT.Keys[GlobalState._TestNo2].ToString() == "12")
                    {
                        _testName = "HV";
                    }
                    pnlHV.Visible = true;

                    // PLC Cleanup
                    plc2.modcom.TCPClose();
                    plc2 = null;
                    await StartHVTestsWithCheckboxFilter();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in btnHvStart_Click", ex);
            }
        }

        /// <summary>
        /// Translated from VB CalcPMTAT() � Power Analyzer based Load Loss calculation.
        /// Controls/tables not present in current project are commented out.
        /// </summary>
        // VB: vb.Format(value, "##0.###0") — 4dp intermediate rounding baked into the calc chain.
        // Uses AwayFromZero to match legacy VB Format's midpoint behavior (differs from Math.Round's default ToEven).
        private static double Fmt4(double value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

        private static double Fmt3(double value) => Math.Round(value, 3, MidpointRounding.AwayFromZero);

        private static double Fmt2(double value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

        // VB: vb.Format(value, "##0.#####0") — 6dp intermediate rounding.
        private static double Fmt6(double value) => Math.Round(value, 6, MidpointRounding.AwayFromZero);

        private double CalcPMTAT(
            int k,
            BulkMainDetailDto bulkDetail,
            TransformerTest transformer,
            WindingResistanceTest DTWindingResTapData,
            out double varZamb, out double varRamb, out double varx, out double varR75, out double varZ75)
        {
            varZamb = 0; varRamb = 0; varx = 0; varR75 = 0; varZ75 = 0;
            double ll75 = 0;

            try
            {
                string Supp = bulkDetail?.win_descg1 ?? "";
                string[] Shrt = new string[3]; Shrt[0] = bulkDetail?.win_descg2 ?? ""; Shrt[1] = ""; Shrt[2] = "";
                string resistanceselection = (bulkDetail?.WindPhConn == "phton" || bulkDetail?.WindPhConn == "Ph-N") ? "Ph - N" : "Ph - Ph";
                string primConn = bulkDetail?.lblPrim ?? "";
                string secConn = bulkDetail?.lblSecondary ?? "";
                string windingPrimary = bulkDetail?.win_descg1 ?? "";
                string windingSecondary = bulkDetail?.win_descg2 ?? "";

                string windingType = transformer.Winding.HasValue && transformer.Winding.Value != 0
                    ? (_masterDataService.GetMasterValueById(transformer.Winding.Value).GetAwaiter().GetResult() ?? "")
                    : "";

                // tapson: which winding has the taps — TapProvided maps to tapson master lookup
                string tapson = transformer.TapProvided.HasValue && transformer.TapProvided.Value != 0
                    ? (_masterDataService.GetMasterValueById(transformer.TapProvided.Value).GetAwaiter().GetResult() ?? "")
                    : "";

                // VB: MVAKVAval = 1 (KVA rating mode)
                double MVAKVAval = 1;

                double MetalVal = bulkDetail?.MetalvalPrim ?? 234.5;
                double refTemp = bulkDetail?.RefTemp ?? 75.0;
                double primMva = (double)transformer.KVA;
                double secMva = (double)transformer.SecondaryKVA;

                // VB: HVratedkv / LVratedkv from DTRatedVolValue
                double HVratedkv = DTRatedVolValue != null ? (DTRatedVolValue.RatedVolP1 ?? 0) / 1000.0 : 0;
                double LVratedkv = DTRatedVolValue != null ? (DTRatedVolValue.RatedVolS1 ?? 0) / 1000.0 : 0;

                // VB: total_loss branch � adjust rated currents for 50%/100%
                double hvRatedCurr, lvRatedCurr;
                if (transformer.TotalLoss)
                {
                    // 50% row — verified against a real sheet (63 KVA, 11kV/0.433kV transformer)
                    // that HV and LV round at different points, not symmetrically:
                    //   HV: D35 = ROUND(C5/(SQRT(3)*11),2)/2   — round the full value, THEN halve
                    //   LV: D36 = ROUND(C5/(SQRT(3)*0.433)/2,2) — halve FIRST, then round the half
                    // Confirmed numerically: HV gives 1.655 (round-then-halve) vs 1.65 (halve-then-round)                    // — a real, non-interchangeable difference, so don't "simplify" these to match.

                    if (k == 0)
                    {
                        hvRatedCurr = Phase_hv == "Three"
                            ? Math.Round(primMva / (HVratedkv * Math.Sqrt(3)), 2) / 2
                            : Math.Round(primMva / HVratedkv, 2) / 2;
                        lvRatedCurr = Phase_hv == "Three"
                            ? Math.Round(secMva / (LVratedkv * Math.Sqrt(3)) / 2, 2)
                            : Math.Round(secMva / LVratedkv / 2, 2);
                    }
                    else // 100% row
                    {
                        hvRatedCurr = Phase_hv == "Three"
                            ? primMva / (HVratedkv * Math.Sqrt(3))
                            : primMva / HVratedkv;
                        lvRatedCurr = Phase_hv == "Three"
                            ? secMva / (LVratedkv * Math.Sqrt(3))
                            : secMva / LVratedkv;
                    }
                }
                else
                {
                    // VB: HVratedCurrA = Dtmain.Rows(0)("Prim_RatedCur") � use pre-calculated field.
                    // HVratedCurrA/LVratedCurrA are computed (TransformerTestingForm.cs ~line 1923) as raw,
                    // unrounded doubles, but Excel's equivalent cells (E35/E36) are always
                    // ROUND(...,2) before use anywhere downstream. Round here so this branch matches
                    // the TotalLoss==true branches, which already produce their 2dp-rounded (or
                    // round-then-halve) form before falling through. Without this, DTR2_corrVolt and
                    // CalcCuLoss's dtr10 received full-precision current for k==0 (this branch is never
                    // subsequently rounded below, since the k>0 guard skips it), causing HV Cu-loss /
                    // impedance figures to drift from the sheet (e.g. Load Loss@75C 1704.83 vs 1704.96).
                    hvRatedCurr = Math.Round(HVratedCurrA, 2, MidpointRounding.AwayFromZero);
                    lvRatedCurr = Math.Round(LVratedCurrA, 2, MidpointRounding.AwayFromZero);
                }

                // VB: k==0 no rounding, k>0 round to 2dp — Math.Round(HVratedCurrA, 2)
                if (k > 0)
                {
                    hvRatedCurr = Math.Round(hvRatedCurr, 2);
                    lvRatedCurr = Math.Round(lvRatedCurr, 2);
                }

                // VB: PtrCol = PtrCtr(TxtPTR.Text) / CtrCol = PtrCtr(TxtCTR.Text)
                // PtrCtr() function and TxtPTR/TxtCTR not in current project � use raw text values
                double PtrCol = PtrCtr(txtLoadLossptr.Text);
                double CtrCol = PtrCtr(txtLoadLossctr.Text);

                // VB: DTCTPanel from GetDataTable("select ptr_ctr_pa from tblctpanel")
                // Fetch CTPanel from service
                var ctPanel = _trippingSettingsService.GetCTPanelAsync().GetAwaiter().GetResult();

                int ptrCtrPA = ctPanel?.PtrCtrPA ?? 0;
                bool root3PA = ctPanel?.Root3PA ?? false;
                string llPower = ctPanel?.LLPower ?? "W";
                bool lossTestRatedFrq = ctPanel?.LossTestRatedFrq ?? false;
                bool llFreqStary = (ctPanel?.LLFreqStary ?? 0) == 1;
                bool lossOtherMva = ctPanel?.LossOtherMva ?? false;
                bool strayImpCorr = ctPanel?.StrayImpCorrection ?? false;
                bool impAtAmb = ctPanel?.ImpAtAmb ?? false;

                // VB: Chk2Watt.Checked � 2-watt meter mode, not in current project
                bool Chk2Watt = false; // commented: Chk2Watt control not present

                // VB: TxtWmk.Text � watt meter constant, not in current project
                double TxtWmk = 1.0; // commented: TxtWmk control not present

                // Grid cell values — Col 0=Temp, Col 1=V(VAvg), Col 2=I1, Col 3=I2, Col 4=I3,
                //                    Col 5=W1, Col 6=W2, Col 7=W3, Col 8=W Amb (LoadLoss)
                double cell7 = double.TryParse(dgvLoadLoss.Rows[k].Cells[1].Value?.ToString(), out var c7) ? c7 : 0; // VAvg (voltage for Zamb/DTR)
                double cell8 = double.TryParse(dgvLoadLoss.Rows[k].Cells[2].Value?.ToString(), out var c8) ? c8 : 0; // I1 (curr U)
                double cell9 = double.TryParse(dgvLoadLoss.Rows[k].Cells[3].Value?.ToString(), out var c9) ? c9 : 0; // I2 (curr V)
                double cell10 = double.TryParse(dgvLoadLoss.Rows[k].Cells[4].Value?.ToString(), out var c10) ? c10 : 0; // I3 (curr W)
                double cell11 = double.TryParse(dgvLoadLoss.Rows[k].Cells[5].Value?.ToString(), out var c11) ? c11 : 0; // W1
                double cell12 = double.TryParse(dgvLoadLoss.Rows[k].Cells[6].Value?.ToString(), out var c12) ? c12 : 0; // W2
                double cell13 = double.TryParse(dgvLoadLoss.Rows[k].Cells[7].Value?.ToString(), out var c13) ? c13 : 0; // W3
                double cell14 = 0; // LoadLoss[W] � calculated below
                // VB: Excel/legacy rounds test frequency to 2dp before use (matches SaveHVLoadLossAsync's
                // own `Math.Round(this.frq,2)` at line ~3196) - this.frq carries full scanner precision
                // (e.g. 49.914), which was drifting DTR1_9/DTR1_10/DTR1_11 vs the sheet's 2dp value (49.91).
                double frq = GetLoadLossFrequency(); // persisted (txtLoadLossFreq) preferred over live scanner field
                double ratedFreq = transformer.Frequency != 0
                     ? (double.TryParse(_masterDataService.GetMasterValueById(Convert.ToInt32(transformer.Frequency)).GetAwaiter().GetResult(), out var parsedFreq) ? parsedFreq : 50)
                    : 50;
                // VB: Calculate cell14 (Load Loss W) based on ptrCtrPA, Chk2Watt, Phase, LLPower
                bool isKw = llPower == "kW";
                if (cell13 != 0) // VB: If IsDBNull(DgvLL.Rows(k).Cells(13).Value) = False
                {
                    if (ptrCtrPA == 1) // PTR/CTR from Power Analyzer
                    {
                        if (TxtWmk > 0)
                        {
                            if (Phase_hv == "Three")
                            {
                                double wSum = Chk2Watt
                                    ? (cell11 + cell13)
                                    : (cell11 + cell12 + cell13);
                                cell14 = isKw
                                    ? Fmt4((wSum * TxtWmk) / MVAKVAval) * 1000
                                    : Fmt4((wSum * TxtWmk) / MVAKVAval);
                            }
                            else if (Phase_hv == "Single")
                            {
                                // VB: single-phase branches have NO vb.Format wrapper - stays unrounded
                                cell14 = isKw
                                    ? cell11 * TxtWmk / MVAKVAval * 1000
                                    : cell11 * TxtWmk / MVAKVAval;
                            }
                        }
                        else // TxtWmk <= 0
                        {
                            if (Phase_hv == "Three")
                            {
                                double wSum = Chk2Watt ? (cell11 + cell13) : (cell11 + cell12 + cell13);
                                cell14 = isKw
                                    ? Fmt4(wSum / MVAKVAval) * 1000
                                    : Fmt4(wSum / MVAKVAval);
                            }
                            else if (Phase_hv == "Single")
                            {
                                cell14 = isKw ? cell11 / MVAKVAval * 1000 : cell11 / MVAKVAval;
                            }
                        }
                    }
                    else // ptrCtrPA == 0: PTR/CTR manual
                    {
                        if (TxtWmk > 0)
                        {
                            if (Phase_hv == "Three")
                            {
                                double wSum = Chk2Watt ? (cell11 + cell13) : (cell11 + cell12 + cell13);
                                cell14 = isKw
                                    ? Fmt4(wSum * PtrCol * CtrCol * TxtWmk / MVAKVAval) * 1000
                                    : Fmt4(wSum * PtrCol * CtrCol * TxtWmk / MVAKVAval);
                            }
                            else if (Phase_hv == "Single")
                            {
                                cell14 = isKw
                                    ? cell11 * PtrCol * CtrCol * TxtWmk / MVAKVAval * 1000
                                    : cell11 * PtrCol * CtrCol * TxtWmk / MVAKVAval;
                            }
                        }
                        else
                        {
                            if (Phase_hv == "Three")
                            {
                                double wSum = Chk2Watt ? (cell11 + cell13) : (cell11 + cell12 + cell13);
                                cell14 = isKw
                                    ? Fmt4(wSum * PtrCol * CtrCol / MVAKVAval) * 1000
                                    : Fmt4(wSum * PtrCol * CtrCol / MVAKVAval);
                            }
                            else if (Phase_hv == "Single")
                            {
                                cell14 = isKw ? cell11 / MVAKVAval * 1000 : cell11 / MVAKVAval;
                            }
                        }
                    }
                }
                // else cell14 = 0 (VB: DgvLL.Rows(k).Cells(14).Value = 0)

                // VB: DTR(1) � Measured Voltage [kV] HV
                double DTR1_volt;
                if (Phase_hv == "Single")
                {
                    DTR1_volt = ptrCtrPA == 1
                        ? (isKw ? (cell7 / MVAKVAval) * 1000 : cell7 / MVAKVAval)
                        : (isKw ? (cell7 * PtrCol / MVAKVAval) * 1000 : cell7 * PtrCol / MVAKVAval);
                }
                else
                {
                    if (ptrCtrPA == 1)
                        DTR1_volt = root3PA
                            ? (isKw ? (cell7 / MVAKVAval) * 1000 : cell7 / MVAKVAval)
                            : (isKw ? (cell7 * root3 / MVAKVAval) * 1000 : cell7 * root3 / MVAKVAval);
                    else
                        DTR1_volt = root3PA
                            ? (isKw ? (cell7 * PtrCol / MVAKVAval) * 1000 : cell7 * PtrCol / MVAKVAval)
                            : (isKw ? (cell7 * PtrCol * root3 / MVAKVAval) * 1000 : cell7 * PtrCol * root3 / MVAKVAval);
                }
                // VB: every DTR(1) branch is wrapped in vb.Format(..., "##0.###0") - was previously unrounded
                DTR1_volt = Fmt4(DTR1_volt);

                // VB: DTR(3) - Measured Current [A] HV
                double DTR3_curr;
                if (Phase_hv == "Three")
                    DTR3_curr = ptrCtrPA == 1
                        ? Fmt4((cell8 + cell9 + cell10) / 3)
                        : Fmt4((cell8 + cell9 + cell10) / 3 * CtrCol);
                else
                    // VB: single-phase DTR(3) is also wrapped in vb.Format(..., "##0.###0") regardless of multiplier
                    DTR3_curr = ptrCtrPA == 1 ? Fmt4(cell8) : Fmt4(cell8 * CtrCol);

                // VB: DTR(2) - Corrected Voltage [kV]
                double DTR2_corrVolt = DTR3_curr != 0 ? Fmt4((hvRatedCurr / DTR3_curr) * DTR1_volt) : 0;

                // VB: DTR(4) - Rated Current [A] = vb.Format(HVratedCurrA, "##0.###0")
                double DTR4_ratedCurr = Fmt4(hvRatedCurr);

                // VB: DTR(5) - Measured Load Loss Pm [W] - always wrapped in vb.Format(..., "##0.###0")
                // regardless of whether cell14 was already rounded (matters for single-phase, which isn't)
                double DTR5_pm = Fmt4(cell14);

                // VB: DTR(6) - Corrected Load Loss Pc [W] = (RatedCurr/MeasCurr)^2 * Pm
                // Uses DTR(4)/DTR(3) as already stored (rounded once at assignment above) - no re-rounding inline.
                // DTR4_ratedCurr is already Fmt4'd; re-rounding it to 2dp here was a bug - for tap-adjusted
                // rated currents landing exactly on a 2dp boundary (e.g. 5.525) it silently changed the value
                // (5.525 -> 5.53), diverging from Excel's D35 (which is never rounded again after ROUND(...,2)/2).
                double DTR6_pc = DTR3_curr != 0 ? Fmt4(Math.Pow(DTR4_ratedCurr / DTR3_curr, 2) * DTR5_pm) : 0;

                // VB: DTR(7) - Impedance %Z at ambient temp
                double DTR7_zamb;
                if (impAtAmb)
                    DTR7_zamb = Fmt4(((DTR2_corrVolt / 1000) / HVratedkv * MVAKVAval) * 100);
                else if (Math.Abs(ratedFreq - frq) > 3)
                    DTR7_zamb = Fmt4(((DTR2_corrVolt / 1000) / HVratedkv * MVAKVAval) * 100);
                else
                    DTR7_zamb = frq != 0 ? Fmt4(((DTR2_corrVolt / 1000) / HVratedkv * (ratedFreq / frq) * MVAKVAval) * 100) : 0;

                // VB: DTR(8) - Resistance %R at ambient
                double DTR8_ramb = primMva != 0 ? Fmt4((DTR6_pc / (primMva * 1000)) * 100) : 0;

                // VB: DTR(9) - Reactance %X at ambient
                double DTR9_xamb = Fmt4(Math.Sqrt(Math.Abs(DTR7_zamb * DTR7_zamb - DTR8_ramb * DTR8_ramb)));

                // VB: DTR1(x) � second result table (I2R method results)
                // DTR1(6) � Copper Losses at LL temp
                // DTR(11) — Rated Line Curr LV adjusted for wTapProvidedinding arrangement (Auto trafo)
                // VB: all three branches wrap DTR(11) in vb.Format(..., "##0.###0") - was previously unrounded
                double dtr11 = (windingType.Contains("Auto") && Supp == windingPrimary && Shrt[0].Trim() == windingSecondary)
                                ? Fmt2(lvRatedCurr - hvRatedCurr)
                                 : Fmt2(lvRatedCurr);


                double windTemp = DTWindingResTapData != null ? (double)(DTWindingResTapData.Temperature ?? 0) : 0;
                double hvavg = DTWindingResTapData != null ? (DTWindingResTapData.hvavg ?? 0) : 0;
                LVavgResNormaltap = DTWindingResTapData != null ? (DTWindingResTapData.lvavg ?? 0) : 0;
                double LVU = Convert.ToDouble(DTWindingResTapData.LV_1U);
                double LVV = Convert.ToDouble(DTWindingResTapData.LV_1V);
                double LVW = Convert.ToDouble(DTWindingResTapData.LV_1W);
                double[] resReadings = { LVU, LVV, LVW };
                LVavgResNormaltap = resReadings.Average();
                string hvUnit = transformer.HV_Unit == (int)UnitType.milliOhms ? "milliOhms" : "Ohms";
                string lvUnit = transformer.LV_Unit == (int)UnitType.milliOhms ? "milliOhms" : "Ohms";
                // Verified against real sheet: C13/C20 = ROUND(avg-of-3-readings, 3) — 3dp, not 4 —
                // and that value is used raw (no re-rounding) inside the I2R loss formula
                // (D37 = ROUND(3*C13*((D35/1.732)^2)*1.5,4)), which is what CalcCuLoss's DELTA
                // branch below receives as Var. Fmt4 here was overshooting the sheet's actual
                // precision and rippling into the downstream loss figure.
                double hvavgOhm = hvUnit == "milliOhms" ? Fmt3(hvavg / 1000.0) : Fmt3(hvavg);
                double lvavgOhm = lvUnit == "milliOhms" ? Fmt3(LVavgResNormaltap / 1000) : Fmt3(LVavgResNormaltap);


                double DTR1_1 = Fmt4(CalcCuLoss(Supp, hvavgOhm, hvRatedCurr, dtr11, Supp, Shrt, primConn, secConn, windingType, windingPrimary, windingSecondary, resistanceselection, MVAKVAval));
                double DTR1_2 = Fmt4(CalcCuLoss(Shrt[0].Trim(), lvavgOhm, hvRatedCurr, dtr11, Supp, Shrt, primConn, secConn, windingType, windingPrimary, windingSecondary, resistanceselection, MVAKVAval, LVavgResNormaltap));
                double DTR1_5 = DTR1_1 + DTR1_2;

                double llTemp = double.TryParse(dgvLoadLoss.Rows[k].Cells[0].Value?.ToString(), out var lt) ? lt : 0; // Col 0 = Temp

                // VB: DTR1(6) = ((MetalVal + llTemp) / (MetalVal + windTemp)) * DTR1(5)
                double DTR1_6 = windTemp != 0
                    ? ((MetalVal + llTemp) / (MetalVal + windTemp)) * DTR1_5
                    : DTR1_5;

                // VB: DTR1(7) = DTR(6) � Corrected Load Loss Pc
                double DTR1_7 = DTR6_pc;

                // VB: DTR1(8) = DTR1(7) - DTR1(6) � Stray Losses at LL temp
                double DTR1_8 = DTR1_7 - DTR1_6;

                // VB: DTR1(9) = ((MetalVal + refTemp) / (MetalVal + llTemp)) * DTR1(6) � Cu Loss at ref temp
                double DTR1_9 = llTemp != 0
                    ? ((MetalVal + refTemp) / (MetalVal + llTemp)) * DTR1_6
                    : DTR1_6;

                // VB: DTR1(10) = ((MetalVal + llTemp) / (MetalVal + refTemp)) * DTR1(8) � Stray at ref temp
                double DTR1_10 = ((MetalVal + llTemp) / (MetalVal + refTemp)) * DTR1_8;

                // VB: DTR1(11) � Stray at ref temp at test freq
                double DTR1_11 = (lossTestRatedFrq || llFreqStary) && frq != 0
                    ? DTR1_10 * Math.Pow(ratedFreq / frq, 2)
                    : 0.0;

                // VB: DTR1(12) � Stray with 1.34 correction
                double DTR1_12 = strayImpCorr ? DTR1_10 * 1.34 : 0.0;

                // VB: DTR1(13) = DTR1(9) + DTR1(10) � Load Loss at ref temp @ ref freq
                double DTR1_13 = DTR1_9 + DTR1_10;

                // VB: DTR1(14) = DTR1(9) + DTR1(11) � Load Loss at ref temp @ test freq
                double DTR1_14 = (lossTestRatedFrq || llFreqStary) ? DTR1_9 + DTR1_11 : 0.0;

                // VB: DTR1(17) � Resistance %R at ref temp
                double DTR1_17 = primMva != 0
                    ? ((lossTestRatedFrq || llFreqStary) && Math.Abs(ratedFreq - frq) > 3
                        ? (DTR1_14 / (primMva * 1000)) * 100
                        : (DTR1_13 / (primMva * 1000)) * 100)
                    : 0;

                // VB: DTR1(16) = DTR(9) � Reactance %X at ref temp
                double DTR1_16 = DTR9_xamb;

                // VB: DTR1(18) = Sqrt(DTR1(16)^2 + DTR1(17)^2) � Impedance %Z at ref temp
                double DTR1_18 = Math.Sqrt(DTR1_16 * DTR1_16 + DTR1_17 * DTR1_17);

                // VB: DTR1(19) - Impedance %Z at ref temp @ test freq
                // Excel: D66/E66 = D65*((50/E31)^2) - squared, matching DTR1_11's stray-loss
                // frequency correction (Math.Pow(ratedFreq/frq,2)) just above. This was using
                // the ratio to the first power only, undershooting the sheet's value
                // (e.g. 2.36 vs 2.37) whenever test frequency deviates from rated frequency.
                double DTR1_19 = (lossTestRatedFrq || llFreqStary) && frq != 0
                    ? DTR1_18 * Math.Pow(ratedFreq / frq, 2)
                    : DTR1_18;

                // VB: DTR1(20) � Impedance at other MVA (loss_other_mva) � CmbMVA not in project, commented out
                // double DTR1_20 = lossOtherMva ? (CmbMVA / primMva) * DTR1_19 : 0.0;
                double DTR1_20 = 0.0;

                // VB: DTR1(21) - Impedance with 1.2 stray correction
                double DTR1_21 = strayImpCorr ? DTR1_18 * 1.2 : 0.0;

                // VB: assign output impedance values
                varZamb = DTR7_zamb;
                varRamb = DTR8_ramb;
                varx = DTR9_xamb;
                varR75 = DTR1_17;

                // VB: ll75 / varZ75 selection based on CTPanel flags
                if (!lossOtherMva && (lossTestRatedFrq || llFreqStary))
                {
                    ll75 = DTR1_14;
                    varZ75 = DTR1_19;
                }
                else if (lossOtherMva)
                {
                    ll75 = DTR1_20; // CmbMVA not available � will be 0
                    varZ75 = DTR1_20;
                }
                else
                {
                    ll75 = DTR1_13;
                    varZ75 = DTR1_18;
                }

                // ---- Diagnostic dump: every intermediate field, labeled with its VB name, for manual
                // cross-check against Excel/original VB output. Remove once rounding audit is signed off.
                _logger.LogInfo(
                    $"CalcPMTAT[k={k}] tap={GlobalState._TapNo2} Phase_hv={Phase_hv}" + Environment.NewLine +
                    $"  HVratedkv        = {HVratedkv}   (VB: HVratedkv)" + Environment.NewLine +
                    $"  LVratedkv        = {LVratedkv}   (VB: LVratedkv)" + Environment.NewLine +
                    $"  primMva          = {primMva}   (VB: Dtmain.Rows(0)(\"Prim_MVA\"))" + Environment.NewLine +
                    $"  secMva           = {secMva}   (VB: Dtmain.Rows(0)(\"Sec_MVA\"))" + Environment.NewLine +
                    $"  hvRatedCurr      = {hvRatedCurr}   (VB: HVratedCurrA)" + Environment.NewLine +
                    $"  lvRatedCurr      = {lvRatedCurr}   (VB: LVratedCurrA)" + Environment.NewLine +
                    $"  PtrCol           = {PtrCol}   (VB: PtrCol = PtrCtr(TxtPTR.Text))" + Environment.NewLine +
                    $"  CtrCol           = {CtrCol}   (VB: CtrCol = PtrCtr(TxtCTR.Text))" + Environment.NewLine +
                    $"  cell7 (VAvg)     = {cell7}   (VB: DgvLL.Cells(7))" + Environment.NewLine +
                    $"  cell8 (I1)       = {cell8}   (VB: DgvLL.Cells(8))" + Environment.NewLine +
                    $"  cell9 (I2)       = {cell9}   (VB: DgvLL.Cells(9))" + Environment.NewLine +
                    $"  cell10 (I3)      = {cell10}   (VB: DgvLL.Cells(10))" + Environment.NewLine +
                    $"  cell11 (W1)      = {cell11}   (VB: DgvLL.Cells(11))" + Environment.NewLine +
                    $"  cell12 (W2)      = {cell12}   (VB: DgvLL.Cells(12))" + Environment.NewLine +
                    $"  cell13 (W3)      = {cell13}   (VB: DgvLL.Cells(13))" + Environment.NewLine +
                    $"  cell14 (LoadLoss)= {cell14}   (VB: DgvLL.Cells(14))" + Environment.NewLine +
                    $"  frq              = {frq}   (VB: frq, test frequency from scanner)" + Environment.NewLine +
                    $"  ratedFreq        = {ratedFreq}   (VB: ratedFreq, transformer.Frequency)" + Environment.NewLine +
                    $"  llTemp           = {llTemp}   (VB: DgvLL.Cells(2), avg. temp in LoadLoss)" + Environment.NewLine +
                    $"  DTR1_volt        = {DTR1_volt}   (VB: DTR(1), Meas Volt [kV])" + Environment.NewLine +
                    $"  DTR2_corrVolt    = {DTR2_corrVolt}   (VB: DTR(2), Corr Volt [kV])" + Environment.NewLine +
                    $"  DTR3_curr        = {DTR3_curr}   (VB: DTR(3), Meas Curr [A])" + Environment.NewLine +
                    $"  DTR4_ratedCurr   = {DTR4_ratedCurr}   (VB: DTR(4), Rated Curr [A])" + Environment.NewLine +
                    $"  DTR5_pm          = {DTR5_pm}   (VB: DTR(5), Meas Load Loss Pm [W])" + Environment.NewLine +
                    $"  DTR6_pc          = {DTR6_pc}   (VB: DTR(6), Corr Load Loss Pc [W])" + Environment.NewLine +
                    $"  DTR7_zamb        = {DTR7_zamb}   (VB: DTR(7), Impedance %Z at ambient)" + Environment.NewLine +
                    $"  DTR8_ramb        = {DTR8_ramb}   (VB: DTR(8), Resistance %R at ambient)" + Environment.NewLine +
                    $"  DTR9_xamb        = {DTR9_xamb}   (VB: DTR(9), Reactance %X at ambient)" + Environment.NewLine +
                    $"  dtr11            = {dtr11}   (VB: DTR(11), Rated Line Curr [A] LV)" + Environment.NewLine +
                    $"  hvavg (raw)      = {hvavg}   (VB: DTWindingResTapData.hvavg, unit={hvUnit})" + Environment.NewLine +
                    $"  hvavgOhm         = {hvavgOhm}   (VB: DTR(14), hvavg normalized to Ohms)" + Environment.NewLine +
                    $"  LVavgResNormaltap= {LVavgResNormaltap}   (VB: LVavgResNormaltap, avg of LV_1U/V/W)" + Environment.NewLine +
                    $"  lvavgOhm         = {lvavgOhm}   (VB: DTR(15), lvavg normalized to Ohms, unit={lvUnit})" + Environment.NewLine +
                    $"  DTR1_1 (CuLoss HV)= {DTR1_1}   (VB: DTR1(1), Resistance Loss[W] Supply winding)" + Environment.NewLine +
                    $"  DTR1_2 (CuLoss LV)= {DTR1_2}   (VB: DTR1(2), Resistance Loss[W] Shorted winding)" + Environment.NewLine +
                    $"  DTR1_5           = {DTR1_5}   (VB: DTR1(5), Copper Losses[W] at winding-test temp)" + Environment.NewLine +
                    $"  windTemp         = {windTemp}   (VB: DTWindingResTapData.Temperature)" + Environment.NewLine +
                    $"  DTR1_6           = {DTR1_6}   (VB: DTR1(6), Copper Losses[W] at LoadLoss temp)" + Environment.NewLine +
                    $"  DTR1_7           = {DTR1_7}   (VB: DTR1(7) = DTR(6), Corr Load Loss Pc)" + Environment.NewLine +
                    $"  DTR1_8           = {DTR1_8}   (VB: DTR1(8), Stray Losses[W] at LoadLoss temp)" + Environment.NewLine +
                    $"  refTemp          = {refTemp}   (VB: Dtmain.Rows(0)(\"reftemp\"))" + Environment.NewLine +
                    $"  DTR1_9           = {DTR1_9}   (VB: DTR1(9), Total Cu Losses[W] at Ref Temp)" + Environment.NewLine +
                    $"  DTR1_10          = {DTR1_10}   (VB: DTR1(10), Stray Losses[W] at Ref Temp @ Ref Freq)" + Environment.NewLine +
                    $"  DTR1_11          = {DTR1_11}   (VB: DTR1(11), Stray Losses[W] at Ref Temp @ Test Freq)" + Environment.NewLine +
                    $"  DTR1_12          = {DTR1_12}   (VB: DTR1(12), Stray Losses[W] with 1.34 corr)" + Environment.NewLine +
                    $"  DTR1_13          = {DTR1_13}   (VB: DTR1(13), Load Loss[W] at Ref Temp @ Ref Freq)" + Environment.NewLine +
                    $"  DTR1_14          = {DTR1_14}   (VB: DTR1(14), Load Loss[W] at Ref Temp @ Test Freq)" + Environment.NewLine +
                    $"  DTR1_16          = {DTR1_16}   (VB: DTR1(16) = DTR(9), Reactance %X at Ref Temp)" + Environment.NewLine +
                    $"  DTR1_17          = {DTR1_17}   (VB: DTR1(17), Resistance %R at Ref Temp)" + Environment.NewLine +
                    $"  DTR1_18          = {DTR1_18}   (VB: DTR1(18), Impedance %Z at Ref Temp)" + Environment.NewLine +
                    $"  DTR1_19          = {DTR1_19}   (VB: DTR1(19), Impedance %Z at Ref Temp @ Test Freq)" + Environment.NewLine +
                    $"  DTR1_20          = {DTR1_20}   (VB: DTR1(20), Impedance at other MVA - not wired up)" + Environment.NewLine +
                    $"  DTR1_21          = {DTR1_21}   (VB: DTR1(21), Impedance with 1.2 stray corr)" + Environment.NewLine +
                    $"  -- Outputs --" + Environment.NewLine +
                    $"  varZamb          = {varZamb}   (VB: VarZamb, out param)" + Environment.NewLine +
                    $"  varRamb          = {varRamb}   (VB: VarRamb, out param)" + Environment.NewLine +
                    $"  varx             = {varx}   (VB: Varx, out param)" + Environment.NewLine +
                    $"  varR75           = {varR75}   (VB: VarR75, out param)" + Environment.NewLine +
                    $"  varZ75           = {varZ75}   (VB: VarZ75, out param)" + Environment.NewLine +
                    $"  ll75 (return)    = {ll75}   (VB: function return value)");
            }
            catch (Exception ex)
            {
                _logger.LogError("CalcPMTAT", ex);
            }

            return ll75;
        }

        private double CalcCuLoss(
            string STR, double Var,
            double dtr10, double dtr11,
            string Supp, string[] Shrt,
            string primConn, string secConn,
            string windingType,
            string windingPrimary, string windingSecondary,
            string resistanceselection, double MVAKVAval, double LVavgResNormaltap = 0.00)
        {
            double VarAns = 0;

            if (STR == windingPrimary)
            {
                if (Phase_hv == "Three")
                {
                    if (primConn == "STAR" || primConn == "ZIGZAG-STAR")
                    {
                        if (resistanceselection == "Ph - Ph")
                        {
                            if (windingType == "Three Winding Auto Trafo")
                            {
                                VarAns = Supp == windingPrimary
                                    ? (3 * Math.Pow(dtr10, 2) * Var) / MVAKVAval
                                    : (3 * Math.Pow(dtr11, 2) * (Var / 2)) / MVAKVAval;
                            }
                            else
                            {
                                if (Supp == windingPrimary)
                                    VarAns = primConn == "STAR"
                                        ? (3 * Math.Pow(dtr10, 2) * (Var / 2)) / MVAKVAval
                                        : (3 * Math.Pow(dtr10, 2) * Var) / MVAKVAval;
                                else
                                    VarAns = (3 * Math.Pow(dtr11, 2) * Var) / MVAKVAval;
                            }
                        }
                        else // Ph - N
                        {
                            VarAns = Supp == windingPrimary
                                ? (3 * Math.Pow(dtr10, 2) * Var) / MVAKVAval
                                : (3 * Math.Pow(dtr11, 2) * Var) / MVAKVAval;
                        }
                    }
                    else if (primConn == "DELTA" || primConn == "DELTA-STAR" || primConn == "Ext.DELTA")
                    {
                        if (dtr10 != 0)
                            VarAns = (3 * Math.Pow(dtr10 / root3, 2) * Var * 1.5) / MVAKVAval;
                    }
                }
                else if (Phase_hv == "Single")
                {
                    VarAns = Supp == windingPrimary
                        ? (Math.Pow(dtr10, 2) * Var) / MVAKVAval
                        : (Math.Pow(dtr11, 2) * Var) / MVAKVAval;
                }
            }
            else if (STR == windingSecondary)
            {
                if (Phase_hv == "Three")
                {
                    if (secConn == "STAR" || secConn == "ZIGZAG-STAR" || secConn == "AUTO-STAR")
                    {
                        if (resistanceselection == "Ph - Ph")
                        {
                            if (windingType == "Three Winding Auto Trafo")
                            {
                                VarAns = Supp == windingPrimary
                                    ? (3 * Math.Pow(dtr11, 2) * Var) / MVAKVAval
                                    : (3 * Math.Pow(dtr10, 2) * Var) / MVAKVAval;
                            }
                            else
                            {
                                VarAns = (3 * Math.Pow(dtr11, 2) * Fmt3(LVavgResNormaltap) * 0.5 * 0.001) / MVAKVAval;
                            }
                        }
                        else // Ph - N
                        {
                            VarAns = Supp == windingPrimary
                                ? (3 * Math.Pow(dtr11, 2) * Var) / MVAKVAval
                                : (3 * Math.Pow(dtr10, 2) * Var) / MVAKVAval;
                        }
                    }
                    else if (secConn == "DELTA" || secConn == "DELTA-STAR" || secConn == "Ext.DELTA")
                    {
                        VarAns = Supp == windingSecondary
                            ? (3 * Math.Pow(dtr10 / root3, 2) * Var * 1.5) / MVAKVAval
                            : (3 * Math.Pow(dtr11 / root3, 2) * Var * 1.5) / MVAKVAval;
                    }
                    else if (secConn == "OPEN DELTA")
                    {
                        VarAns = (3 * Math.Pow(dtr11 / root3, 2) * Var) / MVAKVAval;
                    }
                }
                else if (Phase_hv == "Single")
                {
                    if (windingType == "Two Winding")
                    {
                        VarAns = Supp == windingPrimary
                            ? (Math.Pow(dtr11, 2) * Var) / MVAKVAval
                            : (Math.Pow(dtr10, 2) * Var) / MVAKVAval;
                    }
                    else if (Supp == windingSecondary)
                        VarAns = (Math.Pow(dtr10, 2) * Var) / MVAKVAval;
                    else
                        VarAns = (Math.Pow(dtr11, 2) * Var) / MVAKVAval;
                }
            }

            return VarAns;
        }

        private void TimerPLC_Tick(CancellationToken ct)
        {
            try
            {
                int chktime = 1;

                Thread.Sleep(500);

                // VB: GoTo line1 retry loop � replaced; DTMAIN1/GetDataTable not in current arch
                // int retryCount = 0;
                // do { DTMAIN1 = GetDataTable($"select * from vwbulkmain where srno='{GlobalState.SerialNo1}'"); retryCount++; }
                // while (DTMAIN1 == null && retryCount <= 4);

                string plcIp = UtilityClass.GetConfig("PlcIP");
                var plcload = new PLCEthernetReadWrite(plcIp, "502");


                var pa = new PowerAnalyser(connection);

                pa.senddata(Phase_hv == "Single" ? ":INPUT:WIRING P1W3" : ":INPUT:WIRING P3W4");
                int ctRatio = CTRatioLL switch
                {
                    "5/5" => 1,
                    "10/5" => 2,
                    "20/5" => 4,
                    _ => 0
                };
                int ptRatio = PTRatioLL switch
                {
                    "1100/110" => 10,
                    "110/110" => 1,
                    _ => 0
                };

                Thread.Sleep(250);
                pa.senddata(":INPUT:VOLTAGE:AUTO 1");
                Thread.Sleep(250);
                pa.senddata(":INPUT:SCALING:VT:ALL " + ptRatio);
                Thread.Sleep(250);
                pa.senddata(":INPUT:SCALING:CT:ALL " + ctRatio);
                Thread.Sleep(1000);

                //Below Code is commented in VB
                //pa.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                //Thread.Sleep(1000);

                bool isTotalLoss = transformer.TotalLoss;
                double currenttrip_U = isTotalLoss ? currenttrip_U50 : currenttrip_U100;
                double currenttrip_V = isTotalLoss ? currenttrip_V50 : currenttrip_V100;
                double currenttrip_W = isTotalLoss ? currenttrip_W50 : currenttrip_W100;

                bool workcompleted = false;

                do
                {
                    bool safeToRun = !emer && !dead_switch && !_isolator && !_contactor
                                     && !_barricade && !_Crane && !_partition && !_system_over_temp;

                    bool noFault = !_system_curr && !_system_volt && !_over_load
                                   && !GlobalState._HVTrip && !GlobalState._LVTrip && !_mcbcurrent && !_mastercurrent;

                    if (safeToRun)
                    {
                        if (noFault)
                        {
                            if (Convert.ToDouble(plcload.ReadWord("40103")) == 1)
                            {
                                if (!llcompleted)
                                {
                                    Thread.Sleep(500);
                                    if (Convert.ToDouble(plcload.ReadWord("40107")) == 1)
                                    {
                                        if (!workcompleted)
                                        {
                                            bool paDataValid = ValidReading(pa.C1) && ValidReading(pa.W1)
                                                                    && ValidReading(pa.V1) && ValidReading(pa.Frq);

                                            double cell7 = Convert.ToDouble(dgvLoadLoss.Rows[index].Cells[1].Value); // I1 (Col 2)
                                            double cell8 = Convert.ToDouble(dgvLoadLoss.Rows[index].Cells[2].Value); // I2 (Col 3)
                                            bool voltageInRange = Math.Abs(cell7 - cell8) > 2;

                                            if (paDataValid && voltageInRange)
                                            {
                                                SaveLLTestResultAsync("LL", "Pass");
                                                SaveHVLoadLossAsync();
                                                plcload.writeword("40005", 8);
                                                Thread.Sleep(500);
                                                pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                                Thread.Sleep(100);

                                                bool flagrahul = false;

                                                while (Convert.ToDouble(plcload.ReadWord("40105")) == 0) { }

                                                if (Convert.ToDouble(plcload.ReadWord("40105")) == 1)
                                                {
                                                    pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                                    Thread.Sleep(100);
                                                    pa.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                                                    Thread.Sleep(100);
                                                }

                                                do
                                                {
                                                    if (Convert.ToDouble(plcload.ReadWord("40106")) == 1)
                                                    {
                                                        GlobalState._TestNo2 += 1;
                                                        AdvanceOrCompleteTest(plcload, pa, ref workcompleted);
                                                    }
                                                } while (Convert.ToDouble(plcload.ReadWord("40106")) != 1);

                                            }
                                            else if (!paDataValid || !voltageInRange)
                                            {
                                                pa1(ref chktime, plcload, pa, ref currenttrip_U, ref currenttrip_V, ref currenttrip_W, ref workcompleted);
                                            }
                                        }
                                        else
                                        {
                                            _discharge_HV = true;
                                        }
                                    }
                                    else if (Convert.ToDouble(plcload.ReadWord("00326")) == 1)
                                    {
                                        GlobalState._TestNo2 += 1;
                                        pa?.tmctl?.Finish(0);
                                        pa = null;
                                        if (HTHT.Count != 0 && HTHT.Count > GlobalState._TestNo2)
                                        {
                                            _discharge_HV = false;
                                            workcompleted = false;
                                            // LLPageLoadCalled = true; // not found � commented
                                        }
                                        else
                                        {
                                            // Completed1 = true; // not found � commented
                                            _discharge_HV = false;
                                            workcompleted = true;
                                            llcompleted = true;
                                            plcload.modcom.TCPClose();
                                        }
                                        _llCts?.Cancel();
                                    }
                                    else
                                    {
                                        // pa1 label � goto converted to method call
                                        pa1(ref chktime, plcload, pa, ref currenttrip_U, ref currenttrip_V, ref currenttrip_W, ref workcompleted);
                                    }
                                }
                            }
                            else
                            {
                                //PLCLoad.ReadWord("40103") != 1 � test not active, stop
                                _discharge_HV = false;
                                // CurrentForm1.Name = ""; // not found � commented
                                workcompleted = true;
                                llcompleted = true;
                                plcload.writeword("40005", 8);
                                plcload.writeword("40005", 0);
                                pa?.tmctl?.Finish(0);
                                // TimerPLC.Stop(); // not found � commented
                                _con2 = true;
                            }
                        }
                        else
                        {
                            // noFault == false � safety/interlock trip
                            SaveLLTestResultAsync("LL", "Fail");
                            SaveHVLoadLossAsync();
                            _discharge_HV = false;
                            workcompleted = true;
                            llcompleted = true;
                            plcload.writeword("40005", 0);
                            pa?.tmctl?.Finish(0);
                            // TimerPLC.Stop();              // not found � commented
                            if (msgbox != null && msgbox.Visible)
                                msgbox.Close();
                        }
                    }
                    else
                    {
                        safeToRun = false; //� emergency/interlock active, abort test
                        _discharge_HV = false;
                        workcompleted = true;
                        llcompleted = true;
                        plcload.writeword("40005", 0);
                        pa?.tmctl?.Finish(0);
                        // TimerPLC.Stop(); // not found � commented
                    }
                }
                while (!workcompleted);

                workcompleted = false;
                pa?.tmctl?.Finish(0);

            }
            catch (Exception ex)
            {
                _logger.LogError("TimerPLC_Tick", ex);
            }
        }

        private void AdvanceOrCompleteTest(PLCEthernetReadWrite plcload, PowerAnalyser pa, ref bool workcompleted)
        {
            try
            {
                _discharge_HV = false;
                // CurrentForm1.Name = ""; // not found � commented
                workcompleted = true;
                llcompleted = true;
                plcload.writeword("40005", 0);
                pa?.tmctl?.Finish(0);
            }
            catch (Exception ex)
            {
                _logger.LogError("AdvanceOrCompleteTest", ex);
            }
        }

        private void pa1(ref int chktime, PLCEthernetReadWrite plcload, PowerAnalyser pa,
                         ref double currenttrip_U, ref double currenttrip_V, ref double currenttrip_W,
                         ref bool workcompleted)
        {
            try
            {
                if (pa == null) return;

                pa.GetData_wt230();
                Thread.Sleep(500);

                var scanner = _scannerService.GetLatestScannerAsync().GetAwaiter().GetResult();
                if (scanner == null) return;

                bool paRawValid = ValidReading(pa.C1) && ValidReading(pa.V1) && ValidReading(pa.W1);
                if (!paRawValid) return;

                if (Convert.ToDouble(plcload.ReadWord("40131")) == 1 && Convert.ToString(_tblPanel.ChkTestLeadResist) == "1")
                {
                    double Iavg50 = Convert.ToDouble(transformer.SecondaryCurrent) / 2;
                    double Wavg50 = Phase_hv == "Three"
                        ? Convert.ToDouble(scanner.Ch12)
                        : Convert.ToDouble(scanner.Ch9);
                    double TotalLeadloss = (Phase_hv == "Three" ? 3 : 2)
                        * Iavg50 * Iavg50
                        * (Convert.ToDouble(_tblPanel.TestLeadResist) / 1000000);
                    double PfCorrfactor = (TotalLeadloss / Wavg50) * 100;
                    string raw = Convert.ToString((100 - PfCorrfactor) / 100);
                    string ScaleFactor = raw.Length > 5 ? raw.Substring(0, 5) : raw;
                    //Thread.Sleep(200);
                    pa.senddata(":INPUT:SCALING:SFACtor:ALL " + ScaleFactor);
                    Thread.Sleep(100);
                    pa.GetData_wt230();
                    //Thread.Sleep(1000);
                }

                // Populate dgvLoadLoss cells from scanner entity
                // Col 0=Temp, Col 1=V(VAvg), Col 2=I1, Col 3=I2, Col 4=I3,
                // Col 5=W1, Col 6=W2, Col 7=W3, Col 8=W Amb (LoadLoss)
                double ScanVal(double? val) => val ?? 0;
                if (Phase_hv == "Three")
                {
                    dgvLoadLoss.Rows[index].Cells[1].Value = ScanVal(scanner.Ch4);  // VAvg
                    dgvLoadLoss.Rows[index].Cells[2].Value = ScanVal(scanner.Ch5);  // I1 - Phase R
                    dgvLoadLoss.Rows[index].Cells[3].Value = ScanVal(scanner.Ch6);  // I2 - Phase Y
                    dgvLoadLoss.Rows[index].Cells[4].Value = ScanVal(scanner.Ch7);  // I3 - Phase B
                    dgvLoadLoss.Rows[index].Cells[5].Value = ScanVal(scanner.Ch9);  // W1
                    dgvLoadLoss.Rows[index].Cells[6].Value = ScanVal(scanner.Ch10); // W2
                    dgvLoadLoss.Rows[index].Cells[7].Value = ScanVal(scanner.Ch11); // W3
                    dgvLoadLoss.Rows[index].Cells[8].Value = ScanVal(scanner.Ch12); // W Amb (Load Loss at Amb)
                    frq = ScanVal(scanner.Ch13);                                     // Frequency (class field)
                    if (InvokeRequired)
                        BeginInvoke(() => txtLoadLossFreq.Text = frq.ToString("0.##"));
                    else
                        txtLoadLossFreq.Text = frq.ToString("0.##");
                }
                else
                {
                    // Single-phase: VAvg = V1, I2/I3/W2/W3 blank
                    dgvLoadLoss.Rows[index].Cells[1].Value = ScanVal(scanner.Ch1);  // VAvg = V1 for single phase
                    dgvLoadLoss.Rows[index].Cells[2].Value = ScanVal(scanner.Ch5);  // I1
                    dgvLoadLoss.Rows[index].Cells[3].Value = "";                    // I2 (blank)
                    dgvLoadLoss.Rows[index].Cells[4].Value = "";                    // I3 (blank)
                    dgvLoadLoss.Rows[index].Cells[5].Value = ScanVal(scanner.Ch9);  // W1
                    dgvLoadLoss.Rows[index].Cells[6].Value = "";                    // W2 (blank)
                    dgvLoadLoss.Rows[index].Cells[7].Value = "";                    // W3 (blank)
                    dgvLoadLoss.Rows[index].Cells[8].Value = ScanVal(scanner.Ch9);  // W Amb = W1 for single phase
                    frq = ScanVal(scanner.Ch13);                                     // Frequency (class field)
                    if (InvokeRequired)
                        BeginInvoke(() => txtLoadLossFreq.Text = frq.ToString("0.##"));
                    else
                        txtLoadLossFreq.Text = frq.ToString("0.##");
                }

                dgvLoadLoss.CellValueChanged += dgvLoadLoss_CellValueChanged;

                if (Convert.ToDouble(plcload.ReadWord("40112")) == 1)
                {
                    if (index == 0)
                    {
                        Thread.Sleep(500);
                        plcload.writeword("40005", 16384);
                        currenttrip_U = currenttrip_U100;
                        currenttrip_V = currenttrip_V100;
                        currenttrip_W = currenttrip_W100;
                    }
                    if (transformer.TotalLoss)
                        index = 1;
                }

                dgvLoadLoss.CellValueChanged -= dgvLoadLoss_CellValueChanged;
                dgvLoadLoss_CellValueChanged(dgvLoadLoss, new DataGridViewCellEventArgs(8, index)); // trigger LL75 calc from W Amb (Col 8)

                // Write PA readings to PLC registers
                int PlcVal(string raw, double scale) =>
                    double.TryParse(raw, out double v) && v < 32769 ? (int)(v * scale) : 0;

                plcload.writeword("40071", PlcVal(pa.V1, 10));
                plcload.writeword("40073", PlcVal(pa.V2, 10));
                plcload.writeword("40075", PlcVal(pa.V3, 10));
                plcload.writeword("40083", PlcVal(pa.get_Vavg(), 10));
                plcload.writeword("40077", PlcVal(pa.C1, 100));
                plcload.writeword("40079", PlcVal(pa.C2, 100));
                plcload.writeword("40081", PlcVal(pa.C3, 100));
                plcload.writeword("40085", Phase_hv == "Three"
                    ? PlcVal(pa.Cavg, 100)   // Three phase
                    : PlcVal(pa.C1, 100)); // Single phase

                bool paValidFull = ValidReading(pa.C1) && ValidReading(pa.W1)
                                && ValidReading(pa.V1) && ValidReading(pa.Frq);

                if (Phase_hv == "Three")
                {
                    double paC1 = double.TryParse(pa.C1, out double c1) ? c1 : 0;
                    double paC2 = double.TryParse(pa.C2, out double c2) ? c2 : 0;
                    double paC3 = double.TryParse(pa.C3, out double c3) ? c3 : 0;

                    bool paOverCurrent = paC1 > currenttrip_U || paC2 > currenttrip_V || paC3 > currenttrip_W;

                    if (paOverCurrent)
                    {
                        Thread.Sleep(200);
                        plcload.writeword("40010", 1);
                        GlobalState.vbtrip = true;
                        GlobalState._lltrip = true;
                        overvalue = Convert.ToDouble(pa.get_Vavg());

                        string tripPhase = paC1 > currenttrip_U ? "R Phase Over Current Trip"
                                         : paC2 > currenttrip_V ? "Y Phase Over Current Trip"
                                         : "B Phase Over Current Trip";

                        double tripCurrent = paValidFull
                            ? (paC1 > currenttrip_U ? paC1 : paC2 > currenttrip_V ? paC2 : paC3)  // normal trip
                            : (paC1 < currenttrip_U ? paC1 : paC2 < currenttrip_V ? paC2 : paC3); // CurrentTrip label (VB Else)

                        string faultType = paValidFull ? "Current" : "Voltage";
                        double primRated = Convert.ToDouble(transformer.PrimaryCurrent);
                        double perError = ((tripCurrent - primRated) / primRated) * 100;

                        var faultSvcLL3 = _scopeFactory?.CreateScope().ServiceProvider.GetRequiredService<FaultDataService>();
                        faultSvcLL3?.LogFaultAsync(GlobalState.SerialNo1, faultType, tripPhase ?? string.Empty, transformer?.PrimaryCurrent.ToString(), transformer?.PrimaryVoltage.ToString(), tripCurrent.ToString(), perError, "Load Loss Test").GetAwaiter().GetResult();

                        this.BeginInvoke(() =>
                        {
                            if (hvmsgBox == null || hvmsgBox.IsDisposed)
                                hvmsgBox = new FrmHVMessageBox();
                            hvmsgBox.Label1.Text = tripPhase;
                        });
                        SaveLLTestResultAsync("LL", "Fail");
                        SaveHVLoadLossAsync();

                        _discharge_HV = false;
                        // CurrentForm1.Name = ""; // not found � commented
                        workcompleted = true;
                        llcompleted = true;
                        pa?.tmctl?.Finish(0);
                        // TimerPLC.Stop(); // not found � commented
                        chktime += 1;
                    }
                }
                else
                {
                    // Single phase
                    double paC1 = double.TryParse(pa.C1, out double c1) ? c1 : 0;
                    double paC3 = double.TryParse(pa.C3, out double c3) ? c3 : 0;

                    if (paC3 < currenttrip_U && paC1 < currenttrip_W)
                    {
                        if (!llcompleted)
                        {
                            if (paValidFull)
                            {
                                double v7 = Convert.ToDouble(dgvLoadLoss.Rows[index].Cells[2].Value); // I1 (Col 2)
                                double v8 = Convert.ToDouble(dgvLoadLoss.Rows[index].Cells[3].Value); // I2 (Col 3, blank for single-phase)
                                if (Math.Abs(v7 - v8) > 2)
                                {
                                    _discharge_HV = false;
                                    // CurrentForm1.Name = ""; // not found � commented
                                    workcompleted = true;
                                    llcompleted = true;
                                    Thread.Sleep(1000);
                                    plcload.writeword("40005", 8);
                                    pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00"); // Added on 9-11-2019
                                    Thread.Sleep(100);
                                }
                                // else ? continue loop (goto pa1 equivalent � next iteration)
                            }
                            // else ? continue loop
                        }
                        else
                            _discharge_HV = true;
                    }
                    else
                    {
                        if (paValidFull)
                        {
                            Thread.Sleep(200);
                            plcload.writeword("40010", 1);
                            GlobalState.vbtrip = true;
                            GlobalState._lltrip = true;
                            overvalue = Convert.ToDouble(pa.get_Vavg());
                            double primRated = Convert.ToDouble(transformer.PrimaryCurrent);
                            double perError = ((currenttrip_U - primRated) / primRated) * 100;
                            var faultSvcLL1 = _scopeFactory?.CreateScope().ServiceProvider.GetRequiredService<FaultDataService>();
                            faultSvcLL1?.LogFaultAsync(GlobalState.SerialNo1, "Current", "Over Current Trip", transformer?.PrimaryCurrent.ToString(), transformer?.PrimaryVoltage.ToString(), currenttrip_U.ToString(), perError, "Load Loss Test").GetAwaiter().GetResult();
                            this.BeginInvoke(() =>
                            {
                                if (hvmsgBox == null || hvmsgBox.IsDisposed)
                                    hvmsgBox = new FrmHVMessageBox();
                                hvmsgBox.Label1.Text = "Over Current Trip";
                            });
                            SaveLLTestResultAsync("LL", "Fail");
                            SaveHVLoadLossAsync();

                            _discharge_HV = false;
                            // CurrentForm1.Name = ""; // not found � commented
                            workcompleted = true;
                            llcompleted = true;
                            pa?.tmctl?.Finish(0);
                            // TimerPLC.Stop(); // not found � commented
                        }
                        // else ? continue loop (goto pa1 equivalent)
                    }
                }
            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message + "\n" + ex.InnerException); // not found � commented
                // CurrentForm1.Name = ""; // not found � combtnAquiremented
                _discharge_HV = false;
                workcompleted = true;
                llcompleted = true;
                //pa?.tmctl?.Finish(0);
                // TimerPLC.Stop(); // not found � commented
            }
        }

        private void TimerPLC_TickNLL(CancellationToken ct)
        {

            PLCEthernetReadWrite PLCNoload = null;
            try
            {
                string strcon = UtilityClass.GetConfig("ConnectionString");
                int noloadcount = 0;
                index = 0;
                dgvNoloadLoss.Rows[index].Cells[5].Value = "";

                string plcIp = UtilityClass.GetConfig("PlcIP");
                PLCNoload = new PLCEthernetReadWrite(plcIp, "502");

                var con1 = new SqlConnection(strcon);
                CTR = PtrCtr(txtctr.Text);
                PTR = PtrCtr(txtptr.Text);
                _logger.LogInfo($"NLL: TimerPLC_TickNLL starting — SrNo={GlobalState.SerialNo1} MainID={GlobalState.BulkMainID} Phase={Phase_hv} PTR={PTR} CTR={CTR}");
                Thread.Sleep(250);
                var pa = new PowerAnalyser(con1);
                Thread.Sleep(500);
                pa.senddata(Phase_hv == "Single" ? ":INPUT:WIRING P1W3" : ":INPUT:WIRING P3W4");
                Thread.Sleep(250);
                pa.senddata(":INPUT:VOLTAGE:AUTO 1");
                Thread.Sleep(250);
                pa.senddata(":INPUT:SCALING:VT:ALL " + PTR);
                Thread.Sleep(250);
                pa.senddata(":INPUT:SCALING:CT:ALL " + CTR);
                Thread.Sleep(1000);
                pa.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                Thread.Sleep(300);

                do
                {
                    if (!emer && !dead_switch && !_isolator && !_contactor && !_barricade && !_Crane && !_partition && !_system_over_temp)
                    {
                        if (!_system_curr && !_system_volt && !_over_load && !GlobalState._HVTrip && !GlobalState._LVTrip && !_mcbcurrent && !_mastercurrent)
                        {
                            double plc40103 = Convert.ToDouble(PLCNoload.ReadWord("40103"));
                            _logger.LogInfo($"NLL: loop tick — index={index} PLC[40103]={plc40103} nllcompleted={nllcompleted}");
                            if (plc40103 == 1)
                            {
                                if (dgvNoloadLoss.Rows[index].Cells[5] != null)
                                {
                                    if (!Convert.IsDBNull(dgvNoloadLoss.Rows[index].Cells[5].Value))
                                    {
                                        double plc40104 = Convert.ToDouble(PLCNoload.ReadWord("40104"));
                                        _logger.LogInfo($"NLL: PLC[40104]={plc40104}");
                                        if (plc40104 == 1)
                                        {
                                            if (Convert.ToString(_tblPanel.NLLChkTestLeadResist) == "1")
                                            {
                                                double Iavg100, Wavg100, TotalLeadloss, PfCorrfactor, ScaleFactor;
                                                if (Phase_hv == "Three")
                                                {
                                                    Iavg100 = Convert.ToDouble(pa.Cavg);
                                                    TotalLeadloss = 3 * Iavg100 * Iavg100 * (Convert.ToDouble(_tblPanel.NLLTestLeadResist) / 1000000);
                                                    Wavg100 = Convert.ToDouble(pa.Wavg);
                                                    PfCorrfactor = (TotalLeadloss / Wavg100) * 100;
                                                }
                                                else
                                                {
                                                    Iavg100 = Convert.ToDouble(pa.Cavg);
                                                    TotalLeadloss = 2 * Iavg100 * Iavg100 * (Convert.ToDouble(_tblPanel.NLLTestLeadResist) / 1000000);
                                                    Wavg100 = Convert.ToDouble(pa.Wavg);
                                                    PfCorrfactor = (TotalLeadloss / Wavg100) * 100;
                                                }
                                                string scaleFacStr = Convert.ToString((100 - PfCorrfactor) / 100);
                                                ScaleFactor = Convert.ToDouble(scaleFacStr.Length > 5 ? scaleFacStr.Substring(0, 5) : scaleFacStr);
                                                Thread.Sleep(200);
                                                pa.senddata(":INPUT:SCALING:SFACtor:ALL " + ScaleFactor);
                                                Thread.Sleep(500);
                                            }

                                            if (pa.V1.ToString() != pa.C1.ToString())
                                            {
                                                _logger.LogInfo($"NLL: Voltage current comparision");
                                                if ((Phase_hv == "Single" && Convert.ToDouble(pa.C1) < Current_U) ||
                                                    (Convert.ToDouble(pa.C1) < Current_U && Convert.ToDouble(pa.C2) < Current_V && Convert.ToDouble(pa.C3) < Current_W))
                                                {
                                                    _logger.LogInfo($"NLL: Tripping Current comparision");
                                                    if ((Phase_hv == "Single" && Convert.ToDouble(pa.V1) < voltagetrip_U) || Convert.ToDouble(pa.get_Vavg()) < voltagetrip_AvgVolt)
                                                    {
                                                        _logger.LogInfo($"NLL: Tripping Voltage comparision");
                                                        if (!nllcompleted)
                                                        {
                                                            if (ValidReading(Convert.ToDouble(pa.C1)) && ValidReading(Convert.ToDouble(pa.W1)) && ValidReading(Convert.ToDouble(pa.V1)) &&
                                                                (Phase_hv == "Single" || ValidReading(Convert.ToDouble(pa.Frq))))
                                                            {
                                                                _logger.LogInfo($"NLL: PA data valid — V1={pa.V1} C1={pa.C1} W1={pa.W1} Frq={pa.Frq}. Saving result.");
                                                                Thread.Sleep(500);
                                                                SaveNLLTestResultAsync("NLL", "Pass");
                                                                _logger.LogInfo("NLL: SaveNLLTestResultAsync complete. Calling SaveHVNoLoadLossAsync.");
                                                                SaveHVNoLoadLossAsync();
                                                                _logger.LogInfo("NLL: SaveHVNoLoadLossAsync complete.");
                                                                PLCNoload.writeword("40005", 2);
                                                                Thread.Sleep(1000);
                                                                pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                                                Thread.Sleep(100);
                                                                pa.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                                                                Thread.Sleep(100);

                                                                if (Convert.ToDouble(PLCNoload.ReadWord("40105")) == 0)
                                                                {
                                                                    _logger.LogInfo("NLL: Waiting for PLC[40105]=1 (next-tap trigger)…");
                                                                    int waitTicks = 0;
                                                                    while (Convert.ToDouble(PLCNoload.ReadWord("40105")) != 1)
                                                                    {
                                                                        Thread.Sleep(50);
                                                                        //waitTicks++;
                                                                        //if (waitTicks >= 200) // 10-second hard timeout
                                                                        //{
                                                                        //    _logger.LogError($"NLL: Timeout — PLC[40105] never reached 1 after {waitTicks * 50}ms. Proceeding.");
                                                                        //    break;
                                                                        //}
                                                                    }
                                                                    _logger.LogInfo($"NLL: PLC[40105] wait done after {waitTicks} ticks.");
                                                                }

                                                                if (Convert.ToDouble(PLCNoload.ReadWord("40105")) == 1)
                                                                {
                                                                    pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                                                    Thread.Sleep(100);
                                                                    pa.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                                                                    Thread.Sleep(100);
                                                                }

                                                                bool flagrahul = false;
                                                                do
                                                                {
                                                                    if (Convert.ToDouble(PLCNoload.ReadWord("40106")) == 1)
                                                                    {
                                                                        GlobalState._TestNo2++;
                                                                        flagrahul = true;
                                                                        if (HTHT.Count > GlobalState._TestNo2 || HTHT.Count != GlobalState._TestNo2)
                                                                        {
                                                                            _discharge_HV = false;
                                                                            Nllthreadcompleted = true;
                                                                            NLLPageLoadCalled = true;
                                                                            if (pa != null) pa.tmctl.Finish(0);
                                                                            //PLCNoload.modcom.TCPClose();
                                                                            //PLCNoload = null;
                                                                        }
                                                                        else
                                                                        {
                                                                            _discharge_HV = false;
                                                                            // CurrentForm1.Name = "";
                                                                            Nllthreadcompleted = true;
                                                                            nllcompleted = true;
                                                                            PLCNoload.writeword("40005", 0);
                                                                            if (pa != null) pa.tmctl.Finish(0);
                                                                            PLCNoload.modcom.TCPClose();
                                                                            PLCNoload = null;
                                                                        }
                                                                    }
                                                                } while (Convert.ToDouble(PLCNoload?.ReadWord("40106")) != 1);

                                                                //if (Convert.ToDouble(PLCNoload?.ReadWord("40106")) == 1 && !flagrahul)
                                                                //{
                                                                //    GlobalState._TestNo2++;
                                                                //    if (HTHT.Count > GlobalState._TestNo2 || HTHT.Count != GlobalState._TestNo2)
                                                                //    {
                                                                //        _discharge_HV = false;
                                                                //        Nllthreadcompleted = true;
                                                                //        NLLPageLoadCalled = true;
                                                                //        PLCNoload.modcom.TCPClose();
                                                                //        if (pa != null) pa.tmctl.Finish(0);
                                                                //        PLCNoload = null;
                                                                //    }
                                                                //    else
                                                                //    {
                                                                //        _discharge_HV = false;
                                                                //        //CurrentForm1.Name = "";
                                                                //        Nllthreadcompleted = true;
                                                                //        nllcompleted = true;
                                                                //        PLCNoload.writeword("40005", 0);
                                                                //        if (pa != null) pa.tmctl.Finish(0);
                                                                //        PLCNoload.modcom.TCPClose();
                                                                //        PLCNoload = null;
                                                                //    }
                                                                //}
                                                            }
                                                            else
                                                            {
                                                                NLLp1(ref PLCNoload, ref pa); //goto pa1;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            _discharge_HV = true;
                                                        }

                                                        //if (rated_power + 3 < Convert.ToDouble(dgvNoloadLoss.Rows[index].Cells[5].Value))
                                                        //{
                                                        //    if (noloadcount >= 40)
                                                        //    {
                                                        //        if (!nllcompleted)
                                                        //        {
                                                        //            PLCNoload.writeword("40005", 2);
                                                        //            Thread.Sleep(1000);
                                                        //            pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                                        //            Thread.Sleep(100);
                                                        //        }
                                                        //        else _discharge_HV = true;
                                                        //    }
                                                        //    else
                                                        //    {
                                                        //        noloadcount++;
                                                        //        NLLp1(ref PLCNoload, ref pa);  //goto pa1; 
                                                        //    }
                                                        //}
                                                        //else
                                                        //{
                                                        //    NLLp1(ref PLCNoload, ref pa); //goto pa1;
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        NLLVoltageTrip(ref PLCNoload, ref pa);
                                                    }
                                                }
                                                else
                                                {
                                                    NllCurrentTrip(ref PLCNoload, ref pa);
                                                }
                                            }
                                            else
                                            {
                                                NLLp1(ref PLCNoload, ref pa);// goto pa1;
                                            }
                                        }
                                        else if (Convert.ToDouble(PLCNoload.ReadWord("00324")) == 1)
                                        {
                                            nllint = 0;
                                            GlobalState._TestNo2++;
                                            if (pa != null) pa.tmctl.Finish(0);
                                            pa = null;
                                            if (HTHT.Count > GlobalState._TestNo2 || HTHT.Count != GlobalState._TestNo2)
                                            {
                                                // t1.Stop();
                                                //Timer1.Enabled = false;
                                                _discharge_HV = false;
                                                Nllthreadcompleted = true;
                                                NLLPageLoadCalled = true;
                                            }
                                            else
                                            {
                                                _discharge_HV = false;
                                                //CurrentForm1.Name = "";
                                                Nllthreadcompleted = true;
                                                nllcompleted = true;
                                            }
                                        }
                                        else
                                        {
                                            NLLp1(ref PLCNoload, ref pa);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _discharge_HV = false;
                                //CurrentForm1.Name = "";
                                Nllthreadcompleted = true;
                                nllcompleted = true;
                                if (pa != null) pa.tmctl.Finish(0);
                                //TimerPLC.Stop();
                                PLCNoload.writeword("40005", 2);
                                PLCNoload.writeword("40005", 0);
                                _con2 = true;
                            }
                        }
                        else
                        {
                            SaveNLLTestResultAsync("NLL", "Fail");
                            SaveHVNoLoadLossAsync();
                            _discharge_HV = false;
                            // CurrentForm1.Name = "";
                            Nllthreadcompleted = true;
                            nllcompleted = true;
                            if (pa != null) pa.tmctl.Finish(0);
                            // TimerPLC.Stop();
                            PLCNoload.writeword("40005", 2);
                            this.BeginInvoke(() =>
                            {
                                if (msgbox == null || msgbox.IsDisposed)
                                    msgbox = new FrmLVMessgaeBox();
                                if (!msgbox.Visible)
                                {
                                    msgbox.Show(this);
                                    msgbox.BringToFront();
                                }
                            });
                        }
                    }
                    else
                    {
                        _discharge_HV = false;
                        //CurrentForm1.Name = "";
                        Nllthreadcompleted = true;
                        nllcompleted = true;
                        PLCNoload.writeword("40005", 0);
                        // t1.Stop();
                        if (pa != null) pa.tmctl.Finish(0);
                        //TimerPLC.Stop();
                    }
                } while (!Nllthreadcompleted);

                _logger.LogInfo($"NLL: TimerPLC_TickNLL loop exited. nllcompleted={nllcompleted}");
                Nllthreadcompleted = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("NLL: TimerPLC_TickNLL inner exception", ex);
                _discharge_HV = false;
                //CurrentForm1.Name = "";
                Nllthreadcompleted = true;
                nllcompleted = true;
                if (pa != null) pa.tmctl.Finish(0);
                //TimerPLC.Stop();
                if (PLCNoload != null)
                {
                    PLCNoload.writeword("40005", 2);
                    PLCNoload.writeword("40005", 0);
                }
                _con2 = true;
            }
        }

        private void NLLVoltageTrip(ref PLCEthernetReadWrite PLCNoload, ref PowerAnalyser? pa)
        {
            if ((Phase_hv == "Single" && pa.V1.ToString() != "9.91E+37") &&
                                                                    (pa.V1.ToString() != "9.91E+37" && pa.V2.ToString() != "9.91E+37" && pa.V3.ToString() != "9.91E+37" && pa.Frq.ToString() != "9.91E+37"))
            {
                GlobalState._nlltrip = true;
                PLCNoload.writeword("40010", 1);
                GlobalState.vbtrip = true;

                // Full reading snapshot + why it tripped, for post-mortem diagnosis from the log
                // file (previously only "Over Voltage Trip" with no values was ever logged).
                double vAvgAtTrip = Convert.ToDouble(pa.get_Vavg());
                string voltageTripReason = Phase_hv == "Single"
                    ? $"V1 {pa.V1}V exceeded the configured limit {voltagetrip_U:0.###}V"
                    : $"Vavg {vAvgAtTrip:0.###}V exceeded the configured limit {voltagetrip_AvgVolt:0.###}V";
                _logger.LogInfo(
                    $"NLL: VOLTAGE TRIP — {voltageTripReason}. Phase={Phase_hv}, SrNo={GlobalState.SerialNo1}. " +
                    $"Readings: V1={pa.V1}V, V2={pa.V2}V, V3={pa.V3}V, Vavg={vAvgAtTrip:0.###}V, Frq={pa.Frq}Hz, " +
                    $"C1={pa.C1}A, C2={pa.C2}A, C3={pa.C3}A. " +
                    $"Configured limits: U={voltagetrip_U:0.###}V, V={voltagetrip_V:0.###}V, W={voltagetrip_W:0.###}V, Avg={voltagetrip_AvgVolt:0.###}V.");

                //if (Phase_hv == "Three")
                //{
                //    strsql = "insert into faultdata (faulttime,rating,designvalue,overvalue,faulttype,faultdesc,srno,per_error,testname) values(getdate(),'" +
                //        DTMAIN1.Rows[0]["prim_mva"] + "','" + voltagetrip_AvgVolt + "','" + pa.Vavg + "','Voltage','Over Voltage Trip','" +
                //        GlobalState.SerialNo1 + "','" + ((Convert.ToDouble(pa.Vavg) - voltagetrip_AvgVolt) / voltagetrip_AvgVolt) * 100 + "','No Load Loss')";
                //}
                //else
                //{
                //    strsql = "insert into faultdata (faulttime,rating,designvalue,overvalue,faulttype,faultdesc,srno,per_error,testname) values(getdate(),'" +
                //        DTMAIN1.Rows[0]["prim_mva"] + "','" + DTMAIN1.Rows[0]["Sec_ratedVol"] + "','" + voltagetrip_U + "','Voltage','Over Voltage Trip','" +
                //        GlobalState.SerialNo1 + "','" + ((voltagetrip_U - Convert.ToDouble(DTMAIN1.Rows[0]["Sec_ratedVol"])) / Convert.ToDouble(DTMAIN1.Rows[0]["Sec_ratedVol"])) * 100 + "','No Load Loss')";
                //}
                //UpdateData(strsql);
                this.BeginInvoke(() =>
                {
                    if (hvmsgBox == null || hvmsgBox.IsDisposed)
                        hvmsgBox = new FrmHVMessageBox();
                    hvmsgBox.Label1.Text = "Over Voltage Trip";
                    if (!hvmsgBox.Visible)
                    {
                        hvmsgBox.Show(this);
                        hvmsgBox.BringToFront();
                    }
                });
                SaveNLLTestResultAsync("NLL", "Fail");
                SaveHVNoLoadLossAsync();
                _discharge_HV = false;
                Nllthreadcompleted = true;
                nllcompleted = true;
                PLCNoload.writeword("40005", 2);
                overvalue = Convert.ToDouble(pa.get_Vavg());
                if (pa != null) pa.tmctl.Finish(0);
                PLCNoload.modcom.TCPClose();
                PLCNoload = null;
                //TimerPLC.Stop();
                return;
            }
            else
            {
                NLLp1(ref PLCNoload, ref pa); //goto pa1;
            }
        }

        private void NllCurrentTrip(ref PLCEthernetReadWrite PLCNoload, ref PowerAnalyser? pa)
        {
            if ((Phase_hv == "Single" && ValidReading(pa.C1)) ||
                (ValidReading(pa.C1) && ValidReading(pa.C2) && ValidReading(pa.C3) && ValidReading(pa.Frq)))
            {
                if (Math.Abs(Convert.ToDouble(dgvNoloadLoss.Rows[index].Cells[9].Value) - Convert.ToDouble(pa.V1)) > 0)
                {
                    GlobalState._nlltrip = true;
                    PLCNoload.writeword("40010", 1);
                    GlobalState.vbtrip = true;

                    // Full reading snapshot up front, regardless of phase — previously only the
                    // tripping phase's current was ever recorded (via FaultDataService), with no
                    // voltage/frequency context and nothing at all in the log file.
                    _logger.LogInfo(
                        $"NLL: CURRENT TRIP — Phase={Phase_hv}, SrNo={GlobalState.SerialNo1}. " +
                        $"Readings: C1={pa.C1}A, C2={pa.C2}A, C3={pa.C3}A, " +
                        $"V1={pa.V1}V, V2={pa.V2}V, V3={pa.V3}V, Frq={pa.Frq}Hz. " +
                        $"Configured current limits: U={Current_U:0.###}A, V={Current_V:0.###}A, W={Current_W:0.###}A.");

                    if (Phase_hv == "Three")
                    {
                        var C1 = Convert.ToDouble(pa.C1);
                        var C2 = Convert.ToDouble(pa.C2);
                        var C3 = Convert.ToDouble(pa.C3);
                        double setValue = C1 > Current_U ? Current_U : (C2 > Current_V ? Current_V : (C3 > Current_W ? Current_W : 0));
                        double overCurrent = C1 > Current_U ? C1 : (C2 > Current_V ? C2 : (C3 > Current_W ? C3 : 0));
                        string tripDesc = C1 > Current_U ? "R Phase Over Currnet Trip" : (C2 > Current_V ? "Y Phase Over Currnet Trip" : (C3 > Current_W ? "B Phase Over Currnet Trip" : "0"));
                        double nllRating3 = (double)(transformer?.KVA ?? 0);
                        double nllPerError3 = setValue != 0 ? ((overCurrent - setValue) / setValue) * 100 : 0;
                        _logger.LogInfo(
                            $"NLL: CURRENT TRIP reason — {tripDesc}: measured {overCurrent:0.###}A exceeded limit {setValue:0.###}A " +
                            $"by {nllPerError3:0.##}% (rating={nllRating3:0.###} KVA).");
                        var faultSvc3 = _scopeFactory?.CreateScope().ServiceProvider.GetRequiredService<FaultDataService>();
                        faultSvc3?.LogFaultAsync(GlobalState.SerialNo1, "Current", tripDesc, nllRating3.ToString(), setValue.ToString(), overCurrent.ToString(), nllPerError3, "No Load Loss").GetAwaiter().GetResult();
                        this.BeginInvoke(() =>
                        {
                            if (hvmsgBox == null || hvmsgBox.IsDisposed)
                                hvmsgBox = new FrmHVMessageBox();
                            hvmsgBox.Label1.Text = tripDesc;
                        });
                    }
                    else
                    {
                        double nllRating1 = (double)(transformer?.KVA ?? 0);
                        double secRatedCur1 = (double)(transformer?.SecondaryCurrent ?? 0);
                        double nllPerError1 = secRatedCur1 != 0 ? ((Current_U - secRatedCur1) / secRatedCur1) * 100 : 0;
                        _logger.LogInfo(
                            $"NLL: CURRENT TRIP reason — Over Current Trip: measured C1={pa.C1}A exceeded limit {Current_U:0.###}A " +
                            $"(rated secondary current={secRatedCur1:0.###}A, error={nllPerError1:0.##}%).");
                        var faultSvc1 = _scopeFactory?.CreateScope().ServiceProvider.GetRequiredService<FaultDataService>();
                        faultSvc1?.LogFaultAsync(GlobalState.SerialNo1, "Current", "Over Current Trip", nllRating1.ToString(), transformer?.SecondaryVoltage.ToString(), Current_U.ToString(), nllPerError1, "No Load Loss").GetAwaiter().GetResult();
                    }
                    SaveNLLTestResultAsync("NLL", "Fail");
                    SaveHVNoLoadLossAsync();
                    //if (!hvmsgBox.Visible)
                    //{
                    //    hvmsgBox.Show(this);
                    //    hvmsgBox.BringToFront();
                    //}
                    _discharge_HV = false;
                    //CurrentForm1.Name = "";
                    Nllthreadcompleted = true;
                    nllcompleted = true;
                    overvalue = Convert.ToDouble(pa.get_Vavg());
                    if (pa != null) pa.tmctl.Finish(0);
                    PLCNoload.modcom.TCPClose();
                    PLCNoload = null;
                    //TimerPLC.Stop();
                    return;
                }
                else
                {
                    NLLp1(ref PLCNoload, ref pa);// goto pa1;
                }
                //chktime++;
            }
            else
            {
                NLLp1(ref PLCNoload, ref pa); //goto pa1;
            }
        }

        private void NLLp1(ref PLCEthernetReadWrite PLCNoload, ref PowerAnalyser? pa)
        {
            if (pa != null)
            {
                _logger.LogInfo($"NLL: NLLp1 — calling GetData_wt230 (index={index} Phase={Phase_hv})");
                Thread.Sleep(550);
                if (Phase_hv == "Three")
                    pa.GetData_wt230(Root3);
                else
                {
                    Root3 = 1;
                    pa.GetData_wt230(Root3);
                }
                _logger.LogInfo($"NLL: NLLp1 — GetData_wt230 returned. V1={pa.V1} C1={pa.C1} W1={pa.W1} Frq={pa.Frq}");
                Thread.Sleep(550);
                _logger.LogInfo("NLL: NLLp1 — fetching scanner data from DB...");
                var dtScaner = _scannerService.GetLatestScannerAsync().GetAwaiter().GetResult();
                _logger.LogInfo($"NLL: NLLp1 — scanner fetch done. HasData={dtScaner != null}");
                if (dtScaner != null)
                {
                    if (Phase_hv == "Three")
                    {
                        if (ValidReading(pa.C1) && ValidReading(pa.W1)
                                && ValidReading(pa.V1) && ValidReading(pa.Frq))
                        {
                            nll_voltage = DBNull.Value.Equals(dtScaner.Ch4) ? 0 : Convert.ToDouble(dtScaner.Ch4);

                            pa.V1 = DBNull.Value.Equals(dtScaner.Ch1) ? "0" : Convert.ToString(dtScaner.Ch1);
                            pa.V2 = DBNull.Value.Equals(dtScaner.Ch2) ? "0" : Convert.ToString(dtScaner.Ch2);
                            pa.V3 = DBNull.Value.Equals(dtScaner.Ch3) ? "0" : Convert.ToString(dtScaner.Ch3);

                            // col 0 (VB col 7): ch4 as Vavg
                            dgvNoloadLoss.Rows[index].Cells[0].Value = DBNull.Value.Equals(dtScaner.Ch4) ? 0 : Convert.ToDouble(dtScaner.Ch4);
                            var valuetoSend = DBNull.Value.Equals(dtScaner.Ch4) ? "0" : Convert.ToString(dtScaner.Ch4);
                            pa.set_Vavg(1.732, valuetoSend);
                            // col 1 (VB col  : ch14
                            dgvNoloadLoss.Rows[index].Cells[1].Value = dtScaner.Ch14;

                            // col 2 (VB col 9): ch5 = C1
                            dgvNoloadLoss.Rows[index].Cells[2].Value = dtScaner.Ch5;
                            pa.C1 = DBNull.Value.Equals(dtScaner.Ch5) ? "0" : Convert.ToString(dtScaner.Ch5);

                            // col 3 (VB col 10): ch6 = C2
                            dgvNoloadLoss.Rows[index].Cells[3].Value = dtScaner.Ch6;
                            pa.C2 = DBNull.Value.Equals(dtScaner.Ch6) ? "0" : Convert.ToString(dtScaner.Ch6);

                            // col 4 (VB col 11): ch7 = C3
                            dgvNoloadLoss.Rows[index].Cells[4].Value = dtScaner.Ch7;
                            pa.C3 = DBNull.Value.Equals(dtScaner.Ch7) ? "0" : Convert.ToString(dtScaner.Ch7);

                            // col 5 (VB col 12): ch8 = Cavg
                            dgvNoloadLoss.Rows[index].Cells[5].Value = dtScaner.Ch8;
                            pa.Cavg = DBNull.Value.Equals(dtScaner.Ch8) ? "0" : Convert.ToString(dtScaner.Ch8);

                            // col 6 (VB col 13): ch9 = W1
                            dgvNoloadLoss.Rows[index].Cells[6].Value = dtScaner.Ch9;
                            pa.W1 = DBNull.Value.Equals(dtScaner.Ch9) ? "0" : Convert.ToString(dtScaner.Ch9);

                            // col 7 (VB col 14): ch10 = W2
                            dgvNoloadLoss.Rows[index].Cells[7].Value = dtScaner.Ch10;
                            pa.W2 = DBNull.Value.Equals(dtScaner.Ch10) ? "0" : Convert.ToString(dtScaner.Ch10);

                            // col 8 (VB col 15): ch11 = W3
                            dgvNoloadLoss.Rows[index].Cells[8].Value = dtScaner.Ch11;
                            pa.W3 = DBNull.Value.Equals(dtScaner.Ch11) ? "0" : Convert.ToString(dtScaner.Ch11);

                            // col 9 (VB col 16): ch12 = Wavg
                            dgvNoloadLoss.Rows[index].Cells[9].Value = dtScaner.Ch12;
                            pa.Wavg = DBNull.Value.Equals(dtScaner.Ch12) ? "0" : Convert.ToString(dtScaner.Ch12);

                            frq = Convert.ToDouble(dtScaner.Ch13);
                            if (InvokeRequired)
                                BeginInvoke(() => txtFrequency.Text = frq.ToString("0.##"));
                            else
                                txtFrequency.Text = frq.ToString("0.##");
                        }
                    }
                    else
                    {
                        if (ValidReading(pa.C1) && ValidReading(pa.W1) && ValidReading(pa.V1))
                        {
                            nll_voltage = DBNull.Value.Equals(dtScaner.Ch1) ? 0 : Convert.ToDouble(dtScaner.Ch1);
                            pa.V1 = DBNull.Value.Equals(dtScaner.Ch1) ? "0" : Convert.ToString(dtScaner.Ch1);
                            pa.V2 = DBNull.Value.Equals(dtScaner.Ch2) ? "0" : Convert.ToString(dtScaner.Ch2);
                            pa.V3 = DBNull.Value.Equals(dtScaner.Ch3) ? "0" : Convert.ToString(dtScaner.Ch3);
                            // --ch1 as Vavg
                            dgvNoloadLoss.Rows[index].Cells[7].Value = DBNull.Value.Equals(dtScaner.Ch1) ? 0 : Convert.ToDouble(dtScaner.Ch1);
                            // pa.Vavg = DBNull.Value.Equals(dtScaner.Ch1) ? 0 : Convert.ToDouble(dtScaner.Ch1);
                            dgvNoloadLoss.Rows[index].Cells[8].Value = Convert.ToDouble(dtScaner.Ch14) * 3;
                            dgvNoloadLoss.Rows[index].Cells[9].Value = dtScaner.Ch5;
                            pa.C1 = DBNull.Value.Equals(dtScaner.Ch5) ? "0" : Convert.ToString(dtScaner.Ch5);
                            dgvNoloadLoss.Rows[index].Cells[10].Value = "";
                            pa.C2 = DBNull.Value.Equals(dtScaner.Ch6) ? "0" : Convert.ToString(dtScaner.Ch6);
                            dgvNoloadLoss.Rows[index].Cells[11].Value = "";
                            pa.C3 = DBNull.Value.Equals(dtScaner.Ch7) ? "0" : Convert.ToString(dtScaner.Ch7);
                            // --ch5 as Cavg
                            dgvNoloadLoss.Rows[index].Cells[12].Value = dtScaner.Ch5;
                            pa.Cavg = DBNull.Value.Equals(dtScaner.Ch5) ? "0" : Convert.ToString(dtScaner.Ch5);
                            dgvNoloadLoss.Rows[index].Cells[13].Value = dtScaner.Ch9;
                            pa.W1 = DBNull.Value.Equals(dtScaner.Ch9) ? "0" : Convert.ToString(dtScaner.Ch9);
                            dgvNoloadLoss.Rows[index].Cells[14].Value = "";
                            pa.W2 = DBNull.Value.Equals(dtScaner.Ch10) ? "0" : Convert.ToString(dtScaner.Ch10);
                            dgvNoloadLoss.Rows[index].Cells[15].Value = "";
                            pa.W3 = DBNull.Value.Equals(dtScaner.Ch11) ? "0" : Convert.ToString(dtScaner.Ch11);
                            // --ch9 as Wavg
                            dgvNoloadLoss.Rows[index].Cells[16].Value = dtScaner.Ch9;
                            pa.Wavg = DBNull.Value.Equals(dtScaner.Ch9) ? "0" : Convert.ToString(dtScaner.Ch9);
                            frq = Convert.ToDouble(dtScaner.Ch13);
                            if (InvokeRequired)
                                BeginInvoke(() => txtFrequency.Text = frq.ToString("0.##"));
                            else
                                txtFrequency.Text = frq.ToString("0.##");
                        }
                    }

                    PLCNoload.writeword("40071", (int)(dtScaner.Ch1 < 32769 ? dtScaner.Ch1 * 10 : 0));
                    PLCNoload.writeword("40073", (int)(dtScaner.Ch2 < 32769 ? dtScaner.Ch2 * 10 : 0));
                    PLCNoload.writeword("40075", (int)(dtScaner.Ch3 < 32769 ? dtScaner.Ch3 * 10 : 0));
                    PLCNoload.writeword("40083", (int)(dtScaner.Ch4 < 32769 ? dtScaner.Ch4 * 10 : 0));
                    PLCNoload.writeword("40077", (int)(dtScaner.Ch5 < 32769 ? dtScaner.Ch5 * 100 : 0));
                    PLCNoload.writeword("40079", (int)(dtScaner.Ch6 < 32769 ? dtScaner.Ch6 * 100 : 0));
                    PLCNoload.writeword("40081", (int)(dtScaner.Ch7 < 32769 ? dtScaner.Ch7 * 100 : 0));
                    PLCNoload.writeword("40085", (int)(dtScaner.Ch8 < 32769 ? dtScaner.Ch8 * 100 : 0));
                    PLCNoload.writeword("40087", (int)(dtScaner.Ch14 < 32769 ? dtScaner.Ch14 * 10 : 0));



                    if (nll_voltage > (voltagetrip_AvgVolt))
                    {
                        NLLVoltageTrip(ref PLCNoload, ref pa);//goto VoltageTrip;
                    }
                    if (Convert.ToDouble(pa.C1) > Current_U || Convert.ToDouble(pa.C2) > Current_V || Convert.ToDouble(pa.C3) > Current_W)
                    {
                        NllCurrentTrip(ref PLCNoload, ref pa); //goto currentTrip;
                    }
                }
            }
        }
        private async void btnAquire_Click(object sender, EventArgs e)
        {
            try
            {
                string strcon = UtilityClass.GetConfig("ConnectionString");
                var con1 = new SqlConnection(strcon);
                if (btnAquire.Text == "Log")
                {
                    // LOG path — use existing class-level RM (already connected and measuring)
                    if (RM != null)
                    {
                        RM.senddata("STOP");
                        timer2.Stop();
                        RM.MSComm1.Close();
                        RM = null;
                    }
                    lblmsg3.Visible = false;
                    SaveWindingResistanceTestAsync();
                    workcompleted = true;
                    btnAquire.Text = "Aquire";
                    return;
                }

                // ACQUIRE path — text is "Aquire"
                if (UtilityClass.IsPlcConnected())
                {
                    string plcIp = UtilityClass.GetConfig("PlcIP");
                    var plc = new PLCEthernetReadWrite(plcIp, "502");
                    double top_oil = Convert.ToDouble(plc.ReadWord("40027")) / 100.0;
                    double bot_oil = Convert.ToDouble(plc.ReadWord("40026")) / 100.0;
                    plc.modcom.TCPClose();

                    if (top_oil == 0)
                        dgvWindingResistance.Rows[0].Cells[1].Value = bot_oil.ToString("##0.#0");
                    else
                        dgvWindingResistance.Rows[0].Cells[1].Value = ((top_oil + bot_oil) / 2).ToString("##0.#0");

                    double tempVal = double.TryParse(dgvWindingResistance.Rows[index].Cells[1].Value?.ToString(), out var tv) ? tv : 0;
                    if (tempVal <= 0)
                    {
                        MessageBox.Show("Please Take Winding Resistance Test Greater Than Zero Temperature.");
                        return;
                    }
                }

                var designData = transformer?.TemplateID > 0
                    ? DbScopeAsync(sp =>
                        (sp?.GetRequiredService<DesignTemplate>() ?? _designDataService)
                            .GetByIdAsync(transformer.TemplateID ?? 0))
                    : null;

                //if (transformer.HV_TestCurrent != 0)
                //{
                //    hvCUrrent = await DbScopeAsync(sp =>
                //       (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.HV_TestCurrent));
                //}
                //if (transformer.LV_TestCurrent != 0)
                //{
                //    lvCUrrent = await DbScopeAsync(sp =>
                //       (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.LV_TestCurrent));
                //}
                hvCUrrent = (string.IsNullOrEmpty(cmbHvCurrent.Text) ? "10mA-2K Ohm" : cmbHvCurrent.Text);
                lvCUrrent = (string.IsNullOrEmpty(cmbLvCurrent.Text) ? "10mA-2K Ohm" : cmbLvCurrent.Text);

                if (Phase_lV == "Three")
                {
                    int colIdx = dgvWindingResistance.CurrentCell?.ColumnIndex ?? -1;
                    windng = (colIdx == 5 || colIdx == 6 || colIdx == 7) ? "LV" : "HV";
                }
                else if (Phase_lV == "Single")
                {
                    windng = dgvWindingResistance.CurrentCell?.ColumnIndex == 5 ? "LV" : "HV";
                }

                string plcIp2 = UtilityClass.GetConfig("PlcIP");
                var plcresist = new PLCEthernetReadWrite(plcIp2, "502");

                Application.DoEvents();
                btnAquire.Text = "Log";
                Thread.Sleep(300);

                RM = new ResistanceMeter(con1);
                if (RM.Meter_Connected)
                {
                    if (dgvWindingResistance.ColumnCount > 0)
                    {
                        if (windng == "HV")
                            RM.senddata("SET_RANGE", hvCUrrent);
                        else
                            RM.senddata("SET_RANGE", lvCUrrent);

                        Thread.Sleep(1000);
                        timer2.Start();
                        lblmsg3.Visible = true;
                        lblmsg3.BringToFront();
                    }
                }
                else
                {
                    RM.senddata("STOP");
                    Thread.Sleep(1000);
                    timer2.Stop();
                    lblmsg3.Visible = false;
                    RM.MSComm1.Close();
                    RM = null;
                    workcompleted = true;
                    btnAquire.Text = "Aquire";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " Please Try Again.");
                // _logger.LogError(ex, "btnAquire_Click");
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (RM == null) return;

            string OLResVal = "";
            string StringResistance;
            double Resistance = 0;

            RM.senddata("READDATA");

            // Guard: meter returns "--" or other non-numeric strings while measurement is not yet stable.
            // Skip this tick silently — the timer will fire again on the next interval.
            string raw = RM.ResistanceCH1?.Trim() ?? "";
            if (string.IsNullOrEmpty(raw) || raw.Replace("-", "").Replace(".", "").Trim() == "")
                return;

            if (windng == "LV")
            {
                if (raw == "OL")
                {
                    if (string.IsNullOrEmpty(hvCUrrent))
                    {
                        OLResVal = hvCUrrent ?? "10mA-2K Ohm";
                        string rangePart = OLResVal.Split('-').Length > 1 ? OLResVal.Split('-')[1] : "2K Ohm";
                        if (rangePart.Contains("K Ohm"))
                            Resistance = VBVal.Val(rangePart) * 1000;
                        else if (rangePart.Contains("m Ohm"))
                            Resistance = VBVal.Val(rangePart) / 1000;
                        else
                            Resistance = VBVal.Val(rangePart);

                        if (transformer.LV_Unit != (int)UnitType.Ohms)
                            Resistance *= 1000;
                    }
                    else
                    {
                        Resistance = 2000;
                    }
                }
                else if (raw.Contains(" kΩ"))
                {
                    StringResistance = raw.Substring(0, raw.Length - 3);
                    if (!double.TryParse(StringResistance, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out Resistance)) return;
                    Resistance = transformer.LV_Unit == (int)UnitType.Ohms ? Resistance * 1000 : Resistance * 1000000;
                }
                else if (raw.Contains(" mΩ"))
                {
                    StringResistance = raw.Substring(0, raw.Length - 3);
                    if (!double.TryParse(StringResistance, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out Resistance)) return;
                    if (transformer.LV_Unit == (int)UnitType.Ohms)
                        Resistance /= 1000;
                }
                else
                {
                    if (raw.Length < 2) return;
                    StringResistance = raw.Substring(0, raw.Length - 2);
                    if (!double.TryParse(StringResistance, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out Resistance)) return;
                    if (transformer.LV_Unit != (int)UnitType.Ohms)
                        Resistance /= 1000;
                }
            }
            else // HV
            {
                if (raw == "OL")
                {
                    if (string.IsNullOrEmpty(lvCUrrent))
                    {
                        OLResVal = lvCUrrent ?? "10mA-2K Ohm";
                        string rangePart = OLResVal.Split('-').Length > 1 ? OLResVal.Split('-')[1] : "2K Ohm";
                        if (rangePart.Contains("K Ohm"))
                            Resistance = VBVal.Val(rangePart) * 1000;
                        else if (rangePart.Contains("m Ohm"))
                            Resistance = VBVal.Val(rangePart) / 1000;
                        else
                            Resistance = VBVal.Val(rangePart);
                    }
                    else
                    {
                        Resistance = 2000;
                    }

                    if (transformer.HV_Unit != (int)UnitType.Ohms)
                        Resistance *= 1000;
                }
                else if (raw.Contains(" kΩ"))
                {
                    StringResistance = raw.Substring(0, raw.Length - 3);
                    if (!double.TryParse(StringResistance, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out Resistance)) return;
                    Resistance = transformer.HV_Unit == (int)UnitType.Ohms ? Resistance * 1000 : Resistance * 1000000;
                }
                else if (raw.Contains(" mΩ"))
                {
                    StringResistance = raw.Substring(0, raw.Length - 3);
                    if (!double.TryParse(StringResistance, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out Resistance)) return;
                    if (transformer.HV_Unit == (int)UnitType.Ohms)
                        Resistance /= 1000;
                }
                else
                {
                    if (raw.Length < 2) return;
                    StringResistance = raw.Substring(0, raw.Length - 2);
                    if (!double.TryParse(StringResistance, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out Resistance)) return;
                    if (transformer.HV_Unit != (int)UnitType.Ohms)
                        Resistance /= 1000;
                }
            }

            dgvWindingResistance.Rows[index].Cells[dgvWindingResistance.CurrentCell.ColumnIndex].Value = Math.Round(Resistance, 3);
        }

        private void btnVoltageRatioAqu_Click(object sender, EventArgs e)
        {
            try
            {
                VectorDetected = "";
                string VectorGrp = Phase_hv == "Single"
                    ? _vectorSingle ?? ""
                    : _vectorGrp ?? "";

                bool AutoDetection = vect_group; // FrmBulkMain.ChkVector.Checked -> vect_group (set in btnOk_Click)

                var con1 = new SqlConnection(UtilityClass.GetConfig("ConnectionString"));
                Ra = new RatioMeter(con1);

                if (Ra.Meter_Connected_ratio)
                {
                    btnVoltageRatioAqu.Text = "Log";
                    lblmsg3.Visible = true;
                    lblmsg3.BringToFront();
                    Ra.senddata1("ACK", VectorGrp, AutoDetection);

                    if (Phase_hv == "Single" && !string.IsNullOrEmpty(Ra.UVoltage) && VBVal.Val(Ra.UVoltage) != 0)
                    {
                        VectorDetected = Ra.VectorGroup_msg;
                        dgvVoltageRatio.Rows[0].Cells[2].Value = Ra.UVoltage;
                        dgvVoltageRatio.Rows[0].Cells[3].Value = "";
                        dgvVoltageRatio.Rows[0].Cells[4].Value = "";
                        valuechk = false;
                        SaveVoltageRatioTestAsync();
                        Ra.MSComm1.Close();
                        Ra = null;
                        GlobalState.VoltagePageLoadCalled = true;
                    }
                    else if (!string.IsNullOrEmpty(Ra.WVoltage) && VBVal.Val(Ra.WVoltage) != 0)
                    {
                        VectorDetected = Ra.VectorGroup_msg;
                        dgvVoltageRatio.Rows[index].Cells[1].Value = Ra.UVoltage;
                        dgvVoltageRatio.Rows[index].Cells[2].Value = Ra.VVoltage;
                        dgvVoltageRatio.Rows[index].Cells[3].Value = Ra.WVoltage;
                        valuechk = false;
                        SaveVoltageRatioTestAsync();
                        Ra.MSComm1.Close();
                        Ra = null;
                        GlobalState.VoltagePageLoadCalled = true;
                    }
                    else
                    {
                        // CurrentForm -- not found in current project, comment for manual fix
                        // CurrentForm.Name = "";
                        // FrmBulkMain.MyBtnVolRatio.Image -- not found, comment for manual fix
                        // MyBtnVolRatio.Image = Properties.Resources.RedPng;
                        Ra.MSComm1.Close();
                        Ra = null;
                        GlobalState.voltagecompleted = true;
                    }
                }
                else
                {
                    Ra.MSComm1.Close();
                    Ra.MSComm1 = null;
                    GlobalState.voltagecompleted = true;
                    //this.Close();
                }

                lblmsg3.Visible = false;
                btnVoltageRatioAqu.Text = "Aquire";
            }
            catch (Exception ex)
            {
                lblmsg3.Visible = false;
                MessageBox.Show(ex.Message + " Please Try Again.");
                _logger.LogError("btnVoltageRatioAqu_Click", ex);
            }
        }
        private void SaveLLTestResultAsync(string testType, string result)
        {
            try
            {
                _logger.LogInfo($"LL: SaveLLTestResultAsync — MainID={GlobalState.BulkMainID} srno={GlobalState.SerialNo1} TapNo={GlobalState._TapNo2} TestType={testType} Result={result}");
                using var scope = _scopeFactory.CreateScope();
                var testService = scope.ServiceProvider.GetRequiredService<TransformerTestService>();
                string lotNo = InvokeRequired ? (string)Invoke(new Func<string>(() => cmbLotNo.Text)) : cmbLotNo.Text;

                var llResult = new LLTestResult
                {
                    MainID = GlobalState.BulkMainID,
                    Srno = GlobalState.SerialNo1,
                    Lot = lotNo,
                    TestType = testType,
                    TapNo = GlobalState._TapNo2.ToString(),
                    Result = result,
                    Remark = string.Empty,
                    Conclusion = result == "Pass" ? "Satisfactory" : "Not Satisfactory"
                };

                testService.SaveLLTestResultAsync(llResult).GetAwaiter().GetResult();
                _logger.LogInfo($"LL: SaveLLTestResultAsync complete — Id={llResult.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError("SaveLLTestResultAsync failed", ex);
            }
        }
        private void SaveNLLTestResultAsync(string testType, string result)
        {
            try
            {
                _logger.LogInfo($"NLL: SaveNLLTestResultAsync — MainID={GlobalState.BulkMainID} srno={GlobalState.SerialNo1} TapNo={GlobalState._TapNo2} TestType={testType} Result={result}");
                using var scope = _scopeFactory.CreateScope();
                var testService = scope.ServiceProvider.GetRequiredService<TransformerTestService>();
                string lotNo = InvokeRequired ? (string)Invoke(new Func<string>(() => cmbLotNo.Text)) : cmbLotNo.Text;

                var nllResult = new NLLTestResult
                {
                    MainID = GlobalState.BulkMainID,
                    Srno = GlobalState.SerialNo1,
                    Lot = lotNo,
                    TestType = testType,
                    TapNo = GlobalState._TapNo2.ToString(),
                    Result = result,
                    Remark = string.Empty,
                    Conclusion = result == "Pass" ? "Satisfactory" : "Not Satisfactory"
                };

                testService.SaveNLLTestResultAsync(nllResult).GetAwaiter().GetResult();
                _logger.LogInfo($"NLL: SaveNLLTestResultAsync complete — Id={nllResult.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError("SaveNLLTestResultAsync failed", ex);
            }
        }


        private void dgvLoadLoss_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int row = e.RowIndex;

                // Col 5=W1, Col 6=W2, Col 7=W3 → recalculate W Amb (Col 8)
                if (e.ColumnIndex == 5 || e.ColumnIndex == 6 || e.ColumnIndex == 7)
                {
                    if (Phase_hv == "Single")
                    {
                        double c5 = double.TryParse(dgvLoadLoss.Rows[row].Cells[5].Value?.ToString(), out var v5) ? v5 : 0;
                        dgvLoadLoss.Rows[row].Cells[8].Value = c5 * 1000;
                    }
                }

                // Col 8 = W Amb (Load Loss) → recalculate LL75 (Col 9) and Total Loss (Col 10)
                if (e.ColumnIndex == 8)
                {
                    double metalVal = valmaterial.HasValue ? (double)valmaterial.Value : 234.5;
                    double temp = double.TryParse(dgvLoadLoss.Rows[row].Cells[0].Value?.ToString(), out var t) ? t : 0;
                    double ll = double.TryParse(dgvLoadLoss.Rows[row].Cells[8].Value?.ToString(), out var l) ? l : 0;
                    double ll75 = (metalVal + _RefTemprature) / (metalVal + temp) * ll;
                    dgvLoadLoss.Rows[row].Cells[9].Value = ll75.ToString("##0.##0");

                    dgvLoadLoss.Rows[row].Cells[10].Value = (_losses + ll75).ToString("##0.##0");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("dgvLoadLoss_CellEndEdit", ex);
            }
        }

        private void DgvVoltageRatio_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (!formloaded) return;

                // Snapshot current row into CurrentData (col 0 forced to _TapNo1, col 6/ratio skipped)
                var c = new List<object?>();
                foreach (DataGridViewCell cc in dgvVoltageRatio.Rows[dgvindex1].Cells)
                {
                    if (cc.ColumnIndex == 0)
                        c.Add(GlobalState._TapNo1.ToString());
                    else if (cc.ColumnIndex != 6)
                        c.Add(cc.Value);
                }
                CurrentData = c;

                if (!PanelOn) return;

                // Acceptance check on measured voltage columns: UV(1), VW(2), WU(3)
                // VB: If ValTolMax >= DgCl.Value And ValTolMin <= DgCl.Value Then Green Else Red
                // (ValTolMin/ValTolMax come from LoadRatedVoltageForTapAsync — the connection-aware
                // band around VarTolerance — NOT a % deviation off PrimaryVoltage/SecondaryVoltage.)
                if (e.ColumnIndex is 1 or 2 or 3)
                {
                    var dgCl = ((DataGridView)sender).Rows[e.RowIndex].Cells[e.ColumnIndex];
                    string val = dgCl.Value?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(val) && double.TryParse(val, out double measured))
                    {
                        dgCl.Style.BackColor = (measured >= _valTolMin && measured <= _valTolMax)
                            ? Color.LightGreen
                            : Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.DgvVoltageRatio_CellValueChanged", ex);
            }
        }

        private static decimal SafeDecimal(double d) =>
            double.IsFinite(d) ? (decimal)d : 0m;

        private static bool ValidReading(double v) => v <= int.MaxValue;
        private static bool ValidReading(string v) =>
            double.TryParse(v, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double d)
            && d <= int.MaxValue;

        private void ApplyHvWindingColors(int rowIndex)
        {
            if (dgvWindingResistance.Rows.Count <= rowIndex) return;

            var row = dgvWindingResistance.Rows[rowIndex];

            double CellVal(int col)
            {
                var v = row.Cells[col].Value?.ToString();
                return double.TryParse(v, out double d) ? d : 0.0;
            }

            bool hasV2 = row.Cells[2].Value != null && double.TryParse(row.Cells[2].Value.ToString(), out _);
            bool hasV3 = row.Cells[3].Value != null && double.TryParse(row.Cells[3].Value.ToString(), out _);
            bool hasV4 = row.Cells[4].Value != null && double.TryParse(row.Cells[4].Value.ToString(), out _);

            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.ColumnIndex is not (2 or 3 or 4)) continue;

                if (!double.TryParse(cell.Value?.ToString(), out double val))
                {
                    cell.Style.BackColor = Color.White;
                    continue;
                }

                // Only color when all three values are present so avg is meaningful
                if (!hasV2 || !hasV3 || !hasV4)
                {
                    cell.Style.BackColor = Color.White;
                    continue;
                }

                double windTol = double.TryParse(transformer?.AcceptanceTolerence, out double wt) ? wt : 2.0;
                double hvAvg = Math.Round((CellVal(2) + CellVal(3) + CellVal(4)) / 3, 4);
                double min = hvAvg - (hvAvg * windTol / 100);
                double max = hvAvg + (hvAvg * windTol / 100);
                cell.Style.BackColor = (val > min && val < max) ? Color.GreenYellow : Color.Red;
            }
        }

        private void DgvWindingResistance_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (!formloaded) return;

                // Snapshot current row into CurrentData (col 0 forced to _TapNo1, col 7/result skipped)
                var c = new List<object?>();
                foreach (DataGridViewCell cc in dgvWindingResistance.Rows[dgvindex1].Cells)
                {
                    if (cc.ColumnIndex == 0)
                        c.Add(GlobalState._TapNo1.ToString());
                    else if (cc.ColumnIndex != 7)
                        c.Add(cc.Value);
                }
                CurrentData = c;

                double windTol = double.TryParse(transformer?.AcceptanceTolerence, out double wt) ? wt : 2.0;

                double CellVal(int row, int col)
                {
                    var v = dgvWindingResistance.Rows[row].Cells[col].Value?.ToString();
                    return double.TryParse(v, out double d) ? d : 0.0;
                }

                switch (e.ColumnIndex)
                {
                    case 2:
                    case 3:
                    case 4:
                        {
                            ApplyHvWindingColors(e.RowIndex);
                            break;
                        }
                    case 5:
                    case 6:
                    case 7:
                        {
                            double lvAvg = Math.Round((CellVal(0, 5) + CellVal(0, 6) + CellVal(0, 7)) / 3, 4);
                            double min = lvAvg - (lvAvg * windTol / 100);
                            double max = lvAvg + (lvAvg * windTol / 100);
                            foreach (DataGridViewCell dgCl in dgvWindingResistance.Rows[e.RowIndex].Cells)
                            {
                                if (dgCl.ColumnIndex is 5 or 6 or 7 &&
                                    dgCl.Value != null &&
                                    double.TryParse(dgCl.Value.ToString(), out double val))
                                {
                                    dgCl.Style.BackColor = (val > min && val < max) ? Color.GreenYellow : Color.Red;
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.DgvWindingResistance_CellValueChanged", ex);
            }
        }

        private void dgvLoadLoss_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (!formloaded) return;

                int row = e.RowIndex;
                if (dgvLoadLoss.Rows[row].Cells[e.ColumnIndex].Value == null) return;

                // Col 5=W1, Col 6=W2, Col 7=W3 → recalculate W Amb (Col 8)
                if (e.ColumnIndex == 5 || e.ColumnIndex == 6 || e.ColumnIndex == 7)
                {
                    double c5 = double.TryParse(dgvLoadLoss.Rows[row].Cells[5].Value?.ToString(), out var v5) ? v5 : 0;
                    double c6 = double.TryParse(dgvLoadLoss.Rows[row].Cells[6].Value?.ToString(), out var v6) ? v6 : 0;
                    double c7 = double.TryParse(dgvLoadLoss.Rows[row].Cells[7].Value?.ToString(), out var v7) ? v7 : 0;
                    if (Phase_hv == "Single")
                        dgvLoadLoss.Rows[row].Cells[8].Value = c5 * 100;
                    else
                        dgvLoadLoss.Rows[row].Cells[8].Value = (c5 + c6 + c7) * 100;
                }

                // Col 8 = W Amb (Load Loss) → recalculate LL75 (Col 9) and Total Loss (Col 10)
                if (e.ColumnIndex == 8)
                {
                    double metalVal = valmaterial.HasValue ? (double)valmaterial.Value : 234.5;
                    double temp = double.TryParse(dgvLoadLoss.Rows[row].Cells[0].Value?.ToString(), out var t) ? t : 0;
                    double ll = double.TryParse(dgvLoadLoss.Rows[row].Cells[8].Value?.ToString(), out var l) ? l : 0;
                    double ll75 = (metalVal + _RefTemprature) / (metalVal + temp) * ll;
                    dgvLoadLoss.Rows[row].Cells[9].Value = ll75.ToString("##0.##0");

                    dgvLoadLoss.Rows[row].Cells[10].Value = (_losses + ll75).ToString("##0.##0");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("dgvLoadLoss_CellValueChanged", ex);
            }
        }
        private void dgvNoloadLoss_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (!formloaded) return;
                int row = e.RowIndex;

                if (e.ColumnIndex == 3 || e.ColumnIndex == 4 || e.ColumnIndex == 5)
                {
                    double c3 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[3].Value?.ToString(), out var v3) ? v3 : 0;
                    double c4 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[4].Value?.ToString(), out var v4) ? v4 : 0;
                    double c5 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[5].Value?.ToString(), out var v5) ? v5 : 0;

                    dgvNoloadLoss.Rows[row].Cells[6].Value = Phase_hv == "Single"
                        ? c3
                        : (c3 + c4 + c5) / 3;
                }

                if (e.ColumnIndex == 9 || e.ColumnIndex == 10 || e.ColumnIndex == 11)
                {
                    double c9 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[9].Value?.ToString(), out var v9) ? v9 : 0;
                    double c10 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[10].Value?.ToString(), out var v10) ? v10 : 0;
                    double c11 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[11].Value?.ToString(), out var v11) ? v11 : 0;
                    double ctr = PtrCtr(txtctr.Text);

                    dgvNoloadLoss.Rows[row].Cells[12].Value = Phase_hv == "Single"
                        ? c9 * ctr
                        : ((c9 + c10 + c11) / 3) * ctr;
                }

                if (e.ColumnIndex == 13 || e.ColumnIndex == 14 || e.ColumnIndex == 15)
                {
                    double c13 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[13].Value?.ToString(), out var v13) ? v13 : 0;
                    double c14 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[14].Value?.ToString(), out var v14) ? v14 : 0;
                    double c15 = double.TryParse(dgvNoloadLoss.Rows[row].Cells[15].Value?.ToString(), out var v15) ? v15 : 0;
                    double ptr = PtrCtr(txtptr.Text);
                    double ctr = PtrCtr(txtctr.Text);

                    dgvNoloadLoss.Rows[row].Cells[16].Value = Phase_hv == "Single"
                        ? c13 * ptr * ctr
                        : (c13 + c14 + c15) * ptr * ctr;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("dgvNoloadLoss_CellEndEdit", ex);
            }
        }

        private double PtrCtr(string ratioText)
        {
            if (string.IsNullOrWhiteSpace(ratioText)) return 1;
            var parts = ratioText.Trim().Split('/');
            if (parts.Length == 2 &&
                double.TryParse(parts[0], out double num) &&
                double.TryParse(parts[1], out double den) && den != 0)
                return num / den;
            return double.TryParse(ratioText, out double val) ? val : 1;
        }

        // Load Loss test frequency: prefer the persisted/displayed value (txtLoadLossFreq,
        // restored from the saved LoadLossTest.Freq, or kept current by TimerPLC_Tick while
        // actively scanning) over the live scanner class field (this.frq). Recomputing an
        // already-saved test with a live frq that has since drifted (or belongs to a different
        // test entirely) silently pulls DTR1_11/DTR1_14/DTR1_19/ll75/varZ75 off the sheet's
        // values, even though every other input matches - confirmed against real sheets where
        // the app's live frq diverged from the persisted Test Frequency (e.g. 49.95 vs 49.94).
        private double GetLoadLossFrequency() =>
            double.TryParse(txtLoadLossFreq.Text, out var persistedFrq) && persistedFrq != 0
                ? Math.Round(persistedFrq, 2, MidpointRounding.AwayFromZero)
                : Math.Round(this.frq, 2, MidpointRounding.AwayFromZero);

        // ── LV side: enable/disable test panels based on checkbox state ──────────
        private void ApplyLVCheckboxPanelState()
        {
            panel1.Enabled = ChkWinding.Checked;
            panel2.Enabled = ChkVoltage.Checked;
            panel4.Enabled = ChkInsulation.Checked;
        }

        // ── HV side: enable/disable test panels based on checkbox state ──────────
        private void ApplyHVCheckboxPanelState()
        {
            panel5.Enabled = chkNoLoadLoss.Checked;
            panel6.Enabled = chkll.Checked;
            panel7.Enabled = chkiov.Checked;
            panel8.Enabled = ChkHV.Checked || chkLV.Checked;
        }

        // ── LV checkbox changed handlers ─────────────────────────────────────────
        private void ChkWinding_PanelChanged(object sender, EventArgs e) => ApplyLVCheckboxPanelState();
        private void ChkVoltage_PanelChanged(object sender, EventArgs e) => ApplyLVCheckboxPanelState();
        private void ChkInsulation_PanelChanged(object sender, EventArgs e) => ApplyLVCheckboxPanelState();

        // ── HV checkbox changed handlers ─────────────────────────────────────────
        private void chkNoLoadLoss_PanelChanged(object sender, EventArgs e) => ApplyHVCheckboxPanelState();
        private void chkll_PanelChanged(object sender, EventArgs e) => ApplyHVCheckboxPanelState();
        private void chkiov_PanelChanged(object sender, EventArgs e) => ApplyHVCheckboxPanelState();
        private void ChkHV_PanelChanged(object sender, EventArgs e) => ApplyHVCheckboxPanelState();

        // ── HV test sequence respecting checkbox selections ───────────────────────

        // True when emer or footswitch (dead_switch) or any hardware trip is active.
        // The individual timer loops already stop themselves on these flags;
        // this helper prevents the NEXT test from starting after an abort.
        private bool HVSequenceShouldStop() =>
            emer || dead_switch || _system_curr || _system_volt || _over_load ||
            GlobalState._HVTrip || GlobalState._LVTrip ||
            GlobalState._nlltrip || GlobalState._lltrip ||
            GlobalState._indvoltrip_vol || GlobalState._indvoltrip_cur ||
            _mcbcurrent || _mastercurrent;

        // Clears the trip flags that a previous run latched in software, so the user can
        // re-select tests from the Test Selection screen and run again. Without this, a
        // trip from an earlier run leaves HVSequenceShouldStop() permanently true and every
        // later run silently skips all its stages.
        //
        // Only software-latched flags are cleared here. The live hardware interlocks
        // (emer, dead_switch, _system_curr, _system_volt, _over_load, _mastercurrent) are
        // deliberately NOT touched — backgroundWorker1 re-reads those from the PLC every
        // poll, so clearing them would only create a window where a test could start while
        // a real fault is still physically present.
        //
        // _HVTrip/_LVTrip/_mcbcurrent are latched by TimerHV/TimerLV in software but are
        // also mirrored from PLC word 40130 by backgroundWorker1 — so if the hardware trip
        // is genuinely still active, the worker re-asserts them within one poll and the
        // sequence still refuses to start. Clearing them here only releases a stale latch.
        private void ResetTripFlagsForNewRun()
        {
            GlobalState._HVTrip = false;
            GlobalState._LVTrip = false;
            GlobalState._nlltrip = false;
            GlobalState._lltrip = false;
            GlobalState._indvoltrip_vol = false;
            GlobalState._indvoltrip_cur = false;
            GlobalState.vbtrip = false;
            _mcbcurrent = false;
        }

        private async Task StartHVTestsWithCheckboxFilter()
        {
            try
            {
                _hvTestError = string.Empty;
                lblHvTestFailed.Visible = false;

                // Release any stale trip latched by a previous run — the user has re-selected
                // tests and asked to start, so a prior trip must not block this run.
                ResetTripFlagsForNewRun();
                // No Load Loss — runs first; abort remaining tests on any trip/emergency
                if (chkNoLoadLoss.Checked && !HVSequenceShouldStop())
                {
                    try
                    {
                        await Load_NLLData();
                        _nllCts = new CancellationTokenSource();
                        await Task.Run(() => TimerPLC_TickNLL(_nllCts.Token), _nllCts.Token);
                    }
                    catch (Exception ex)
                    {
                        _hvTestError = "No Load Loss Test stopped due to an error";
                        _logger.LogError("NLL test exception", ex);
                        return;
                    }
                }

                // Load Loss — skipped if NLL was aborted by emer, footswitch, or exception
                if (chkll.Checked && !HVSequenceShouldStop())
                {
                    try
                    {
                        await Load_LLData();
                        _llCts = new CancellationTokenSource();
                        await Task.Run(() => TimerPLC_Tick(_llCts.Token), _llCts.Token);
                    }
                    catch (Exception ex)
                    {
                        _hvTestError = "Load Loss Test stopped due to an error";
                        _logger.LogError("LL test exception", ex);
                        return;
                    }
                }

                // IOV — skipped if LL was aborted
                if (chkiov.Checked && !HVSequenceShouldStop())
                {
                    try
                    {
                        await Load_IOVTData();
                        _iovt = new CancellationTokenSource();
                        await Task.Run(async () => await TimerPLC_IOVT_Tick(_iovt.Token), _iovt.Token);
                    }
                    catch (Exception ex)
                    {
                        _hvTestError = "Induced Over Voltage Test stopped due to an error";
                        _logger.LogError("IOVT test exception", ex);
                        return;
                    }
                }

                // HV Test — skipped if IOV was aborted
                if (ChkHV.Checked && !HVSequenceShouldStop())
                {
                    try
                    {
                        await LoadHVAsync();
                        _hv = new CancellationTokenSource();
                        await Task.Run(() => TimerHV(_hv.Token), _hv.Token);
                    }
                    catch (Exception ex)
                    {
                        _hvTestError = "High Voltage Test stopped due to an error";
                        _logger.LogError("HV test exception", ex);
                        return;
                    }
                }

                // LV Test — runs after HV (or standalone if only chkLV is checked)
                if (chkLV.Checked && !HVSequenceShouldStop())
                {
                    try
                    {
                        // TimerHV's background task can return (HVCompleted=true) while
                        // TimerIOVTWatch_Tick's "a9" cleanup is still mid-cycle on the UI
                        // thread — it takes kHV 0..6 ticks (~3s) before it finally stops
                        // _timerIOVTWatch. If LoadLVAsync restarts that same shared timer
                        // before the cleanup's own _timerIOVTWatch.Stop() fires, LV's stop
                        // gets silently killed: voltage still ramps (driven independently by
                        // TimerLV's background loop) but the on-screen stopwatch never starts.
                        // Wait for the flag to clear so HV's cleanup is fully done first.
                        while (GlobalState.HVCompleted)
                            await Task.Delay(100);

                        await LoadLVAsync();
                        _hvLv = new CancellationTokenSource();
                        await Task.Run(() => TimerLV(_hvLv.Token), _hvLv.Token);
                    }
                    catch (Exception ex)
                    {
                        _hvTestError = "Low Voltage Test stopped due to an error";
                        _logger.LogError("LV test exception", ex);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                _hvTestError = "HV test sequence stopped due to an unexpected error";
                _logger.LogError("StartHVTestsWithCheckboxFilter failed", ex);
            }
            finally
            {
                // Always return to Test Selection screen — normal completion, emer/footswitch abort, or exception.
                void ReturnToTestSelection()
                {
                    pnlHvTestParameters.Visible = false;
                    btnHvStart.Visible = false;
                    pnlHV.Visible = false;
                    GrpSelectHV.Visible = true;
                    GrpSelectHV.BringToFront();
                    PnlSelectTest1.Visible = true;

                    if (!string.IsNullOrEmpty(_hvTestError))
                    {
                        lblHvTestFailed.Text = _hvTestError;
                        lblHvTestFailed.Visible = true;
                        lblHvTestFailed.BringToFront();
                    }
                    else
                    {
                        lblHvTestFailed.Visible = false;
                    }
                }

                if (InvokeRequired)
                    BeginInvoke(ReturnToTestSelection);
                else
                    ReturnToTestSelection();
            }
        }

        // ── Wire all checkbox panel events (call once from InitializeEvents) ──────
        private void BtnOtherDetails_Click(object sender, EventArgs e)
        {
            try
            {
                // Use a non-disposed scope — ownership transfers to the FormClosed handler below
                var scope = _scopeFactory.CreateScope();
                var sp = scope.ServiceProvider;

                var frm = new FrmOtherDetailsNew(
                    sp.GetRequiredService<UserManagementService>(),
                    sp.GetRequiredService<ITOrderTATRepository>(),
                    sp.GetRequiredService<TrippingSettingsService>(),
                    sp.GetRequiredService<TransformerService>(),
                    sp.GetRequiredService<IOrderSampleDetailTATRepository>(),
                    sp.GetRequiredService<IOrderTestDetailTATRepository>(),
                    sp.GetRequiredService<IAllTestUploadImageTATRepository>(),
                    sp.GetRequiredService<ReportDataService>(),
                _logger,
                    _scopeFactory)
                {
                    BulkMainID = GlobalState.BulkMainID,
                    LotNo = _currentLotId.ToString()
                };

                // Dispose the DI scope when the popup closes
                frm.FormClosed += (s, e2) => scope.Dispose();

                // Hide from taskbar so only the main application appears when hovering the taskbar icon
                frm.ShowInTaskbar = false;

                // Show as modeless with owner: popup stays on top of this form
                // but the main application can be minimized (unlike ShowDialog)
                frm.Show(this);
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm: BtnOtherDetails_Click failed", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeCheckboxPanelEvents()
        {
            // LV side
            ChkWinding.CheckedChanged += ChkWinding_PanelChanged;
            ChkVoltage.CheckedChanged += ChkVoltage_PanelChanged;
            ChkInsulation.CheckedChanged += ChkInsulation_PanelChanged;
            // Keep ChkAll1 in sync when individual LV checkboxes change
            ChkVoltage.CheckedChanged += ChkWinding_CheckedChanged;
            ChkInsulation.CheckedChanged += ChkWinding_CheckedChanged;

            // HV side
            chkNoLoadLoss.CheckedChanged += chkNoLoadLoss_PanelChanged;
            chkll.CheckedChanged += chkll_PanelChanged;
            chkiov.CheckedChanged += chkiov_PanelChanged;
            ChkHV.CheckedChanged += ChkHV_PanelChanged;
            chkLV.CheckedChanged += ChkHV_PanelChanged;

            // Apply initial state
            ApplyLVCheckboxPanelState();
            ApplyHVCheckboxPanelState();
        }
        // IR countdown: our own clock, started right after START, re-synced to the meter's time.
        private readonly System.Diagnostics.Stopwatch _irClock = new System.Diagnostics.Stopwatch();
        private long _irOffsetMs;          // correction applied when the meter's time differs from ours
        private int _irLastMeterSec = -1;  // last meter time we synced to

        private async void Timer3_Tick(object sender, EventArgs e)
        {
            try
            {
                // End the test when either our clock (from START) or the meter's reported time reaches 59 s.
                if (IT.ElapsedSeconds >= 59 || (_irClock.IsRunning && _irClock.ElapsedMilliseconds + _irOffsetMs >= 59000))
                {
                    timer3.Stop();
                    _irClock.Stop();
                    lblmsg3.Visible = false;
                    _stopWatchIR.Text = "00:00:000";
                    _stopWatchIR.Visible = false;
                    Thread.Sleep(500);
                    IT.senddata("STOP");
                    Thread.Sleep(500);
                    IT.senddata("READOFF");

                    // IT.InsVolt is already converted to MΩ inside InsulationTester.ReadAndParse()
                    // (T#: ×1,000,000  G#: ×1,000  M#: as-is  K#: ÷1,000). Always display/save in MΩ.
                    Volt1 = IT.InsVolt;
                    _iunit = "MegaOhms";
                    label33.Text = "Insulation Resistance (MΩ)";
                    IT.Close();

                    if (dgvInsulationResistance.Rows.Count > dgvindex1 && dgvInsulationResistance.CurrentCell != null)
                        dgvInsulationResistance.Rows[dgvindex1].Cells[dgvInsulationResistance.CurrentCell.ColumnIndex].Value = Volt1;

                    insulationcomplted = true;
                    btnAquireIR.Text = "Aquire";
                    await SaveInsulationTestAsync();     // shows "Data Saving…/Saved" on the same label, then hides it
                    // Show "Discharging ..." AFTER the save so the save messages don't overwrite it;
                    // TimerDischarge_Tick hides it after ~10 s.
                    ShowDischarging();
                    //lblTime.Visible = true;
                    //lblTime.BringToFront();
                    //lblTime.Text = "Discharging ...";
                    tcount = 0;
                    timerDischarge.Start();
                    //backgroundWorker1.CancelAsync();
                }
                else
                {
                    IT.ReadAndParse();
                    // IT.InsVolt is already converted to MΩ inside ReadAndParse(); always show MΩ.
                    Volt1 = IT.InsVolt;
                    _iunit = "MegaOhms";
                    label33.Text = "Insulation Resistance (MΩ)";

                    if (dgvInsulationResistance.Rows.Count > dgvindex1 && dgvInsulationResistance.CurrentCell != null)
                        dgvInsulationResistance.Rows[dgvindex1].Cells[dgvInsulationResistance.CurrentCell.ColumnIndex].Value = Volt1;

                    //Volt1 = IT.InsVolt;
                    //if (dgvInsulationResistance.Rows.Count > dgvindex1 && dgvInsulationResistance.CurrentCell != null)
                    //    dgvInsulationResistance.Rows[dgvindex1].Cells[dgvInsulationResistance.CurrentCell.ColumnIndex].Value = Volt1;

                    // Countdown runs from our clock (started at START). The meter time we read can lag
                    // (buffered serial lines), so only ever move our clock FORWARD to the meter, never back.
                    if (IT.ElapsedSeconds > 0 && IT.ElapsedSeconds != _irLastMeterSec)
                    {
                        _irLastMeterSec = IT.ElapsedSeconds;
                        long meterMs = IT.ElapsedSeconds * 1000L;
                        if (meterMs - (_irClock.ElapsedMilliseconds + _irOffsetMs) > 1000)
                            _irOffsetMs = meterMs - _irClock.ElapsedMilliseconds;
                        _logger.LogInfo($"IR: meter t={IT.ElapsedSeconds}s, software t={(_irClock.ElapsedMilliseconds + _irOffsetMs) / 1000.0:0.0}s");
                    }
                    long elapsedMs = _irClock.ElapsedMilliseconds + _irOffsetMs;
                    int remaining = (int)Math.Max(0, 59 - elapsedMs / 1000);
                    _stopWatchIR.Text = $"00:{remaining:D2}:000";
                }

            }
            catch { }
        }

        private async void btnAquireIR_Click(object sender, EventArgs e)
        {
            if (btnAquireIR.Text == "Aquire")
            {
                dgvInsulationResistance.Rows[0].Cells[0].Value = cmbTime.Text.ToString();
                MeterTime = 0;
                MT_metrelstring = string.Empty;
                if (IT != null) IT.ElapsedSeconds = 0;
                int instid = 0;
                btnAquireIR.Text = "Log";
                lblTime.Visible = false;
                tcount = 1;
                // loopcount = 0;
                dgvindex1 = dgvInsulationResistance.CurrentCell?.RowIndex ?? 0;

                try
                {
                    var plcinsulation = new PLCEthernetReadWrite(UtilityClass.GetConfig("PlcIP"));

                    if (UtilityClass.IsPlcConnected())
                    {
                        var plc = new PLCEthernetReadWrite(UtilityClass.GetConfig("PlcIP"));
                        double top_oil = Convert.ToDouble(plc.ReadWord("40027")) / 100;
                        double bot_oil = Convert.ToDouble(plc.ReadWord("40026")) / 100;
                        plc.modcom.TCPClose();

                        string tempVal = top_oil == 0
                            ? ((double)bot_oil).ToString("##0.#0")
                            : (((double)(top_oil + bot_oil)) / 2).ToString("##0.#0");

                        if (dgvInsulationResistance.Rows.Count > dgvindex1)
                            dgvInsulationResistance.Rows[dgvindex1].Cells[4].Value = tempVal;
                    }
                    var instrumentSettings = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();
                    var dtSettings = instrumentSettings?.FirstOrDefault(x => x.IsEnabled && x.InstrumentType == "Insulation Resistance");

                    if (dtSettings != null)
                    {
                        instid = dtSettings.Id;
                        if (instid == 3)
                        {
                            IT = new InsulationTester(connection);
                        }
                    }

                    Thread.Sleep(1000);
                    if (IT != null)
                    {
                        if (instid == 3) // METREL
                        {
                            int colIndex = dgvInsulationResistance.CurrentCell?.ColumnIndex ?? -1;
                            if (colIndex == 1) // HV/E column
                            {
                                string cmb1 = cmb_prim_e.Text;
                                string voltCode = cmb1 == "250" ? "1" : cmb1 == "500" ? "2" : cmb1 == "1000" ? "3" : cmb1 == "2500" ? "4" : "5";
                                IT.senddata("START", voltCode);
                            }
                            else if (colIndex == 2) // LV/E column
                            {
                                string cmb2 = cmb_prim_e.Text;
                                string voltCode = cmb2 == "250" ? "1" : cmb2 == "500" ? "2" : cmb2 == "1000" ? "3" : cmb2 == "2500" ? "4" : "5";
                                IT.senddata("START", voltCode);
                            }
                            else if (colIndex == 3) // HV/LV column
                            {
                                string cmb3 = cmb_prim_sec.Text;
                                string voltCode = cmb3 == "250" ? "1" : cmb3 == "500" ? "2" : cmb3 == "1000" ? "3" : cmb3 == "2500" ? "4" : "5";
                                IT.senddata("START", voltCode);
                            }

                        }
                        // Meter's timer starts at START — start our countdown clock at the same moment.
                        _irOffsetMs = 0;
                        _irLastMeterSec = -1;
                        _irClock.Restart();

                        Thread.Sleep(2000);  // meter needs ~2s after START to configure test before accepting PRINT_RESULTS
                        IT.senddata("READDATA");  // internally: 2s before write + 3s after write (matches VB timing)
                        timer3.Start();
                        lblmsg3.Visible = true;
                        lblmsg3.BringToFront();

                        // Add stopwatch to LV panel centred (first time only)
                        if (_stopWatchIR.Parent == null)
                        {
                            _stopWatchIR.Size = new Size(160, 50);
                            _stopWatchIR.Location = new Point(
                                (pnlLvTests.Width - 160) / 2,
                                (pnlLvTests.Height - 50) / 2);
                            _stopWatchIR.Text = "00:59:000";
                            _stopWatchIR.Visible = false;
                            pnlLvTests.Controls.Add(_stopWatchIR);
                        }
                        _stopWatchIR.Text = $"00:{Math.Max(0, 59 - (int)(_irClock.ElapsedMilliseconds / 1000)):D2}:000";  // show real remaining time (clock started at START), not 59
                        _stopWatchIR.Visible = true;
                        _stopWatchIR.BringToFront();
                        // Display is driven by IT.ElapsedSeconds in Timer3_Tick — no internal timer

                        if (!backgroundWorker1.IsBusy)
                            backgroundWorker1.RunWorkerAsync();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("btnAquireIR_Click", ex);
                }
            }
            else
            {
                if (IT != null)
                {
                    insulationcomplted = true;
                    //lblmsgSaving.Visible = true;
                    //lblmsgSaving.BringToFront();
                    //lblmsgSaving.Text = "Data Saving....";
                    Thread.Sleep(2000);
                    SaveInsulationTestAsync();
                    lblTime.Visible = true;
                    lblTime.Text = "Discharging ...";
                    timer1.Start();
                    backgroundWorker1.CancelAsync();
                }
                lblmsg3.Visible = false;
                btnAquireIR.Text = "Aquire";
            }
        }

        private async void TimerIOVTWatch_Tick(object sender, EventArgs e)
        {
            await HandleIOVTStopWatchLogic();
        }
        private async Task HandleIOVTStopWatchLogic()
        {
            try
            {
                switch (CurrentTest1)
                {
                    case "a8":
                        if (test_started1)
                        {
                            test_started1 = false;
                            //Ptimer.BringToFront();
                            //Ptimer.Visible = true;
                            //IOVTTestSetTime = Convert.ToDouble(transformer?.Time ?? 0);
                            _stopWatch1.SetTime = (int)IOVTTestSetTime;
                            _stopWatch1.CurrentTest = CurrentTest1;
                            _stopWatch1.OnTick = (testKey, remaining) =>
                            {
                                if (testKey == "a8")
                                    IOVTTestTime = IOVTTestSetTime - remaining;
                            };
                            _stopWatch1.Visible = true;
                            _stopWatch1.BringToFront();
                            _stopWatch1.Running = true;
                        }

                        if (_stopWatch1.IsCompleted)
                        {
                            //Ptimer.Visible = false;

                            _stopWatch1.Running = false;
                            _stopWatch1.Visible = false;
                            test_complte1 = true;
                            _stopWatch1.IsCompleted = false;
                        }

                        HideHvStatus();

                        if (splitContainer?.Panel2 != null)
                            splitContainer.Panel2.AutoScrollPosition = new System.Drawing.Point(0, 500);

                        // VB: If IOVComplted Then
                        if (GlobalState.IOVComplted)
                        {
                            test_started1 = false;
                            test_complte1 = false;

                            if (k == 1)
                            {
                                if (InvokeRequired) BeginInvoke(() => txtInducedVoltage.Text = varstring);
                                else txtInducedVoltage.Text = varstring;
                            }
                            if (k == 10)
                            {
                                GlobalState.IOVComplted = false;
                                IOV_Curr1 = 0;
                                IOV_Curr2 = 0;
                                IOV_curr3 = 0;
                                TimerPLC_IOVT.Stop();
                                _timerIOVTWatch.Stop();

                                label120.Visible = false;
                                lblsrno_1.Visible = false;

                                cmbHVsrno.Enabled = true;
                                cmbHVsrno.Enabled = true;

                                lblmsg2.Start = false;
                                lblmsg2.Visible = false;
                                k = 0;
                            }
                            k += 1;
                        }

                        if (GlobalState.IOVTPageLoadCalled)
                        {
                            lblmsg2.Start = false;
                            lblmsg2.Visible = false;

                            GlobalState.IOVTPageLoadCalled = false;
                            _timerIOVTWatch.Stop();

                            // VB: If HTHT.Keys(_TestNo2) = "11" Then _testName = "IOV"
                            //     ElseIf HTHT.Keys(_TestNo2) = "12" Then _testName = "HV"
                            if (HTHT.Count > GlobalState._TestNo2)
                            {
                                string nextKey = HTHT.Keys[GlobalState._TestNo2].ToString();
                                if (nextKey == "11") _testName = "IOV";
                                else if (nextKey == "12") _testName = "HV";
                            }
                            h1 = 1;
                        }
                        break;
                    case "a9":
                        if (test_started1)
                        {
                            test_started1 = false;
                            //HVTestSetTime = Convert.ToDouble(transformer?.TimeVoltageTest ?? 0);
                            _stopWatchHV.SetTime = (int)HVTestSetTime;
                            _stopWatchHV.CurrentTest = CurrentTest1;
                            _stopWatchHV.OnTick = (testKey, remaining) =>
                            {
                                HVTestTime = HVTestSetTime - remaining;
                            };
                            _stopWatchHV.Visible = true;
                            _stopWatchHV.BringToFront();
                            _stopWatchHV.Running = true;
                        }
                        if (_stopWatchHV.IsCompleted)
                        {
                            _stopWatchHV.Running = false;
                            _stopWatchHV.Visible = false;
                            test_complte1 = true;
                            _stopWatchHV.IsCompleted = false;
                        }
                        if (GlobalState.HVCompleted)
                        {
                            test_started1 = false;
                            test_complte1 = false;

                            if (kHV == 1)
                            {
                                // Thread-safe UI update — may be called from background TimerHV task
                                if (InvokeRequired)
                                    BeginInvoke(() => { TxtHV.Text = HVSeparate1Text; TxtLV.Text = HVSeparate2Text; });
                                else
                                { TxtHV.Text = HVSeparate1Text; TxtLV.Text = HVSeparate2Text; }
                            }
                            if (kHV == 6)
                            {
                                HVLV_Voltage = 0;
                                HVLV_leakage = 0;
                                GlobalState.HVCompleted = false;
                                _timerIOVTWatch.Stop();
                                label120.Visible = false;
                                lblsrno_1.Visible = false;
                                lblmsg2.Start = false;
                                lblmsg2.Visible = false;
                                kHV = 0;
                            }
                            kHV += 1;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.HandleIOVTStopWatchLogic", ex);
            }
        }


        // UI updates for IOVT and HV tests are now done inline in TimerPLC_IOVT_Tick and TimerHV.

        private void lbl100_Click(object sender, EventArgs e)
        {

        }
    }

    /// <summary>
    /// Hides the manufacturer dropdown when the user clicks anywhere outside its controls.
    /// </summary>
    internal sealed class ManufacturerOutsideClickFilter : IMessageFilter
    {
        private const int WM_LBUTTONDOWN = 0x0201;
        private readonly Action _hidePanel;
        private readonly Func<Point, bool> _inside;

        public ManufacturerOutsideClickFilter(Action hidePanel, Func<Point, bool> inside)
        {
            _hidePanel = hidePanel;
            _inside = inside;
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_LBUTTONDOWN && !_inside(Cursor.Position))
                _hidePanel();
            return false; // never swallow — just observe
        }
    }
}

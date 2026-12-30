using Communication;
using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.EntityFrameworkCore;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;

//using Microsoft.Office.Interop.Excel;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Domain.Enums;
using Transformer.Infrastructure.Data;
using Transformer.Utility;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Transformer
{
    public partial class TemperatureRiseTestForm : MaterialSkin.Controls.MaterialForm
    {
        #region Fields
        private readonly ITemperatureRiseTestRepository _temperatureRiseTestRepository;
        private readonly ITrtHeaderRepository _trtHeaderRepository;
        private readonly ITempTrtReportRepository _tempTrtReportRepository;
        private readonly ITransformerRepository _transformerRepository;
        private readonly ILotRepository _lotRepository;
        private readonly IWindingResistanceTestRepository _windingResistanceTestRepository;
        private readonly INoLoadLossTestRepository _noLoadLossTestRepository;
        private readonly ILoadLossTestRepository _loadLossTestRepository;
        private readonly MasterDataService _masterDataService;
        private readonly ReportDataService _reportDataService;
        private readonly InstrumentSettingsService _instrumentSettingsService;
        private readonly ITblChanelRepository _chanelRepository;
        private readonly ILogger _logger;
        private int _tempId, _paId;
        private string _strFirstShutdown, _strSecondShutdown, _selectedShortCircuit;
        private double _windt, _windr;
        private int _ph;
        private double _nLossFed, _avgTopOil;
        private int _x = 0, _j;
        private bool _resistVI, _noLoadTemp;
        private bool _flagExtrapolate = false;
        //private double _r2Trendline = 0;
        private int x;
        // private Excel.Application _excelApp;
        //private Workbook _wb;
        //private Worksheet _sheet;
        private string _r2Trendline = "", _varPolyWinding = "";
        private string[] _arrCopy;
        private int _keyDown1, _keyUp1;
        private ArrayList _arrList = new ArrayList();
        private int _browseflag, _comboboxFlag;
        //private Excel.Application _xlApp = new Excel.Application();
        //private Workbook _xlWorkBook;
        //private Worksheet _xlWorkSheet;
        //private Worksheets _xlWorksheetPhase1;
        private Range _range, _range1;
        private DateTime _tm = DateTime.Now;
        private object _str1, _obj1;
        private string _str2;
        private int _temp1, _temp2;
        private bool _goForPrintMsg = true;
        private bool _fromTabIndex1 = false;
        private System.Data.DataTable _dtTemp;
        private int _varTapTemp;
        private bool _trtnl;
        private string _selectedMVA;
        private bool _flg;
        private string _exelRwIndex;
        private int _exelClmIndex;
        private bool FlgSD = false;
        private Hashtable _hshCells = new Hashtable();
        private bool _tettex2293VGroupMessageShowStatus;
        private int _startTime;
        private string _selectedLlKey;
        private ArrayList _list = new ArrayList();
        private string _ch1, _ch2;
        private bool _isEdit = false;
        private bool _formLoaded = false;

        private bool _intervalFlag = false;
        private System.Data.DataTable _dtLoadLossHeader, _dtLoadLossDetail, _dtmNllNlcHeader, _dtHeader, _dtDetail, _dtVolRatio, _dtRptHeader, _dtRCoolPoly;
        private DataRow[] _drLoadLossHeader, _drLoadLossDetail, _drVolRatio, _drHeader, _drDetail;
        private string _gt, _strPhase, _tnot;
        private string[] _strCool, _strA = new string[9];
        private string _strSql, _strSql1;
        private bool _boolFlag, _boolFormLoad;
        // _isLoadingTab2 (a plain bool "busy" flag) was removed because it *skipped* a second
        // overlapping call to LoadTab2DataAsync() instead of queuing it, which silently dropped
        // legitimate reloads (e.g. cmbWinding's own reload after its reentrant cmbPhase change).
        // _dbOpGate replaces it: a real async mutex that *queues* callers on the same shared
        // AppDbContext instead of skipping them, so every requested reload still happens, just
        // serialized — which also stops EF Core's "second operation was started on this context
        // instance" errors when Timer1's fire-and-forget auto-save overlaps a combo/tab change.
        private readonly SemaphoreSlim _dbOpGate = new SemaphoreSlim(1, 1);
        private double _mll, _tp, _mnll;
        private string _ccType;
        private int _cflag, _sdown, _t, _bcount, _spos, _k;
        private int[] _intTemp = new int[1];
        private int _i = 0;
        private int _intNewRows;
        private bool _cmbShortFilled = false, _cmbTapFilled = false;
        private string _llKey, _dry, _strSelect, _amb;
        private string _rating;
        private double _pCurrent, _sCurrent, _lCurr;
        private System.Data.DataTable _dtChannel;
        private int _chanelFlag;
        private int _clmindx;
        private System.Windows.Forms.TextBox _txtHeaderChange;
        private IEnumerable<InstrumentSettings> _allInstruments = Enumerable.Empty<InstrumentSettings>();
        private InstrumentSettings? _paInstrument;
        private TransformerTest? _transformerTest;
        private string _refStdValue = string.Empty; // resolved string for ReferenceStandard master-data ID (used for ANSI check)
        private string _coolingValue = string.Empty; // resolved string for Cooling master-data ID (ratedcap1 → e.g. "ONAN", "AN")
        private string _windingPrimaryValue = string.Empty;
        private string _windingSecondaryValue = string.Empty;
        private string _windingMaterialValue = string.Empty;
        private List<Dropdown> _secondaryWdgList = new List<Dropdown>();
        private string _tap = string.Empty;
        private object _pt;
        private object _ct;
        private string _windingHvUnit;
        private string _windingLvUnit;
        private bool _tabLoaded = false;
        private string _decimalPlaces = "";
        private bool _gradientCorrAtLesserGreaterIavg = false;
        private bool FlagAcquire = false;
        private int counter = 0;
        private System.Windows.Forms.Timer Timer1 = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer Timer2 = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer Timer4 = new System.Windows.Forms.Timer();
        private bool _flagAcquire2 = false;
        private DateTime _acquireStartTime2;
        private PowerAnalyser pa;
        private TempScanRadix tempScan;
        // VB module-level fields used in Timer1_Tick
        private int _paTickCount = 0;
        private double frequency = 0;
        private string RatingUnit = "KVA";
        private double MVAKVAval = 1;
        private string veerdata = string.Empty;
        private byte[] bytes = new byte[4];
        private int GetDataCnt = 0;
        private string Phase = "Three";
        private double MPasst1, MPasst2, MPasst3, MPasst4, MPasst5, MPasst6, MPasst7, MPasst8;
        private double MPasst9, MPasst10, MPasst11, MPasst12, MPasst13, MPasst14, MPasst15, MPasst16;
        private TblCTPanel _ctPanel;
        //Meter Communication CLass
        //private Communication.PowerAnalyser pa;


        private bool isEdit = false;
        private bool isError = false;
        private ArrayList list = new ArrayList();
        private ArrayList arrlist = new ArrayList();
        private string rowidentifier;
        private bool FlagNew = false;
        private bool flagNew = false;
        private bool Drytype = false;
        private bool FlagShutdown = false;
        private string TrafoType = "";

        private IEnumerable<Dropdown> CTData;
        private IEnumerable<Dropdown> PTData;
        private bool ByPassDownRated = false;
        private int Broseflag;
        private int _mouseDownCol = -1;
        private int _mouseUpCol = -1;
        private int _headerEditColumnIndex = -1;

        // Loading overlay
        private LoadingOverlayPanel _loadingOverlay;
        private System.Windows.Forms.Timer _spinTimer;
        private int _spinAngle = 0;

        // Tab 2 — resistance extrapolation
        private double _r0 = 0;   // R₀ intercept from quadratic regression, used by Tab 3
        private int _exRow = 0;   // first row index used in extrapolation
        private bool _dgTrt3Initialized = false;

        // Tab 3 — temperature determination / SSTab1 navigation
        private int _crow = 0;       // current row index in dgTrt (shutdown row being processed)
        private int _lrow = 0;       // last processed row index
        private double _hotr = 0;       // hot resistance at shutdown
        private string _wt = "";      // winding token (e.g. "HV")
        private string _wt1 = "";      // secondary winding token (rated_vol_p2 path, always "" in C#)
        private string _dSuppVolt = ""; // supply-voltage string from compound winding
        private string _phaseTrt = ""; // phase portion of the AVGA_3 winding-phase string
        private string[] _stra = Array.Empty<string>(); // winding-phase column labels for dgTrt3
        private double _metalVal = 235;      // K constant: 235 copper, 225 aluminium
        private double _dblTopOilTemp = 0;   // top-oil temperature rise at shutdown (VB Dbltopoiltemp)

        // Auto-winding resistance meter fields
        private ResistanceMeter RES;
        private Microsoft.Data.SqlClient.SqlConnection Con;
        private bool ResStarted = false;
        private PLCEthernetReadWrite plc;
        private int index = 0;
        private string SelRV;
        double _designFrequency = 50;

        // Snapshot of every input control's blank/default value, captured once right after
        // construction (before any Transformer/Lot/Serial data is ever loaded), so that
        // reselecting Transformer can restore the whole page to that same "first landing"
        // state instead of leaving the previous transformer's tab/grid data on screen.
        private readonly Dictionary<Control, object> _initialControlState = new();
        private readonly List<DataGridView> _resettableGrids = new();
        private bool _initialStateCaptured;

        // cmbTransformer search dropdown (mirrors TransformerTestingForm.txtManufacturer):
        // cmbTransformer is a TextBox the user can type into to filter, with a dropdown
        // button + floating owner-drawn suggestion list, instead of a plain bound ComboBox.
        private List<TransformerTest> _allTransformersForSearch = new();
        private TransformerTest _selectedTransformerForSearch;
        private ListBox lstTransformerSuggest;
        private Panel pnlTransformerSuggest;
        private System.Windows.Forms.Button btnTransformerDropdown;
        private bool _suppressTransformerHide;
        private int _transformerHoverIndex = -1;
        private IMessageFilter _transformerOutsideFilter;
        #endregion

        #region Constructor
        public TemperatureRiseTestForm(
            ITemperatureRiseTestRepository temperatureRiseTestRepository,
            ITrtHeaderRepository trtHeaderRepository,
            ITempTrtReportRepository tempTrtReportRepository,
            ITransformerRepository transformerRepository,
            ILotRepository lotRepository,
            IWindingResistanceTestRepository windingResistanceTestRepository,
            INoLoadLossTestRepository noLoadLossTestRepository,
            ILoadLossTestRepository loadLossTestRepository,
            MasterDataService masterDataService,
            ReportDataService reportDataService,
            InstrumentSettingsService instrumentSettingsService,
            ITblChanelRepository chanelRepository,
            ILogger logger)
        {
            InitializeComponent();
            SetupMaterialDesign();
            HideUnusedControls();
            SetupLoadingOverlay();
            _temperatureRiseTestRepository = temperatureRiseTestRepository;
            _trtHeaderRepository = trtHeaderRepository;
            _tempTrtReportRepository = tempTrtReportRepository;
            _transformerRepository = transformerRepository;
            _lotRepository = lotRepository;
            _windingResistanceTestRepository = windingResistanceTestRepository;
            _noLoadLossTestRepository = noLoadLossTestRepository;
            _loadLossTestRepository = loadLossTestRepository;
            _masterDataService = masterDataService;
            _reportDataService = reportDataService;
            _instrumentSettingsService = instrumentSettingsService;
            _chanelRepository = chanelRepository;
            _logger = logger;

            // Transformer / Lot / SerialNumber cascade
            SetupTransformerSearchDropdown();
            cmbLot.SelectedIndexChanged += cmbLot_SelectedIndexChanged;
            cmbSerialNumber.SelectedIndexChanged += cmbSerialNumber_SelectedIndexChanged;

            // Combobox chain
            cmbSupply.SelectedIndexChanged += cmbSupply_SelectedIndexChanged;
            cmbShortCircuit.SelectedIndexChanged += cmbShortCircuit_SelectedIndexChanged;
            cmbCooling.SelectedIndexChanged += cmbCooling_SelectedIndexChanged;
            cmbKey.SelectedIndexChanged += cmbKey_SelectedIndexChanged;

            // Grid events
            dgTrt.CellEndEdit += dgTrt_CellEndEdit;
            dgTrt.CellEnter += dgTrt_CellEnter;
            dgTrt.CellMouseDown += dgTrt_CellMouseDown;
            dgTrt.CellMouseUp += dgTrt_CellMouseUp;
            dgTrt.KeyDown += DgTrt_KeyDown;
            dgTrt2.CellValueChanged += dgTrt2_CellValueChanged;
            dgTrt2.KeyDown += DgTrt2_KeyDown;
            dgTrt3.KeyDown += DgTrt3_KeyDown;

            // Default every dgTrt reading column except Hour (index 0) to 2 decimal places,
            // matching dgTrt2. A handful of columns (e.g. the shutdown marker/label text at
            // AVGA_3/x_28) hold plain strings — string.ToString(format) ignores the format
            // and returns itself unchanged, so this is safe to apply blanket.
            for (int i = 1; i < dgTrt.Columns.Count; i++)
                dgTrt.Columns[i].DefaultCellStyle.Format = "0.00";

            // Checkboxes — hidden controls: event wiring commented out (see HideUnusedControls)
            //chkt4.CheckedChanged += chkt4_CheckedChanged;
            //ChkExtTopOilRise.CheckedChanged += ChkExtTopOilRise_CheckedChanged;
            //ChkThirdTopOil.CheckedChanged += ChkThirdTopOil_CheckedChanged;
            //ChkNoCooler.CheckedChanged += ChkNoCooler_CheckedChanged;
            //Chkwti.CheckedChanged += Chkwti_CheckedChanged;
            //ChkMB.CheckedChanged += ChkMB_CheckedChanged;
            //ChkCB.CheckedChanged += ChkCB_CheckedChanged;
            //chkWater.CheckedChanged += chkWater_CheckedChanged;

            // Other controls
            ChkCooler.CheckedChanged += ChkCooler_CheckedChanged;
            txtCooler.Leave += txtCooler_Leave;

            // Auto-sum total loss
            Txtll.TextChanged += (s, e) => TxtTotalLoss.Text = (ParseDecimal(Txtnll.Text) + ParseDecimal(Txtll.Text)).ToString("G");
            Txtnll.TextChanged += (s, e) => TxtTotalLoss.Text = (ParseDecimal(Txtnll.Text) + ParseDecimal(Txtll.Text)).ToString("G");

            // Tab navigation
            SSTab1.SelectedIndexChanged += SSTab1_SelectedIndexChanged;

            // Channel panel — BtnSelectChannel wired in Designer; only Ok/Cancel need code-behind wiring
            BtnOkChannel.Click += BtnOkChannel_Click;
            BtnCancelChannel.Click += BtnCancelChannel_Click;

            // Row management — Tab 1
            BtnDelete1.Click += BtnDelete1_Click;
            BtnAddRow1.Click += BtnAddRow1_Click;
            //BtnDiagram.Click += BtnDiagram_Click;       // hidden — see HideUnusedControls
            dgTrt.Paint += DgTrt_Paint;
            dgTrt.RowPostPaint += DgTrt_RowPostPaint;
            dgTrt.ColumnHeaderMouseDoubleClick += DgTrt_ColumnHeaderMouseDoubleClick;

            // Floating header-rename textbox (created in code; not in designer)
            _txtHeaderChange = new System.Windows.Forms.TextBox
            {
                Visible = false,
                Width = 120,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtHeaderChange.KeyDown += TxtHeaderChange_KeyDown;
            _txtHeaderChange.Leave += TxtHeaderChange_Leave;
            dgTrt.Parent?.Controls.Add(_txtHeaderChange);

            CmbHSfact.SelectedIndexChanged += CmbHSfact_SelectedIndexChanged;

            // Checkbox toggles — hidden controls: commented out (see HideUnusedControls)
            //ChkFactor.CheckedChanged += ChkFactor_CheckedChanged;
            //ChkFiber.CheckedChanged += ChkFiber_CheckedChanged;
            //ChkPa.CheckedChanged += ChkPa_CheckedChanged;
            Chk2watt.CheckedChanged += Chk2watt_CheckedChanged;

            // comboBox1 = VB ComboBox1: NL/LL selector for dry-type AN
            comboBox1.SelectedIndexChanged += CmbWind_SelectedIndexChanged;

            // Column visibility via text boxes — hidden controls: commented out
            //TxtWti.TextChanged += TxtWti_TextChanged;
            //txtMB.TextChanged += txtMB_TextChanged;
            //TxtCB.TextChanged += TxtCB_TextChanged;
            //txtfiber.TextChanged += txtfiber_TextChanged;

            // Tab 2 — resistance extrapolation
            BtnAddRow2.Click += BtnAddRow2_Click;
            BtnDelRow2.Click += BtnDelRow2_Click;
            BtnBack2.Click += BtnBack2_Click;
            BtnPrint1.Click += BtnPrint1_Click;
            BtnPrint2.Click += BtnPrint2_Click;
            BtnExtraPolate.Click += BtnExtraPolate_Click;
            BtnGraph2.Click += BtnGraph2_Click;
            BtnSave2.Click += BtnSave2_Click;
            cmbWinding.SelectedIndexChanged += cmbWinding_SelectedIndexChanged;
            cmbPhase.SelectedIndexChanged += cmbPhase_SelectedIndexChanged;
            btnTimeOK.Click += BtnStartTimeOk_Click;

            // Tab 3 — temperature determination
            btnBack3.Click += BtnBack3_Click;
            btnPrint3.Click += BtnPrint3_Click;

            // Timers
            Timer1.Tick += Timer1_Tick;
            Timer1.Interval = 1000;
            Timer4.Interval = 1000;
            Timer4.Tick += Timer4_Tick;
            Timer2.Tick += Timer2_Tick;

            // Tab 2 — missing acquisition and header events
            BtnResetGraph2.Click += BtnResetGraph2_Click;
            BtnLog2.Click += BtnLog2_Click;
            BtnAcquire2.Click += BtnAcquire2_Click;
            BtnBrowse2.Click += BtnBrowse2_Click;
            BtnChange.Click += BtnChange_Click;
            btnTimeCancel.Click += BtnStartTimeCancel_Click;   // panel6 Cancel
            check7.CheckedChanged += check7_CheckedChanged;
            chkauto.CheckedChanged += chkauto_CheckedChanged;
            dgTrt2.RowsAdded += DgTrt2_RowsAdded;
            dgTrt2.CellEnter += DgTrt2_CellEnter;      // VB line 718 — skip read-only cells
            dgTrt3.CellEnter += DgTrt3_CellEnter;      // VB line 752 — no-op log
            dgTrt.KeyUp += DgTrt_KeyUp;                // VB line 756 — Shift-key column range

            // Phase radio buttons (panel3 inside grpHeader2)
            Opt1.CheckedChanged += Opt1_CheckedChanged;
            Opt2.CheckedChanged += Opt2_CheckedChanged;
            Opt3.CheckedChanged += Opt3_CheckedChanged;

            // Auto-winding panel
            BtnOkAutoWind.Click += BtnOkAutoWind_Click;
            BtnCancelAutoWind.Click += BtnCancelAutoWind_Click;

            // Shutdown winding-select panel
            btnOk.Click += BtnOk_Click;

            CaptureInitialFormState();
        }

        #region Transformer search dropdown (cmbTransformer)

        private void SetupTransformerSearchDropdown()
        {
            // Floating suggestion list — parented to the form so it can overlap sibling controls.
            lstTransformerSuggest = new ListBox
            {
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F),
                IntegralHeight = false,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 22
            };
            lstTransformerSuggest.DrawItem += LstTransformerSuggest_DrawItem;
            lstTransformerSuggest.MouseMove += (s, e) =>
            {
                int idx = lstTransformerSuggest.IndexFromPoint(e.Location);
                if (idx != _transformerHoverIndex)
                {
                    _transformerHoverIndex = idx;
                    lstTransformerSuggest.Invalidate();
                }
            };
            lstTransformerSuggest.MouseLeave += (s, e) =>
            {
                if (_transformerHoverIndex != -1)
                {
                    _transformerHoverIndex = -1;
                    lstTransformerSuggest.Invalidate();
                }
            };

            pnlTransformerSuggest = new Panel
            {
                Visible = false,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(0)
            };
            pnlTransformerSuggest.Controls.Add(lstTransformerSuggest);
            Controls.Add(pnlTransformerSuggest);
            pnlTransformerSuggest.BringToFront();

            cmbTransformer.Text = "Select One";
            cmbTransformer.ForeColor = Color.Silver;

            // Dropdown arrow button — sits flush at the right edge of cmbTransformer
            const int arrowW = 20;
            cmbTransformer.Width -= arrowW;

            btnTransformerDropdown = new System.Windows.Forms.Button
            {
                Text = "▼",
                Font = new Font("Segoe UI", 7F),
                Size = new Size(arrowW, cmbTransformer.Height),
                Location = new Point(cmbTransformer.Right, cmbTransformer.Top),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 240, 240),
                ForeColor = Color.Black,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnTransformerDropdown.FlatAppearance.BorderColor = Color.FromArgb(172, 172, 172);
            btnTransformerDropdown.FlatAppearance.BorderSize = 1;
            cmbTransformer.Parent.Controls.Add(btnTransformerDropdown);
            btnTransformerDropdown.BringToFront();

            btnTransformerDropdown.Click += (s, e) =>
            {
                if (pnlTransformerSuggest.Visible)
                {
                    HideTransformerPanel();
                    return;
                }
                // Suppress the Leave-triggered hide that fires just before this Click
                _suppressTransformerHide = true;
                ShowAllTransformers();
                // Detach TextChanged so the Enter-event placeholder-clear doesn't
                // fire an empty-search and immediately collapse the panel we just opened
                cmbTransformer.TextChanged -= CmbTransformer_TextChanged;
                cmbTransformer.Focus();
                cmbTransformer.TextChanged += CmbTransformer_TextChanged;
            };

            // Placeholder behaviour
            cmbTransformer.Enter += (s, e) =>
            {
                if (cmbTransformer.Text == "Select One")
                {
                    cmbTransformer.Text = "";
                    cmbTransformer.ForeColor = Color.Black;
                }
            };

            cmbTransformer.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(cmbTransformer.Text))
                {
                    cmbTransformer.Text = "Select One";
                    cmbTransformer.ForeColor = Color.Silver;
                }
                // Delay so a ListBox click can register before we hide.
                // Arrow-button click sets _suppressTransformerHide to prevent racing hide.
                Task.Delay(200).ContinueWith(_ =>
                {
                    // The form may have been closed/disposed (e.g. user navigated away)
                    // while this delay was pending, in which case Invoke would throw.
                    if (IsDisposed || !IsHandleCreated) return;
                    try
                    {
                        Invoke(() =>
                        {
                            if (_suppressTransformerHide) { _suppressTransformerHide = false; return; }
                            HideTransformerPanel();
                        });
                    }
                    catch (ObjectDisposedException) { }
                    catch (InvalidOperationException) { }
                });
            };

            cmbTransformer.TextChanged += CmbTransformer_TextChanged;
            cmbTransformer.KeyDown += CmbTransformer_KeyDown;
            lstTransformerSuggest.MouseDown += LstTransformerSuggest_MouseDown;
            lstTransformerSuggest.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && lstTransformerSuggest.SelectedItem is TransformerTest t)
                    SelectTransformer(t);
            };
        }

        private void ShowAllTransformers()
        {
            if (_allTransformersForSearch.Count == 0) return;

            lstTransformerSuggest.DataSource = null;
            lstTransformerSuggest.DataSource = _allTransformersForSearch;
            lstTransformerSuggest.DisplayMember = nameof(TransformerTest.Make);
            lstTransformerSuggest.ValueMember = nameof(TransformerTest.Id);

            // Pre-select the currently chosen item so the user sees where they are
            if (_selectedTransformerForSearch != null)
            {
                var match = _allTransformersForSearch.FirstOrDefault(t => t.Id == _selectedTransformerForSearch.Id);
                if (match != null) lstTransformerSuggest.SelectedItem = match;
            }

            PositionAndShowTransformerSuggestPanel(_allTransformersForSearch.Count);
        }

        private void CmbTransformer_TextChanged(object sender, EventArgs e)
        {
            string search = cmbTransformer.Text.Trim();

            if (string.IsNullOrEmpty(search) || _allTransformersForSearch.Count == 0)
            {
                HideTransformerPanel();
                return;
            }

            var filtered = _allTransformersForSearch
                .Where(t => t.Make != null && t.Make.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (filtered.Count == 0)
            {
                HideTransformerPanel();
                return;
            }

            lstTransformerSuggest.DataSource = null;
            lstTransformerSuggest.DataSource = filtered;
            lstTransformerSuggest.DisplayMember = nameof(TransformerTest.Make);
            lstTransformerSuggest.ValueMember = nameof(TransformerTest.Id);

            PositionAndShowTransformerSuggestPanel(filtered.Count);
        }

        private void HideTransformerPanel()
        {
            pnlTransformerSuggest.Visible = false;
            lstTransformerSuggest.Visible = false;
            if (_transformerOutsideFilter != null)
            {
                Application.RemoveMessageFilter(_transformerOutsideFilter);
                _transformerOutsideFilter = null;
            }
        }

        private void PositionAndShowTransformerSuggestPanel(int itemCount)
        {
            // Full width = TextBox + arrow button so list aligns with the combined control
            int totalWidth = cmbTransformer.Width + (btnTransformerDropdown?.Width ?? 0);

            Point screenPos = cmbTransformer.PointToScreen(Point.Empty);
            Point formPos = PointToClient(screenPos);

            int dropHeight = Math.Min(itemCount * (lstTransformerSuggest.ItemHeight + 2) + 4, 200);
            lstTransformerSuggest.Size = new Size(totalWidth, dropHeight);
            pnlTransformerSuggest.Size = lstTransformerSuggest.Size;
            pnlTransformerSuggest.Location = new Point(formPos.X, formPos.Y + cmbTransformer.Height);
            lstTransformerSuggest.Location = Point.Empty;

            pnlTransformerSuggest.Visible = true;
            lstTransformerSuggest.Visible = true;
            pnlTransformerSuggest.BringToFront();

            // Install a global message filter so any click outside the dropdown hides it
            if (_transformerOutsideFilter == null)
            {
                _transformerOutsideFilter = new ManufacturerOutsideClickFilter(
                    hidePanel: HideTransformerPanel,
                    inside: pt =>
                        cmbTransformer.RectangleToScreen(cmbTransformer.ClientRectangle).Contains(pt) ||
                        btnTransformerDropdown.RectangleToScreen(btnTransformerDropdown.ClientRectangle).Contains(pt) ||
                        pnlTransformerSuggest.RectangleToScreen(pnlTransformerSuggest.ClientRectangle).Contains(pt)
                );
                Application.AddMessageFilter(_transformerOutsideFilter);
            }
        }

        private void CmbTransformer_KeyDown(object sender, KeyEventArgs e)
        {
            if (!lstTransformerSuggest.Visible) return;

            if (e.KeyCode == Keys.Down)
            {
                lstTransformerSuggest.Focus();
                if (lstTransformerSuggest.Items.Count > 0)
                    lstTransformerSuggest.SelectedIndex = 0;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                HideTransformerPanel();
                e.Handled = true;
            }
        }

        private void LstTransformerSuggest_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstTransformerSuggest.Items.Count) return;

            bool isHovered = e.Index == _transformerHoverIndex;
            bool isSelected = (e.State & DrawItemState.Selected) != 0;

            Color backColor = isHovered ? Color.FromArgb(0, 120, 215)   // blue highlight on hover
                            : isSelected ? Color.FromArgb(0, 96, 180)
                            : Color.White;
            Color foreColor = (isHovered || isSelected) ? Color.White : Color.Black;

            using var backBrush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(backBrush, e.Bounds);

            string text = lstTransformerSuggest.Items[e.Index] is TransformerTest t ? t.Make ?? "" : "";
            TextRenderer.DrawText(e.Graphics, text, e.Font, e.Bounds,
                foreColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding
                          | TextFormatFlags.SingleLine);
        }

        private void LstTransformerSuggest_MouseDown(object sender, MouseEventArgs e)
        {
            int index = lstTransformerSuggest.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches && lstTransformerSuggest.Items[index] is TransformerTest t)
                SelectTransformer(t);
        }

        private void SelectTransformer(TransformerTest t)
        {
            _selectedTransformerForSearch = t;
            cmbTransformer.TextChanged -= CmbTransformer_TextChanged;
            cmbTransformer.Text = t.Make;
            cmbTransformer.ForeColor = Color.Black;
            cmbTransformer.TextChanged += CmbTransformer_TextChanged;

            HideTransformerPanel();
            cmbTransformer.Focus();

            _ = OnTransformerSelectedAsync(t.Id);
        }

        #endregion

        // Walks every control on the form and remembers its blank/default value.
        // Must run before any Transformer/Lot/Serial data is loaded (see call in ctor above).
        private void CaptureInitialFormState()
        {
            if (_initialStateCaptured) return;
            _initialStateCaptured = true;
            CaptureControlsRecursive(this.Controls);
        }

        private void CaptureControlsRecursive(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                switch (c)
                {
                    case System.Windows.Forms.ComboBox cb:
                        // Items snapshot matters: combos like cmbresinterval are only ever
                        // populated once, via Designer.cs (InitializeComponent), with no
                        // other code that repopulates them later. Clearing Items on reset
                        // without restoring this snapshot would wipe them out permanently
                        // the first time the user changes Transformer.
                        _initialControlState[cb] = (cb.DataSource, cb.SelectedIndex, cb.Text, cb.Items.Cast<object>().ToArray());
                        break;
                    case TextBoxBase tb when tb != cmbTransformer:
                        // cmbTransformer itself is excluded — it's the control literally being
                        // changed when this reset fires (see SetupTransformerSearchDropdown),
                        // so resetting it here would immediately erase the user's selection.
                        _initialControlState[tb] = tb.Text;
                        break;
                    case CheckBox chk:
                        _initialControlState[chk] = chk.Checked;
                        break;
                    case RadioButton rb:
                        _initialControlState[rb] = rb.Checked;
                        break;
                    case NumericUpDown nud:
                        _initialControlState[nud] = nud.Value;
                        break;
                    case DateTimePicker dtp:
                        _initialControlState[dtp] = dtp.Value;
                        break;
                    case TabControl tc:
                        _initialControlState[tc] = tc.SelectedIndex;
                        break;
                    case DataGridView dgv:
                        _resettableGrids.Add(dgv);
                        break;
                }
                if (c.HasChildren)
                    CaptureControlsRecursive(c.Controls);
            }
        }

        // Restores every control captured by CaptureInitialFormState() to its blank/default
        // state. Called when the user reselects Transformer so the page looks like a fresh
        // load again instead of showing the previous transformer's leftover data while the
        // user is still picking the new Lot / Serial Number.
        private void ResetFormToInitialState()
        {
            if (!_initialStateCaptured) return;

            try
            {
                // _boolFormLoad guards cmbSupply/cmbCooling/cmbShortCircuit/cmbKey/cmbWinding/
                // cmbPhase's SelectedIndexChanged handlers throughout the file. It starts false
                // and is only ever set back to true once a full Transformer+Lot+Serial load
                // actually finishes — it is never reset afterward. So on a second Transformer
                // selection it is still true, and clearing these combos below would make their
                // handlers run for real (against the still-stale GlobalState.LotId/SerialNo1),
                // making the reset look like it "auto loads" data instead of waiting for
                // Lot/Serial to be picked again. Drop it back to false — the same state it's
                // in on first landing — so clearing is inert; the new selection's own load
                // path flips it back to true once it actually finishes.
                _boolFormLoad = false;

                foreach (var kvp in _initialControlState)
                {
                    switch (kvp.Key)
                    {
                        case System.Windows.Forms.ComboBox cb:
                            var (dataSource, selectedIndex, text, items) =
                                ((object DataSource, int SelectedIndex, string Text, object[] Items))kvp.Value;
                            if (cb.DataSource != null)
                            {
                                cb.DataSource = dataSource;
                            }
                            else
                            {
                                cb.Items.Clear();
                                if (items.Length > 0)
                                    cb.Items.AddRange(items);
                                cb.SelectedIndex = selectedIndex;
                                cb.Text = text;
                            }
                            break;
                        case TextBoxBase tb:
                            tb.Text = (string)kvp.Value;
                            break;
                        case CheckBox chk:
                            chk.Checked = (bool)kvp.Value;
                            break;
                        case RadioButton rb:
                            rb.Checked = (bool)kvp.Value;
                            break;
                        case NumericUpDown nud:
                            nud.Value = (decimal)kvp.Value;
                            break;
                        case DateTimePicker dtp:
                            dtp.Value = (DateTime)kvp.Value;
                            break;
                        case TabControl tc:
                            tc.SelectedIndex = (int)kvp.Value;
                            break;
                    }
                }

                foreach (var dgv in _resettableGrids)
                    dgv.Rows.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.ResetFormToInitialState", ex);
            }
        }
        #endregion

        #region Material Design Setup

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
            int btnH = 20, btnW = 90, btnY0 = 2, gap = 6;  // fits inside 24px title bar (Padding.Top = 24)

            System.Windows.Forms.Button MakeTitleBtn(string text, Color back) => new System.Windows.Forms.Button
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
            var hClose = MakeTitleBtn("✖ Close", Color.FromArgb(244, 67, 54));

            hSave.Click += (s, e) => BtnSave1_Click(s, e);
            hClose.Click += (s, e) => Close();

            void LayoutTitleBtns()
            {
                int x = this.ClientSize.Width - 100 - gap;
                foreach (var b in new Control[] { hClose, hSave })
                {
                    x -= b.Width;
                    b.Location = new Point(x, btnY0);
                    x -= gap;
                }
            }

            this.Controls.AddRange(new Control[] { hSave, hClose });
            this.Resize += (s, e) => LayoutTitleBtns();
            LayoutTitleBtns();

            // ── PANEL BUTTONS ──
            void StyleBtn(System.Windows.Forms.Button btn, Color back, Color? fore = null)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = back;
                btn.ForeColor = fore.HasValue ? fore.Value : Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btn.UseVisualStyleBackColor = false;
                btn.Cursor = Cursors.Hand;
            }

            // Apply default material style to every Button on the form
            void StyleAllBtns(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    if (c is System.Windows.Forms.Button b && c is not MaterialSkin.Controls.MaterialButton)
                        StyleBtn(b, Color.FromArgb(33, 150, 243)); // default: Material Blue 500
                    if (c.HasChildren) StyleAllBtns(c);
                }
            }
            StyleAllBtns(this);

            // Semantic colour overrides for specific buttons
            StyleBtn(BtnSave1, Color.FromArgb(67, 160, 71));              // green
            StyleBtn(BtnSave2, Color.FromArgb(67, 160, 71));              // green
            StyleBtn(BtnSaveHotLoss, Color.FromArgb(67, 160, 71));        // green
            StyleBtn(BtnOkAutoWind, Color.FromArgb(67, 160, 71));         // green
            StyleBtn(BtnOkChannel, Color.FromArgb(67, 160, 71));          // green
            StyleBtn(btnOk, Color.FromArgb(67, 160, 71));                 // green
            StyleBtn(btnTimeOK, Color.FromArgb(67, 160, 71));             // green

            StyleBtn(BtnFODetOk, Color.FromArgb(244, 67, 54));            // red
            StyleBtn(BtnDelete1, Color.FromArgb(255, 87, 34));            // deep orange
            StyleBtn(BtnDelRow1, Color.FromArgb(255, 152, 0));            // orange
            StyleBtn(BtnDelRow2, Color.FromArgb(255, 152, 0));            // orange
            StyleBtn(BtnDeleteHotLoss, Color.FromArgb(255, 87, 34));      // deep orange

            StyleBtn(BtnNew1, Color.FromArgb(33, 150, 243));              // blue
            StyleBtn(BtnAddRow1, Color.FromArgb(0, 150, 136));            // teal
            StyleBtn(BtnAddRow2, Color.FromArgb(0, 150, 136));            // teal
            StyleBtn(BtnDownRated, Color.FromArgb(63, 81, 181));          // indigo

            StyleBtn(BtnPrint1, Color.FromArgb(96, 125, 139));            // blue-grey
            StyleBtn(BtnPrint2, Color.FromArgb(96, 125, 139));            // blue-grey
            StyleBtn(BtnPrintHotLoss, Color.FromArgb(96, 125, 139));      // blue-grey
            StyleBtn(btnPrint3, Color.FromArgb(96, 125, 139));            // blue-grey

            StyleBtn(BtnAcquire1, Color.FromArgb(67, 160, 71));             // green
            StyleBtn(BtnLog1, Color.FromArgb(67, 160, 71));               // green
            StyleBtn(BtnInstrument, Color.FromArgb(67, 160, 71));         // green
            StyleBtn(BtnSelectChannel, Color.FromArgb(67, 160, 71));      // green
            StyleBtn(BtnLog2, Color.FromArgb(67, 160, 71));               // green
            StyleBtn(BtnAcquire2, Color.FromArgb(67, 160, 71));           // green
            StyleBtn(BtnResetGraph2, Color.FromArgb(67, 160, 71));        // green
            StyleBtn(BtnGraph2, Color.FromArgb(67, 160, 71));             // green
            StyleBtn(BtnExtraPolate, Color.FromArgb(67, 160, 71));        // green
            StyleBtn(BtnChange, Color.FromArgb(67, 160, 71));        // green
            StyleBtn(BtnBrowse2, Color.FromArgb(67, 160, 71));        // green

            StyleBtn(BtnShutDown, Color.FromArgb(55, 71, 79));            // dark blue-grey
            StyleBtn(BtnBack2, Color.FromArgb(55, 71, 79));               // dark blue-grey
            StyleBtn(btnBack3, Color.FromArgb(55, 71, 79));               // dark blue-grey
            StyleBtn(BtnCancelAutoWind, Color.FromArgb(117, 117, 117));   // grey
            StyleBtn(BtnCancelChannel, Color.FromArgb(117, 117, 117));    // grey
            StyleBtn(BtnCloseHotLoss, Color.FromArgb(117, 117, 117));     // grey
            StyleBtn(BtnClosePnlRated, Color.FromArgb(117, 117, 117));    // grey
            StyleBtn(btnTimeCancel, Color.FromArgb(117, 117, 117));       // grey
            //StyleBtn(BtnBrowse1, Color.FromArgb(156, 39, 176));         // hidden
            //StyleBtn(BtnDiagram, Color.FromArgb(0, 188, 212));          // hidden
            //StyleBtn(BtnProcedure, Color.FromArgb(121, 85, 72));        // hidden
            //StyleBtn(BtnOverload, Color.FromArgb(255, 193, 7), Color.FromArgb(33, 33, 33)); // hidden

            // Apply material header style to all grids
            void StyleGrid(DataGridView dgv)
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(67, 160, 71);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                dgv.BorderStyle = BorderStyle.FixedSingle;
                dgv.GridColor = Color.FromArgb(200, 230, 201);
                dgv.BackgroundColor = Color.White;
            }
            StyleGrid(dgTrt);
            StyleGrid(dgTrt2);
            StyleGrid(dgTrt3);
            StyleGrid(DGVFODetails);

            SetFontRecursive(this, 10F);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            this.BackColor = Color.FromArgb(248, 250, 252);
            grpMain.BackColor = Color.FromArgb(248, 250, 252);
            grpMain.Text = "";

            SetInputBackColorRecursive(this);

            pbGraph.BackColor = Color.White;
            chart1.BackColor = Color.White;
            _SSTab1_TabPage1.BackColor = Color.White;
        }

        private static void SetFontRecursive(Control parent, float size)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MaterialButton || c is MaterialLabel || c is MaterialTextBox)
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
                if (c is System.Windows.Forms.TextBox || c is System.Windows.Forms.ComboBox || c is RichTextBox)
                    c.BackColor = Color.White;
                else if (c is Label lbl && lbl.ForeColor != Color.White)
                    lbl.ForeColor = Color.Black;
                if (c.HasChildren)
                    SetInputBackColorRecursive(c);
            }
        }

        #endregion

        #region Loading Overlay

        private void SetupLoadingOverlay()
        {
            _spinTimer = new System.Windows.Forms.Timer { Interval = 50 };
            _spinTimer.Tick += (s, e) =>
            {
                _spinAngle = (_spinAngle + 30) % 360;
                _loadingOverlay?.Invalidate();
            };

            _loadingOverlay = new LoadingOverlayPanel
            {
                Visible = false,
                Size = new Size(170, 130),
                BackColor = Color.White,
            };
            _loadingOverlay.GetAngle = () => _spinAngle;
            Controls.Add(_loadingOverlay);
            _loadingOverlay.BringToFront();
        }

        private void ShowLoading()
        {
            // Center the spinner card over the form's client area
            _loadingOverlay.Location = new Point(
                (ClientSize.Width - _loadingOverlay.Width) / 2,
                (ClientSize.Height - _loadingOverlay.Height) / 2);
            _spinAngle = 0;
            _loadingOverlay.Visible = true;
            _loadingOverlay.BringToFront();
            _spinTimer.Start();
            Enabled = false;          // freeze all controls; spinner panel still paints via WM_PAINT
            UseWaitCursor = true;
        }

        private void HideLoading()
        {
            _spinTimer.Stop();
            _loadingOverlay.Visible = false;
            Enabled = true;
            UseWaitCursor = false;
        }

        #endregion

        #region Form Load

        private async Task LoadTapData()
        {
            //var tapData = await _transformerRepository.GetVoltageRatioBySerialNoAsync(10);
            //CTData = await _masterDataService.GetDropdownValuesAsync("TransformerType");
            //PTData = await _masterDataService.GetDropdownValuesAsync("TransformerType");

            //if (tapData.Count(t => t.VolVariation == "0") == 2)
            //{
            //    _dtTemp = tapData.Where(t => t.TapNo != "0" && t.VolVariation == "0")
            //        .Select(t => new { t.TapNo }).ToDataTable();
            //}
            //else
            //{
            //    _dtTemp = tapData.Where(t => t.VolVariation == "0")
            //        .Select(t => new { t.TapNo }).ToDataTable();
            //}
        }

        private void InitializeTab2Combos()
        {
            // cmbWinding: individual windings + combined pairs (for simultaneous measurement)
            var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
            cmbWinding.Items.Clear();
            if (!string.IsNullOrWhiteSpace(wdg1)) cmbWinding.Items.Add(wdg1);
            if (!string.IsNullOrWhiteSpace(wdg2)) cmbWinding.Items.Add(wdg2);
            if (!string.IsNullOrWhiteSpace(wdg3)) cmbWinding.Items.Add(wdg3);
            if (!string.IsNullOrWhiteSpace(wdg1) && !string.IsNullOrWhiteSpace(wdg2))
                cmbWinding.Items.Add(wdg1 + "/" + wdg2);
            if (!string.IsNullOrWhiteSpace(wdg1) && !string.IsNullOrWhiteSpace(wdg3))
                cmbWinding.Items.Add(wdg1 + "/" + wdg3);
            // No default selection here — cmbWinding must stay unselected until the user
            // picks a winding or RestoreTab2SelectionAsync() restores a saved one. That empty
            // state is what the Tab-2/Tab-3 switch guard uses to detect "shutdown not done yet".

            // cmbPhase: 1 / 2 / 3 (or just 1 for single-phase)
            cmbPhase.Items.Clear();
            cmbPhase.Items.Add("1");
            if (Phase == "Three")
            {
                cmbPhase.Items.Add("2");
                cmbPhase.Items.Add("3");
            }
            if (cmbPhase.Items.Count > 0) cmbPhase.SelectedIndex = 0;

            // CmbCurrent / CmbResCh1 / CmbResCH2: resistance meter current level selections
            string[] currentLevels = { "100mA", "200mA", "500mA", "1A", "2A", "5A", "10A", "25A", "50A", "100A", "200A" };
            if (CmbCurrent.Items.Count == 0)
                CmbCurrent.Items.AddRange(currentLevels.Cast<object>().ToArray());
            if (CmbResCh1.Items.Count == 0)
                CmbResCh1.Items.AddRange(currentLevels.Cast<object>().ToArray());
            if (CmbResCH2.Items.Count == 0)
                CmbResCH2.Items.AddRange(currentLevels.Cast<object>().ToArray());

            // cmbHVConnection / cmbLVConnection: winding connection types
            string[] connectionTypes = { "Ph - Ph", "Ph - N" };
            if (cmbHVConnection.Items.Count == 0)
                cmbHVConnection.Items.AddRange(connectionTypes.Cast<object>().ToArray());
            if (cmbLVConnection.Items.Count == 0)
                cmbLVConnection.Items.AddRange(connectionTypes.Cast<object>().ToArray());

            // PnlRated: rated voltage / current display for dry-type transformers
            if (Drytype && _transformerTest != null)
            {
                PopulateSingleValueCombo(Cmbratedvtg1d, _transformerTest.PrimaryVoltage.ToString("G"));
                PopulateSingleValueCombo(Cmbratedvtg2d, _transformerTest.SecondaryVoltage.ToString("G"));
                PopulateSingleValueCombo(Cmbratedcurr1d, _transformerTest.PrimaryCurrent.ToString("G"));
                PopulateSingleValueCombo(Cmbratedcurr2d, _transformerTest.SecondaryCurrent.ToString("G"));
            }
        }

        private static void PopulateSingleValueCombo(System.Windows.Forms.ComboBox combo, string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "0") return;
            combo.Items.Clear();
            combo.Items.Add(value);
            combo.SelectedIndex = 0;
        }
        #endregion

        #region Helper Methods
        private async Task DefineRecord()
        {
            if (_transformerTest == null) return;
            Drytype = _coolingValue is "AN" or "ANAN" or "ANAF";
            Phase = _transformerTest.Phase == 1 ? "Single" : "Three";

            if (_transformerTest.Frequency > 0)
            {
                var freqStr = await _masterDataService.GetMasterValueById(Convert.ToInt32(_transformerTest.Frequency));
                _designFrequency = double.TryParse(freqStr, out var parsedFreq) ? parsedFreq : 50;
            }

            Txtfreq.Text = _designFrequency.ToString("F2");
        }

        private void Alignment_Sequence()
        {
            // Layout handled by MaterialSkin / Designer — no manual repositioning needed.
        }

        private async Task LoadTransformerTestAsync()
        {
            _transformerTest = await _transformerRepository.GetByIdAsync(GlobalState.BulkMainID);
            if (_transformerTest != null)
            {
                _refStdValue = await _masterDataService.GetMasterValueById(_transformerTest.ReferenceStandard);
                _coolingValue = await _masterDataService.GetMasterValueById(_transformerTest.Cooling);
                _windingPrimaryValue = await _masterDataService.GetMasterValueById(_transformerTest.WindingPrimary);
                _windingSecondaryValue = await _masterDataService.GetMasterValueById(_transformerTest.WindingSecondary);
                _windingMaterialValue = await _masterDataService.GetMasterValueById(_transformerTest.WindingMaterial);
                _tap = await _masterDataService.GetMasterValueById(_transformerTest.TapChanger);
                _pt = await _masterDataService.GetMasterValueById(_transformerTest.PTRatio);
                _ct = await _masterDataService.GetMasterValueById(_transformerTest.CTRatio);
                var wrt = await FetchWrtForTrtAsync(GlobalState.LotId);

                if (wrt != null)
                {
                    // Decide milli-ohm per winding (usually only LV is milli-ohm).
                    // Same rule as TransformerTestingForm: unit id == UnitType.milliOhms (117).
                    // The old check was master text .Contains("m"), but "Ohms" itself contains
                    // an "m", so an Ohms winding (e.g. HV) was wrongly treated as milli-ohm.
                    async Task<string> ResolveUnitAsync(int? unitId)
                    {
                        if (!unitId.HasValue) return "Ohms";
                        if (unitId.Value == (int)UnitType.milliOhms) return "milliOhms";
                        string txt = (await _masterDataService.GetMasterValueById(unitId.Value) ?? "").Trim();
                        // Fallback on text: "milli Ohms", "mOhms", "mΩ" start with lowercase m;
                        // "Ohms" / "Ω" do not, and "MΩ" (mega) is upper-case.
                        return txt.StartsWith("m", StringComparison.Ordinal) ? "milliOhms" : "Ohms";
                    }
                    _windingLvUnit = await ResolveUnitAsync(wrt.LV_Unit);
                    _windingHvUnit = await ResolveUnitAsync(wrt.HV_Unit);
                }
                DefineRecord();
            }
            await DefineRecord();
        }

        private (string wdg1, string wdg2, string wdg3) GetWindingDescriptions()
        {
            if (_transformerTest == null) return (string.Empty, string.Empty, string.Empty);
            string wdg1 = !string.IsNullOrWhiteSpace(_windingPrimaryValue) ? _windingPrimaryValue : nameof(WindingType.HV);
            string wdg2 = !string.IsNullOrWhiteSpace(_windingSecondaryValue) ? _windingSecondaryValue : nameof(WindingType.LV);
            return (wdg1, wdg2, string.Empty);
        }

        // Returns all valid short-circuit winding options for the given supply winding.
        // Mirrors the logic in cmbSupply_SelectedIndexChanged so it can be called without UI events.
        private List<string> GetShortCircuitOptions(string supply)
        {
            var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
            var options = new List<string>();

            if (supply == wdg1)
            {
                if (!string.IsNullOrWhiteSpace(wdg2)) options.Add(wdg2);
                if (!string.IsNullOrWhiteSpace(wdg3) && wdg3 != "-")
                {
                    options.Add(wdg3);
                    options.Add(wdg2 + "+" + wdg3);
                }
            }
            else if (supply == wdg2)
            {
                if (!string.IsNullOrWhiteSpace(wdg1)) options.Add(wdg1);
                if (!string.IsNullOrWhiteSpace(wdg3) && wdg3 != "-")
                {
                    options.Add(wdg3);
                    options.Add(wdg2 + "+" + wdg3);
                }
            }
            else if (supply == wdg3)
            {
                if (!string.IsNullOrWhiteSpace(wdg1)) options.Add(wdg1);
                if (!string.IsNullOrWhiteSpace(wdg2)) options.Add(wdg2);
                if (!string.IsNullOrWhiteSpace(wdg3) && wdg3 != "-")
                    options.Add(wdg2 + "+" + wdg3);
            }

            if (_transformerTest?.Type == 13) options.Add("Winding Resistance");
            return options;
        }

        // Fills cmbShortCircuit: all secondary winding options from master data first,
        // then compound options (e.g. "LV+TV") computed for the given supply, then selects selectValue.
        private void FillShortCircuitCombo(string supply, string selectValue)
        {
            cmbShortCircuit.Items.Clear();

            // Base winding options from master list
            foreach (var item in _secondaryWdgList)
                if (!string.IsNullOrWhiteSpace(item.Value))
                    cmbShortCircuit.Items.Add(item.Value);

            // Computed/compound options not already present
            foreach (var opt in GetShortCircuitOptions(supply))
                if (!cmbShortCircuit.Items.Contains(opt))
                    cmbShortCircuit.Items.Add(opt);

            // Select default
            if (!string.IsNullOrWhiteSpace(selectValue) && cmbShortCircuit.Items.Contains(selectValue))
                cmbShortCircuit.Text = selectValue;
            else if (cmbShortCircuit.Items.Count > 0)
                cmbShortCircuit.SelectedIndex = 0;

            // Fill CmbShort (rated voltage) based on selected winding
            var (wdg1sc, wdg2sc, wdg3sc) = GetWindingDescriptions();
            CmbShort.Items.Clear();
            CmbShort.Enabled = (cmbShortCircuit.Text?.Length ?? 0) <= 3;
            if (cmbShortCircuit.Text == wdg1sc)
            {
                if (_transformerTest?.PrimaryVoltage > 0)
                    CmbShort.Items.Add(_transformerTest.PrimaryVoltage.ToString());
            }
            else if (cmbShortCircuit.Text == wdg2sc)
            {
                if (_transformerTest?.SecondaryVoltage > 0)
                    CmbShort.Items.Add(_transformerTest.SecondaryVoltage.ToString());
            }
            else if (!string.IsNullOrEmpty(wdg3sc) && cmbShortCircuit.Text == wdg3sc)
            {
                if (_transformerTest?.PrimaryVoltage > 0)
                    CmbShort.Items.Add(_transformerTest.PrimaryVoltage.ToString());
            }
            if (CmbShort.Items.Count > 0)
                CmbShort.SelectedIndex = 0;
        }

        // Generates cmbKey items from every Supply × ShortCircuit × Cooling combination.
        // Must be called after cmbCooling.Items is populated (call FillCoolingCombo first).
        private void GenerateCmbKeyItems()
        {
            var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
            var supplies = new List<string>();
            if (!string.IsNullOrWhiteSpace(wdg1)) supplies.Add(wdg1);
            if (!string.IsNullOrWhiteSpace(wdg2)) supplies.Add(wdg2);
            if (!string.IsNullOrWhiteSpace(wdg3) && wdg3 != "-") supplies.Add(wdg3);

            var coolingItems = cmbCooling.Items.Cast<object>()
                .Select(x => x?.ToString() ?? "")
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            cmbKey.Items.Clear();
            foreach (var supply in supplies)
            {
                foreach (var sc in GetShortCircuitOptions(supply))
                {
                    foreach (var cooling in coolingItems)
                    {
                        if (Drytype)
                        {
                            cmbKey.Items.Add($"{supply}/{sc}/{cooling}/NL");
                            cmbKey.Items.Add($"{supply}/{sc}/{cooling}/LL");
                        }
                        else
                        {
                            cmbKey.Items.Add($"{supply}/{sc}/{cooling}");
                        }
                    }
                }
            }
        }

        // Returns the default key built from the TransformerTest's primary winding, secondary winding, and cooling.
        private string GetDefaultKey()
        {
            var (wdg1, wdg2, _) = GetWindingDescriptions();
            string supply = !string.IsNullOrWhiteSpace(wdg1) ? wdg1 : string.Empty;
            string sc = GetShortCircuitOptions(supply).FirstOrDefault()
                     ?? (!string.IsNullOrWhiteSpace(wdg2) ? wdg2 : string.Empty);
            string cooling = cmbCooling.Items.Count > 0
                ? cmbCooling.Items[0]?.ToString() ?? string.Empty
                : string.Empty;
            string key = $"{supply}/{sc}/{cooling}";
            if (Drytype) key += "/NL";
            return key;
        }

        private async Task LoadCmbKeyAsync() => await PopulateCmbKeyAsync();

        private async Task PopulateCmbKeyAsync(string? selectedKey = null)
        {
            var tests = (await _temperatureRiseTestRepository.GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1))
                .OrderBy(x => x.TestKey)
                .ToList();

            cmbKey.Items.Clear();
            foreach (var test in tests)
                cmbKey.Items.Add(test.TestKey);

            bool hasMultiple = cmbKey.Items.Count > 1;
            cmbKey.Visible = hasMultiple;
            label19.Visible = hasMultiple;

            if (hasMultiple)
            {
                if (!string.IsNullOrWhiteSpace(selectedKey) && cmbKey.Items.Contains(selectedKey))
                    cmbKey.SelectedItem = selectedKey;
                else
                    cmbKey.SelectedIndex = selectedKey == null ? 1 : 0;
            }
        }

        /// <summary>
        /// Fully populates all Tab-1 form fields from a saved TRT record.
        /// Called on serial-number selection (existing data) and on cmbKey change.
        /// </summary>
        private async Task PopulateFromExistingTrtAsync(TemperatureRiseTest header)
        {
            _intervalFlag = true;

            // Suppress events for the entire population to avoid cascading resets.
            // Without this, PopulateFromTransformerTestAsync fires cmbSupply_SelectedIndexChanged
            // (which overwrites SC) and cmbCooling_SelectedIndexChanged (which may abort early).
            _boolFormLoad = false;

            // Transformer-level defaults first (winding names, rated values, etc.)
            await PopulateFromTransformerTestAsync();

            // Override supply / SC / cooling from the saved header
            cmbSupply.Text = header.SupplyWinding;
            FillShortCircuitCombo(header.SupplyWinding, header.ShortCircuitWinding);
            cmbCooling.Items.Clear();
            FillCoolingCombo();
            cmbCooling.Text = header.CoolingType;
            _boolFormLoad = true;
            _selectedShortCircuit = header.ShortCircuitWinding;
            cmbTap.Text = header.TapPosition;

            if (header.RatedCurrent > 0)
                cmbRatedCurrent.Text = header.RatedCurrent.ToString("G");

            Txttemp1.Text = Drytype
                ? header.WindingRiseLimit.ToString("G")
                : header.TopOilRiseLimit.ToString("G");
            if (!Drytype)
                Txttemp2.Text = header.WindingRiseLimit.ToString("G");

            if (header.NoLoadLoss > 0)
                Txtnll.Text = header.NoLoadLoss.ToString("G");
            else
            {
                var nll = await FetchNllForTrtAsync();
                if (nll?.Losses > 0)
                    Txtnll.Text = nll.Losses.Value.ToString("G");
            }

            if (header.LoadLoss > 0)
                Txtll.Text = header.LoadLoss.ToString("G");
            else
            {
                var ll = await FetchLlForTrtAsync();
                if (ll?.LL2At75 > 0)
                    Txtll.Text = ll.LL2At75.Value.ToString("G");
            }

            if (header.TotalLoss > 0) TxtTotalLoss.Text = header.TotalLoss.ToString("G");

            if (!string.IsNullOrWhiteSpace(header.PTRatio)) CmbPTR.Text = header.PTRatio;
            if (!string.IsNullOrWhiteSpace(header.CTRatio)) CmbCTR.Text = header.CTRatio;
            if (header.Frequency > 0) Txtfreq.Text = header.Frequency.ToString("F2");

            CmbHSfact.Text = header.HotSpotFactor > 0 ? header.HotSpotFactor.ToString("G") : "1.3";
            CmbWType.Text = !string.IsNullOrWhiteSpace(header.WiringType) ? header.WiringType : "3P4W";
            txtival.Text = header.TestInterval > 0 ? header.TestInterval.ToString() : "30";
            txtCooler.Text = header.CoolerCount > 0 ? header.CoolerCount.ToString() : "1";

            if (Drytype)
                comboBox1.Text = header.TestKey?.Contains("NL") == true ? "NL" : "LL";

            if (header.TestDate != default)
                dtpDate.Value = header.TestDate;

            if (!string.IsNullOrEmpty(header.SelectedWinding))
                CmbWind.Text = header.SelectedWinding;
            if (!string.IsNullOrEmpty(header.SelectedPhase))
            {
                Opt1.Checked = header.SelectedPhase == Opt1.Text;
                Opt2.Checked = header.SelectedPhase == Opt2.Text;
                Opt3.Checked = header.SelectedPhase == Opt3.Text;
            }
            chkTestPassed.Checked = header.TestPassed;
            chkAccCriteria.Checked = header.AcceptanceCheck;
            txtAcceptance.Text = header.AcceptanceCriteria ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(header.ReferenceStandard))
            {
                TxtNote4.Text = header.ReferenceStandard;
                CmbRefStanderd.SelectedValue = header.ReferenceStandard;
            }
            // Page editing panels
            if (header.EditPageNumbers)
            {
                panel4.Visible = true;
                pnlEditPageNo2.Visible = true;
                pnlEditPageNo3.Visible = true;
                ChkEditPage.Checked = true;
                TxtStartPageNo.Text = header.StartPageNumber > 0 ? header.StartPageNumber.ToString() : "4";
                TxtTotalPageNo.Text = header.TotalPageNumbers ?? string.Empty;
                chkEditPage2.Checked = true;
                txtStartPageNo2.Text = "5";
                txtTotalPageNo2.Text = string.Empty;
                chkEditPage3.Checked = true;
                txtStartPageNo3.Text = "7";
                txtTotalPageNo3.Text = string.Empty;
            }
            else
            {
                panel4.Visible = false;
                pnlEditPageNo2.Visible = false;
                pnlEditPageNo3.Visible = false;
                ChkEditPage.Checked = false;
                chkEditPage2.Checked = false;
                chkEditPage3.Checked = false;
            }

            // Column visibility based on type and cooler count
            ApplyColumnVisibility();
            if (!Drytype)
                ApplyCoolerColumnVisibility(header.CoolerCount, header.HasNoCooler);

            // Load grid readings
            var readings = (await _temperatureRiseTestRepository.GetReadingsByTestIdAsync(header.Id)).ToList();
            PopulateGrid(readings, header);

            // Populate shutdown/downrated winding selector
            CmbWind.Items.Clear();
            CmbWind.Items.Add(cmbSupply.Text);
            if (!string.IsNullOrEmpty(cmbShortCircuit.Text) && cmbShortCircuit.Text.Contains("+"))
                foreach (var p in cmbShortCircuit.Text.Split('+'))
                    CmbWind.Items.Add(p.Trim());
            if (!string.IsNullOrEmpty(cmbShortCircuit.Text))
                CmbWind.Items.Add(cmbShortCircuit.Text);
            if (!string.IsNullOrEmpty(cmbSupply.Text) && !string.IsNullOrEmpty(cmbShortCircuit.Text))
                CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text);
        }

        /// <summary>
        /// Resets Tab-1 to a blank form populated only from TransformerTest defaults.
        /// Called on serial-number selection when no TRT record exists yet.
        /// </summary>
        private async Task SetFreshFormDefaultsAsync()
        {
            _intervalFlag = false;

            // Suppress events: PopulateFromTransformerTestAsync may fire supply/cooling events
            // that cascade into "Select Short Circuit first" guards if SC isn't set yet.
            _boolFormLoad = false;
            await PopulateFromTransformerTestAsync();

            // Explicitly fill SC and cooling — don't rely on the supply event chain,
            // which won't fire when supply text is already set to the same value.
            var (wdg1, _, _) = GetWindingDescriptions();
            if (string.IsNullOrWhiteSpace(cmbSupply.Text))
                cmbSupply.Text = wdg1;
            string defaultSc = GetShortCircuitOptions(cmbSupply.Text).FirstOrDefault() ?? "";
            FillShortCircuitCombo(cmbSupply.Text, defaultSc);
            cmbCooling.Items.Clear();
            FillCoolingCombo();
            if (cmbCooling.Items.Count > 0)
                cmbCooling.SelectedIndex = 0;

            _boolFormLoad = true;
            _selectedShortCircuit = cmbShortCircuit.Text;

            dgTrt.Rows.Clear();

            panel4.Visible = false;
            pnlEditPageNo2.Visible = false;
            pnlEditPageNo3.Visible = false;
            ChkEditPage.Checked = false;
            chkEditPage2.Checked = false;
            chkEditPage3.Checked = false;

            if (Drytype) comboBox1.Text = "NL";
        }
        #endregion

        #region Button Click
        private void BtnBack1_Click(object sender, EventArgs e)
        {
            try
            {
                Timer1.Enabled = false;
                Timer2.Enabled = false;
                Timer4.Enabled = false;

                if (isEdit)
                {
                    var ans = MessageBox.Show("Please save the test again before leaving.",
                        "TTP", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (ans == DialogResult.No)
                    {
                        this.Hide();
                        this.Close();
                    }
                    // Yes = stay on form; either way, do not proceed further
                    return;
                }

                string lastListItem = list.Count > 0 ? list[list.Count - 1]?.ToString() ?? "" : "";
                if (lastListItem != "Save" && lastListItem != "FrmLoad")
                {
                    if (BtnSave1.Enabled)
                    {
                        var ans = MessageBox.Show("Do you want to save Data?",
                            "TTP", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (ans == DialogResult.Yes)
                        {
                            BtnSave1_Click(sender, e);
                            if (isError) return;
                        }
                    }
                }

                if (pa != null)
                {
                    if (pa.MSComm1.IsOpen) { pa.MSComm1.Close(); pa.MSComm1.Dispose(); }
                    pa = null;
                }
                this.Hide();
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnBack1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnNew1_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnNew1_Click");
                await BtnNew1_Click_Async();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnNew1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }
        private async void BtnDelete1_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnDelete1_Click");

                string serialNo = GlobalState.SerialNo1 ?? string.Empty;
                string key = cmbKey.Text.Trim();

                if (string.IsNullOrWhiteSpace(serialNo) || string.IsNullOrWhiteSpace(key))
                {
                    MessageBox.Show("No test selected to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show(
                    $"Delete all data for test key '{key}' (Serial: {serialNo})?\nThis cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                // Delete EF-managed records (cascade removes readings, resistance measurements,
                // temperature determinations and their readings automatically)
                var tests = (await _temperatureRiseTestRepository
                    .GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, serialNo))
                    .Where(t => string.Equals(t.TestKey, key, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var t in tests)
                    await _temperatureRiseTestRepository.DeleteAsync(t.Id);

                // Delete legacy tables not managed by EF
                string Esc(string v) => v.Replace("'", "''");
                string sn = Esc(serialNo);
                string lk = Esc(key);

                int mainId = GlobalState.BulkMainID;
                int lotId = GlobalState.LotId;

                ExecSql($"DELETE FROM temp_trt_header WHERE MainId={mainId} AND LotId={lotId} AND trsrno='{sn}' AND ll_key='{lk}'");
                ExecSql($"DELETE FROM temp_trt_det    WHERE MainId={mainId} AND LotId={lotId} AND trsrno='{sn}' AND workno='{lk}'");
                ExecSql($"DELETE FROM trt_image       WHERE MainId={mainId} AND LotId={lotId} AND trsrno='{sn}' AND llkey='{lk}'");
                ExecSql($"DELETE FROM trt_details_for_Report WHERE MainId={mainId} AND LotId={lotId} AND srno='{sn}' AND llkey='{lk}'");

                if (Drytype)
                {
                    ExecSql($"DELETE FROM trt_cool_curve WHERE MainId={mainId} AND LotId={lotId} AND trsrno='{sn}' AND ll_key='{lk}'");
                }
                else
                {
                    string supp = Esc(cmbSupply.Text.Trim());
                    string shrt = Esc(cmbShortCircuit.Text.Trim());
                    string cool = Esc(cmbCooling.Text.Trim());
                    ExecSql($"DELETE FROM trt_cool_curve WHERE MainId={mainId} AND LotId={lotId} AND trsrno='{sn}' AND supp='{supp}' AND short='{shrt}' AND cool_type='{cool}'");
                }

                MessageBox.Show("Record deleted successfully.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset controls as if starting new
                await BtnNew1_Click_Async();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnDelete1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        // Shared async reset logic called by BtnNew1_Click and BtnDelete1_Click
        private async Task BtnNew1_Click_Async()
        {
            CmbWind.Enabled = true;
            cmbKey.Text = "";
            //cmbKey.Visible = false;
            //label19.Visible = false;
            CmbShort.Text = "";
            cmbSupply.Text = "";
            cmbShortCircuit.Text = "";
            cmbTap.Text = "";
            cmbCooling.Text = "";

            dgTrt.RowCount = 0;

            Txtnll.Text = "";
            Txtll.Text = "";
            cmbRatedCurrent.Text = "";
            CmbPTR.Text = "";
            CmbCTR.Text = "";

            CmbShort.Items.Clear();
            cmbShortCircuit.Items.Clear();
            CmbHSfact.Text = "";

            if (Drytype)
                BtnShutDown.Enabled = true;
            else
                BtnShutDown.Visible = false;
            BtnShutDown.Enabled = true;

            rowidentifier = "B";
            FlagNew = true;

            var ptData = (await _masterDataService.GetDropdownValuesAsync("PTRatio")).ToList();
            if (!ptData.Any(p => p.Value == "17.32"))
                ptData.Add(new Dropdown { Id = 0, Value = "17.32" });
            if (ptData.Any())
            {
                CmbPTR.DataSource = ptData;
                CmbPTR.ValueMember = "Id";
                CmbPTR.DisplayMember = "Value";
                if (_transformerTest?.PTRatio > 0)
                    CmbPTR.SelectedValue = _pt;
                else
                    CmbPTR.SelectedIndex = 0;
            }
            SelectCTRatioFromStaticList();

            ChkCooler.Checked = false;
            chkauto.Checked = false;

            Txtfreq.Text = _designFrequency.ToString("F2") ?? "";
            txtival.Text = "30";
            txtCooler.Text = "";
            txtCooler.Visible = false;
        }

        /// <summary>
        /// CmbCTR uses the static Items list from the designer (5/5, 10/5, 20/5, 40/5) — it must
        /// NOT be bound to master data, which would replace that list with every CT ratio.
        /// Selects the transformer's design CT ratio if it is in the list, otherwise shows it as
        /// text; with no design value it selects the first static item.
        /// </summary>
        private void SelectCTRatioFromStaticList()
        {
            string ct = (_ct?.ToString() ?? string.Empty).Trim();

            if (!string.IsNullOrEmpty(ct) && _transformerTest?.CTRatio > 0)
            {
                int idx = CmbCTR.FindStringExact(ct);
                if (idx >= 0)
                    CmbCTR.SelectedIndex = idx;
                else
                    CmbCTR.Text = ct;
            }
            else if (CmbCTR.Items.Count > 0)
            {
                CmbCTR.SelectedIndex = 0;
            }
        }

        private bool RequireCustomerSelected()
        {
            if (cmbSerialNumber.SelectedIndex < 0 || string.IsNullOrWhiteSpace(GlobalState.SerialNo1))
            {
                MessageBox.Show("Please select Transformer, Lot and Serial Number first.",
                    "Customer Not Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void BtnSave1_Click(object sender, EventArgs e)
        {
            await SaveTab1Async();
        }

        private async Task SaveTab1Async()
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                isError = false;

                if (!ValidateSave(out var validationMessage))
                {
                    MessageBox.Show(validationMessage, "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    isError = true;
                    return;
                }

                string testKey = BuildTestKey();
                if (string.IsNullOrWhiteSpace(testKey))
                {
                    MessageBox.Show("Please enter a valid test key or select a valid supply / short circuit / cooling combination.", "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    isError = true;
                    return;
                }

                var existingTests = (await _temperatureRiseTestRepository.GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1))
                    .OrderBy(x => x.TestKey)
                    .ToList();

                var existingTest = existingTests
                    .FirstOrDefault(x => string.Equals(x.TestKey, testKey, StringComparison.OrdinalIgnoreCase));

                if (existingTest != null)
                {
                    existingTest.TestDate = DateTime.Now;
                    MapFormToHeader(existingTest);

                    await RemoveExistingReadingsAsync(existingTest.Id);
                    foreach (DataGridViewRow row in dgTrt.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        var reading = CreateReadingFromRow(row);
                        if (string.IsNullOrWhiteSpace(reading.ReadingTime) && reading.PowerKW == 0 && reading.AverageVoltage == 0 && reading.AverageCurrent == 0)
                            continue;

                        reading.TemperatureRiseTestId = existingTest.Id;
                        await _temperatureRiseTestRepository.AddReadingAsync(reading);
                    }

                    await _temperatureRiseTestRepository.UpdateAsync(existingTest);
                }
                else
                {
                    var newTest = new TemperatureRiseTest
                    {
                        TransformerTestId = GlobalState.BulkMainID,
                        TestDate = DateTime.Now,
                        TestKey = testKey
                    };

                    MapFormToHeader(newTest);

                    foreach (DataGridViewRow row in dgTrt.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        var reading = CreateReadingFromRow(row);
                        if (string.IsNullOrWhiteSpace(reading.ReadingTime) && reading.PowerKW == 0 && reading.AverageVoltage == 0 && reading.AverageCurrent == 0)
                            continue;

                        newTest.TestReadings.Add(reading);
                    }

                    await _temperatureRiseTestRepository.AddAsync(newTest);
                }

                await RefreshTestKeysAsync(testKey);
                await SaveTrtHeaderAsync();
                await UpsertReportTempTablesAsync();

                MessageBox.Show("Temperature rise test saved successfully.", "Save Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                list.Add("Save");
                isEdit = false;
                FlagNew = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.SaveTab1Async", ex);
                var detail = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Unable to save temperature rise test. {detail}", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isError = true;
            }
        }

        private bool ValidateSave(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (GlobalState.BulkMainID <= 0)
            {
                errorMessage = "Invalid transformer reference. Please open the temperature rise test from a valid transformer record.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbSupply.Text))
            {
                errorMessage = "Please select a supply winding.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbShortCircuit.Text))
            {
                errorMessage = "Please select a short circuit winding.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbCooling.Text))
            {
                errorMessage = "Please select a cooling type.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbRatedCurrent.Text))
            {
                errorMessage = "Please enter rated current.";
                return false;
            }

            if (!int.TryParse(txtival.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var interval) || interval <= 0)
            {
                errorMessage = "Please enter a valid interval in minutes.";
                return false;
            }

            if (!decimal.TryParse(Txtnll.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
            {
                errorMessage = "Please enter a valid no-load loss value.";
                return false;
            }

            if (!decimal.TryParse(Txtll.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
            {
                errorMessage = "Please enter a valid load loss value.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Txttemp1.Text) || string.IsNullOrWhiteSpace(Txttemp2.Text))
            {
                errorMessage = "Please enter the temperature rise limits.";
                return false;
            }

            if (!dgTrt.Rows.Cast<DataGridViewRow>().Any(row => !row.IsNewRow && !string.IsNullOrWhiteSpace(row.Cells[(int)ColumnIndex.Hour_0].Value?.ToString())))
            {
                errorMessage = "Please enter at least one reading row with a timestamp.";
                return false;
            }

            return true;
        }

        private string BuildTestKey()
        {
            if (!string.IsNullOrWhiteSpace(cmbKey.Text))
                return cmbKey.Text.Trim();

            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(cmbSupply.Text))
                parts.Add(cmbSupply.Text.Trim());
            if (!string.IsNullOrWhiteSpace(cmbShortCircuit.Text))
                parts.Add(cmbShortCircuit.Text.Trim());
            if (!string.IsNullOrWhiteSpace(cmbCooling.Text))
                parts.Add(cmbCooling.Text.Trim());
            if (Drytype && !string.IsNullOrWhiteSpace(comboBox1.Text))
                parts.Add(comboBox1.Text.Trim());

            return string.Join("/", parts);
        }

        private void MapFormToHeader(TemperatureRiseTest header)
        {
            header.TestKey = BuildTestKey();
            header.LotId = GlobalState.LotId;
            header.SerialNumber = GlobalState.SerialNo1 ?? string.Empty;
            header.SupplyWinding = cmbSupply.Text.Trim();
            header.ShortCircuitWinding = cmbShortCircuit.Text.Trim();
            header.CoolingType = cmbCooling.Text.Trim();
            header.RatedCurrent = ParseDecimal(cmbRatedCurrent.Text);
            header.TapPosition = cmbTap.Text.Trim();
            header.TopOilRiseLimit = ParseDecimal(Txttemp1.Text);
            header.WindingRiseLimit = ParseDecimal(Txttemp2.Text);
            //header.HotSpotRiseLimit = ParseDecimal(TxtCB.Text);   // TxtCB hidden — defaults to 0
            header.NoLoadLoss = ParseDecimal(Txtnll.Text);
            header.LoadLoss = ParseDecimal(Txtll.Text);
            header.TotalLoss = header.NoLoadLoss + header.LoadLoss;
            header.PTRatio = CmbPTR.Text.Trim();
            header.CTRatio = CmbCTR.Text.Trim();
            header.Frequency = ParseDecimal(Txtfreq.Text);
            header.HotSpotFactor = ParseDecimal(CmbHSfact.Text);
            header.WiringType = CmbWType.Text.Trim();
            header.TestInterval = int.TryParse(txtival.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var interval) ? interval : 30;
            header.CoolerCount = int.TryParse(txtCooler.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var coolers) ? coolers : 1;
            header.HasT4Sensor = true;                  // chkt4 removed — t4 is always captured now
            //header.UsePowerAnalyzer = ChkPa.Checked;  // ChkPa hidden — defaults to false
            //header.Use2WattMeter = Chk2watt.Checked;  // Chk2watt hidden — defaults to false
            //header.HasWaterCooling = chkWater.Checked; // chkWater hidden — defaults to false
            //header.HasNoCooler = ChkNoCooler.Checked; // ChkNoCooler hidden — defaults to false
            header.HasNoCooler = false;
            header.SelectedPhase = Opt1.Checked ? Opt1.Text
                                   : Opt2.Checked ? Opt2.Text
                                   : Opt3.Checked ? Opt3.Text
                                   : string.Empty;
            header.SelectedWinding = CmbWind.Text.Trim();
            header.TestPassed = chkTestPassed.Checked;
            header.AcceptanceCheck = chkAccCriteria.Checked;
            header.AcceptanceCriteria = txtAcceptance.Text.Trim();
            header.ReferenceStandard = TxtNote4.Text.Trim();
            header.Unit = "Ohms";
        }

        private TemperatureRiseTestReading CreateReadingFromRow(DataGridViewRow row)
        {
            return new TemperatureRiseTestReading
            {
                ReadingTime = ParseText(row.Cells[(int)ColumnIndex.Hour_0].Value?.ToString()),
                ReadingType = row.Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "C",
                PowerKW = ParseDecimal(row.Cells[(int)ColumnIndex.KW_1].Value?.ToString()),
                AverageVoltage = ParseDecimal(row.Cells[(int)ColumnIndex.AVGKV_2].Value?.ToString()),
                AverageCurrent = ParseDecimal(row.Cells[(int)ColumnIndex.AVGA_3].Value?.ToString()),
                // Both "D" (shutdown) and "C" (downrated) rows store a text label in AVGA_3
                // instead of a numeric current (e.g. "HV/LV Winding Shut Down Phase 2" or
                // "Current reduced to rated current 140.00").  Save the raw text so
                // PopulateGrid / DgTrt_RowPostPaint can restore the merged-cell display on reload.
                WindingLabel = decimal.TryParse(
                        row.Cells[(int)ColumnIndex.AVGA_3].Value?.ToString(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out _)
                    ? null
                    : row.Cells[(int)ColumnIndex.AVGA_3].Value?.ToString(),
                Temperature1 = ParseDecimal(row.Cells[(int)ColumnIndex.t1_4].Value?.ToString()),
                Temperature2 = ParseDecimal(row.Cells[(int)ColumnIndex.t2_5].Value?.ToString()),
                Temperature3 = ParseDecimal(row.Cells[(int)ColumnIndex.t3_6].Value?.ToString()),
                Temperature4 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.t4_7].Value?.ToString()),
                AverageTemperature = ParseDecimal(row.Cells[(int)ColumnIndex.tAvg_8].Value?.ToString()),
                CoolerInletTemp1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.IL1_9].Value?.ToString()),
                CoolerOutletTemp1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.IO1_10].Value?.ToString()),
                CoolerInletTemp2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.IL2_11].Value?.ToString()),
                CoolerOutletTemp2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.IO2_12].Value?.ToString()),
                CoolerInletTemp3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.IL3_12_1].Value?.ToString()),
                CoolerOutletTemp3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.IO3_12_2].Value?.ToString()),
                TopOilTemperature = ParseDecimal(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString()),
                TopOilTemperature2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.TopOil2_13_54].Value?.ToString()),
                TopOilTemperature3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.TopOil3_13_55].Value?.ToString()),
                AverageTopOilTemperature = ParseNullableDecimal(row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString()),
                TopOilRise = ParseDecimal(row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value?.ToString()),
                // OTI / WTI gauge readings (wo1..wo7 in VB trt_detail)
                OtiReading1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.OT1_15].Value?.ToString()),
                WtiReading1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI1_16].Value?.ToString()),
                WtiReading2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI2_17].Value?.ToString()),
                WtiReading3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI3_18].Value?.ToString()),
                WtiReading4 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI4_19].Value?.ToString()),
                WtiReading5 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI5_20].Value?.ToString()),
                WtiReading6 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI6_21].Value?.ToString()),
                // Vrms + CT + W wattmeter (enum now correct: WTI6_21=26, Vrms_21=27)
                Vrms = ParseNullableDecimal(row.Cells[(int)ColumnIndex.Vrms_21].Value?.ToString()),
                Ct1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.ct1_22].Value?.ToString()),
                Ct2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.ct2_23].Value?.ToString()),
                Ct3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.ct3_24].Value?.ToString()),
                W1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.w1_25].Value?.ToString()),
                W2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.w2_26].Value?.ToString()),
                W3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.w3_27].Value?.ToString()),
                // OFWF water-flow temps
                WaterInletTemp1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WI1_50].Value?.ToString()),
                WaterOutletTemp1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WO1_51].Value?.ToString()),
                WaterInletTemp2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WI2_52].Value?.ToString()),
                WaterOutletTemp2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WO2_53].Value?.ToString()),
            };
        }

        private async Task RemoveExistingReadingsAsync(int temperatureRiseTestId)
        {
            var existingReadings = await _temperatureRiseTestRepository.GetReadingsByTestIdAsync(temperatureRiseTestId);
            foreach (var reading in existingReadings)
            {
                await _temperatureRiseTestRepository.DeleteReadingAsync(reading.Id);
            }
        }

        private async Task RefreshTestKeysAsync(string selectedKey) => await PopulateCmbKeyAsync(selectedKey);

        // Returns the WR record to use for TRT:
        // - TapChanger == NONE → first record (no tap filter)
        // - TapChanger active  → record with the highest Tap for this serial
        private async Task<WindingResistanceTest?> FetchWrtForTrtAsync(int lotId)
        {
            bool hasTapChanger = !string.IsNullOrEmpty(_tap) && _tap != "NONE";
            if (hasTapChanger)
            {
                var all = await _windingResistanceTestRepository.GetAllBySerialAsync(
                    GlobalState.BulkMainID, lotId, GlobalState.SerialNo1 ?? "");
                return all.Where(x => x.Tap != null && x.Tap != "-")
                          .OrderByDescending(x => { int.TryParse(x.Tap, out int t); return t; })
                          .FirstOrDefault()
                       ?? all.OrderByDescending(x => x.Id).FirstOrDefault();
            }
            return await _windingResistanceTestRepository.GetByCompositeKeyAsync(
                GlobalState.BulkMainID, lotId, GlobalState.SerialNo1 ?? "");
        }

        // Returns the NLL record to use for TRT:
        // - TapChanger == NONE → latest record (no tap filter)
        // - TapChanger active  → record with the highest TapNo for this serial
        private async Task<NoLoadLossTest?> FetchNllForTrtAsync()
        {
            bool hasTapChanger = !string.IsNullOrEmpty(_tap) && _tap != "NONE";
            if (hasTapChanger)
            {
                var all = await _noLoadLossTestRepository.GetByTransformerTestNLLAsync(
                    GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1 ?? "");
                return all.Where(x => x.TapNo.HasValue)
                          .OrderByDescending(x => x.TapNo)
                          .FirstOrDefault()
                       ?? all.OrderByDescending(x => x.Id).FirstOrDefault();
            }
            return await _noLoadLossTestRepository.GetForTrtAsync(
                GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1 ?? "");
        }

        // Returns the LL record to use for TRT:
        // - TapChanger == NONE → 100% record (no tap filter)
        // - TapChanger active  → 100% record with the highest Tap for this serial
        private async Task<LoadLossTest?> FetchLlForTrtAsync()
        {
            bool hasTapChanger = !string.IsNullOrEmpty(_tap) && _tap != "NONE";
            if (hasTapChanger)
            {
                var all = await _loadLossTestRepository.GetAllBySerialAsync(
                    GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1 ?? "");
                return all.Where(x => x.Percentage50_100 == 1 && x.Tap.HasValue)
                          .OrderByDescending(x => x.Tap)
                          .FirstOrDefault()
                       ?? all.Where(x => x.Percentage50_100 == 1)
                             .OrderByDescending(x => x.Id)
                             .FirstOrDefault();
            }
            return await _loadLossTestRepository.GetAt100PercentAsync(
                GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1 ?? "");
        }

        private static decimal ParseDecimal(string? value)
        {
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;
            if (decimal.TryParse(value, out result))
                return result;
            return 0m;
        }

        private static decimal? ParseNullableDecimal(string? value)
        {
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;
            if (decimal.TryParse(value, out result))
                return result;
            return null;
        }

        private static string ParseText(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
        }

        private async void BtnLog1_Click(object sender, EventArgs e)
        {
            if (!RequireCustomerSelected()) return;

            try
            {
                Timer1.Enabled = false;

                if (tempScan != null)
                {
                    tempScan = null;
                }

                if (pa != null)
                {
                    // Guarded like every other pa.tmctl.Finish(0) call in this file (see
                    // Timer1_Tick). This is a real call into the Yokogawa native driver — if a
                    // tick's own pa.GetDataTRT() faulted earlier and left `pa` non-null (Timer1_Tick's
                    // cleanup that nulls it out never ran because the exception skipped past it),
                    // Finish(0) here throws on the same broken connection. Previously that threw
                    // BEFORE BtnAcquire1.Enabled/BtnLog1.Enabled were reset below, permanently
                    // stranding Acquire disabled and Log enabled.
                    try { pa?.tmctl?.Finish(0); } catch { }
                    pa = null;
                }

                counter = 0;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnLog1_Click", ex);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Always restore button state, even if something above threw — this is the
                // "Stop" action, so the user must be able to re-Acquire afterward regardless.
                BtnAcquire1.Enabled = true;
                BtnLog1.Enabled = false;
            }
        }

        private async void BtnAcquire1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                // list.Add("BtnAcquire1_Click"); -- list not initialised in current arch; commented

                // funInstID -- VB module function; not in current architecture
                //_tempId = funInstID("TS,RM");
                // _paId   = funInstID("PA");

                if (string.IsNullOrEmpty(Txttemp1.Text) || string.IsNullOrEmpty(Txttemp2.Text))
                {
                    MessageBox.Show("Please Enter The Guranteed Values");
                    SSTab1.SelectedIndex = 2;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtival.Text) || txtival.Text.Length == 0)
                {
                    MessageBox.Show("Please Enter the Interval");
                    txtival.Focus();
                    return;
                }

                SelChannel();

                if (txtival.Text.Length > 0)
                    Timer1.Interval = (int)(double.Parse(txtival.Text) * 60000);

                BtnAcquire1.Enabled = false;
                FlagAcquire = true;
                BtnLog1.Enabled = true;

                if (_paInstrument != null)
                {
                    string port = _paInstrument.ConnectionString ?? string.Empty;
                    string instName = _paInstrument.InstrumentName ?? string.Empty;
                    string instId = _paInstrument.Id.ToString();

                    string strcon = UtilityClass.GetConfig("ConnectionString");
                    var con2 = new Microsoft.Data.SqlClient.SqlConnection(strcon);
                    tempScan = new TempScanRadix(con2);
                    if (port == "Ethernet")
                    {
                        bool pingOk = false;
                        int pingRetry = 0;
                    pingRetry:
                        try
                        {
                            pingOk = new System.Net.NetworkInformation.Ping()
                                .Send(instId, 1000)?.Status ==
                                System.Net.NetworkInformation.IPStatus.Success;
                        }
                        catch { pingOk = false; }

                        if (pingOk)
                        {
                            tempScan = new Communication.TempScanRadix(con2);
                            SetupPowerAnalyser(instName, con2);
                            _paTickCount = 0;
                            Timer1_Tick(sender, e);
                            Timer1.Enabled = true;
                        }
                        else
                        {
                            if (pingRetry <= 4)
                            {
                                pingRetry++;
                                goto pingRetry;
                            }
                            else
                            {
                                MessageBox.Show("Please check the LAN Connection",
                                    "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        // tempscan = new Communication.TempScanRadix(con2);
                        SetupPowerAnalyser(instName, con2);
                        _paTickCount = 0;
                        Timer1_Tick(sender, e);
                        Timer1.Enabled = true;
                    }
                }

                // ChkExtTopOilRise/ChkThirdTopOil hidden — AvgTopOil column always hidden
                //if (ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked)
                //    dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = true;
                //else
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnAcquire1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ Extracted helper: configure Power Analyser / Serial port by instrument name ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
        private void SetupPowerAnalyser(string instName, Microsoft.Data.SqlClient.SqlConnection con2)
        {
            pa = new PowerAnalyser(con2);
            double ptr = PtrCtrTRT(CmbPTR.Text);
            double ctr = PtrCtrTRT(CmbCTR.Text);

            switch (instName)
            {
                case "Yokogawa":
                    BtnAcquire1.Enabled = false;
                    Thread.Sleep(350);
                    pa.senddata($"INPUT:SCALING:VT:ALL {ptr}");
                    Thread.Sleep(350);
                    pa.senddata($"INPUT:SCALING:CT:ALL {ctr}");
                    Thread.Sleep(350);
                    break;
            }
        }

        private static double PtrCtrTRT(string ratioText)
        {
            if (string.IsNullOrWhiteSpace(ratioText)) return 1;
            var parts = ratioText.Split('/');
            if (parts.Length == 2 &&
                double.TryParse(parts[0], out double num) &&
                double.TryParse(parts[1], out double den) && den != 0)
                return num / den;
            return double.TryParse(ratioText, out double val) ? val : 1;
        }

        private void SelChannel()
        {
            try
            {
                bool isAnType = _coolingValue is "AN" or "ANAN" or "ANAF";

                string sql;
                if (isAnType)
                {
                    if (_trtnl && Drytype)
                        sql = "SELECT * FROM chanel WHERE test='NLL'";
                    else if (!_trtnl && Drytype)
                        sql = "SELECT * FROM chanel WHERE test='LL'";
                    else
                        return;
                }
                else
                {
                    sql = "SELECT * FROM chanel WHERE test IS NULL OR test=''";
                }

                // Fetch raw DataTable — stored globally so Timer1_Tick can read channel assignments
                _dtChannel = QueryDataTable(sql);
                if (_dtChannel == null || _dtChannel.Rows.Count == 0) return;

                string Col(string name) => _dtChannel.Rows[0][name] == DBNull.Value
                    ? string.Empty
                    : _dtChannel.Rows[0][name]?.ToString() ?? string.Empty;

                // Cmbch10–Cmbch15 and Cmbch13 were not migrated to C# designer;
                // _dtChannel carries all columns so Timer1_Tick still has full CH1–CH15 data.
                if (isAnType && _trtnl && Drytype)          // NLL branch
                {
                    Cmbch1.Text = Col("CH1");
                    Cmbch2.Text = Col("CH2");
                    Cmbch3.Text = Col("CH3");
                    // Cmbch13 not in C# designer — VB: DtChannel.Rows(0)(3) → Cmbch13
                }
                else if (isAnType && !_trtnl && Drytype)    // LL branch
                {
                    Cmbch1.Text = Col("CH1");
                    Cmbch2.Text = Col("CH2");
                    Cmbch3.Text = Col("CH3");
                    // Cmbch13 not in C# designer — VB: DtChannel.Rows(0)(3) → Cmbch13
                    Cmbch4.Text = Col("CH4");
                    Cmbch6.Text = Col("CH6");
                }
                else                                         // standard oil / default branch
                {
                    Cmbch1.Text = Col("CH1");
                    Cmbch2.Text = Col("CH2");
                    Cmbch3.Text = Col("CH3");
                    Cmbch4.Text = Col("CH4");
                    Cmbch5.Text = Col("CH5");
                    Cmbch6.Text = Col("CH6");
                    Cmbch7.Text = Col("CH7");
                    Cmbch8.Text = Col("CH8");
                    Cmbch9.Text = Col("CH9");
                    // Cmbch10–Cmbch15 not in C# designer
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.SelChannel", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                double V1 = 0, V2 = 0, V3 = 0, C1 = 0, C2 = 0, C3 = 0, W1 = 0, W2 = 0, W3 = 0;
                string VarCh1 = "0", VarCh2 = "0", VarCh3 = "0", VarCh4 = "0", VarCh5 = "0";
                string VarCh6 = "0", VarCh7 = "0", VarCh8 = "0", VarCh9 = "0", VarCh10 = "0";
                string VarCh11 = "0", VarCh12 = "0", VarCh13 = "0", VarCh14 = "0", VarCh15 = "0";
                string VarCh16 = "0";

                if (_tempId != 9 && _tempId != 52)
                    tempScan?.tempscan();

                Thread.Sleep(250);

                string instName = _paInstrument?.InstrumentName ?? string.Empty;

                if (instName == "Veer")
                {
                    int veerCount = 0;
                VeerReAcquire:
                    // SerialPort1.Write(bytes, 0, bytes.Length); -- SerialPort1 not in current arch
                    // veerdata = SerialPort1.ReadExisting();
                    if (!string.IsNullOrEmpty(veerdata))
                    {
                        int sIdx = veerdata.IndexOf('S', StringComparison.OrdinalIgnoreCase);
                        if (sIdx >= 0) veerdata = veerdata.Substring(sIdx);
                        if (veerdata.Length > 343)
                        {
                            V1 = double.TryParse(veerdata.Substring(9, 9).Trim(), out var _v1) ? _v1 : 0;
                            V2 = double.TryParse(veerdata.Substring(22, 9).Trim(), out var _v2) ? _v2 : 0;
                            V3 = double.TryParse(veerdata.Substring(35, 9).Trim(), out var _v3) ? _v3 : 0;
                            C1 = double.TryParse(veerdata.Substring(61, 9).Trim(), out var _c1) ? _c1 : 0;
                            C2 = double.TryParse(veerdata.Substring(74, 9).Trim(), out var _c2) ? _c2 : 0;
                            C3 = double.TryParse(veerdata.Substring(87, 9).Trim(), out var _c3) ? _c3 : 0;
                            W1 = double.TryParse(veerdata.Substring(113, 11).Trim(), out var _w1) ? _w1 : 0;
                            W2 = double.TryParse(veerdata.Substring(128, 11).Trim(), out var _w2) ? _w2 : 0;
                            W3 = double.TryParse(veerdata.Substring(143, 11).Trim(), out var _w3) ? _w3 : 0;
                            frequency = double.TryParse(veerdata.Substring(341, 2).Trim(), out var _fr) ? _fr : 0;
                        }

                        int instId = _paInstrument?.Id ?? 0;

                        if (instId != 0)
                        {
                            // Delete + insert scanner record via ScannerService
                            var scannerRecord = new TblScanner
                            {
                                InstrumentID = instId,
                                TimeStamp = DateTime.Now,
                                Ch1 = V1,
                                Ch2 = V2,
                                Ch3 = V3,
                                Ch4 = C1,
                                Ch5 = C2,
                                Ch6 = C3,
                                Ch7 = W1,
                                Ch8 = W2,
                                Ch9 = W3,
                                Ch10 = frequency
                            };
                            // _scannerService.UpdateAsync(scannerRecord); -- inject ScannerService if needed
                        }
                    }
                    else
                    {
                        if (veerCount <= 10) { veerCount++; goto VeerReAcquire; }
                        // else all remain 0
                    }
                }
                else
                {
                    // _paTickCount == 0 : first call from BtnAcquire — pa already set up by SetupPowerAnalyser (PT/CT scaling sent once)
                    // _paTickCount  > 0 : subsequent timer ticks — reconnect fresh, instrument retains PT/CT scaling in memory
                    if (_paTickCount > 0)
                    {
                        try { pa?.tmctl?.Finish(0); } catch { }
                        pa = null;

                        string strcon = UtilityClass.GetConfig("ConnectionString");
                        var con2 = new Microsoft.Data.SqlClient.SqlConnection(strcon);
                        pa = new PowerAnalyser(con2);
                    }

                    if (pa == null) return;
                    // Application.DoEvents() calls removed here: they pumped the Windows message
                    // queue mid-tick, letting a queued combo/tab-change click run re-entrantly
                    // while this tick was still building the row (e.g. dgTrt.RowCount = 0 /
                    // dgTrt.Rows.Clear() racing the row this tick was about to write to) — the
                    // likely cause of the intermittent ArgumentOutOfRangeException on dgTrt.Rows[
                    // row].Cells[...] below. The UI simply won't repaint for this tick's ~1s of
                    // hardware I/O now, same as it already didn't during the Thread.Sleep(250) above.
                    pa.GetDataTRT();
                    if (!double.TryParse(pa.C1TRT, out double _c1)) _c1 = 0;
                    if (!double.TryParse(pa.C2TRT, out double _c2)) _c2 = 0;
                    if (!double.TryParse(pa.C3TRT, out double _c3)) _c3 = 0;
                    C1 = _c1; C2 = _c2; C3 = _c3;
                    if (!double.TryParse(pa.V1TRT, out double _v1)) _v1 = 0;
                    if (!double.TryParse(pa.V2TRT, out double _v2)) _v2 = 0;
                    if (!double.TryParse(pa.V3TRT, out double _v3)) _v3 = 0;
                    if (!double.TryParse(pa.W1TRT, out double _w1)) _w1 = 0;
                    if (!double.TryParse(pa.W2TRT, out double _w2)) _w2 = 0;
                    if (!double.TryParse(pa.W3TRT, out double _w3)) _w3 = 0;
                    if (RatingUnit == "MVA")
                    {
                        V1 = _v1 / 1000;
                        V2 = _v2 / 1000;
                        V3 = _v3 / 1000;
                        W1 = _w1 / 1000;
                        W2 = _w2 / 1000;
                        W3 = _w3 / 1000;
                    }
                    else
                    {
                        V1 = _v1;
                        V2 = _v2;
                        V3 = _v3;
                        W1 = _w1;
                        W2 = _w2;
                        W3 = _w3;
                    }
                    // Disconnect after reading — next tick will reconnect fresh
                    try { pa?.tmctl?.Finish(0); } catch { }
                    pa = null;
                    _paTickCount++;
                }

                GetDataCnt = 0;
                bool PTCT = _ctPanel?.PtrCtrPA == 1;

                if (_tempId == 46 || _tempId == 56)
                {
                    // Application.DoEvents() removed — see note above; same re-entrancy hazard.
                    if (tempScan == null)
                    {
                        // tempScan = new TempScanRadix(port, con1);
                        tempScan?.tempscan();
                    }
                    // TextBox1.Text = tempScan?.TempWord;
                    if (_dtChannel?.Rows.Count > 0)
                    {
                        VarCh1 = ChannelTemperature(_dtChannel.Rows[0]["CH1"].ToString());
                        VarCh2 = ChannelTemperature(_dtChannel.Rows[0]["CH1"].ToString());  // VB: CH1 repeated
                        VarCh3 = ChannelTemperature(_dtChannel.Rows[0]["CH2"].ToString());
                        VarCh4 = ChannelTemperature(_dtChannel.Rows[0]["CH3"].ToString());
                        VarCh5 = ChannelTemperature(_dtChannel.Rows[0]["CH4"].ToString());
                        VarCh6 = ChannelTemperature(_dtChannel.Rows[0]["CH5"].ToString());
                        VarCh7 = ChannelTemperature(_dtChannel.Rows[0]["CH6"].ToString());
                        VarCh8 = ChannelTemperature(_dtChannel.Rows[0]["CH7"].ToString());
                        VarCh9 = ChannelTemperature(_dtChannel.Rows[0]["CH8"].ToString());
                        VarCh10 = ChannelTemperature(_dtChannel.Rows[0]["CH9"].ToString());
                        VarCh11 = ChannelTemperature(_dtChannel.Rows[0]["CH10"].ToString());
                        VarCh12 = ChannelTemperature(_dtChannel.Rows[0]["CH11"].ToString());
                        VarCh13 = ChannelTemperature(_dtChannel.Rows[0]["CH13"].ToString());
                        VarCh14 = ChannelTemperature(_dtChannel.Rows[0]["CH14"].ToString());
                        VarCh15 = ChannelTemperature(_dtChannel.Rows[0]["CH15"].ToString());
                    }
                }
                else if (_tempId == 9)   // Radix RS-485
                {
                    VarCh1 = ReadRS485Channel(_dtChannel, 0, 1, 3);
                    VarCh2 = ReadRS485Channel(_dtChannel, 1, 1, 3);
                    VarCh3 = ReadRS485Channel(_dtChannel, 2, 1, 3);
                    VarCh4 = ReadRS485Channel(_dtChannel, 3, 1, 3);
                    VarCh5 = ReadRS485Channel(_dtChannel, 4, 1, 3);
                    VarCh6 = ReadRS485Channel(_dtChannel, 5, 1, 3);
                    VarCh7 = ReadRS485Channel(_dtChannel, 6, 1, 3);
                    VarCh8 = ReadRS485Channel(_dtChannel, 7, 1, 3);
                    VarCh9 = ReadRS485Channel(_dtChannel, 8, 1, 3);
                    VarCh10 = ReadRS485Channel(_dtChannel, 9, 1, 3);
                    VarCh11 = ReadRS485Channel(_dtChannel, 10, 1, 3);
                    VarCh12 = ReadRS485Channel(_dtChannel, 11, 1, 3);
                    VarCh13 = ReadRS485Channel(_dtChannel, 12, 1, 3);
                    VarCh14 = ReadRS485Channel(_dtChannel, 13, 1, 3);
                    VarCh15 = ReadRS485Channel(_dtChannel, 14, 1, 3);
                    VarCh16 = ReadRS485Channel(_dtChannel, 15, 1, 3);
                }
                else if (_tempId == 52)  // Massibus RS-485
                {
                    VarCh1 = ReadRS485Channel(_dtChannel, 0, 1, 4);
                    VarCh2 = ReadRS485Channel(_dtChannel, 1, 1, 4);
                    VarCh3 = ReadRS485Channel(_dtChannel, 2, 1, 4);
                    VarCh4 = ReadRS485Channel(_dtChannel, 3, 1, 4);
                    VarCh5 = ReadRS485Channel(_dtChannel, 4, 1, 4);
                    VarCh6 = ReadRS485Channel(_dtChannel, 5, 1, 4);
                    VarCh7 = ReadRS485Channel(_dtChannel, 6, 1, 4);
                    VarCh8 = ReadRS485Channel(_dtChannel, 7, 1, 4);
                    VarCh9 = ReadRS485Channel(_dtChannel, 8, 1, 4);
                    VarCh10 = ReadRS485Channel(_dtChannel, 9, 1, 4);
                    VarCh11 = ReadRS485Channel(_dtChannel, 10, 1, 4);
                    VarCh12 = ReadRS485Channel(_dtChannel, 11, 1, 4);
                    VarCh13 = ReadRS485Channel(_dtChannel, 12, 1, 4);
                    VarCh14 = ReadRS485Channel(_dtChannel, 13, 1, 4);
                    VarCh15 = ReadRS485Channel(_dtChannel, 14, 1, 4);
                    VarCh16 = ReadRS485Channel(_dtChannel, 15, 1, 4);
                }
                else  // PLC, RTD Module, or default
                {
                    if (_dtChannel?.Rows.Count > 0 && tempScan != null)
                    {
                        VarCh1 = GetScannerChannel(_dtChannel.Rows[0][2]?.ToString());
                        VarCh2 = GetScannerChannel(_dtChannel.Rows[0][3]?.ToString());
                        VarCh3 = GetScannerChannel(_dtChannel.Rows[0][4]?.ToString());
                        VarCh4 = GetScannerChannel(_dtChannel.Rows[0][5]?.ToString());
                        VarCh5 = GetScannerChannel(_dtChannel.Rows[0][6]?.ToString());
                        VarCh6 = GetScannerChannel(_dtChannel.Rows[0][7]?.ToString());
                        VarCh7 = GetScannerChannel(_dtChannel.Rows[0][8]?.ToString());
                        VarCh8 = GetScannerChannel(_dtChannel.Rows[0][9]?.ToString());
                        VarCh9 = GetScannerChannel(_dtChannel.Rows[0][10]?.ToString());
                        VarCh10 = GetScannerChannel(_dtChannel.Rows[0][11]?.ToString());
                        VarCh11 = GetScannerChannel(_dtChannel.Rows[0][12]?.ToString());
                        VarCh12 = GetScannerChannel(_dtChannel.Rows[0][13]?.ToString());

                        VarCh13 = _dtChannel.Rows[0][14] == DBNull.Value
                            ? "0"
                            : GetScannerChannel(_dtChannel.Rows[0][13]?.ToString());

                        VarCh14 = _dtChannel.Rows[0]["CH15"] == DBNull.Value
                            ? "0"
                            : GetScannerChannel(_dtChannel.Rows[0]["CH15"]?.ToString());

                        VarCh15 = _dtChannel.Rows[0][16] == DBNull.Value
                            ? "0"
                            : GetScannerChannel(_dtChannel.Rows[0][16]?.ToString());
                    }
                }

                // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ Populate grid row ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
                dgTrt.RowCount += 1;
                int row = dgTrt.RowCount - 1;
                dgTrt.Rows[row].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                if (rowidentifier == "D") rowidentifier = "C";

                dgTrt.Rows[row].Cells[(int)ColumnIndex.Hour_0].Value =
                    $"{DateTime.Now.Hour}:{DateTime.Now.Minute:00}";

                double ptr = double.TryParse(CmbPTR.Text, out var _ptr) ? _ptr : 1;
                double ctr = double.TryParse(CmbCTR.Text, out var _ctr) ? _ctr : 1;

                if (Phase == "Single")
                {
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.KW_1].Value = ((PTCT ? W1 : W1 * ptr * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.AVGKV_2].Value = ((PTCT ? V1 : V1 * ptr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.AVGA_3].Value = ((PTCT ? C1 : C1 * ctr) * MVAKVAval).ToString("0.00");
                }
                else
                {
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.KW_1].Value = ((PTCT ? (W1 + W2 + W3) : (W1 + W2 + W3) * ptr * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.AVGKV_2].Value = ((PTCT ? (V1 + V2 + V3) / 3 : (V1 + V2 + V3) / 3 * ptr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.AVGA_3].Value = ((PTCT ? (C1 + C2 + C3) / 3 : (C1 + C2 + C3) / 3 * ctr) * MVAKVAval).ToString("0.00");
                }

                dgTrt.Rows[row].Cells[(int)ColumnIndex.t1_4].Value = double.Parse(VarCh1).ToString("0.00");
                dgTrt.Rows[row].Cells[(int)ColumnIndex.t2_5].Value = double.Parse(VarCh2).ToString("0.00");
                dgTrt.Rows[row].Cells[(int)ColumnIndex.t3_6].Value = double.Parse(VarCh3).ToString("0.00");
                dgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.t3_6, row));

                if (Drytype)
                {
                    if (comboBox1.Text == "NL")
                    {
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOil_13].Value = double.Parse(VarCh4).ToString("0.00");
                        dgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.TOPOil_13, row));
                    }
                    else if (comboBox1.Text == "LL")
                    {
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.IL1_9].Value = double.Parse(VarCh4).ToString("0.00");
                        dgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.IL1_9, row));
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.IO1_10].Value = double.Parse(VarCh5).ToString("0.00");
                        dgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.IO1_10, row));
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.IL2_11].Value = double.Parse(VarCh6).ToString("0.00");
                        dgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.IL2_11, row));
                    }
                }
                else
                {
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.t4_7].Value = VarCh4;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IL1_9].Value = VarCh6;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IO1_10].Value = VarCh7;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IL2_11].Value = VarCh8;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IO2_12].Value = VarCh7;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOil_13].Value = VarCh5;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TopOil2_13_54].Value = VarCh14;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TopOil3_13_55].Value = VarCh15;

                    double t1 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t1_4].Value?.ToString(), out var _t1) ? _t1 : 0;
                    double t2 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t2_5].Value?.ToString(), out var _t2) ? _t2 : 0;
                    double t3 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t3_6].Value?.ToString(), out var _t3) ? _t3 : 0;
                    double t4 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t4_7].Value?.ToString(), out var _t4) ? _t4 : 0;

                    // chkt4 removed — t4 is always part of the average now
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.tAvg_8].Value = ((t1 + t2 + t3 + t4) / 4).ToString("#0.#0");

                    double topOil = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString(), out var _to) ? _to : 0;
                    double tAvg = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.tAvg_8].Value?.ToString(), out var _ta) ? _ta : 0;

                    // ChkExtTopOilRise/ChkThirdTopOil hidden — always use single top-oil
                    //if (ChkExtTopOilRise.Checked && ChkThirdTopOil.Checked)
                    //    dgTrt.Rows[row].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = ((topOil + topOil2 + topOil3) / 3).ToString("###0.#0");
                    //else if (ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked)
                    //    dgTrt.Rows[row].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = ((topOil + topOil2) / 2).ToString("###0.#0");
                    //else

                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOil - tAvg).ToString("##0.#0");

                    dgTrt.Rows[row].Cells[(int)ColumnIndex.Vrms_21].Value = ((PTCT ? (V1 + V2 + V3) / 3 : (V1 + V2 + V3) / 3 * ptr * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.ct1_22].Value = ((PTCT ? C1 : C1 * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.ct2_23].Value = ((PTCT ? C2 : C2 * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.ct3_24].Value = ((PTCT ? C3 : C3 * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.w1_25].Value = ((PTCT ? W1 : W1 * ptr * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.w2_26].Value = ((PTCT ? W2 : W2 * ptr * ctr) * MVAKVAval).ToString("0.00");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.w3_27].Value = ((PTCT ? W3 : W3 * ptr * ctr) * MVAKVAval).ToString("0.00");
                }

                // Auto-save without blocking success dialog — fire async save and continue
                _ = AutoSaveAsync();
                btnvisiblity();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.Timer1_Tick", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async Task AutoSaveAsync()
        {
            // Non-blocking: if a reload (LoadTab2DataAsync) or a previous auto-save is still
            // using the shared AppDbContext, skip this tick's save rather than queue behind it —
            // the next Timer1 tick will save the (by-then-current) grid contents anyway, and a
            // periodic background save has nothing to gain from stacking up.
            if (!await _dbOpGate.WaitAsync(0))
            {
                _logger.LogError("AutoSaveAsync: skipped — a prior DB operation was still running", null);
                return;
            }

            try
            {
                isError = false;

                if (!ValidateSave(out var validationMessage))
                {
                    _logger.LogError($"Timer auto-save validation failed: {validationMessage}", null);
                    isError = true;
                    return;
                }

                string testKey = BuildTestKey();
                if (string.IsNullOrWhiteSpace(testKey))
                {
                    isError = true;
                    return;
                }

                var existingTests = (await _temperatureRiseTestRepository.GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1))
                    .OrderBy(x => x.TestKey)
                    .ToList();

                var existingTest = existingTests
                    .FirstOrDefault(x => string.Equals(x.TestKey, testKey, StringComparison.OrdinalIgnoreCase));

                if (existingTest != null)
                {
                    existingTest.TestDate = DateTime.Now;
                    MapFormToHeader(existingTest);
                    await RemoveExistingReadingsAsync(existingTest.Id);
                    foreach (DataGridViewRow row in dgTrt.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var reading = CreateReadingFromRow(row);
                        if (string.IsNullOrWhiteSpace(reading.ReadingTime) && reading.PowerKW == 0
                            && reading.AverageVoltage == 0 && reading.AverageCurrent == 0) continue;
                        reading.TemperatureRiseTestId = existingTest.Id;
                        await _temperatureRiseTestRepository.AddReadingAsync(reading);
                    }
                    await _temperatureRiseTestRepository.UpdateAsync(existingTest);
                }
                else
                {
                    var newTest = new TemperatureRiseTest
                    {
                        TransformerTestId = GlobalState.BulkMainID,
                        TestDate = DateTime.Now,
                        TestKey = testKey
                    };
                    MapFormToHeader(newTest);
                    foreach (DataGridViewRow row in dgTrt.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var reading = CreateReadingFromRow(row);
                        if (string.IsNullOrWhiteSpace(reading.ReadingTime) && reading.PowerKW == 0
                            && reading.AverageVoltage == 0 && reading.AverageCurrent == 0) continue;
                        newTest.TestReadings.Add(reading);
                    }
                    await _temperatureRiseTestRepository.AddAsync(newTest);
                }

                await RefreshTestKeysAsync(testKey);
                list.Add("Save");
                isEdit = false;
                FlagNew = false;
                // No MessageBox — auto-save is silent
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.AutoSaveAsync", ex);
                isError = true;
            }
            finally
            {
                _dbOpGate.Release();
            }
        }

        public string ChannelTemperature(string chn)
        {
            if (tempScan == null) return "0";
            double val = chn switch
            {
                "CH1" => tempScan.GP_Temp1,
                "CH2" => tempScan.GP_Temp2,
                "CH3" => tempScan.GP_Temp3,
                "CH4" => tempScan.GP_Temp4,
                "CH5" => tempScan.GP_Temp5,
                "CH6" => tempScan.GP_Temp6,
                "CH7" => tempScan.GP_Temp7,
                "CH8" => tempScan.GP_Temp8,
                "CH9" => tempScan.GP_Temp9,
                "CH10" => tempScan.GP_Temp10,
                "CH11" => tempScan.GP_Temp11,
                "CH12" => tempScan.GP_Temp12,
                "CH13" => tempScan.GP_Temp13,
                "CH14" => tempScan.GP_Temp14,
                "CH15" => tempScan.GP_Temp15,
                "CH16" => tempScan.GP_Temp16,
                "CH17" => tempScan.GP_Temp17,
                "CH18" => tempScan.GP_Temp18,
                "CH19" => tempScan.GP_Temp19,
                "CH20" => tempScan.GP_Temp20,
                _ => tempScan.GP_Temp1
            };
            return val.ToString();
        }
        private string ReadRS485Channel(DataTable dtChannel, int colIndex, int slaveId, int funcCode)
        {
            if (dtChannel == null || dtChannel.Rows.Count == 0) return "0";
            var cell = dtChannel.Rows[0][colIndex];
            if (cell == DBNull.Value || string.IsNullOrEmpty(cell.ToString())) return "0";
            double addr = Convert.ToDouble(cell.ToString().Replace("CH", ""));
            // tempScan.TempScanRS485(slaveId, funcCode, addr, 1, "Decimal"); -- TempScanRS485 not in current arch
            // double val = Math.Round(tempScan.Ambtempr, 2); tempScan.Ambtempr = 0;
            // return val.ToString();
            return "0"; // placeholder until TempScanRS485 is ported
        }

        // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ Helper: map channel name to TempScanRadix property (RTD/PLC) ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
        private string GetScannerChannel(string? chName)
        {
            if (string.IsNullOrEmpty(chName) || tempScan == null) return "0";
            return chName switch
            {
                "CH1" => tempScan.Ch1,
                "CH2" => tempScan.Ch2,
                "CH3" => tempScan.Ch3,
                "CH4" => tempScan.Ch4,
                "CH5" => tempScan.Ch5,
                "CH6" => tempScan.Ch6,
                "CH7" => tempScan.Ch7,
                "CH8" => tempScan.Ch8,
                "CH9" => tempScan.Ch9,
                "CH10" => tempScan.Ch10,
                "CH11" => tempScan.Ch11,
                "CH12" => tempScan.Ch12,
                "CH13" => tempScan.Ch13,
                "CH14" => tempScan.Ch14,
                "CH15" => tempScan.Ch15,
                "CH16" => tempScan.Ch16,
                _ => "0"
            };
        }

        private void dgTrt_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!_boolFormLoad) return;

            try
            {
                var row = dgTrt.Rows[e.RowIndex];
                int col = e.ColumnIndex;

                bool PTCT = _ctPanel?.PtrCtrPA == 1;
                string cooling0 = cmbCooling.Text?.Split('/')[0] ?? "";
                string rc1 = _coolingValue?.Trim() ?? "";
                bool isDryAN = rc1 == "AN" || rc1 == "ANAN" || rc1 == "ANAF";

                // ── Block 1: columns that trigger tAvg recalculation ──────────────────
                bool triggersTAvg = col == (int)ColumnIndex.t1_4 || col == (int)ColumnIndex.t2_5
                                 || col == (int)ColumnIndex.t3_6 || col == (int)ColumnIndex.t4_7
                                 || col == (int)ColumnIndex.TOPOil_13 || col == (int)ColumnIndex.TopOil2_13_54
                                 || col == (int)ColumnIndex.TopOil3_13_55 || col == (int)ColumnIndex.IL1_9
                                 || col == (int)ColumnIndex.IO1_10 || col == (int)ColumnIndex.IL2_11
                                 || col == (int)ColumnIndex.WI1_50 || col == (int)ColumnIndex.AvgTopOil_13_56;

                if (triggersTAvg)
                {
                    double t1 = ParseDouble(row.Cells[(int)ColumnIndex.t1_4].Value?.ToString());
                    double t2 = ParseDouble(row.Cells[(int)ColumnIndex.t2_5].Value?.ToString());
                    double t3 = ParseDouble(row.Cells[(int)ColumnIndex.t3_6].Value?.ToString());
                    double t4 = ParseDouble(row.Cells[(int)ColumnIndex.t4_7].Value?.ToString());
                    // chkt4 removed — t4 is always part of the average now (VB: If chkt4.Visible Then /4 Else /3)
                    double avg = (t1 + t2 + t3 + t4) / 4.0;
                    row.Cells[(int)ColumnIndex.tAvg_8].Value = avg.ToString("#0.#0");

                    double topOil = ParseDouble(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                    double avgTopOil = ParseDouble(row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString());
                    double io2 = ParseDouble(row.Cells[(int)ColumnIndex.IO2_12].Value?.ToString());

                    // Dry-type LL: TopOilRise = (AvgTopOil + TopOil + IO2) / 3
                    if (Drytype && comboBox1.Text == "LL")
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value =
                            ((avgTopOil + topOil + io2) / 3.0).ToString("##0.#0");

                    // OFWF cooling: TopOilRise = TopOil - WaterInlet
                    if (cooling0 == "OFWF")
                    {
                        double wi1 = ParseDouble(row.Cells[(int)ColumnIndex.WI1_50].Value?.ToString());
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOil - wi1).ToString("##0.#0");
                    }
                }

                // ── Block 2: Dry-type AN — IL1_9 → IO2_12 = IL1 - tAvg ───────────────
                if (isDryAN && col == (int)ColumnIndex.IL1_9)
                {
                    double il1 = ParseDouble(row.Cells[(int)ColumnIndex.IL1_9].Value?.ToString());
                    double tAvg = ParseDouble(row.Cells[(int)ColumnIndex.tAvg_8].Value?.ToString());
                    double io2Val = il1 - tAvg;
                    row.Cells[(int)ColumnIndex.IO2_12].Value = io2Val.ToString("##0.#0");
                    if (Drytype && comboBox1.Text == "LL")
                    {
                        double topOilV = ParseDouble(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                        double avgTopOilV = ParseDouble(row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString());
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value =
                            ((avgTopOilV + topOilV + io2Val) / 3.0).ToString("##0.#0");
                    }
                }

                // ── Block 3: Dry-type AN — IO1_10 → TOPOil_13 = IO1 - tAvg ──────────
                if (isDryAN && col == (int)ColumnIndex.IO1_10)
                {
                    double io1 = ParseDouble(row.Cells[(int)ColumnIndex.IO1_10].Value?.ToString());
                    double tAvg = ParseDouble(row.Cells[(int)ColumnIndex.tAvg_8].Value?.ToString());
                    row.Cells[(int)ColumnIndex.TOPOil_13].Value = (io1 - tAvg).ToString("##0.#0");
                }

                // ── Block 4: Dry-type AN — IL2_11 / TOPOil_13 ─────────────────────────
                if (isDryAN && (col == (int)ColumnIndex.IL2_11 || col == (int)ColumnIndex.TOPOil_13))
                {
                    double tAvg = ParseDouble(row.Cells[(int)ColumnIndex.tAvg_8].Value?.ToString());
                    double topOilV = ParseDouble(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                    double il2 = ParseDouble(row.Cells[(int)ColumnIndex.IL2_11].Value?.ToString());
                    if (comboBox1.Text == "NL")
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOilV - tAvg).ToString("##0.#0");
                    else
                        row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = (il2 - tAvg).ToString("##0.#0");
                }

                // ── Block 5: Dry-type AN LL — final TOPOILRISE ────────────────────────
                if (isDryAN && Drytype && comboBox1.Text == "LL")
                {
                    double avgTopOilF = ParseDouble(row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString());
                    double topOilF = ParseDouble(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                    double io2F = ParseDouble(row.Cells[(int)ColumnIndex.IO2_12].Value?.ToString());
                    row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = Phase == "Single"
                        ? io2F.ToString("##0.#0")
                        : ((avgTopOilF + topOilF + io2F) / 3.0).ToString("##0.#0");
                }

                // ── Block 6: Vrms_21 → AVGKV_2 with PTR ratio ────────────────────────
                if (col == (int)ColumnIndex.Vrms_21)
                {
                    double vrms = ParseDouble(row.Cells[(int)ColumnIndex.Vrms_21].Value?.ToString());
                    double avgKV = PTCT ? vrms : vrms * PtrCtrTRT(CmbPTR.Text);
                    row.Cells[(int)ColumnIndex.AVGKV_2].Value = avgKV.ToString("###0.##0");
                }

                // ── Block 7: ct2_23/ct3_24/w1_25 → AVGA_3 with CTR ratio ─────────────
                if (col == (int)ColumnIndex.ct2_23 || col == (int)ColumnIndex.ct3_24 || col == (int)ColumnIndex.w1_25)
                {
                    double ct2 = ParseDouble(row.Cells[(int)ColumnIndex.ct2_23].Value?.ToString());
                    double ct3 = ParseDouble(row.Cells[(int)ColumnIndex.ct3_24].Value?.ToString());
                    double w1c = ParseDouble(row.Cells[(int)ColumnIndex.w1_25].Value?.ToString());
                    double ctr = PtrCtrTRT(CmbCTR.Text);
                    double avga = Phase == "Single"
                        ? (PTCT ? ct2 : ct2 * ctr)
                        : (PTCT ? (ct2 + ct3 + w1c) / 3.0 : (ct2 + ct3 + w1c) * ctr / 3.0);
                    row.Cells[(int)ColumnIndex.AVGA_3].Value = avga.ToString("###0.##0");

                    // Detect over-rated condition (VB: ByPassDownRated = True)
                    if (e.RowIndex >= 3)
                    {
                        if (double.TryParse(cmbRatedCurrent.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double ratedCurr)
                            && ratedCurr > 0 && avga / ratedCurr > 1)
                        {
                            ByPassDownRated = true;
                            BtnDownRated.Visible = true;
                        }
                    }
                }

                // ── Block 8: TOPOil/TopOil2/TopOil3 → AvgTopOil (multi-scanner) ──────
                // Must run BEFORE block 9 so AvgTopOil is fresh when TOPOILRISE is derived.
                if (col == (int)ColumnIndex.TOPOil_13 || col == (int)ColumnIndex.TopOil2_13_54
                                                       || col == (int)ColumnIndex.TopOil3_13_55)
                {
                    if (dgTrt.CurrentCell != null)
                    {
                        double topOil = ParseDouble(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                        double topOil2 = ParseDouble(row.Cells[(int)ColumnIndex.TopOil2_13_54].Value?.ToString());
                        double topOil3 = ParseDouble(row.Cells[(int)ColumnIndex.TopOil3_13_55].Value?.ToString());
                        double tAvg = ParseDouble(row.Cells[(int)ColumnIndex.tAvg_8].Value?.ToString());

                        // ChkExtTopOilRise/ChkThirdTopOil hidden — AvgTopOil always equals TopOil (VB: else branch)
                        row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = topOil.ToString("##0.#0");
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOil - tAvg).ToString("##0.#0");
                    }
                }

                // ── Block 9: IL2_11/TOPOil_13/WI1_50/AvgTopOil → TOPOILRISE_14 ───────
                if (col == (int)ColumnIndex.IL2_11 || col == (int)ColumnIndex.TOPOil_13
                    || col == (int)ColumnIndex.WI1_50 || col == (int)ColumnIndex.AvgTopOil_13_56)
                {
                    double tAvg = ParseDouble(row.Cells[(int)ColumnIndex.tAvg_8].Value?.ToString());
                    double topOil = ParseDouble(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                    double avgTopOil = ParseDouble(row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString());
                    double io2 = ParseDouble(row.Cells[(int)ColumnIndex.IO2_12].Value?.ToString());

                    if (Drytype && comboBox1.Text == "LL")
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value =
                            ((avgTopOil + topOil + io2) / 3.0).ToString("##0.#0");
                    else if (Drytype && comboBox1.Text == "NL")
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOil - tAvg).ToString("##0.#0");
                    else
                    {
                        row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (avgTopOil - tAvg).ToString("##0.#0");
                        // Multi-scanner block — ChkExtTopOilRise/ChkThirdTopOil hidden, skip
                        //string avgTopOilStr = row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString() ?? "";
                        //if ((ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked) && !string.IsNullOrEmpty(avgTopOilStr))
                        //    row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (avgTopOil - tAvg).ToString("##0.#0");
                    }
                }

                // ── Block 10: Watt columns → KW_1 ───────────────────────────────────────
                if (col == (int)ColumnIndex.w1_25 || col == (int)ColumnIndex.w2_26 || col == (int)ColumnIndex.w3_27)
                    RecalcKWFromWattmeters(row);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.dgTrt_CellEndEdit", ex);
            }
        }

        private void RecalcKWFromWattmeters(DataGridViewRow row)
        {
            double w1 = ParseDouble(row.Cells[(int)ColumnIndex.w1_25].Value?.ToString());
            double w2 = ParseDouble(row.Cells[(int)ColumnIndex.w2_26].Value?.ToString());
            double w3 = ParseDouble(row.Cells[(int)ColumnIndex.w3_27].Value?.ToString());
            double ptr = PtrCtrTRT(CmbPTR.Text);
            double ctr = PtrCtrTRT(CmbCTR.Text);
            bool PTCT = _ctPanel?.PtrCtrPA == 1;
            double divisor = RatingUnit == "KVA" ? 1000.0 : 1.0;
            double mult = PTCT ? 1.0 : ptr * ctr;

            // Chk2watt hidden — always use 3-watt-meter / single-phase formula
            //double watts = Chk2watt.Checked ? w1 + w2 : Phase == "Single" ? w1 + w3 : w1 + w2 + w3;
            double watts = Phase == "Single" ? w1 + w3 : w1 + w2 + w3;

            row.Cells[(int)ColumnIndex.KW_1].Value = (watts * mult / divisor).ToString("###0.##0");
        }

        private static double ParseDouble(string? value)
        {
            return double.TryParse(value, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var r) ? r : 0;
        }

        public void BtnAddRow1_Click()
        {
            try
            {
                list.Add("BtnAddRow1_Click");

                dgTrt.RowCount += 1;
                TimeSpan hours = new TimeSpan();
                TimeSpan interval = new TimeSpan();
                int number;

                if (dgTrt.Rows.Count > 1)
                {
                    if (!string.IsNullOrEmpty(txtival.Text))
                    {
                        var previousRowCell = dgTrt.Rows[dgTrt.Rows.Count - 2].Cells[(int)ColumnIndex.Hour_0].Value;

                        if (previousRowCell != null)
                        {
                            // Validate HH:mm format
                            if (previousRowCell.ToString().Split(':').Length <= 1)
                            {
                                MessageBox.Show("Please enter valid value for hours in (hh:mm) format");
                                dgTrt.RowCount -= 1;
                                return;
                            }

                            // Validate Interval is numeric
                            bool result = int.TryParse(txtival.Text, out number);
                            if (!result)
                            {
                                MessageBox.Show("Please enter valid value for Interval");
                                txtival.Focus();
                                dgTrt.RowCount -= 1;
                                return;
                            }

                            // Calculate next time increment
                            if (previousRowCell.ToString() != "")
                            {
                                string[] timeParts = previousRowCell.ToString().Split(':');
                                int hh = int.Parse(timeParts[0]);
                                int mm = int.Parse(timeParts[1]);

                                hours = TimeSpan.Parse($"{hh}:{mm}:00.00");
                                interval = TimeSpan.FromMinutes(double.Parse(txtival.Text));
                                hours = hours.Add(interval);

                                // Assign formatted time to the new row
                                dgTrt.Rows[dgTrt.Rows.Count - 1].Cells[(int)ColumnIndex.Hour_0].Value =
                                    $"{(int)hours.TotalHours}:{hours.Minutes:D2}";
                            }
                        }
                    }
                }

                dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                FlagShutdown = false;
                btnvisiblity();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnAddRow1_Click", ex);
            }
        }

        #endregion

        private void btnvisiblity()
        {
            try
            {
                if (dgTrt.RowCount > 0)
                {
                    // Accessing the last row and specific cell
                    var lastRowValue = dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value?.ToString();

                    if (lastRowValue == "B")
                    {
                        if (dgTrt.RowCount > 3)
                        {
                            if (TrafoType == "13")
                            {
                                // ---Added by neha on 28.03.2018
                                BtnDownRated.Visible = false;
                                BtnShutDown.Visible = true;
                            }
                            else
                            {
                                // ratedcap1 = _coolingValue (resolved Cooling master-data string)
                                // ratedcap2 is always "" per mapping
                                string ratedCap1 = _coolingValue;
                                string ratedCap2 = string.Empty;

                                // Check if cooling type is AN-family (air-natural, no forced cooling)
                                bool isAnType = (ratedCap1 == "AN" || ratedCap1 == "ANAN" || ratedCap1 == "ANAF" ||
                                                 ratedCap2 == "AN" || ratedCap2 == "ANAN" || ratedCap2 == "ANAF");

                                if (isAnType)
                                {
                                    // ---Added by neha on 28.03.2018
                                    BtnDownRated.Visible = false;
                                    BtnShutDown.Visible = true;

                                    if (Drytype)
                                    {
                                        BtnShutDown.Enabled = true;
                                    }
                                }
                                else
                                {
                                    BtnDownRated.Visible = true;
                                    BtnShutDown.Visible = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        BtnDownRated.Visible = false;
                        BtnShutDown.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.btnvisiblity", ex);
            }
        }

        #region ComboBox Chain Events

        private void cmbSupply_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_boolFormLoad) return;

            try
            {
                var (wdg1, wdg2, wdg3) = GetWindingDescriptions();

                if (_transformerTest?.Winding == 3 && cmbSupply.Text == wdg3)
                {
                    MessageBox.Show("This combination is not possible for unloaded tertiary.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbSupply.Text = wdg1;
                    return;
                }

                cmbSuppVolt.Visible = false;

                bool hasSecondVoltage = _transformerTest?.PrimaryTwo != null && _transformerTest.PrimaryVoltage > 0;
                if (cmbSupply.Text == wdg1 && hasSecondVoltage)
                {
                    cmbSuppVolt.Items.Clear();
                    cmbSuppVolt.Items.Add(_transformerTest!.PrimaryVoltage.ToString());
                    cmbSuppVolt.SelectedIndex = 0;
                }

                string defaultSc = GetShortCircuitOptions(cmbSupply.Text).FirstOrDefault() ?? "";
                FillShortCircuitCombo(cmbSupply.Text, defaultSc);

                if (cmbCooling.Items.Count > 0)
                    cmbCooling.SelectedIndex = 0;
                //cmbCooling.Text = string.Empty;
                if (CmbShort.Items.Count > 0)
                    CmbShort.SelectedIndex = 0;
                //CmbShort.Text = string.Empty;
                cmbRatedCurrent.Text = _transformerTest.PrimaryCurrent.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbSupply_SelectedIndexChanged", ex);
            }
        }

        private void cmbShortCircuit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_boolFormLoad) return;

            try
            {
                var (wdg1, wdg2, wdg3) = GetWindingDescriptions();

                // Warn if unloaded tertiary selected as short-circuit winding
                if (!string.IsNullOrEmpty(wdg3)
                    && (cmbShortCircuit.Text == wdg3 || (cmbShortCircuit.Text?.Contains(wdg3) ?? false)))
                {
                    MessageBox.Show("This combination is not possible for unloaded tertiary.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _cmbShortFilled = false;
                    cmbShortCircuit.SelectedIndex = 0;
                    return;
                }

                _cmbTapFilled = false;
                CmbShort.Items.Clear();
                CmbShort.Enabled = true;
                if ((cmbShortCircuit.Text?.Length ?? 0) > 3)
                    CmbShort.Enabled = false;

                if (cmbShortCircuit.Text == wdg1)
                {
                    if (_transformerTest?.PrimaryVoltage > 0)
                        CmbShort.Items.Add(_transformerTest.PrimaryVoltage.ToString());
                    // rated_vol_p2 → no separate field; skip secondary tap on primary winding
                }
                else if (cmbShortCircuit.Text == wdg2)
                {
                    if (_transformerTest?.SecondaryVoltage > 0)
                        CmbShort.Items.Add(_transformerTest.SecondaryVoltage.ToString());
                }
                else if (!string.IsNullOrEmpty(wdg3) && cmbShortCircuit.Text == wdg3)
                {
                    // Tertiary: no separate voltage field in entity; use PrimaryVoltage as fallback
                    if (_transformerTest?.PrimaryVoltage > 0)
                        CmbShort.Items.Add(_transformerTest.PrimaryVoltage.ToString());
                }

                if (CmbShort.Items.Count > 0)
                    CmbShort.SelectedIndex = 0;

                cmbCooling.Items.Clear();
                FillCoolingCombo();

                _cmbShortFilled = true;
                _selectedShortCircuit = cmbShortCircuit.Text;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbShortCircuit_SelectedIndexChanged", ex);
            }
        }

        private void CmbShort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_boolFormLoad) return;

            if (string.Equals(_tap, "NONE", StringComparison.OrdinalIgnoreCase))
                cmbTap.Text = "-";
        }

        private AppDbContext CreateDbContext()
        {
            string strcon = UtilityClass.GetConfig("ConnectionString");
            return new AppDbContext(
                new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlServer(strcon)
                    .Options);
        }

        private async void LoadAllTransformersAsync()
        {
            try
            {
                var transformers = (await _transformerRepository.GetAllAsync())
                    .ToList();

                _allTransformersForSearch = transformers;
                _selectedTransformerForSearch = null;
                cmbTransformer.Text = "Select One";
                cmbTransformer.ForeColor = Color.Silver;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.LoadAllTransformersAsync", ex);
            }
        }

        // Runs whenever the user picks a Transformer from the search dropdown (see
        // SelectTransformer). Replaces the old cmbTransformer_SelectedIndexChanged
        // ComboBox event handler now that cmbTransformer is a search TextBox.
        private async Task OnTransformerSelectedAsync(int transformerId)
        {
            ResetFormToInitialState();

            cmbLot.DataSource = null;
            cmbSerialNumber.DataSource = null;

            GlobalState.BulkMainID = transformerId;

            try
            {
                var lots = (await _lotRepository.GetByMainIdAsync(transformerId))
                    .ToList();

                // Assigning DataSource auto-selects index 0 (if any items), which would fire
                // cmbLot_SelectedIndexChanged for real and populate cmbSerialNumber before the
                // user has manually picked a Lot. Detach while repopulating so only a genuine
                // user selection can ever trigger it.
                cmbLot.SelectedIndexChanged -= cmbLot_SelectedIndexChanged;
                try
                {
                    cmbLot.DataSource = lots;
                    cmbLot.DisplayMember = nameof(Lot.LotName);
                    cmbLot.ValueMember = nameof(Lot.Id);
                    cmbLot.SelectedIndex = -1;
                }
                finally
                {
                    cmbLot.SelectedIndexChanged += cmbLot_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.OnTransformerSelectedAsync", ex);
            }
        }

        private async void cmbLot_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbSerialNumber.DataSource = null;

            if (cmbLot.SelectedValue is not int lotId) return;

            GlobalState.LotId = lotId;

            try
            {
                var items = (await _lotRepository.GetLotTransformersAsync(lotId))
                    .ToList();

                // Same auto-select-index-0 hazard as cmbLot above: detach while repopulating
                // so cmbSerialNumber_SelectedIndexChanged (which loads the whole form) can only
                // run for a Serial Number the user actually picked.
                cmbSerialNumber.SelectedIndexChanged -= cmbSerialNumber_SelectedIndexChanged;
                try
                {
                    cmbSerialNumber.DataSource = items;
                    cmbSerialNumber.DisplayMember = nameof(LotTransformer.SerialNumber);
                    cmbSerialNumber.ValueMember = nameof(LotTransformer.SerialNumber);
                    cmbSerialNumber.SelectedIndex = -1;
                }
                finally
                {
                    cmbSerialNumber.SelectedIndexChanged += cmbSerialNumber_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbLot_SelectedIndexChanged", ex);
            }
        }

        private async void cmbSerialNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSerialNumber.SelectedValue is not string serialNo || string.IsNullOrWhiteSpace(serialNo))
                return;

            GlobalState.SerialNo1 = serialNo;
            ShowLoading();
            try
            {
                await InitializeFormDataAsync();
            }
            finally
            {
                HideLoading();
            }
        }

        private void FillCoolingCombo()
        {
            if (_transformerTest == null) return;

            string cap1 = _coolingValue.Trim();
            if (string.IsNullOrWhiteSpace(cap1)) return;

            // VarRefSTD check: _refStdValue resolved from _transformerTest.ReferenceStandard
            bool isAnsi = _refStdValue.IndexOf("ANSI", StringComparison.OrdinalIgnoreCase) >= 0;

            void AddIfNew(string val)
            {
                if (!string.IsNullOrWhiteSpace(val) && !cmbCooling.Items.Contains(val))
                    cmbCooling.Items.Add(val);
            }
            void AddCapacity(decimal kva)
            {
                if (kva <= 0) return;
                if (!isAnsi)
                {
                    AddIfNew($"{cap1}/{kva}");
                }
                else
                {
                    //string[] parts = kva.ToString().Split(':');
                    //AddIfNew($"{cap1}/{parts[0].Trim()}");
                    AddIfNew($"{cap1}");
                    //if (parts.Length > 1)
                    //    AddIfNew($"{cap1}/{parts[1].Trim()}");
                }
            }

            AddCapacity(_transformerTest.KVA);          // rated_cap1_p
            AddCapacity(_transformerTest.SecondaryKVA); // rated_cap1_s
            // rated_cap1_t → always 0; ratedcap2/3/4 → always "": both skipped
        }

        private void cmbCooling_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_boolFormLoad) return;

            try
            {
                // ONWF: force-reset chkWater/ChkNoCooler — hidden controls, logic commented out
                //if (cmbCooling.Text.Contains("ONWF"))
                //{
                //    chkWater.Checked = false;
                //    ChkNoCooler.Checked = false;
                //    chkWater.Checked = true;
                //    ChkNoCooler.Checked = true;
                //}
                //else
                //{
                //    ChkNoCooler.Checked = false;
                //    chkWater.Checked = false;
                //}

                if (string.IsNullOrWhiteSpace(cmbSupply.Text))
                {
                    MessageBox.Show("Select Supply first.");
                    return;
                }

                // Restore short-circuit selection if items are present
                if (cmbShortCircuit.Items.Count > 0)
                    cmbShortCircuit.Text = _selectedShortCircuit;

                if (string.IsNullOrWhiteSpace(cmbShortCircuit.Text))
                {
                    MessageBox.Show("Select Short Circuit first.");
                    return;
                }

                // comboBox1 = VB ComboBox1 (NL/LL selector for dry-type AN): if visible and empty, abort
                if (comboBox1.Visible && string.IsNullOrWhiteSpace(comboBox1.Text))
                    return;

                // tkey building — rated_vol_p2 always 0 in C#, so always use else branch
                // ratedcap1 = _coolingValue; ratedcap2 always "" → never AN type from ratedcap2
                bool isAnType = _coolingValue is "AN" or "ANAN" or "ANAF";

                if (isAnType)
                    _selectedLlKey = $"{cmbSupply.Text.Trim()}/{cmbShortCircuit.Text.Trim()}/{comboBox1.Text.Trim()}/{cmbCooling.Text.Trim()}";
                else
                    _selectedLlKey = $"{cmbSupply.Text.Trim()}/{cmbShortCircuit.Text.Trim()}/{cmbCooling.Text.Trim()}";

                // Column visibility
                if (Drytype)
                {
                    for (int i = 0; i < dgTrt.Columns.Count - 1; i++)
                        dgTrt.Columns[i].Visible = false;

                    dgTrt.Columns[(int)ColumnIndex.IL1_9].Visible = false;
                    dgTrt.Columns[(int)ColumnIndex.IO1_10].Visible = false;
                    dgTrt.Columns[(int)ColumnIndex.IL3_12_1].Visible = false;
                    dgTrt.Columns[(int)ColumnIndex.IO3_12_2].Visible = false;
                    dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;

                    bool isIec = _refStdValue == "IEC:60076"
                              || _refStdValue == "IS : 5553 &  IEC : 60076-6";
                    bool isIs11171 = _refStdValue == "IS:11171-1985"
                                  || _refStdValue == "IS:11171-1985/ IS : 2026-2011";

                    if (isIec)
                    {
                        if (comboBox1.Text == "NL")
                        {
                            int coolerCount = int.TryParse(txtCooler.Text, out int cc) ? cc : 1;
                            for (int i = 0; i <= (int)ColumnIndex.TOPOILRISE_14; i++)
                            {
                                if (i == (int)ColumnIndex.IO2_12 || i == (int)ColumnIndex.IL2_11 ||
                                    i == (int)ColumnIndex.IL1_9 || i == (int)ColumnIndex.IO1_10)
                                {
                                    dgTrt.Columns[(int)ColumnIndex.IL2_11].Visible = false;
                                    dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = false;
                                    dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;
                                    continue;
                                }
                                if (i == (int)ColumnIndex.TOPOil_13 || i == (int)ColumnIndex.TOPOILRISE_14)
                                {
                                    if (coolerCount == 3)
                                        dgTrt.Columns[i].Visible = true;
                                    continue;
                                }
                                dgTrt.Columns[i].Visible = true;
                            }
                        }
                        else // LL
                        {
                            for (int i = 0; i <= (int)ColumnIndex.TOPOILRISE_14; i++)
                            {
                                if (i == (int)ColumnIndex.IO2_12 || i == (int)ColumnIndex.IL2_11)
                                {
                                    dgTrt.Columns[(int)ColumnIndex.IL2_11].Visible = true;
                                    dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = true;
                                    continue;
                                }
                                dgTrt.Columns[i].Visible = true;
                            }
                        }
                    }
                    else if (isIs11171)
                    {
                        for (int i = 0; i <= (int)ColumnIndex.TOPOILRISE_14; i++)
                            dgTrt.Columns[i].Visible = true;
                        HideAndSetDryTypeControls();
                    }
                }
                else
                {
                    for (int i = 0; i <= (int)ColumnIndex.TOPOILRISE_14; i++)
                    {
                        if (i == (int)ColumnIndex.t4_7 || i == (int)ColumnIndex.IL2_11 ||
                            i == (int)ColumnIndex.IO2_12 || i == (int)ColumnIndex.IL3_12_1 ||
                            i == (int)ColumnIndex.IO3_12_2 || i == (int)ColumnIndex.TopOil2_13_54 ||
                            i == (int)ColumnIndex.TopOil3_13_55)
                            continue;
                        dgTrt.Columns[i].Visible = true;
                    }
                }

                // ChkExtTopOilRise/ChkThirdTopOil hidden — columns always hidden
                //dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = ChkExtTopOilRise.Checked;
                //dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = ChkThirdTopOil.Checked;
                //dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked;
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;

                // Second tkey assignment (VB repeated the same logic here)
                if (isAnType)
                    _selectedLlKey = $"{cmbSupply.Text.Trim()}/{cmbShortCircuit.Text.Trim()}/{comboBox1.Text.Trim()}/{cmbCooling.Text.Trim()}";
                else
                    _selectedLlKey = $"{cmbSupply.Text.Trim()}/{cmbShortCircuit.Text.Trim()}/{cmbCooling.Text.Trim()}";

                // DB lookup for trt_header — legacy direct-SQL method not available
                // strsql = $"select * from trt_header where trsrno='{GlobalState.SerialNo1}' and ll_key='{_selectedLlKey}' and dual='{CmbShort.Text.Trim()}'";
                // _dtHeader = GetDataTable(strsql);  // GetDataTable not ported
                // chk_llkey / ll_key loop logic omitted (depends on legacy _dtHeader)
                _mnll = 0;
                _mll = 0;
                _ph = 0;

                // hcal() — not available (VB header calculation helper not ported)
                // hcal();

                // CmbTap tap selection — not available (tapselected / tp variables not ported)
                // if (!tapselected) CmbTap.SelectedValue = tp;

                //TxtFans.Enabled = cmbCooling.Text.Contains("F");  // TxtFans hidden

                // trt1grid() — not available (VB grid population helper not ported)
                // trt1grid();

                txtCooler.Text = "1";
                //ChkPa.Checked = false;   // ChkPa hidden
                //chkt4.Checked = false;   // chkt4 hidden
                dgTrt2.Rows.Clear();

                if (Drytype && dgTrt.Rows.Count >= 4)
                {
                    BtnDownRated.Visible = false;
                    BtnShutDown.Visible = false;
                }

                if (Drytype)
                    CmbWind_SelectedIndexChanged(sender, e);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbCooling_SelectedIndexChanged", ex);
            }
        }

        private void ApplyColumnVisibility()
        {
            // Step A: hide all columns 0..TOPOILRISE_14
            for (int i = 0; i <= (int)ColumnIndex.TOPOILRISE_14; i++)
                dgTrt.Columns[i].Visible = false;

            // Step B: show correct columns based on transformer type
            if (Drytype)
            {
                HideAndSetDryTypeControls();
            }
            else
            {
                // Oil type: show 0-TOPOILRISE_14, skipping t4/IL2/IO2/IL3/IO3/TopOil2/3
                int[] baseHide = {
                    //(int)ColumnIndex.t4_7,
                    (int)ColumnIndex.IL2_11, (int)ColumnIndex.IO2_12,
                    (int)ColumnIndex.IL3_12_1, (int)ColumnIndex.IO3_12_2,
                    (int)ColumnIndex.TopOil2_13_54, (int)ColumnIndex.TopOil3_13_55
                };
                for (int i = 0; i <= (int)ColumnIndex.TOPOILRISE_14; i++)
                {
                    if (Array.IndexOf(baseHide, i) < 0)
                        dgTrt.Columns[i].Visible = true;
                }
            }

            // TopOil2/3/Avg: always hidden (ChkExtTopOilRise/ChkThirdTopOil permanently hidden)
            //dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = ChkExtTopOilRise.Checked;
            //dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = ChkThirdTopOil.Checked;
            //dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked;
            dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = false;
            dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = false;
            dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;

            // Water cooling: OFWF shows W/I1, W/O1 (W/I2, W/O2 hidden since chkWater hidden)
            ApplyWaterCoolingColumns();

            // Single phase: ct2, ct3, w3 hidden (though already hidden via PA always-false)
            if (Phase == "Single")
            {
                dgTrt.Columns[(int)ColumnIndex.ct2_23].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.ct3_24].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.w3_27].Visible = false;
            }
        }

        private void ApplyWaterCoolingColumns()
        {
            bool isOFWF = cmbCooling.Text?.Split('/').FirstOrDefault()
                            ?.Equals("OFWF", StringComparison.OrdinalIgnoreCase) == true;
            dgTrt.Columns[(int)ColumnIndex.WI1_50].Visible = isOFWF;
            dgTrt.Columns[(int)ColumnIndex.WO1_51].Visible = isOFWF;
            dgTrt.Columns[(int)ColumnIndex.WI2_52].Visible = false;  // chkWater hidden — always false
            dgTrt.Columns[(int)ColumnIndex.WO2_53].Visible = false;  // chkWater hidden — always false
            dgTrt.Columns[(int)ColumnIndex.WI1_50].HeaderText = "W/I1";
            dgTrt.Columns[(int)ColumnIndex.WO1_51].HeaderText = "W/O1";
            dgTrt.Columns[(int)ColumnIndex.WI2_52].HeaderText = "W/I2";
            dgTrt.Columns[(int)ColumnIndex.WO2_53].HeaderText = "W/O2";
        }

        #endregion

        #region Test Key Load

        private async void cmbKey_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_boolFormLoad) return;
            if (string.IsNullOrWhiteSpace(cmbKey.Text)) return;

            try
            {
                // Parse "Supply/ShortCircuit/Cooling[/NL|LL]"
                // Supply and ShortCircuit never contain "/"; Cooling may (e.g. "ONAN/25000").
                // For dry-type, the last segment is "NL" or "LL".
                string[] parts = cmbKey.Text.Split('/');
                if (parts.Length < 3) return;

                string supply = parts[0];
                string sc = parts[1];
                bool hasDry = parts[^1] == "NL" || parts[^1] == "LL";
                string nlll = hasDry ? parts[^1] : string.Empty;
                string cooling = string.Join("/", hasDry ? parts[2..^1] : parts[2..]);

                // Drive cmbSupply / cmbShortCircuit / cmbCooling from the selected key
                cmbSupply.Text = supply;

                FillShortCircuitCombo(supply, sc);
                _selectedShortCircuit = cmbShortCircuit.Text;

                cmbCooling.Items.Clear();
                FillCoolingCombo();
                cmbCooling.Text = cooling;

                if (Drytype && !string.IsNullOrWhiteSpace(nlll))
                    comboBox1.Text = nlll;

                // Look up a saved TRT record for this exact key
                var allTests = await _temperatureRiseTestRepository
                    .GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1);
                var header = allTests.FirstOrDefault(t =>
                    string.Equals(t.TestKey, cmbKey.Text, StringComparison.OrdinalIgnoreCase));

                if (header != null)
                {
                    await PopulateFromExistingTrtAsync(header);
                }
                else
                {
                    ClearFormForNewEntry();
                    await SetFreshFormDefaultsAsync();
                    // Restore combo texts overwritten by PopulateFromTransformerTestAsync
                    cmbSupply.Text = supply;
                    cmbShortCircuit.Text = sc;
                    cmbCooling.Text = cooling;
                    if (Drytype && !string.IsNullOrWhiteSpace(nlll))
                        comboBox1.Text = nlll;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbKey_SelectedIndexChanged", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async Task PopulateFromTransformerTestAsync()
        {
            if (_transformerTest == null) return;

            var (wdg1, _, _) = GetWindingDescriptions();

            // Winding combo defaults (user can override by selecting supply)
            if (string.IsNullOrWhiteSpace(cmbSupply.Text))
                cmbSupply.Text = wdg1;

            // _coolingValue is the base type ("ONAN"); items may be "ONAN/25000" (non-ANSI) or "ONAN" (ANSI).
            // Use exact match first; fall back to first item so the combo is never blank.
            if (!string.IsNullOrWhiteSpace(_coolingValue) && cmbCooling.Items.Contains(_coolingValue))
                cmbCooling.Text = _coolingValue;
            else if (cmbCooling.Items.Count > 0)
                cmbCooling.SelectedIndex = 0;
            cmbRatedCurrent.Text = _transformerTest.PrimaryCurrent.ToString("G");

            var nllTest = await FetchNllForTrtAsync();
            if (nllTest?.Losses > 0)
            {
                if (nllTest.Vms.HasValue && nllTest.VMean.HasValue && nllTest.VMean.Value != 0)
                {
                    var ratio = nllTest.Vms.Value / nllTest.VMean.Value;
                    Txtnll.Text = (nllTest.Losses.Value / (0.5m + (0.5m * ratio * ratio))).ToString("F2");
                }
                else
                    Txtnll.Text = nllTest.Losses.Value.ToString("F2");
            }

            var llTest = await FetchLlForTrtAsync();
            if (llTest?.LL2At75 > 0)
                Txtll.Text = llTest.LL2At75.Value.ToString("G");
            // TxtTotalLoss is auto-updated by the Txtll/Txtnll TextChanged handlers

            // PT/CT ratio — stored as master-data IDs, resolve to display string
            if (_transformerTest.PTRatio > 0 && _transformerTest.PTRatio > 0)
                CmbPTR.Text = await _masterDataService.GetMasterValueById(_transformerTest.PTRatio);
            if (_transformerTest.CTRatio > 0 && _transformerTest.CTRatio > 0)
                CmbCTR.Text = await _masterDataService.GetMasterValueById(_transformerTest.CTRatio);

            Txtfreq.Text = _designFrequency.ToString("F2") ?? string.Empty;
            txtival.Text = "30";
            CmbHSfact.Text = "1.3";
            CmbWType.Text = "3P4W";

            // TempRise = top-oil rise limit; TemperatureWinding = winding rise limit
            Txttemp1.Text = _transformerTest.TempRise ?? string.Empty;
            Txttemp2.Text = _transformerTest.TemperatureWinding ?? string.Empty;
            //TxtCB.Text = string.Empty;    // TxtCB hidden

            txtCooler.Text = "1";
            //chkt4.Checked = false;        // chkt4 hidden
            //ChkPa.Checked = false;        // ChkPa hidden
            //Chk2watt.Checked = false;     // Chk2watt hidden
            //chkWater.Checked = _coolingValue?.IndexOf("W", StringComparison.OrdinalIgnoreCase) >= 0; // chkWater hidden
            //ChkNoCooler.Checked = false;  // ChkNoCooler hidden
            chkTestPassed.Checked = false;
            chkAccCriteria.Checked = false;
            txtAcceptance.Text = _transformerTest.AcceptanceTolerence ?? string.Empty;
            TxtNote4.Text = _refStdValue;
        }

        private void ApplyCoolerColumnVisibility(int coolerCount, bool hasNoCooler)
        {
            dgTrt.Columns[(int)ColumnIndex.IL1_9].Visible = !hasNoCooler && coolerCount >= 1;
            dgTrt.Columns[(int)ColumnIndex.IO1_10].Visible = !hasNoCooler && coolerCount >= 1;
            dgTrt.Columns[(int)ColumnIndex.IL2_11].Visible = coolerCount >= 2;
            dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = coolerCount >= 2;
            dgTrt.Columns[(int)ColumnIndex.IL3_12_1].Visible = coolerCount >= 3;
            dgTrt.Columns[(int)ColumnIndex.IO3_12_2].Visible = coolerCount >= 3;
        }

        private void PopulateGrid(List<TemperatureRiseTestReading> readings, TemperatureRiseTest header)
        {
            dgTrt.Rows.Clear();

            // VB: scan for any "C" row to determine FlagShutdown
            FlagShutdown = readings.All(r => r.ReadingType != "C");

            for (int i = 0; i < readings.Count; i++)
            {
                if (i >= dgTrt.Rows.Count - 1)
                    dgTrt.Rows.Add();

                var r = readings[i];
                var row = dgTrt.Rows[i];

                row.Cells[(int)ColumnIndex.x_28].Value = r.ReadingType;
                row.Cells[(int)ColumnIndex.Hour_0].Value = r.ReadingTime;
                row.Cells[(int)ColumnIndex.KW_1].Value = r.PowerKW.ToString("###0.##0");
                row.Cells[(int)ColumnIndex.AVGKV_2].Value = r.AverageVoltage.ToString("###0.##0");
                // "D" rows: restore winding label text for merge-cell display (VB: mcurr = label string)
                // "B"/"C" rows: format numeric current value
                row.Cells[(int)ColumnIndex.AVGA_3].Value = !string.IsNullOrEmpty(r.WindingLabel)
                    ? r.WindingLabel
                    : r.AverageCurrent.ToString("###.#0");
                row.Cells[(int)ColumnIndex.t1_4].Value = r.Temperature1.ToString("0.00");
                row.Cells[(int)ColumnIndex.t2_5].Value = r.Temperature2.ToString("0.00");
                row.Cells[(int)ColumnIndex.t3_6].Value = r.Temperature3.ToString("0.00");
                row.Cells[(int)ColumnIndex.t4_7].Value = r.Temperature4?.ToString("0.00") ?? string.Empty;

                // chkt4 removed — t4 is always part of the average now. Still gated on
                // HasT4Sensor so old records saved before this change (genuinely no T4
                // reading) keep reloading with their original 3-sensor average.
                if (header.HasT4Sensor && r.Temperature4.HasValue)
                    row.Cells[(int)ColumnIndex.tAvg_8].Value =
                        ((r.Temperature1 + r.Temperature2 + r.Temperature3 + r.Temperature4.Value) / 4m).ToString("#0.#0");
                else
                    row.Cells[(int)ColumnIndex.tAvg_8].Value =
                        ((r.Temperature1 + r.Temperature2 + r.Temperature3) / 3m).ToString("#0.#0");

                row.Cells[(int)ColumnIndex.IL1_9].Value = r.CoolerInletTemp1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.IO1_10].Value = r.CoolerOutletTemp1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.IL2_11].Value = r.CoolerInletTemp2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.IO2_12].Value = r.CoolerOutletTemp2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.IL3_12_1].Value = r.CoolerInletTemp3?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.IO3_12_2].Value = r.CoolerOutletTemp3?.ToString() ?? string.Empty;

                row.Cells[(int)ColumnIndex.TOPOil_13].Value = r.TopOilTemperature.ToString("0.00");
                row.Cells[(int)ColumnIndex.TopOil2_13_54].Value = r.TopOilTemperature2?.ToString("0.00") ?? string.Empty;
                row.Cells[(int)ColumnIndex.TopOil3_13_55].Value = r.TopOilTemperature3?.ToString("0.00") ?? string.Empty;
                row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = r.AverageTopOilTemperature?.ToString("0.00") ?? string.Empty;
                row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = r.TopOilRise.ToString("0.00");

                // OTI / WTI gauge readings — now loaded from dedicated entity fields
                row.Cells[(int)ColumnIndex.OT1_15].Value = r.OtiReading1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI1_16].Value = r.WtiReading1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI2_17].Value = r.WtiReading2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI3_18].Value = r.WtiReading3?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI4_19].Value = r.WtiReading4?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI5_20].Value = r.WtiReading5?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI6_21].Value = r.WtiReading6?.ToString() ?? string.Empty;
                // Vrms + CT + W wattmeter (WTI6_21=26, Vrms_21=27 — enum-corrected)
                row.Cells[(int)ColumnIndex.Vrms_21].Value = r.Vrms?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.ct1_22].Value = r.Ct1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.ct2_23].Value = r.Ct2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.ct3_24].Value = r.Ct3?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.w1_25].Value = r.W1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.w2_26].Value = r.W2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.w3_27].Value = r.W3?.ToString() ?? string.Empty;

                row.Cells[(int)ColumnIndex.WI1_50].Value = r.WaterInletTemp1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WO1_51].Value = r.WaterOutletTemp1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WI2_52].Value = r.WaterInletTemp2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WO2_53].Value = r.WaterOutletTemp2?.ToString() ?? string.Empty;

                if (r.ReadingType == "C")
                {
                    BtnDownRated.Visible = true;
                    BtnShutDown.Visible = false;
                    rowidentifier = "C";
                }
                else if (r.ReadingType == "D")
                {
                    BtnDownRated.Visible = false;
                    BtnShutDown.Visible = true;
                }
            }

            dgTrt.Refresh();
        }

        private void ClearFormForNewEntry()
        {
            cmbSupply.Text = string.Empty;
            cmbCooling.Text = string.Empty;
            CmbShort.Text = string.Empty;
            cmbShortCircuit.Text = string.Empty;
            Txtfreq.Text = _designFrequency.ToString("F2") ?? string.Empty;
            txtival.Text = "30";
            CmbPTR.Text = string.Empty;
            CmbCTR.Text = string.Empty;
            Txtnll.Text = string.Empty;
            Txtll.Text = string.Empty;
            cmbRatedCurrent.Text = string.Empty;
            TxtTotalLoss.Text = string.Empty;
            dgTrt.Rows.Clear();
            BtnShutDown.Visible = false;
            BtnDownRated.Visible = false;
            CmbHSfact.Text = string.Empty;
        }

        #endregion

        #region Grid Events

        private void dgTrt2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!_boolFormLoad) return;
            if (!_resistVI) return;
            if (e.ColumnIndex != 2 && e.ColumnIndex != 3) return;

            try
            {
                var row = dgTrt2.Rows[e.RowIndex];
                var v2 = row.Cells[2].Value;
                var v3 = row.Cells[3].Value;
                if (v2 == null || v3 == null) return;

                double d2 = ParseDouble(v2.ToString());
                double d3 = ParseDouble(v3.ToString());
                if (d3 == 0) return;

                var (wdg1, wdg2, _) = GetWindingDescriptions();
                if (cmbWinding.Text == wdg1)
                    row.Cells[4].Value = Math.Round(d2 / d3 * 6, 4);
                else if (cmbWinding.Text == wdg2)
                    row.Cells[4].Value = Math.Round((d2 / d3 * 0.75) / 2, 4);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.dgTrt2_CellValueChanged", ex);
            }
        }

        private void DgTrt_KeyDown(object sender, KeyEventArgs e) => HandleGridKeyDown(dgTrt, e);
        private void DgTrt2_KeyDown(object sender, KeyEventArgs e) => HandleGridKeyDown(dgTrt2, e);
        private void DgTrt3_KeyDown(object sender, KeyEventArgs e) => HandleGridKeyDown(dgTrt3, e);

        private void HandleGridKeyDown(DataGridView grid, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                System.Windows.Forms.DataObject d = grid.GetClipboardContent();
                if (d != null) Clipboard.SetDataObject(d);
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.V)
            {
                PasteUnboundRecords(grid);
                e.Handled = true;
            }
        }

        private void PasteUnboundRecords(DataGridView grid)
        {
            try
            {
                string clipText = Clipboard.GetText();
                if (string.IsNullOrEmpty(clipText)) return;

                if (grid.Rows.Count == 0 || (grid.Rows.Count == 1 && grid.Rows[0].IsNewRow))
                    grid.Rows.Add();

                int startRow = grid.CurrentCell?.RowIndex ?? 0;
                int startCol = grid.CurrentCell?.ColumnIndex ?? 0;

                string[] lines = clipText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                for (int lineIdx = 0; lineIdx < lines.Length; lineIdx++)
                {
                    string line = lines[lineIdx];
                    if (string.IsNullOrEmpty(line)) continue;

                    string[] cells = line.Split('\t');
                    int rowIdx = startRow + lineIdx;

                    while (rowIdx >= grid.Rows.Count - 1)
                        grid.Rows.Add();

                    for (int cellIdx = 0; cellIdx < cells.Length; cellIdx++)
                    {
                        int targetCol = startCol + cellIdx;
                        while (targetCol < grid.Columns.Count && !grid.Columns[targetCol].Visible)
                            targetCol++;

                        if (targetCol >= grid.Columns.Count) break;
                        if (grid.Rows[rowIdx].Cells[targetCol].ReadOnly) continue;

                        grid.Rows[rowIdx].Cells[targetCol].Value = cells[cellIdx];
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.PasteUnboundRecords", ex);
            }
        }

        private void dgTrt_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
            var col = dgTrt.Columns[e.ColumnIndex];
            if (!col.ReadOnly) return;

            // Find next visible, editable column
            int nextCol = e.ColumnIndex + 1;
            while (nextCol < dgTrt.Columns.Count &&
                   (dgTrt.Columns[nextCol].ReadOnly || !dgTrt.Columns[nextCol].Visible))
                nextCol++;

            if (nextCol >= dgTrt.Columns.Count) return;

            int row = e.RowIndex;
            // Defer to avoid reentrant SetCurrentCellAddressCore exception
            BeginInvoke(new Action(() =>
            {
                if (row < dgTrt.Rows.Count && nextCol < dgTrt.Columns.Count
                    && dgTrt.Columns[nextCol].Visible)
                    dgTrt.CurrentCell = dgTrt.Rows[row].Cells[nextCol];
            }));
        }

        private void dgTrt_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex >= 0) _mouseDownCol = e.ColumnIndex;
        }

        private void dgTrt_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex >= 0) _mouseUpCol = e.ColumnIndex;
        }

        #endregion

        #region Checkbox Events

        private void chkt4_CheckedChanged(object sender, EventArgs e)
        {
            dgTrt.Columns[(int)ColumnIndex.t4_7].Visible = chkt4.Checked;
            foreach (DataGridViewRow row in dgTrt.Rows)
            {
                if (row.IsNewRow) continue;
                double t1 = ParseDouble(row.Cells[(int)ColumnIndex.t1_4].Value?.ToString());
                double t2 = ParseDouble(row.Cells[(int)ColumnIndex.t2_5].Value?.ToString());
                double t3 = ParseDouble(row.Cells[(int)ColumnIndex.t3_6].Value?.ToString());
                if (!chkt4.Checked)
                    row.Cells[(int)ColumnIndex.t4_7].Value = "";
                double t4 = ParseDouble(row.Cells[(int)ColumnIndex.t4_7].Value?.ToString());
                double avg = (t1 + t2 + t3 + t4) / 4.0;
                row.Cells[(int)ColumnIndex.tAvg_8].Value = avg.ToString("#0.#0");

                // Recalc TopOilRise using AvgTopOil if multi-scanner active, else TopOil
                double topOil = ParseDouble(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                double avgTopOil = ParseDouble(row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString());
                row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOil - avg).ToString("##0.#0");
                // ChkExtTopOilRise/ChkThirdTopOil hidden — skip multi-scanner override
                //string avgTopOilStr = row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString() ?? "";
                //if ((ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked) && !string.IsNullOrEmpty(avgTopOilStr))
                //    row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (avgTopOil - avg).ToString("##0.#0");
            }
        }

        private void ChkExtTopOilRise_CheckedChanged(object sender, EventArgs e)
        {
            bool ext = ChkExtTopOilRise.Checked;
            bool third = ChkThirdTopOil.Checked;

            if (ext && third)
            {
                ChkThirdTopOil.Enabled = true;
                dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil 1";
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].HeaderText = "Top Oil 2";
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].HeaderText = "Top Oil 3";
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].HeaderText = "Avg. Top Oil";
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = true;
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = true;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = true;
            }
            else if (ext && !third)
            {
                ChkThirdTopOil.Enabled = true;
                dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil 1";
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].HeaderText = "Top Oil 2";
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].HeaderText = "Top Oil 3";
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].HeaderText = "Avg. Top Oil";
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = true;
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = true;
            }
            else if (!ext && !third)
            {
                ChkThirdTopOil.Enabled = false;
                dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil";
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].HeaderText = "Top Oil 2";
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].HeaderText = "Top Oil 3";
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].HeaderText = "Avg. Top Oil";
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;
            }
            else // !ext && third — force-uncheck third
            {
                ChkThirdTopOil.Checked = false;
                ChkThirdTopOil.Enabled = false;
                dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil";
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = true;
            }

            // Final: always show AvgTopOil if either scanner checkbox is on
            dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = ext || ChkThirdTopOil.Checked;
        }

        private void ChkThirdTopOil_CheckedChanged(object sender, EventArgs e)
        {
            dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil 1";
            dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].HeaderText = "Top Oil 2";
            dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].HeaderText = "Top Oil 3";
            dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].HeaderText = "Avg. Top Oil";

            bool ext = ChkExtTopOilRise.Checked;
            bool third = ChkThirdTopOil.Checked;
            dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = ext;
            dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = ext && third;
            dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = ext || third;
        }

        private void ChkNoCooler_CheckedChanged(object sender, EventArgs e)
        {
            bool noCooler = ChkNoCooler.Checked;
            txtCooler.Text = noCooler ? "0" : "1";
            txtCooler.Enabled = !noCooler;
            dgTrt.Columns[(int)ColumnIndex.IL1_9].Visible = !noCooler;
            dgTrt.Columns[(int)ColumnIndex.IO1_10].Visible = !noCooler;
            dgTrt.Columns[(int)ColumnIndex.IL2_11].Visible = false;
            dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = false;
            dgTrt.Columns[(int)ColumnIndex.IL3_12_1].Visible = false;
            dgTrt.Columns[(int)ColumnIndex.IO3_12_2].Visible = false;
        }

        private void Chkwti_CheckedChanged(object sender, EventArgs e)
        {
            TxtWti.Enabled = Chkwti.Checked;
            dgTrt.Columns[(int)ColumnIndex.OT1_15].Visible = Chkwti.Checked;
        }

        private void ChkMB_CheckedChanged(object sender, EventArgs e)
        {
            txtMB.Visible = ChkMB.Checked;
            if (ChkMB.Checked && int.TryParse(txtMB.Text, out int mbCount))
            {
                for (int i = (int)ColumnIndex.MB1_45; i < (int)ColumnIndex.MB1_45 + mbCount && i < dgTrt.Columns.Count; i++)
                    dgTrt.Columns[i].Visible = true;
            }
            else
            {
                dgTrt.Columns[(int)ColumnIndex.MB1_45].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.MB2_46].Visible = false;
            }
        }

        private void ChkCB_CheckedChanged(object sender, EventArgs e)
        {
            TxtCB.Visible = ChkCB.Checked;
            if (ChkCB.Checked && int.TryParse(TxtCB.Text, out int cbCount))
            {
                for (int i = (int)ColumnIndex.CB1_47; i < (int)ColumnIndex.CB1_47 + cbCount && i < dgTrt.Columns.Count; i++)
                    dgTrt.Columns[i].Visible = true;
            }
            else
            {
                dgTrt.Columns[(int)ColumnIndex.CB1_47].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.CB2_48].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.CB3_49].Visible = false;
            }
        }

        private void chkWater_CheckedChanged(object sender, EventArgs e)
        {
            if (chkWater.Checked)
            {
                dgTrt.Columns[(int)ColumnIndex.WI1_50].Visible = true;
                dgTrt.Columns[(int)ColumnIndex.WO1_51].Visible = true;
                dgTrt.Columns[(int)ColumnIndex.WI2_52].Visible = true;
                dgTrt.Columns[(int)ColumnIndex.WO2_53].Visible = true;
            }
            else
            {
                // Keep WI1/WO1 visible if OFWF cooling is selected
                bool isOFWF = cmbCooling.Text?.Split('/')[0] == "OFWF";
                dgTrt.Columns[(int)ColumnIndex.WI1_50].Visible = isOFWF;
                dgTrt.Columns[(int)ColumnIndex.WO1_51].Visible = isOFWF;
                dgTrt.Columns[(int)ColumnIndex.WI2_52].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.WO2_53].Visible = false;
            }
            dgTrt.Columns[(int)ColumnIndex.WI1_50].HeaderText = "W/I1";
            dgTrt.Columns[(int)ColumnIndex.WO1_51].HeaderText = "W/O1";
            dgTrt.Columns[(int)ColumnIndex.WI2_52].HeaderText = "W/I2";
            dgTrt.Columns[(int)ColumnIndex.WO2_53].HeaderText = "W/O2";
        }

        #endregion

        #region Dry-Type and Cooler Controls

        private void HideAndSetDryTypeControls()
        {
            if (!Drytype) return;

            bool isAN = _coolingValue is "AN" or "ANAN" or "ANAF";

            if (isAN)
            {
                comboBox1.Visible = true;
                label19.Visible = true;
                label19.Text = "Test Key";

                dgTrt.Columns[(int)ColumnIndex.t4_7].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.IL1_9].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.IO1_10].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.IL2_11].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.IL3_12_1].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.IO3_12_2].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = false;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;

                // Set dry-type column headers (same for NL/LL)
                dgTrt.Columns[(int)ColumnIndex.IL1_9].HeaderText = "TUph";
                dgTrt.Columns[(int)ColumnIndex.IO1_10].HeaderText = "TVph";
                dgTrt.Columns[(int)ColumnIndex.IL2_11].HeaderText = "TWph";
                dgTrt.Columns[(int)ColumnIndex.IO2_12].HeaderText = "DTUph";
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].HeaderText = "DTWph";

                if (comboBox1.Text == "NL")
                {
                    // NL: show top-core temp and its rise only — all cooler columns hidden
                    dgTrt.Columns[(int)ColumnIndex.TOPOil_13].Visible = true;
                    dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].Visible = true;
                    dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Core Temp";
                    dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].HeaderText = "Core Temp Rise";
                }
                else if (comboBox1.Text == "LL")
                {
                    // LL: always show rise column
                    dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].Visible = true;
                    dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].HeaderText = "Avg Rise Temp";
                    dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "DTVph";

                    if (Phase == "Single")
                    {
                        // LL Single: TUph (IL1) + DTUph (IO2) visible; TOPOil hidden
                        dgTrt.Columns[(int)ColumnIndex.IL1_9].Visible = true;
                        dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = true;
                    }
                    else
                    {
                        // LL Three phase: TUph/TVph/TWph/DTUph (IL1-IO2) + DTVph (TOPOil) all visible
                        // DTWph (AvgTopOil) always hidden (ChkExtTopOilRise/ChkThirdTopOil permanently hidden)
                        dgTrt.Columns[(int)ColumnIndex.IL1_9].Visible = true;
                        dgTrt.Columns[(int)ColumnIndex.IO1_10].Visible = true;
                        dgTrt.Columns[(int)ColumnIndex.IL2_11].Visible = true;
                        dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = true;
                        dgTrt.Columns[(int)ColumnIndex.TOPOil_13].Visible = true;
                    }
                }
            }

            label2.Text = "Winding Temp Rise [°C]";
            Txttemp2.Visible = false;
            label4.Visible = false;
            Txttemp3.Visible = false;
        }

        private void ChkCooler_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                list.Add("ChkCooler_CheckedChanged");
                if (ChkCooler.Checked)
                {
                    txtCooler.Enabled = true;
                    txtCooler.Visible = true;
                }
                else
                {
                    txtCooler.Text = "1";
                    txtCooler_Leave(sender, e);
                    txtCooler.Enabled = false;
                    txtCooler.Visible = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.ChkCooler_CheckedChanged", ex);
            }
        }

        private void txtCooler_Leave(object sender, EventArgs e)
        {
            try
            {
                list.Add("txtCooler_Leave");

                if (string.IsNullOrWhiteSpace(txtCooler.Text) || !int.TryParse(txtCooler.Text, out int coolerCount) || coolerCount == 0)
                {
                    txtCooler.Text = "1";
                    coolerCount = 1;
                }

                // Always start with IL2–IO3 hidden; then re-show based on type and count
                for (int i = (int)ColumnIndex.IL2_11; i <= (int)ColumnIndex.IO3_12_2; i++)
                    dgTrt.Columns[i].Visible = false;

                if (Drytype)
                {
                    HideAndSetDryTypeControls();

                    bool isNL = comboBox1.Text == "NL";
                    if (!isNL)
                    {
                        // LL dry type: show cooler columns only when count warrants it
                        if (coolerCount == 2)
                        {
                            // NL would show, LL hides — leave IL2–IO2 hidden
                        }
                        else if (coolerCount == 3)
                        {
                            for (int i = (int)ColumnIndex.IL2_11; i <= (int)ColumnIndex.IO3_12_2; i++)
                                dgTrt.Columns[i].Visible = true;
                        }
                    }
                    // NL dry type: all IL2–IO3 stay hidden (no cooler columns for NL)
                }
                else
                {
                    // Oil type: IL1/O1 always visible; IL2–IO2 for 2 coolers; IL2–IO3 for 3
                    dgTrt.Columns[(int)ColumnIndex.IL1_9].Visible = true;
                    dgTrt.Columns[(int)ColumnIndex.IO1_10].Visible = true;
                    if (coolerCount == 2)
                    {
                        dgTrt.Columns[(int)ColumnIndex.IL2_11].Visible = true;
                        dgTrt.Columns[(int)ColumnIndex.IO2_12].Visible = true;
                    }
                    else if (coolerCount >= 3)
                    {
                        for (int i = (int)ColumnIndex.IL2_11; i <= (int)ColumnIndex.IO3_12_2; i++)
                            dgTrt.Columns[i].Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.txtCooler_Leave", ex);
            }
        }

        private void HideUnusedControls()
        {
            // These controls are hidden from the UI for now.
            // Event wiring and logic references are commented out throughout the form.
            // To restore: uncomment event wiring in constructor, uncomment logic blocks, and remove Visible=false here.
            label8.Visible = false;
            label17.Visible = false;
            label18.Visible = false;
            ChkExtTopOilRise.Visible = false;
            ChkThirdTopOil.Visible = false;
            BtnHotLosses.Visible = false;
            TxtRadiators.Visible = false;
            TxtFans.Visible = false;
            ChkCB.Visible = false;
            TxtCB.Visible = false;
            Chkwti.Visible = false;
            TxtWti.Visible = false;
            ChkMB.Visible = false;
            txtMB.Visible = false;
            ChkFiber.Visible = false;
            txtfiber.Visible = false;
            ChkFactor.Visible = false;
            TxtFactor.Visible = false;
            ChkPa.Visible = false;
            chkt4.Visible = false;
            ChkNoCooler.Visible = false;
            chkWater.Visible = false;
            Check6.Visible = false;
            Chk2watt.Visible = false;
            btnUploadImage.Visible = false;
            BtnProcedure.Visible = false;
            BtnOverload.Visible = false;
            BtnDiagram.Visible = false;
            BtnBrowse1.Visible = false;
        }

        #endregion

        private void BtnInstrument_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new InstrumentSettingsForm(_instrumentSettingsService, _logger);
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnInstrument_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnSelectChannel_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;

                // VB: ratedcap1 = Cooling (resolved master-data string, e.g. "AN", "ONAN", "ONAF")
                // ratedcap2 is always "" per mapping → treat as empty
                string ratedCap1 = _coolingValue;
                string ratedCap2 = string.Empty;

                bool isAnType = ratedCap1 is "AN" or "ANAN" or "ANAF"
                             || ratedCap2 is "AN" or "ANAN" or "ANAF";

                if (isAnType)
                {
                    // Hide channels not used in AN-type
                    // VB: _Label11_0=label39(T1), _Label10_1=label40(T2), Label12=label12
                    // Label15=label15, _Label11_1=label43(T3), _Label10_2=label51(Ty)
                    // Label41=label41, Label42=label42, Label14=label14
                    label12.Visible = false;
                    label15.Visible = false;
                    label41.Visible = false;
                    label42.Visible = false;
                    label14.Visible = false;
                    Cmbch5.Visible = false;
                    Cmbch8.Visible = false;
                    Cmbch7.Visible = false;
                    //Cmbch10.Visible  = false;
                    Cmbch9.Visible = false;
                    //Cmbch12.Visible  = false;
                    //Cmbch14.Visible  = false;
                    // Cmbch15.Visible  = false;
                    //Cmbch11.Visible  = false;

                    // Set label texts for AN-type
                    label39.Text = "TUph";   // _Label11_0
                    label13.Text = "TVph";
                    label12.Text = "TWph";
                    label40.Text = "WO1";    // _Label10_1
                    label43.Text = "WO2";    // _Label11_1
                    label15.Text = "WO3";
                    label14.Text = "WO4";
                    label51.Text = "-";      // _Label10_2

                    if (_trtnl && Drytype)   // NLL + Dry type
                    {
                        label16.Text = "TC Temp.";
                        label16.Location = new Point(128, label16.Location.Y);
                        label51.Visible = false;   // _Label10_3
                        label13.Visible = false;
                        Cmbch4.Visible = false;
                        Cmbch6.Visible = false;

                        label39.Text = "TUph";   // _Label11_0
                        label13.Text = "TVph";
                        label12.Text = "TWph";
                        label40.Text = "DTUph";  // _Label10_1
                        label43.Text = "TCT";    // _Label11_1
                        label15.Text = "DTWph";
                        label14.Text = "WO4";
                        label51.Text = "-";      // _Label10_2

                        BtnOkChannel.Location = new Point(BtnOkChannel.Location.X, 100);
                        BtnCancelChannel.Location = new Point(BtnCancelChannel.Location.X, 100);
                        GrpChannelSelect.Size = new Size(GrpChannelSelect.Size.Width, 171);
                    }
                    else if (!_trtnl && Drytype)  // LL + Dry type
                    {
                        label16.Text = "TUph";
                        label16.Location = new Point(152, label16.Location.Y);
                        label51.Text = "TVph";   // _Label10_3
                        label51.Location = new Point(39, label51.Location.Y);
                        label13.Text = "TWph";
                        label13.Location = new Point(150, label13.Location.Y);
                        label51.Visible = true;
                        label13.Visible = true;
                        Cmbch4.Visible = true;
                        Cmbch6.Visible = true;

                        BtnOkChannel.Location = new Point(BtnOkChannel.Location.X, 130);
                        BtnCancelChannel.Location = new Point(BtnCancelChannel.Location.X, 130);
                        GrpChannelSelect.Size = new Size(GrpChannelSelect.Size.Width, 200);
                    }
                }

                // Populate channel comboboxes from DB
                SelChannel();

                // Centre and show the channel selection group
                //GrpChannelSelect.Location = new Point(
                //(this.Width - GrpChannelSelect.Width) / 3,
                //((this.Height - GrpChannelSelect.Height) / 2)-200);
                GrpChannelSelect.BringToFront();
                GrpChannelSelect.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnSelectChannel_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void TemperatureRiseTestForm_Load(object sender, EventArgs e)
        {
            LoadAllTransformersAsync();
        }

        private async Task InitializeFormDataAsync()
        {
            txtCooler.Enabled = false;
            try
            {
                await LoadTransformerTestAsync();

                // Load CT Panel — isolated try-catch so a config/connection failure doesn't abort init
                try
                {
                    string strcon = UtilityClass.GetConfig("ConnectionString");
                    var connStr = new Microsoft.Data.SqlClient.SqlConnection(strcon); var ctRepo = new Transformer.Infrastructure.Repositories.TrippingSettingsRepository(
                        new Transformer.Infrastructure.Data.AppDbContext(
                            new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<Transformer.Infrastructure.Data.AppDbContext>()
                                .UseSqlServer(connStr)
                                .Options), _logger);
                    _ctPanel = await ctRepo.GetCTPanelAsync();
                    _resistVI = (_ctPanel?.ResisVI ?? 0) == 1;
                }
                catch (Exception ctEx)
                {
                    _logger.LogError("TemperatureRiseTestForm.InitializeFormDataAsync: CT panel load failed", ctEx);
                }

                if (_ctPanel != null)
                {
                    dtpDate.CustomFormat = _ctPanel.DateFormat ?? "dd/MM/yyyy";

                    bool showChart = (_ctPanel.TrtPolygraph ?? 0) != 1;
                    chart1.Visible = showChart;
                    pbGraph.Visible = !showChart;
                }

                // VB: GradientCorrAtLesserGreaterIavg from DTCTPanel -- field not in TblCTPanel entity; defaults false
                _gradientCorrAtLesserGreaterIavg = false;

                toolTip1.SetToolTip(ChkEditPage, "Check Here To Print Report With Edited Page No.");
                toolTip1.SetToolTip(chkEditPage2, "Check Here To Print Report With Edited Page No.");
                toolTip1.SetToolTip(chkEditPage3, "Check Here To Print Report With Edited Page No.");
                // EditPageNo panel visibility: evaluated below after header is loaded (see header != null block)

                txtival.Text = "30";
                _decimalPlaces = "##0.#0";

                // VB: Comboboxflag = 1 — module-level flag not in current arch
                // VB: tab1save = 1 / tab2save = 1 — local vars in BtnSave1_Click, set there
                // VB: vartaptemp = dttemp.Rows(0)(0) — VB module var not in current arch

                if (RatingUnit == "KVA")
                {
                    label11.Text = "No Load Loss [W]";
                    label12.Text = "Load Loss [W]";
                }
                else if (RatingUnit == "MVA")
                {
                    label11.Text = "No Load Loss [kW]";
                    label12.Text = "Load Loss [kW]";
                }

                BtnDownRated.Visible = false;
                BtnShutDown.Visible = false;
                BtnLog2.Enabled = false;
                _trtnl = false;
                Broseflag = 1;
                rowidentifier = "B";
                pnlStartTime.Visible = false;
                PnlAutoWind.Visible = false;

                if (Drytype)
                {
                    // All these controls are hidden globally by HideUnusedControls — Visible=false redundant but harmless
                    //chkWater.Visible = false;         // hidden globally
                    //Chkwti.Visible = false;           // hidden globally
                    //ChkNoCooler.Visible = false;      // hidden globally
                    //ChkExtTopOilRise.Checked = false; // hidden globally
                    //ChkExtTopOilRise.Visible = false; // hidden globally
                    //ChkThirdTopOil.Checked = false;   // hidden globally
                    //ChkThirdTopOil_CheckedChanged(this, EventArgs.Empty);   // handler not wired
                    //ChkExtTopOilRise_CheckedChanged(this, EventArgs.Empty); // handler not wired
                    //ChkThirdTopOil.Visible = false;   // hidden globally
                    //TxtCB.Visible = false;            // hidden globally
                    //ChkCB.Visible = false;            // hidden globally
                    label10.Visible = false;
                    //TxtRadiators.Visible = false;     // hidden globally
                    //ChkMB.Visible = false;            // hidden globally
                    //txtMB.Visible = false;            // hidden globally
                    //chkt4.Visible = false;            // hidden globally
                    //ChkFiber.Location = new Point(Chkwti.Location.X, Chkwti.Location.Y);  // hidden globally
                    //txtfiber.Location = new Point(TxtWti.Location.X, TxtWti.Location.Y);  // hidden globally
                    //label11.Location = new Point(ChkMB.Location.X, ChkMB.Location.Y);
                    //TxtFans.Location = new Point(txtMB.Location.X, txtMB.Location.Y);     // hidden globally
                    GrpTempDetails.Text = "";
                    label12.Visible = false;
                    CmbShort.Visible = false;
                    label4.Visible = false;
                    cmbRatedCurrent.Visible = false;
                    BtnShowRatedP.Visible = true;
                    PnlRated.Visible = false;
                    BtnShowRatedP.Text = "Show Rated Parameter";
                    ChkMLAndAOT.Visible = false;
                    label11.Visible = false;

                    // Fan visibility: ratedcap1 = _coolingValue; forced cooling when code contains "F" (e.g. "ONAF", "OFAF")
                    bool hasFan = _coolingValue.Contains("F", StringComparison.OrdinalIgnoreCase);
                    label11.Visible = hasFan;
                    TxtFans.Visible = hasFan;
                }
                else
                {
                    ChkMLAndAOT.Visible = false;
                    //chkWater.Visible = true;          // hidden globally
                    //Chkwti.Visible = true;            // hidden globally
                    txtCooler.Text = "1";
                    //ChkNoCooler.Visible = true;       // hidden globally
                    //ChkExtTopOilRise.Visible = true;  // hidden globally
                    //TxtCB.Visible = false;            // hidden globally
                    //ChkCB.Visible = true;             // hidden globally
                    label10.Visible = true;
                    //TxtRadiators.Visible = true;      // hidden globally
                    //ChkMB.Visible = true;             // hidden globally
                    //txtMB.Visible = false;            // hidden globally
                    //chkt4.Visible = true;             // hidden globally
                    GrpTempDetails.Text = "Temperature (°C)";
                    label12.Visible = true;
                    CmbShort.Visible = true;
                    label4.Visible = true;
                    cmbRatedCurrent.Visible = true;
                    BtnShowRatedP.Visible = false;
                    PnlRated.Visible = false;
                    label11.Visible = true;
                    //TxtFans.Visible = true;           // hidden globally
                }

                // Load PT/CT ratios via MasterDataService
                try
                {
                    var ptData = (await _masterDataService.GetDropdownValuesAsync("PT")).ToList();
                    if (!ptData.Any(p => p.Value == "17.32"))
                        ptData.Add(new Dropdown { Id = 0, Value = "17.32" });
                    if (ptData.Any())
                    {
                        CmbPTR.DataSource = ptData;
                        CmbPTR.ValueMember = "Id";
                        CmbPTR.DisplayMember = "Value";
                        if (_transformerTest?.PTRatio > 0)
                            CmbPTR.SelectedValue = _pt;
                        else
                            CmbPTR.SelectedIndex = 0;
                    }
                    SelectCTRatioFromStaticList();
                }
                catch
                {

                }

                // VB: CmbHSfact.Text = "1.3" comes immediately after PTR/CTR, before reference standard
                if (CmbHSfact.Items.Count == 0)
                    CmbHSfact.Items.AddRange(new object[] { "1.3", "1.6", "2.0" });
                CmbHSfact.Text = "1.3";

                // Load reference standards as AutoComplete suggestions for TxtNote4 (VB: dtcombox CmbRefStanderd after CmbHSfact)
                try
                {
                    var refData = (await _masterDataService.GetDropdownValuesAsync("RefStandard")).ToList();
                    if (refData.Any())
                    {
                        var ac = new AutoCompleteStringCollection();
                        foreach (var item in refData) ac.Add(item.Value);
                        TxtNote4.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        TxtNote4.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        TxtNote4.AutoCompleteCustomSource = ac;
                        TxtNote4.Text = _refStdValue;

                        CmbRefStanderd.DataSource = refData;
                        CmbRefStanderd.ValueMember = "Id";
                        CmbRefStanderd.DisplayMember = "Value";
                        if (_transformerTest?.ReferenceStandard > 0)
                            CmbRefStanderd.SelectedValue = _transformerTest.ReferenceStandard;
                        if (CmbRefStanderd.SelectedIndex < 0)
                            CmbRefStanderd.SelectedIndex = 0;

                    }
                    cmbTap.DataSource = null;
                    cmbTap.Items.Clear();

                    bool hasTapChanger = !string.IsNullOrEmpty(_tap) &&
                                         !string.Equals(_tap, "NONE", StringComparison.OrdinalIgnoreCase);
                    if (hasTapChanger)
                    {
                        var llTests = await _loadLossTestRepository.GetAllBySerialAsync(
                            GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1 ?? "");
                        var maxTap = llTests
                            .Where(t => t.Tap.HasValue)
                            .Select(t => t.Tap.Value)
                            .DefaultIfEmpty(0)
                            .Max();
                        cmbTap.Items.Add(maxTap > 0 ? maxTap.ToString() : "NONE");
                    }
                    else
                    {
                        cmbTap.Items.Add("NONE");
                    }

                    if (cmbTap.Items.Count > 0)
                        cmbTap.SelectedIndex = 0;
                }
                catch { }

                GrpChannelSelect.Visible = false;

                // -- Default data from TransformerTest --
                if (_transformerTest != null)
                {
                    if (_transformerTest.Frequency > 0)
                        Txtfreq.Text = _designFrequency.ToString("F2");

                    string tempRiseOil = _transformerTest.TempRise ?? string.Empty;
                    string tempRiseCoil = _transformerTest.TemperatureWinding ?? string.Empty;
                    if (!Drytype)
                    {
                        if (string.IsNullOrWhiteSpace(Txttemp1.Text))
                            Txttemp1.Text = tempRiseOil.Contains("/") ? tempRiseOil.Split("/")[0] : tempRiseOil;
                        if (string.IsNullOrWhiteSpace(Txttemp2.Text))
                            Txttemp2.Text = tempRiseCoil.Contains("/") ? tempRiseCoil.Split("/")[0] : tempRiseCoil;
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(Txttemp1.Text))
                            Txttemp1.Text = tempRiseOil.Contains("/") ? tempRiseOil.Split("/")[0] : tempRiseOil;
                    }

                    if (_transformerTest.PrimaryCurrent > 0 && string.IsNullOrWhiteSpace(cmbRatedCurrent.Text))
                        cmbRatedCurrent.Text = _transformerTest.PrimaryCurrent.ToString();
                }

                // -- Static option lists --
                if (CmbWType.Items.Count == 0)
                    CmbWType.Items.AddRange(new object[] { "3P4W", "3P3W", "1P2W" });
                if (string.IsNullOrWhiteSpace(CmbWType.Text) && CmbWType.Items.Count > 0)
                    CmbWType.Text = "3P4W";

                if (CmbUnit.Items.Count == 0)
                    CmbUnit.Items.AddRange(new object[] { "Ohms", "mOhms" });
                if (string.IsNullOrWhiteSpace(CmbUnit.Text)) CmbUnit.Text = "Ohms";

                if (CmbCurrent.Items.Count == 0)
                    CmbCurrent.Items.AddRange(new object[] { "1A", "10A", "10mA", "100mA" });

                if (CmbResCh1.Items.Count == 0)
                    CmbResCh1.Items.AddRange(new object[] { "2 Ohm", "20 Ohm", "200 Ohm", "2K Ohm", "2m Ohm", "20m Ohm", "200m Ohm" });

                if (CmbResCH2.Items.Count == 0)
                    CmbResCH2.Items.AddRange(new object[] { "2 Ohm", "20 Ohm", "200 Ohm", "2K Ohm", "2m Ohm", "20m Ohm", "200m Ohm" });

                if (cmbHVConnection.Items.Count == 0)
                    cmbHVConnection.Items.AddRange(new object[] { "Ph - Ph", "Ph - N" });
                if (cmbLVConnection.Items.Count == 0)
                    cmbLVConnection.Items.AddRange(new object[] { "Ph - Ph", "Ph - N" });

                // VB: DgTrt.ContextMenuStrip = ContextMenuStrip1 — ContextMenuStrip1 not in current designer

                // ChkExtTopOilRise/ChkThirdTopOil hidden — column always hidden
                //dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;

                // Total loss label
                // LblTotLoss not in current designer - label6 is "Total Losses [kW]"
                label6.Text = (RatingUnit == "KVA") ? "Total Losses [W]" : "Total Losses [kW]";

                Timer4.Enabled = true;

                txtTime.Text = DateTime.Now.ToString("hh:mm:ss");

                BtnLog1.Visible = false;
                BtnLog1.Enabled = false;
                BtnAcquire1.Visible = false;
                BtnSelectChannel.Visible = false;
                //cmbKey.Visible = false;
                // GroupBox1TRT not in current designer - skipped
                // GroupBox1TRT.Visible = false;

                for (int i = 0; i <= dgTrt.Columns.Count - 2; i++)
                    dgTrt.Columns[i].Visible = false;

                TxtFactor.Visible = false;
                dgTrt.Columns[(int)ColumnIndex.KW_1].HeaderText = (RatingUnit == "KVA") ? "Watts" : "KW";
                dgTrt.Columns[(int)ColumnIndex.AVGKV_2].HeaderText = (RatingUnit == "KVA") ? "Avg Volts" : "Avg KV";


                var primaryWdg = (await _masterDataService.GetDropdownValuesAsync("WindingPri")).ToList();
                var secondaryWdg = (await _masterDataService.GetDropdownValuesAsync("WindingSec")).ToList();
                _secondaryWdgList = secondaryWdg;
                cmbSupply.Items.Clear();   // prevent duplicates on second serial-number selection
                foreach (var item in primaryWdg.Concat(secondaryWdg))
                {
                    if (!string.IsNullOrWhiteSpace(item.Value))
                        cmbSupply.Items.Add(item.Value);
                }
                if (cmbSupply.Items.Count > 0 && Drytype)
                    cmbSupply.SelectedValue = _windingPrimaryValue;

                // Phase radio button labels
                if (Phase == "Three")
                {
                    Opt1.Text = "Phase 1";
                    Opt2.Text = "Phase 2";
                    Opt3.Text = "Phase 3";
                }
                else if (Phase == "Single")
                {
                    Opt1.Text = "Phase 1";
                    Opt2.Visible = false;
                    Opt3.Visible = false;
                }

                panel3.Visible = false;
                dgTrt.Columns[(int)ColumnIndex.tAvg_8].ReadOnly = true;
                dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].ReadOnly = true;

                // Load existing TRT header for this serial number
                // Build cmbKey from all Supply × ShortCircuit × Cooling combinations,
                // select the default key (from TransformerTest master values),
                // then populate the form from a saved TRT record if one exists.
                try
                {
                    dgTrt.Columns[dgTrt.ColumnCount - 1].Visible = false;

                    // Suppress all combo events during init so clearing/filling items
                    // cannot cascade into "Select Supply first" or "Select Short Circuit first" guards.
                    _boolFormLoad = false;
                    cmbSupply.Text = string.Empty;          // ensure PopulateFromTransformerTestAsync fires supply event
                    cmbShortCircuit.Items.Clear();
                    cmbShortCircuit.Text = string.Empty;
                    _selectedShortCircuit = string.Empty;

                    // Populate cmbCooling items first so GenerateCmbKeyItems can use them
                    cmbCooling.Items.Clear();
                    FillCoolingCombo();

                    GenerateCmbKeyItems();

                    cmbKey.Visible = cmbKey.Items.Count > 1;
                    label19.Visible = cmbKey.Items.Count > 1;

                    // Determine default key from TransformerTest's default winding/cooling values
                    string defaultKey = GetDefaultKey();

                    // Fetch all saved TRT records for this transformer + lot + serial
                    var allTests = (await _temperatureRiseTestRepository
                        .GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1))
                        .ToList();

                    // Select default key (events already suppressed)
                    if (cmbKey.Items.Contains(defaultKey))
                        cmbKey.SelectedItem = defaultKey;
                    else if (cmbKey.Items.Count > 0)
                        cmbKey.SelectedIndex = 0;

                    _boolFormLoad = true;  // re-enable before populating so handlers work correctly

                    // Populate form from saved record for the selected key, or fresh defaults
                    string selectedKey = cmbKey.Text;
                    var matchedTest = allTests.FirstOrDefault(t =>
                        string.Equals(t.TestKey, selectedKey, StringComparison.OrdinalIgnoreCase));

                    if (matchedTest != null)
                        await PopulateFromExistingTrtAsync(matchedTest);
                    else
                        await SetFreshFormDefaultsAsync();
                }
                catch { }

                // â"€â"€ Instrument / Auto settings â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // DtAuto: load active Power Analyser instrument via InstrumentSettingsService
                try
                {
                    var allInstruments = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();
                    _allInstruments = allInstruments;
                    _paInstrument = allInstruments.FirstOrDefault(i => i.InstrumentType == "Power Analyzer" && i.IsEnabled);

                    _transformerTest = await _transformerRepository.GetByIdAsync(GlobalState.BulkMainID);

                    if (_paInstrument != null)
                    {
                        BtnBrowse1.Enabled = _paInstrument.ConnectionString == "File Transfer"
                                          && _paInstrument.InstrumentName == "PMT 45040"
                                          && _paInstrument.InstrumentType == "PA";
                    }
                    else
                        BtnBrowse1.Enabled = false;

                    // Enable Acquire/Auto buttons if a Temperature Scanner or RTD Module
                    // is active on this PC (replaces vwauto DataTable loop)
                    string hostName = System.Environment.MachineName;
                    bool hasTempScanner = allInstruments.Any(i =>
                        i.IsEnabled &&
                        (i.InstrumentType == "Temperature Scanner" || i.InstrumentType == "RTDModule"));
                    bool hasResMeter = allInstruments.Any(i =>
                        i.IsEnabled && i.InstrumentType == "Resistance Meter");

                    if (hasTempScanner)
                    {
                        BtnAcquire1.Enabled = true;
                        chkauto.Enabled = true;
                    }
                    if (hasResMeter)
                    {
                        BtnAcquire2.Enabled = true;
                        chkauto.Enabled = true;
                    }
                }
                catch { }

                // â"€â"€ wflag: winding flag from existing TRT header or transformer type â"€â"€â"€â"€â"€â"€
                // wflag, FrmTrtTWLoad, frmtrttw, VarPrint are legacy VB globals
                // Replaced: derive winding flag from TemperatureRiseTest header if available
                // wflag = 2 for Two/Single Winding; 1 for three-winding
                // FrmTrtTWLoad / frmtrttw dialog not in current arch - commented
                try
                {
                    var existingTests = await _temperatureRiseTestRepository
                        .GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1);
                    var header = existingTests.OrderBy(x => x.TestKey).FirstOrDefault();

                    if (header != null)
                    {
                        // wflag = Convert.ToInt32(header.WlFlag); -- WlFlag not in entity
                        // TODO: add WlFlag to TemperatureRiseTest entity if needed
                    }
                    else
                    {
                        // VB: type_trafo from DTTParm → TransformerTest.Winding (1=Single, 2=Two, 3=Three)
                        if (_transformerTest != null && _transformerTest.Winding <= 2)
                        {
                            // wflag = 2;
                        }
                        // frmtrttw three-winding dialog - not in current arch
                        // if (FrmTrtTWLoad == false) { frmtrttw.ShowDialog(); ... }
                    }
                }
                catch { }

                // â"€â"€ Winding resistance prerequisite check â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // GetDataTable("select * from resistance where srno=...") replaced with
                // WindingResistanceTest repository check
                // FrmTVTest1.Show() not in current arch - just close form
                // TODO: inject IWindingResistanceTestRepository if strict check needed
                // try
                // {
                //     var wrTests = await _transformerRepository
                //         .GetWindingResistanceBySerialNoAsync(GlobalState.SerialNo);
                //     if (!wrTests.Any())
                //     {
                //         MessageBox.Show("Please perform Winding Resistance Test First.");
                //         this.Hide(); this.Close(); return;
                //     }
                // }
                // catch { }

                // â"€â"€ Hot Losses panel position â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                PnlHotLosses.Location = new System.Drawing.Point(257, 100);
                PnlHotLosses.BringToFront();

                // â"€â"€ Temperature unit label substitution from CT Panel â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // DTCTPanel.Rows[0]["tempin"] -> _ctPanel.TempIn
                // _Label11_0=label39, _Label10_1=label40, Label12=label12 etc. not all present
                // label4, label1_23, label2, label3_0 are designer names
                if (_ctPanel != null)
                {
                    string tempIn = _ctPanel.TempIn ?? "Â°C";
                    label4.Text = label4.Text.Replace("Â°C", tempIn);
                    label1_23.Text = label1_23.Text.Replace("Â°C", tempIn);
                    label2.Text = label2.Text.Replace("Â°C", tempIn);
                    label3_0.Text = label3_0.Text.Replace("Â°C", tempIn);
                    GrpTempDetails.Text = GrpTempDetails.Text.Replace("Â°C", tempIn);
                }

                // â"€â"€ Top Oil column header and ChkThirdTopOil state â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // ChkExtTopOilRise/ChkThirdTopOil hidden — always set default header
                //if (!ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked)
                //{
                //    ChkThirdTopOil.Enabled = false;
                if (!Drytype)
                    dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil";
                //}

                // â"€â"€ Dry-type specific control setup â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                ApplyColumnVisibility();

                // â"€â"€ Supply voltage combobox visibility â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // VB: win_descg1/rated_vol_p2 from DTTParm → TransformerTest.PrimaryOne/SecondaryVoltage
                if (_transformerTest != null)
                {
                    // cmbSuppVolt permanently hidden
                }

                // â"€â"€ Tooltips â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                toolTip1.SetToolTip(chkTestPassed, "Check here to Print Test Passed Satisfactory in Report.");
                toolTip1.SetToolTip(chkAccCriteria, "Check here to Print Acceptance Criteria in Report.");

                // â"€â"€ Resistance unit default â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                CmbUnit.Text = "Ohms";

                // ── Tab 2 / instrument combos ──────────────────────────────────────────────────────
                InitializeTab2Combos();

                // â"€â"€ Position from test table â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // GetDataTable("select position1 from test where srno=... and mno=...")
                // GlobalState.Mno / position not in current arch - skipped
                // TODO: load position via ITestRepository when available
                // int position = 1;

                // â"€â"€ Final column visibility â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // ChkExtTopOilRise/ChkThirdTopOil hidden — column always hidden
                //dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked;
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;

                chkauto.Enabled = true;
                _formLoaded = true;
                list.Add("FrmLoad");

                // cmbKey selection is handled by PopulateFromExistingTrtAsync — no trigger needed here
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.InitializeFormDataAsync", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelRow1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnDelRow1_Click");
                x = 0;
                if (dgTrt.RowCount == 1)
                {
                    MessageBox.Show("First Row Cannot be deleted");
                    return;
                }
                _x = 0;
                {
                    // If nothing is selected default to the last data row
                    if (dgTrt.CurrentRow == null && dgTrt.RowCount > 1)
                        dgTrt.CurrentCell = dgTrt.Rows[dgTrt.RowCount - 1].Cells[0];

                    _i = 0;
                    _intTemp[_i] = Convert.ToInt32(dgTrt.CurrentRow.Index) + 1;
                    _i++;

                    if (dgTrt.Rows.Count >= 1)
                    {
                        string lastType = dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? string.Empty;
                        string prevType = dgTrt.RowCount >= 2
                            ? dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? string.Empty
                            : string.Empty;

                        if (lastType.Contains("D"))
                        {
                            if (prevType.Length > 0 && prevType[0] == 'C')
                            {
                                string avga = dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.AVGA_3].Value?.ToString() ?? string.Empty;
                                string[] strwind = avga.Split(' ');
                                if (strwind.Length > 0) CmbWind.Items.Add(strwind[0]);
                                if (strwind.Length > 0) cmbWinding.Items.Remove(strwind[0]);
                                if (arrlist.Count > 0 && strwind.Length >= 5)
                                    arrlist.Remove(strwind[3] + " " + strwind[4] + "_" + strwind[0]);
                                rowidentifier = "C";
                                BtnDownRated.Visible = false;
                                BtnShutDown.Visible = true;
                            }
                        }
                        if (lastType.Length > 0 && lastType[0] == 'C')
                        {
                            if (prevType.Length > 0 && prevType[0] == 'B')
                            {
                                rowidentifier = "B";
                                BtnDownRated.Visible = true;
                                BtnShutDown.Visible = false;
                            }
                            else
                            {
                                rowidentifier = "C";
                                BtnDownRated.Visible = false;
                                BtnShutDown.Visible = true;
                            }
                        }
                        dgTrt.RowCount -= 1;
                        if (dgTrt.RowCount < 3)
                        {
                            BtnDownRated.Visible = false;
                            BtnShutDown.Visible = false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("There is no row to delete");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // Module1.WriteLog(ex, Module1.FrmName); // Added by neha on 26042018 for Maintaining Exception Log File - commented as Module1 not in current arch
            }
        }

        private void BtnDownRated_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnDownRated_Click");
                if (ByPassDownRated)
                {
                    if (MessageBox.Show("The Test Current is less then 10% Rated Current, Press - " + "\r\n" + " YES - To Shut down Directly. " + "\r\n" + " NO - To Downrated.", "TTP", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        BtnShutDown.Visible = true;
                        BtnDownRated.Visible = false;
                        FlagShutdown = true;
                        PopulateCmbWindItems();
                    }
                    else
                    {
                        rowidentifier = "C";
                        FlagShutdown = false;
                        dgTrt.RowCount += 1;
                        dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                        if (string.IsNullOrEmpty(cmbRatedCurrent.Text))
                        {
                            MessageBox.Show("Please check rated current", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.AVGA_3].Value =
                            "Current reduced to rated current " + FormatRatedCurrent(cmbRatedCurrent.Text);
                        dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.Hour_0].Value =
                            dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.Hour_0].Value;
                        x = dgTrt.RowCount - 1;
                        if (chkauto.Checked)
                        {
                            BtnAcquire1_Click(sender, e);
                        }
                        else
                        {
                            dgTrt.RowCount += 1;
                            dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                        }
                        BtnShutDown.Visible = true;
                        BtnDownRated.Visible = false;
                        PopulateCmbWindItems();
                    }
                }
                else
                {
                    rowidentifier = "C";
                    FlagShutdown = false;
                    dgTrt.RowCount += 1;
                    dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                    dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.AVGA_3].Value =
                        "Current reduced to rated current " + FormatRatedCurrent(cmbRatedCurrent.Text);
                    dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.Hour_0].Value =
                        dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.Hour_0].Value;
                    x = dgTrt.RowCount - 1;
                    if (chkauto.Checked)
                    {
                        BtnLog1_Click(sender, e);
                        Thread.Sleep(1000);
                        BtnAcquire1_Click(sender, e);
                    }
                    else
                    {
                        dgTrt.RowCount += 1;
                        dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                        string prevHour = dgTrt.Rows[dgTrt.Rows.Count - 2].Cells[(int)ColumnIndex.Hour_0].Value?.ToString() ?? string.Empty;
                        if (!string.IsNullOrEmpty(prevHour) && prevHour.Contains(':'))
                        {
                            int hh = int.Parse(prevHour.Split(':')[0]);
                            int mm = int.Parse(prevHour.Split(':')[1]);
                            TimeSpan hours = TimeSpan.Parse(hh + ":" + mm + ":00.00");
                            hours = hours.Add(TimeSpan.FromMinutes(double.Parse(txtival.Text)));
                            dgTrt.Rows[dgTrt.Rows.Count - 1].Cells[(int)ColumnIndex.Hour_0].Value =
                                hours.Hours + ":" + hours.Minutes.ToString("00");
                        }
                    }
                    BtnShutDown.Visible = true;
                    BtnDownRated.Visible = false;
                    PopulateCmbWindItems();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnDownRated_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void PopulateCmbWindItems()
        {
            CmbWind.Items.Clear();
            CmbWind.Items.Add(cmbSupply.Text);

            if (cmbShortCircuit.Text.Contains("+"))
            {
                string[] parts = cmbShortCircuit.Text.Split('+');
                foreach (string p in parts)
                    CmbWind.Items.Add(p.Trim());
            }

            CmbWind.Items.Add(cmbShortCircuit.Text);
            CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text);

            // Three-winding: add third-winding combinations (VB: DTTParm type_trafo "Three")
            if (_transformerTest?.Winding == 3)
            {
                var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
                if (cmbSupply.Text == wdg1 && cmbShortCircuit.Text == wdg2)
                    CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text + "/" + wdg3);
                else if (cmbSupply.Text == wdg1 && cmbShortCircuit.Text == wdg3)
                    CmbWind.Items.Add(cmbSupply.Text + "/" + wdg2 + "/" + cmbShortCircuit.Text);
                else if (cmbSupply.Text == wdg2 && cmbShortCircuit.Text == wdg3)
                    CmbWind.Items.Add(wdg1 + "/" + cmbSupply.Text + "/" + cmbShortCircuit.Text);
            }

            // Mirror the same items into cmbWinding (Tab 2 resistance test)
            cmbWinding.Items.Clear();
            foreach (var item in CmbWind.Items)
                cmbWinding.Items.Add(item);
        }

        private static string FormatRatedCurrent(string text)
        {
            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
                return Math.Round(val, 3).ToString();
            return text;
        }

        private void BtnShutDown_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnShutDown_Click");
                if (TrafoType == "13")
                {
                    CmbWind.Items.Clear();
                    CmbWind.Items.Add(cmbSupply.Text);
                }
                // CmbWind is a DropDownList whose items are rebuilt (and selection cleared) by
                // PopulateCmbWindItems on Down Rated, so the panel would otherwise open blank.
                // Default to the combined supply/short-circuit winding, else the first item.
                if (CmbWind.SelectedIndex < 0 && CmbWind.Items.Count > 0)
                {
                    int combined = CmbWind.Items.IndexOf(cmbSupply.Text + "/" + cmbShortCircuit.Text);
                    CmbWind.SelectedIndex = combined >= 0 ? combined : 0;
                }
                panel3.Visible = true;
                Opt2.Checked = true;
                rowidentifier = "D";
                Timer1.Enabled = false;
                BtnLog1.Enabled = false;
                BtnAcquire1.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnProcedure_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnProcedure_Click");
                // Dim obj As New FrmProcedure - commented as FrmProcedure not in current arch
                // obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // Module1.WriteLog(ex, Module1.FrmName); // Added by neha on 26042018 for Maintaining Exception Log File - commented as Module1 not in current arch
            }
        }

        private void BtnDiagram_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnDiagram_Click"); // Added by Rohini on 11 Jan 2018 to maintain the list of events fired in Form
                isEdit = true;
                //TestKey = cmbKey.Text;
                // FrmDiagram.ShowDialog(); // commented as FrmDiagram not in current arch
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // Module1.WriteLog(ex, Module1.FrmName); // Added by neha on 26042018 for Maintaining Exception Log File - commented as Module1 not in current arch
            }
        }

        private void BtnBrowse1_Click(object sender, EventArgs e)
        {
            if (!RequireCustomerSelected()) return;
            list.Add("BtnBrowse1_Click"); // Added by Rohini on 11 Jan 2018 to maintain the list of events fired in Form
            _hshCells.Clear();
            _hshCells.Add(1, "A");
            _hshCells.Add(2, "B");
            _hshCells.Add(3, "C");
            _hshCells.Add(4, "D");
            _hshCells.Add(5, "E");
            _hshCells.Add(6, "F");
            _hshCells.Add(7, "G");
            _hshCells.Add(8, "H");
            _hshCells.Add(9, "I");
            _hshCells.Add(10, "J");
            _hshCells.Add(11, "K");
            _hshCells.Add(12, "L");
            _hshCells.Add(13, "M");
            _hshCells.Add(14, "N");
            _hshCells.Add(15, "O");
            _hshCells.Add(16, "P");
            _hshCells.Add(17, "Q");
            _hshCells.Add(18, "R");
            _hshCells.Add(19, "S");
            _hshCells.Add(20, "T");
            _hshCells.Add(21, "U");
            _hshCells.Add(22, "V");
            _hshCells.Add(23, "W");
            _hshCells.Add(24, "X");
            _hshCells.Add(25, "Y");
            _hshCells.Add(26, "Z");
            _hshCells.Add(27, "AA");
            _hshCells.Add(28, "AB");
            _hshCells.Add(29, "AC");
            _hshCells.Add(30, "AD");
            _hshCells.Add(31, "AE");
            _hshCells.Add(32, "AF");
            _hshCells.Add(33, "AG");
            _hshCells.Add(34, "AH");
            _hshCells.Add(35, "AI");
            _hshCells.Add(36, "AJ");
            _hshCells.Add(37, "AK");
            _hshCells.Add(38, "AL");
            _hshCells.Add(39, "AM");
            _hshCells.Add(40, "AN");
            _hshCells.Add(41, "AO");
            _hshCells.Add(42, "AP");
            _hshCells.Add(43, "AQ");
            _hshCells.Add(44, "AR");
            _hshCells.Add(45, "AS");
            _hshCells.Add(46, "AT");
            _hshCells.Add(47, "AU");
            _hshCells.Add(48, "AV");
            _hshCells.Add(49, "AW");
            _hshCells.Add(50, "AX");
            _hshCells.Add(51, "AY");
            _hshCells.Add(52, "AZ");
            int tab1save = 0;
            int tab2save = 0;

            if (string.IsNullOrEmpty(cmbSupply.Text))
            {
                MessageBox.Show("Please, Select Supply First.", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbSupply.Focus();
                return;
            }
            if (string.IsNullOrEmpty(CmbShort.Text))
            {
                MessageBox.Show("Please, Select Short First.", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CmbShort.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cmbCooling.Text))
            {
                MessageBox.Show("Please, Select Cooling First.", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbCooling.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cmbTap.Text))
            {
                MessageBox.Show("Please, Select Tap First.", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbTap.Focus();
                return;
            }
            if (string.IsNullOrEmpty(Txtnll.Text) || string.IsNullOrEmpty(Txtll.Text))
            {
                MessageBox.Show("Please, Check the losses for tap value or enter losses .", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dynamic? xlApp = null;
            dynamic? xlWorkBook = null;
            dynamic? xlWorkSheet = null;
            dynamic? range = null;
            dynamic? range1 = null;

            try
            {
                openFileDialog1.Filter = "Excel Files(*.xlsx;*.xls)|*.xlsx;*.xls";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    Application.DoEvents();

                    xlApp = Activator.CreateInstance(Type.GetTypeFromProgID("Excel.Application"));
                    xlWorkBook = xlApp.Workbooks.Open(openFileDialog1.FileName);
                    xlWorkSheet = xlWorkBook.Worksheets["sheet1"];
                    range = xlWorkSheet.UsedRange;

                    //chkt4.Checked = true;  // chkt4 hidden
                    rowidentifier = "B";

                    try
                    {
                        int rowCount = Convert.ToInt32(range.Rows.Count);
                        int columnCount = Convert.ToInt32(range.Columns.Count);

                        for (int rcnt = 13; rcnt <= rowCount; rcnt++)
                        {
                            var headerValue = range.Cells[rcnt, 2].Value;
                            string headerText = headerValue?.ToString() ?? string.Empty;

                            switch (headerText)
                            {
                                case "Time":
                                    for (int ccnt = 5; ccnt <= columnCount; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                            {
                                                if (ccnt != 5)
                                                {
                                                    dgTrt.Rows.Add();
                                                    if (ccnt == 10)
                                                    {
                                                        ByPassDownRated = true;
                                                        BtnDownRated.Visible = true;
                                                    }
                                                }

                                                if (dgTrt.Rows.Count == 0)
                                                    dgTrt.Rows.Add();

                                                DateTime excelTime = DateTime.FromOADate(Convert.ToDouble(cellValue));
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.Hour_0].Value = excelTime.ToString("HH:mm");
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                                            }
                                        }
                                        else
                                        {
                                            var nineValue = range.Cells[9, ccnt].Value;
                                            var elevenValue = range.Cells[11, ccnt].Value;

                                            if (nineValue?.ToString() == "Current Reduce @ rated Current")
                                            {
                                                ByPassDownRated = false;
                                                BtnDownRated_Click(BtnDownRated, new EventArgs());
                                                ByPassDownRated = true;
                                                dgTrt.Rows.RemoveAt(dgTrt.Rows.Count - 1);
                                                _exelRwIndex = "9";
                                                _exelClmIndex = ccnt;
                                            }

                                            if (elevenValue?.ToString() == "1")
                                            {
                                                Opt1.Checked = true;
                                                _exelRwIndex = "11";
                                                _exelClmIndex = ccnt;
                                                FlgSD = false;
                                            }
                                            if (elevenValue?.ToString() == "2")
                                            {
                                                Opt2.Checked = true;
                                                _exelRwIndex = "11";
                                                _exelClmIndex = ccnt;
                                                FlgSD = false;
                                            }
                                            if (elevenValue?.ToString() == "3")
                                            {
                                                Opt3.Checked = true;
                                                _exelRwIndex = "11";
                                                _exelClmIndex = ccnt;
                                                FlgSD = false;
                                            }

                                            bool hasNine = nineValue != null;
                                            bool hasTen = range.Cells[10, ccnt].Value != null;

                                            if (hasNine && hasTen)
                                            {
                                                if (!string.IsNullOrWhiteSpace(cmbSuppVolt.Text) && !string.IsNullOrWhiteSpace(cmbShortCircuit.Text))
                                                    CmbWind.Text = $"{cmbSupply.Text}({cmbSuppVolt.Text})/{cmbShortCircuit.Text}";
                                                else if (!string.IsNullOrWhiteSpace(cmbShortCircuit.Text))
                                                    CmbWind.Text = $"{cmbSupply.Text}/{cmbShortCircuit.Text}";
                                                else
                                                    CmbWind.Text = cmbSupply.Text;

                                                _exelRwIndex = "9";
                                                _exelClmIndex = ccnt;
                                            }
                                            else if (hasNine)
                                            {
                                                if (!string.IsNullOrWhiteSpace(cmbSuppVolt.Text))
                                                    CmbWind.Text = $"{cmbSupply.Text}({cmbSuppVolt.Text})";
                                                else
                                                    CmbWind.Text = cmbSupply.Text;

                                                _exelRwIndex = "9";
                                                _exelClmIndex = ccnt;
                                            }
                                            else if (hasTen)
                                            {
                                                if (!string.IsNullOrWhiteSpace(CmbShort.Text))
                                                    CmbWind.Text = $"{cmbShortCircuit.Text}({CmbShort.Text})";
                                                else
                                                    CmbWind.Text = cmbShortCircuit.Text;

                                                _exelRwIndex = "9";
                                                _exelClmIndex = ccnt;
                                            }

                                            Broseflag = 0;
                                            if (nineValue?.ToString() != "Current Reduce @ rated Current")
                                            {
                                                if (!FlgSD)
                                                {
                                                    _exelRwIndex = rcnt.ToString();
                                                    _exelClmIndex = ccnt;
                                                    BtnOk_Click(btnOk, new EventArgs());
                                                    FlgSD = true;
                                                }
                                            }
                                        }
                                    }
                                    break;

                                case "Watts":
                                    for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.KW_1].Value = cellText;
                                        }
                                    }
                                    break;

                                case "Volts":
                                    for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.AVGKV_2].Value = cellText;
                                        }
                                    }
                                    break;

                                case "Amps":
                                    for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.AVGA_3].Value = cellText;
                                        }
                                    }
                                    break;

                                case "North":
                                    for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.t1_4].Value = cellText;
                                        }
                                    }
                                    break;

                                case "South":
                                    for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.t2_5].Value = cellText;
                                        }
                                    }
                                    break;

                                case "East":
                                    for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.t3_6].Value = cellText;
                                        }
                                    }
                                    break;

                                case "West":
                                    for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                    {
                                        var cellValue = range.Cells[rcnt, ccnt].Value;
                                        if (cellValue != null)
                                        {
                                            _exelRwIndex = rcnt.ToString();
                                            _exelClmIndex = ccnt;
                                            string cellText = cellValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(cellText))
                                                dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.t4_7].Value = cellText;
                                        }
                                    }
                                    break;

                                default:
                                    var firstColumn = range.Cells[rcnt, 1].Value?.ToString() ?? string.Empty;
                                    switch (firstColumn)
                                    {
                                        case "Avg Top Header":
                                            for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                            {
                                                var cellValue = range.Cells[rcnt, ccnt].Value;
                                                if (cellValue != null)
                                                {
                                                    _exelRwIndex = rcnt.ToString();
                                                    _exelClmIndex = ccnt;
                                                    string cellText = cellValue.ToString() ?? string.Empty;
                                                    if (!string.IsNullOrWhiteSpace(cellText))
                                                        dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.IL1_9].Value = Math.Round(Convert.ToDouble(cellText), 2);
                                                }
                                            }
                                            break;

                                        case "Avg Bottom Header":
                                            for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                            {
                                                var cellValue = range.Cells[rcnt, ccnt].Value;
                                                if (cellValue != null)
                                                {
                                                    _exelRwIndex = rcnt.ToString();
                                                    _exelClmIndex = ccnt;
                                                    string cellText = cellValue.ToString() ?? string.Empty;
                                                    if (!string.IsNullOrWhiteSpace(cellText))
                                                        dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.IO1_10].Value = Math.Round(Convert.ToDouble(cellText), 2);
                                                }
                                            }
                                            break;
                                    }
                                    break;
                            }
                        }

                        for (int rcnt = 9; rcnt <= rowCount; rcnt++)
                        {
                            string rowLabel = range.Cells[rcnt, 1].Value?.ToString() ?? string.Empty;
                            if (rowLabel == "Top Oil")
                            {
                                for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                {
                                    var cellValue = range.Cells[rcnt, ccnt].Value;
                                    if (cellValue != null)
                                    {
                                        _exelRwIndex = rcnt.ToString();
                                        _exelClmIndex = ccnt;
                                        string cellText = cellValue.ToString() ?? string.Empty;
                                        if (!string.IsNullOrWhiteSpace(cellText))
                                            dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.TOPOil_13].Value = cellText;
                                    }
                                }
                            }

                            if (rowLabel == "Top Oil")
                            {
                                rcnt++;
                                for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                {
                                    var cellValue = range.Cells[rcnt, ccnt].Value;
                                    if (cellValue != null)
                                    {
                                        _exelRwIndex = rcnt.ToString();
                                        _exelClmIndex = ccnt;
                                        string cellText = cellValue.ToString() ?? string.Empty;
                                        if (!string.IsNullOrWhiteSpace(cellText))
                                            dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.TopOil2_13_54].Value = cellText;
                                    }
                                }
                            }

                            if (rowLabel == "Avg Top Oil")
                            {
                                for (int ccnt = 5; ccnt <= columnCount - 1; ccnt++)
                                {
                                    var cellValue = range.Cells[rcnt, ccnt].Value;
                                    if (cellValue != null)
                                    {
                                        _exelRwIndex = rcnt.ToString();
                                        _exelClmIndex = ccnt;
                                        string cellText = cellValue.ToString() ?? string.Empty;
                                        if (!string.IsNullOrWhiteSpace(cellText))
                                        {
                                            dgTrt.Rows[ccnt - 5].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = cellText;
                                            dgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.AvgTopOil_13_56, ccnt - 5));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Invalid excel file{Environment.NewLine}Please refer to standard excel format.No value on cell( {_hshCells[_exelClmIndex]}{_exelRwIndex}) ", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _logger.LogError("TemperatureRiseTestForm.BtnBrowse1_Click.ExcelRead", ex);
                        ReleaseExcelObjects();
                        return;
                    }

                    BtnSave1_Click(sender, e);

                    int i1 = 31;
                    int j1 = 0;
                    string MaxSec = string.Empty;
                    DateTime vartime = DateTime.Now.Date;
                    int CIndex = 3;

                    for (int varwind = 0; varwind < cmbWinding.Items.Count; varwind++)
                    {
                        var windingValue = cmbWinding.Items[varwind]?.ToString() ?? string.Empty;
                        if (!windingValue.Contains("/"))
                        {
                            cmbWinding.SelectedIndex = varwind;
                            for (int varph = 0; varph < cmbPhase.Items.Count; varph++)
                            {
                                cmbPhase.SelectedIndex = varph;
                                xlWorkSheet = xlWorkBook.Worksheets[cmbPhase.Text];
                                range1 = xlWorkSheet.UsedRange;

                                try
                                {
                                    int range1RowCount = Convert.ToInt32(range1.Rows.Count);
                                    int range1ColCount = Convert.ToInt32(range1.Columns.Count);
                                    for (int i = 31; i <= range1RowCount; i++)
                                    {
                                        var rowValue = range1.Cells[i, 2].Value;
                                        if (rowValue != null)
                                        {
                                            string rowText = rowValue.ToString() ?? string.Empty;
                                            if (!string.IsNullOrWhiteSpace(rowText))
                                                MaxSec = rowText;
                                        }
                                    }

                                    while (!string.IsNullOrWhiteSpace(MaxSec) && Convert.ToDouble(MaxSec) >= Convert.ToDouble(range1.Cells[i1, 2].Value))
                                    {
                                        if (range1.Cells[i1, 2].Value == null)
                                            break;

                                        if (dgTrt2.RowCount == 0)
                                        {
                                            dgTrt2.Rows.Add();
                                            dgTrt2.RowCount = 1;
                                            dgTrt2.Rows[0].Cells[0].Value = vartime.ToString("mm:ss");
                                            dgTrt2.Rows[0].Cells[1].Value = "0";
                                        }
                                        else
                                        {
                                            dgTrt2.RowCount += 1;
                                            var previousTime = DateTime.Parse("00:" + dgTrt2.Rows[dgTrt2.RowCount - 2].Cells[0].Value);
                                            var nextTime = previousTime.AddSeconds(30);
                                            dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[0].Value = nextTime.ToString("mm:ss");
                                            dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[1].Value = (nextTime - DateTime.Today).TotalSeconds.ToString();
                                        }

                                        if (dgTrt2.Rows[j1].Cells[1].Value?.ToString() == range1.Cells[i1, 2].Value?.ToString())
                                        {
                                            dgTrt2.Rows[j1].Cells[2].Value = range1.Cells[i1, varwind == 0 ? 3 : CIndex].Value;
                                            i1++;
                                        }

                                        j1++;
                                    }

                                    BtnExtraPolate_Click(BtnExtraPolate, new EventArgs());
                                    BtnGraph2_Click(BtnGraph2, new EventArgs());
                                    BtnSave2_Click(BtnSave2, new EventArgs());
                                    i1 = 31;
                                    j1 = 0;
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Fail To Import Sheet {cmbPhase.Text}, Please check the value in sheet {cmbPhase.Text}", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    _logger.LogError("TemperatureRiseTestForm.BtnBrowse1_Click.ImportPhase", ex);
                                }
                            }
                            CIndex += 1;
                        }
                    }

                    if (xlApp != null)
                        xlApp.DisplayAlerts = false;

                    ReleaseExcelObjects();

                    tab1save = 1;
                    tab2save = 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid Excel File", "TTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logger.LogError("TemperatureRiseTestForm.BtnBrowse1_Click", ex);
                Application.DoEvents();
                Thread.Sleep(1000);
                ReleaseExcelObjects();
            }

            void ReleaseExcelObjects()
            {
                try
                {
                    if (xlWorkBook != null)
                    {
                        xlWorkBook.Close(false);
                        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook);
                    }
                }
                catch { }

                try
                {
                    if (xlWorkSheet != null)
                        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet);
                }
                catch { }

                try
                {
                    if (range1 != null)
                        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(range1);
                }
                catch { }

                try
                {
                    if (range != null)
                        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(range);
                }
                catch { }

                try
                {
                    if (xlApp != null)
                    {
                        xlApp.Quit();
                        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
                    }
                }
                catch { }
            }
        }

        private async void BtnOk_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnOk_Click");

                // Determine selected phase text before clearing opts
                string strPhase = Opt1.Checked ? Opt1.Text
                                : Opt2.Checked ? Opt2.Text
                                : Opt3.Checked ? Opt3.Text
                                : string.Empty;

                // Validate: nothing selected and not an Excel import
                if (!Opt1.Checked && !Opt2.Checked && !Opt3.Checked
                    && string.IsNullOrWhiteSpace(CmbWind.Text)
                    && Broseflag == 0)
                {
                    MessageBox.Show(
                        $"Invalid excel file\r\nPlease refer to standard excel format. No value on cell( {_hshCells[_exelClmIndex]}{_exelRwIndex} )",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // A shutdown must name its winding: Tab 3 reads the winding back out of the
                // "D/<winding>/<phase>" marker and AVGA_3 label, and silently skips the
                // calculation when it is blank (row saved as "D//Phase 1").
                if (string.IsNullOrWhiteSpace(CmbWind.Text))
                {
                    MessageBox.Show("Please select the winding for shutdown.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CmbWind.Focus();
                    return;
                }

                // Reject a duplicate shutdown for the same winding/phase — a "D" marker row
                // with this exact key already exists (either added earlier this session, or
                // restored into dgTrt from a previously saved test on reopen).
                string shutdownKeyToCheck = "D/" + CmbWind.Text + "/" + strPhase;
                bool alreadyShutDown = dgTrt.Rows.Cast<DataGridViewRow>()
                    .Any(r => !r.IsNewRow
                           && string.Equals(r.Cells[(int)ColumnIndex.x_28].Value?.ToString(),
                                             shutdownKeyToCheck, StringComparison.OrdinalIgnoreCase));
                if (alreadyShutDown)
                {
                    MessageBox.Show($"Shutdown already done on {strPhase} phase for {CmbWind.Text} winding.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add shutdown marker row
                rowidentifier = "D";
                dgTrt.RowCount += 1;
                dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.Hour_0].Value =
                    dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.Hour_0].Value;
                dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value =
                    rowidentifier + "/" + CmbWind.Text + "/" + strPhase;
                if (!string.IsNullOrEmpty(strPhase))
                    dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.AVGA_3].Value =
                        CmbWind.Text + " Winding Shut Down " + strPhase;

                panel3.Visible = false;

                // Resolve metal K constant from winding material (235 copper, 225 aluminium)
                // win_descg1 = _windingPrimaryValue, win_descg2 = _windingSecondaryValue (g3/g4 always empty)
                if (CmbWind.Text == _windingPrimaryValue || CmbWind.Text == _windingSecondaryValue)
                    _metalVal = (double)(_windingMaterialValue.Contains("Al", StringComparison.OrdinalIgnoreCase)
                         ? WindingMaterial.Aluminium
                         : WindingMaterial.Copper);

                // fillandseperatewind → handled by PopulateCmbWindItems() which already mirrors CmbWind into cmbWinding.
                // WindComb string ("HVLV" etc.) is not needed — C# cool-curve repo calls use individual winding names.

                // Track first / second shutdown winding key
                string shutdownKey = rowidentifier + "/" + CmbWind.Text + "/" + strPhase;
                if (string.IsNullOrEmpty(_strFirstShutdown))
                    _strFirstShutdown = shutdownKey;
                else
                    _strSecondShutdown = shutdownKey;

                // Stop timer before any await to prevent concurrent DbContext operations
                Timer1.Enabled = false;

                if (Broseflag == 1)
                    await SaveTab1Async();

                // Populate txtCoolRes / Txtres from WindingResistanceTest based on CmbWind + phase selection
                string phaseNum = Opt1.Checked ? "1" : Opt2.Checked ? "2" : Opt3.Checked ? "3" : "1";
                var wrt = await FetchWrtForTrtAsync(GlobalState.LotId);
                if (wrt != null)
                    ApplyCoolResFromWrt(wrt, CmbWind.Text, phaseNum);

                rowidentifier = Drytype ? "B" : "C";
                Opt1.Checked = false;
                Opt2.Checked = false;
                Opt3.Checked = false;

                // Sync cmbPhase to the confirmed phase before setting cmbWinding so the change event sees both
                if (cmbPhase.Items.Contains(phaseNum))
                    cmbPhase.Text = phaseNum;

                // Default cmbWinding (Tab 2) to the winding just confirmed for shutdown
                if (cmbWinding.Items.Contains(CmbWind.Text))
                    cmbWinding.Text = CmbWind.Text;

                CmbWind.Enabled = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnOk_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        #region Tab 1 — Missing Events (trt-s1)

        private void BtnCancelChannel_Click(object sender, EventArgs e)
        {
            GrpChannelSelect.Visible = false;
        }

        private async void BtnOkChannel_Click(object sender, EventArgs e)
        {
            try
            {
                var channel = new TblChanel();

                if (Drytype)
                {
                    if (_trtnl)
                    {
                        channel.Test = "NLL";
                        channel.CH1 = Cmbch1.Text;
                        channel.CH2 = Cmbch2.Text;
                        channel.CH3 = Cmbch3.Text;
                        channel.CH4 = Cmbch4.Text;
                    }
                    else
                    {
                        channel.Test = "LL";
                        channel.CH1 = Cmbch1.Text;
                        channel.CH2 = Cmbch2.Text;
                        channel.CH3 = Cmbch3.Text;
                        channel.CH4 = Cmbch4.Text;
                        channel.CH5 = Cmbch4.Text;
                        channel.CH6 = Cmbch6.Text;
                    }
                }
                else
                {
                    channel.Test = null;
                    channel.CH1 = Cmbch1.Text;
                    channel.CH2 = Cmbch2.Text;
                    channel.CH3 = Cmbch3.Text;
                    channel.CH4 = Cmbch4.Text;
                    channel.CH5 = Cmbch5.Text;
                    channel.CH6 = Cmbch6.Text;
                    channel.CH7 = Cmbch7.Text;
                    channel.CH8 = Cmbch8.Text;
                    channel.CH9 = Cmbch9.Text;
                }

                await _chanelRepository.UpsertByTestAsync(channel);
                GrpChannelSelect.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnOkChannel_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        public void BtnAddRow1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                if (dgTrt.Rows.Count > 1 && !string.IsNullOrWhiteSpace(txtival.Text))
                {
                    var prevRow = dgTrt.Rows[dgTrt.Rows.Count - 2];
                    string prevTime = prevRow.Cells[(int)ColumnIndex.Hour_0].Value?.ToString() ?? string.Empty;

                    if (!string.IsNullOrWhiteSpace(prevTime))
                    {
                        var parts = prevTime.Split(':');
                        if (parts.Length < 2)
                        {
                            MessageBox.Show("Please enter valid value for hours in (hh:mm) format.");
                            return;
                        }

                        if (!int.TryParse(txtival.Text, out int intervalMinutes))
                        {
                            MessageBox.Show("Please enter valid value for Interval.");
                            txtival.Focus();
                            return;
                        }

                        if (int.TryParse(parts[0], out int hh) && int.TryParse(parts[1], out int mm))
                        {
                            var ts = new TimeSpan(hh, mm, 0).Add(TimeSpan.FromMinutes(intervalMinutes));
                            int newRowIdx = dgTrt.Rows.Add();
                            dgTrt.Rows[newRowIdx].Cells[(int)ColumnIndex.Hour_0].Value = $"{ts.Hours}:{ts.Minutes:00}";
                            dgTrt.Rows[newRowIdx].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                            BtnVisiblity();
                            return;
                        }
                    }
                }

                int idx = dgTrt.Rows.Add();
                dgTrt.Rows[idx].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                BtnVisiblity();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnAddRow1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnVisiblity()
        {
            if (dgTrt.RowCount == 0) return;
            try
            {
                DataGridViewRow lastRow = dgTrt.Rows[dgTrt.RowCount - 1];
                if (lastRow.IsNewRow && dgTrt.RowCount > 1)
                    lastRow = dgTrt.Rows[dgTrt.RowCount - 2];

                string ptype = lastRow.Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? string.Empty;

                bool isDryAn = _coolingValue is "AN" or "ANAN" or "ANAF";
                bool isRegulating = _transformerTest?.Type == 13;

                if (ptype == "B" && dgTrt.RowCount > 3)
                {
                    if (isRegulating || isDryAn)
                    {
                        BtnDownRated.Visible = false;
                        BtnShutDown.Visible = true;
                        BtnShutDown.Enabled = true;
                    }
                    else
                    {
                        BtnDownRated.Visible = true;
                        BtnShutDown.Visible = false;
                    }
                }
                else if (ptype != "B")
                {
                    BtnDownRated.Visible = false;
                    BtnShutDown.Visible = true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnVisiblity", ex);
            }
        }

        private void ChkFactor_CheckedChanged(object sender, EventArgs e)
        {
            TxtFactor.Visible = ChkFactor.Checked;
        }

        private void ChkFiber_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkFiber.Checked)
            {
                txtfiber.ReadOnly = false;
                txtfiber.Enabled = true;
                txtfiber.Text = "0";
                txtfiber.Visible = true;
                // BtnFODetails permanently hidden
            }
            else
            {
                txtfiber.ReadOnly = true;
                txtfiber.Enabled = false;
                txtfiber.Visible = false;
                txtfiber.Text = "0";
                for (int i = (int)ColumnIndex.fo1_29; i <= (int)ColumnIndex.fo16_44; i++)
                    dgTrt.Columns[i].Visible = false;
                BtnFODetails.Visible = false;
            }
            txtfiber_TextChanged(sender, e);
        }

        private void txtfiber_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtfiber.Text, out int count) || count <= 0) return;
            for (int i = (int)ColumnIndex.fo1_29; i < (int)ColumnIndex.fo1_29 + count && i < dgTrt.Columns.Count; i++)
                dgTrt.Columns[i].Visible = ChkFiber.Checked;
        }

        private void ChkPa_CheckedChanged(object sender, EventArgs e)
        {
            // Reset column headers to defaults
            dgTrt.Columns[(int)ColumnIndex.Vrms_21].HeaderText = "Vrms";
            dgTrt.Columns[(int)ColumnIndex.ct1_22].HeaderText = "ct1";
            dgTrt.Columns[(int)ColumnIndex.ct2_23].HeaderText = "ct2";
            dgTrt.Columns[(int)ColumnIndex.ct3_24].HeaderText = "ct3";
            dgTrt.Columns[(int)ColumnIndex.w1_25].HeaderText = "w1";
            dgTrt.Columns[(int)ColumnIndex.w2_26].HeaderText = "w2";
            dgTrt.Columns[(int)ColumnIndex.w3_27].HeaderText = "w3";

            // ChkPa hidden — PA columns always hidden
            //if (ChkPa.Checked) { ... }
            //else
            {
                for (int i = (int)ColumnIndex.Vrms_21; i <= (int)ColumnIndex.w3_27; i++)
                    dgTrt.Columns[i].Visible = false;
            }
        }

        private void Chk2watt_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                list.Add("Chk2watt_CheckedChanged");
                CmbWType.Text = Chk2watt.Checked ? "3P3W" : "3P4W";
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.Chk2watt_CheckedChanged", ex);
            }
        }

        private void CmbWind_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_boolFormLoad) return;
            try
            {
                if (comboBox1.Text == "NL")
                {
                    label12.Visible = false;
                    Txtll.Visible = false;
                    TxtTotalLoss.Visible = false;
                    label1.Text = "Open Circuit";
                    _trtnl = true;
                }
                else if (comboBox1.Text == "LL")
                {
                    label12.Visible = true;
                    Txtll.Visible = true;
                    TxtTotalLoss.Visible = true;
                    label1.Text = "Short Circuit";
                    _trtnl = false;
                }

                // Dry-type: update column headers and visibility for NL vs LL
                if (Drytype)
                {
                    dgTrt.Columns[(int)ColumnIndex.IL1_9].HeaderText = "TUph";
                    dgTrt.Columns[(int)ColumnIndex.IO1_10].HeaderText = "TVph";
                    dgTrt.Columns[(int)ColumnIndex.IL2_11].HeaderText = "TWph";
                    dgTrt.Columns[(int)ColumnIndex.IO2_12].HeaderText = "DTUph";
                    if (comboBox1.Text == "NL")
                    {
                        dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Core Temp";
                        dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].HeaderText = "Core Temp Rise";
                    }
                    else
                    {
                        dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "DTVph";
                        dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].HeaderText = "DTWph";
                        dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].HeaderText = "Avg Rise Temp";
                    }

                    // Re-apply dry-type column visibility for the new NL/LL mode
                    HideAndSetDryTypeControls();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.CmbWind_SelectedIndexChanged", ex);
            }
        }

        private void TxtWti_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(TxtWti.Text, out int count)) count = 0;
            dgTrt.Columns[(int)ColumnIndex.OT1_15].Visible = count >= 1;
            dgTrt.Columns[(int)ColumnIndex.WTI1_16].Visible = count >= 2;
            dgTrt.Columns[(int)ColumnIndex.WTI2_17].Visible = count >= 3;
            dgTrt.Columns[(int)ColumnIndex.WTI3_18].Visible = count >= 4;
            dgTrt.Columns[(int)ColumnIndex.WTI4_19].Visible = count >= 5;
            dgTrt.Columns[(int)ColumnIndex.WTI5_20].Visible = count >= 6;
            dgTrt.Columns[(int)ColumnIndex.WTI6_21].Visible = count >= 7;
        }

        private void txtMB_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMB.Text, out int count)) return;
            if (!ChkMB.Checked) return;
            dgTrt.Columns[(int)ColumnIndex.MB1_45].Visible = count >= 1;
            dgTrt.Columns[(int)ColumnIndex.MB2_46].Visible = count >= 2;
        }

        private void TxtCB_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(TxtCB.Text, out int count)) return;
            if (!ChkCB.Checked) return;
            dgTrt.Columns[(int)ColumnIndex.CB1_47].Visible = count >= 1;
            dgTrt.Columns[(int)ColumnIndex.CB2_48].Visible = count >= 2;
            dgTrt.Columns[(int)ColumnIndex.CB3_49].Visible = count >= 3;
        }

        private void DgTrt_Paint(object sender, PaintEventArgs e)
        {
            // MergeCell logic removed: it painted white over every "C"/"D" row
            // (all regular readings) when AVGA_3 had a value, hiding cell borders
            // and all column values. No special merged-label rows exist in this form.
        }

        private void DgTrt_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var row = dgTrt.Rows[e.RowIndex];
            string rowType = row.Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? string.Empty;
            string avga = row.Cells[(int)ColumnIndex.AVGA_3].Value?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(avga)) return;

            // Mirror VB: Left(x_28, 1) = "C" or "D"
            char first = rowType.Length > 0 ? rowType[0] : '\0';
            if (first != 'C' && first != 'D') return;

            // Only span label rows — numeric AVGA_3 values are real measurements, not messages
            if (double.TryParse(avga, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out _)) return;

            // When RowHeadersVisible=false the header width is not rendered;
            // using RowHeadersWidth here would shift the paint right and leave the first column uncovered.
            int headerOffset = dgTrt.RowHeadersVisible ? dgTrt.RowHeadersWidth : 0;

            var rowRect = new Rectangle(
                e.RowBounds.Left + headerOffset,
                e.RowBounds.Top,
                e.RowBounds.Width - headerOffset,
                e.RowBounds.Height);

            // Fill the entire row white to cover all cell contents (VB: Brushes.White)
            e.Graphics.FillRectangle(Brushes.White, rowRect);

            // Draw a border around the full merged row
            using var borderPen = new Pen(Color.FromArgb(140, 140, 140), 1);
            e.Graphics.DrawRectangle(borderPen,
                new Rectangle(rowRect.X, rowRect.Y, rowRect.Width - 1, rowRect.Height - 1));

            // Draw the message text
            TextRenderer.DrawText(
                e.Graphics,
                avga,
                dgTrt.DefaultCellStyle.Font ?? dgTrt.Font,
                Rectangle.Inflate(rowRect, -6, -1),
                dgTrt.DefaultCellStyle.ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void DgTrt_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                list.Add("DgTrt_ColumnHeaderMouseDoubleClick");
                _clmindx = e.ColumnIndex;
                _txtHeaderChange.Text = dgTrt.Columns[e.ColumnIndex].HeaderText;

                // Position the textbox near the mouse, anchored to the dgTrt panel
                Point gridPos = dgTrt.Parent?.PointToClient(MousePosition) ?? MousePosition;
                _txtHeaderChange.Location = new Point(gridPos.X - 10, 295);
                _txtHeaderChange.BringToFront();
                _txtHeaderChange.Visible = true;
                _txtHeaderChange.Focus();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.DgTrt_ColumnHeaderMouseDoubleClick", ex);
            }
        }

        private void TxtHeaderChange_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyHeaderChange();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                _txtHeaderChange.Visible = false;
            }
        }

        private void TxtHeaderChange_Leave(object sender, EventArgs e)
        {
            ApplyHeaderChange();
        }

        private void ApplyHeaderChange()
        {
            if (!_txtHeaderChange.Visible) return;
            try
            {
                if (_clmindx >= 0 && _clmindx < dgTrt.Columns.Count)
                    dgTrt.Columns[_clmindx].HeaderText = _txtHeaderChange.Text;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.ApplyHeaderChange", ex);
            }
            finally
            {
                _txtHeaderChange.Visible = false;
            }
        }

        #endregion

        #region Tab navigation

        private async void SSTab1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (SSTab1.SelectedIndex != 0 && !RequireCustomerSelected())
                {
                    SSTab1.SelectedIndex = 0;
                    return;
                }

                if (SSTab1.SelectedIndex == 2 && _fromTabIndex1)
                {
                    // ── Tab 3: Temperature Determination (arrived from Tab 2) ─────────────
                    _crow = 0;
                    dgTrt3.Rows.Clear();
                    dgTrt3.Columns.Clear();
                    tgrid3();
                    btnPrint3.Enabled = true;

                    int intF = 0;
                    _k = 0;
                    _stra = new string[9];

                    // Build winding-phase columns based on phases that have actual data in DB.
                    // All-phase data → 6 cols; phase-2 only → HV-2, LV-2; etc.
                    // Falls back to selected phase when no trt_cool_curve rows exist yet.
                    var dbPhases = (await _temperatureRiseTestRepository.GetDistinctPhasesAsync(
                        GlobalState.BulkMainID, GlobalState.LotId,
                        GlobalState.SerialNo1 ?? "", cmbKey.Text.Trim())).ToList();
                    if (!dbPhases.Any())
                        dbPhases.Add(cmbPhase.Text.Trim());

                    // If the user left cmbPhase on a phase that has no saved cool-curve data,
                    // silently advance to the first phase that does so Tab 3 is not empty.
                    if (dbPhases.Any() && !dbPhases.Contains(cmbPhase.Text.Trim()))
                    {
                        string validPhase = dbPhases[0];
                        _boolFormLoad = false;
                        if (!cmbPhase.Items.Contains(validPhase)) cmbPhase.Items.Add(validPhase);
                        cmbPhase.SelectedItem = validPhase;
                        _boolFormLoad = true;
                        await LoadTab2DataAsync();
                    }

                    foreach (var item in cmbWinding.Items)
                    {
                        string itemText = cmbWinding.GetItemText(item);
                        if (itemText.Contains('/')) continue;
                        foreach (string ph in dbPhases)
                        {
                            if (_k < _stra.Length)
                                _stra[_k++] = itemText + "-" + ph;
                        }
                    }

                    intF = _stra.Count(s => s != null);
                    if (dgTrt3.Columns.Count > 1) dgTrt3.Columns[1].Width = 400;
                    if (dgTrt3.Columns.Count > 2) dgTrt3.Columns[2].Width = 100;

                    for (int col = 0; col < intF; col++)
                    {
                        dgTrt3.ColumnCount++;
                        int colIdx = 3 + col;
                        if (colIdx < dgTrt3.Columns.Count)
                        {
                            dgTrt3.Columns[colIdx].Width = 150;
                            dgTrt3.Columns[colIdx].HeaderText = _stra[col]!;
                            if (dgTrt3.Rows.Count > 0)
                                dgTrt3.Rows[0].Cells[dgTrt3.ColumnCount - 1].Value =
                                    _stra[col]!.Split('-')[0];
                        }
                    }
                    if (dgTrt3.Columns.Count > 2) dgTrt3.Columns[2].HeaderText = "Unit";
                    foreach (DataGridViewColumn c in dgTrt3.Columns)
                        c.SortMode = DataGridViewColumnSortMode.NotSortable;

                    _sdown = 0;

                    // Local helpers shared by both cooling loops
                    string S2(object? v) => (v?.ToString() ?? "").Replace("'", "''");
                    string BuildWinresQuery() =>
                        $"SELECT DISTINCT windres FROM trt_cool_curve " +
                        $"WHERE trsrno='{S2(GlobalState.SerialNo1)}' AND supp='{S2(cmbSupply.Text)}' " +
                        $"AND [short]='{S2(cmbShortCircuit.Text)}' " +
                        $"AND coolc LIKE '{S2(cmbSupply.Text)}%' " +
                        $"AND phase='{S2(cmbPhase.Text)}' AND dry='{S2(comboBox1.Text)}'";

                    // Apply DtWinres override: if DB windres matches txtCoolRes1, prefer txtCoolRes1
                    void ApplyWinresOverride()
                    {
                        var dt = QueryDataTable(BuildWinresQuery());
                        if (dt.Rows.Count > 0 &&
                            txtCoolRes1.Text == dt.Rows[0][0]?.ToString())
                            _windr = ParseDouble(txtCoolRes1.Text);
                    }

                    // Read hotr from dgTrt2 or polynomial fit
                    double ReadHotr(string windingForPoly)
                    {
                        if ((_ctPanel?.TrtPolygraph ?? 0) == 0)
                            return _resistVI
                                ? ParseDouble(dgTrt2.Rows[0].Cells[5].Value?.ToString())
                                : ParseDouble(dgTrt2.Rows[0].Cells[3].Value?.ToString());
                        _varPolyWinding = findresistance_Polynomial(windingForPoly).ToString(
                            System.Globalization.CultureInfo.InvariantCulture);
                        return ParseDouble(_varPolyWinding);
                    }

                    // SetupWinding: prepare crow/windres/sdown/hotr for one winding
                    // (standard polygraph-aware hotr — same as VB non-OFWF / OFWF second call pattern)
                    void SetupWinding(int tt, string winding)
                    {
                        _crow = tt;
                        windres(winding.Trim());
                        ApplyWinresOverride();
                        txtCoolRes1.Text = _windr.ToString();
                        Txtres.Text = _windt.ToString();
                        _lrow = _i;
                        _sdown++;
                        if (dgTrt2.RowCount > 0)
                            _hotr = ReadHotr(winding);
                    }

                    // SetupWindingOfwfFirst: OFWF compound supply call — VB always reads DgTrt2
                    // directly (bypasses trt_polygraph flag). Only called when dgTrt2.RowCount > 0.
                    void SetupWindingOfwfFirst(int tt, string winding)
                    {
                        _crow = tt;
                        windres(winding.Trim());
                        ApplyWinresOverride();
                        txtCoolRes1.Text = _windr.ToString();
                        Txtres.Text = _windt.ToString();
                        _lrow = _i;
                        _sdown++;
                        // VB OFWF first call: hotr = DgTrt2 cell directly (no polygraph check)
                        _hotr = _resistVI
                            ? ParseDouble(dgTrt2.Rows[0].Cells[5].Value?.ToString())
                            : ParseDouble(dgTrt2.Rows[0].Cells[3].Value?.ToString());
                    }

                    // ── Non-OFWF loop ─────────────────────────────────────────────────────
                    // Maps to VB SSTab1_Click lines 7571-7764 (udtr called at 7634/7678/7680/7711/7757/7759)
                    // coolBase strips the KVA suffix (e.g. "ONAN/100" → "ONAN") so type comparisons work.
                    string coolBase = (cmbCooling.Text?.Split('/').FirstOrDefault() ?? "").Trim().ToUpper();
                    if (coolBase != "OFWF")
                    {
                        // VB: DTTParm.rated_vol_p2 → C#: TransformerTest.SecondaryVoltage
                        bool hasRatedVolP2 = (_transformerTest?.SecondaryVoltage ?? 0) > 0;

                        for (int tt = 0; tt < dgTrt.Rows.Count; tt++)
                        {
                            string rowType = (dgTrt.Rows[tt].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "").Split('/')[0];
                            double t1val = ParseDouble(dgTrt.Rows[tt].Cells[(int)ColumnIndex.t1_4].Value?.ToString());
                            if (rowType != "D") continue;  //|| t1val != 0

                            string avga = (dgTrt.Rows[tt].Cells[(int)ColumnIndex.AVGA_3].Value?.ToString() ?? "").Trim();
                            _ph = (int)ParseDouble(avga.Length > 0 ? avga[^1].ToString() : "0");
                            int hasSpos = avga.IndexOf('/') + 1; // VB: InStr(1, Trim(AVGA_3), Chr(47))
                            string wt, wt1 = "";

                            // Build wt / wt1 matching VB DTTParm rated_vol_p2 logic
                            if (hasSpos > 0)
                            {
                                if (cmbShortCircuit.Text == "LV1+LV2")
                                {
                                    wt = avga.Length >= 10 ? avga[..10] : avga;
                                }
                                else if (hasRatedVolP2)
                                {
                                    // VB rated_vol_p2 != 0: wt strips voltage "(…)" suffix; wt1 keeps it
                                    string avga0 = avga.Split(' ')[0];
                                    string avga0Slash = avga0.Split('/')[0];   // part before "/"
                                    wt = avga0Slash.Split('(')[0];             // part before "(" too
                                    wt1 = avga0Slash;                           // keep "(…"
                                    if (avga0Slash.Contains('('))
                                        _dSuppVolt = avga0Slash[(avga0Slash.IndexOf('(') + 1)..].TrimEnd(')');
                                }
                                else
                                {
                                    wt = avga.Length >= 6 ? avga[..6] : avga;
                                }
                            }
                            else
                            {
                                wt = avga.Split(' ').FirstOrDefault() ?? avga;
                                if (hasRatedVolP2)
                                    wt1 = (avga.Split(' ').FirstOrDefault() ?? avga).Split('/')[0];
                            }

                            if (wt.Length > 3 && wt.Contains('/'))
                            {
                                // Compound "HV/LV" type — extract winding + phase parts
                                if (avga.Contains('/'))
                                {
                                    wt = wt.Split('/')[0];
                                    _phaseTrt = avga.Length >= 7 ? avga[^7..] : avga;
                                }
                                cmbWinding.Text = wt.Trim().ToUpper();
                                if (cmbPhase.Items.Contains(_phaseTrt)) cmbPhase.SelectedItem = _phaseTrt;
                                await LoadTab2DataAsync();

                                if (dgTrt2.RowCount > 0)
                                {
                                    // VB 7634: udtr(crow, wt) — supply winding first
                                    SetupWinding(tt, cmbSupply.Text.Trim());
                                    await udtr(_crow, cmbSupply.Text.Trim());

                                    // VB 7678/7680: udtr(crow, LV1 or CmbShortCircuit)
                                    string scWind = cmbShortCircuit.Text == "LV1+LV2" ? "LV1" : cmbShortCircuit.Text;
                                    cmbWinding.Text = scWind;
                                    await LoadTab2DataAsync();
                                    SetupWinding(tt, scWind.Trim());
                                    if (cmbShortCircuit.Text == "LV1+LV2")
                                        await udtr(_crow, cmbWinding.Text);       // VB 7678: CmbWinding.Text = "LV1"
                                    else
                                        await udtr(_crow, cmbShortCircuit.Text);  // VB 7680

                                    // VB 7711: udtr(crow, CmbWinding.Text="LV2") — LV1+LV2 only
                                    if (cmbShortCircuit.Text == "LV1+LV2")
                                    {
                                        cmbWinding.Text = "LV2";
                                        await LoadTab2DataAsync();
                                        SetupWinding(tt, "LV2");
                                        await udtr(_crow, cmbWinding.Text);       // VB 7711
                                    }
                                }
                            }
                            else if (wt.Length <= 3 || wt.Contains('('))
                            {
                                // Simple winding — VB: rated_vol_p2 controls whether to use wt or wt1
                                if (hasRatedVolP2 && !string.IsNullOrEmpty(wt1))
                                {
                                    cmbWinding.Text = wt1;
                                    await LoadTab2DataAsync();
                                    if (dgTrt2.RowCount > 0)
                                    {
                                        SetupWinding(tt, wt1.Trim());
                                        await udtr(_crow, wt1);   // VB 7757: udtr(crow, wt1) when rated_vol_p2 != 0
                                    }
                                }
                                else
                                {
                                    cmbWinding.Text = wt;
                                    await LoadTab2DataAsync();
                                    if (dgTrt2.RowCount > 0)
                                    {
                                        SetupWinding(tt, wt.Trim());
                                        await udtr(_crow, wt);    // VB 7759: udtr(crow, wt) when rated_vol_p2 == 0
                                    }
                                }
                            }
                        }
                    }

                    // ── OFWF loop ─────────────────────────────────────────────────────────
                    // Maps to VB SSTab1_Click lines 7766-7869 (udtr called at 7805/7833/7865)
                    if (coolBase == "OFWF")
                    {
                        for (int tt = 0; tt < dgTrt.Rows.Count; tt++)
                        {
                            string rowType = dgTrt.Rows[tt].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "";
                            double t1val = ParseDouble(dgTrt.Rows[tt].Cells[(int)ColumnIndex.t1_4].Value?.ToString());
                            if (!rowType.Contains('D') || t1val != 0) continue;

                            string avga = (dgTrt.Rows[tt].Cells[(int)ColumnIndex.AVGA_3].Value?.ToString() ?? "").Trim();
                            _ph = (int)ParseDouble(avga.Length > 0 ? avga[^1].ToString() : "0");
                            bool hasSpos = avga.Contains('/');
                            string wt = hasSpos
                                ? (avga.Length >= 6 ? avga[..6] : avga)
                                : (avga.Length >= 3 ? avga[..3] : avga);

                            if (wt.Length > 3)
                            {
                                cmbWinding.Text = cmbSupply.Text;
                                await LoadTab2DataAsync();
                                if (dgTrt2.RowCount > 0)
                                {
                                    // VB 7805: OFWF supply — reads DgTrt2 directly, bypasses polygraph
                                    SetupWindingOfwfFirst(tt, cmbSupply.Text.Trim());
                                    await udtr(_crow, cmbSupply.Text);        // VB 7805

                                    // VB 7833: OFWF shortcircuit — standard polygraph-aware hotr
                                    cmbWinding.Text = cmbShortCircuit.Text;
                                    await LoadTab2DataAsync();
                                    SetupWinding(tt, cmbShortCircuit.Text.Trim());
                                    await udtr(_crow, cmbShortCircuit.Text);  // VB 7833
                                }
                            }
                            else if (wt.Length <= 3)
                            {
                                cmbWinding.Text = wt;
                                await LoadTab2DataAsync();
                                if (dgTrt2.RowCount > 0)
                                {
                                    // VB 7865: OFWF simple winding
                                    SetupWinding(tt, wt.Trim());
                                    await udtr(_crow, wt);    // VB 7865
                                }
                            }
                        }
                    }

                    // Check6 is always false — hot-spot rows already hidden in tgrid3()

                    // ── Update trt_header with calculated results (non-Drytype only) ───────
                    if (!Drytype)
                    {
                        var str = new System.Text.StringBuilder("update trt_header set ");
                        string SH(object? v) => (v?.ToString() ?? "").Replace("'", "''");
                        for (int k2 = 3; k2 < dgTrt3.ColumnCount; k2++)
                        {
                            if (k2 == 3)
                            {
                                for (int j = 0; j < dgTrt3.RowCount; j++)
                                {
                                    string cell1 = dgTrt3.Rows[j].Cells[1].Value?.ToString() ?? "";
                                    string cellK = dgTrt3.Rows[j].Cells[k2].Value?.ToString() ?? "";
                                    string cell0K = dgTrt3.Rows.Count > 0 ? dgTrt3.Rows[0].Cells[k2].Value?.ToString() ?? "" : "";
                                    if (cell1 == "Top Oil Temp. Rise at Total Losses" || cell1 == "Top Oil Temp. Rise")
                                    {
                                        str.Append($"otres='{SH(cellK)}',shutdown1='{SH(cell0K)}'");
                                    }
                                    if (cell1 == "Winding Temp. Rise" || cell1 == "Winding Temp.Rise")
                                        str.Append($",wtres='{SH(cellK)}'");
                                    // Check6 always false — omit hotres
                                }
                            }
                            if (k2 == 4)
                            {
                                for (int j = 0; j < dgTrt3.RowCount; j++)
                                {
                                    string cell1 = dgTrt3.Rows[j].Cells[1].Value?.ToString() ?? "";
                                    string cellK = dgTrt3.Rows[j].Cells[k2].Value?.ToString() ?? "";
                                    string cell0K = dgTrt3.Rows[0].Cells[k2].Value?.ToString() ?? "";
                                    if ((cell1 == "Top Oil Temp. Rise" || cell1 == "Top Oil Temp. Rise at Total Losses")
                                        && !str.ToString().Contains("otres1"))
                                    {
                                        str.Append($",otres1='{SH(cellK)}',shutdown2='{SH(cell0K)}'");
                                    }
                                    if (cell1 == "Winding Temp. Rise" || cell1 == "Winding Temp.Rise")
                                        str.Append($",wtres1='{SH(cellK)}'");
                                }
                            }
                            if (k2 == 5)
                            {
                                for (int j = 0; j < dgTrt3.RowCount; j++)
                                {
                                    string cell1 = dgTrt3.Rows[j].Cells[1].Value?.ToString() ?? "";
                                    string cellK = dgTrt3.Rows[j].Cells[k2].Value?.ToString() ?? "";
                                    string cell0K = dgTrt3.Rows[0].Cells[k2].Value?.ToString() ?? "";
                                    if (cell1 == "Top Oil Temp. Rise")
                                        str.Append($",otres2='{SH(cellK)}',shutdown3='{SH(cell0K)}'");
                                    if (cell1 == "Winding Temp. Rise" || cell1 == "Winding Temp.Rise")
                                        str.Append($",wtres2='{SH(cellK)}'");
                                }
                            }
                        }
                        if (dgTrt3.ColumnCount > 3)
                        {
                            str.Append($" WHERE trsrno='{SH(GlobalState.SerialNo1)}' AND ll_key='{SH(cmbKey.Text)}'");
                            ExecSql(str.ToString());
                        }
                    }

                    // Hide rows 2 and 3 for single-phase trafo type 13
                    if (TrafoType == "13" && dgTrt3.Rows.Count > 3)
                    {
                        dgTrt3.Rows[2].Visible = false;
                        dgTrt3.Rows[3].Visible = false;
                    }

                    // Rebuild temp_trt_det from current dgTrt3 content
                    string sn3 = (GlobalState.SerialNo1 ?? "").Replace("'", "''");
                    string lk3 = cmbKey.Text.Replace("'", "''");
                    ExecSql($"DELETE FROM temp_trt_det WHERE MainId={GlobalState.BulkMainID} AND LotId={GlobalState.LotId} AND trsrno='{sn3}' AND workno='{lk3}'");
                    for (int j = 0; j < dgTrt3.RowCount; j++)
                    {
                        if (!dgTrt3.Rows[j].Visible) continue;
                        if (string.IsNullOrEmpty(dgTrt3.Rows[j].Cells[0].Value?.ToString())) continue;
                        string CV(int col) => (dgTrt3.ColumnCount > col
                            ? dgTrt3.Rows[j].Cells[col].Value?.ToString() ?? "" : "").Replace("'", "''");
                        string f4 = dgTrt3.ColumnCount >= 4 ? $"'{CV(3)}'" : "''";
                        string f5 = dgTrt3.ColumnCount >= 5 ? $"'{CV(4)}'" : "''";
                        string f6 = dgTrt3.ColumnCount >= 6 ? $"'{CV(5)}'" : "''";
                        string f7 = dgTrt3.ColumnCount >= 7 ? $"'{CV(6)}'" : "''";
                        string f8 = dgTrt3.ColumnCount >= 8 ? $"'{CV(7)}'" : "''";
                        string f9 = dgTrt3.ColumnCount >= 9 ? $"'{CV(8)}'" : "''";
                        ExecSql(
                            $"INSERT INTO temp_trt_det(trsrno,workno,F1,F2,F3,F4,F5,F6,F7,F8,F9,cname4,LotId,MainId) VALUES(" +
                            $"'{sn3}','{lk3}','{CV(0)}','{CV(1)}','{CV(2)}',{f4},{f5},{f6},{f7},{f8},{f9},'{j}','{GlobalState.LotId}','{GlobalState.BulkMainID}')");
                    }

                    // Save winding names (HV, LV, ...) together with the det rows, so reports
                    // printed from other forms (combined report) get them without Tab-3 Print.
                    if (dgTrt3.RowCount > 0)
                        ExecSql(BuildTrt3WindingHeaderSql(GlobalState.SerialNo1 ?? "", cmbKey.Text));

                    _fromTabIndex1 = false;
                }
                else if (SSTab1.SelectedIndex == 1)
                {
                    // ── Tab 2: Resistance Extrapolation ──────────────────────────────────
                    _fromTabIndex1 = true;

                    // Restore saved winding/phase/dry selections and load grid data
                    await RestoreTab2SelectionAsync();

                    if (cmbWinding.SelectedIndex == -1)
                    {
                        MessageBox.Show("Please Shut down first.");
                        SSTab1.SelectTab(0);
                        return;
                    }
                    cmbWinding.Focus();
                }
                else if (SSTab1.SelectedIndex == 2 && !_fromTabIndex1)
                {
                    // ── Tab 3: Direct navigation (Tab 2 was never visited) ────────────────
                    // Load Tab 2 data first so dgTrt2 is populated, then run the full
                    // Tab 3 calculation exactly as if the user had come through Tab 2.
                    btnPrint3.Enabled = true;
                    await RestoreTab2SelectionAsync();
                    if (cmbWinding.SelectedIndex == -1)
                    {
                        MessageBox.Show("Please Shut down first.");
                        SSTab1.SelectTab(0);
                        return;
                    }
                    _fromTabIndex1 = true;
                    SSTab1_SelectedIndexChanged(sender, e);
                }
                else
                {
                    // ── Tab 0 or other — clear Tab 3 ─────────────────────────────────────
                    dgTrt3.Rows.Clear();
                    dgTrt3.Columns.Clear();
                    _k = 0;
                    btnPrint3.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.SSTab1_SelectedIndexChanged", ex);
            }
        }

        // ── Tab 3 / Tab navigation helpers ───────────────────────────────────────────

        /// <summary>
        /// Upsert of the temp_trt_header row for the Temperature Determination report:
        /// writes winding names (HV, LV, ...) from dgTrt3 row 0, columns 3..8 into
        /// wind_h1..wind_h6. Never touches h1..h20, which Save owns (Tab-1 captions t1, t2, ...).
        /// </summary>
        private string BuildTrt3WindingHeaderSql(string serialNo, string llKey)
        {
            string S(object? v) => (v?.ToString() ?? "").Replace("'", "''");
            string W(int col) => col < dgTrt3.Columns.Count && col < dgTrt3.Rows[0].Cells.Count
                ? $"'{S(dgTrt3.Rows[0].Cells[col].Value)}'" : "NULL";
            string w1 = W(3), w2 = W(4), w3 = W(5), w4 = W(6), w5 = W(7), w6 = W(8);

            string where = $"MainId={GlobalState.BulkMainID} AND LotId={GlobalState.LotId} AND trsrno='{S(serialNo.Trim())}' AND ll_key='{S(llKey.Trim())}'";
            return $"IF EXISTS (SELECT 1 FROM temp_trt_header WHERE {where}) " +
                   $"UPDATE temp_trt_header SET dual='{S(CmbShort.Text)}', " +
                   $"totr='{S(Txttemp1.Text)}', mwtr='{S(Txttemp2.Text)}', hstr='{S(Txttemp3.Text)}', " +
                   $"supp='{S(cmbSupply.Text)}', short='{S(cmbShortCircuit.Text)}', cool_type='{S(cmbCooling.Text)}', " +
                   $"wind_h1={w1}, wind_h2={w2}, wind_h3={w3}, wind_h4={w4}, wind_h5={w5}, wind_h6={w6} " +
                   $"WHERE {where} " +
                   $"ELSE INSERT INTO temp_trt_header(MainId,LotId,trsrno,ll_key,dual,totr,mwtr,hstr,supp,short,cool_type,heading," +
                   $"wind_h1,wind_h2,wind_h3,wind_h4,wind_h5,wind_h6) VALUES(" +
                   $"{GlobalState.BulkMainID},{GlobalState.LotId},'{S(serialNo.Trim())}','{S(llKey.Trim())}','{S(CmbShort.Text)}'," +
                   $"'{S(Txttemp1.Text)}','{S(Txttemp2.Text)}','{S(Txttemp3.Text)}'," +
                   $"'{S(cmbSupply.Text)}','{S(cmbShortCircuit.Text)}','{S(cmbCooling.Text)}','Temperature Rise Test'," +
                   $"{w1},{w2},{w3},{w4},{w5},{w6})";
        }

        // Executes a non-query SQL statement against the configured connection.
        private void ExecSql(string sql)
        {
            try
            {
                using var con = new Microsoft.Data.SqlClient.SqlConnection(
                    UtilityClass.GetConfig("ConnectionString"));
                con.Open();
                using var cmd = con.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TemperatureRiseTestForm.ExecSql: {sql[..Math.Min(120, sql.Length)]}", ex);
            }
        }

        // Returns a DataTable from a SELECT query.
        private System.Data.DataTable QueryDataTable(string sql)
        {
            var dt = new System.Data.DataTable();
            try
            {
                using var con = new Microsoft.Data.SqlClient.SqlConnection(
                    UtilityClass.GetConfig("ConnectionString"));
                con.Open();
                using var da = new Microsoft.Data.SqlClient.SqlDataAdapter(sql, con);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TemperatureRiseTestForm.QueryDataTable: {sql[..Math.Min(120, sql.Length)]}", ex);
            }
            return dt;
        }

        // ── Step 1: save form data → trt_header (main/permanent table) ──────────────
        private async Task SaveTrtHeaderAsync()
        {
            try
            {
                string sn = GlobalState.SerialNo1 ?? string.Empty;
                string key = cmbKey.Text.Trim();
                if (string.IsNullOrWhiteSpace(sn) || string.IsNullOrWhiteSpace(key)) return;

                var existing = await _trtHeaderRepository.GetBySerialNoAndKeyAsync(sn, key);
                var header = existing ?? new TrtHeader();

                header.TrSrNo = sn;
                header.LlKey = key;
                header.ChkMa = ChkMLAndAOT.Checked;
                header.WType = CmbWType.Text.Trim();
                header.WindSupp = cmbSupply.Text.Trim();
                header.WindShortCir = cmbShortCircuit.Text.Trim();
                header.CoolType = cmbCooling.Text.Trim();
                header.RCurr = cmbRatedCurrent.Text.Trim();
                header.RCurr1 = Cmbratedcurr1d.Text.Trim();
                header.RCurr2 = Cmbratedcurr2d.Text.Trim();
                header.RVol1 = Cmbratedvtg1d.Text.Trim();
                header.RVol2 = Cmbratedvtg2d.Text.Trim();
                header.Mnll = Txtnll.Text.Trim();
                header.Mll = Txtll.Text.Trim();
                header.Tll = TxtTotalLoss.Text.Trim();
                header.Ptr = CmbPTR.Text.Trim();
                header.Ctr = CmbCTR.Text.Trim();
                header.Int1 = txtival.Text.Trim();
                header.Dual = CmbShort.Text.Trim();
                header.Dry = comboBox1.Text.Trim();
                header.Tcp = cmbTap.SelectedValue?.ToString();
                header.TapDesg = cmbTap.Text.Trim();
                header.TestDate = DateTime.Now;
                header.TFrq = float.TryParse(Txtfreq.Text, out float frq) ? frq : (float?)null;
                header.Factor = double.TryParse(TxtFactor.Text, out double fac) ? fac : (double?)null;
                header.HsFact = double.TryParse(CmbHSfact.Text, out double hs) ? hs : (double?)null;
                header.Totr = Txttemp1.Text.Trim();
                header.Mwtr = Txttemp2.Text.Trim();
                header.Hstr = Txttemp3.Text.Trim();
                header.PtrCtrPa = ChkPa.Checked;
                header.PtrCtrFlag = false;
                header.CoolerBit = ChkNoCooler.Checked;
                header.ChkNoCooler = ChkNoCooler.Checked;
                header.W2Meter = Chk2watt.Checked;
                header.ChkT4 = true;               // chkt4 removed — t4 is always captured now
                header.ChkFiberOptics = ChkFiber.Checked;
                header.ChkTopOil2 = ChkExtTopOilRise.Checked;
                header.ChkTopOil3 = ChkThirdTopOil.Checked;
                header.Radiators = int.TryParse(TxtRadiators.Text, out int rad) ? rad : (int?)null;
                header.Fans = int.TryParse(TxtFans.Text, out int fans) ? fans : (int?)null;
                header.TxtFiber = int.TryParse(txtfiber.Text, out int fiber) ? fiber : (int?)null;
                header.YrlyAvgTmp = float.TryParse(TxtYrlyAvgTemp.Text, out float yat) ? yat : (float?)null;
                header.TxtMb = int.TryParse(txtMB.Text, out int mb) ? mb : (int?)null;
                header.TxtCb = int.TryParse(TxtCB.Text, out int cb) ? cb : (int?)null;
                header.Water = chkWater.Checked;
                header.TestPassedCheck = chkTestPassed.Checked;
                header.AcceptanceCriteria = txtAcceptance.Text.Trim();
                header.AcceptanceCheck = chkAccCriteria.Checked;
                header.CoolerCount = int.TryParse(txtCooler.Text, out int cc) ? cc : (int?)null;

                if (existing != null)
                    await _trtHeaderRepository.UpdateAsync(header);
                else
                    await _trtHeaderRepository.AddAsync(header);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.SaveTrtHeaderAsync", ex);
                throw;
            }
        }

        // ── Step 2: populate temp_trt_header / temp_trt_detail from form ────────────
        private async Task UpsertReportTempTablesAsync()
        {
            try
            {
                string sn = GlobalState.SerialNo1 ?? string.Empty;
                string key = cmbKey.Text.Trim();
                if (string.IsNullOrWhiteSpace(sn) || string.IsNullOrWhiteSpace(key))
                    return;

                string ColH(int i) => i < dgTrt.Columns.Count ? (dgTrt.Columns[i].HeaderText ?? "") : "";
                string CellV(DataGridViewRow r, ColumnIndex c)
                    => r.Cells[(int)c].Value?.ToString() ?? "";

                // ── header ────────────────────────────────────────────────────────
                int coolerCnt = int.TryParse(txtCooler.Text, out int _cc) ? _cc : 1;
                var header = new TempTrtHeader
                {
                    TrSrNo = sn,
                    LlKey = key,
                    MainId = GlobalState.BulkMainID,
                    LotId = GlobalState.LotId,
                    Supp = cmbSupply.Text.Trim(),
                    Short = cmbShortCircuit.Text.Trim(),
                    CoolType = cmbCooling.Text.Trim(),
                    RCurr = cmbRatedCurrent.Text.Trim(),
                    Mnll = Txtnll.Text.Trim(),
                    Mll = Txtll.Text.Trim(),
                    Tll = TxtTotalLoss.Text.Trim(),
                    Ptr = CmbPTR.Text.Trim(),
                    Ctr = CmbCTR.Text.Trim(),
                    Dual = CmbShort.Text.Trim(),
                    Heading = "Temperature Rise Test",
                    Totr = Txttemp1.Text.Trim(),
                    Mwtr = Txttemp2.Text.Trim(),
                    Hstr = Txttemp3.Text.Trim(),
                    TestDate = DateTime.Now,
                    TapDesg = cmbTap.Text.Trim(),
                    NoCooler = ChkNoCooler.Checked,
                    FiberFlag = ChkFiber.Checked ? "1" : null,
                    RCurr1 = Cmbratedcurr1d.Text.Trim(),
                    RCurr2 = Cmbratedcurr2d.Text.Trim(),
                    RVol1 = Cmbratedvtg1d.Text.Trim(),
                    RVol2 = Cmbratedvtg2d.Text.Trim(),

                    CoolFlag = coolerCnt > 1 ? "1" : "0",
                };

                // ── dynamic h-column headers (matches VB cnt logic) ───────────────
                // positions 1-15 → H1-H15, position 16 → H155, positions 17-21 → H16-H20
                {
                    void SetH(int pos, string v)
                    {
                        switch (pos)
                        {
                            case 1: header.H1 = v; break;
                            case 2: header.H2 = v; break;
                            case 3: header.H3 = v; break;
                            case 4: header.H4 = v; break;
                            case 5: header.H5 = v; break;
                            case 6: header.H6 = v; break;
                            case 7: header.H7 = v; break;
                            case 8: header.H8 = v; break;
                            case 9: header.H9 = v; break;
                            case 10: header.H10 = v; break;
                            case 11: header.H11 = v; break;
                            case 12: header.H12 = v; break;
                            case 13: header.H13 = v; break;
                            case 14: header.H14 = v; break;
                            case 15: header.H15 = v; break;
                            case 16: header.H155 = v; break;
                            case 17: header.H16 = v; break;
                            case 18: header.H17 = v; break;
                            case 19: header.H18 = v; break;
                            case 20: header.H19 = v; break;
                            case 21: header.H20 = v; break;
                        }
                    }

                    // Fixed slots: T1-T4 always (chkt4 removed — t4 is always captured now), tAvg at h5
                    header.H1 = ColH((int)ColumnIndex.t1_4);
                    header.H2 = ColH((int)ColumnIndex.t2_5);
                    header.H3 = ColH((int)ColumnIndex.t3_6);
                    header.H4 = ColH((int)ColumnIndex.t4_7);
                    header.H5 = ColH((int)ColumnIndex.tAvg_8);

                    int hPos = 6;

                    // Cooler inlet/outlet headers
                    if (!ChkNoCooler.Checked)
                    {
                        SetH(hPos++, ColH((int)ColumnIndex.IL1_9));
                        SetH(hPos++, ColH((int)ColumnIndex.IO1_10));
                        if (coolerCnt >= 2) { SetH(hPos++, ColH((int)ColumnIndex.IL2_11)); SetH(hPos++, ColH((int)ColumnIndex.IO2_12)); }
                        if (coolerCnt >= 3) { SetH(hPos++, ColH((int)ColumnIndex.IL3_12_1)); SetH(hPos++, ColH((int)ColumnIndex.IO3_12_2)); }
                    }

                    // Top-oil labels (hardcoded to match VB report field names)
                    if (ChkThirdTopOil.Checked)
                    {
                        SetH(hPos++, "toil");
                        SetH(hPos++, ColH((int)ColumnIndex.TopOil2_13_54));
                        SetH(hPos++, ColH((int)ColumnIndex.TopOil3_13_55));
                        SetH(hPos++, "toavg");
                        SetH(hPos++, "tor");
                    }
                    else if (ChkExtTopOilRise.Checked)
                    {
                        SetH(hPos++, "toil");
                        SetH(hPos++, ColH((int)ColumnIndex.TopOil2_13_54));
                        SetH(hPos++, "toavg");
                        SetH(hPos++, "tor");
                    }
                    else
                    {
                        SetH(hPos++, "toil");
                        SetH(hPos++, "toavg");
                        SetH(hPos++, "tor");
                    }

                    // WTI / OTI channel headers
                    int wtiCnt = int.TryParse(TxtWti.Text, out int _wt) ? _wt : 0;
                    for (int j = 0; j < wtiCnt && hPos <= 21; j++)
                    {
                        int wtiDgv = (int)ColumnIndex.OT1_15 + j;
                        SetH(hPos++, wtiDgv < dgTrt.Columns.Count ? ColH(wtiDgv) : "");
                    }

                    // Fiber-optic channel headers into h-positions (if active)
                    if (ChkFiber.Checked)
                    {
                        int fiberCnt = int.TryParse(txtfiber.Text, out int _fc) ? _fc : 0;
                        for (int j = 0; j < fiberCnt && hPos <= 21; j++)
                        {
                            int foDgv = (int)ColumnIndex.fo1_29 + j;
                            SetH(hPos++, foDgv < dgTrt.Columns.Count ? ColH(foDgv) : "");
                        }
                    }
                }

                // ── fo / MB / CB / water column label headers ─────────────────────
                if (ChkFiber.Checked)
                {
                    int fiberCnt = int.TryParse(txtfiber.Text, out int _fc2) ? _fc2 : 0;
                    if (fiberCnt > 0) header.Fo1 = ColH((int)ColumnIndex.fo1_29);
                    if (fiberCnt > 1) header.Fo2 = ColH((int)ColumnIndex.fo2_30);
                    if (fiberCnt > 2) header.Fo3 = ColH((int)ColumnIndex.fo3_31);
                    if (fiberCnt > 3) header.Fo4 = ColH((int)ColumnIndex.fo4_32);
                    if (fiberCnt > 4) header.Fo5 = ColH((int)ColumnIndex.fo5_33);
                    if (fiberCnt > 5) header.Fo6 = ColH((int)ColumnIndex.fo6_34);
                    if (fiberCnt > 6) header.Fo7 = ColH((int)ColumnIndex.fo7_35);
                    if (fiberCnt > 7) header.Fo8 = ColH((int)ColumnIndex.fo8_36);
                    if (fiberCnt > 8) header.Fo9 = ColH((int)ColumnIndex.fo9_37);
                    if (fiberCnt > 9) header.Fo10 = ColH((int)ColumnIndex.fo10_38);
                    if (fiberCnt > 10) header.Fo11 = ColH((int)ColumnIndex.fo11_39);
                    if (fiberCnt > 11) header.Fo12 = ColH((int)ColumnIndex.fo12_40);
                    if (fiberCnt > 12) header.Fo13 = ColH((int)ColumnIndex.fo13_41);
                    if (fiberCnt > 13) header.Fo14 = ColH((int)ColumnIndex.fo14_42);
                    if (fiberCnt > 14) header.Fo15 = ColH((int)ColumnIndex.fo15_43);
                    if (fiberCnt > 15) header.Fo16 = ColH((int)ColumnIndex.fo16_44);
                }

                if (ChkMB.Checked)
                {
                    int mbCnt = int.TryParse(txtMB.Text, out int _mb) ? _mb : 0;
                    if (mbCnt > 0) header.MB1 = ColH((int)ColumnIndex.MB1_45);
                    if (mbCnt > 1) header.MB2 = ColH((int)ColumnIndex.MB2_46);
                }

                if (ChkCB.Checked)
                {
                    int cbCnt = int.TryParse(TxtCB.Text, out int _cb) ? _cb : 0;
                    if (cbCnt > 0) header.CB1 = ColH((int)ColumnIndex.CB1_47);
                    if (cbCnt > 1) header.CB2 = ColH((int)ColumnIndex.CB2_48);
                    if (cbCnt > 2) header.CB3 = ColH((int)ColumnIndex.CB3_49);
                }

                bool isOFWF = cmbCooling.Text?.Split('/').FirstOrDefault()
                                ?.Equals("OFWF", StringComparison.OrdinalIgnoreCase) == true;
                if (isOFWF || chkWater.Checked)
                {
                    header.WI1 = ColH((int)ColumnIndex.WI1_50);
                    header.WO1 = ColH((int)ColumnIndex.WO1_51);
                    if (chkWater.Checked)
                    {
                        header.WI2 = ColH((int)ColumnIndex.WI2_52);
                        header.WO2 = ColH((int)ColumnIndex.WO2_53);
                    }
                }

                if (float.TryParse(TxtYrlyAvgTemp.Text, out float yat))
                    header.YrlyAvgTmp = yat;
                if (int.TryParse(TxtRadiators.Text, out int rad))
                    header.Radiators = rad;
                if (int.TryParse(TxtFans.Text, out int fans))
                    header.Fans = fans;
                if (double.TryParse(TxtFactor.Text, out double fac))
                    header.Factor = fac;

                await _tempTrtReportRepository.UpsertHeaderAsync(header);

                // ── detail rows ───────────────────────────────────────────────────
                var details = new List<TempTrtDetail>();
                int pIdx = 0;

                foreach (DataGridViewRow row in dgTrt.Rows)
                {
                    if (row.IsNewRow) continue;

                    string hour = CellV(row, ColumnIndex.Hour_0);
                    string avgA = CellV(row, ColumnIndex.AVGA_3);
                    if (string.IsNullOrWhiteSpace(hour) && string.IsNullOrWhiteSpace(avgA))
                        continue;

                    // C/D shutdown rows: AVGA_3 contains the winding-shutdown label (>= 10 chars).
                    // Insert with all F columns empty; term carries the AVGA_3 label.
                    if (avgA.Length >= 10)
                    {
                        details.Add(new TempTrtDetail
                        {
                            TrSrNo = sn,
                            WorkNo = key,
                            MainId = GlobalState.BulkMainID,
                            LotId = GlobalState.LotId,
                            PIndex = pIdx++,
                            Term = avgA,
                            FTopOil2 = CellV(row, ColumnIndex.TopOil2_13_54),
                            FTopOil3 = CellV(row, ColumnIndex.TopOil3_13_55),
                            TopOilAvg = CellV(row, ColumnIndex.AvgTopOil_13_56),
                            TestDate = DateTime.Now,
                        });
                        continue;
                    }

                    // Normal measurement row
                    // F9+ positions are assigned DYNAMICALLY to match VB logic:
                    //   cooler temps first, then top-oil group, then WTI channels —
                    //   each group starts at the next available Fx slot so the
                    //   report DataFields (F11=top_oil for 1-cooler, F13 for 2-cooler,
                    //   F15 for 3-cooler) stay consistent with the VB insert.
                    var det = new TempTrtDetail
                    {
                        TrSrNo = sn,
                        WorkNo = key,
                        MainId = GlobalState.BulkMainID,
                        LotId = GlobalState.LotId,
                        PIndex = pIdx++,
                        Term = "",
                        TestDate = DateTime.Now,

                        F1 = CellV(row, ColumnIndex.Hour_0),
                        F2 = CellV(row, ColumnIndex.KW_1),
                        F3 = CellV(row, ColumnIndex.AVGKV_2),
                        F4 = CellV(row, ColumnIndex.AVGA_3),
                        F5 = CellV(row, ColumnIndex.t1_4),
                        F6 = CellV(row, ColumnIndex.t2_5),
                        F7 = CellV(row, ColumnIndex.t3_6),
                        Ft4 = CellV(row, ColumnIndex.t4_7),
                        F8 = CellV(row, ColumnIndex.tAvg_8),

                        Fo1 = CellV(row, ColumnIndex.fo1_29),
                        Fo2 = CellV(row, ColumnIndex.fo2_30),
                        Fo3 = CellV(row, ColumnIndex.fo3_31),
                        Fo4 = CellV(row, ColumnIndex.fo4_32),
                        Fo5 = CellV(row, ColumnIndex.fo5_33),
                        Fo6 = CellV(row, ColumnIndex.fo6_34),
                        Fo7 = CellV(row, ColumnIndex.fo7_35),
                        Fo8 = CellV(row, ColumnIndex.fo8_36),
                        Fo9 = CellV(row, ColumnIndex.fo9_37),
                        Fo10 = CellV(row, ColumnIndex.fo10_38),
                        Fo11 = CellV(row, ColumnIndex.fo11_39),
                        Fo12 = CellV(row, ColumnIndex.fo12_40),
                        Fo13 = CellV(row, ColumnIndex.fo13_41),
                        Fo14 = CellV(row, ColumnIndex.fo14_42),
                        Fo15 = CellV(row, ColumnIndex.fo15_43),
                        Fo16 = CellV(row, ColumnIndex.fo16_44),

                        MB1 = CellV(row, ColumnIndex.MB1_45),
                        MB2 = CellV(row, ColumnIndex.MB2_46),
                        CB1 = CellV(row, ColumnIndex.CB1_47),
                        CB2 = CellV(row, ColumnIndex.CB2_48),
                        CB3 = CellV(row, ColumnIndex.CB3_49),
                        WI1 = CellV(row, ColumnIndex.WI1_50),
                        WO1 = CellV(row, ColumnIndex.WO1_51),
                        WI2 = CellV(row, ColumnIndex.WI2_52),
                        WO2 = CellV(row, ColumnIndex.WO2_53),

                        FTopOil2 = CellV(row, ColumnIndex.TopOil2_13_54),
                        FTopOil3 = CellV(row, ColumnIndex.TopOil3_13_55),
                        TopOilAvg = CellV(row, ColumnIndex.AvgTopOil_13_56),
                    };

                    // Helper: assign value to the correct Fx property by sequential position.
                    // pos 19 maps to F20 (F19 is unused — not in the VB INSERT column list).
                    int fPos = 9;
                    void SetF(int pos, string v)
                    {
                        switch (pos)
                        {
                            case 9: det.F9 = v; break;
                            case 10: det.F10 = v; break;
                            case 11: det.F11 = v; break;
                            case 12: det.F12 = v; break;
                            case 13: det.F13 = v; break;
                            case 14: det.F14 = v; break;
                            case 15: det.F15 = v; break;
                            case 16: det.F16 = v; break;
                            case 17: det.F17 = v; break;
                            case 18: det.F18 = v; break;
                            case 19: det.F20 = v; break;
                            case 20: det.F205 = v; break;
                            case 21: det.F21 = v; break;
                            case 22: det.F22 = v; break;
                            case 23: det.F23 = v; break;
                            case 24: det.F24 = v; break;
                        }
                    }

                    // ── Cooler inlet / outlet temps ──────────────────────────────
                    if (!ChkNoCooler.Checked)
                    {
                        SetF(fPos++, CellV(row, ColumnIndex.IL1_9));
                        SetF(fPos++, CellV(row, ColumnIndex.IO1_10));
                        if (coolerCnt >= 2) { SetF(fPos++, CellV(row, ColumnIndex.IL2_11)); SetF(fPos++, CellV(row, ColumnIndex.IO2_12)); }
                        if (coolerCnt >= 3) { SetF(fPos++, CellV(row, ColumnIndex.IL3_12_1)); SetF(fPos++, CellV(row, ColumnIndex.IO3_12_2)); }
                    }

                    // ── Top-oil section (starts at next available fPos) ──────────
                    // 1-cooler: top_oil→F11, avg→F12, rise→F13
                    // 2-cooler: top_oil→F13, avg→F14, rise→F15
                    // 3-cooler: top_oil→F15, avg→F16, rise→F17
                    if (ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked)
                    {
                        SetF(fPos++, CellV(row, ColumnIndex.TOPOil_13));
                        SetF(fPos++, CellV(row, ColumnIndex.TopOil2_13_54));
                        SetF(fPos++, CellV(row, ColumnIndex.AvgTopOil_13_56));
                        SetF(fPos++, CellV(row, ColumnIndex.TOPOILRISE_14));
                    }
                    else if (ChkThirdTopOil.Checked)
                    {
                        SetF(fPos++, CellV(row, ColumnIndex.TOPOil_13));
                        SetF(fPos++, CellV(row, ColumnIndex.TopOil2_13_54));
                        SetF(fPos++, CellV(row, ColumnIndex.TopOil3_13_55));
                        SetF(fPos++, CellV(row, ColumnIndex.AvgTopOil_13_56));
                        SetF(fPos++, CellV(row, ColumnIndex.TOPOILRISE_14));
                    }
                    else
                    {
                        SetF(fPos++, CellV(row, ColumnIndex.TOPOil_13));
                        SetF(fPos++, CellV(row, ColumnIndex.AvgTopOil_13_56));
                        SetF(fPos++, CellV(row, ColumnIndex.TOPOILRISE_14));
                    }

                    // ── WTI / OTI channels — start immediately after top-oil ────
                    int wtiCnt = int.TryParse(TxtWti.Text, out int wt) ? wt : 0;
                    for (int j = 0; j < wtiCnt && fPos <= 24; j++)
                    {
                        int wtiDgv = (int)ColumnIndex.OT1_15 + j;
                        SetF(fPos++, wtiDgv < dgTrt.Columns.Count ? CellV(row, (ColumnIndex)wtiDgv) : "");
                    }

                    details.Add(det);
                }

                await _tempTrtReportRepository.ReplaceDetailsAsync(sn, key, details);

                // ── trt_detail  (VB legacy named-column table — read by RDLC reports) ──────
                var trtDetails = new List<TrtDetail>();
                int trtIdx = 0;
                foreach (DataGridViewRow row in dgTrt.Rows)
                {
                    if (row.IsNewRow) continue;
                    string hour = CellV(row, ColumnIndex.Hour_0);
                    string avgA = CellV(row, ColumnIndex.AVGA_3);
                    if (string.IsNullOrWhiteSpace(hour) && string.IsNullOrWhiteSpace(avgA)) continue;

                    bool wTryD(ColumnIndex ci, out double v) =>
                        double.TryParse(CellV(row, ci), System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out v);

                    trtDetails.Add(new TrtDetail
                    {
                        TrSrNo = sn,
                        LlKey = key,
                        MainId = GlobalState.BulkMainID,
                        LotId = GlobalState.LotId,
                        Time1 = CellV(row, ColumnIndex.Hour_0),
                        Current1 = CellV(row, ColumnIndex.x_28),        // row type flag (C/D/B)
                        Mloss = CellV(row, ColumnIndex.KW_1),
                        Mvol = CellV(row, ColumnIndex.AVGKV_2),
                        Mcurr = CellV(row, ColumnIndex.AVGA_3),      // measured current
                        T1 = CellV(row, ColumnIndex.t1_4),
                        T2 = CellV(row, ColumnIndex.t2_5),
                        T3 = CellV(row, ColumnIndex.t3_6),
                        T4 = CellV(row, ColumnIndex.t4_7),
                        CoolInletTemp1 = CellV(row, ColumnIndex.IL1_9),
                        CoolOutletTemp1 = CellV(row, ColumnIndex.IO1_10),
                        CoolInletTemp2 = CellV(row, ColumnIndex.IL2_11),
                        CoolOutletTemp2 = CellV(row, ColumnIndex.IO2_12),
                        CoolInletTemp3 = CellV(row, ColumnIndex.IL3_12_1),
                        CoolOutletTemp3 = CellV(row, ColumnIndex.IO3_12_2),
                        TopOilTemp = CellV(row, ColumnIndex.TOPOil_13),
                        TopOil2 = CellV(row, ColumnIndex.TopOil2_13_54),
                        TopOil3 = CellV(row, ColumnIndex.TopOil3_13_55),
                        AvgTopOil = CellV(row, ColumnIndex.AvgTopOil_13_56),
                        // OTI / WTI gauge readings (wo1..wo7 in VB)
                        Wo1 = CellV(row, ColumnIndex.OT1_15),      // OTI
                        Wo2 = CellV(row, ColumnIndex.WTI1_16),
                        Wo3 = CellV(row, ColumnIndex.WTI2_17),
                        Wo4 = CellV(row, ColumnIndex.WTI3_18),
                        Wo5 = CellV(row, ColumnIndex.WTI4_19),
                        Wo6 = CellV(row, ColumnIndex.WTI5_20),
                        Wo7 = CellV(row, ColumnIndex.WTI6_21),     // position 26
                        // Vrms / CT / W wattmeter channels
                        Vrms = CellV(row, ColumnIndex.Vrms_21),     // position 27
                        Ct1 = CellV(row, ColumnIndex.ct1_22),
                        Ct2 = CellV(row, ColumnIndex.ct2_23),
                        Ct3 = CellV(row, ColumnIndex.ct3_24),
                        W1 = CellV(row, ColumnIndex.w1_25),
                        W2 = CellV(row, ColumnIndex.w2_26),
                        W3 = CellV(row, ColumnIndex.w3_27),
                        // Fiber optic channels
                        Fo1 = CellV(row, ColumnIndex.fo1_29),
                        Fo2 = CellV(row, ColumnIndex.fo2_30),
                        Fo3 = CellV(row, ColumnIndex.fo3_31),
                        Fo4 = CellV(row, ColumnIndex.fo4_32),
                        Fo5 = CellV(row, ColumnIndex.fo5_33),
                        Fo6 = CellV(row, ColumnIndex.fo6_34),
                        Fo7 = CellV(row, ColumnIndex.fo7_35),
                        Fo8 = CellV(row, ColumnIndex.fo8_36),
                        Fo9 = CellV(row, ColumnIndex.fo9_37),
                        Fo10 = CellV(row, ColumnIndex.fo10_38),
                        Fo11 = CellV(row, ColumnIndex.fo11_39),
                        Fo12 = CellV(row, ColumnIndex.fo12_40),
                        Fo13 = CellV(row, ColumnIndex.fo13_41),
                        Fo14 = CellV(row, ColumnIndex.fo14_42),
                        Fo15 = CellV(row, ColumnIndex.fo15_43),
                        Fo16 = CellV(row, ColumnIndex.fo16_44),
                        // MB / CB sensors
                        MB1 = CellV(row, ColumnIndex.MB1_45),
                        MB2 = CellV(row, ColumnIndex.MB2_46),
                        CB1 = CellV(row, ColumnIndex.CB1_47),
                        CB2 = CellV(row, ColumnIndex.CB2_48),
                        CB3 = CellV(row, ColumnIndex.CB3_49),
                        // Water cooling temps (float columns)
                        WI1 = wTryD(ColumnIndex.WI1_50, out double wI1v) ? wI1v : (double?)null,
                        WO1 = wTryD(ColumnIndex.WO1_51, out double wO1v) ? wO1v : (double?)null,
                        WI2 = wTryD(ColumnIndex.WI2_52, out double wI2v) ? wI2v : (double?)null,
                        WO2 = wTryD(ColumnIndex.WO2_53, out double wO2v) ? wO2v : (double?)null,
                        // Header fields
                        WindSupp = cmbSupply.Text.Trim(),
                        WindShortCir = cmbShortCircuit.Text.Trim(),
                        CoolType = cmbCooling.Text.Trim(),
                        RCurr = cmbRatedCurrent.Text.Trim(),
                        PType = CellV(row, ColumnIndex.x_28),
                        PIndex = trtIdx,
                        Dry = comboBox1.Text.Trim(),
                        Dty = comboBox1.Text.Trim(),
                        Dual = CmbShort.Text.Trim(),
                        TestDate = DateTime.Now,
                    });
                    trtIdx++;
                }
                await _tempTrtReportRepository.ReplaceTrtDetailAsync(sn, key, trtDetails);

                // ── trt_dgv_header  (column-header captions used by RDLC reports) ──────────
                string ColHdr(ColumnIndex ci) => (int)ci < dgTrt.Columns.Count
                    ? (dgTrt.Columns[(int)ci].HeaderText ?? "") : "";

                await _tempTrtReportRepository.UpsertTrtDgvHeaderAsync(new TrtDgvHeader
                {
                    TrSrNo = sn,
                    LlKey = key,
                    MainId = GlobalState.BulkMainID,
                    LotId = GlobalState.LotId,
                    Hr = ColHdr(ColumnIndex.Hour_0),
                    KW = ColHdr(ColumnIndex.KW_1),
                    KV = ColHdr(ColumnIndex.AVGKV_2),
                    A = ColHdr(ColumnIndex.AVGA_3),
                    T1 = ColHdr(ColumnIndex.t1_4),
                    T2 = ColHdr(ColumnIndex.t2_5),
                    T3 = ColHdr(ColumnIndex.t3_6),
                    T4 = ColHdr(ColumnIndex.t4_7),
                    Tavg = ColHdr(ColumnIndex.tAvg_8),
                    IL1 = ColHdr(ColumnIndex.IL1_9),
                    OL1 = ColHdr(ColumnIndex.IO1_10),
                    IL2 = ColHdr(ColumnIndex.IL2_11),
                    OL2 = ColHdr(ColumnIndex.IO2_12),
                    IL3 = ColHdr(ColumnIndex.IL3_12_1),
                    Ol3 = ColHdr(ColumnIndex.IO3_12_2),
                    TopOil = ColHdr(ColumnIndex.TOPOil_13),
                    TopOil2 = ColHdr(ColumnIndex.TopOil2_13_54),
                    TopOil3 = ColHdr(ColumnIndex.TopOil3_13_55),
                    AvgTopOil = ColHdr(ColumnIndex.AvgTopOil_13_56),
                    TopOilRise = ColHdr(ColumnIndex.TOPOILRISE_14),
                    OT1 = ColHdr(ColumnIndex.OT1_15),
                    WTI1 = ColHdr(ColumnIndex.WTI1_16),
                    WTI2 = ColHdr(ColumnIndex.WTI2_17),
                    WTI3 = ColHdr(ColumnIndex.WTI3_18),
                    WTI4 = ColHdr(ColumnIndex.WTI4_19),
                    WTI5 = ColHdr(ColumnIndex.WTI5_20),
                    WTI6 = ColHdr(ColumnIndex.WTI6_21),
                    Vrms = ColHdr(ColumnIndex.Vrms_21),
                    CT1 = ColHdr(ColumnIndex.ct1_22),
                    CT2 = ColHdr(ColumnIndex.ct2_23),
                    CT3 = ColHdr(ColumnIndex.ct3_24),
                    W1 = ColHdr(ColumnIndex.w1_25),
                    W2 = ColHdr(ColumnIndex.w2_26),
                    W3 = ColHdr(ColumnIndex.w3_27),
                    Blank = ColHdr(ColumnIndex.x_28),
                    F1 = ColHdr(ColumnIndex.fo1_29),
                    F2 = ColHdr(ColumnIndex.fo2_30),
                    F3 = ColHdr(ColumnIndex.fo3_31),
                    F4 = ColHdr(ColumnIndex.fo4_32),
                    F5 = ColHdr(ColumnIndex.fo5_33),
                    F6 = ColHdr(ColumnIndex.fo6_34),
                    F7 = ColHdr(ColumnIndex.fo7_35),
                    F8 = ColHdr(ColumnIndex.fo8_36),
                    F9 = ColHdr(ColumnIndex.fo9_37),
                    F10 = ColHdr(ColumnIndex.fo10_38),
                    F11 = ColHdr(ColumnIndex.fo11_39),
                    F12 = ColHdr(ColumnIndex.fo12_40),
                    F13 = ColHdr(ColumnIndex.fo13_41),
                    F14 = ColHdr(ColumnIndex.fo14_42),
                    F15 = ColHdr(ColumnIndex.fo15_43),
                    F16 = ColHdr(ColumnIndex.fo16_44),
                    MB1 = ColHdr(ColumnIndex.MB1_45),
                    MB2 = ColHdr(ColumnIndex.MB2_46),
                    CB1 = ColHdr(ColumnIndex.CB1_47),
                    CB2 = ColHdr(ColumnIndex.CB2_48),
                    CB3 = ColHdr(ColumnIndex.CB3_49),
                    WI1 = ColHdr(ColumnIndex.WI1_50),
                    WO1 = ColHdr(ColumnIndex.WO1_51),
                    WI2 = ColHdr(ColumnIndex.WI2_52),
                    WO2 = ColHdr(ColumnIndex.WO2_53),
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.UpsertReportTempTablesAsync", ex);
            }
        }

        // Sets _windr (cold resistance) and _windt (reference temperature) for the
        // given winding name by reading from trt_cool_curve.
        // windres and windtemp are identical across phases for the same winding,
        // so we query by coolc = winding without a phase filter.
        private void windres(string winding)
        {
            try
            {
                string sn = (GlobalState.SerialNo1 ?? "").Replace("'", "''");
                string supp = cmbSupply.Text.Replace("'", "''");
                string shrt = cmbShortCircuit.Text.Replace("'", "''");
                string dry = comboBox1.Text.Replace("'", "''");
                string wind = winding.Replace("'", "''");
                // Query by the exact winding name so that each winding (HV, LV, TV…)
                // gets its own cold resistance, not the supply winding's value.
                var dt = QueryDataTable(
                    $"SELECT TOP 1 windres, windtemp FROM trt_cool_curve " +
                    $"WHERE trsrno='{sn}' AND supp='{supp}' AND [short]='{shrt}' " +
                    $"AND coolc='{wind}' AND dry='{dry}'");
                if (dt.Rows.Count > 0)
                {
                    _windr = ParseDouble(dt.Rows[0]["windres"]?.ToString());
                    _windt = ParseDouble(dt.Rows[0]["windtemp"]?.ToString());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.windres", ex);
            }
        }

        // ── udtr: ONAN / coolerCount=1 / chkNoCooler=false / Check6=false ─────────────────
        // Fills dgTrt3 columns 3+ with calculated temperature-rise values.
        // Row layout (tgrid3, non-drytype, non-OFWF, coolerCount=1):
        //   Row  0  → header
        //   Row  1  → Reference Power / cooling label
        //   Row  2  → Total Losses Supplied (minloss)
        //   Row  3  → Rated Input Losses (TxtTotalLoss)
        //   Row  4  → Top Oil Rise at supplied losses
        //   Row  5  → Corrected Top Oil Rise (n_loss_fed)
        //   Row  6  → Cooler Inlet Temp IL1
        //   Row  7  → Cooler Outlet Temp IO1
        //   Row  8  → Avg Oil Rise at steady state  |row5 - (IL1-IO1)/2|
        //   Row  9  → section header (winding label in data cols)
        //   Row 10  → Reference Power / cooling label (winding section)
        //   Row 11  → Top Oil Rise @ Rated Current (per winding)
        //   Row 12  → Cooler Inlet IL1 at shutdown (per winding)
        //   Row 13  → Cooler Outlet IO1 at shutdown (per winding)
        //   Row 14  → Avg Oil Rise at shutdown (per winding)
        //   Row 15  → Cold resistance  R_cold (from trt_cool_curve windres)
        //   Row 16  → Hot resistance   R_hot  (from trt_cool_curve ex_res)
        //   Row 17  → Winding Temp at shutdown: (R_hot/R_cold)*(K+θ_cold)−K
        //   Row 18  → Avg Ambient Temp at shutdown
        //   Row 19  → Gradient = row17 − row14 − row18
        //   Row 20  → Winding Temperature Rise = row19 + row8
        //   Row 21  → Hot Spot Temp (hidden)
        //   Row 22  → RESULTS header
        //   Row 23  → Top Oil Temp Rise (result copy of row 5)
        //   Row 24  → Winding Temp Rise (result copy of row 20)
        //   Row 25  → Hot Spot Temp Rise (hidden)
        private async Task udtr(int crow, string winding)
        {
            try
            {
                // ── Helpers (VB Val / Format equivalents) ─────────────────────────────
                double V(object? o) => ParseDouble(o?.ToString());
                string Fmt(double v, string fmt) => v.ToString(fmt, CultureInfo.InvariantCulture);
                string Esc(string? s) => (s ?? "").Replace("'", "''");

                // ── 1. MetalVal from winding group (VB: DTTParm metalval/metalval2/3/4) ──
                // C# has a single WindingMaterial master value; apply it for any winding group match.
                double matVal = _windingMaterialValue.Contains("Al", StringComparison.OrdinalIgnoreCase) ? 225 : 235;
                if (winding.Contains(_windingPrimaryValue, StringComparison.OrdinalIgnoreCase) ||
                    winding.Contains(_windingSecondaryValue, StringComparison.OrdinalIgnoreCase))
                    _metalVal = matVal;

                // ── 2. Guard ────────────────────────────────────────────────────────────
                if (_windr == 0 || _windt == 0)
                {
                    MessageBox.Show("Please Check Winding Resistance? Terminated");
                    return;
                }

                // ── 3. Supply must be win_descg1, g2, or g3 ────────────────────────────
                // (g3/g4 are empty in C# model; check keeps parity with VB guard)
                if (cmbSupply.Text != _windingPrimaryValue &&
                    cmbSupply.Text != _windingSecondaryValue.Trim())
                    return;

                // ── 4. Count B rows / minloss / AvgOilRise ─────────────────────────────
                int cnt = 0;
                double avgoilrise = 0.0, minloss = 0.0;
                for (int z = 0; z < dgTrt.RowCount; z++)
                    if (dgTrt.Rows[z].Cells[(int)ColumnIndex.x_28].Value?.ToString() == "B") cnt++;

                string serialNo = GlobalState.SerialNo1;
                bool isANSI = _refStdValue.Contains("ANSI", StringComparison.OrdinalIgnoreCase);
                int polygraph = _ctPanel?.TrtPolygraph ?? 0;
                bool chkRes = _ctPanel?.ChkResUnitSetting == true;
                double totalLoss = V(TxtTotalLoss.Text);
                // Strip KVA suffix from cooling type ("ONAN/100" → "ONAN") so all type comparisons work.
                string cool = (cmbCooling.Text?.Split('/').FirstOrDefault() ?? "").Trim();
                int coolerCount = int.TryParse(txtCooler.Text, out int _cc) ? _cc : 1;

                if (ChkMLAndAOT.Checked)
                {
                    int interval = 1;
                    if (dgTrt.RowCount > 2 &&
                        DateTime.TryParse("00:" + dgTrt.Rows[1].Cells[(int)ColumnIndex.Hour_0].Value?.ToString(), out DateTime _dt1) &&
                        DateTime.TryParse("00:" + dgTrt.Rows[2].Cells[(int)ColumnIndex.Hour_0].Value?.ToString(), out DateTime _dt2))
                    {
                        double diffMin = (_dt2 - _dt1).TotalMinutes;
                        if (diffMin > 0) interval = (int)(60.0 / diffMin) + 1;
                    }
                    for (int i = cnt - 1; i >= 0; i--)
                    {
                        minloss += V(dgTrt.Rows[i].Cells[(int)ColumnIndex.KW_1].Value);
                        avgoilrise += V(dgTrt.Rows[i].Cells[(int)ColumnIndex.TOPOILRISE_14].Value);
                        if (i == cnt - interval) break;
                    }
                    minloss = Math.Round(minloss / interval, 4);
                    avgoilrise = Math.Round(avgoilrise / interval, 2);
                }
                else
                {
                    for (int z = 0; z < dgTrt.RowCount; z++)
                        if (dgTrt.Rows[z].Cells[(int)ColumnIndex.x_28].Value?.ToString() == "B")
                            minloss = V(dgTrt.Rows[z].Cells[(int)ColumnIndex.KW_1].Value);
                }

                // ── 5. Validate losses ──────────────────────────────────────────────────
                string showBlankLossesMsg = "";
                if (Drytype)
                {
                    if (comboBox1.Text == "NL" && string.IsNullOrWhiteSpace(Txtnll.Text))
                        showBlankLossesMsg = "Please provide No Load Loss.";
                    else if (comboBox1.Text == "LL" && string.IsNullOrWhiteSpace(Txtll.Text))
                        showBlankLossesMsg = "Please provide Load Loss.";
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(TxtTotalLoss.Text))
                        showBlankLossesMsg = "Please provide losses or check for total Loss.";
                }
                if (!string.IsNullOrEmpty(showBlankLossesMsg))
                {
                    SSTab1.SelectedIndex = 0;
                    MessageBox.Show(showBlankLossesMsg);
                    return;
                }

                // ── 6. Loss rows common to all paths ────────────────────────────────────
                for (int z = 3; z < dgTrt3.ColumnCount; z++)
                {
                    dgTrt3.Rows[2].Cells[z].Value = minloss;
                    dgTrt3.Rows[3].Cells[z].Value = TxtTotalLoss.Text;
                }

                // ── 7. ChkNoCooler path ─────────────────────────────────────────────────
                if (ChkNoCooler.Checked)
                {
                    for (int z = 3; z < dgTrt3.ColumnCount; z++)
                    {
                        string wl3 = dgTrt3.Rows[0].Cells[z].Value?.ToString() ?? "";
                        bool milliNC = wl3 == "HV" ? _windingHvUnit.Contains("milli") : _windingLvUnit.Contains("milli") == true;
                        bool isMilli = dgTrt2.Columns[3].HeaderText.Contains("milli");

                        for (int d = 0; d < dgTrt.RowCount; d++)
                        {
                            if (!(dgTrt.Rows[d].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "").Contains(wl3)) continue;

                            dgTrt3.Rows[1].Cells[z].Value = cmbCooling.Text;
                            dgTrt3.Rows[8].Cells[z].Value = cmbCooling.Text;
                            dgTrt3.Rows[4].Cells[z].Value = dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.TOPOILRISE_14].Value;
                            double r3nc = V(dgTrt3.Rows[3].Cells[z].Value);
                            double r4nc = V(dgTrt3.Rows[4].Cells[z].Value);
                            double r2nc = V(dgTrt3.Rows[2].Cells[z].Value);
                            if (totalLoss != 0)
                                dgTrt3.Rows[5].Cells[z].Value = Fmt((r3nc / totalLoss) * r4nc, "###.00");

                            windres(wl3);
                            dgTrt3.Rows[9].Cells[z].Value = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.TOPOil_13].Value);
                            dgTrt3.Rows[10].Cells[z].Value = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.TOPOil_13].Value);
                            if (cmbWinding.Items.Contains(wl3)) cmbWinding.SelectedItem = wl3;
                            dgTrt3.Rows[6].Cells[z].Value = Math.Round(r2nc != 0 ? (r3nc / r2nc) * r4nc : 0, 2);

                            var dtWRnc = QueryDataTable(
                                $"SELECT DISTINCT windres, cool_unit FROM trt_cool_curve WHERE trsrno='{Esc(serialNo)}' AND coolc='{Esc(wl3)}'");
                            if (dtWRnc.Rows.Count > 0)
                            {
                                //bool milliNC = dtWRnc.Rows[0][1]?.ToString()?.Contains("milli") == true;
                                dgTrt3.Rows[11].Cells[z].Value = (chkRes || !milliNC) ? _windr : _windr / 1000;
                            }

                            // Hot resistance from dgTrt2 (same logic both polygraph branches in VB)
                            if (dgTrt2.RowCount > 0)
                            {
                                double rHotNC = _resistVI ? V(dgTrt2.Rows[0].Cells[5].Value) : V(dgTrt2.Rows[0].Cells[3].Value);
                                if (dgTrt2.Columns.Count > 3 && isMilli)
                                    rHotNC /= 1000;
                                dgTrt3.Rows[12].Cells[z].Value = rHotNC;
                            }

                            double r11nc = V(dgTrt3.Rows[11].Cells[z].Value);
                            double r12nc = V(dgTrt3.Rows[12].Cells[z].Value);
                            dgTrt3.Rows[13].Cells[z].Value = Fmt(r11nc != 0 ? (r12nc / r11nc) * (_metalVal + _windt) - _metalVal : 0, "##0.#0");
                            dgTrt3.Rows[14].Cells[z].Value = Fmt(V(dgTrt3.Rows[13].Cells[z].Value) - V(dgTrt3.Rows[10].Cells[z].Value), "##0.00");
                            dgTrt3.Rows[15].Cells[z].Value = Fmt(V(dgTrt3.Rows[6].Cells[z].Value) + V(dgTrt3.Rows[14].Cells[z].Value), "##0.00");
                            dgTrt3.Rows[16].Cells[z].Value = Txttemp3.Text;
                            dgTrt3.Rows[18].Cells[z].Value = dgTrt3.Rows[4].Cells[z].Value;
                            dgTrt3.Rows[19].Cells[z].Value = V(dgTrt3.Rows[6].Cells[z].Value) + V(dgTrt3.Rows[14].Cells[z].Value);
                            if (Check6.Checked)
                                dgTrt3.Rows[20].Cells[z].Value = (V(CmbHSfact.Text) * V(dgTrt3.Rows[14].Cells[z].Value)) + V(dgTrt3.Rows[18].Cells[z].Value);
                        }
                    }
                    goto WriteSummary;
                }

                // ── 8. AN / ANAN / ANAF (Drytype) path ─────────────────────────────────
                if (Drytype)
                {
                    for (int z = 3; z < dgTrt3.ColumnCount; z++)
                    {
                        bool isMilli = dgTrt2.Columns[3].HeaderText.Contains("milli");
                        dgTrt3.Rows[2].Cells[z].Value = V(dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.tAvg_8].Value);
                        windres(dgTrt3.Rows[0].Cells[z].Value?.ToString() ?? "");
                        dgTrt3.Rows[3].Cells[z].Value = _windr;
                        if (cmbWinding.Items.Contains(dgTrt3.Rows[0].Cells[z].Value?.ToString()))
                            cmbWinding.SelectedItem = dgTrt3.Rows[0].Cells[z].Value?.ToString();

                        if (dgTrt2.RowCount > 0)
                        {
                            if (polygraph == 0)
                            {
                                double rH = _resistVI ? V(dgTrt2.Rows[0].Cells[5].Value) : V(dgTrt2.Rows[0].Cells[3].Value);
                                if (dgTrt2.Columns.Count > 3 && isMilli) rH /= 1000;
                                dgTrt3.Rows[4].Cells[z].Value = rH;
                            }
                            else
                                dgTrt3.Rows[4].Cells[z].Value = _varPolyWinding;
                        }
                        double r3dt = V(dgTrt3.Rows[3].Cells[z].Value);
                        double r2dt = V(dgTrt3.Rows[2].Cells[z].Value);
                        double avgA8 = V(dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.tAvg_8].Value);
                        if (comboBox1.Text == "LL")
                            dgTrt3.Rows[5].Cells[z].Value = Fmt(r3dt * (_metalVal + _windt) - _metalVal - avgA8, "###.00");
                        else
                            dgTrt3.Rows[5].Cells[z].Value = Fmt((_metalVal + V(Txtres.Text)) - (_metalVal + r2dt), "###.00");

                        dgTrt3.Rows[1].Cells[z].Value = cmbCooling.Text;
                    }
                    goto WriteSummary;
                }

                // ── 9. Main path: section-header and per-winding top oil ────────────────
                int m = 0;
                for (int z = 3; z < dgTrt3.ColumnCount; z++)
                {
                    if (z == 3 || z == 4) m = 0;
                    else if (z == 5 || z == 6) m = 1;
                    else if (z == 7 || z == 8) m = 2;

                    dgTrt3.Rows[1].Cells[z].Value = cmbCooling.Text;
                    if (coolerCount > 1)
                    {
                        dgTrt3.Rows[13].Cells[z].Value = dgTrt3.Rows[0].Cells[z].Value;
                        dgTrt3.Rows[14].Cells[z].Value = cmbCooling.Text;
                    }
                    else
                    {
                        dgTrt3.Rows[9].Cells[z].Value = dgTrt3.Rows[0].Cells[z].Value;
                        dgTrt3.Rows[10].Cells[z].Value = cmbCooling.Text;
                    }

                    // Top oil rise at shutdown per winding column
                    for (int d = 0; d < dgTrt.RowCount; d++)
                    {
                        if (!(dgTrt.Rows[d].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "")
                                .Contains(dgTrt3.Rows[0].Cells[z].Value?.ToString() ?? "")) continue;
                        if (coolerCount > 1)
                            dgTrt3.Rows[15].Cells[z].Value = dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.TOPOILRISE_14].Value;
                        else
                            dgTrt3.Rows[11].Cells[z].Value = dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.TOPOILRISE_14].Value;
                    }
                }

                // ── 10. Loss rows (repeated to match VB order) ───────────────────────────
                for (int z = 3; z < dgTrt3.ColumnCount; z++)
                {
                    dgTrt3.Rows[2].Cells[z].Value = minloss;
                    dgTrt3.Rows[3].Cells[z].Value = TxtTotalLoss.Text;
                }

                // ── 11. Row 4: top-oil rise at shutdown ─────────────────────────────────
                int rqrow = 0;
                for (int z = 0; z < dgTrt.RowCount; z++)
                {
                    string xvZ = dgTrt.Rows[z].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "";
                    bool r4match = FlagShutdown
                        ? (z == dgTrt.RowCount - 2 && (TrafoType == "13" ? xvZ.Contains("D") : xvZ == "B"))
                        : (TrafoType == "13" ? xvZ.Contains("D") : xvZ == "C");
                    if (!r4match) continue;

                    for (int j = 3; j < dgTrt3.ColumnCount; j++)
                    {
                        if (ChkMLAndAOT.Checked)
                        {
                            _dblTopOilTemp = avgoilrise;
                            dgTrt3.Rows[4].Cells[j].Value = avgoilrise;
                        }
                        else if (FlagShutdown)
                        {
                            _dblTopOilTemp = V(dgTrt.Rows[z].Cells[(int)ColumnIndex.TOPOILRISE_14].Value);
                            dgTrt3.Rows[4].Cells[j].Value = Fmt(_dblTopOilTemp, "0.#0");
                        }
                        else
                        {
                            int r2 = Math.Max(0, z - 2);
                            int r1 = Math.Max(0, z - 1);
                            _dblTopOilTemp = V(dgTrt.Rows[r2].Cells[(int)ColumnIndex.TOPOILRISE_14].Value);
                            dgTrt3.Rows[4].Cells[j].Value = Fmt(V(dgTrt.Rows[r1].Cells[(int)ColumnIndex.TOPOILRISE_14].Value), "0.#0");
                        }
                        rqrow = z - 2;
                    }
                    break;
                }

                // ── 12. Row 5: n_loss_fed (corrected top-oil rise) ──────────────────────
                for (int z = 3; z < dgTrt3.ColumnCount; z++)
                {
                    double row4 = V(dgTrt3.Rows[4].Cells[z].Value);
                    double nLossFed = 0;
                    // VB: If 1=1 Or ... → always enters
                    if (isANSI)
                    {
                        if (cool == "ONAN")
                            nLossFed = (Math.Pow(totalLoss / minloss, 0.8) - 1) * row4;
                        else if (cool is "OFAF" or "ONAF-I" or "ONAF-II" or "OA" or "ONAF" or "ONWF" or "FA-I" or "FA-II")
                            nLossFed = (Math.Pow(totalLoss / minloss, 0.9) - 1) * row4;
                        else if (cool is "ODAF" or "ODAF-I" or "ODAF-II" or "OFWF")
                            nLossFed = (Math.Pow(totalLoss / minloss, 1.0) - 1) * row4;
                    }
                    else
                    {
                        if (cool is "ONAN" or "ONAF-I" or "ONAF-II" or "OA" or "ONAF" or "ONWF" or "FA-I" or "FA-II")
                            nLossFed = (totalLoss / minloss) * row4;
                        else if (cool is "OFAF" or "ODAF" or "ODAF-I" or "ODAF-II" or "OFWF")
                            nLossFed = Math.Pow(totalLoss / minloss, 1.0) * row4;
                    }

                    if (dgTrt3.RowCount > 22)
                        dgTrt3.Rows[5].Cells[z].Value = isANSI
                            ? Fmt(nLossFed + row4, "##0.#0")
                            : Fmt(nLossFed, "##0.#0");
                    else
                        dgTrt3.Rows[5].Cells[z].Value = Fmt(nLossFed + row4, "##0.#0");
                }

                // ── 13. Cooler = 1 path ─────────────────────────────────────────────────
                if (coolerCount == 1)
                {
                    // Rows 6, 7: IL1, IO1 at shutdown
                    for (int z = 0; z < dgTrt.RowCount; z++)
                    {
                        string xvz = dgTrt.Rows[z].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "";
                        bool sdMatch = FlagShutdown
                            ? (z == dgTrt.RowCount - 2 && (TrafoType == "13" ? xvz.Contains("D") : xvz == "B"))
                            : (TrafoType == "13" ? xvz.Contains("D") : xvz == "C");
                        if (!sdMatch) continue;
                        for (int j = 3; j < dgTrt3.ColumnCount; j++)
                        {
                            int src1 = FlagShutdown ? z : Math.Max(0, z - 1);
                            dgTrt3.Rows[6].Cells[j].Value = dgTrt.Rows[src1].Cells[(int)ColumnIndex.IL1_9].Value;
                            dgTrt3.Rows[7].Cells[j].Value = dgTrt.Rows[src1].Cells[(int)ColumnIndex.IO1_10].Value;
                        }
                        break;
                    }

                    // Row 8: avg top-oil rise at steady state with cooling-type correction
                    for (int z = 3; z < dgTrt3.ColumnCount; z++)
                    {
                        double r5v = V(dgTrt3.Rows[5].Cells[z].Value);
                        double il6 = V(dgTrt3.Rows[6].Cells[z].Value);
                        double io7 = V(dgTrt3.Rows[7].Cells[z].Value);
                        dgTrt3.Rows[8].Cells[z].Value = Fmt(Math.Abs(r5v - (il6 - io7) / 2), "##0.#0");
                        if (totalLoss / minloss > 1)
                        {
                            dgTrt3.Rows[8].Cells[1].Value = "Avg.Top Oil Temp. Rise at steady state condn.[Corrected]";
                            if (cool is "ONAN" or "OA" or "ONAF" or "ONWF" or "FA-I" or "FA-II")
                            {
                                if (dgTrt3.Rows.Count > 12)
                                    _avgTopOil = Math.Pow(totalLoss / minloss, 0.9) * V(dgTrt3.Rows[8].Cells[z].Value);
                            }
                            else if (cool is "OFAF" or "ODAF" or "ODAF-I" or "ODAF-II" or "OFWF")
                            {
                                if (dgTrt3.Rows.Count > 5)
                                    _avgTopOil = Math.Pow(totalLoss / minloss, 1.0) * V(dgTrt3.Rows[8].Cells[z].Value);
                            }
                        }
                    }

                    // Per-winding determination
                    m = 0;
                    double frowAvgA = crow > 0 && dgTrt.RowCount > crow - 1
                        ? V(dgTrt.Rows[crow - 1].Cells[(int)ColumnIndex.AVGA_3].Value) : 0;
                    double ratedA = V(cmbRatedCurrent.Text);

                    for (int z = 3; z < dgTrt3.ColumnCount; z++)
                    {
                        string windLabel = dgTrt3.Rows[0].Cells[z].Value?.ToString() ?? "";

                        // Rows 12, 13, 14 — per winding shutdown values
                        for (int d = 0; d < dgTrt.RowCount; d++)
                        {
                            if (!(dgTrt.Rows[d].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "").Contains(windLabel)) continue;
                            double il12 = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IL1_9].Value);
                            double io13 = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IO1_10].Value);
                            double topR = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.TOPOILRISE_14].Value);
                            dgTrt3.Rows[12].Cells[z].Value = il12;
                            dgTrt3.Rows[13].Cells[z].Value = io13;
                            // Row 14: oil rise corrected for cooler count
                            if (coolerCount > 1)
                            {
                                double il2 = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IL2_11].Value);
                                double io2 = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IO2_12].Value);
                                dgTrt3.Rows[14].Cells[z].Value = Fmt(topR - ((il12 - io13) + (il2 - io2) / 2), "##0.#0");
                            }
                            else
                                dgTrt3.Rows[14].Cells[z].Value = Fmt(topR - (il12 - io13) / 2, "##0.#0");

                            // Rows 15, 16: water temps for OFWF
                            if (cool == "OFWF")
                            {
                                dgTrt3.Rows[15].Cells[z].Value = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.WI1_50].Value);
                                dgTrt3.Rows[16].Cells[z].Value = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.WO1_51].Value);
                            }
                        }

                        // Cold resistance from trt_cool_curve (VB: windres + DT lookup with Txtcoolres1 comparison)
                        string windBase = windLabel.Contains("-") ? windLabel.Split('-')[0] : windLabel;
                        windres(windBase);
                        // milli-ohm winding → show cold AND hot resistance in ohms (÷1000).
                        // Both must use the same rule: winding temp. = (Rhot / Rcold) × (k + θcold) − k,
                        // so converting only one of them breaks the result.
                        // chkRes (CT-panel "resistance unit" setting) = keep the entered unit as-is.
                        bool milliWR = windBase == "HV" ? _windingHvUnit.Contains("milli") : _windingLvUnit.Contains("milli");
                        bool toOhm = milliWR && !chkRes;

                        var dtWR = QueryDataTable(
                            $"SELECT DISTINCT windres, cool_unit FROM trt_cool_curve WHERE trsrno='{Esc(serialNo)}' AND coolc='{Esc(windLabel)}'");
                        if (dtWR.Rows.Count > 0)
                        {
                            if (!chkRes)
                            {
                                // VB: compare Txtcoolres1 & doblWindr against DB value to decide which to use.
                                // Txtcoolres1 not in C# — always prefer DB value when available.
                                double doblWindr = _windr;
                                if (double.TryParse(dtWR.Rows[0][0]?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double dbWR) && dbWR != 0)
                                    _windr = dbWR;
                                else
                                    _windr = doblWindr;
                            }
                            double rCold = toOhm ? _windr / 1000 : _windr;
                            if (cool == "OFWF")
                                dgTrt3.Rows[17].Cells[z].Value = rCold;
                            else
                                dgTrt3.Rows[15].Cells[z].Value = rCold;
                        }

                        _boolFormLoad = false;
                        if (cmbWinding.Items.Contains(windLabel)) cmbWinding.SelectedItem = windLabel;
                        _boolFormLoad = true;

                        // VB: setting CmbWinding.SelectedItem fired CmbWinding_SelectedIndexChanged
                        // synchronously, which reloaded DgTrt2 for the new winding+phase before
                        // the loop continued. C# async void cannot be awaited, so reload explicitly.
                        // Extract the phase encoded in the column header ("HV-2" → "2") and apply it
                        // so each column gets its own winding+phase combination from trt_cool_curve.
                        {
                            string colHdr = z < dgTrt3.Columns.Count ? (dgTrt3.Columns[z].HeaderText ?? "") : "";
                            string colPh = colHdr.Contains('-') ? colHdr[(colHdr.LastIndexOf('-') + 1)..].Trim() : "";
                            if (!string.IsNullOrWhiteSpace(colPh))
                            {
                                _boolFormLoad = false;
                                if (!cmbPhase.Items.Contains(colPh)) cmbPhase.Items.Add(colPh);
                                cmbPhase.SelectedItem = colPh;
                                _boolFormLoad = true;
                            }
                            await LoadTab2DataAsync();
                        }

                        // Hot resistance from dgTrt2
                        if (dgTrt2.RowCount > 0)
                        {
                            // Hot resistance uses the same toOhm rule as cold resistance above.
                            string windingPoly;
                            if (cool == "OFWF")
                            {
                                if (polygraph == 0)
                                {
                                    double rHotOF = _resistVI ? V(dgTrt2.Rows[0].Cells[5].Value) : V(dgTrt2.Rows[0].Cells[3].Value);
                                    if (toOhm) rHotOF /= 1000;
                                    dgTrt3.Rows[18].Cells[z].Value = rHotOF;
                                }
                                else
                                {
                                    double rPoly = findresistance_Polynomial(windLabel);
                                    if (toOhm) rPoly /= 1000;
                                    windingPoly = rPoly.ToString(CultureInfo.InvariantCulture);
                                    _varPolyWinding = windingPoly;
                                    dgTrt3.Rows[18].Cells[z].Value = windingPoly;
                                }
                            }
                            else
                            {
                                // VB: FormatNumber(IIf(_resistVI, IIf(val Is Nothing,0,val), Val(val)), 6)
                                if (polygraph == 0)
                                {
                                    double r16raw = _resistVI
                                        ? (dgTrt2.Rows[0].Cells[5].Value == null ? 0.0 : V(dgTrt2.Rows[0].Cells[5].Value))
                                        : V(dgTrt2.Rows[0].Cells[3].Value);
                                    // Was "(milliHot ? r16raw : r16raw)" — both branches identical, so the
                                    // ÷1000 never happened. F8 keeps precision for ohm values (0.03301014).
                                    dgTrt3.Rows[16].Cells[z].Value = toOhm
                                        ? (r16raw / 1000).ToString("F8")
                                        : r16raw.ToString("F6");
                                }
                                else
                                {
                                    double rPoly = findresistance_Polynomial(windLabel);
                                    if (toOhm) rPoly /= 1000;
                                    windingPoly = rPoly.ToString(CultureInfo.InvariantCulture);
                                    _varPolyWinding = windingPoly;
                                    dgTrt3.Rows[16].Cells[z].Value = windingPoly;
                                }
                            }
                        }

                        if (cool == "OFWF")
                        {
                            // ── OFWF final calculations ──────────────────────────────────
                            double r17c = V(dgTrt3.Rows[17].Cells[z].Value);
                            double r18h = V(dgTrt3.Rows[18].Cells[z].Value);
                            dgTrt3.Rows[19].Cells[z].Value = Fmt(r17c != 0 ? (r18h / r17c) * (_metalVal + _windt) - _metalVal : 0, "##0.00");

                            double r19of = V(dgTrt3.Rows[19].Cells[z].Value);
                            double r15wi = V(dgTrt3.Rows[15].Cells[z].Value);
                            double r14of = V(dgTrt3.Rows[14].Cells[z].Value);
                            dgTrt3.Rows[20].Cells[z].Value = Fmt(r19of - r15wi - r14of, "##0.00");

                            // Gradient correction OFWF
                            if (ratedA != 0 && frowAvgA != 0 && frowAvgA / ratedA != 1.0)
                            {
                                if (frowAvgA / ratedA > 1 || _gradientCorrAtLesserGreaterIavg)
                                {
                                    dgTrt3.Rows[20].Cells[1].Value = "Gradient  [Corrected]";
                                    if (cool is "ONAN" or "ONAF" or "ONWF" or "OFAF" or "OA" or "FA-I" or "FA-II")
                                        dgTrt3.Rows[18].Cells[z].Value = Fmt(Math.Pow(ratedA / frowAvgA, 1.6) * V(dgTrt3.Rows[16].Cells[z].Value), "0.#0");
                                    else if (cool is "ODAF" or "ODAF-I" or "ODAF-II")
                                        dgTrt3.Rows[18].Cells[z].Value = Fmt(Math.Pow(ratedA / frowAvgA, 2.0) * V(dgTrt3.Rows[18].Cells[z].Value), "##0.#0");
                                }
                            }

                            dgTrt3.Rows[21].Cells[z].Value = V(Txttemp3.Text);
                            dgTrt3.Rows[23].Cells[z].Value = Fmt(V(dgTrt3.Rows[5].Cells[z].Value), "##0.#0");
                            dgTrt3.Rows[24].Cells[z].Value = Fmt(V(dgTrt3.Rows[20].Cells[z].Value) + V(dgTrt3.Rows[8].Cells[z].Value), "##0.#0");
                            dgTrt3.Rows[25].Cells[z].Value = V(CmbHSfact.Text) * V(dgTrt3.Rows[20].Cells[z].Value) + V(dgTrt3.Rows[23].Cells[z].Value);
                            dgTrt3.Rows[21].Cells[z].Value = Fmt(V(dgTrt3.Rows[25].Cells[z].Value) + ParseDouble(TxtYrlyAvgTemp.Text.Trim()), "##0.#0");
                        }
                        else
                        {
                            // ── Standard (non-OFWF) final calculations ───────────────────
                            double r15c = V(dgTrt3.Rows[15].Cells[z].Value);
                            double r16h = V(dgTrt3.Rows[16].Cells[z].Value);
                            // Row 17: winding temperature at shutdown
                            dgTrt3.Rows[17].Cells[z].Value = r15c != 0
                                ? Fmt((r16h / r15c) * (_metalVal + _windt) - _metalVal, "##0.#0")
                                : "0";

                            // Row 18: average ambient at shutdown (per winding)
                            for (int l = 0; l < dgTrt.RowCount; l++)
                            {
                                if ((dgTrt.Rows[l].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "").Contains(windLabel))
                                    dgTrt3.Rows[18].Cells[z].Value = dgTrt.Rows[l - 1].Cells[(int)ColumnIndex.tAvg_8].Value;
                            }

                            // Row 19: gradient
                            double r17v = V(dgTrt3.Rows[17].Cells[z].Value);
                            double r14v = V(dgTrt3.Rows[14].Cells[z].Value);
                            double r18v = V(dgTrt3.Rows[18].Cells[z].Value);
                            dgTrt3.Rows[19].Cells[z].Value = Fmt(r17v - r14v - r18v, "##0.00");

                            // Gradient correction (VB: corrects row 19 in-place)
                            if (ratedA != 0 && frowAvgA != 0 && frowAvgA / ratedA != 1.0)
                            {
                                if (frowAvgA / ratedA > 1 || _gradientCorrAtLesserGreaterIavg)
                                {
                                    dgTrt3.Rows[18].Cells[1].Value = "Gradient  [Corrected]";
                                    if (cool is "ONAN" or "ONAF" or "ONWF" or "OFAF" or "OA" or "FA-I" or "FA-II")
                                        dgTrt3.Rows[18].Cells[z].Value = Fmt(Math.Pow(ratedA / frowAvgA, 1.6) * V(dgTrt3.Rows[19].Cells[z].Value), "0.#0");
                                    else if (cool is "ODAF" or "ODAF-I" or "ODAF-II")
                                        dgTrt3.Rows[18].Cells[z].Value = Fmt(Math.Pow(ratedA / frowAvgA, 2.0) * V(dgTrt3.Rows[19].Cells[z].Value), "##0.#0");
                                }
                            }

                            // Final output rows (VB Check6 branching)
                            double r19v = V(dgTrt3.Rows[19].Cells[z].Value);
                            double r8v = V(dgTrt3.Rows[8].Cells[z].Value);
                            double r22v = dgTrt3.Rows.Count > 22 ? V(dgTrt3.Rows[22].Cells[z].Value) : 0;
                            double r5v = V(dgTrt3.Rows[5].Cells[z].Value);
                            double yrly = ParseDouble(TxtYrlyAvgTemp.Text.Trim());
                            double hs = V(CmbHSfact.Text);

                            if (Check6.Checked)
                            {
                                dgTrt3.Rows[21].Cells[z].Value = V(Txttemp3.Text);
                                dgTrt3.Rows[23].Cells[z].Value = Fmt(r5v, "##0.#0");
                                dgTrt3.Rows[24].Cells[z].Value = Fmt(r19v + r8v, "##0.#0");
                                dgTrt3.Rows[25].Cells[z].Value = hs * r19v + V(dgTrt3.Rows[23].Cells[z].Value); // row23=row5
                                dgTrt3.Rows[21].Cells[z].Value = Fmt(V(dgTrt3.Rows[25].Cells[z].Value) + yrly, "##0.#0");
                                dgTrt3.Rows[20].Cells[z].Value = Fmt(V(dgTrt3.Rows[24].Cells[z].Value), "##0.#0");
                            }
                            else
                            {
                                dgTrt3.Rows[21].Cells[z].Value = V(Txttemp3.Text);
                                dgTrt3.Rows[23].Cells[z].Value = Fmt(r5v, "##0.#0");
                                dgTrt3.Rows[24].Cells[z].Value = Fmt(r19v + r8v, "##0.#0");
                                dgTrt3.Rows[25].Cells[z].Value = hs * r19v + r22v;
                                dgTrt3.Rows[21].Cells[z].Value = Fmt(V(dgTrt3.Rows[24].Cells[z].Value) + yrly, "##0.#0");
                                dgTrt3.Rows[20].Cells[z].Value = Fmt(V(dgTrt3.Rows[24].Cells[z].Value), "##0.#0");
                            }
                        }
                    }
                } // end coolerCount == 1

                // ── 14. Cooler > 1 path ──────────────────────────────────────────────────
                if (coolerCount > 1)
                {
                    m = 0;
                    // Rows 6-12: dual-cooler inlet/outlet at shutdown
                    for (int z = 0; z < dgTrt.RowCount; z++)
                    {
                        string xvz2 = dgTrt.Rows[z].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "";
                        bool sdM2 = FlagShutdown
                            ? (z == dgTrt.RowCount - 2 && (TrafoType == "13" ? xvz2.Contains("D") : xvz2 == "B"))
                            : (TrafoType == "13" ? xvz2.Contains("D") : xvz2 == "C");
                        if (!sdM2) continue;
                        int src2 = FlagShutdown ? z : Math.Max(0, z - 1);
                        for (int j = 3; j < dgTrt3.ColumnCount; j++)
                        {
                            double il1s = V(dgTrt.Rows[src2].Cells[(int)ColumnIndex.IL1_9].Value);
                            double il2s = V(dgTrt.Rows[src2].Cells[(int)ColumnIndex.IL2_11].Value);
                            double io1s = V(dgTrt.Rows[src2].Cells[(int)ColumnIndex.IO1_10].Value);
                            double io2s = V(dgTrt.Rows[src2].Cells[(int)ColumnIndex.IO2_12].Value);
                            dgTrt3.Rows[6].Cells[j].Value = il1s;
                            dgTrt3.Rows[7].Cells[j].Value = il2s;
                            dgTrt3.Rows[8].Cells[j].Value = (il1s + il2s) / 2;
                            dgTrt3.Rows[9].Cells[j].Value = io1s;
                            dgTrt3.Rows[10].Cells[j].Value = io2s;
                            dgTrt3.Rows[11].Cells[j].Value = (io1s + io2s) / 2;
                            dgTrt3.Rows[12].Cells[j].Value = Fmt(Math.Abs(V(dgTrt3.Rows[4].Cells[j].Value) -
                                ((V(dgTrt3.Rows[8].Cells[j].Value) - V(dgTrt3.Rows[11].Cells[j].Value)) / 2)), "##0.#0");
                        }
                        break;
                    }

                    m = 0;
                    double frowAvgAmc = crow > 0 && dgTrt.RowCount > crow - 1
                        ? V(dgTrt.Rows[crow - 1].Cells[(int)ColumnIndex.AVGA_3].Value) : 0;
                    double ratedAmc = V(cmbRatedCurrent.Text);

                    for (int z = 3; z < dgTrt3.ColumnCount; z++)
                    {
                        if (z == 3 || z == 4) m = 0;
                        else if (z == 5 || z == 6) m = 1;
                        else if (z == 7 || z == 8) m = 2;

                        // Avg top-oil correction for multi-cooler
                        if (totalLoss / minloss > 1)
                        {
                            dgTrt3.Rows[12].Cells[1].Value = "Avg.Top Oil Temp. Rise at steady state condn.[Corrected]";
                            if (cool is "ONAN" or "ONAF-I" or "ONAF-II" or "OA" or "ONAF" or "ONWF" or "FA-I" or "FA-II")
                            {
                                if (dgTrt3.Rows.Count > 12)
                                    _avgTopOil = Math.Pow(totalLoss / minloss, 0.9) * V(dgTrt3.Rows[12].Cells[z].Value);
                            }
                            else if (cool is "OFAF" or "ODAF" or "ODAF-I" or "ODAF-II" or "OFWF")
                            {
                                if (dgTrt3.Rows.Count > 13)
                                    _avgTopOil = Math.Pow(totalLoss / minloss, 1.0) * V(dgTrt3.Rows[12].Cells[z].Value);
                            }
                            dgTrt3.Rows[12].Cells[z].Value = Fmt(_avgTopOil, "##0.#0");
                        }

                        // Per-winding rows 16-22
                        string wlMC = dgTrt3.Rows[0].Cells[z].Value?.ToString() ?? "";
                        for (int d = 0; d < dgTrt.RowCount; d++)
                        {
                            if (!(dgTrt.Rows[d].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "").Contains(wlMC)) continue;
                            double il1w = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IL1_9].Value);
                            double il2w = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IL2_11].Value);
                            double io1w = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IO1_10].Value);
                            double io2w = V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.IO2_12].Value);
                            dgTrt3.Rows[16].Cells[z].Value = il1w;
                            dgTrt3.Rows[17].Cells[z].Value = il2w;
                            dgTrt3.Rows[18].Cells[z].Value = (il1w + il2w) / 2;
                            dgTrt3.Rows[19].Cells[z].Value = io1w;
                            dgTrt3.Rows[20].Cells[z].Value = io2w;
                            dgTrt3.Rows[21].Cells[z].Value = (io1w + io2w) / 2;
                            if (dgTrt3.RowCount > 22)
                                dgTrt3.Rows[22].Cells[z].Value = Fmt(
                                    Math.Abs(V(dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.TOPOILRISE_14].Value) -
                                        (((il1w + il2w) / 2) - ((io1w + io2w) / 2)) / 2), "##0.#0");
                        }

                        if (cool == "OFWF")
                        {
                            // OFWF multi-cooler: water temps from arrlist
                            string wlArr = m < arrlist.Count ? arrlist[m]?.ToString()?.Split('_')[0] ?? "" : "";
                            for (int d = 0; d < dgTrt.RowCount; d++)
                            {
                                if (!(dgTrt.Rows[d].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "").Contains(wlArr)) continue;
                                dgTrt3.Rows[23].Cells[z].Value = dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.WI1_50].Value;
                                dgTrt3.Rows[24].Cells[z].Value = dgTrt.Rows[d - 1].Cells[(int)ColumnIndex.WO1_51].Value;
                            }
                            windres(wlMC);
                            dgTrt3.Rows[25].Cells[z].Value = _windr;

                            if (dgTrt2.RowCount > 0)
                            {
                                if (polygraph == 0)
                                {
                                    double rHotMCOF = _resistVI ? V(dgTrt2.Rows[0].Cells[5].Value) : V(dgTrt2.Rows[0].Cells[3].Value);
                                    if (dgTrt2.Columns.Count > 3 && dgTrt2.Columns[3].HeaderText.Contains("milli")) rHotMCOF /= 1000;
                                    dgTrt3.Rows[26].Cells[z].Value = rHotMCOF;
                                }
                                else
                                    dgTrt3.Rows[26].Cells[z].Value = findresistance_Polynomial(wlMC).ToString(CultureInfo.InvariantCulture);
                            }

                            double r25c = V(dgTrt3.Rows[25].Cells[z].Value);
                            double r26h = V(dgTrt3.Rows[26].Cells[z].Value);
                            dgTrt3.Rows[27].Cells[z].Value = Fmt(r25c != 0 ? (r26h / r25c) * (_metalVal + _windt) - _metalVal : 0, "##0.#0");
                            dgTrt3.Rows[28].Cells[z].Value = frowAvgAmc > 0 && crow > 0 ? V(dgTrt.Rows[crow - 1].Cells[(int)ColumnIndex.tAvg_8].Value) : 0;
                            dgTrt3.Rows[29].Cells[z].Value = Fmt(V(dgTrt3.Rows[27].Cells[z].Value) - V(dgTrt3.Rows[23].Cells[z].Value) - V(dgTrt3.Rows[22].Cells[z].Value), "##0.#0");

                            double r29g = V(dgTrt3.Rows[29].Cells[z].Value);
                            double r12ao = V(dgTrt3.Rows[12].Cells[z].Value);
                            double r5mc = V(dgTrt3.Rows[5].Cells[z].Value);
                            double yrlyMC = ParseDouble(TxtYrlyAvgTemp.Text.Trim());

                            if (Check6.Checked)
                            {
                                dgTrt3.Rows[30].Cells[z].Value = Txttemp3.Text.Trim();
                                dgTrt3.Rows[32].Cells[z].Value = Fmt(r5mc, "##0.#0");
                                dgTrt3.Rows[33].Cells[z].Value = Fmt(r29g + r12ao, "##0.#0");
                                dgTrt3.Rows[34].Cells[z].Value = V(CmbHSfact.Text) * (r29g + r5mc);
                                dgTrt3.Rows[30].Cells[z].Value = Fmt(V(dgTrt3.Rows[34].Cells[z].Value) + yrlyMC, "##0.#0");
                            }
                            else
                            {
                                dgTrt3.Rows[32].Cells[z].Value = Fmt(r5mc, "##0.#0");
                                dgTrt3.Rows[33].Cells[z].Value = Fmt(r29g + r12ao, "##0.#0");
                                dgTrt3.Rows[34].Cells[z].Value = V(CmbHSfact.Text) * (r29g + r5mc);
                            }
                        }
                        else
                        {
                            // Non-OFWF multi-cooler
                            windres(wlMC);
                            _boolFormLoad = false;
                            if (cmbWinding.Items.Contains(wlMC)) cmbWinding.SelectedItem = wlMC;
                            _boolFormLoad = true;
                            await LoadTab2DataAsync();

                            if (dgTrt3.RowCount > 22)
                            {
                                bool milliMC = dgTrt2.Columns.Count > 3 && dgTrt2.Columns[3].HeaderText.Contains("milli");
                                if (chkRes)
                                    dgTrt3.Rows[23].Cells[z].Value = _windr;
                                else
                                    dgTrt3.Rows[23].Cells[z].Value = milliMC ? (_windr / 1000).ToString("F7") : _windr.ToString("F7");

                                if (dgTrt2.RowCount > 0)
                                {
                                    if (polygraph == 0)
                                    {
                                        double r24raw = _resistVI ? V(dgTrt2.Rows[0].Cells[5].Value) : V(dgTrt2.Rows[0].Cells[3].Value);
                                        dgTrt3.Rows[24].Cells[z].Value = (milliMC ? r24raw / 1000 : r24raw).ToString("F7");
                                    }
                                    else
                                    {
                                        double r24poly = milliMC
                                            ? findresistance_Polynomial(wlMC) / 1000
                                            : findresistance_Polynomial(wlMC);
                                        dgTrt3.Rows[24].Cells[z].Value = r24poly.ToString(CultureInfo.InvariantCulture);
                                    }
                                }

                                double r23c2 = V(dgTrt3.Rows[23].Cells[z].Value);
                                double r24h2 = V(dgTrt3.Rows[24].Cells[z].Value);
                                dgTrt3.Rows[25].Cells[z].Value = r23c2 != 0
                                    ? ((r24h2 / r23c2) * (_metalVal + _windt) - _metalVal).ToString("F2")
                                    : "0";

                                // Row 26: ambient from frow-1 row if winding label matches
                                if (crow < dgTrt.RowCount && crow > 0 &&
                                    (dgTrt.Rows[crow].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? "").Contains(wlMC))
                                    dgTrt3.Rows[26].Cells[z].Value = V(dgTrt.Rows[crow - 1].Cells[(int)ColumnIndex.tAvg_8].Value);

                                double r25t = V(dgTrt3.Rows[25].Cells[z].Value);
                                double r22a2 = V(dgTrt3.Rows[22].Cells[z].Value);
                                double r26am = V(dgTrt3.Rows[26].Cells[z].Value);
                                dgTrt3.Rows[27].Cells[z].Value = Fmt(r25t - r22a2 - r26am, "##0.#0");

                                double r27g2 = V(dgTrt3.Rows[27].Cells[z].Value);
                                double r12a2 = V(dgTrt3.Rows[12].Cells[z].Value);
                                double r5mc2 = V(dgTrt3.Rows[5].Cells[z].Value);

                                if (Check6.Checked)
                                {
                                    dgTrt3.Rows[28].Cells[z].Value = Txttemp3.Text.Trim();
                                    dgTrt3.Rows[29].Cells[z].Value = V(CmbHSfact.Text) * r27g2 + r5mc2 + ParseDouble(TxtYrlyAvgTemp.Text);
                                    dgTrt3.Rows[31].Cells[z].Value = Fmt(r5mc2, "##0.#0");
                                    dgTrt3.Rows[32].Cells[z].Value = Fmt(r27g2 + r12a2, "##0.#0");
                                    dgTrt3.Rows[33].Cells[z].Value = V(CmbHSfact.Text) * r27g2 + r5mc2;
                                    dgTrt3.Rows[28].Cells[z].Value = Fmt(V(dgTrt3.Rows[32].Cells[z].Value), "##0.#0");
                                }
                                else
                                {
                                    dgTrt3.Rows[28].Cells[z].Value = Fmt(r5mc2, "##0.#0");
                                    dgTrt3.Rows[31].Cells[z].Value = Fmt(r5mc2, "##0.#0");
                                    dgTrt3.Rows[32].Cells[z].Value = r27g2 + r12a2;
                                    dgTrt3.Rows[28].Cells[z].Value = Fmt(V(dgTrt3.Rows[32].Cells[z].Value), "##0.#0");
                                }
                            }
                        }
                    }
                } // end coolerCount > 1

            WriteSummary:
                // ── 15. Guard: need data columns ────────────────────────────────────────
                if (dgTrt3.Rows[0].Cells.Count <= 3) return;

                // ── 16. Write trt_details_for_Report ─────────────────────────────────────
                try
                {
                    string snR = Esc(serialNo);
                    string keyR = Esc(cmbKey.Text);
                    if (QueryDataTable($"SELECT * FROM trt_details_for_Report WHERE MainId={GlobalState.BulkMainID} AND LotId={GlobalState.LotId} AND srno='{snR}' AND llkey='{keyR}'").Rows.Count > 0)
                        ExecSql($"DELETE FROM trt_details_for_Report WHERE MainId={GlobalState.BulkMainID} AND LotId={GlobalState.LotId} AND srno='{snR}' AND llkey='{keyR}'");

                    string kva = cool.Contains('/') ? cool[(cool.LastIndexOf('/') + 1)..] : cool;
                    string prim = Esc(dgTrt3.Rows[0].Cells.Count > 3 ? dgTrt3.Rows[0].Cells[3].Value?.ToString() : "");

                    string strCol = "INSERT INTO trt_details_for_Report(MainId,LotId,srno,llkey,kva,prim,sec,Guarantee";
                    string strVal = $" VALUES({GlobalState.BulkMainID},{GlobalState.LotId},'{snR}','{keyR}','{Esc(kva)}','{prim}',";
                    strVal += dgTrt3.Rows[0].Cells.Count > 4
                        ? $"'{Esc(dgTrt3.Rows[0].Cells[4].Value?.ToString())}'"
                        : "null";
                    strVal += ",'')"; // temp_rise_coil (DTTParm not in C# model — leave empty)

                    for (int i = 0; i < dgTrt3.Rows.Count; i++)
                    {
                        string cell1i = dgTrt3.Rows[i].Cells[1].Value?.ToString() ?? "";
                        if (cell1i == "Top Oil Temp. Rise")
                        {
                            strCol += ",topoil";
                            strVal = strVal[..^1] + $",'{Esc(dgTrt3.Rows[i].Cells[3].Value?.ToString())}')";
                        }
                        if (cell1i is "Winding Temp. Rise" or "Winding Temp.Rise")
                        {
                            strCol += ",primWindRise";
                            strVal = strVal[..^1] + $",'{Esc(dgTrt3.Rows[i].Cells[3].Value?.ToString())}'";
                            if (dgTrt3.Rows[0].Cells.Count > 4)
                            {
                                strCol += ",secWindRise";
                                strVal += $",'{Esc(dgTrt3.Rows[i].Cells[4].Value?.ToString())}')";
                            }
                            else
                            {
                                strCol += ",secWindRise";
                                strVal += ",null)";
                            }
                            if (dgTrt3.Rows[0].Cells.Count == 6)
                            {
                                strVal = strVal[..^1] + $",'{Esc(dgTrt3.Rows[0].Cells[5].Value?.ToString())}')";
                                strCol += ",tert,tertWindRise";
                                strVal = strVal[..^1] + $",'{Esc(dgTrt3.Rows[i].Cells[5].Value?.ToString())}')";
                            }
                        }
                    }
                    ExecSql(strCol + ")" + strVal);
                }
                catch (Exception innerEx)
                {
                    _logger.LogError("udtr.WriteSummary", innerEx);
                    MessageBox.Show(innerEx.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.udtr", ex);
                MessageBox.Show(ex.Message);
            }
        }

        // Returns the extrapolated resistance at t=0 using a polynomial fit on dgTrt2 data.
        // TODO: full VB findresistance_Polynomial() logic not yet ported.
        private double findresistance_Polynomial(string winding)
        {
            // Stub — returns first row's resistance value as a fallback.
            if (dgTrt2.RowCount > 0 && dgTrt2.Columns.Count > 3)
                return ParseDouble(dgTrt2.Rows[0].Cells[3].Value?.ToString());
            return 0;
        }

        #endregion

        #region Tab 2 — Resistance Extrapolation (trt-s2)

        private void InitializeDgTrt2ColumnHeaders()
        {
            if (dgTrt2.Columns.Count < 6) return;
            string unit = CmbUnit.Text.Trim();
            string winding = cmbWinding.Text;
            if (string.IsNullOrWhiteSpace(unit)) unit = "Ω";
            string label = string.IsNullOrWhiteSpace(_tnot) ? string.Empty : _tnot + " ";
            bool isHvLv = winding == "HV/LV";
            string header = winding == "HV" ? _windingHvUnit : winding == "LV" ? _windingLvUnit : _windingHvUnit;
            string header5 = isHvLv ? _windingLvUnit : header;
            string exPrefix = isHvLv ? "" : "Ex. ";
            if (_resistVI)
            {
                dgTrt2.Columns[0].HeaderText = "Time";
                dgTrt2.Columns[1].HeaderText = "Sec.";
                dgTrt2.Columns[2].HeaderText = "Voltage (V)";
                dgTrt2.Columns[3].HeaderText = "Current (A)";
                dgTrt2.Columns[4].HeaderText = label + "R (" + header + ")";
                dgTrt2.Columns[5].HeaderText = label + exPrefix + "R (" + header5 + ")";
                dgTrt2.Columns[4].Visible = true;
                dgTrt2.Columns[5].Visible = true;
            }
            else
            {
                dgTrt2.Columns[0].HeaderText = "Time";
                dgTrt2.Columns[1].HeaderText = "Sec.";
                dgTrt2.Columns[2].HeaderText = label + "R (" + header + ")";
                dgTrt2.Columns[3].HeaderText = label + exPrefix + "R (" + header5 + ")";
                dgTrt2.Columns[4].Visible = false;
                dgTrt2.Columns[5].Visible = false;
            }

            // Columns 3 and 4 hold numeric readings (Current or Resistance depending on
            // _resistVI above) — default their display to 2 decimal places.
            dgTrt2.Columns[3].DefaultCellStyle.Format = "0.00";
            dgTrt2.Columns[4].DefaultCellStyle.Format = "0.00";
        }

        private void BtnAddRow2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnAddRow2_Click");

                // Default interval to 30 if Txtres is not yet filled
                if (string.IsNullOrWhiteSpace(cmbresinterval.Text))
                    cmbresinterval.Text = "30";

                if (!double.TryParse(cmbresinterval.Text, out double interval) || interval <= 0)
                {
                    MessageBox.Show("Select Time interval");
                    return;
                }

                if (dgTrt2.RowCount == 0)
                {
                    dgTrt2.RowCount = 1;
                    dgTrt2.Rows[0].Cells[0].Value = DateTime.Today.ToString("mm:ss"); // "00:00"
                    dgTrt2.Rows[0].Cells[1].Value = "0";
                }
                else
                {
                    string prevTime = dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[0].Value?.ToString() ?? "00:00";
                    DateTime next = DateTime.Parse("00:" + prevTime).AddSeconds(interval);
                    long elapsedSec = (long)(next - DateTime.Today).TotalSeconds;

                    dgTrt2.RowCount += 1;
                    dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[0].Value = next.ToString("mm:ss");
                    dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[1].Value = elapsedSec.ToString();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnAddRow2_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelRow2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                if (dgTrt2.Rows.Count > 1)
                {
                    int lastDataRow = dgTrt2.Rows.Count - 1;
                    if (dgTrt2.Rows[lastDataRow].IsNewRow && lastDataRow > 0)
                        lastDataRow--;
                    if (lastDataRow >= 0)
                        dgTrt2.Rows.RemoveAt(lastDataRow);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnDelRow2_Click", ex);
            }
        }

        private void BtnExtraPolate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;

                int yCol = _resistVI ? 4 : 2;   // V/I mode: computed R in col 4; normal: measured R in col 2
                int outCol = _resistVI ? 5 : 3;   // V/I mode: write ex_res to col 5; normal: col 3

                // Find first row with a valid Y reading (mirrors VB exrow detection)
                _exRow = 0;
                for (int i = 0; i < dgTrt2.Rows.Count; i++)
                {
                    if (dgTrt2.Rows[i].IsNewRow) break;
                    if (ParseDouble(dgTrt2.Rows[i].Cells[yCol].Value?.ToString()) > 0)
                    {
                        _exRow = i;
                        break;
                    }
                }

                int n = 0;
                double xa = 0, ya = 0, xy = 0, xsa = 0, xsya = 0, xca = 0, xfa = 0;

                // Accumulate sums for quadratic regression R = a + b*t + c*t²
                for (int i = _exRow; i < dgTrt2.Rows.Count; i++)
                {
                    if (dgTrt2.Rows[i].IsNewRow) break;
                    double t = ParseDouble(dgTrt2.Rows[i].Cells[1].Value?.ToString());
                    double y = ParseDouble(dgTrt2.Rows[i].Cells[yCol].Value?.ToString());
                    if (t == 0 && y == 0) continue;

                    n++;
                    xa += t;
                    ya += y;
                    xy += t * y;
                    xsa += t * t;
                    xsya += t * t * y;
                    xca += t * t * t;
                    xfa += t * t * t * t;
                }

                if (n < 3)
                {
                    MessageBox.Show("Need at least 3 data points for extrapolation.", "Insufficient Data",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Solve 3×3 normal equations via Cramer's rule
                double d = (n * (xsa * xfa - xca * xca))
                          - (xa * (xa * xfa - xca * xsa))
                          + (xsa * (xa * xca - xsa * xsa));

                if (Math.Abs(d) < 1e-15)
                {
                    MessageBox.Show("Cannot extrapolate — singular matrix (collinear data).", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double d1 = (ya * (xsa * xfa - xca * xca))
                          - (xy * (xa * xfa - xca * xsa))
                          + (xsya * (xa * xca - xsa * xsa));

                // Correct cofactor expansion for b (VB: x12*ya + x22*xy + x32*xsya)
                double d2 = -(ya * (xa * xfa - xsa * xca))
                           + (xy * (n * xfa - xsa * xsa))
                           - (xsya * (n * xca - xa * xsa));

                double d3 = (n * (xsa * xsya - xca * xy))
                          - (xa * (xa * xsya - xca * ya))
                          + (xsa * (xa * xy - xsa * ya));

                double a = d1 / d;   // R₀ intercept
                double b = d2 / d;
                double c = d3 / d;

                _r0 = a;
                TxtR0.Text = _r0.ToString("0.000000");

                // Write extrapolated values to the correct output column
                for (int j = 0; j < dgTrt2.Rows.Count; j++)
                {
                    if (dgTrt2.Rows[j].IsNewRow) break;
                    double t = ParseDouble(dgTrt2.Rows[j].Cells[1].Value?.ToString());
                    double rEx = a + b * t + c * t * t;
                    dgTrt2.Rows[j].Cells[outCol].Value = rEx.ToString("0.000000");
                }

                PlotExtrapolationChart(a, b, c);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnExtraPolate_Click", ex);
                MessageBox.Show($"Extrapolation failed: {ex.Message}");
            }
        }

        private void PlotExtrapolationChart(double a, double b, double c)
        {
            try
            {
                chart1.Series.Clear();

                var measured = new System.Windows.Forms.DataVisualization.Charting.Series("Measured")
                {
                    ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point,
                    Color = Color.Blue,
                };
                var extrapolated = new System.Windows.Forms.DataVisualization.Charting.Series("Extrapolated")
                {
                    ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line,
                    Color = Color.Red,
                };

                for (int i = 0; i < dgTrt2.Rows.Count; i++)
                {
                    if (dgTrt2.Rows[i].IsNewRow) break;
                    double t = ParseDouble(dgTrt2.Rows[i].Cells[1].Value?.ToString());
                    double y = ParseDouble(dgTrt2.Rows[i].Cells[2].Value?.ToString());
                    if (y > 0)
                        measured.Points.AddXY(t, y);

                    double rEx = a + b * t + c * t * t;
                    extrapolated.Points.AddXY(t, rEx);
                }

                // Add t=0 point on extrapolated line
                extrapolated.Points.AddXY(0, a);

                chart1.Series.Add(measured);
                chart1.Series.Add(extrapolated);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.PlotExtrapolationChart", ex);
            }
        }

        private void BtnGraph2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnGraph2_Click");
                if (dgTrt2.RowCount == 0) return;

                bool isPolyGraph = (_ctPanel?.TrtPolygraph ?? 0) == 1;

                if (!isPolyGraph)
                {
                    // ── Chart mode ──────────────────────────────────────────────────
                    // Y column: col 5 (ex_res) when _resistVI, col 3 (extrapolated R) otherwise
                    // X column: col 1 (elapsed sec), divided by 10 in _resistVI mode
                    int yCol = _resistVI ? 5 : 3;

                    // Verify there is data in the Y column
                    string? firstY = dgTrt2.RowCount > 1 ? dgTrt2.Rows[1].Cells[yCol].Value?.ToString() : null;
                    if (!_resistVI && string.IsNullOrEmpty(firstY)) return;

                    double yMin = double.MaxValue, yMax = double.MinValue;
                    for (int i = 0; i < dgTrt2.RowCount; i++)
                    {
                        if (dgTrt2.Rows[i].IsNewRow) break;
                        double v = ParseDouble(dgTrt2.Rows[i].Cells[yCol].Value?.ToString());
                        if (v < yMin) yMin = v;
                        if (v > yMax) yMax = v;
                    }

                    var series1 = chart1.Series[0];
                    series1.Points.Clear();
                    series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
                    series1.IsValueShownAsLabel = true;
                    series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
                    series1.MarkerColor = Color.Magenta;
                    series1["LabelStyle"] = "TopRight";

                    chart1.ChartAreas[0].AxisY.Minimum = yMin;
                    chart1.ChartAreas[0].AxisY.Maximum = yMax;
                    chart1.ChartAreas[0].AxisX.IsMarginVisible = false;
                    chart1.ChartAreas[0].AxisY.LabelStyle.Enabled = true;

                    foreach (DataGridViewRow dr in dgTrt2.Rows)
                    {
                        if (dr.IsNewRow) break;
                        double xVal = ParseDouble(dr.Cells[1].Value?.ToString());
                        double yVal = ParseDouble(dr.Cells[yCol].Value?.ToString());
                        if (_resistVI) xVal /= 10.0;
                        series1.Points.AddXY(xVal, yVal);
                    }

                    // Save PNG to temp folder for later use by ConvertChartToBytes
                    try
                    {
                        string imgDir = _ctPanel?.IOImagePath ?? System.IO.Path.GetTempPath();
                        if (!System.IO.Directory.Exists(imgDir))
                            System.IO.Directory.CreateDirectory(imgDir);
                        chart1.SaveImage(
                            System.IO.Path.Combine(imgDir, "test123.png"),
                            System.Windows.Forms.DataVisualization.Charting.ChartImageFormat.Png);
                    }
                    catch { }

                    chart1.Visible = true;
                    pbGraph.Visible = false;
                }
                else
                {
                    // ── Polynomial graph mode — Excel COM trendline ──────────────────
                    // X = col 1 (elapsed sec); Y = col 4 (_resistVI) or col 2 (normal)
                    int yCol = _resistVI ? 4 : 2;

                    string imgDir = _ctPanel?.IOImagePath ?? System.IO.Path.GetTempPath();
                    if (!System.IO.Directory.Exists(imgDir))
                        System.IO.Directory.CreateDirectory(imgDir);
                    string fname = System.IO.Path.Combine(imgDir, "test1234.png");

                    dynamic? xlApp = null; dynamic? wb = null;
                    dynamic? sheet = null; dynamic? xlChart = null;
                    try
                    {
                        xlApp = Activator.CreateInstance(Type.GetTypeFromProgID("Excel.Application")!);
                        xlApp.Visible = false;
                        wb = xlApp.Workbooks.Add();
                        sheet = wb.ActiveSheet;

                        int r = 0;
                        for (int i = 0; i < dgTrt2.RowCount; i++)
                        {
                            if (dgTrt2.Rows[i].IsNewRow) break;
                            double xv = ParseDouble(dgTrt2.Rows[i].Cells[1].Value?.ToString());
                            double yv = ParseDouble(dgTrt2.Rows[i].Cells[yCol].Value?.ToString());
                            if (yv != 0)
                            {
                                sheet.Cells[r + 1, 1] = xv;
                                sheet.Cells[r + 1, 2] = yv;
                                r++;
                            }
                        }

                        xlChart = sheet.Parent.Charts.Add();
                        xlChart.ChartType = -4169; // xlXYScatter
                        dynamic chartRange = sheet.Range["A1", "B" + r];
                        xlChart.SetSourceData(chartRange);
                        xlChart.HasTitle = false;
                        xlChart.HasLegend = false;
                        xlChart.SeriesCollection(1).HasDataLabels = true;
                        xlChart.SeriesCollection(1).DataLabels.Font.Size = 15;

                        // Add order-2 polynomial trendline with equation displayed
                        xlChart.SeriesCollection(1).Trendlines.Add(
                            5,          // xlPolynomial
                            2,          // Order = 2
                            0, 0,       // Forward / Backward
                            true,       // DisplayEquation
                            false);     // DisplayRSquared
                        xlChart.SeriesCollection(1).Trendlines(1).Select();
                        dynamic myTrendLine = xlChart.SeriesCollection(1).Trendlines(1);
                        myTrendLine.DataLabel.Font.Size = 20;
                        myTrendLine.DataLabel.Left = 250;
                        myTrendLine.DataLabel.Top = 20;

                        // Extract R² / equation coefficient from label (split on "+", take index 1)
                        string labelText = myTrendLine.DataLabel.Text?.ToString() ?? string.Empty;
                        string[] parts = labelText.Split('+');
                        _r2Trendline = parts.Length > 1 ? parts[1] : labelText;

                        try { xlChart.Export(Filename: fname, FilterName: "PNG"); }
                        catch
                        {
                            fname = System.IO.Path.Combine(imgDir, "test123A.png");
                            xlChart.Export(Filename: fname, FilterName: "PNG");
                        }

                        System.Runtime.InteropServices.Marshal.ReleaseComObject(chartRange);
                    }
                    finally
                    {
                        try { if (xlChart != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(xlChart); } catch { }
                        try { if (sheet != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(sheet); } catch { }
                        try { if (wb != null) { wb.Close(false); System.Runtime.InteropServices.Marshal.ReleaseComObject(wb); } } catch { }
                        try { if (xlApp != null) { xlApp.DisplayAlerts = false; xlApp.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApp); } } catch { }
                        GC.Collect();
                    }

                    // Load exported image into pbGraph
                    if (System.IO.File.Exists(fname))
                    {
                        pbGraph.Image?.Dispose();
                        pbGraph.Image = Image.FromFile(fname);
                    }

                    chart1.Visible = false;
                    pbGraph.Visible = true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnGraph2_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnSave2_Click(object sender, EventArgs e)
        {
            if (!RequireCustomerSelected()) return;
            list.Add("BtnSave2_Click");
            UseWaitCursor = true;
            try
            {
                string serialNo = GlobalState.SerialNo1;
                string testKey = cmbKey.Text.Trim();
                string winding = cmbWinding.Text.Trim();
                string phase = cmbPhase.Text.Trim();
                string supp = cmbSupply.Text.Trim();
                string shortCircuit = cmbShortCircuit.Text.Trim();
                string coolType = cmbCooling.Text.Trim();
                string dry = comboBox1.Text.Trim();
                bool isPolyGraph = (_ctPanel?.TrtPolygraph ?? 0) == 1;

                // Resolve the TemperatureRiseTest header (needed for ResistanceMeasurement FK)
                var tests = await _temperatureRiseTestRepository.GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1);
                var header = tests.FirstOrDefault(t =>
                    string.Equals(t.TestKey, testKey, StringComparison.OrdinalIgnoreCase));

                if (header == null)
                {
                    MessageBox.Show("Save Tab 1 data first before saving resistance data.", "No Test Key",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgTrt2.Rows.Count <= 1)
                {
                    MessageBox.Show("No resistance data to save.", "Empty Grid",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Application.DoEvents();

                // ── Re-plot polynomial graph if required ────────────────────────────
                if (isPolyGraph)
                    BtnGraph2_Click(sender, e);

                // ── Determine which winding labels to delete from trt_cool_curve ───
                var windingsToDelete = winding.Contains("/")
                    ? winding.Split('/').Select(w => w.Trim()).ToList()
                    : new List<string> { winding };

                await _temperatureRiseTestRepository.DeleteCoolCurvesAsync(
                    serialNo, supp, shortCircuit, coolType, phase,
                    windingsToDelete, dry, Drytype);

                // ── Last C-row average temperature (ambient during test) ────────────
                double ambTemp = dgTrt.RowCount >= 2
                    ? ParseDouble(dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.tAvg_8].Value?.ToString())
                    : 0;

                // ── Insert trt_cool_curve rows ────────────────────────────────────
                if (_resistVI)
                {
                    // V/I measurement mode: col0=time, col1=sec, col2=volt, col3=curr, col4=res, col5=ex_res
                    for (int i = 0; i < dgTrt2.Rows.Count; i++)
                    {
                        if (dgTrt2.Rows[i].IsNewRow) continue;
                        string exRes = isPolyGraph
                            ? _r2Trendline.ToString()
                            : (dgTrt2.Rows[i].Cells[5].Value?.ToString() ?? string.Empty);
                        await _temperatureRiseTestRepository.AddCoolCurveAsync(new TrtCoolCurve
                        {
                            TrSrNo = serialNo,
                            R0 = _r0,
                            LlKey = testKey,
                            MainId = GlobalState.BulkMainID,
                            LotId = GlobalState.LotId,
                            Supp = supp,
                            Short = shortCircuit,
                            CoolType = coolType,
                            Mcurr = cmbRatedCurrent.Text.Trim(),
                            TapPos = txtTapNo.Text.Trim(),
                            TLoss = string.Empty,
                            Min1 = dgTrt2.Rows[i].Cells[0].Value?.ToString(),
                            Sec = dgTrt2.Rows[i].Cells[1].Value?.ToString(),
                            Volt = ParseDouble(dgTrt2.Rows[i].Cells[2].Value?.ToString()),
                            Curr = ParseDouble(dgTrt2.Rows[i].Cells[3].Value?.ToString()),
                            Res = dgTrt2.Rows[i].Cells[4].Value?.ToString(),
                            ExRes = exRes,
                            CoolC = winding,
                            Phase = phase,
                            TNote = _tnot,
                            RIndex = i + 1,
                            Dry = dry,
                            WindRes = txtCoolRes1.Text.Trim(),
                            Amb = ambTemp.ToString(),
                            WindTemp = Txtres.Text.Trim(),
                            CoolUnit = CmbUnit.Text.Trim(),
                            TestDate = DateTime.Now,
                        });
                    }
                }
                else if (winding.Contains("/"))
                {
                    // Simultaneous multi-winding: each part gets its own rows.
                    // col0=time, col1=sec, col2=res_wdg0, col3=res_wdg1, col4=res_wdg2
                    var parts = winding.Split('/').Select(p => p.Trim()).ToArray();
                    int[] resCols = { 2, 3, 4 };
                    string[] coolRes = { txtCoolRes1.Text.Trim(), txtCoolRes2.Text.Trim(), txtCoolRes3.Text.Trim() };

                    for (int w = 0; w < Math.Min(parts.Length, 3); w++)
                    {
                        for (int i = 0; i < dgTrt2.Rows.Count; i++)
                        {
                            if (dgTrt2.Rows[i].IsNewRow) continue;
                            await _temperatureRiseTestRepository.AddCoolCurveAsync(new TrtCoolCurve
                            {
                                TrSrNo = serialNo,
                                R0 = _r0,
                                LlKey = testKey,
                                MainId = GlobalState.BulkMainID,
                                LotId = GlobalState.LotId,
                                Supp = supp,
                                Short = shortCircuit,
                                CoolType = coolType,
                                Mcurr = cmbRatedCurrent.Text.Trim(),
                                TapPos = txtTapNo.Text.Trim(),
                                TLoss = string.Empty,
                                Min1 = dgTrt2.Rows[i].Cells[0].Value?.ToString(),
                                Sec = dgTrt2.Rows[i].Cells[1].Value?.ToString(),
                                Res = dgTrt2.Rows[i].Cells[resCols[w]].Value?.ToString(),
                                ExRes = string.Empty,
                                CoolC = parts[w],
                                Phase = phase,
                                TNote = _tnot,
                                RIndex = i + 1,
                                Dry = dry,
                                WindRes = coolRes[w],
                                Amb = ambTemp.ToString(),
                                WindTemp = Txtres.Text.Trim(),
                                CoolUnit = CmbUnit.Text.Trim(),
                                TestDate = DateTime.Now,
                            });
                        }
                    }
                }
                else
                {
                    // Single winding: col0=time, col1=sec, col2=res, col3=ex_res
                    for (int i = 0; i < dgTrt2.Rows.Count; i++)
                    {
                        if (dgTrt2.Rows[i].IsNewRow) continue;
                        string exRes = isPolyGraph
                            ? _r2Trendline.ToString()
                            : (dgTrt2.Rows[i].Cells[3].Value?.ToString() ?? string.Empty);
                        await _temperatureRiseTestRepository.AddCoolCurveAsync(new TrtCoolCurve
                        {
                            TrSrNo = serialNo,
                            R0 = _r0,
                            LlKey = testKey,
                            MainId = GlobalState.BulkMainID,
                            LotId = GlobalState.LotId,
                            Supp = supp,
                            Short = shortCircuit,
                            CoolType = coolType,
                            Mcurr = cmbRatedCurrent.Text.Trim(),
                            TapPos = txtTapNo.Text.Trim(),
                            TLoss = string.Empty,
                            Min1 = dgTrt2.Rows[i].Cells[0].Value?.ToString(),
                            Sec = dgTrt2.Rows[i].Cells[1].Value?.ToString(),
                            Res = dgTrt2.Rows[i].Cells[2].Value?.ToString(),
                            ExRes = exRes,
                            CoolC = winding,
                            Phase = phase,
                            TNote = _tnot,
                            RIndex = i + 1,
                            Dry = dry,
                            WindRes = txtCoolRes1.Text.Trim(),
                            Amb = ambTemp.ToString(),
                            WindTemp = Txtres.Text.Trim(),
                            CoolUnit = CmbUnit.Text.Trim(),
                            TestDate = DateTime.Now,
                        });
                    }
                }

                // ── Save chart image to Trt_image (only for single winding) ─────────
                if (!winding.Contains("/"))
                {
                    await _temperatureRiseTestRepository.DeleteCoolCurveImageAsync(
                        serialNo, testKey, winding, phase);
                    await _temperatureRiseTestRepository.AddCoolCurveImageAsync(new TrtImage
                    {
                        TrSrNo = serialNo,
                        LlKey = testKey,
                        MainId = GlobalState.BulkMainID,
                        LotId = GlobalState.LotId,
                        CoolC = winding,
                        Phase = phase,
                        CoolType = coolType,
                        Image = ConvertChartToBytes(),
                    });
                }

                // ── Also persist to ResistanceMeasurement (new-arch storage) ────────
                await _temperatureRiseTestRepository.DeleteResistanceMeasurementAsync(header.Id, winding, phase);
                var rm = new ResistanceMeasurement
                {
                    TemperatureRiseTestId = header.Id,
                    Winding = winding,
                    Phase = phase,
                    R0Value = (decimal)_r0,
                    ResistanceInterval = Txtres.Text.Trim(),
                    MeasurementType = "TRT",
                    Unit = CmbUnit.Text.Trim(),
                    CoolResEnabled = txtCoolRes2.Visible,
                    Channel1 = txtCoolRes1.Text.Trim(),
                };
                await _temperatureRiseTestRepository.AddResistanceMeasurementAsync(rm);

                foreach (DataGridViewRow row in dgTrt2.Rows)
                {
                    if (row.IsNewRow) continue;
                    int resCol = _resistVI ? 4 : 2;
                    int exResCol = _resistVI ? 5 : 3;
                    await _temperatureRiseTestRepository.AddResistanceMeasurementReadingAsync(
                        new ResistanceMeasurementReading
                        {
                            ResistanceMeasurementId = rm.Id,
                            ReadingTime = row.Cells[0].Value?.ToString() ?? string.Empty,
                            Temperature = (decimal)ParseDouble(row.Cells[1].Value?.ToString()),
                            ResistanceValue = (decimal)ParseDouble(row.Cells[resCol].Value?.ToString()),
                            Remarks = row.Cells[exResCol].Value?.ToString() ?? string.Empty,
                        });
                }

                _flagExtrapolate = true;
                BtnExtraPolate.Enabled = true;
                MessageBox.Show("Data saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnSave2_Click", ex);
                MessageBox.Show($"Save failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private byte[] ConvertChartToBytes()
        {
            try
            {
                using var ms = new System.IO.MemoryStream();
                chart1.SaveImage(ms, System.Windows.Forms.DataVisualization.Charting.ChartImageFormat.Png);
                return ms.ToArray();
            }
            catch
            {
                return Array.Empty<byte>();
            }
        }

        private async void BtnBack2_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnBack2_Click");
                if (BtnSave2.Enabled)
                {
                    var ans = MessageBox.Show("Do you want to save Data?",
                        "TTP", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (ans == DialogResult.Yes)
                    {
                        BtnSave2_Click(sender, new EventArgs());
                        if (isError) return;
                    }
                }
                SSTab1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                SSTab1.SelectedIndex = 0;
                _logger.LogError("TemperatureRiseTestForm.BtnBack2_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnPrint1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;

                string srNo = cmbSerialNumber.Text.Trim();
                if (string.IsNullOrWhiteSpace(srNo))
                    srNo = GlobalState.SerialNo1?.Trim() ?? string.Empty;
                int mainId = GlobalState.BulkMainID;
                int lotId = GlobalState.LotId;

                var ds1Task = _reportDataService.GetTrt3DataSet1Async(mainId, lotId, srNo);
                var ds2Task = _reportDataService.GetTATReportDataSet2Async(mainId, srNo);
                var ds3Task = _reportDataService.GetTATReportDataSet3Async();
                var ds5Task = _reportDataService.GetTrt3DataSet5Async(mainId, srNo);
                var cpTask = _reportDataService.GetTrt3ControlPanelAsync();
                var ds8Task = _reportDataService.GetTrt3DataSet8Async(mainId);

                await Task.WhenAll(ds1Task, ds2Task, ds3Task, ds5Task, cpTask, ds8Task);

                var ds1 = ds1Task.Result.ToList();
                var ds2 = ds2Task.Result.ToList();
                var ds3 = ds3Task.Result.ToList();
                var ds5 = ds5Task.Result.ToList();
                var cp = cpTask.Result != null ? new[] { cpTask.Result }.ToList() : new List<Trt3ControlPanelDto>();
                var ds8 = ds8Task.Result.ToList();

                foreach (var rh in ds3)
                {
                    rh.Logo1Path = ResolveLogoUri_Trt(rh.Logo1Data, rh.Logo1Path);
                    rh.Logo2Path = ResolveLogoUri_Trt(rh.Logo2Data, rh.Logo2Path);
                }

                string reportPath = System.IO.Path.Combine(
                    Application.StartupPath, "Reports", "TempratureRiseTest.rdl");

                if (!System.IO.File.Exists(reportPath))
                {
                    MessageBox.Show($"Report file not found:\n{reportPath}",
                        "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dataSources = new List<Microsoft.Reporting.WinForms.ReportDataSource>
                {
                    new("DataSet1",            ds1),
                    new("DataSet2",            ds2),
                    new("DataSet3",            ds3),
                    new("DataSet5",            ds5),
                    new("DataSetControlPanel", cp),
                    new("DataSet8",            ds8),
                };

                var parameters = new List<Microsoft.Reporting.WinForms.ReportParameter>
                {
                    new("srno",   srNo),
                    new("mainId", mainId.ToString()),
                    new("LotId",  lotId.ToString()),
                };

                var preview = new ReportPreviewForm(reportPath, dataSources, parameters);
                preview.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnPrint1_Click", ex);
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string? ResolveLogoUri_Trt(byte[]? data, string? path)
        {
            if (data != null && data.Length > 0)
            {
                try
                {
                    string tmp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"logo_{Guid.NewGuid():N}.png");
                    System.IO.File.WriteAllBytes(tmp, data);
                    return new Uri(tmp).AbsoluteUri;
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
                return new Uri(path).AbsoluteUri;
            return path;
        }

        private async void BtnPrint2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;

                string srNo = cmbSerialNumber.Text.Trim();
                if (string.IsNullOrWhiteSpace(srNo))
                    srNo = GlobalState.SerialNo1?.Trim() ?? string.Empty;
                int mainId = GlobalState.BulkMainID;
                int lotId = GlobalState.LotId;
                string phase = cmbPhase.Text.Trim();
                string llKey = cmbKey.Text.Trim();

                // Filter the printed cool-curve/image data to the winding(s) currently
                // selected in cmbWinding: "HV" -> HV only, "LV" -> LV only, a combined
                // "HV/LV" selection -> both (same split used when saving trt_cool_curve
                // rows, since a combined selection is stored as separate per-winding rows).
                string windingSel = cmbWinding.Text.Trim();
                List<string>? windingFilter = string.IsNullOrWhiteSpace(windingSel)
                    ? null
                    : (windingSel.Contains("/")
                        ? windingSel.Split('/').Select(w => w.Trim()).ToList()
                        : new List<string> { windingSel });

                var ds1Task = _reportDataService.GetResistCurveDs1Async(srNo, phase, windingFilter);
                var ds3Task = _reportDataService.GetTATReportDataSet3Async();
                var ds5Task = _reportDataService.GetResistCurveDs5Async(mainId, srNo, phase, llKey, windingFilter);
                var ds10Task = _reportDataService.GetResistCurveDs10Async(mainId);

                await Task.WhenAll(ds1Task, ds3Task, ds5Task, ds10Task);

                var ds1 = ds1Task.Result.ToList();
                var ds3 = ds3Task.Result.ToList();
                var ds5 = ds5Task.Result.ToList();
                var ds10 = ds10Task.Result.ToList();

                foreach (var rh in ds3)
                {
                    rh.Logo1Path = ResolveLogoUri_Trt(rh.Logo1Data, rh.Logo1Path);
                    rh.Logo2Path = ResolveLogoUri_Trt(rh.Logo2Data, rh.Logo2Path);
                }

                string reportPath = System.IO.Path.Combine(
                    Application.StartupPath, "Reports", "resistcurveHeader.rdl");

                if (!System.IO.File.Exists(reportPath))
                {
                    MessageBox.Show($"Report file not found:\n{reportPath}",
                        "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dataSources = new List<Microsoft.Reporting.WinForms.ReportDataSource>
                {
                    new("DataSet1",  ds1),
                    new("DataSet3",  ds3),
                    new("DataSet5",  ds5),
                    new("DataSet10", ds10),
                };

                var parameters = new List<Microsoft.Reporting.WinForms.ReportParameter>
                {
                    new("srno",   srNo),
                    new("mainid", mainId.ToString()),
                    new("lotid", "11"),
                    new("phase",  phase),
                    new("llkey",  llKey),
                };

                var preview = new ReportPreviewForm(reportPath, dataSources, parameters);
                preview.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnPrint2_Click", ex);
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyCoolResFromWrt(WindingResistanceTest wrt, string windSel, string phase)
        {
            string? hvPhase = phase switch { "2" => wrt.HV_1V, "3" => wrt.HV_1W, _ => wrt.HV_1U };
            string? lvPhase = phase switch { "2" => wrt.LV_1V, "3" => wrt.LV_1W, _ => wrt.LV_1U };

            if (windSel.Contains("/"))
            {
                txtCoolRes1.Text = hvPhase ?? string.Empty;
                txtCoolRes2.Text = lvPhase ?? string.Empty;
            }
            else if (windSel.Equals(_windingPrimaryValue, StringComparison.OrdinalIgnoreCase))
            {
                txtCoolRes1.Text = hvPhase ?? string.Empty;
            }
            else
            {
                txtCoolRes1.Text = lvPhase ?? string.Empty;
            }

            if (double.TryParse(txtCoolRes1.Text, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double wr))
                _windr = wr;

            // wrt.Temperature is decimal(18,4); a plain .ToString() on a whole-number value
            // like 45 still prints "45.0000" (the column's stored scale), which breaks the
            // int.TryParse(Txtres.Text, ...) calls done on this same text elsewhere (returns
            // 0 since TryParse rejects the decimal point). Only show a fractional part when
            // one actually exists.
            Txtres.Text = wrt.Temperature.HasValue
                ? (wrt.Temperature.Value == decimal.Truncate(wrt.Temperature.Value)
                    ? ((int)wrt.Temperature.Value).ToString()
                    : wrt.Temperature.Value.ToString("0.##"))
                : string.Empty;
            _windt = (double)(wrt.Temperature ?? 0);
        }

        private async void cmbWinding_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_boolFormLoad) return;
                list.Add("cmbWinding_SelectedIndexChanged");

                // VB sender.Name="CmbWinding" branch: rebuild cmbPhase from DB for this winding.
                // Only for simple windings (compound "HV/LV" keeps static 1/2/3 list).
                string selectedWinding = cmbWinding.Text.Trim();
                if (!string.IsNullOrWhiteSpace(selectedWinding) && !selectedWinding.Contains("/"))
                {
                    string sn = (GlobalState.SerialNo1 ?? "").Replace("'", "''");
                    string supp = cmbSupply.Text.Replace("'", "''");
                    string shrt = cmbShortCircuit.Text.Replace("'", "''");
                    string dry = comboBox1.Text.Replace("'", "''");
                    string wind = selectedWinding.Replace("'", "''");
                    var dtPhases = QueryDataTable(
                        $"SELECT DISTINCT phase FROM trt_cool_curve " +
                        $"WHERE trsrno='{sn}' AND supp='{supp}' AND [short]='{shrt}' " +
                        $"AND coolc LIKE '{wind}%'" +
                        $"AND phase IS NOT NULL AND phase <> ''");

                    if (dtPhases.Rows.Count > 0)
                    {
                        string currentPhase = cmbPhase.Text;
                        _boolFormLoad = false;
                        try
                        {
                            cmbPhase.Items.Clear();
                            foreach (System.Data.DataRow row in dtPhases.Rows)
                            {
                                string ph = row[0]?.ToString() ?? "";
                                if (!string.IsNullOrWhiteSpace(ph))
                                    cmbPhase.Items.Add(ph);
                            }

                            // Kept inside the _boolFormLoad suppression (previously this restored
                            // _boolFormLoad = true before these two assignments ran, so setting
                            // SelectedItem/SelectedIndex here fired cmbPhase_SelectedIndexChanged
                            // reentrantly — a second, overlapping LoadTab2DataAsync() call racing
                            // the one below on the same AppDbContext instance).
                            if (cmbPhase.Items.Contains(currentPhase))
                                cmbPhase.SelectedItem = currentPhase;
                            else if (cmbPhase.Items.Count > 0)
                                cmbPhase.SelectedIndex = 0;
                        }
                        finally
                        {
                            _boolFormLoad = true;
                        }
                    }
                }

                _tnot = cmbWinding.Text.Trim() +
                        (string.IsNullOrWhiteSpace(cmbPhase.Text) ? string.Empty : "-" + cmbPhase.Text.Trim());
                InitializeDgTrt2ColumnHeaders();
                await LoadTab2DataAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbWinding_SelectedIndexChanged", ex);
            }
        }

        private async void cmbPhase_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_boolFormLoad) return;
                list.Add("cmbPhase_SelectedIndexChanged");
                _tnot = cmbWinding.Text.Trim() +
                        (string.IsNullOrWhiteSpace(cmbPhase.Text) ? string.Empty : "-" + cmbPhase.Text.Trim());
                InitializeDgTrt2ColumnHeaders();
                await LoadTab2DataAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbPhase_SelectedIndexChanged", ex);
            }
        }

        private async Task RestoreTab2SelectionAsync()
        {
            int mainId = GlobalState.BulkMainID;
            int lotId = GlobalState.LotId;
            string serialNo = GlobalState.SerialNo1 ?? string.Empty;
            if (string.IsNullOrWhiteSpace(serialNo)) return;

            var first = await _temperatureRiseTestRepository.GetFirstSavedCoolCurveAsync(mainId, lotId, serialNo);

            _boolFormLoad = false;
            try
            {
                var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
                cmbWinding.Items.Clear();
                if (!string.IsNullOrWhiteSpace(wdg1)) cmbWinding.Items.Add(wdg1);
                if (!string.IsNullOrWhiteSpace(wdg2)) cmbWinding.Items.Add(wdg2);
                if (!string.IsNullOrWhiteSpace(wdg3)) cmbWinding.Items.Add(wdg3);
                if (!string.IsNullOrWhiteSpace(wdg1) && !string.IsNullOrWhiteSpace(wdg2))
                    cmbWinding.Items.Add(wdg1 + "/" + wdg2);
                if (!string.IsNullOrWhiteSpace(wdg1) && !string.IsNullOrWhiteSpace(wdg3))
                    cmbWinding.Items.Add(wdg1 + "/" + wdg3);

                // cmbPhase: 1 / 2 / 3 (or just 1 for single-phase)
                cmbPhase.Items.Clear();
                cmbPhase.Items.Add("1");
                cmbPhase.Items.Add("2");
                cmbPhase.Items.Add("3");

                // Prefer the winding saved against the cool-curve; if none was saved yet
                // (e.g. shutdown was done but Tab 2 was never saved), fall back to the
                // winding already recorded on the shutdown/header record so existing data
                // still restores correctly.
                string? savedWinding = first?.CoolC;
                if (string.IsNullOrWhiteSpace(savedWinding))
                    savedWinding = await GetSavedHeaderWindingAsync(mainId, lotId, serialNo);

                if (!string.IsNullOrWhiteSpace(savedWinding))
                {
                    // cmbWinding.Items above is built from the generic HV/LV vocabulary
                    // (GetWindingDescriptions()), but savedWinding/CoolC was recorded from
                    // CmbWind (Tab 1), whose items come from the transformer's actual
                    // supply/short-circuit labels (e.g. "LV1", "IV") — a different vocabulary
                    // that won't always match the generic list. A saved value means a shutdown
                    // was genuinely recorded for this test, so make it selectable even when it
                    // doesn't match one of the generic items, instead of leaving cmbWinding
                    // unselected and re-triggering "Please Shut down first" for a test that
                    // already has data.
                    var windMatch = cmbWinding.Items.Cast<object>()
                        .FirstOrDefault(i => string.Equals(
                            cmbWinding.GetItemText(i), savedWinding, StringComparison.OrdinalIgnoreCase));
                    if (windMatch == null)
                    {
                        cmbWinding.Items.Add(savedWinding);
                        windMatch = savedWinding;
                    }
                    cmbWinding.SelectedItem = windMatch;
                }

                if (!string.IsNullOrWhiteSpace(first?.Phase))
                {
                    var phMatch = cmbPhase.Items.Cast<object>()
                        .FirstOrDefault(i => string.Equals(
                            cmbPhase.GetItemText(i), first.Phase, StringComparison.OrdinalIgnoreCase));
                    if (phMatch != null)
                        cmbPhase.SelectedItem = phMatch;
                }

                if (!string.IsNullOrWhiteSpace(first?.Dry))
                    comboBox1.Text = first.Dry;
            }
            finally
            {
                _boolFormLoad = true;
            }

            _tnot = cmbWinding.Text.Trim() +
                    (string.IsNullOrWhiteSpace(cmbPhase.Text) ? string.Empty : "-" + cmbPhase.Text.Trim());
            InitializeDgTrt2ColumnHeaders();
            await LoadTab2DataAsync();
        }

        // Looks up the winding saved on the shutdown/header record for the current test key
        // (falls back to any record with a saved winding if the current key has none yet).
        private async Task<string?> GetSavedHeaderWindingAsync(int mainId, int lotId, string serialNo)
        {
            var tests = await _temperatureRiseTestRepository.GetByKeyAsync(mainId, lotId, serialNo);
            string testKey = cmbKey.Text.Trim();
            var header = tests.FirstOrDefault(x => string.Equals(x.TestKey, testKey, StringComparison.OrdinalIgnoreCase))
                         ?? tests.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.SelectedWinding));
            return header?.SelectedWinding;
        }

        private async Task LoadTab2DataAsync()
        {
            // Queue behind any in-flight AutoSaveAsync (or another LoadTab2DataAsync call) on the
            // shared AppDbContext instead of running concurrently with it. Bounded wait so a bug
            // elsewhere in this gate can never hang the UI forever — see _dbOpGate.
            if (!await _dbOpGate.WaitAsync(TimeSpan.FromSeconds(20)))
            {
                _logger.LogError("LoadTab2DataAsync: timed out waiting for a prior DB operation to finish; reload skipped", null);
                return;
            }
            try
            {
                await LoadTab2DataCoreAsync();
            }
            finally
            {
                _dbOpGate.Release();
            }
        }

        private async Task LoadTab2DataCoreAsync()
        {
            string testKey = cmbKey.Text.Trim();
            if (string.IsNullOrWhiteSpace(testKey)) return;

            string winding = cmbWinding.Text.Trim();
            string phase = cmbPhase.Text.Trim();

            // Sync _tnot with current selection (needed when called directly, not via combo handler)
            if (string.IsNullOrWhiteSpace(_tnot) || _tnot != winding + (string.IsNullOrWhiteSpace(phase) ? string.Empty : "-" + phase))
            {
                _tnot = winding + (string.IsNullOrWhiteSpace(phase) ? string.Empty : "-" + phase);
                InitializeDgTrt2ColumnHeaders();
            }

            check7.Checked = false;
            // Load design values from WindingResistanceTest (fallback / reference values)
            int lotId = cmbLot.SelectedValue is int lid ? lid : 0;
            if (lotId > 0)
            {
                var wrTest = await FetchWrtForTrtAsync(lotId);

                if (wrTest != null)
                {
                    ApplyCoolResFromWrt(wrTest, winding, phase);
                    if (!string.IsNullOrWhiteSpace(wrTest.ResistanceType))
                    {
                        CmbUnit.Text = wrTest.ResistanceType;
                        InitializeDgTrt2ColumnHeaders();
                    }
                }
            }

            txtTapNo.Text = string.Equals(_tap, "NONE", StringComparison.OrdinalIgnoreCase) ? "-" : _tap;

            // Load cool-down resistance readings from trt_cool_curve (same table used by BtnSave2)
            string supp = cmbSupply.Text.Trim();
            string shortCircuit = cmbShortCircuit.Text.Trim();
            string coolType = cmbCooling.Text.Trim();
            string dry = comboBox1.Text.Trim();

            var rows = (await _temperatureRiseTestRepository.GetCoolCurvesAsync(
                GlobalState.SerialNo1, supp, shortCircuit, winding, phase, dry, coolType)).ToList();

            dgTrt2.Rows.Clear();
            _r0 = 0;
            TxtR0.Text = string.Empty;

            if (rows.Count == 0)
            {
                BtnExtraPolate.Enabled = false;
                BtnSave2.Enabled = false;
                return;
            }

            // Restore row-0 metadata saved alongside the cool-curve data
            var first = rows[0];
            if (!string.IsNullOrEmpty(first.WindTemp))
                Txtres.Text = first.WindTemp;
            if (!string.IsNullOrEmpty(first.CoolUnit))
                CmbUnit.Text = first.CoolUnit;
            _r0 = first.R0 ?? 0;
            TxtR0.Text = _r0.ToString("0.000000");

            // Gap 5: override cold resistance with the value stored in trt_cool_curve
            // (VB: windres() + DtWinres query → Txtcoolres1.Text = windr).
            // This takes priority over the WRT design value set by ApplyCoolResFromWrt.
            if (!string.IsNullOrEmpty(first.WindRes))
            {
                txtCoolRes1.Text = first.WindRes;
                if (double.TryParse(first.WindRes, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double wr))
                    _windr = wr;
            }

            // Gap 3: derive measurement interval from saved time deltas (VB: cmbresinterval from sec delta).
            if (rows.Count >= 2 &&
                double.TryParse(rows[0].Sec, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double sec0) &&
                double.TryParse(rows[1].Sec, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double sec1))
            {
                double intervalSec = sec1 - sec0;
                if (intervalSec > 0)
                    cmbresinterval.Text = ((int)intervalSec).ToString();
            }

            // Fill the grid — column layout mirrors BtnSave2_Click
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                int idx = dgTrt2.Rows.Add();
                dgTrt2.Rows[idx].Cells[0].Value = r.Min1;
                dgTrt2.Rows[idx].Cells[1].Value = r.Sec;
                if (_resistVI)
                {
                    // V/I mode: col2=Volt, col3=Curr, col4=Res, col5=ExRes
                    dgTrt2.Rows[idx].Cells[2].Value = r.Volt?.ToString("0.000000");
                    dgTrt2.Rows[idx].Cells[3].Value = r.Curr?.ToString("0.000000");
                    dgTrt2.Rows[idx].Cells[4].Value = r.Res;
                    dgTrt2.Rows[idx].Cells[5].Value = r.ExRes;
                }
                else
                {
                    // Resistance-only mode: col2=Res, col3=ExRes
                    dgTrt2.Rows[idx].Cells[2].Value = r.Res;
                    dgTrt2.Rows[idx].Cells[3].Value = r.ExRes;
                }
            }

            bool hasRows = dgTrt2.RowCount > 0;
            BtnExtraPolate.Enabled = hasRows;
            BtnSave2.Enabled = hasRows;
            if (hasRows)
                BtnGraph2_Click(BtnGraph2, EventArgs.Empty);
        }

        private void BtnStartTimeOk_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                pnlStartTime.Visible = false;
                _acquireStartTime2 = DateTime.Now;

                // Set Timer2 interval from Txtres if parseable (seconds), else default 30 s
                if (int.TryParse(Txtres.Text, out int intervalSec) && intervalSec > 0)
                    Timer2.Interval = intervalSec * 1000;
                else
                    Timer2.Interval = 30000;

                _flagAcquire2 = true;
                BtnAcquire2.Text = "Stop";
                BtnLog2.Enabled = false;
                Timer2.Enabled = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnStartTimeOk_Click", ex);
            }
        }

        #endregion

        #region Timers

        private void Timer4_Tick(object sender, EventArgs e)
        {
            txtTime.Text = DateTime.Now.ToString("hh:mm:ss");
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                double resistance = 0, resistance1 = 0, resistance2 = 0;

                if (ResStarted)
                {
                    var reInstrument = _allInstruments.FirstOrDefault(i => i.InstrumentType == "Winding Resistance" && i.IsEnabled);
                    int instid = reInstrument?.Id ?? 0;

                    if (instid == 2) // Motwane / XWRM
                    {
                        RES.senddata("READDATA"); // internally calls objXWRM.GetLatestReading(); data1=CH1, data2=CH2
                        Thread.Sleep(100);

                        resistance = ParseXwrmReading(RES.ResistanceCH1);
                        if (!RdoSingleCh.Checked)
                        {
                            string wdg2Unit = CmbUnit.Text;
                            resistance1 = ParseXwrmReadingWithTargetUnit(RES.ResistanceCH2, _windingLvUnit);
                        }
                    }
                }

                if (!int.TryParse(cmbresinterval.Text, out int intervalSec) || intervalSec <= 0)
                    intervalSec = 30;

                bool isDual = cmbWinding.Text.Contains("/");
                bool isTriple = cmbWinding.Text.Split('/').Length > 2;

                if (dgTrt2.Rows.Count == 0)
                {
                    int idx = dgTrt2.Rows.Add();
                    dgTrt2.Rows[idx].Cells[0].Value = _acquireStartTime2.ToString("mm:ss");
                    dgTrt2.Rows[idx].Cells[1].Value = "0";
                    dgTrt2.Rows[idx].Cells[2].Value = resistance;
                    if (isDual)
                    {
                        dgTrt2.Rows[idx].Cells[3].Value = resistance1;
                        if (isTriple) dgTrt2.Rows[idx].Cells[4].Value = resistance2;
                    }
                }
                else
                {
                    string prevTime = dgTrt2.Rows[dgTrt2.Rows.Count - 1].Cells[0].Value?.ToString() ?? "00:00";
                    var nextTime = DateTime.Parse("00:" + prevTime).AddSeconds(intervalSec);
                    int idx = dgTrt2.Rows.Add();
                    dgTrt2.Rows[idx].Cells[0].Value = nextTime.ToString("mm:ss");
                    dgTrt2.Rows[idx].Cells[1].Value = ((long)(nextTime - DateTime.Today).TotalSeconds).ToString();
                    dgTrt2.Rows[idx].Cells[2].Value = resistance;
                    if (isDual)
                    {
                        dgTrt2.Rows[idx].Cells[3].Value = resistance1;
                        if (isTriple) dgTrt2.Rows[idx].Cells[4].Value = resistance2;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.Timer2_Tick", ex);
            }
        }

        // Converts an XWRM "value Ω" or "value kΩ" string to Ohms.
        private static double ParseXwrmReading(string? reading)
        {
            if (string.IsNullOrWhiteSpace(reading)) return 0;
            var parts = reading.Split(' ');
            if (parts.Length < 2) return ParseDouble(parts[0]);
            double val = ParseDouble(parts[0]);
            return parts[1] == "Ω" ? val : val * 1000;
        }

        // Same as above but respects target unit (Ohms vs mOhms) for CH2 of dual-winding.
        private static double ParseXwrmReadingWithTargetUnit(string? reading, string targetUnit)
        {
            if (string.IsNullOrWhiteSpace(reading)) return 0;
            var parts = reading.Split(' ');
            if (parts.Length < 2) return ParseDouble(parts[0]);
            double val = ParseDouble(parts[0]);
            bool meterInOhms = parts[1] == "Ω";
            bool targetIsOhms = targetUnit == "Ohms";
            if (meterInOhms)
                return targetIsOhms ? val : val * 1000;
            else // kΩ
                return targetIsOhms ? val / 1000 : val;
        }

        // Converts a Raytech/Sivananda CH string to the target unit.
        private static double ParseResistanceCH(string? raw, bool isOhms)
        {
            if (!double.TryParse(raw?.Trim(), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double v)) return 0;
            return isOhms ? v : v * 1000;
        }

        #endregion

        #region Tab 2 — Missing Events

        private void BtnResetGraph2_Click(object sender, EventArgs e)
        {
            if (!RequireCustomerSelected()) return;
            list.Add("BtnResetGraph2_Click");
            BtnGraph2_Click(sender, new EventArgs());
        }

        private void BtnLog2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnLog2_Click");

                // autotrolley=True branch is always False — skipped entirely

                var reInstrument = _allInstruments.FirstOrDefault(i => i.InstrumentType == "Winding Resistance" && i.IsEnabled);
                int instid = reInstrument?.Id ?? 0;

                if (instid == 2) // Motwane / XWRM
                {
                    ResStarted = false;
                    RES?.senddata("STOP"); // internally calls objXWRM.SetTestOFF() + DisconnectCon()
                }
                else
                {
                    RES?.senddata("STOP");
                    Thread.Sleep(1500);
                    RES?.MSComm1.Close();
                    RES = null;
                }

                Timer2.Enabled = false;
                _flagAcquire2 = false;
                BtnAcquire2.Text = "Acquire";
                BtnLog2.Enabled = false;
                // Was BtnAcquire1.Enabled = true — a copy-paste from BtnLog1_Click (the unrelated
                // Tab 1 pair). This is the Tab 2 (resistance/cool-curve) Log button, so it must
                // re-enable its own Acquire button, BtnAcquire2, not Tab 1's.
                BtnAcquire2.Enabled = true;

                BtnSave2_Click(sender, e);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnLog2_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnAcquire2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                if (_flagAcquire2)
                {
                    Timer2.Enabled = false;
                    _flagAcquire2 = false;
                    BtnAcquire2.Text = "Acquire";
                    BtnLog2.Enabled = true;
                    return;
                }

                //if (string.IsNullOrWhiteSpace(Txtres.Text))
                //    Txtres.Text = "30";

                if (!int.TryParse(cmbresinterval.Text, out int intervalSec) || intervalSec <= 0)
                {
                    MessageBox.Show("Please enter a valid interval in seconds.");
                    return;
                }

                var reInstrument = _allInstruments
                    .FirstOrDefault(i => i.InstrumentType == "Winding Resistance" && i.IsEnabled);

                if (reInstrument == null)
                {
                    MessageBox.Show("No resistance meter instrument is configured or enabled.");
                    return;
                }

                switch (reInstrument.Id)
                {

                    case 2: // Tettex 2293
                        if (cmbWinding.Text.Split('/').Length > 2)
                        {
                            MessageBox.Show("Tettex 2293 does not support simultaneous 3-winding measurement.\nSelect a single or two-winding combination.");
                            return;
                        }

                        string strcon = UtilityClass.GetConfig("ConnectionString");
                        var con2 = new Microsoft.Data.SqlClient.SqlConnection(strcon);

                        if (RES == null) RES = new ResistanceMeter(con2);

                        if (CmbResCh1.Items.Count == 0)
                            CmbResCh1.Items.AddRange(new object[] { "2 Ohm", "20 Ohm", "200 Ohm", "2K Ohm", "2m Ohm", "20m Ohm", "200m Ohm" });
                        if (CmbResCH2.Items.Count == 0)
                            CmbResCH2.Items.AddRange(new object[] { "2 Ohm", "20 Ohm", "200 Ohm", "2K Ohm", "2m Ohm", "20m Ohm", "200m Ohm" });

                        var connOptions = new object[] { "Ph - Ph", "Ph - N" };
                        if (cmbHVConnection.Items.Count == 0)
                            cmbHVConnection.Items.AddRange(connOptions);
                        if (cmbLVConnection.Items.Count == 0)
                            cmbLVConnection.Items.AddRange(connOptions);
                        if (cmbHVConnection.SelectedIndex < 0 && cmbHVConnection.Items.Count > 0)
                            cmbHVConnection.SelectedIndex = 0;
                        if (cmbLVConnection.SelectedIndex < 0 && cmbLVConnection.Items.Count > 0)
                            cmbLVConnection.SelectedIndex = 0;

                        bool isDualWinding = cmbWinding.Text.Contains("/");
                        RdoTwoCh.Checked = isDualWinding;
                        RdoSingleCh.Checked = !isDualWinding;
                        pnlHVLVConnection.Visible = isDualWinding;
                        PnlMotwane.Visible = true;


                        Timer2.Interval = intervalSec * 1000;
                        Timer2_Tick(sender, new EventArgs());
                        Timer2.Enabled = true;
                        _flagAcquire2 = true;
                        BtnAcquire2.Text = "Stop";
                        BtnLog2.Enabled = true;
                        LblPnlAutoWind.Text = "Start Winding Resistance after " + cmbWinding.Text;
                        PnlAutoWind.Visible = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnAcquire2_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnStartTimeCancel_Click(object sender, EventArgs e)
        {
            pnlStartTime.Visible = false;
        }

        private void BtnBrowse2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("btnBrowseData_Click");
                if (cmbWinding.Text == "")
                {
                    MessageBox.Show("Please select winding first.");
                    return;
                }
                pnlStartTime.Visible = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnBrowse2_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnChange_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnChange_Click");

                if (!_flagExtrapolate)
                {
                    MessageBox.Show("First Extrapolate the values.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(TxtR0.Text) || TxtR0.Text == "0")
                {
                    MessageBox.Show("Value of R0 should not be blank or Zero.");
                    TxtR0.Text = string.Empty;
                    TxtR0.Focus();
                    return;
                }

                double r0 = ParseDouble(TxtR0.Text);
                double varFactor = (_resistVI
                    ? ParseDouble(dgTrt2.Rows[0].Cells[5].Value?.ToString())
                    : ParseDouble(dgTrt2.Rows[0].Cells[3].Value?.ToString())) / r0;

                int exRow = 0;
                for (int i = 0; i < dgTrt2.Rows.Count; i++)
                {
                    if (dgTrt2.Rows[i].IsNewRow) break;
                    if (ParseDouble(dgTrt2.Rows[i].Cells[2].Value?.ToString()) > 0)
                    {
                        exRow = i;
                        break;
                    }
                }

                for (int i = 0; i < dgTrt2.Rows.Count; i++)
                {
                    if (dgTrt2.Rows[i].IsNewRow) break;
                    double cell3 = ParseDouble(dgTrt2.Rows[i].Cells[3].Value?.ToString());
                    dgTrt2.Rows[i].Cells[3].Value = (cell3 / varFactor).ToString("0.000000");
                    if (i >= exRow)
                    {
                        double cell2 = ParseDouble(dgTrt2.Rows[i].Cells[2].Value?.ToString());
                        dgTrt2.Rows[i].Cells[2].Value = (cell2 / varFactor).ToString("0.00000");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnChange_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void DgTrt2_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            list.Add("DgTrt2_RowsAdded");
            BtnSave2.Enabled = true;
        }

        // VB line 718: if DgTrt2 current cell is ReadOnly, skip it with TAB
        private void DgTrt2_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            list.Add("DgTrt2_CellEnter");
            if (dgTrt2.CurrentCell?.ReadOnly == true)
                BeginInvoke(new Action(() => SendKeys.Send("{TAB}")));
        }

        // VB line 752: no-op log entry for Dgtrt3.CellEnter
        private void DgTrt3_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            list.Add("Dgtrt3_CellEnter");
        }

        // VB line 756: on Shift key release, capture current column as the end of a column-range selection
        private void DgTrt_KeyUp(object sender, KeyEventArgs e)
        {
            list.Add("DgvData_KeyUp");
            if (e.KeyValue == 16 && dgTrt.CurrentCell != null)
                _mouseUpCol = dgTrt.CurrentCell.ColumnIndex;
        }

        private void chkauto_CheckedChanged(object sender, EventArgs e)
        {
            if (!_formLoaded) return;
            bool isAuto = chkauto.Checked;
            BtnAcquire1.Visible = isAuto;
            BtnSelectChannel.Visible = isAuto;
            BtnLog1.Visible = isAuto;
            if (!isAuto)
                GrpChannelSelect.Visible = false;
        }

        private void check7_CheckedChanged(object sender, EventArgs e)
        {
            // check7 controls visibility of the manual resistance input box (Txtres)
            Txtres.Visible = check7.Checked;
        }

        private void Opt1_CheckedChanged(object sender, EventArgs e)
        {
            if (!_formLoaded || !Opt1.Checked) return;
            if (cmbPhase.Items.Count > 0) cmbPhase.SelectedIndex = 0;
        }

        private void Opt2_CheckedChanged(object sender, EventArgs e)
        {
            if (!_formLoaded || !Opt2.Checked) return;
            if (cmbPhase.Items.Count > 1) cmbPhase.SelectedIndex = 1;
        }

        private void Opt3_CheckedChanged(object sender, EventArgs e)
        {
            if (!_formLoaded || !Opt3.Checked) return;
            if (cmbPhase.Items.Count > 2) cmbPhase.SelectedIndex = 2;
        }

        private void BtnOkAutoWind_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnOkAutoWind_Click");

                var reInstrument = _allInstruments
                    .FirstOrDefault(i => i.InstrumentType == "Winding Resistance" && i.IsEnabled);

                if (reInstrument != null)
                {
                    int instid = reInstrument.Id;
                    switch (instid)
                    {
                        case 2:
                            if (RES == null)
                                RES = new ResistanceMeter(Con);
                            string rangeArg = "";
                            if (RdoSingleCh.Checked)
                            {
                                rangeArg = $"{CmbCurrent.Text}-{CmbResCh1.Text}";
                            }
                            if (RdoTwoCh.Checked)
                            {
                                rangeArg = $"{CmbCurrent.Text}-{CmbResCh1.Text}-{CmbResCH2.Text}";
                            }
                            RES.senddata("SET_RANGE", rangeArg);
                            ResStarted = true;
                            break;
                    }
                }

                PnlAutoWind.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                _logger.LogError("TemperatureRiseTestForm.BtnOkAutoWind_Click", ex);
            }
        }

        private void BtnCancelAutoWind_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnCancelAutoWind_Click");

                var reInstrument = _allInstruments
                    .FirstOrDefault(i => i.InstrumentType == "Winding Resistance" && i.IsEnabled);

                if (reInstrument != null && reInstrument.Id != 34)
                {
                    if (_ctPanel?.ParamPlc == true)
                    {
                        string plcIp = UtilityClass.GetConfig("plcip");
                        if (!string.IsNullOrWhiteSpace(plcIp))
                        {
                            plc = new PLCEthernetReadWrite(plcIp);
                            plc.writeword("40003", 128);
                        }
                    }

                    PnlAutoWind.Visible = false;
                }

                Timer2.Stop();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                _logger.LogError("TemperatureRiseTestForm.BtnCancelAutoWind_Click", ex);
            }
        }

        #endregion

        #region Tab 3 — Temperature Determination (trt-s3, corrected per trt-s5)

        private void EnsureDgTrt3Columns()
        {
            if (_dgTrt3Initialized) return;

            dgTrt3.Columns.Clear();
            dgTrt3.Columns.Add("colWinding", "Winding");
            dgTrt3.Columns.Add("colRcold", "R_cold (Ω)");
            dgTrt3.Columns.Add("colTcold", "θ_cold (°C)");
            dgTrt3.Columns.Add("colR0", "R₀ (Ω)");
            dgTrt3.Columns.Add("colThetaHot", "θ_hot (°C)");
            dgTrt3.Columns.Add("colTRise", "Rise (°C)");
            dgTrt3.Columns.Add("colLimit", "Limit (°C)");
            dgTrt3.Columns.Add("colResult", "Result");

            foreach (DataGridViewColumn col in dgTrt3.Columns)
                col.ReadOnly = true;

            _dgTrt3Initialized = true;
        }

        private void CmbHSfact_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                list.Add("CmbHSfact_SelectedIndexChanged");
                if (!_boolFormLoad) return;
                if (!double.TryParse(CmbHSfact.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double hsFactor))
                    return;
                if (dgTrt3.Rows.Count == 0) return;

                int coolerCount = int.TryParse(txtCooler.Text, out int cc) ? cc : 1;
                double avgAmbient = GetAverageAmbientTemperature();

                // VB: cooler > 1 updated row 30 (separate section); cooler == 1 updated row 22.
                // C# dgTrt3 has one row per winding — same formula applies to all windings.
                // HotSpotRise = HotSpotFactor * MeanWindingRise + AverageAmbient
                for (int i = 0; i < dgTrt3.Rows.Count; i++)
                {
                    if (dgTrt3.Rows[i].IsNewRow) continue;
                    if (!double.TryParse(dgTrt3.Rows[i].Cells[5].Value?.ToString(),
                            NumberStyles.Any, CultureInfo.InvariantCulture, out double rise)) continue;

                    double hotSpot = (hsFactor * rise) + avgAmbient;
                    dgTrt3.Rows[i].Cells[4].Value = hotSpot.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.CmbHSfact_SelectedIndexChanged", ex);
            }
        }

        private async void CalculateTemperatureDetermination()
        {
            try
            {
                EnsureDgTrt3Columns();
                dgTrt3.Rows.Clear();

                string testKey = cmbKey.Text.Trim();
                var tests = await _temperatureRiseTestRepository.GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1);
                var header = tests.FirstOrDefault(t =>
                    string.Equals(t.TestKey, testKey, StringComparison.OrdinalIgnoreCase));

                if (header == null) return;

                // First try to load already-saved determinations
                var existing = await _temperatureRiseTestRepository.GetTemperatureDeterminationAsync(header.Id);
                if (existing?.Readings?.Any() == true)
                {
                    LoadTemperatureDeterminationRows(existing);
                    return;
                }

                // Calculate from trt_cool_curve (R₀, WindRes, WindTemp) via EF — same table as BtnSave2_Click
                double K = GetMetalConstant();
                double avgAmbient = GetAverageAmbientTemperature();
                double limit = ParseDouble(Txttemp2.Text);

                string supp = cmbSupply.Text.Trim();
                string shortCkt = cmbShortCircuit.Text.Trim();
                string coolType = cmbCooling.Text.Trim();
                string dry = cmbKey.Text.Trim();
                string serialNo = GlobalState.SerialNo1 ?? "";

                // Build winding × phase combos only for phases that have data in trt_cool_curve.
                // Prevents filling empty-phase columns with another phase's data.
                var availPhases = (await _temperatureRiseTestRepository.GetDistinctPhasesAsync(
                    GlobalState.BulkMainID, GlobalState.LotId,
                    serialNo, dry)).ToList();
                if (!availPhases.Any())
                    availPhases.Add(cmbPhase.Text.Trim());

                var combos = new List<(string winding, string phase)>();
                foreach (var wItem in cmbWinding.Items)
                {
                    string wText = cmbWinding.GetItemText(wItem);
                    if (wText.Contains('/')) continue;      // skip "HV/LV" compound entries
                    foreach (string ph in availPhases)
                        combos.Add((wText, ph));
                }

                foreach (var (winding, phase) in combos)
                {
                    if (string.IsNullOrWhiteSpace(winding)) continue;

                    // Query trt_cool_curve for this winding+phase via EF repository
                    var curves = (await _temperatureRiseTestRepository.GetCoolCurvesAsync(
                        serialNo, supp, shortCkt, winding, phase, dry, coolType)).ToList();

                    if (curves.Count == 0) continue;

                    var first = curves[0];   // already ordered by RIndex in repository

                    // R₀ — extrapolated hot resistance at t=0
                    if (first.R0 == null || first.R0 == 0) continue;
                    double r0 = (double)first.R0;

                    // Cold resistance & reference temperature stored at test start
                    if (string.IsNullOrEmpty(first.WindRes)) continue;
                    double rCold = ParseDouble(first.WindRes);
                    if (rCold == 0) continue;
                    double thetaCold = ParseDouble(string.IsNullOrEmpty(first.WindTemp) ? "25" : first.WindTemp);

                    // Unit: if milli-ohm convert both r0 and rCold to ohm so the ratio is correct
                    bool isMilli = !string.IsNullOrEmpty(first.CoolUnit) &&
                                   first.CoolUnit.Contains("milli", StringComparison.OrdinalIgnoreCase);
                    if (isMilli) { r0 /= 1000.0; rCold /= 1000.0; }

                    // Standard IEC winding temperature formula
                    double thetaHot = (r0 / rCold) * (thetaCold + K) - K;
                    double thetaRise = thetaHot - avgAmbient;
                    bool pass = thetaRise <= limit;

                    string label = phase.Length > 0 ? $"{winding}-{phase}" : winding;

                    int rowIdx = dgTrt3.Rows.Add();
                    dgTrt3.Rows[rowIdx].Cells[0].Value = label;
                    dgTrt3.Rows[rowIdx].Cells[1].Value = rCold.ToString("0.000000");
                    dgTrt3.Rows[rowIdx].Cells[2].Value = thetaCold.ToString("0.0");
                    dgTrt3.Rows[rowIdx].Cells[3].Value = r0.ToString("0.000000");
                    dgTrt3.Rows[rowIdx].Cells[4].Value = thetaHot.ToString("0.00");
                    dgTrt3.Rows[rowIdx].Cells[5].Value = thetaRise.ToString("0.00");
                    dgTrt3.Rows[rowIdx].Cells[6].Value = limit.ToString("0.0");
                    dgTrt3.Rows[rowIdx].Cells[7].Value = pass ? "PASS" : "FAIL";

                    if (!pass)
                        dgTrt3.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.Red;
                }

                DisplayTopOilRiseSummary(header, avgAmbient);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.CalculateTemperatureDetermination", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadTemperatureDeterminationRows(TemperatureDetermination det)
        {
            dgTrt3.Rows.Clear();
            foreach (var r in det.Readings)
            {
                int idx = dgTrt3.Rows.Add();
                dgTrt3.Rows[idx].Cells[0].Value = r.Winding;
                dgTrt3.Rows[idx].Cells[1].Value = r.ColdResistance.ToString("0.000000");
                dgTrt3.Rows[idx].Cells[2].Value = r.ColdTemperature.ToString("0.0");
                dgTrt3.Rows[idx].Cells[3].Value = r.HotResistance.ToString("0.000000");       // R₀
                dgTrt3.Rows[idx].Cells[4].Value = r.MeanTemperatureRise.ToString("0.00");     // θ_hot
                dgTrt3.Rows[idx].Cells[5].Value = r.CorrectedTemperatureRise.ToString("0.00"); // θ_rise
                dgTrt3.Rows[idx].Cells[6].Value = r.LimitValue?.ToString("0.0") ?? string.Empty;
                dgTrt3.Rows[idx].Cells[7].Value = r.Result;

                if (r.Result == "FAIL")
                    dgTrt3.Rows[idx].DefaultCellStyle.ForeColor = Color.Red;
            }
        }

        private double GetMetalConstant()
        {
            int material = _transformerTest?.WindingMaterial ?? 0;
            return material == 1 ? 225.0 : 234.5; // 0=copper 234.5, 1=aluminium 225
        }

        private double GetAverageAmbientTemperature()
        {
            if (double.TryParse(TxtYrlyAvgTemp.Text, out double ambient) && ambient > 0)
                return ambient;

            if (dgTrt.Rows.Count > 1)
            {
                double first = ParseDouble(dgTrt.Rows[0].Cells[(int)ColumnIndex.tAvg_8].Value?.ToString());
                double last = ParseDouble(dgTrt.Rows[dgTrt.Rows.Count - 2].Cells[(int)ColumnIndex.tAvg_8].Value?.ToString());
                if (first > 0 && last > 0)
                    return (first + last) / 2.0;
            }
            return 25.0;
        }

        private void DisplayTopOilRiseSummary(TemperatureRiseTest header, double avgAmbient)
        {
            try
            {
                DataGridViewRow? lastCRow = null;
                for (int i = dgTrt.Rows.Count - 1; i >= 0; i--)
                {
                    string ptype = dgTrt.Rows[i].Cells[(int)ColumnIndex.x_28].Value?.ToString() ?? string.Empty;
                    if (ptype == "C") { lastCRow = dgTrt.Rows[i]; break; }
                }
                if (lastCRow == null) return;

                double topOil = ParseDouble(lastCRow.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString());
                double topOilRise = topOil - avgAmbient;
                double topLimit = ParseDouble(Txttemp1.Text);
                bool topPass = topOilRise <= topLimit;

                // TODO: bind to summary labels on Tab 3 if added in Designer
                _ = topPass; // suppress unused warning until labels are added
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.DisplayTopOilRiseSummary", ex);
            }
        }

        private async void BtnSave3_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                string testKey = cmbKey.Text.Trim();
                var tests = await _temperatureRiseTestRepository.GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1);
                var header = tests.FirstOrDefault(t =>
                    string.Equals(t.TestKey, testKey, StringComparison.OrdinalIgnoreCase));

                if (header == null)
                {
                    MessageBox.Show("Save Tab 1 data first.", "No Test Key",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double avgAmbient = GetAverageAmbientTemperature();

                var det = await _temperatureRiseTestRepository.GetTemperatureDeterminationAsync(header.Id);
                if (det == null)
                {
                    det = new TemperatureDetermination
                    {
                        TemperatureRiseTestId = header.Id,
                        Temperature1Header = (decimal)ParseDouble(Txttemp1.Text),
                        Temperature2Header = (decimal)ParseDouble(Txttemp2.Text),
                    };
                    await _temperatureRiseTestRepository.AddTemperatureDeterminationAsync(det);
                }
                else
                {
                    det.Temperature1Header = (decimal)ParseDouble(Txttemp1.Text);
                    det.Temperature2Header = (decimal)ParseDouble(Txttemp2.Text);
                    det.ModifiedDate = DateTime.Now;
                    await _temperatureRiseTestRepository.UpdateTemperatureDeterminationAsync(det);
                }

                await _temperatureRiseTestRepository.DeleteTemperatureDeterminationReadingsAsync(det.Id);

                foreach (DataGridViewRow row in dgTrt3.Rows)
                {
                    if (row.IsNewRow) continue;

                    double thetaHot = ParseDouble(row.Cells[4].Value?.ToString());
                    double thetaRise = ParseDouble(row.Cells[5].Value?.ToString());

                    var reading = new TemperatureDeterminationReading
                    {
                        TemperatureDeterminationId = det.Id,
                        Winding = row.Cells[0].Value?.ToString() ?? string.Empty,
                        ColdResistance = (decimal)ParseDouble(row.Cells[1].Value?.ToString()),
                        ColdTemperature = (decimal)ParseDouble(row.Cells[2].Value?.ToString()),
                        HotResistance = (decimal)ParseDouble(row.Cells[3].Value?.ToString()),
                        AmbientTemperature = (decimal)avgAmbient,
                        MeanTemperatureRise = (decimal)thetaHot,
                        CorrectedTemperatureRise = (decimal)thetaRise,
                        LimitValue = (decimal)ParseDouble(row.Cells[6].Value?.ToString()),
                        Result = row.Cells[7].Value?.ToString() ?? string.Empty,
                    };
                    await _temperatureRiseTestRepository.AddTemperatureDeterminationReadingAsync(reading);
                }

                MessageBox.Show("Temperature determination saved.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnSave3_Click", ex);
                MessageBox.Show($"Save failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnBack3_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnBack3_Click");
                SSTab1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnBack3_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnPrint3_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnPrint3_Click");

                // -- Update TemperatureDetermination page-number settings --
                string testKey = cmbKey.Text.Trim();
                var tests = await _temperatureRiseTestRepository.GetByKeyAsync(GlobalState.BulkMainID, GlobalState.LotId, GlobalState.SerialNo1);
                var header = tests.FirstOrDefault(t =>
                    string.Equals(t.TestKey, testKey, StringComparison.OrdinalIgnoreCase));

                if (header != null)
                {
                    var det = await _temperatureRiseTestRepository.GetTemperatureDeterminationAsync(header.Id);
                    if (det != null)
                    {
                        det.EditPageNumbers = chkEditPage3.Checked;
                        det.StartPageNumber = (int)Math.Max(0, ParseDouble(txtStartPageNo3.Text));
                        det.TotalPageNumbers = ParseDouble(txtTotalPageNo3.Text) <= 0
                            ? "0" : txtTotalPageNo3.Text.Trim();
                        await _temperatureRiseTestRepository.UpdateTemperatureDeterminationAsync(det);
                    }
                }

                // Build 3-column report template in dgTrt3 before reading it for the temp tables
                //tgrid3();

                // -- Populate legacy temp_trt_header / temp_trt_det for RDLC report --
                string serialNo = GlobalState.SerialNo1;
                string llKey = cmbKey.Text.Trim();

                using var con = new Microsoft.Data.SqlClient.SqlConnection(
                    UtilityClass.GetConfig("ConnectionString"));
                con.Open();

                void Exec(string sql)
                {
                    using var cmd = con.CreateCommand();
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }

                string S(object? v) => (v?.ToString() ?? "").Replace("'", "''");

                // Delete stale detail rows. The header row is NOT deleted: Save
                // (UpsertReportTempTablesAsync) owns h1..h20 (Tab-1 captions t1, t2, ...) for
                // the main TRT report, and deleting/re-inserting here used to wipe them.
                Exec($"DELETE FROM temp_trt_det    WHERE MainId={GlobalState.BulkMainID} AND LotId={GlobalState.LotId} AND trsrno='{S(serialNo)}' AND workno='{S(llKey)}'");

                if (dgTrt3.Rows.Count > 0)
                    Exec(BuildTrt3WindingHeaderSql(serialNo, llKey));

                for (int j = 0; j < dgTrt3.Rows.Count; j++)
                {
                    var row = dgTrt3.Rows[j];
                    if (!row.Visible) continue;
                    if (string.IsNullOrEmpty(row.Cells[0].Value?.ToString())) continue;

                    string f4 = dgTrt3.Columns.Count >= 4 ? $"'{S(row.Cells[3].Value)}'" : "''";
                    string f5 = dgTrt3.Columns.Count >= 5 ? $"'{S(row.Cells[4].Value)}'" : "''";
                    string f6 = dgTrt3.Columns.Count >= 6 ? $"'{S(row.Cells[5].Value)}'" : "''";
                    string f7 = dgTrt3.Columns.Count >= 7 ? $"'{S(row.Cells[6].Value)}'" : "''";
                    string f8 = dgTrt3.Columns.Count >= 8 ? $"'{S(row.Cells[7].Value)}'" : "''";
                    string f9 = dgTrt3.Columns.Count >= 9 ? $"'{S(row.Cells[8].Value)}'" : "''";

                    Exec($"INSERT INTO temp_trt_det(trsrno,workno,F1,F2,F3,F4,F5,F6,F7,F8,F9,cname4,LotId,MainId) VALUES(" +
                         $"'{S(serialNo)}','{S(llKey)}'," +
                         $"'{S(row.Cells[0].Value)}','{S(row.Cells[1].Value)}','{S(row.Cells[2].Value)}'," +
                         $"{f4},{f5},{f6},{f7},{f8},{f9},'{j}','{GlobalState.LotId}','{GlobalState.BulkMainID}')");
                }

                if (dgTrt3.Rows.Count == 0)
                    return;

                // -- Fetch report datasets in parallel --
                int mainId = GlobalState.BulkMainID;
                int lotId = GlobalState.LotId;

                var ds1Task = _reportDataService.GetTrtDetHeaderDs1Async(mainId, lotId, serialNo, llKey);
                var ds3Task = _reportDataService.GetTATReportDataSet3Async();
                var cpTask = _reportDataService.GetTrtDetHeaderControlPanelAsync();
                var ds10Task = _reportDataService.GetResistCurveDs10Async(mainId);

                await Task.WhenAll(ds1Task, ds3Task, cpTask, ds10Task);

                var ds1 = ds1Task.Result.ToList();
                var ds3 = ds3Task.Result.ToList();
                var cp = cpTask.Result != null
                           ? new[] { cpTask.Result }.ToList()
                           : new List<TrtDetHeaderControlPanelDto>();
                var ds10 = ds10Task.Result.ToList();

                foreach (var rh in ds3)
                {
                    rh.Logo1Path = ResolveLogoUri_Trt(rh.Logo1Data, rh.Logo1Path);
                    rh.Logo2Path = ResolveLogoUri_Trt(rh.Logo2Data, rh.Logo2Path);
                }

                string reportPath = System.IO.Path.Combine(
                    Application.StartupPath, "Reports", "trt_detHeader.rdl");

                if (!System.IO.File.Exists(reportPath))
                {
                    MessageBox.Show($"Report file not found:\n{reportPath}",
                        "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dataSources = new List<Microsoft.Reporting.WinForms.ReportDataSource>
                {
                    new("DataSet1",          ds1),
                    new("DataSet3",          ds3),
                    new("DataSetControlPanel", cp),
                    new("DataSet10",         ds10),
                };

                var parameters = new List<Microsoft.Reporting.WinForms.ReportParameter>
                {
                    new("srno",   serialNo),
                    new("mainid", mainId.ToString()),
                    new("lotid",  lotId.ToString()),
                    new("key",    llKey),
                };

                var preview = new ReportPreviewForm(reportPath, dataSources, parameters);
                preview.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnPrint3_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        // Reconfigures dgTrt3 to 3-column report-template mode for printing.
        // Col 0 (hidden) = row-type code (o/w/z), Col 1 = description, Col 2 = unit.
        // Called by BtnPrint3_Click before populating the legacy temp tables.
        private void tgrid3()
        {
            try
            {
                // Switch to 3-column mode; reset flag so EnsureDgTrt3Columns can rebuild
                // to 8-column data-entry layout if user navigates back to Tab 3.
                _dgTrt3Initialized = false;
                dgTrt3.Columns.Clear();
                dgTrt3.ColumnCount = 3;
                dgTrt3.Columns[0].Visible = false;
                dgTrt3.Rows.Clear();
                dgTrt3.Rows.Add(); // row 0

                int R() => dgTrt3.Rows.Count - 1;
                void AddRow() => dgTrt3.Rows.Add();
                void SetC(int row, int col, object? val)
                {
                    if (row >= 0 && row < dgTrt3.Rows.Count && col < dgTrt3.ColumnCount)
                        dgTrt3.Rows[row].Cells[col].Value = val;
                }

                // Query windtemp from legacy trt_cool_curve for the "Reference Cold Resistance" label
                string? windtemp = null;
                try
                {
                    using var con2 = new Microsoft.Data.SqlClient.SqlConnection(
                        UtilityClass.GetConfig("ConnectionString"));
                    con2.Open();
                    using var cmd2 = con2.CreateCommand();
                    string sn = (GlobalState.SerialNo1 ?? "").Replace("'", "''");
                    string supp = cmbSupply.Text.Replace("'", "''");
                    string shrt = cmbShortCircuit.Text.Replace("'", "''");
                    string ph = cmbPhase.Text.Replace("'", "''");
                    string dry = comboBox1.Text.Replace("'", "''");
                    cmd2.CommandText =
                        $"SELECT TOP 1 windtemp FROM trt_cool_curve " +
                        $"WHERE trsrno='{sn}' AND supp='{supp}' AND [short]='{shrt}' " +
                        $"AND coolc LIKE '{supp}%' AND phase='{ph}' AND dry='{dry}'";
                    windtemp = cmd2.ExecuteScalar()?.ToString();
                }
                catch { /* fallback to Txtres.Text */ }

                string RefColdLabel()
                {
                    if (_ctPanel?.ChkResUnitSetting == true)
                        return $"Reference Cold Resistance at : {ParseDouble(Txtres.Text):00.00} °C";
                    return !string.IsNullOrEmpty(windtemp)
                        ? $"Reference Cold Resistance at : {windtemp} °C"
                        : $"Reference Cold Resistance at : {ParseDouble(Txtres.Text):00.00} °C";
                }

                bool chkResUnit = _ctPanel?.ChkResUnitSetting == true;
                string cmbUnitVal = CmbUnit.SelectedItem?.ToString() ?? "";
                int coolerCount = int.TryParse(txtCooler.Text, out int cc) ? cc : 1;
                string coolingUp = cmbCooling.Text.Trim().ToUpper();

                if (Drytype)
                {
                    // ── Drytype: LL (load test) ──────────────────────────────────────────
                    if (comboBox1.Text == "LL")
                    {
                        SetC(0, 1, "WINDING TEMPERATURE RISE BY LOAD TEST");
                        dgTrt3.Rows[0].DefaultCellStyle.Font = new Font("Verdana", 8, FontStyle.Bold);
                        dgTrt3.Rows[0].DefaultCellStyle.BackColor = Color.LightGray;
                        AddRow();
                        SetC(1, 0, "o"); SetC(1, 1, "Reference Power"); SetC(1, 2, RatingUnit);
                        AddRow();
                        SetC(2, 0, "o"); SetC(2, 1, "Ambient Temp"); SetC(2, 2, "°C");
                        AddRow();
                        SetC(3, 0, "w"); SetC(3, 1, RefColdLabel()); SetC(3, 2, "Ohms");
                        AddRow();
                        SetC(4, 0, "w"); SetC(4, 1, "Winding Resis. at Shut down (Curve1)"); SetC(4, 2, "Ohms");
                        AddRow();
                        SetC(5, 0, "w"); SetC(5, 1, "Winding Temp.Rise at Load"); SetC(5, 2, "°C");
                        AddRow();
                        SetC(6, 1, "RESULTS"); SetC(6, 0, "z");
                        AddRow();
                        SetC(7, 0, "z"); SetC(7, 1, "Guranteed Winding Temp.Rise"); SetC(7, 2, "°C");
                        AddRow();
                        SetC(8, 0, "z"); SetC(8, 1, "Total Winding Temp.Rise"); SetC(8, 2, "°C");
                    }
                    // ── Drytype: NL (no-load test) ───────────────────────────────────────
                    else if (comboBox1.Text == "NL")
                    {
                        SetC(0, 0, "WINDING TEMPERATURE RISE BY NO-LOAD TEST");
                        dgTrt3.Rows[0].DefaultCellStyle.Font = new Font("Verdana", 8, FontStyle.Bold);
                        dgTrt3.Rows[0].DefaultCellStyle.BackColor = Color.LightGray;
                        AddRow();
                        SetC(1, 0, "o"); SetC(1, 1, "Reference Power"); SetC(1, 2, RatingUnit);
                        AddRow();
                        SetC(2, 0, "o"); SetC(2, 1, "Ambient Temp"); SetC(2, 2, "°C");
                        AddRow();
                        SetC(3, 0, "w"); SetC(3, 1, RefColdLabel()); SetC(3, 2, "Ohms");
                        AddRow();
                        SetC(4, 0, "w"); SetC(4, 1, "Winding Resis. at Shut down (Curve2)"); SetC(4, 2, "Ohms");
                        AddRow();
                        SetC(5, 0, "w"); SetC(5, 1, "Winding Temp. Rise at No-Load"); SetC(5, 2, "°C");
                    }
                }
                else
                {
                    // ChkNoCooler is always hidden/false — skip NoCooler branch entirely.

                    // ── Standard oil transformer ──────────────────────────────────────────
                    // Top Oil section
                    SetC(0, 1, "DETERMINATION OF TOP OIL TEMPERATURE RISE");
                    dgTrt3.Rows[0].DefaultCellStyle.Font = new Font("Verdana", 8, FontStyle.Bold);
                    dgTrt3.Rows[0].DefaultCellStyle.BackColor = Color.LightGray;
                    AddRow(); SetC(1, 0, "o"); SetC(1, 1, "Reference Power");
                    AddRow(); SetC(2, 0, "o"); SetC(2, 1, "Total Losses Supplied");
                    AddRow(); SetC(3, 0, "o"); SetC(3, 1, "Input Rated Losses to be fed");
                    AddRow(); SetC(4, 0, "o"); SetC(4, 1, "Top Oil Temp. Rise at Supplied Losses");
                    AddRow(); SetC(5, 0, "o"); SetC(5, 1, "Corrected Top Oil Temp. Rise to the Input Rated Loss");
                    AddRow(); // row 6 starts empty — filled by cooler branch or left for Average Oil Rise

                    if (coolingUp != "OFWF" && coolerCount == 1)
                    {
                        SetC(R(), 0, "o"); SetC(R(), 1, "Cooler Inlet Temp. [1st group]");
                        AddRow(); SetC(R(), 0, "o"); SetC(R(), 1, "Cooler Outlet Temp.[1st group]");
                        AddRow();
                    }
                    if (coolingUp == "OFWF" && coolerCount == 1)
                    {
                        SetC(R(), 0, "o"); SetC(R(), 1, "Oil Outlet Temp. ");
                        AddRow(); SetC(R(), 0, "o"); SetC(R(), 1, "Oil Inlet Temp.");
                        AddRow();
                    }
                    if (coolerCount == 2)
                    {
                        SetC(R(), 0, "o"); SetC(R(), 1, "Cooler Inlet Temp. [1st group]");
                        AddRow(); SetC(R(), 0, "o"); SetC(R(), 1, "Cooler Inlet Temp. [2nd group]");
                        AddRow(); SetC(R(), 0, "o"); SetC(R(), 1, "Average [Cooler Inlet Temp.]");
                        AddRow(); SetC(R(), 0, "o"); SetC(R(), 1, "Cooler Outlet Temp.[1st group]");
                        AddRow(); SetC(R(), 0, "o"); SetC(R(), 1, "Cooler Outlet Temp.[2nd group]");
                        AddRow(); SetC(R(), 0, "o"); SetC(R(), 1, "Average [Cooler Outlet Temp.]");
                        AddRow();
                    }
                    SetC(R(), 0, "o"); SetC(R(), 1, "Average Oil Rise at Steady State");

                    // Winding section
                    AddRow();
                    SetC(R(), 1, "DETERMINATION OF WINDING TEMPERATURE RISE");
                    dgTrt3.Rows[R()].DefaultCellStyle.BackColor = Color.LightGray;
                    dgTrt3.Rows[R()].DefaultCellStyle.Font = new Font("Verdana", 8, FontStyle.Bold);
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Reference Power");
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Top Oil Temp. Rise @ Rated Current");
                    AddRow();

                    if (coolingUp != "OFWF" && coolerCount == 1)
                    {
                        SetC(R(), 0, "w"); SetC(R(), 1, "Cooler Inlet Temp.[1st group]");
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Cooler Outlet Temp.[1st group]");
                        AddRow();
                    }
                    if (coolingUp == "OFWF" && coolerCount == 1)
                    {
                        SetC(R(), 0, "w"); SetC(R(), 1, "Oil Outlet Temp.");
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Oil Inlet Temp.");
                        AddRow();
                    }
                    if (coolerCount == 2)
                    {
                        SetC(R(), 0, "w"); SetC(R(), 1, "Cooler Inlet Temp.[1nd group]"); // VB typo preserved
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Cooler Inlet Temp.[2nd group]");
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Average [Cooler Inlet Temp.]");
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Cooler Outlet Temp.[1st group]");
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Cooler Outlet Temp.[2nd group]");
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Average [Cooler Outlet Temp.]");
                        AddRow();
                    }
                    SetC(R(), 0, "w"); SetC(R(), 1, "Avg. Oil Rise at Shut down");
                    AddRow();

                    if (coolingUp == "OFWF")
                    {
                        SetC(R(), 0, "w"); SetC(R(), 1, "Water Inlet At Shut down");
                        AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Water Outlet At Shut down");
                        AddRow();
                    }

                    SetC(R(), 0, "w"); SetC(R(), 1, RefColdLabel());
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Winding Resis. at Shut down (Cooling Curve)");
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Winding Temp. at Shut down");
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Average Ambient Temp. at Shut down");
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Gradient");
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Winding Temperature Rise");
                    AddRow(); SetC(R(), 0, "w"); SetC(R(), 1, "Hot Spot Temp.");
                    dgTrt3.Rows[R()].Visible = false; // Check6 always false

                    // Results section
                    AddRow();
                    SetC(R(), 1, "RESULTS");
                    dgTrt3.Rows[R()].DefaultCellStyle.Font = new Font("Verdana", 8, FontStyle.Bold);
                    dgTrt3.Rows[R()].DefaultCellStyle.BackColor = Color.LightGray;
                    AddRow(); SetC(R(), 0, "z"); SetC(R(), 1, "Top Oil Temp. Rise");
                    AddRow(); SetC(R(), 0, "z"); SetC(R(), 1, "Winding Temp. Rise");
                    AddRow(); SetC(R(), 0, "z"); SetC(R(), 1, "Hot Spot Temp.Rise");
                    dgTrt3.Rows[R()].Visible = false; // Check6 always false

                    // ── Unit column ──────────────────────────────────────────────────────
                    dgTrt3.Columns[2].HeaderText = "Unit";
                    SetC(1, 2, RatingUnit);
                    for (int j = 2; j <= 3; j++)
                        SetC(j, 2, RatingUnit == "MVA" ? "kW" : "W");

                    if (coolerCount == 1)
                    {
                        for (int j = 4; j <= 8; j++) SetC(j, 2, "°C");

                        if (coolingUp == "OFWF")
                        {
                            for (int j = 10; j <= 21; j++)
                                SetC(j, 2, j == 10 ? (object)RatingUnit : "°C");
                            if (chkResUnit && !string.IsNullOrEmpty(cmbUnitVal))
                            { SetC(17, 2, cmbUnitVal); SetC(18, 2, cmbUnitVal); }
                            else
                            { SetC(17, 2, "Ohms"); SetC(18, 2, "Ohms"); }
                            SetC(23, 2, "°C"); SetC(24, 2, "°C"); SetC(25, 2, "°C");
                        }
                        else
                        {
                            // Check6 always false → use range 10..20
                            for (int j = 10; j <= 20; j++)
                                SetC(j, 2, j == 10 ? (object)RatingUnit : "°C");
                            if (chkResUnit && !string.IsNullOrEmpty(cmbUnitVal))
                            { SetC(15, 2, cmbUnitVal); SetC(16, 2, cmbUnitVal); }
                            else
                            { SetC(15, 2, "Ohms"); SetC(16, 2, "Ohms"); }
                            SetC(23, 2, "°C"); SetC(24, 2, "°C"); SetC(25, 2, "°C");
                        }
                    }
                    else if (coolerCount > 1)
                    {
                        for (int j = 4; j <= 12; j++) SetC(j, 2, "°C");

                        if (coolingUp == "OFWF")
                        {
                            for (int j = 14; j < dgTrt3.Rows.Count; j++)
                            {
                                SetC(j, 2, j == 14 ? (object)RatingUnit : "°C");
                                if (chkResUnit)
                                { if (j == 25 && !string.IsNullOrEmpty(cmbUnitVal)) SetC(25, 2, cmbUnitVal); if (j == 26 && !string.IsNullOrEmpty(cmbUnitVal)) SetC(26, 2, cmbUnitVal); }
                                else
                                { if (j == 25) SetC(25, 2, "Ohms"); if (j == 26) SetC(26, 2, "Ohms"); }
                                if (j == 31) SetC(31, 2, "");
                            }
                        }
                        else
                        {
                            for (int j = 14; j < dgTrt3.Rows.Count; j++)
                            {
                                SetC(j, 2, j == 14 ? (object)RatingUnit : "°C");
                                if (chkResUnit)
                                { if (j == 23 && !string.IsNullOrEmpty(cmbUnitVal)) SetC(23, 2, cmbUnitVal); if (j == 24 && !string.IsNullOrEmpty(cmbUnitVal)) SetC(24, 2, cmbUnitVal); }
                                else
                                { if (j == 23) SetC(23, 2, "Ohms"); if (j == 24) SetC(24, 2, "Ohms"); }
                                if (j == 30) SetC(30, 2, "");
                            }
                        }
                    }
                }

                // Replace "°C" with the configured temperature unit label (e.g. "°F")
                string tempIn = _ctPanel?.TempIn ?? "°C";
                if (tempIn != "°C")
                {
                    for (int r = 0; r < dgTrt3.Rows.Count; r++)
                        for (int col = 0; col < dgTrt3.ColumnCount; col++)
                            if (dgTrt3.Rows[r].Cells[col].Value != null)
                                dgTrt3.Rows[r].Cells[col].Value =
                                    dgTrt3.Rows[r].Cells[col].Value.ToString()!.Replace("°C", tempIn);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.tgrid3", ex);
            }
        }

        #endregion

        private void BtnShowRatedP_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnShowRatedP_Click");
                if (BtnShowRatedP.Text.Contains("Show"))
                {
                    PnlRated.Height = 73;
                    PnlRated.Width = 429;
                    PnlRated.Location = new Point(6, 65);
                    PnlRated.Visible = true;
                    BtnShowRatedP.Text = "Show Rated Parameter";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnShowRatedP_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnFODetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("BtnFODetails_Click");
                PnlFODetails.Visible = true;
                DGVFODetails.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                PnlFODetails.BringToFront();
                PnlFODetails.Location = new Point((this.Width - PnlFODetails.Width) / 2, (this.Height - PnlFODetails.Height) / 2);
                BtnFODetails.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnFODetails_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnClosePnlRated_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnClosePnlRated_Click");
                if (PnlRated.Visible)
                    PnlRated.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnClosePnlRated_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnUploadImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RequireCustomerSelected()) return;
                list.Add("btnUploadImage_Click");
                isEdit = true;
                openFileDialog1.Filter = "Adobe Pdf Files (*.pdf)|*.pdf|JPEG|*.jpeg;*.jpg;*.jpe;*.jfif|PNG|*.png|GIF|*.gif|BITMAP|*.bmp|TIFF|*.tif;*.tiff|HEIC|*.heic";
                string llkey = cmbKey.Text;

                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

                string filepath = openFileDialog1.FileNames[0];
                string sFileName = openFileDialog1.SafeFileNames[0];

                if (sFileName.EndsWith(".pdf") && openFileDialog1.FileNames.Length > 1)
                {
                    MessageBox.Show("Only one Pdf file can be uploaded.");
                    return;
                }

                byte[] imagedata = File.ReadAllBytes(filepath);

                bool updated = await _trtHeaderRepository.UpdateImageAsync(GlobalState.SerialNo, llkey, sFileName, imagedata);
                MessageBox.Show(updated ? "File uploaded successfully." : "Please enter the data first.");
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnUploadImage_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbSuppVolt_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelRV = cmbSuppVolt.Text;
            //CmbShort_SelectedIndexChanged(CmbShort, New EventArgs)
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void btnTimeOK_Click(object sender, EventArgs e)
        {
            list.Add("btnTimeOK_Click");

            if (txtStartTime.Text.Length == 0)
            {
                MessageBox.Show("Please enter test start time.");
                return;
            }

            pnlStartTime.Visible = false;

            // Parse start time (hh:mm or mm) → total minutes
            string[] arr = txtStartTime.Text.Split(':');
            if (arr.Length == 1)
                _startTime = int.Parse(arr[0]) * 60;
            else
                _startTime = int.Parse(arr[0]) * 60 + int.Parse(arr[1]);

            openFileDialog1.Filter = "CSV Files(*.csv)|*.csv;|Excel Files(*.xlsx;*.xls)|*.xlsx;*.xls;";

            dynamic? xlApp = null;
            dynamic? xlWorkBook = null;
            dynamic? xlWorkSheet = null;

            try
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    xlApp = Activator.CreateInstance(Type.GetTypeFromProgID("Excel.Application"));
                    xlWorkBook = xlApp.Workbooks.Open(openFileDialog1.FileName);

                    // Get first worksheet name dynamically
                    string sheetName = string.Empty;
                    foreach (dynamic wksht in xlWorkBook.Worksheets)
                    {
                        sheetName = wksht.Name;
                        break;
                    }

                    xlWorkSheet = xlWorkBook.Worksheets[sheetName];
                    dynamic range = xlWorkSheet.UsedRange;

                    // Decide format by inspecting cell(4,1)
                    var cell41 = range.Cells[4, 1].Value;
                    if (cell41 == null || cell41.ToString().Trim() == "D1")
                        ReadExcelSheet1(xlWorkSheet);
                    else
                        ReadExcelSheet2(xlWorkSheet);

                    if (xlApp != null) xlApp.DisplayAlerts = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.btnTimeOK_Click", ex);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                try { if (xlWorkBook != null) { xlWorkBook.Close(false); System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook); } } catch { }
                try { if (xlWorkSheet != null) System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet); } catch { }
                try { if (xlApp != null) { xlApp.Quit(); System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp); } } catch { }
            }
        }

        private async void ReadExcelSheet1(dynamic xlWorkSheet)
        {
            try
            {
                dynamic range = xlWorkSheet.UsedRange;
                dgTrt2.Rows.Clear();
                CmbUnit.SelectedIndex = 0;
                CmbUnit.SelectedIndex = 1;

                var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
                DateTime vartime = DateTime.Today;
                string unitInFile = "Ohm";

                // Detect unit from cell(5,4)
                var unitCell = range.Cells[5, 4].Value;
                if (unitCell != null && unitCell.ToString().Contains("mOhm"))
                    unitInFile = "mOhm";

                for (int varwind = 0; varwind < cmbWinding.Items.Count; varwind++)
                {
                    string winding = cmbWinding.Items[varwind]?.ToString() ?? string.Empty;
                    cmbWinding.Text = winding;
                    dgTrt2.Rows.Clear();
                    dgTrt2.RowCount = 1;
                    dgTrt2.Rows[0].Cells[0].Value = vartime.ToString("mm:ss");
                    dgTrt2.Rows[0].Cells[1].Value = "0";

                    if (!winding.Contains("/"))
                    {
                        int rowcount = 1;
                        try
                        {
                            int totalRows = Convert.ToInt32(range.Rows.Count);

                            // Interval = seconds between rows 4 and 5, rounded down to nearest 5
                            long interval = 0;
                            var c43 = range.Cells[4, 3].Value;
                            var c53 = range.Cells[5, 3].Value;
                            if (c43 != null && c53 != null)
                            {
                                DateTime t4 = DateTime.FromOADate(Convert.ToDouble(c43));
                                DateTime t5 = DateTime.FromOADate(Convert.ToDouble(c53));
                                interval = (long)(t5 - t4).TotalSeconds;
                                long rem = interval % 5;
                                if (rem != 0) interval -= rem;
                            }
                            Txtres.Text = interval.ToString();

                            for (int rcnt = 4; rcnt <= totalRows; rcnt++)
                            {
                                // Check data exists for this winding (--.- means absent)
                                if (winding == wdg1 && range.Cells[4, 4].Value?.ToString() == "--.-") { MessageBox.Show("Data not exist for winding : " + winding); break; }
                                if (winding == wdg2 && range.Cells[4, 5].Value?.ToString() == "--.-") { MessageBox.Show("Data not exist for winding : " + winding); break; }
                                if (!string.IsNullOrEmpty(wdg3) && winding == wdg3 && range.Cells[4, 6].Value?.ToString() == "--.-") { MessageBox.Show("Data not exist for winding : " + winding); break; }

                                dgTrt2.RowCount += 1;
                                string prevTime = dgTrt2.Rows[dgTrt2.RowCount - 2].Cells[0].Value?.ToString() ?? "00:00";
                                DateTime prevDt = DateTime.Parse("00:" + prevTime);
                                DateTime nextDt = prevDt.AddSeconds(interval);

                                dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[0].Value = vartime.ToString("mm:ss");
                                dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[1].Value = "0";

                                long timeinterval = (long)(nextDt - DateTime.Today).TotalSeconds;

                                if (timeinterval < _startTime)
                                {
                                    // Before start time — advance time counter only
                                    dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[0].Value = nextDt.ToString("mm:ss");
                                    dgTrt2.Rows[dgTrt2.RowCount - 1].Cells[1].Value = timeinterval.ToString();
                                }
                                else
                                {
                                    for (int ccnt = 3; ccnt <= 6; ccnt++)
                                    {
                                        var cellVal = range.Cells[rcnt, ccnt].Value;
                                        if (cellVal == null || cellVal.ToString() == "") continue;

                                        if (ccnt == 3)
                                        {
                                            dgTrt2.Rows[rowcount].Cells[0].Value = nextDt.ToString("mm:ss");
                                            dgTrt2.Rows[rowcount].Cells[1].Value = timeinterval.ToString();
                                        }
                                        if (winding == wdg1 && ccnt == 4)
                                            dgTrt2.Rows[rowcount].Cells[2].Value = cellVal.ToString().Replace("mOhm", "").Trim();
                                        if (winding == wdg2 && ccnt == 5)
                                            dgTrt2.Rows[rowcount].Cells[2].Value = cellVal.ToString().Replace("mOhm", "").Trim();
                                        if (!string.IsNullOrEmpty(wdg3) && winding == wdg3 && ccnt == 6)
                                            dgTrt2.Rows[rowcount].Cells[2].Value = cellVal.ToString().Replace("mOhm", "").Trim();

                                        if (rowcount == 10)
                                        {
                                            ByPassDownRated = true;
                                            BtnDownRated.Visible = true;
                                        }
                                    }
                                }
                                rowcount++;
                            }

                            // Look up existing windres from trt_cool_curve for this winding/phase
                            string? dbWindRes = null;
                            try
                            {
                                dbWindRes = await _temperatureRiseTestRepository.GetCoolCurveWindResAsync(
                                    GlobalState.SerialNo1, winding,
                                    cmbSupply.Text.Trim(), cmbShortCircuit.Text.Trim(), cmbPhase.Text.Trim());
                            }
                            catch { }
                            if (!string.IsNullOrEmpty(dbWindRes) && double.TryParse(dbWindRes, out double dbWr))
                                _windr = dbWr;

                            if (CmbUnit.Text == "Ohms" && unitInFile == "mOhm")
                            {
                                _windr /= 1000;
                                txtCoolRes1.Text = _windr.ToString();
                                CmbUnit.Text = "milli Ohms";
                            }
                            else if (CmbUnit.Text == "Ohms" && unitInFile == "Ohm")
                            {
                                txtCoolRes1.Text = _windr.ToString();
                                CmbUnit.Text = "Ohms";
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Fetch Excel : " + ex.ToString());
                            _logger.LogError("TemperatureRiseTestForm.ReadExcelSheet1.FetchExcel", ex);
                        }

                        try
                        {
                            BtnExtraPolate_Click(BtnExtraPolate, new EventArgs());
                            BtnGraph2_Click(BtnGraph2, new EventArgs());
                            BtnSave2_Click(BtnSave2, new EventArgs());
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("TemperatureRiseTestForm.ReadExcelSheet1.PostProcess", ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.ReadExcelSheet1", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void ReadExcelSheet2(dynamic xlWorkSheet)
        {
            try
            {
                dynamic range = xlWorkSheet.UsedRange;
                dgTrt2.Rows.Clear();
                CmbUnit.SelectedIndex = 0;
                CmbUnit.SelectedIndex = 1;

                var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
                DateTime vartime = DateTime.Today;
                string unitInFile = "Ohm";

                for (int varwind = 0; varwind < cmbWinding.Items.Count; varwind++)
                {
                    string winding = cmbWinding.Items[varwind]?.ToString() ?? string.Empty;
                    cmbWinding.Text = winding;
                    dgTrt2.Rows.Clear();
                    dgTrt2.RowCount = 1;
                    dgTrt2.Rows[0].Cells[0].Value = vartime.ToString("mm:ss");
                    dgTrt2.Rows[0].Cells[1].Value = "00:00";
                    bool isUnitSet = false;

                    if (!winding.Contains("/"))
                    {
                        int rowcount = 1;
                        try
                        {
                            int totalRows = Convert.ToInt32(range.Rows.Count);

                            for (int rcnt = 4; rcnt <= totalRows; rcnt++)
                            {
                                var cellRaw = range.Cells[rcnt, 1].Value;
                                if (cellRaw == null || cellRaw.ToString() == "") continue;

                                string[] strData = cellRaw.ToString().Split(';');

                                // Check data exists for this winding
                                if (winding == wdg1 && strData.Length > 3 && strData[3] == "--.-") { MessageBox.Show("Data not exist for winding : " + winding); break; }
                                if (winding == wdg2 && strData.Length > 4 && strData[4] == "--.-") { MessageBox.Show("Data not exist for winding : " + winding); break; }
                                if (!string.IsNullOrEmpty(wdg3) && winding == wdg3 && strData.Length > 5 && strData[5] == "--.-") { MessageBox.Show("Data not exist for winding : " + winding); break; }

                                dgTrt2.RowCount += 1;
                                string prevTime = dgTrt2.Rows[dgTrt2.RowCount - 2].Cells[0].Value?.ToString() ?? "00:00";
                                DateTime prevDt = DateTime.Parse("00:" + prevTime);

                                if (!double.TryParse(Txtres.Text, out double intervalSec)) intervalSec = 30;
                                DateTime nextDt = prevDt.AddSeconds(intervalSec);
                                long timeinterval = (long)(nextDt - DateTime.Today).TotalSeconds;

                                dgTrt2.Rows[0].Cells[0].Value = vartime.ToString("mm:ss");
                                dgTrt2.Rows[0].Cells[1].Value = "0";

                                if (timeinterval < _startTime)
                                {
                                    // Before start time — advance time counter only
                                    dgTrt2.Rows[rowcount].Cells[0].Value = nextDt.ToString("mm:ss");
                                    dgTrt2.Rows[rowcount].Cells[1].Value = timeinterval.ToString();
                                }
                                else if (strData.Length > 2)
                                {
                                    if (strData[2] != "--.-")
                                    {
                                        dgTrt2.Rows[rowcount].Cells[0].Value = nextDt.ToString("mm:ss");
                                        dgTrt2.Rows[rowcount].Cells[1].Value = timeinterval.ToString();
                                    }

                                    if (winding == wdg1 && strData.Length > 3 && strData[3] != "--.-")
                                    {
                                        if (!isUnitSet)
                                        {
                                            unitInFile = strData[3].Contains("mOhm") ? "mOhm" : "Ohm";
                                            isUnitSet = true;
                                        }
                                        dgTrt2.Rows[rowcount].Cells[2].Value = strData[3].Replace("mOhm", "").Trim();
                                    }
                                    if (winding == wdg2 && strData.Length > 4 && strData[4] != "--.-")
                                        dgTrt2.Rows[rowcount].Cells[2].Value = strData[4].Replace("mOhm", "").Trim();
                                    if (!string.IsNullOrEmpty(wdg3) && winding == wdg3 && strData.Length > 5 && strData[5] != "--.-")
                                        dgTrt2.Rows[rowcount].Cells[2].Value = strData[5].Replace("mOhm", "").Trim();
                                }

                                if (rowcount == 10)
                                {
                                    ByPassDownRated = true;
                                    BtnDownRated.Visible = true;
                                }

                                rowcount++;
                            }

                            // Look up existing windres from trt_cool_curve for this winding/phase
                            string? dbWindRes2 = null;
                            try
                            {
                                dbWindRes2 = await _temperatureRiseTestRepository.GetCoolCurveWindResAsync(
                                    GlobalState.SerialNo1, winding,
                                    cmbSupply.Text.Trim(), cmbShortCircuit.Text.Trim(), cmbPhase.Text.Trim());
                            }
                            catch { }
                            if (!string.IsNullOrEmpty(dbWindRes2) && double.TryParse(dbWindRes2, out double dbWr2))
                                _windr = dbWr2;

                            if (CmbUnit.Text == "Ohms" && unitInFile == "mOhm")
                            {
                                _windr /= 1000;
                                CmbUnit.Text = "milli Ohms";
                            }
                            else if (CmbUnit.Text == "Ohms" && unitInFile == "Ohm")
                            {
                                CmbUnit.Text = "Ohms";
                            }
                            txtCoolRes1.Text = _windr.ToString();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Fetch Excel : " + ex.ToString());
                            _logger.LogError("TemperatureRiseTestForm.ReadExcelSheet2.FetchExcel", ex);
                        }

                        try
                        {
                            BtnExtraPolate_Click(BtnExtraPolate, new EventArgs());
                            BtnGraph2_Click(BtnGraph2, new EventArgs());
                            BtnSave2_Click(BtnSave2, new EventArgs());
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("TemperatureRiseTestForm.ReadExcelSheet2.PostProcess", ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.ReadExcelSheet2", ex);
                MessageBox.Show(ex.Message);
            }
        }

        // Centered spinner card — double-buffered, draws a spinning arc and "Loading…" text.
        // The parent form is disabled (Enabled=false) while this is visible, so the card
        // receives no mouse events but WM_PAINT is still delivered for animation.
        private sealed class LoadingOverlayPanel : Panel
        {
            public Func<int> GetAngle { get; set; } = () => 0;

            public LoadingOverlayPanel()
            {
                SetStyle(
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.OptimizedDoubleBuffer,
                    true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Card background + subtle border
                g.FillRectangle(Brushes.White, ClientRectangle);
                using var borderPen = new Pen(Color.FromArgb(220, 220, 220), 1f);
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                int cx = Width / 2;
                int cy = Height / 2 - 8;   // shift up slightly to balance "Loading…" text
                const int radius = 26;
                var bounds = new Rectangle(cx - radius, cy - radius, radius * 2, radius * 2);

                // Track ring (light gray)
                using var trackPen = new Pen(Color.FromArgb(220, 220, 220), 4f);
                g.DrawEllipse(trackPen, bounds);

                // Spinning 90° arc (Material blue)
                using var arcPen = new Pen(Color.FromArgb(33, 150, 243), 4f)
                {
                    StartCap = System.Drawing.Drawing2D.LineCap.Round,
                    EndCap = System.Drawing.Drawing2D.LineCap.Round,
                };
                g.DrawArc(arcPen, bounds, GetAngle(), 90);

                // "Loading…" label
                using var font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                using var brush = new SolidBrush(Color.FromArgb(90, 90, 90));
                const string text = "Loading…";
                var sz = g.MeasureString(text, font);
                g.DrawString(text, font, brush, cx - sz.Width / 2f, cy + radius + 10);
            }
        }
    }
}

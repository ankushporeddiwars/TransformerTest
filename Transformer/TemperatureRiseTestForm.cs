using Communication;
using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.EntityFrameworkCore;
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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
//using Microsoft.Office.Interop.Excel;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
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
        private readonly ITransformerRepository _transformerRepository;
        private readonly ILotRepository _lotRepository;
        private readonly MasterDataService _masterDataService;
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
        private DataSet _dsFetchPTCT;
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
        private DataRow[] _drLoadLossHeader, _drLoadLossDetail, _drVolRatio, _drHeader, _drDetail, _drTrtCoolCurve;
        private string _rowIdentifier, _gt, _strPhase, _tnot;
        private string[] _strCool, _strA = new string[9];
        private string _strSql, _strSql1;
        private bool _boolFlag, _boolFormLoad;
        private double _mll, _tp, _mnll;
        private string _ccType;
        private int _cflag, _sdown, _t, _bcount, _spos, _k;
        private int[] _intTemp = new int[1];
        private int _i = 0;
        private int _intNewRows;
        private System.Data.DataTable _dtTrtCoolCurve, _dtProcResistance;
        private bool _cmbShortFilled = false, _cmbTapFilled = false;
        private string _llKey, _dry, _strSelect, _amb;
        private string[] _strWindComb;
        private string _rating;
        private double _pCurrent, _sCurrent, _lCurr;
        private System.Data.DataTable _dtChannel, _dtScanner;
        private int _chanelFlag;
        private IEnumerable<InstrumentSettings> _allInstruments = Enumerable.Empty<InstrumentSettings>();
        private InstrumentSettings? _paInstrument;
        private TransformerTest? _transformerTest;
        private string _refStdValue = string.Empty; // resolved string for ReferenceStandard master-data ID (used for ANSI check)
        private string _coolingValue = string.Empty; // resolved string for Cooling master-data ID (ratedcap1 → e.g. "ONAN", "AN")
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

        // Tab 2 — resistance extrapolation
        private double _r0 = 0;   // R₀ intercept from quadratic regression, used by Tab 3
        private int _exRow = 0;   // first row index used in extrapolation
        private bool _dgTrt3Initialized = false;

        // Auto-winding resistance meter fields
        private ResistanceMeter RES;
        private Microsoft.Data.SqlClient.SqlConnection Con;
        private bool ResStarted = false;
        private PLCEthernetReadWrite plc;
        private int index = 0;
        private System.Data.DataTable DTTParm;
        private string SelRV;
        #endregion

        #region Constructor
        public TemperatureRiseTestForm(
            ITemperatureRiseTestRepository temperatureRiseTestRepository,
            ITrtHeaderRepository trtHeaderRepository,
            ITransformerRepository transformerRepository,
            ILotRepository lotRepository,
            MasterDataService masterDataService,
            InstrumentSettingsService instrumentSettingsService,
            ITblChanelRepository chanelRepository,
            ILogger logger)
        {
            InitializeComponent();
            SetupMaterialDesign();
            HideUnusedControls();
            _temperatureRiseTestRepository = temperatureRiseTestRepository;
            _trtHeaderRepository = trtHeaderRepository;
            _transformerRepository = transformerRepository;
            _lotRepository = lotRepository;
            _masterDataService = masterDataService;
            _instrumentSettingsService = instrumentSettingsService;
            _chanelRepository = chanelRepository;
            _logger = logger;

            // Transformer / Lot / SerialNumber cascade
            cmbTransformer.SelectedIndexChanged += cmbTransformer_SelectedIndexChanged;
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
            BtnAddRow1.Click += BtnAddRow1_Click;
            BtnDownRated.Click += BtnDownRated_Click;
            BtnShutDown.Click += BtnShutDown_Click;
            //BtnDiagram.Click += BtnDiagram_Click;       // hidden — see HideUnusedControls
            dgTrt.Paint += DgTrt_Paint;

            // Checkbox toggles — hidden controls: commented out (see HideUnusedControls)
            //ChkFactor.CheckedChanged += ChkFactor_CheckedChanged;
            //ChkFiber.CheckedChanged += ChkFiber_CheckedChanged;
            //ChkPa.CheckedChanged += ChkPa_CheckedChanged;
            //Chk2watt.CheckedChanged += Chk2watt_CheckedChanged;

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
            BtnPrint2.Click += BtnPrint2_Click;
            cmbWinding.SelectedIndexChanged += cmbWinding_SelectedIndexChanged;
            cmbPhase.SelectedIndexChanged += cmbPhase_SelectedIndexChanged;
            button1.Click += BtnStartTimeOk_Click;

            // Tab 3 — temperature determination
            btnBack3.Click += BtnBack3_Click;
            btnPrint3.Click += BtnPrint3_Click;

            // Timers
            Timer4.Interval = 1000;
            Timer4.Tick += Timer4_Tick;
            Timer2.Tick += Timer2_Tick;

            // Tab 2 — missing acquisition and header events
            BtnResetGraph2.Click += BtnResetGraph2_Click;
            BtnLog2.Click += BtnLog2_Click;
            BtnAcquire2.Click += BtnAcquire2_Click;
            BtnBrowse2.Click += BtnBrowse2_Click;
            BtnChange.Click += BtnChange_Click;
            button2.Click += BtnStartTimeCancel_Click;   // panel6 Cancel
            check7.CheckedChanged += check7_CheckedChanged;
            chkauto.CheckedChanged += chkauto_CheckedChanged;
            dgTrt2.RowsAdded += DgTrt2_RowsAdded;

            // Phase radio buttons (panel3 inside grpHeader2)
            Opt1.CheckedChanged += Opt1_CheckedChanged;
            Opt2.CheckedChanged += Opt2_CheckedChanged;
            Opt3.CheckedChanged += Opt3_CheckedChanged;

            // Auto-winding panel
            BtnOkAutoWind.Click += BtnOkAutoWind_Click;
            BtnCancelAutoWind.Click += BtnCancelAutoWind_Click;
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

            StyleBtn(BtnSave1, Color.FromArgb(67, 160, 71));             // green
            StyleBtn(BtnFODetOk, Color.FromArgb(244, 67, 54));             // red
            StyleBtn(BtnNew1, Color.FromArgb(33, 150, 243));            // blue
            StyleBtn(BtnPrint1, Color.FromArgb(96, 125, 139));            // blue-grey
            StyleBtn(BtnDelete1, Color.FromArgb(255, 87, 34));             // deep orange
            StyleBtn(BtnAddRow1, Color.FromArgb(0, 150, 136));             // teal
            StyleBtn(BtnDelRow1, Color.FromArgb(255, 152, 0));             // orange
            StyleBtn(BtnDownRated, Color.FromArgb(63, 81, 181));             // indigo
            //StyleBtn(BtnBrowse1, Color.FromArgb(156, 39, 176));            // purple — hidden
            //StyleBtn(BtnDiagram, Color.FromArgb(0, 188, 212));             // cyan — hidden
            //StyleBtn(BtnProcedure, Color.FromArgb(121, 85, 72));           // brown — hidden
            //StyleBtn(BtnOverload, Color.FromArgb(255, 193, 7), Color.FromArgb(33, 33, 33)); // amber — hidden
            StyleBtn(BtnShutDown, Color.FromArgb(55, 71, 79));              // dark blue-grey

            SetFontRecursive(this, 10F);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            this.BackColor = Color.FromArgb(248, 250, 252);
            grpMain.BackColor = Color.FromArgb(248, 250, 252);
            grpMain.Text = "";

            SetInputBackColorRecursive(this);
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
            if (cmbWinding.Items.Count > 0) cmbWinding.SelectedIndex = 0;

            // cmbPhase: R / Y / B (or just R for single-phase)
            cmbPhase.Items.Clear();
            cmbPhase.Items.Add("R");
            if (Phase == "Three")
            {
                cmbPhase.Items.Add("Y");
                cmbPhase.Items.Add("B");
            }
            if (cmbPhase.Items.Count > 0) cmbPhase.SelectedIndex = 0;

            // cmbUnitTab2: resistance unit options for Tab 2
            if (cmbUnitTab2.Items.Count == 0)
            {
                cmbUnitTab2.Items.AddRange(new object[] { "Ohms", "mOhms", "µOhms" });
                cmbUnitTab2.Text = "Ohms";
            }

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
        private void DefineRecord()
        {
            if (_transformerTest == null) return;
            Drytype = _coolingValue is "AN" or "ANAN" or "ANAF";
            Phase = _transformerTest.Phase == 1 ? "Single" : "Three";
            if (_transformerTest.Frequency > 0)
                Txtfreq.Text = _transformerTest.Frequency.ToString("G");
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
            }
            DefineRecord();
        }

        private (string wdg1, string wdg2, string wdg3) GetWindingDescriptions()
        {
            if (_transformerTest == null) return (string.Empty, string.Empty, string.Empty);
            string wdg1 = _transformerTest.PrimaryOne ?? "HV";
            string wdg2 = _transformerTest.SecondaryOne ?? "LV";
            string wdg3 = (_transformerTest.Winding == 3) ? (_transformerTest.SecondaryTwo ?? "TV") : string.Empty;
            return (wdg1, wdg2, wdg3);
        }

        private async Task LoadCmbKeyAsync()
        {
            var existingTests = (await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID))
                .OrderBy(x => x.TestKey)
                .ToList();
            if (existingTests.Count > 0)
                cmbKey.Items.Clear();

            foreach (var test in existingTests)
                cmbKey.Items.Add(test.TestKey);

            if (existingTests.Count > 1)
            {
                cmbKey.Visible = true;
                label19.Visible = true;
                cmbKey.SelectedIndex = 1;
            }
            else
            {
                cmbKey.Visible = false;
                label19.Visible = false;
            }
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
                this.Hide();
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnBack1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnNew1_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnNew1_Click");
                // Clear Text and Visibility
                cmbKey.Text = "";
                cmbKey.Visible = false;
                label1.Visible = false;
                CmbShort.Text = "";
                cmbSupply.Text = "";
                cmbShortCircuit.Text = "";
                cmbTap.Text = "";
                cmbCooling.Text = "";

                // Clear Grid
                dgTrt.RowCount = 0;

                Txtnll.Text = "";
                Txtll.Text = "";
                cmbRatedCurrent.Text = "";
                CmbPTR.Text = "";
                CmbCTR.Text = "";

                // Clear Collections
                CmbShort.Items.Clear();
                cmbShortCircuit.Items.Clear();
                CmbHSfact.Text = "";

                // Logic for Dry Type
                if (Drytype)
                {
                    BtnShutDown.Enabled = true;
                }
                else
                {
                    BtnShutDown.Visible = false;
                }

                BtnShutDown.Enabled = true;
                rowidentifier = "B";
                FlagNew = true;

                // PT Master Data Binding
                if (CTData != null)
                {
                    UtilityClass.BindComboBox<Dropdown>(CmbCTR,
                    (IList<Dropdown>)_masterDataService.GetDropdownValuesAsync("TransformerType"),
                    "Value", "Id");
                }

                // CT Master Data Binding
                if (PTData != null)
                {
                    UtilityClass.BindComboBox<Dropdown>(CmbPTR,
                   (IList<Dropdown>)_masterDataService.GetDropdownValuesAsync("TransformerType"),
                   "Value", "Id");
                }

                // Refreshing checkboxes (Added for bug No 4724)
                // Hidden controls — reset commented out (see HideUnusedControls):
                //Chkwti.Checked = false;
                //ChkMB.Checked = false;
                //ChkFactor.Checked = false;
                //ChkCB.Checked = false;
                ChkCooler.Checked = false;
                chkauto.Checked = false;
                //ChkPa.Checked = false;
                //chkt4.Checked = false;
                //ChkNoCooler.Checked = false;
                //ChkFiber.Checked = false;
                //chkWater.Checked = false;
                //ChkExtTopOilRise.Checked = false;
                //ChkThirdTopOil.Checked = false;

                // Map values from Module1 DataTables
                //if (Module1.DTTParm.Rows.Count > 0)
                // {
                Txtfreq.Text = "Need to Setup DB Call"; //Convert.ToString(Module1.DTTParm.Rows[0]["freq"]);
                                                        // }

                txtival.Text = "30";
                //TxtRadiators.Text = "";    // hidden — see HideUnusedControls
                //TxtFans.Text = "";         // hidden
                txtCooler.Text = "";
                txtCooler.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnNew1_Click", ex);
            }
        }
        private async void BtnSave1_Click(object sender, EventArgs e)
        {
            try
            {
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

                var existingTests = (await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID))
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

                MessageBox.Show("Temperature rise test saved successfully.", "Save Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                list.Add("Save");
                isEdit = false;
                FlagNew = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnSave1_Click", ex);
                MessageBox.Show($"Unable to save temperature rise test. {ex.Message}", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            //header.HasT4Sensor = chkt4.Checked;       // chkt4 hidden — defaults to false
            //header.UsePowerAnalyzer = ChkPa.Checked;  // ChkPa hidden — defaults to false
            //header.Use2WattMeter = Chk2watt.Checked;  // Chk2watt hidden — defaults to false
            //header.HasWaterCooling = chkWater.Checked; // chkWater hidden — defaults to false
            //header.HasNoCooler = ChkNoCooler.Checked; // ChkNoCooler hidden — defaults to false
            header.HasNoCooler = false;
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

        private async Task RefreshTestKeysAsync(string selectedKey)
        {
            var existingTests = (await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID))
                .OrderBy(x => x.TestKey)
                .ToList();
            if (existingTests.Count > 0)
                cmbKey.Items.Clear();

            foreach (var test in existingTests)
                cmbKey.Items.Add(test.TestKey);

            if (cmbKey.Items.Count > 1)
            {
                cmbKey.Visible = true;
                label19.Visible = true;

                if (!string.IsNullOrWhiteSpace(selectedKey) && cmbKey.Items.Contains(selectedKey))
                    cmbKey.SelectedItem = selectedKey;
                else
                    cmbKey.SelectedIndex = 0;
            }
            else
            {
                cmbKey.Visible = false;
                label19.Visible = false;
            }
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
            try
            {
                Timer1.Enabled = false;

                if (_tempId == 46)
                {
                    //if (tempScan != null)
                    //tempScan.Capt_Temp = false;
                }
                else if (_tempId == 9 || _tempId == 52)  // Radix or Massibus RS-485
                {
                    if (tempScan != null)
                    {
                        // tempscan.MSComm1.Close() -- MSComm not in current arch; use Disconnect
                        //tempScan.Disconnect();
                        tempScan = null;
                    }
                }

                // Disconnect power analyser or serial port
                string instName = _paInstrument?.InstrumentName ?? string.Empty;

                if (pa != null)
                {
                    if (pa.MSComm1.IsOpen) { pa.MSComm1.Close(); pa.MSComm1.Dispose(); }
                    else //pa.disconnect();
                        pa = null;
                }

                counter = 0;
                BtnAcquire1.Enabled = true;
                BtnLog1.Enabled = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnLog1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnAcquire1_Click(object sender, EventArgs e)
        {
            try
            {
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

                await SelChannel();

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
                case "YOKOGAWA - WT333":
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

        private async Task SelChannel()
        {
            try
            {
                // VB: ratedcap1 = Cooling (resolved master-data string, e.g. "AN", "ONAN", "ONAF")
                // ratedcap2 is always "" per mapping → treat as empty
                string ratedCap1 = _coolingValue;
                string ratedCap2 = string.Empty;

                bool isAnType = ratedCap1 is "AN" or "ANAN" or "ANAF"
                             || ratedCap2 is "AN" or "ANAN" or "ANAF";

                if (isAnType)
                {
                    // NLL or LL branch based on trtnl + Drytype flags
                    string testKey = (_trtnl && Drytype) ? "NLL"
                                   : (!_trtnl && Drytype) ? "LL"
                                   : null;

                    var row = await _chanelRepository.GetByTestAsync(testKey);
                    if (row != null)
                    {
                        if (testKey == "NLL")
                        {
                            Cmbch1.Text = row.CH1 ?? string.Empty;
                            Cmbch2.Text = row.CH2 ?? string.Empty;
                            Cmbch3.Text = row.CH3 ?? string.Empty;
                            // Cmbch4.Text = row.CH13 ?? string.Empty;
                        }
                        else if (testKey == "LL")
                        {
                            Cmbch1.Text = row.CH1 ?? string.Empty;
                            Cmbch2.Text = row.CH2 ?? string.Empty;
                            Cmbch3.Text = row.CH3 ?? string.Empty;
                            // Cmbch4.Text = row.CH13 ?? string.Empty;
                            Cmbch4.Text = row.CH4 ?? string.Empty;
                            Cmbch6.Text = row.CH6 ?? string.Empty;
                        }
                    }
                }
                else
                {
                    var row = await _chanelRepository.GetByTestAsync(null);
                    if (row != null)
                    {
                        Cmbch1.Text = row.CH1 ?? string.Empty;
                        Cmbch2.Text = row.CH2 ?? string.Empty;
                        Cmbch3.Text = row.CH3 ?? string.Empty;
                        Cmbch4.Text = row.CH4 ?? string.Empty;
                        Cmbch5.Text = row.CH5 ?? string.Empty;
                        Cmbch6.Text = row.CH6 ?? string.Empty;
                        Cmbch7.Text = row.CH7 ?? string.Empty;
                        Cmbch8.Text = row.CH8 ?? string.Empty;
                        Cmbch9.Text = row.CH9 ?? string.Empty;
                        // Cmbch10.Text = row.CH10 ?? string.Empty;  -- commented: only up to CH9 used
                        // Cmbch11.Text = row.CH11 ?? string.Empty;
                        // Cmbch12.Text = row.CH12 ?? string.Empty;
                        // Cmbch4.Text = row.CH13 ?? string.Empty;
                        // Cmbch14.Text = row.CH14 ?? string.Empty;
                        // Cmbch15.Text = row.CH15 ?? string.Empty;
                    }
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

                string strcon = UtilityClass.GetConfig("ConnectionString");
                var con1 = new Microsoft.Data.SqlClient.SqlConnection(strcon);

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
                    // Power Analyser branch
                    if (pa == null) pa = new Communication.PowerAnalyser(con1);
                    Application.DoEvents();
                    pa.GetData();
                    Application.DoEvents();
                    C1 = double.Parse(pa.C1); C2 = double.Parse(pa.C2); C3 = double.Parse(pa.C3);
                    if (RatingUnit == "MVA")
                    {
                        V1 = double.Parse(pa.V1) / 1000;
                        W1 = double.Parse(pa.W1) / 1000;
                    }
                    else
                    {
                        V1 = double.Parse(pa.V1);
                        W1 = double.Parse(pa.W1);
                    }
                    pa = null;
                }

                GetDataCnt = 0;
                bool PTCT = _ctPanel?.PtrCtrPA == 1;

                if (_tempId == 46 || _tempId == 56)
                {
                    Application.DoEvents();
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
                        VarCh1 = GetScannerChannel(_dtChannel.Rows[0][0]?.ToString());
                        VarCh2 = GetScannerChannel(_dtChannel.Rows[0][1]?.ToString());
                        VarCh3 = GetScannerChannel(_dtChannel.Rows[0][2]?.ToString());
                        VarCh4 = GetScannerChannel(_dtChannel.Rows[0][3]?.ToString());
                        VarCh5 = GetScannerChannel(_dtChannel.Rows[0][4]?.ToString());
                        VarCh6 = GetScannerChannel(_dtChannel.Rows[0][5]?.ToString());
                        VarCh7 = GetScannerChannel(_dtChannel.Rows[0][6]?.ToString());
                        VarCh8 = GetScannerChannel(_dtChannel.Rows[0][7]?.ToString());
                        VarCh9 = GetScannerChannel(_dtChannel.Rows[0][8]?.ToString());
                        VarCh10 = GetScannerChannel(_dtChannel.Rows[0][9]?.ToString());
                        VarCh11 = GetScannerChannel(_dtChannel.Rows[0][10]?.ToString());
                        VarCh12 = GetScannerChannel(_dtChannel.Rows[0][11]?.ToString());

                        VarCh13 = _dtChannel.Rows[0][13] == DBNull.Value
                            ? "0"
                            : GetScannerChannel(_dtChannel.Rows[0][13]?.ToString());

                        VarCh14 = _dtChannel.Rows[0]["CH14"] == DBNull.Value
                            ? "0"
                            : GetScannerChannel(_dtChannel.Rows[0]["CH14"]?.ToString());

                        VarCh15 = _dtChannel.Rows[0][15] == DBNull.Value
                            ? "0"
                            : GetScannerChannel(_dtChannel.Rows[0][15]?.ToString());
                    }
                }

                // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ Populate grid row ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
                dgTrt.RowCount += 1;
                int row = dgTrt.RowCount - 1;
                dgTrt.Rows[row].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                if (rowidentifier == "D") rowidentifier = "C";

                dgTrt.Rows[row].Cells[(int)ColumnIndex.Hour_0].Value =
                    $"{DateTime.Now.Hour}:{DateTime.Now.Minute}";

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
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.t4_7].Value = VarCh13;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IL1_9].Value = VarCh6;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IO1_10].Value = VarCh5;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IL2_11].Value = VarCh8;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.IO2_12].Value = VarCh7;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOil_13].Value = VarCh4;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TopOil2_13_54].Value = VarCh14;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TopOil3_13_55].Value = VarCh15;

                    double t1 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t1_4].Value?.ToString(), out var _t1) ? _t1 : 0;
                    double t2 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t2_5].Value?.ToString(), out var _t2) ? _t2 : 0;
                    double t3 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t3_6].Value?.ToString(), out var _t3) ? _t3 : 0;
                    double t4 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.t4_7].Value?.ToString(), out var _t4) ? _t4 : 0;

                    // chkt4 hidden — always use 3-sensor average
                    //dgTrt.Rows[row].Cells[(int)ColumnIndex.tAvg_8].Value = chkt4.Checked
                    //    ? ((t1 + t2 + t3 + t4) / 4).ToString("#0.#0")
                    //    : ((t1 + t2 + t3) / 3).ToString("#0.#0");
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.tAvg_8].Value = ((t1 + t2 + t3) / 3).ToString("#0.#0");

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

                BtnSave1_Click(sender, e);
                btnvisiblity();
                // TextBox1.Text = string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.Timer1_Tick", ex);
                MessageBox.Show(ex.Message);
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
            // TempScanRadix exposes Ch1..Ch16 via ScannerValue after tempscan()
            // Mapping done via scanner table read; return from _dtScanner if available
            return chName switch
            {
                "CH1" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch1"]?.ToString() ?? "0" : "0",
                "CH2" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch2"]?.ToString() ?? "0" : "0",
                "CH3" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch3"]?.ToString() ?? "0" : "0",
                "CH4" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch4"]?.ToString() ?? "0" : "0",
                "CH5" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch5"]?.ToString() ?? "0" : "0",
                "CH6" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch6"]?.ToString() ?? "0" : "0",
                "CH7" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch7"]?.ToString() ?? "0" : "0",
                "CH8" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch8"]?.ToString() ?? "0" : "0",
                "CH9" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch9"]?.ToString() ?? "0" : "0",
                "CH10" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch10"]?.ToString() ?? "0" : "0",
                "CH11" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch11"]?.ToString() ?? "0" : "0",
                "CH12" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch12"]?.ToString() ?? "0" : "0",
                "CH13" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch13"]?.ToString() ?? "0" : "0",
                "CH14" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch14"]?.ToString() ?? "0" : "0",
                "CH15" => _dtScanner?.Rows.Count > 0 ? _dtScanner.Rows[0]["Ch15"]?.ToString() ?? "0" : "0",
                _ => "0"
            };
        }

        private void dgTrt_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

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
                    // chkt4 hidden — always use 3-sensor average
                    //double t4 = ParseDouble(row.Cells[(int)ColumnIndex.t4_7].Value?.ToString());
                    //double avg = chkt4.Checked ? (t1 + t2 + t3 + t4) / 4.0 : (t1 + t2 + t3) / 3.0;
                    double avg = (t1 + t2 + t3) / 3.0;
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

                        // ChkExtTopOilRise/ChkThirdTopOil hidden — always use single top-oil
                        //if (ChkExtTopOilRise.Checked && ChkThirdTopOil.Checked) { ... }
                        //else if (ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked) { ... }
                        //else
                        {
                            if (Drytype && comboBox1.Text == "NL")
                                row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOil - tAvg).ToString("##0.#0");
                            else
                                row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (topOil - tAvg).ToString("##0.#0");
                        }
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

                cmbShortCircuit.Items.Clear();
                cmbSuppVolt.Visible = false;

                bool hasSecondVoltage = _transformerTest?.PrimaryTwo != null && _transformerTest.PrimaryVoltage > 0;

                if (cmbSupply.Text == wdg1)
                {
                    if (hasSecondVoltage)
                    {
                        cmbSuppVolt.Items.Clear();
                        cmbSuppVolt.Items.Add(_transformerTest!.PrimaryVoltage.ToString());
                        cmbSuppVolt.SelectedIndex = 0;
                        cmbSuppVolt.Visible = true;
                    }
                    if (!string.IsNullOrWhiteSpace(wdg2)) cmbShortCircuit.Items.Add(wdg2);
                    if (!string.IsNullOrWhiteSpace(wdg3) && wdg3 != "-")
                    {
                        cmbShortCircuit.Items.Add(wdg3);
                        cmbShortCircuit.Items.Add(wdg2 + "+" + wdg3);
                    }
                }
                else if (cmbSupply.Text == wdg2)
                {
                    if (!string.IsNullOrWhiteSpace(wdg1)) cmbShortCircuit.Items.Add(wdg1);
                    if (!string.IsNullOrWhiteSpace(wdg3) && wdg3 != "-")
                    {
                        cmbShortCircuit.Items.Add(wdg3);
                        cmbShortCircuit.Items.Add(wdg2 + "+" + wdg3);
                    }
                }
                else if (cmbSupply.Text == wdg3)
                {
                    if (!string.IsNullOrWhiteSpace(wdg1)) cmbShortCircuit.Items.Add(wdg1);
                    if (!string.IsNullOrWhiteSpace(wdg2)) cmbShortCircuit.Items.Add(wdg2);
                    if (!string.IsNullOrWhiteSpace(wdg3) && wdg3 != "-")
                        cmbShortCircuit.Items.Add(wdg2 + "+" + wdg3);
                }

                if (_transformerTest?.Type == 13)
                {
                    cmbShortCircuit.Items.Add("RE");
                    cmbShortCircuit.SelectedIndex = 0;
                }
                if (cmbShortCircuit.Items.Count > 0)
                    cmbShortCircuit.SelectedIndex = 0;
                //cmbShortCircuit.Text = string.Empty;
                Txtll.Text = _transformerTest.GuaranteedLoadLoss50.ToString();
                Txtnll.Text = _transformerTest.NoLoadLoass.ToString();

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

                // Fill CmbShort with voltage tap(s) for the selected winding
                // VB: DTTParm rated_vol_p1/p2, rated_vol_s1/s2, rated_vol_t1/t2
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
                //CmbShort_SelectedIndexChanged(sender, e)
                _selectedShortCircuit = cmbShortCircuit.Text;

                //Temporary added
                cmbTap.Items.Add(19);
                cmbTap.Items.Add(20);
                CmbTap2.Items.Add(19);
                CmbTap2.Items.Add(20);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbShortCircuit_SelectedIndexChanged", ex);
            }
        }

        private async void LoadAllTransformersAsync()
        {
            try
            {
                var transformers = (await _transformerRepository.GetAllAsync()).ToList();
                cmbTransformer.DataSource = null;
                cmbTransformer.DataSource = transformers;
                cmbTransformer.DisplayMember = nameof(TransformerTest.Make);
                cmbTransformer.ValueMember = nameof(TransformerTest.Id);
                if (cmbTransformer.Items.Count > 0)
                    cmbTransformer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.LoadAllTransformersAsync", ex);
            }
        }

        private async void cmbTransformer_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbLot.DataSource = null;
            cmbSerialNumber.DataSource = null;

            if (cmbTransformer.SelectedValue is not int transformerId) return;

            GlobalState.BulkMainID = transformerId;

            try
            {
                var lots = (await _lotRepository.GetByMainIdAsync(transformerId)).ToList();
                cmbLot.DataSource = lots;
                cmbLot.DisplayMember = nameof(Lot.LotName);
                cmbLot.ValueMember = nameof(Lot.Id);
                if (cmbLot.Items.Count > 0)
                    cmbLot.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbTransformer_SelectedIndexChanged", ex);
            }
        }

        private async void cmbLot_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbSerialNumber.DataSource = null;

            if (cmbLot.SelectedValue is not int lotId) return;

            try
            {
                var items = (await _lotRepository.GetLotTransformersAsync(lotId)).ToList();
                cmbSerialNumber.DataSource = items;
                cmbSerialNumber.DisplayMember = nameof(LotTransformer.SerialNumber);
                cmbSerialNumber.ValueMember = nameof(LotTransformer.SerialNumber);

                if (items.Count > 0)
                {
                    cmbSerialNumber.SelectedIndex = 0;
                    GlobalState.SerialNo1 = items[0].SerialNumber;
                    await InitializeFormDataAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbLot_SelectedIndexChanged", ex);
            }
        }

        private void cmbSerialNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSerialNumber.SelectedValue is not string serialNo || string.IsNullOrWhiteSpace(serialNo))
                return;

            GlobalState.SerialNo1 = serialNo;
        }

        private void FillCoolingCombo()
        {
            if (_transformerTest == null) return;

            // VB mapping:
            //   ratedcap1     → _coolingValue  (resolved from _transformerTest.Cooling, e.g. "ONAN", "AN")
            //   rated_cap1_p  → _transformerTest.KVA          (PrimaryMVA)
            //   rated_cap1_s  → _transformerTest.SecondaryKVA (SecondaryMVA)
            //   rated_cap1_t  → always 0  → skipped
            //   ratedcap2/3/4 → always "" → entire blocks skipped
            string cap1 = _coolingValue.Trim();
            if (string.IsNullOrWhiteSpace(cap1)) return;

            // VarRefSTD check: _refStdValue resolved from _transformerTest.ReferenceStandard
            bool isAnsi = _refStdValue.IndexOf("ANSI", StringComparison.OrdinalIgnoreCase) >= 0;

            void AddIfNew(string val)
            {
                if (!string.IsNullOrWhiteSpace(val) && !cmbCooling.Items.Contains(val))
                    cmbCooling.Items.Add(val);
            }

            // For ANSI: VB splits the capacity string by ":" and adds each part separately.
            // In C# KVA is decimal (no colon), so both ANSI and non-ANSI reduce to the same
            // single-value add. The split is kept for structural correctness.
            void AddCapacity(decimal kva)
            {
                if (kva <= 0) return;
                if (!isAnsi)
                {
                    AddIfNew($"{cap1}/{kva}");
                }
                else
                {
                    // ANSI: split by ":" — decimal has no colon so always one part
                    string[] parts = kva.ToString().Split(':');
                    AddIfNew($"{cap1}/{parts[0].Trim()}");
                    if (parts.Length > 1)
                        AddIfNew($"{cap1}/{parts[1].Trim()}");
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
                    (int)ColumnIndex.t4_7,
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
                var tests = await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID);
                var header = tests.FirstOrDefault(t =>
                    string.Equals(t.TestKey, cmbKey.Text, StringComparison.OrdinalIgnoreCase));

                if (tests == null)
                {
                    ClearFormForNewEntry();
                    await PopulateFromTransformerTestAsync();
                    // comboBox1 = VB ComboBox1: NL/LL selector for dry-type AN
                    if (Drytype) comboBox1.Text = "NL";
                    _intervalFlag = false;
                    return;
                }

                // VB: intervalflag = True (marks that existing data is loaded — governs Save behaviour)
                _intervalFlag = true;

                // Populate specification fields from TransformerTest (source of truth)
                await PopulateFromTransformerTestAsync();

                // Override with test-specific saved values from existing record
                cmbSupply.Text = header.SupplyWinding;
                cmbShortCircuit.Text = header.ShortCircuitWinding;
                // VB: selectedShortCircuit = CmbShort.Text (saved for re-selection after supply change)
                _selectedShortCircuit = header.ShortCircuitWinding;
                cmbTap.Text = header.TapPosition;

                // VB: hsfact from Drheader → CmbHSfact
                CmbHSfact.Text = header.HotSpotFactor.ToString("G");
                // VB: hstr → Txttemp3 (hot-spot rise limit, mapped to TxtCB in C#)
                //TxtCB.Text = header.HotSpotRiseLimit > 0 ? header.HotSpotRiseLimit.ToString("G") : string.Empty; // TxtCB hidden

                // VB: cooler count logic — ChkNoCooler hidden so always use CoolerCount directly
                int coolerCount = header.CoolerCount;
                txtCooler.Text = coolerCount.ToString();

                //chkt4.Checked = header.HasT4Sensor;       // chkt4 hidden
                //ChkPa.Checked = header.UsePowerAnalyzer;  // ChkPa hidden
                //Chk2watt.Checked = header.Use2WattMeter;  // Chk2watt hidden
                //chkWater.Checked = header.HasWaterCooling; // chkWater hidden
                //ChkNoCooler.Checked = header.HasNoCooler; // ChkNoCooler hidden
                chkTestPassed.Checked = header.TestPassed;
                chkAccCriteria.Checked = header.AcceptanceCheck;
                txtAcceptance.Text = header.AcceptanceCriteria ?? string.Empty;

                // comboBox1 = VB ComboBox1: "NL"/"LL" encoded in TestKey for dry-type AN
                if (Drytype)
                    comboBox1.Text = (header.TestKey?.Contains("NL") == true) ? "NL" : "LL";

                if (header.TestDate != default)
                    dtpDate.Value = header.TestDate;

                ApplyColumnVisibility();
                // Cooler inlet/outlet columns apply to oil type only;
                // dry-type AN column set is driven by HideAndSetDryTypeControls (called inside ApplyColumnVisibility)
                if (!Drytype)
                    ApplyCoolerColumnVisibility(coolerCount, header.HasNoCooler);

                //dgTrt.Columns[(int)ColumnIndex.t4_7].Visible = chkt4.Checked;  // chkt4 hidden — column always hidden
                //dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = chkWater.Checked; // chkWater hidden
                //dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = ChkThirdTopOil.Checked; // ChkThirdTopOil hidden
                //dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked; // hidden
                //dgTrt.Columns[(int)ColumnIndex.WI2_52].Visible = chkWater.Checked; // chkWater hidden
                //dgTrt.Columns[(int)ColumnIndex.WO2_53].Visible = chkWater.Checked; // chkWater hidden

                var readings = await _temperatureRiseTestRepository.GetReadingsByTestIdAsync(header.Id);
                var readingList = readings.ToList();
                PopulateGrid(readingList, header);

                // VB: chkTopOil2/chkTopOil3 — ChkExtTopOilRise/ChkThirdTopOil hidden, columns stay hidden
                //bool hasTopOil2 = readingList.Any(r => r.TopOilTemperature2.HasValue && r.TopOilTemperature2 != 0);
                //bool hasTopOil3 = readingList.Any(r => r.TopOilTemperature3.HasValue && r.TopOilTemperature3 != 0);
                //ChkExtTopOilRise.Checked = hasTopOil2;
                //ChkThirdTopOil.Checked = hasTopOil3;
                //dgTrt.Columns[(int)ColumnIndex.TopOil2_13_54].Visible = hasTopOil2;
                //dgTrt.Columns[(int)ColumnIndex.TopOil3_13_55].Visible = hasTopOil3;
                //dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = hasTopOil2 || hasTopOil3;

                // VB: populate CmbWind (panel3) with supply/shortcircuit options for shutdown/downrated
                CmbWind.Items.Clear();
                CmbWind.Items.Add(cmbSupply.Text);
                if (!string.IsNullOrEmpty(cmbShortCircuit.Text) && cmbShortCircuit.Text.Contains("+"))
                {
                    string[] parts = cmbShortCircuit.Text.Split('+');
                    foreach (var p in parts)
                        CmbWind.Items.Add(p.Trim());
                }
                if (!string.IsNullOrEmpty(cmbShortCircuit.Text))
                    CmbWind.Items.Add(cmbShortCircuit.Text);
                if (!string.IsNullOrEmpty(cmbSupply.Text) && !string.IsNullOrEmpty(cmbShortCircuit.Text))
                    CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text);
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

            cmbCooling.Text = _coolingValue;
            cmbRatedCurrent.Text = _transformerTest.PrimaryCurrent.ToString("G");

            Txtnll.Text = _transformerTest.NoLoadLoass ?? string.Empty;
            Txtll.Text = _transformerTest.GuaranteedLoadLoss100.HasValue
                ? _transformerTest.GuaranteedLoadLoss100.Value.ToString("G")
                : string.Empty;
            TxtTotalLoss.Text = "100";

            // PT/CT ratio — stored as master-data IDs, resolve to display string
            if (_transformerTest.PTRatio.HasValue && _transformerTest.PTRatio.Value > 0)
                CmbPTR.Text = await _masterDataService.GetMasterValueById(_transformerTest.PTRatio.Value);
            if (_transformerTest.CTRatio.HasValue && _transformerTest.CTRatio.Value > 0)
                CmbCTR.Text = await _masterDataService.GetMasterValueById(_transformerTest.CTRatio.Value);

            Txtfreq.Text = _transformerTest.Frequency.ToString("G");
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
                row.Cells[(int)ColumnIndex.AVGA_3].Value = r.AverageCurrent.ToString("###.#0");
                row.Cells[(int)ColumnIndex.t1_4].Value = r.Temperature1;
                row.Cells[(int)ColumnIndex.t2_5].Value = r.Temperature2;
                row.Cells[(int)ColumnIndex.t3_6].Value = r.Temperature3;
                row.Cells[(int)ColumnIndex.t4_7].Value = r.Temperature4?.ToString() ?? string.Empty;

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

                row.Cells[(int)ColumnIndex.TOPOil_13].Value = r.TopOilTemperature;
                row.Cells[(int)ColumnIndex.TopOil2_13_54].Value = r.TopOilTemperature2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.TopOil3_13_55].Value = r.TopOilTemperature3?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = r.AverageTopOilTemperature?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value = r.TopOilRise;

                row.Cells[(int)ColumnIndex.OT1_15].Value = r.CoolerOutletTemp1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI1_16].Value = r.CoolerInletTemp2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI2_17].Value = r.CoolerOutletTemp2?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI3_18].Value = r.CoolerInletTemp3?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI4_19].Value = r.CoolerOutletTemp3?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI5_20].Value = r.WaterInletTemp1?.ToString() ?? string.Empty;
                row.Cells[(int)ColumnIndex.WTI6_21].Value = r.WaterOutletTemp1?.ToString() ?? string.Empty;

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
            Txtfreq.Text = _transformerTest?.Frequency.ToString("G") ?? string.Empty;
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
            if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
            if (!_boolFormLoad) return;

            try
            {
                var row = dgTrt2.Rows[e.RowIndex];
                if (!double.TryParse(row.Cells[0].Value?.ToString(), out double inputVal)) return;

                bool isPrimary = IsPrimaryWindingRow(e.RowIndex);
                double result = isPrimary ? inputVal * 6.0 : (inputVal * 0.75) / 2.0;
                row.Cells[1].Value = result.ToString("###0.##0");
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.dgTrt2_CellValueChanged", ex);
            }
        }

        private bool IsPrimaryWindingRow(int rowIndex)
        {
            var (wdg1, _, _) = GetWindingDescriptions();
            return string.Equals(CmbWind.Text, wdg1, StringComparison.OrdinalIgnoreCase);
        }

        private void DgTrt_KeyDown(object sender, KeyEventArgs e) => HandleGridKeyDown(dgTrt, e);
        private void DgTrt2_KeyDown(object sender, KeyEventArgs e) => HandleGridKeyDown(dgTrt2, e);
        private void DgTrt3_KeyDown(object sender, KeyEventArgs e) => HandleGridKeyDown(dgTrt3, e);

        private void HandleGridKeyDown(DataGridView grid, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                DataObject d = grid.GetClipboardContent();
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
                double t4 = chkt4.Checked ? ParseDouble(row.Cells[(int)ColumnIndex.t4_7].Value?.ToString()) : 0;
                double avg = chkt4.Checked ? (t1 + t2 + t3 + t4) / 4.0 : (t1 + t2 + t3) / 3.0;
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

        private void txtCooler_Leave(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCooler.Text, out int count)) count = 1;
            ApplyCoolerColumnVisibility(count, false); // ChkNoCooler hidden — always false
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
                // list.Add -- not initialised in current arch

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
                await SelChannel();

                // Centre and show the channel selection group
                GrpChannelSelect.Location = new Point(
                    (this.Width - GrpChannelSelect.Width) / 2,
                    (this.Height - GrpChannelSelect.Height) / 2);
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
                    var connStr = "Server=HP;Database=TransformerDB;User Id=sa;Password=Ankush1993;TrustServerCertificate=True;MultipleActiveResultSets=True";
                    var ctRepo = new Transformer.Infrastructure.Repositories.TrippingSettingsRepository(
                        new Transformer.Infrastructure.Data.AppDbContext(
                            new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<Transformer.Infrastructure.Data.AppDbContext>()
                                .UseSqlServer(connStr)
                                .Options), _logger);
                    _ctPanel = await ctRepo.GetCTPanelAsync();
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
                pnlStartTime.Visible = false;     // VB: pnlStartTime.Visible = False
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
                    var ptData = (await _masterDataService.GetDropdownValuesAsync("PTRatio")).ToList();
                    var ctData = (await _masterDataService.GetDropdownValuesAsync("CTRatio")).ToList();

                    if (ptData.Any())
                    {
                        CmbPTR.DataSource = ptData;
                        CmbPTR.ValueMember = "Id";
                        CmbPTR.DisplayMember = "Value";
                        CmbPTR.SelectedIndex = 0;
                    }
                    if (ctData.Any())
                    {
                        CmbCTR.DataSource = ctData;
                        CmbCTR.ValueMember = "Id";
                        CmbCTR.DisplayMember = "Value";
                        CmbCTR.SelectedIndex = 0;
                    }

                    // Load reference standards as AutoComplete suggestions for TxtNote4
                    var refData = (await _masterDataService.GetDropdownValuesAsync("ReferenceStandard")).ToList();
                    if (refData.Any())
                    {
                        var ac = new AutoCompleteStringCollection();
                        foreach (var item in refData) ac.Add(item.Value);
                        TxtNote4.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        TxtNote4.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        TxtNote4.AutoCompleteCustomSource = ac;
                    }
                }
                catch { }

                GrpChannelSelect.Visible = false;
                CmbHSfact.Text = "1.3";

                // -- Default data from TransformerTest --
                if (_transformerTest != null)
                {
                    if (_transformerTest.Frequency > 0)
                        Txtfreq.Text = _transformerTest.Frequency.ToString("G");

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
                        cmbRatedCurrent.Text = _transformerTest.PrimaryCurrent.ToString("G");
                }

                // -- Static option lists --
                if (CmbHSfact.Items.Count == 0)
                    CmbHSfact.Items.AddRange(new object[] { "1.3", "1.6", "2.0" });

                if (CmbWType.Items.Count == 0)
                    CmbWType.Items.AddRange(new object[] { "3P4W", "3P3W", "1P2W" });
                if (string.IsNullOrWhiteSpace(CmbWType.Text) && CmbWType.Items.Count > 0)
                    CmbWType.Text = "3P4W";

                if (CmbUnit.Items.Count == 0)
                    CmbUnit.Items.AddRange(new object[] { "Ohms", "mOhms", "ÂµOhms" });
                if (string.IsNullOrWhiteSpace(CmbUnit.Text)) CmbUnit.Text = "Ohms";

                if (cmbUnitTab2.Items.Count == 0)
                    cmbUnitTab2.Items.AddRange(new object[] { "Ohms", "mOhms", "ÂµOhms" });
                if (string.IsNullOrWhiteSpace(cmbUnitTab2.Text)) cmbUnitTab2.Text = "Ohms";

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

                // Populate supply winding combobox from TransformerTest winding descriptions
                // VB: win_descg1/2/3 from DTTParm → TransformerTest.PrimaryOne/PrimaryTwo/PrimaryThree
                foreach (var desc in new[] { _transformerTest?.PrimaryOne, _transformerTest?.PrimaryTwo, _transformerTest?.PrimaryThree })
                {
                    if (!string.IsNullOrWhiteSpace(desc))
                        cmbSupply.Items.Add(desc);
                }
                if (cmbSupply.Items.Count > 0 && Drytype)
                    cmbSupply.SelectedIndex = 0;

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

                CmbWType.Text = "3P4W";
                panel3.Visible = false;
                dgTrt.Columns[(int)ColumnIndex.tAvg_8].ReadOnly = true;
                dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].ReadOnly = true;

                // Load existing TRT header for this serial number
                // VarPrint / BoolFormLoad / ComboFill / cmbKey_SelectedIndexChanged
                // are legacy VB module globals - replaced with repository call
                try
                {
                    var existingTests = await _temperatureRiseTestRepository
                        .GetByTransformerTestIdAsync(GlobalState.BulkMainID);
                    var testList = existingTests.OrderBy(x => x.TestKey).ToList();

                    dgTrt.Columns[dgTrt.ColumnCount - 1].Visible = false;

                    if (testList.Count > 0)
                        cmbKey.Items.Clear();

                    foreach (var test in testList)
                        cmbKey.Items.Add(test.TestKey);

                    _boolFormLoad = true;

                    if (testList.Count > 0)
                    {
                        cmbKey.Visible = true;
                        label19.Visible = true;
                    }
                    else
                    {
                        cmbKey.Visible = false;
                        label19.Visible = false;
                    }

                    // Load header data (totr, mwtr, wlflag, TestPassedCheck, etc.)
                    var header = testList.FirstOrDefault();
                    if (header != null)
                    {
                        if (Drytype)
                            Txttemp1.Text = Convert.ToString(header.WindingRiseLimit);
                        else
                        {
                            Txttemp1.Text = Convert.ToString(header.TopOilRiseLimit);
                            Txttemp2.Text = Convert.ToString(header.WindingRiseLimit);
                        }

                        if (Drytype)
                            comboBox1.Text = (cmbKey.Text?.Contains("NL") == true) ? "NL" : "LL";

                        chkTestPassed.Checked = header.TestPassed;
                        chkAccCriteria.Checked = header.AcceptanceCheck;
                        txtAcceptance.Text = header.AcceptanceCriteria;

                        // VB: DTCTPanel.Rows(0)("ReportEditPageNo") -- not in TblCTPanel entity
                        // Mapped to TemperatureRiseTest.EditPageNumbers
                        if (!header.EditPageNumbers)
                        {
                            header.EditPageNumbers = false;
                            header.StartPageNumber = 1;
                            header.TotalPageNumbers = "";
                            await _temperatureRiseTestRepository.UpdateAsync(header);

                            panel4.Visible = false;
                            pnlEditPageNo2.Visible = false;
                            pnlEditPageNo3.Visible = false;
                            ChkEditPage.Checked = false;
                            chkEditPage2.Checked = false;
                            chkEditPage3.Checked = false;
                        }
                        else
                        {
                            panel4.Visible = true;
                            pnlEditPageNo2.Visible = true;
                            pnlEditPageNo3.Visible = true;

                            ChkEditPage.Checked = true;
                            TxtStartPageNo.Text = header.StartPageNumber > 0
                                ? header.StartPageNumber.ToString() : "4";
                            TxtTotalPageNo.Text = header.TotalPageNumbers ?? "";

                            chkEditPage2.Checked = true;
                            txtStartPageNo2.Text = "5";
                            txtTotalPageNo2.Text = "";

                            chkEditPage3.Checked = true;
                            txtStartPageNo3.Text = "7";
                            txtTotalPageNo3.Text = "";
                        }
                    }
                    else
                    {
                        // No header -- hide edit-page panels by default
                        panel4.Visible = false;
                        pnlEditPageNo2.Visible = false;
                        pnlEditPageNo3.Visible = false;
                        ChkEditPage.Checked = false;
                        chkEditPage2.Checked = false;
                        chkEditPage3.Checked = false;

                        // No existing header - load guaranteed values from TransformerTest
                        // VB: temp_rise_oil/coil from DTTParm → TransformerTest.TempRise/TemperatureWinding
                        try
                        {
                            if (Drytype)
                                comboBox1.Text = "NL";

                            if (_transformerTest != null)
                            {
                                string tempRiseOil = _transformerTest.TempRise ?? "";
                                string tempRiseCoil = _transformerTest.TemperatureWinding ?? "";

                                Txttemp1.Text = tempRiseOil.Contains("/") ? tempRiseOil.Split('/')[0] : tempRiseOil;
                                Txttemp2.Text = tempRiseCoil.Contains("/") ? tempRiseCoil.Split('/')[0] : tempRiseCoil;
                            }
                        }
                        catch { }
                    }
                }
                catch { }

                // â"€â"€ Instrument / Auto settings â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€â"€
                // DtAuto: load active Power Analyser instrument via InstrumentSettingsService
                try
                {
                    var allInstruments = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();
                    _allInstruments = allInstruments;
                    _paInstrument = allInstruments.FirstOrDefault(i => i.InstrumentType == "PA" && i.IsEnabled);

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
                        .GetByTransformerTestIdAsync(GlobalState.BulkMainID);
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
                    bool showSuppVolt = cmbSupply.Text == (_transformerTest.PrimaryOne ?? "")
                                    && _transformerTest.SecondaryVoltage != 0;
                    cmbSuppVolt.Visible = showSuppVolt;
                    // VB: LblSuppVolt.Visible = showSuppVolt — LblSuppVolt not in current designer
                }
                else
                {
                    cmbSuppVolt.Visible = false;
                    // VB: LblSuppVolt.Visible = false — not in current designer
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

                // Select first saved test key here — AFTER all init DB calls — to avoid
                // DbContext concurrency (cmbKey_SelectedIndexChanged also queries the DB).
                if (cmbKey.Visible && cmbKey.Items.Count > 0)
                    cmbKey.SelectedIndex = 0;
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
                list.Add("BtnDelRow1_Click");
                x = 0;
                if (dgTrt.RowCount == 1)
                {
                    MessageBox.Show("First Row Cannot be deleted");
                    return;
                }
                _x = 0;
                {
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
                list.Add("BtnDownRated_Click"); // Added by Rohini on 11 Jan 2018 to maintain the list of events fired in Form
                if (ByPassDownRated)
                {
                    if (MessageBox.Show("The Test Current is less then 10% Rated Current, Press - " + "\r\n" + " YES - To Shut down Directly. " + "\r\n" + " NO - To Downrated.", "TTP", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        BtnShutDown.Visible = true;
                        BtnDownRated.Visible = false;
                        FlagShutdown = true;
                        CmbWind.Items.Clear();
                        CmbWind.Items.Add(cmbSupply.Text);
                        if (cmbShortCircuit.Text.Contains("+"))
                        {
                            string[] varjarry = cmbShortCircuit.Text.Split('+');
                            CmbWind.Items.Add(varjarry[0]);
                            CmbWind.Items.Add(varjarry[1]);
                        }
                        CmbWind.Items.Add(cmbShortCircuit.Text);
                        CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text);
                        // if (DTTParm.Rows[0]["type_trafo"].ToString().Contains("Three")) // commented as DTTParm not in current arch
                        // {
                        //     if (cmbSupply.Text == DTTParm.Rows[0]["win_descg1"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg2"].ToString())
                        //     {
                        //         CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text + "/" + DTTParm.Rows[0]["win_descg3"].ToString());
                        //     }
                        //     else if (cmbSupply.Text == DTTParm.Rows[0]["win_descg1"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg3"].ToString())
                        //     {
                        //         CmbWind.Items.Add(cmbSupply.Text + "/" + DTTParm.Rows[0]["win_descg2"].ToString() + "/" + cmbShortCircuit.Text);
                        //     }
                        //     else if (cmbSupply.Text == DTTParm.Rows[0]["win_descg2"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg3"].ToString())
                        //     {
                        //         CmbWind.Items.Add(DTTParm.Rows[0]["win_descg1"].ToString() + "/" + cmbSupply.Text + "/" + cmbShortCircuit.Text);
                        //     }
                        // }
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
                        else
                        {
                            dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.AVGA_3].Value = "Current reduced to rated current " + Math.Round(decimal.Parse(cmbRatedCurrent.Text), 3).ToString();
                        }
                        dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.Hour_0].Value = dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.Hour_0].Value;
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
                        CmbWind.Items.Clear();
                        CmbWind.Items.Add(cmbSupply.Text);
                        if (cmbShortCircuit.Text.Contains("+"))
                        {
                            string[] varjarry = cmbShortCircuit.Text.Split('+');
                            CmbWind.Items.Add(varjarry[0]);
                            CmbWind.Items.Add(varjarry[1]);
                        }
                        CmbWind.Items.Add(cmbShortCircuit.Text);
                        CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text);
                        // if (DTTParm.Rows[0]["type_trafo"].ToString().Contains("Three")) // commented as DTTParm not in current arch
                        // {
                        //     if (cmbSupply.Text == DTTParm.Rows[0]["win_descg1"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg2"].ToString())
                        //     {
                        //         CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text + "/" + DTTParm.Rows[0]["win_descg3"].ToString());
                        //     }
                        //     else if (cmbSupply.Text == DTTParm.Rows[0]["win_descg1"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg3"].ToString())
                        //     {
                        //         CmbWind.Items.Add(cmbSupply.Text + "/" + DTTParm.Rows[0]["win_descg2"].ToString() + "/" + cmbShortCircuit.Text);
                        //     }
                        //     else if (cmbSupply.Text == DTTParm.Rows[0]["win_descg2"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg3"].ToString())
                        //     {
                        //         CmbWind.Items.Add(DTTParm.Rows[0]["win_descg1"].ToString() + "/" + cmbSupply.Text + "/" + cmbShortCircuit.Text);
                        //     }
                        // }
                    }
                }
                else
                {
                    rowidentifier = "C";
                    FlagShutdown = false;
                    dgTrt.RowCount += 1;
                    dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                    dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.AVGA_3].Value = "Current reduced to rated current " + Math.Round(decimal.Parse(cmbRatedCurrent.Text), 3).ToString();
                    dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.Hour_0].Value = dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.Hour_0].Value;
                    x = dgTrt.RowCount - 1;
                    if (chkauto.Checked)
                    {
                        BtnAcquire1_Click(sender, e);
                    }
                    else
                    {
                        dgTrt.RowCount += 1;
                        dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value = rowidentifier;
                        if (!string.IsNullOrEmpty(dgTrt.Rows[dgTrt.Rows.Count - 2].Cells[(int)ColumnIndex.Hour_0].Value?.ToString()))
                        {
                            TimeSpan hours = new TimeSpan();
                            TimeSpan Interval = new TimeSpan();
                            int hh = int.Parse(dgTrt.Rows[dgTrt.Rows.Count - 2].Cells[(int)ColumnIndex.Hour_0].Value.ToString().Split(':')[0]);
                            int mm = int.Parse(dgTrt.Rows[dgTrt.Rows.Count - 2].Cells[(int)ColumnIndex.Hour_0].Value.ToString().Split(':')[1]);
                            hours = TimeSpan.Parse(hh.ToString() + ":" + mm.ToString() + ":00.00");
                            Interval = TimeSpan.FromMinutes(double.Parse(txtival.Text));
                            hours = hours.Add(Interval);
                            dgTrt.Rows[dgTrt.Rows.Count - 1].Cells[(int)ColumnIndex.Hour_0].Value = hours.Hours.ToString() + ":" + hours.Minutes.ToString("00");
                        }
                    }
                    BtnShutDown.Visible = true;
                    BtnDownRated.Visible = false;
                    CmbWind.Items.Clear();
                    CmbWind.Items.Add(cmbSupply.Text);
                    if (cmbShortCircuit.Text.Contains("+"))
                    {
                        string[] varjarry = cmbShortCircuit.Text.Split('+');
                        CmbWind.Items.Add(varjarry[0]);
                        CmbWind.Items.Add(varjarry[1]);
                    }
                    CmbWind.Items.Add(cmbShortCircuit.Text);
                    CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text);
                    // if (DTTParm.Rows[0]["type_trafo"].ToString().Contains("Three")) // commented as DTTParm not in current arch
                    // {
                    //     if (cmbSupply.Text == DTTParm.Rows[0]["win_descg1"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg2"].ToString())
                    //     {
                    //         CmbWind.Items.Add(cmbSupply.Text + "/" + cmbShortCircuit.Text + "/" + DTTParm.Rows[0]["win_descg3"].ToString());
                    //     }
                    //     else if (cmbSupply.Text == DTTParm.Rows[0]["win_descg1"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg3"].ToString())
                    //     {
                    //         CmbWind.Items.Add(cmbSupply.Text + "/" + DTTParm.Rows[0]["win_descg2"].ToString() + "/" + cmbShortCircuit.Text);
                    //     }
                    //     else if (cmbSupply.Text == DTTParm.Rows[0]["win_descg2"].ToString() && cmbShortCircuit.Text == DTTParm.Rows[0]["win_descg3"].ToString())
                    //     {
                    //         CmbWind.Items.Add(DTTParm.Rows[0]["win_descg1"].ToString() + "/" + cmbSupply.Text + "/" + cmbShortCircuit.Text);
                    //     }
                    // }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // Module1.WriteLog(ex, Module1.FrmName); // Added by neha on 26042018 for Maintaining Exception Log File - commented as Module1 not in current arch
            }
        }

        private void BtnShutDown_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnShutDown_Click"); // Added by Rohini on 11 Jan 2018 to maintain the list of events fired in Form
                if (TrafoType == "13") // Added by neha on 27.03.2018 Just Replaced DtOrder to DTTOrder
                {
                    CmbWind.Items.Clear();
                    CmbWind.Items.Add(cmbSupply.Text);
                }
                panel3.Visible = true;
                Opt2.Checked = true; // By Default Phase 2 Required Check while Shutdown, Added on 2 - Sept - 2021, BBL Demostration Point
                rowidentifier = "D";
                Timer1.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // Module1.WriteLog(ex, Module1.FrmName); // Added by neha on 26042018 for Maintaining Exception Log File - commented as Module1 not in current arch
            }
        }

        private void BtnProcedure_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnProcedure_Click"); // Added by Rohini on 11 Jan 2018 to maintain the list of events fired in Form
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

        private void BtnOk_Click(object sender, EventArgs e)
        {
            // Excel import workflow OK — handled by BtnBrowse1_Click caller.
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
                BtnFODetails.Visible = true;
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
            CmbWType.Text = Chk2watt.Checked ? "3P3W" : "3P4W";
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

        #endregion

        #region Tab navigation

        private void SSTab1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                switch (SSTab1.SelectedIndex)
                {
                    case 1:
                        InitializeDgTrt2ColumnHeaders();
                        break;
                    case 2:
                        EnsureDgTrt3Columns();
                        CalculateTemperatureDetermination();
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.SSTab1_SelectedIndexChanged", ex);
            }
        }

        #endregion

        #region Tab 2 — Resistance Extrapolation (trt-s2)

        private void InitializeDgTrt2ColumnHeaders()
        {
            // Column61="Min.", Column62="Sec.", Column63=R_measured, Column64=R_extrapolated
            if (dgTrt2.Columns.Count >= 4)
            {
                dgTrt2.Columns[0].HeaderText = "Time";
                dgTrt2.Columns[1].HeaderText = "Sec.";
                dgTrt2.Columns[2].HeaderText = "R Measured (Ω)";
                dgTrt2.Columns[3].HeaderText = "R Extrapolated (Ω)";
            }
        }

        private void BtnAddRow2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgTrt2.Rows.Count > 1)
                {
                    var prevRow = dgTrt2.Rows[dgTrt2.Rows.Count - 2];
                    string prevTime = prevRow.Cells[0].Value?.ToString() ?? string.Empty;
                    string prevSec = prevRow.Cells[1].Value?.ToString() ?? "0";

                    if (!string.IsNullOrWhiteSpace(prevTime))
                    {
                        // Increment elapsed seconds by 30 (fixed cooling-curve interval)
                        double elapsed = ParseDouble(prevSec) + 30;
                        int newIdx = dgTrt2.Rows.Add();
                        var ts = TimeSpan.FromSeconds(elapsed);
                        dgTrt2.Rows[newIdx].Cells[0].Value = $"{(int)ts.TotalMinutes}:{ts.Seconds:00}";
                        dgTrt2.Rows[newIdx].Cells[1].Value = elapsed.ToString("0");
                        return;
                    }
                }

                // First row
                int idx = dgTrt2.Rows.Add();
                dgTrt2.Rows[idx].Cells[0].Value = "0:00";
                dgTrt2.Rows[idx].Cells[1].Value = "0";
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
                int n = 0;
                double xa = 0, ya = 0, xy = 0, xsa = 0, xsya = 0, xca = 0, xfa = 0;

                // Accumulate sums for quadratic regression R = a + b*t + c*t²
                for (int i = _exRow; i < dgTrt2.Rows.Count; i++)
                {
                    if (dgTrt2.Rows[i].IsNewRow) break;
                    double t = ParseDouble(dgTrt2.Rows[i].Cells[1].Value?.ToString()); // elapsed sec
                    double y = ParseDouble(dgTrt2.Rows[i].Cells[2].Value?.ToString()); // measured R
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

                double d2 = (n * (xy * xfa - xsya * xca))
                          - (xa * (ya * xfa - xsya * xa))
                          + (xsa * (ya * xca - xy * xa));

                double d3 = (n * (xsa * xsya - xca * xy))
                          - (xa * (xa * xsya - xca * ya))
                          + (xsa * (xa * xy - xsa * ya));

                double a = d1 / d;   // R₀ intercept
                double b = d2 / d;
                double c = d3 / d;

                _r0 = a;
                TxtR0.Text = _r0.ToString("0.000000");

                // Write extrapolated values to column 3
                for (int j = 0; j < dgTrt2.Rows.Count; j++)
                {
                    if (dgTrt2.Rows[j].IsNewRow) break;
                    double t = ParseDouble(dgTrt2.Rows[j].Cells[1].Value?.ToString());
                    double rEx = a + b * t + c * t * t;
                    dgTrt2.Rows[j].Cells[3].Value = rEx.ToString("0.000000");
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
                // Re-plot with current grid data (without re-running regression)
                if (_r0 == 0)
                {
                    BtnExtraPolate_Click(sender, e);
                    return;
                }

                chart1.Series.Clear();
                var measured = new System.Windows.Forms.DataVisualization.Charting.Series("Measured")
                {
                    ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point,
                    Color = Color.Blue,
                };

                for (int i = 0; i < dgTrt2.Rows.Count; i++)
                {
                    if (dgTrt2.Rows[i].IsNewRow) break;
                    double t = ParseDouble(dgTrt2.Rows[i].Cells[1].Value?.ToString());
                    double y = ParseDouble(dgTrt2.Rows[i].Cells[2].Value?.ToString());
                    if (y > 0) measured.Points.AddXY(t, y);

                    double rEx = ParseDouble(dgTrt2.Rows[i].Cells[3].Value?.ToString());
                    if (rEx > 0)
                    {
                        if (!chart1.Series.IsUniqueName("Extrapolated"))
                        {
                            chart1.Series.Add(new System.Windows.Forms.DataVisualization.Charting.Series("Extrapolated")
                            {
                                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line,
                                Color = Color.Red,
                            });
                        }
                        chart1.Series["Extrapolated"].Points.AddXY(t, rEx);
                    }
                }
                chart1.Series.Add(measured);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnGraph2_Click", ex);
            }
        }

        private async void BtnSave2_Click(object sender, EventArgs e)
        {
            try
            {
                string testKey = cmbKey.Text.Trim();
                var tests = await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID);
                var header = tests.FirstOrDefault(t =>
                    string.Equals(t.TestKey, testKey, StringComparison.OrdinalIgnoreCase));

                if (header == null)
                {
                    MessageBox.Show("Save Tab 1 data first.", "No Test Key",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string winding = cmbWinding.Text.Trim();
                string phase = cmbPhase.Text.Trim();

                await _temperatureRiseTestRepository.DeleteResistanceMeasurementAsync(header.Id, winding, phase);

                var rm = new ResistanceMeasurement
                {
                    TemperatureRiseTestId = header.Id,
                    Winding = winding,
                    Phase = phase,
                    R0Value = (decimal)_r0,
                    ResistanceInterval = "30",
                    MeasurementType = "TRT",
                };
                await _temperatureRiseTestRepository.AddResistanceMeasurementAsync(rm);

                foreach (DataGridViewRow row in dgTrt2.Rows)
                {
                    if (row.IsNewRow) continue;
                    var reading = new ResistanceMeasurementReading
                    {
                        ResistanceMeasurementId = rm.Id,
                        ReadingTime = row.Cells[0].Value?.ToString() ?? string.Empty,
                        Temperature = (decimal)ParseDouble(row.Cells[1].Value?.ToString()), // elapsed sec
                        ResistanceValue = (decimal)ParseDouble(row.Cells[2].Value?.ToString()),
                        Remarks = row.Cells[3].Value?.ToString() ?? string.Empty,      // extrapolated
                    };
                    await _temperatureRiseTestRepository.AddResistanceMeasurementReadingAsync(reading);
                }

                MessageBox.Show("Resistance extrapolation saved.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnSave2_Click", ex);
                MessageBox.Show($"Save failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnBack2_Click(object sender, EventArgs e)
        {
            try
            {
                if (BtnSave2.Enabled && dgTrt2.Rows.Count > 1)
                {
                    var result = MessageBox.Show("Save resistance extrapolation before going back?", "Save?",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                        BtnSave2_Click(sender, e);
                }
                SSTab1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                SSTab1.SelectedIndex = 0;
                _logger.LogError("TemperatureRiseTestForm.BtnBack2_Click", ex);
            }
        }

        private void BtnPrint2_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Print Tab 2 report — wire to ReportViewer.",
                    "Not Implemented", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnPrint2_Click", ex);
            }
        }

        private async void cmbWinding_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_boolFormLoad) return;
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
                await LoadTab2DataAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.cmbPhase_SelectedIndexChanged", ex);
            }
        }

        private async Task LoadTab2DataAsync()
        {
            string testKey = cmbKey.Text.Trim();
            if (string.IsNullOrWhiteSpace(testKey)) return;

            var tests = await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID);
            var header = tests.FirstOrDefault(t =>
                string.Equals(t.TestKey, testKey, StringComparison.OrdinalIgnoreCase));
            if (header == null) return;

            string winding = cmbWinding.Text.Trim();
            string phase = cmbPhase.Text.Trim();

            var rm = await _temperatureRiseTestRepository.GetResistanceMeasurementAsync(header.Id, winding, phase);
            dgTrt2.Rows.Clear();
            _r0 = 0;
            TxtR0.Text = string.Empty;

            if (rm == null) return;

            _r0 = (double)rm.R0Value;
            TxtR0.Text = _r0.ToString("0.000000");

            foreach (var r in rm.Readings.OrderBy(x => x.Id))
            {
                int idx = dgTrt2.Rows.Add();
                dgTrt2.Rows[idx].Cells[0].Value = r.ReadingTime;
                dgTrt2.Rows[idx].Cells[1].Value = r.Temperature.ToString("0");
                dgTrt2.Rows[idx].Cells[2].Value = r.ResistanceValue.ToString("0.000000");
                dgTrt2.Rows[idx].Cells[3].Value = r.Remarks;
            }
        }

        private void BtnStartTimeOk_Click(object sender, EventArgs e)
        {
            try
            {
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
                double elapsed = (DateTime.Now - _acquireStartTime2).TotalSeconds;
                var ts = TimeSpan.FromSeconds(elapsed);

                int idx = dgTrt2.Rows.Add();
                dgTrt2.Rows[idx].Cells[0].Value = $"{(int)ts.TotalMinutes}:{ts.Seconds:00}";
                dgTrt2.Rows[idx].Cells[1].Value = elapsed.ToString("0");
                // Col 2 (R measured) is left blank for manual entry or future instrument read
                // dgTrt2.Rows[idx].Cells[2].Value = ReadResistanceMeter();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.Timer2_Tick", ex);
            }
        }

        #endregion

        #region Tab 2 — Missing Events

        private void BtnResetGraph2_Click(object sender, EventArgs e)
        {
            try
            {
                chart1.Series.Clear();
                _r0 = 0;
                TxtR0.Text = string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnResetGraph2_Click", ex);
            }
        }

        private void BtnLog2_Click(object sender, EventArgs e)
        {
            BtnSave2_Click(sender, e);
        }

        private void BtnAcquire2_Click(object sender, EventArgs e)
        {
            try
            {
                if (_flagAcquire2)
                {
                    // Stop ongoing acquisition
                    Timer2.Enabled = false;
                    _flagAcquire2 = false;
                    BtnAcquire2.Text = "Acquire";
                    BtnLog2.Enabled = true;
                    return;
                }

                // Show start-time selection panel
                pnlStartTime.Location = new Point(
                    (SSTab1.Width - pnlStartTime.Width) / 2,
                    (SSTab1.Height - pnlStartTime.Height) / 2);
                pnlStartTime.BringToFront();
                pnlStartTime.Visible = true;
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
                list.Add("BtnChange_Click");

                if (_r0 <= 0)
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

                cmbWinding.Enabled = true;
                cmbPhase.Enabled = true;
                Txtres.ReadOnly = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnChange_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void DgTrt2_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            BtnSave2.Enabled = dgTrt2.Rows.Count > 1;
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
                list.Add("BtnOkAutoWind_Click");

                var reInstrument = _allInstruments
                    .FirstOrDefault(i => i.InstrumentType == "RE" && i.IsEnabled);

                if (reInstrument != null)
                {
                    int instid = reInstrument.Id;
                    switch (instid)
                    {
                        case 30:
                        case 43: // Raytech
                            if (RES == null)
                                RES = new ResistanceMeter(Con);
                            RES.senddata(cmbWinding.Text.Split('/').Length > 2 ? "REMOTE2" : "REMOTE1");
                            Thread.Sleep(1500);
                            RES.senddata("Current", CmbCurrent.Text);
                            Thread.Sleep(1500);
                            RES.senddata("START");
                            Thread.Sleep(1500);
                            ResStarted = true;
                            break;

                        case 22:
                            RES = new ResistanceMeter(Con);
                            RES.senddata("ACK");
                            Thread.Sleep(200);
                            RES.senddata(CmbCurrent.Text);
                            Thread.Sleep(200);
                            RES.senddata("START");
                            ResStarted = true;
                            break;

                        case 34:
                            if (RES == null)
                                RES = new ResistanceMeter(Con);
                            RES.senddata("SET_RANGE", $"{CmbCurrent.Text}-{CmbResCh1.Text}");
                            ResStarted = true;
                            break;

                        case 53:
                            string wdg1 = _transformerTest?.PrimaryOne ?? string.Empty;
                            string wdg2 = _transformerTest?.SecondaryOne ?? string.Empty;
                            string wdg3 = _transformerTest?.SecondaryTwo ?? string.Empty;

                            if (cmbWinding.Text.Contains("/"))
                            {
                                if (cmbHVConnection.Text == "") cmbHVConnection.DroppedDown = true;
                                else if (cmbLVConnection.Text == "") cmbLVConnection.DroppedDown = true;

                                if (cmbWinding.Text == wdg1 + "/" + wdg2 || cmbWinding.Text == wdg1 + "/" + wdg3)
                                {
                                    string lvtv = cmbWinding.Text.Trim().Split('/')[1] == wdg2 ? "LV" : "TV";
                                    string connP = (_transformerTest?.lblPrim ?? string.Empty).ToLower();
                                    string connS = (lvtv == "LV"
                                        ? _transformerTest?.lblSecondary
                                        : string.Empty).ToLower();

                                    string ynMode;
                                    if (connP.Contains("delta") && connS.Contains("star"))
                                        ynMode = cmbLVConnection.Text == "Ph - Ph" ? "PhPh" : "PhNe";
                                    else if (connP.Contains("star") && connS.Contains("delta"))
                                        ynMode = cmbHVConnection.Text == "Ph - Ph" ? "PhPh" : "PhNe";
                                    else if (connP.Contains("delta") && connS.Contains("delta"))
                                        ynMode = cmbHVConnection.Text == "Ph - Ph" ? "PhPh" : "PhNe";
                                    else
                                        ynMode = cmbLVConnection.Text == "Ph - Ph" ? "PhPh" : "PhNe";

                                    RES.senddata("Res:Set:YNMode " + ynMode);
                                    RES.senddata("Res:Set:Current HV," + CmbResCh1.Text.Trim());

                                    if (lvtv == "LV")
                                    {
                                        RES.senddata("Res:Set:Current LV," + CmbResCH2.Text.Trim());
                                        RES.senddata("Res:Set:Winding:Select HV-LV");
                                    }
                                    else
                                    {
                                        RES.senddata("Res:Set:Current TV," + CmbResCH2.Text.Trim());
                                        RES.senddata("Res:Set:Winding:Select HV-TV");
                                    }

                                    RES.senddata("RemoteToLocal");
                                    RES.senddata("Meas:Continue");
                                }
                            }
                            else
                            {
                                string hvlvtv =
                                    cmbWinding.Text == wdg1 ? "HV" :
                                    cmbWinding.Text == wdg2 ? "LV" :
                                    cmbWinding.Text == wdg3 ? "TV" : "";

                                if (hvlvtv == "HV")
                                {
                                    RES.senddata("Res:Set:Winding:Select HV-LV");
                                    RES.senddata("Res:Set:Current HV," + CmbResCh1.Text.Trim());
                                    RES.senddata("Res:Set:YNMode " + (cmbHVConnection.Text == "Ph - Ph" ? "PhPh" : "PhNe"));
                                }
                                else if (hvlvtv == "LV")
                                {
                                    RES.senddata("Res:Set:Winding:Select HV-LV");
                                    RES.senddata("Res:Set:Current LV," + CmbResCH2.Text.Trim());
                                    RES.senddata("Res:Set:YNMode " + (cmbLVConnection.Text == "Ph - Ph" ? "PhPh" : "PhNe"));
                                }
                                else if (hvlvtv == "TV")
                                {
                                    RES.senddata("Res:Set:Winding:Select HV-TV");
                                    RES.senddata("Res:Set:Current TV," + CmbResCH2.Text.Trim());
                                    RES.senddata("Res:Set:YNMode " + (cmbLVConnection.Text == "Ph - Ph" ? "PhPh" : "PhNe"));
                                }

                                RES.senddata("RemoteToLocal");
                                RES.senddata("Meas:Continue");
                            }
                            index = 1;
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
                    .FirstOrDefault(i => i.InstrumentType == "RE" && i.IsEnabled);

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

        private async void CalculateTemperatureDetermination()
        {
            try
            {
                EnsureDgTrt3Columns();
                dgTrt3.Rows.Clear();

                string testKey = cmbKey.Text.Trim();
                var tests = await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID);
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

                // Otherwise calculate from R₀ values stored in ResistanceMeasurement
                double K = GetMetalConstant();
                double avgAmbient = GetAverageAmbientTemperature();
                double limit = ParseDouble(Txttemp2.Text);

                var (wdg1, wdg2, wdg3) = GetWindingDescriptions();
                var windingLabels = new List<string> { wdg1, wdg2 };
                if (!string.IsNullOrWhiteSpace(wdg3)) windingLabels.Add(wdg3);

                foreach (string winding in windingLabels)
                {
                    if (string.IsNullOrWhiteSpace(winding)) continue;

                    // Get R₀ from saved Tab 2 data — try phases in order
                    ResistanceMeasurement? rm = null;
                    foreach (string ph in new[] { "Phase 1", "Phase 2", "Phase 3", "R", "Y", "B" })
                    {
                        rm = await _temperatureRiseTestRepository.GetResistanceMeasurementAsync(header.Id, winding, ph);
                        if (rm != null && rm.R0Value != 0) break;
                    }

                    if (rm == null || rm.R0Value == 0) continue;

                    double r0 = (double)rm.R0Value;
                    var (rCold, thetaCold) = await GetColdResistanceAsync(winding);
                    if (rCold == 0) continue;

                    double thetaHot = (r0 / rCold) * (thetaCold + K) - K;
                    double thetaRise = thetaHot - avgAmbient;
                    bool pass = thetaRise <= limit;

                    int rowIdx = dgTrt3.Rows.Add();
                    dgTrt3.Rows[rowIdx].Cells[0].Value = winding;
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

        private async Task<(double rCold, double thetaCold)> GetColdResistanceAsync(string windingLabel)
        {
            try
            {
                // TODO: query WindingResistanceTest for this transformer + winding
                // var record = await _windingResistanceRepository
                //     .GetByTransformerAndWindingAsync(GlobalState.BulkMainID, windingLabel);
                // if (record != null)
                //     return ((double)record.AverageResistance, (double)record.MeasuredTemperature);
                return (0, 25.0);
            }
            catch
            {
                return (0, 25.0);
            }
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
                string testKey = cmbKey.Text.Trim();
                var tests = await _temperatureRiseTestRepository.GetByTransformerTestIdAsync(GlobalState.BulkMainID);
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
                if (dgTrt3.Rows.Count > 0)
                {
                    var result = MessageBox.Show("Save temperature determination before going back?", "Save?",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                        BtnSave3_Click(sender, e);
                }
                SSTab1.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                SSTab1.SelectedIndex = 1;
                _logger.LogError("TemperatureRiseTestForm.BtnBack3_Click", ex);
            }
        }

        private void BtnPrint3_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Print Tab 3 report — wire to ReportViewer.",
                    "Not Implemented", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnPrint3_Click", ex);
            }
        }

        #endregion

        private void BtnShowRatedP_Click(object sender, EventArgs e)
        {
            try
            {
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
    }
}

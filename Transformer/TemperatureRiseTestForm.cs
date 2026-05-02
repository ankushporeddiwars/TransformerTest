using Communication;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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
        private readonly ITransformerRepository _transformerRepository;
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
        private int[] _intTemp;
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
        private System.Data.DataTable _dtAuto;
        private bool _tabLoaded = false;
        private string _decimalPlaces = "";
        private bool _gradientCorrAtLesserGreaterIavg = false;
        private bool FlagAcquire = false;
        private int counter = 0;
        private System.Windows.Forms.Timer Timer1 = new System.Windows.Forms.Timer();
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
        private ArrayList list;
        private string rowidentifier;
        private bool FlagNew = false;
        private bool flagNew = false;
        private bool Drytype = false;
        private bool FlagShutdown = false;
        private string TrafoType = "";

        private IEnumerable<Dropdown> CTData;
        private IEnumerable<Dropdown> PTData;
        #endregion

        #region Constructor
        public TemperatureRiseTestForm(
            ITemperatureRiseTestRepository temperatureRiseTestRepository,
            ITransformerRepository transformerRepository,
            MasterDataService masterDataService,
            InstrumentSettingsService instrumentSettingsService,
            ITblChanelRepository chanelRepository,
            ILogger logger)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _temperatureRiseTestRepository = temperatureRiseTestRepository;
            _transformerRepository = transformerRepository;
            _masterDataService = masterDataService;
            _instrumentSettingsService = instrumentSettingsService;
            _chanelRepository = chanelRepository;
            _logger = logger;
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
        #endregion

        #region Helper Methods
        private void DefineRecord()
        {
            // Implementation for defining records
        }

        private void Alignment_Sequence(Form form, Label title, GroupBox main, Panel btnPanel)
        {
            // Implementation for control alignment
        }
        #endregion

        #region Button Click
        private void BtnBack1_Click(object sender, EventArgs e)
        {
            try
            {
                if (isEdit)
                {
                    // In C#, we use MessageBox.Show with MessageBoxButtons and MessageBoxIcon
                    if (MessageBox.Show("Please save the test again before leaving.", "TTP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    {
                        this.Visible = false;
                        this.Hide();
                        this.Close();

                        // Note: In C#, you must instantiate the form. 
                        // If FrmTVTest1 is a fresh form:
                        this.Close();
                    }
                    return; // Equivalent to Exit Sub
                }

                // Safety check: Ensure list has items before accessing index -1
                string lastEvent = (list.Count > 0) ? list[list.Count - 1].ToString() : "";

                if (lastEvent != "Save" && lastEvent != "FrmLoad")
                {
                    if (BtnSave1.Enabled)
                    {
                        if (MessageBox.Show("Do you want to save Data?", "TTP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            BtnSave1_Click(sender, e);

                            // Check boolean flag
                            if (isError)
                            {
                                return; // Exit Sub
                            }
                        }
                    }
                }

                this.Visible = false;
                this.Hide();
                this.Close();

                // Null check for 'pa' object
                //if (pa != null)
                //{
                //    // Assuming MSComm1 is a public property of 'pa'
                //    if (pa.MSComm1 != null)
                //    {
                //        pa.MSComm1.Dispose();
                //    }
                //    pa = null;
                //}

                // Show the Main Test Form
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnBack1_Click", ex);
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
                Chkwti.Checked = false;
                ChkMB.Checked = false;
                ChkFactor.Checked = false;
                ChkCB.Checked = false;
                ChkCooler.Checked = false;
                chkauto.Checked = false;
                ChkPa.Checked = false;
                chkt4.Checked = false;
                ChkNoCooler.Checked = false;
                ChkFiber.Checked = false;
                chkWater.Checked = false;
                ChkExtTopOilRise.Checked = false;
                ChkThirdTopOil.Checked = false;

                // Map values from Module1 DataTables
                //if (Module1.DTTParm.Rows.Count > 0)
                // {
                Txtfreq.Text = "Need to Setup DB Call"; //Convert.ToString(Module1.DTTParm.Rows[0]["freq"]);
                                                        // }

                txtival.Text = "30";
                TxtRadiators.Text = "";
                TxtFans.Text = "";
                txtCooler.Text = "";
                txtCooler.Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnNew1_Click", ex);
            }
        }
        private void BtnSave1_Click(object sender, EventArgs e)
        {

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
                string instName = _dtAuto?.Rows.Count > 0
                    ? _dtAuto.Rows[0]["instname"]?.ToString() ?? string.Empty
                    : string.Empty;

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

                // DTSettings -- GetDataTable not in current arch; use InstrumentSettingsService
                var instrumentSettings = _masterDataService != null
                    ? System.Threading.Tasks.Task.Run(() =>
                        new Applications.Services.InstrumentSettingsService(
                            null!).GetAllInstrumentSettingsAsync()).GetAwaiter().GetResult()
                    : null;

                // DtAuto -- VB module-level DataTable; mapped to _dtAuto field
                if (_dtAuto != null && _dtAuto.Rows.Count > 0)
                {
                    string port = _dtAuto.Rows[0]["port"]?.ToString() ?? string.Empty;
                    string instName = _dtAuto.Rows[0]["instname"]?.ToString() ?? string.Empty;
                    string instId = _dtAuto.Rows[0]["id"]?.ToString() ?? string.Empty;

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
                            tempScan = new Communication.TempScanRadix(port, con2);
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

                // Show/hide AvgTopOil column based on checkboxes
                if (ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked)
                    dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = true;
                else
                    dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.BtnAcquire1_Click", ex);
                MessageBox.Show(ex.Message);
            }
        }

        // ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ Extracted helper: configure Power Analyser / Serial port by instrument name ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬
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

        // ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ selchannel: populate channel comboboxes from chanel table ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬
        // VB: DTTParm -- transformer parameter DataTable; mapped to _dtAuto field
        // Channels CH10ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œCH15 commented out per requirement (only up to CH9 used)
        private async Task SelChannel()
        {
            try
            {
                string ratedCap1 = _dtAuto?.Rows.Count > 0
                    ? _dtAuto.Rows[0]["ratedcap1"]?.ToString() ?? string.Empty
                    : string.Empty;
                string ratedCap2 = _dtAuto?.Rows.Count > 0
                    ? _dtAuto.Rows[0]["ratedcap2"]?.ToString() ?? string.Empty
                    : string.Empty;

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
                            // NLL: CH1ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œCH3 + CH13 (ordinal columns 0ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ3)
                            Cmbch1.Text = row.CH1 ?? string.Empty;
                            Cmbch2.Text = row.CH2 ?? string.Empty;
                            Cmbch3.Text = row.CH3 ?? string.Empty;
                            // Cmbch13.Text = row.CH13 ?? string.Empty;
                        }
                        else if (testKey == "LL")
                        {
                            // LL: CH1ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œCH4 + CH6 (ordinal columns 0ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã…â€œ5)
                            Cmbch1.Text = row.CH1 ?? string.Empty;
                            Cmbch2.Text = row.CH2 ?? string.Empty;
                            Cmbch3.Text = row.CH3 ?? string.Empty;
                            // Cmbch13.Text = row.CH13 ?? string.Empty;
                            Cmbch4.Text = row.CH4 ?? string.Empty;
                            Cmbch6.Text = row.CH6 ?? string.Empty;
                        }
                    }
                }
                else
                {
                    // Default: test is null or empty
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
                        // Cmbch13.Text = row.CH13 ?? string.Empty;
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

                // Trigger temperature scan (skip for Radix/Massibus RS-485)
                if (_tempId != 9 && _tempId != 52)
                    tempScan?.tempscan();

                Thread.Sleep(250);

                string strcon = UtilityClass.GetConfig("ConnectionString");
                var con1 = new Microsoft.Data.SqlClient.SqlConnection(strcon);

                string instName = _dtAuto?.Rows.Count > 0
                    ? _dtAuto.Rows[0]["instname"]?.ToString() ?? string.Empty
                    : string.Empty;

                // ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ Power / Veer data acquisition ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬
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

                        int instId = _dtAuto.Rows.Count > 0
                            ? Convert.ToInt32(_dtAuto.Rows[0]["instid"])
                            : 0;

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
                    // if (pa == null) pa = new PowerAnalyser(con1);
                    Application.DoEvents();
                    // pa.GetData();
                    Application.DoEvents();
                    // C1 = double.Parse(pa.C1); C2 = double.Parse(pa.C2); C3 = double.Parse(pa.C3);
                    // if (RatingUnit == "MVA") { V1=double.Parse(pa.V1)/1000; ... W1=double.Parse(pa.W1)/1000; ... }
                    // else { V1=double.Parse(pa.V1); ... W1=double.Parse(pa.W1); ... }
                    // pa.disconnect(); pa = null;
                }

                GetDataCnt = 0;

                // ptr_ctr_pa from TblCTPanel
                bool PTCT = _ctPanel?.PtrCtrPA == 1;

                // ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ Temperature channel acquisition ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬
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
                        // ChannelTemperature -- not in current arch; reads from scanner table via ScannerService
                        // VarCh1  = ChannelTemperature(_dtChannel.Rows[0]["CH1"]);
                        // VarCh2  = ChannelTemperature(_dtChannel.Rows[0]["CH1"]);  // VB: CH1 repeated
                        // VarCh3  = ChannelTemperature(_dtChannel.Rows[0]["CH2"]);
                        // VarCh4  = ChannelTemperature(_dtChannel.Rows[0]["CH3"]);
                        // VarCh5  = ChannelTemperature(_dtChannel.Rows[0]["CH4"]);
                        // VarCh6  = ChannelTemperature(_dtChannel.Rows[0]["CH5"]);
                        // VarCh7  = ChannelTemperature(_dtChannel.Rows[0]["CH6"]);
                        // VarCh8  = ChannelTemperature(_dtChannel.Rows[0]["CH7"]);
                        // VarCh9  = ChannelTemperature(_dtChannel.Rows[0]["CH8"]);
                        // VarCh10 = ChannelTemperature(_dtChannel.Rows[0]["CH9"]);
                        // VarCh11 = ChannelTemperature(_dtChannel.Rows[0]["CH10"]);
                        // VarCh12 = ChannelTemperature(_dtChannel.Rows[0]["CH11"]);
                        // VarCh13 = ChannelTemperature(_dtChannel.Rows[0]["CH13"]);
                        // VarCh14 = ChannelTemperature(_dtChannel.Rows[0]["CH14"]);
                        // VarCh15 = ChannelTemperature(_dtChannel.Rows[0]["CH15"]);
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

                // ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ Populate grid row ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬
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
                DgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.t3_6, row));

                if (Drytype)
                {
                    if (CmbWind.Text == "NL")
                    {
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOil_13].Value = double.Parse(VarCh4).ToString("0.00");
                        DgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.TOPOil_13, row));
                    }
                    else if (CmbWind.Text == "LL")
                    {
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.IL1_9].Value = double.Parse(VarCh4).ToString("0.00");
                        DgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.IL1_9, row));
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.IO1_10].Value = double.Parse(VarCh5).ToString("0.00");
                        DgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.IO1_10, row));
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.IL2_11].Value = double.Parse(VarCh6).ToString("0.00");
                        DgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.IL2_11, row));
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

                    dgTrt.Rows[row].Cells[(int)ColumnIndex.tAvg_8].Value = chkt4.Checked
                        ? ((t1 + t2 + t3 + t4) / 4).ToString("#0.#0")
                        : ((t1 + t2 + t3) / 3).ToString("#0.#0");

                    double topOil = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString(), out var _to) ? _to : 0;
                    double topOil2 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.TopOil2_13_54].Value?.ToString(), out var _to2) ? _to2 : 0;
                    double topOil3 = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.TopOil3_13_55].Value?.ToString(), out var _to3) ? _to3 : 0;
                    double tAvg = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.tAvg_8].Value?.ToString(), out var _ta) ? _ta : 0;

                    if (ChkExtTopOilRise.Checked && ChkThirdTopOil.Checked)
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = ((topOil + topOil2 + topOil3) / 3).ToString("###0.#0");
                    else if (ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked)
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = ((topOil + topOil2) / 2).ToString("###0.#0");
                    else if (!ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked)
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value = topOil.ToString("###0.#0");
                    else
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOILRISE_14].Value =
                            (double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString(), out var _avg) ? _avg - tAvg : 0).ToString("###0.#0");

                    double avgTopOil = double.TryParse(dgTrt.Rows[row].Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString(), out var _ato) ? _ato : 0;
                    dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOILRISE_14].Value = (avgTopOil - tAvg).ToString("##0.#0");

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

        // ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ Helper: read RS-485 channel (Radix fc=3 / Massibus fc=4) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬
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

        // ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ Helper: map channel name to TempScanRadix property (RTD/PLC) ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã‚ÂÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬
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

        private void DgTrt_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Cell edit calculation logic -- to be implemented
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
                                // Extracting rated values for cleaner comparison
                                string ratedCap1 = ""; //DTTParm.Rows[0]["ratedcap1"]?.ToString();
                                string ratedCap2 = "";//DTTParm.Rows[0]["ratedcap2"]?.ToString();

                                // Check if either ratedcap matches AN, ANAN, or ANAF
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

                string ratedCap1 = _dtAuto?.Rows.Count > 0
                    ? _dtAuto.Rows[0]["ratedcap1"]?.ToString() ?? string.Empty
                    : string.Empty;
                string ratedCap2 = _dtAuto?.Rows.Count > 0
                    ? _dtAuto.Rows[0]["ratedcap2"]?.ToString() ?? string.Empty
                    : string.Empty;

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

        private async void TemperatureRiseTestForm_Load(object sender, EventArgs e)
        {
            this.Visible = false;
            txtCooler.Enabled = false;
            try
            {
                // Load CT Panel via TrippingSettingsRepository
                var ctRepo = new Transformer.Infrastructure.Repositories.TrippingSettingsRepository(
                    new Transformer.Infrastructure.Data.AppDbContext(
                        new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<Transformer.Infrastructure.Data.AppDbContext>()
                            .UseSqlServer(Transformer.Utility.UtilityClass.GetConfig("ConnectionString"))
                            .Options), _logger);
                _ctPanel = await ctRepo.GetCTPanelAsync();

                if (_ctPanel != null)
                {
                    dtpDate.CustomFormat = _ctPanel.DateFormat ?? "dd/MM/yyyy";

                    bool showChart = (_ctPanel.TrtPolygraph ?? 0) != 1;
                    chart1.Visible  = showChart;
                    pbGraph.Visible = !showChart;
                }

                toolTip1.SetToolTip(ChkEditPage,  "Check Here To Print Report With Edited Page No.");
                toolTip1.SetToolTip(chkEditPage2, "Check Here To Print Report With Edited Page No.");
                toolTip1.SetToolTip(chkEditPage3, "Check Here To Print Report With Edited Page No.");

                txtival.Text = "30";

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
                BtnShutDown.Visible  = false;
                BtnLog2.Enabled      = false;
                rowidentifier        = "B";

                if (Drytype)
                {
                    chkWater.Visible         = false;
                    Chkwti.Visible           = false;
                    ChkNoCooler.Visible      = false;
                    ChkExtTopOilRise.Checked = false;
                    ChkExtTopOilRise.Visible = false;
                    ChkThirdTopOil.Checked   = false;
                    ChkThirdTopOil.Visible   = false;
                    TxtCB.Visible            = false;
                    ChkCB.Visible            = false;
                    label10.Visible          = false;
                    TxtRadiators.Visible     = false;
                    ChkMB.Visible            = false;
                    txtMB.Visible            = false;
                    chkt4.Visible            = false;
                    ChkFiber.Location        = new Point(Chkwti.Location.X, Chkwti.Location.Y);
                    txtfiber.Location        = new Point(TxtWti.Location.X, TxtWti.Location.Y);
                    label11.Location         = new Point(ChkMB.Location.X, ChkMB.Location.Y);
                    TxtFans.Location         = new Point(txtMB.Location.X, txtMB.Location.Y);
                    GrpTempDetails.Text      = "";
                    label12.Visible          = false;
                    CmbShort.Visible         = false;
                    label4.Visible           = false;
                    cmbRatedCurrent.Visible  = false;
                    BtnShowRatedP.Visible    = true;
                    panel2.Visible           = false;
                    BtnShowRatedP.Text       = "Show Rated Parameter";
                    ChkMLAndAOT.Visible      = false;
                    label11.Visible          = false;

                    // Fan visibility: check ratedcap columns from _dtAuto if loaded
                    bool hasFan = false;
                    if (_dtAuto?.Rows.Count > 0)
                    {
                        hasFan = new[] { "ratedcap1", "ratedcap2", "ratedcap3", "ratedcap4" }
                            .Any(col => _dtAuto.Columns.Contains(col) &&
                                        Convert.ToString(_dtAuto.Rows[0][col]).Contains("F"));
                    }
                    label11.Visible = hasFan;
                    TxtFans.Visible = hasFan;
                }
                else
                {
                    ChkMLAndAOT.Visible      = false;
                    chkWater.Visible         = true;
                    Chkwti.Visible           = true;
                    txtCooler.Text           = "1";
                    ChkNoCooler.Visible      = true;
                    ChkExtTopOilRise.Visible = true;
                    TxtCB.Visible            = false;
                    ChkCB.Visible            = true;
                    label10.Visible          = true;
                    TxtRadiators.Visible     = true;
                    ChkMB.Visible            = true;
                    txtMB.Visible            = false;
                    chkt4.Visible            = true;
                    GrpTempDetails.Text      = "Temperature (°C)";
                    label12.Visible          = true;
                    CmbShort.Visible         = true;
                    label4.Visible           = true;
                    cmbRatedCurrent.Visible  = true;
                    BtnShowRatedP.Visible    = false;
                    panel2.Visible           = false;
                    label11.Visible          = true;
                    TxtFans.Visible          = true;
                }

                // Load PT/CT ratios via MasterDataService
                try
                {
                    var ptData = (await _masterDataService.GetDropdownValuesAsync("PTRatio")).ToList();
                    var ctData = (await _masterDataService.GetDropdownValuesAsync("CTRatio")).ToList();

                    if (ptData.Any())
                    {
                        CmbPTR.DataSource    = ptData;
                        CmbPTR.ValueMember   = "Id";
                        CmbPTR.DisplayMember = "Value";
                        CmbPTR.SelectedIndex = 0;
                    }
                    if (ctData.Any())
                    {
                        CmbCTR.DataSource    = ctData;
                        CmbCTR.ValueMember   = "Id";
                        CmbCTR.DisplayMember = "Value";
                        CmbCTR.SelectedIndex = 0;
                    }
                }
                catch { }

                GrpChannelSelect.Visible = false;
                CmbHSfact.Text           = "1.3";

                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible =
                    ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked;

                // Load reference standard combobox
                // dtcombox(CmbRefStanderd, SerialNo, "a30", TxtNote4);
                // TODO: replace with _masterDataService call when ref-standard lookup is available

                // Total loss label
                // LblTotLoss not in current designer - label6 is "Total Losses [kW]"
                label6.Text = (RatingUnit == "KVA") ? "Total Losses [W]" : "Total Losses [kW]";

                // Timer4 not in current designer - skipped
                // Timer4.Enabled = true;

                txtTime.Text = DateTime.Now.ToString("hh:mm:ss");

                BtnLog1.Visible        = false;
                BtnLog1.Enabled        = false;
                BtnAcquire1.Visible    = false;
                BtnSelectChannel.Visible = false;
                cmbKey.Visible         = false;
                // GroupBox1TRT not in current designer - skipped
                // GroupBox1TRT.Visible = false;

                for (int i = 0; i <= dgTrt.Columns.Count - 2; i++)
                    dgTrt.Columns[i].Visible = false;

                TxtFactor.Visible = false;
                dgTrt.Columns[(int)ColumnIndex.KW_1].HeaderText    = (RatingUnit == "KVA") ? "Watts"     : "KW";
                dgTrt.Columns[(int)ColumnIndex.AVGKV_2].HeaderText = (RatingUnit == "KVA") ? "Avg Volts" : "Avg KV";

                // Populate supply winding combobox from _dtAuto (win_descg1/2/3)
                if (_dtAuto?.Rows.Count > 0)
                {
                    foreach (var col in new[] { "win_descg1", "win_descg2", "win_descg3" })
                    {
                        if (_dtAuto.Columns.Contains(col) && !DBNull.Value.Equals(_dtAuto.Rows[0][col]))
                            cmbSupply.Items.Add(_dtAuto.Rows[0][col]);
                    }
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
                    Opt1.Text    = "Phase 1";
                    Opt2.Visible = false;
                    Opt3.Visible = false;
                }

                CmbWType.Text = "3P4W";
                // GrpWindingSelect not in current designer - skipped
                // GrpWindingSelect.Visible = false;
                dgTrt.Columns[(int)ColumnIndex.tAvg_8].ReadOnly       = true;
                dgTrt.Columns[(int)ColumnIndex.TOPOILRISE_14].ReadOnly = true;

                // Load existing TRT header for this serial number
                // VarPrint / BoolFormLoad / ComboFill / CmbKey_SelectedIndexChanged
                // are legacy VB module globals - replaced with repository call
                try
                {
                    var existingTests = await _temperatureRiseTestRepository
                        .GetByTransformerTestIdAsync(GlobalState.BulkMainID);
                    var testList = existingTests.OrderBy(x => x.TestKey).ToList();

                    cmbKey.Items.Clear();
                    foreach (var test in testList)
                        cmbKey.Items.Add(test.TestKey);

                    if (cmbKey.Items.Count > 1)
                    {
                        cmbKey.Visible  = true;
                        cmbKey.SelectedIndex = 1;
                        label19.Visible = true;
                    }
                    else
                    {
                        cmbKey.Visible  = false;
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
                            CmbWind.Text = (cmbKey.Text?.Contains("NL") == true) ? "NL" : "LL";

                        chkTestPassed.Checked  = header.TestPassed;
                        chkAccCriteria.Checked = header.AcceptanceCheck;
                        txtAcceptance.Text      = header.AcceptanceCriteria;
                    }
                    else
                    {
                        // No existing header - load guaranteed values from _dtAuto
                        try
                        {
                            if (Drytype)
                                CmbWind.Text = "NL";

                            if (_dtAuto?.Rows.Count > 0)
                            {
                                string tempRiseOil  = Convert.ToString(_dtAuto.Rows[0]["temp_rise_oil"]);
                                string tempRiseCoil = Convert.ToString(_dtAuto.Rows[0]["temp_rise_coil"]);

                                if (tempRiseOil.Contains("/"))
                                    Txttemp1.Text = tempRiseOil.Split('/')[0];
                                else
                                    Txttemp1.Text = tempRiseOil;

                                if (tempRiseCoil.Contains("/"))
                                    Txttemp2.Text = tempRiseCoil.Split('/')[0];
                                else
                                    Txttemp2.Text = tempRiseCoil;
                            }
                        }
                        catch { }
                    }
                }
                catch { }

                // ── Instrument / Auto settings ─────────────────────────────────────────
                // DtAuto: load active Power Analyser instrument via InstrumentSettingsService
                try
                {
                    var allInstruments = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();
                    var paInstrument   = allInstruments
                        .FirstOrDefault(i => i.InstrumentType == "PA" && i.IsEnabled);

                    // Map to _dtAuto-equivalent fields used by Timer1_Tick / BtnAcquire1_Click
                    // _dtAuto is a DataTable field; populate it from InstrumentSettings
                    if (paInstrument != null)
                    {
                        _dtAuto = new System.Data.DataTable();
                        _dtAuto.Columns.Add("instid");
                        _dtAuto.Columns.Add("instname");
                        _dtAuto.Columns.Add("port");
                        _dtAuto.Columns.Add("instrumenttype");
                        _dtAuto.Columns.Add("pcname");
                        _dtAuto.Columns.Add("active");
                        var dr = _dtAuto.NewRow();
                        dr["instid"]         = paInstrument.Id;
                        dr["instname"]       = paInstrument.InstrumentName;
                        dr["port"]           = paInstrument.ConnectionString;
                        dr["instrumenttype"] = paInstrument.InstrumentType;
                        dr["pcname"]         = System.Environment.MachineName;
                        dr["active"]         = paInstrument.IsEnabled ? "True" : "False";
                        _dtAuto.Rows.Add(dr);

                        // BtnBrowse1: enable only for PMT 45040 File Transfer PA
                        BtnBrowse1.Enabled = paInstrument.ConnectionString == "File Transfer"
                                          && paInstrument.InstrumentName   == "PMT 45040"
                                          && paInstrument.InstrumentType   == "PA";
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
                        chkauto.Enabled     = true;
                    }
                    if (hasResMeter)
                    {
                        BtnAcquire2.Enabled = true;
                        chkauto.Enabled     = true;
                    }
                }
                catch { }

                // ── wflag: winding flag from existing TRT header or transformer type ──────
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
                        // Derive from transformer winding type via _dtAuto
                        if (_dtAuto?.Rows.Count > 0 && _dtAuto.Columns.Contains("type_trafo"))
                        {
                            string trafoType = Convert.ToString(_dtAuto.Rows[0]["type_trafo"]);
                            if (trafoType == "Two Winding" || trafoType == "Single Winding")
                            {
                                // wflag = 2;
                            }
                        }
                        // frmtrttw three-winding dialog - not in current arch
                        // if (FrmTrtTWLoad == false) { frmtrttw.ShowDialog(); ... }
                    }
                }
                catch { }

                // ── Winding resistance prerequisite check ────────────────────────────────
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

                // ── Hot Losses panel position ────────────────────────────────────────────
                PnlHotLosses.Location = new System.Drawing.Point(257, 100);
                PnlHotLosses.BringToFront();

                // ── Temperature unit label substitution from CT Panel ────────────────────
                // DTCTPanel.Rows[0]["tempin"] -> _ctPanel.TempIn
                // _Label11_0=label39, _Label10_1=label40, Label12=label12 etc. not all present
                // label4, label1_23, label2, label3_0 are designer names
                if (_ctPanel != null)
                {
                    string tempIn = _ctPanel.TempIn ?? "°C";
                    label4.Text          = label4.Text.Replace("°C",          tempIn);
                    label1_23.Text       = label1_23.Text.Replace("°C",       tempIn);
                    label2.Text          = label2.Text.Replace("°C",          tempIn);
                    label3_0.Text        = label3_0.Text.Replace("°C",        tempIn);
                    GrpTempDetails.Text  = GrpTempDetails.Text.Replace("°C",  tempIn);
                }

                // ── Top Oil column header and ChkThirdTopOil state ───────────────────────
                if (!ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked)
                {
                    ChkThirdTopOil.Enabled = false;
                    if (!Drytype)
                        dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil";
                }

                // ── HideAndSetDryTypeControls ────────────────────────────────────────────
                // HideAndSetDryTypeControls() - not yet defined in current arch; skipped
                // TODO: implement HideAndSetDryTypeControls() when dry-type logic is ported

                // ── Supply voltage combobox visibility ───────────────────────────────────
                // DTTParm.Rows[0]["win_descg1"] / "rated_vol_p2" -> _dtAuto if available
                if (_dtAuto?.Rows.Count > 0
                    && _dtAuto.Columns.Contains("win_descg1")
                    && _dtAuto.Columns.Contains("rated_vol_p2"))
                {
                    bool showSuppVolt =
                        cmbSupply.Text == Convert.ToString(_dtAuto.Rows[0]["win_descg1"])
                        && Convert.ToInt32(_dtAuto.Rows[0]["rated_vol_p2"]) != 0;
                    cmbSuppVolt.Visible = showSuppVolt;
                    // LblSuppVolt not in current designer - skipped
                    // LblSuppVolt.Visible = showSuppVolt;
                }
                else
                {
                    cmbSuppVolt.Visible = false;
                }

                // ── Tooltips ─────────────────────────────────────────────────────────────
                toolTip1.SetToolTip(chkTestPassed,  "Check here to Print Test Passed Satisfactory in Report.");
                toolTip1.SetToolTip(chkAccCriteria, "Check here to Print Acceptance Criteria in Report.");

                // ── Resistance unit default ───────────────────────────────────────────────
                CmbUnit.Text = "Ohms";

                // ── Position from test table ──────────────────────────────────────────────
                // GetDataTable("select position1 from test where srno=... and mno=...")
                // GlobalState.Mno / position not in current arch - skipped
                // TODO: load position via ITestRepository when available
                // int position = 1;

                // ── Final column visibility ───────────────────────────────────────────────
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible =
                    ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked;

                chkauto.Enabled = true;

                this.Visible = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.TemperatureRiseTestForm_Load", ex);
                MessageBox.Show(ex.Message);
            }
        }
    }
}
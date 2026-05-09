using Communication;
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
        private IEnumerable<InstrumentSettings> _allInstruments = Enumerable.Empty<InstrumentSettings>();
        private InstrumentSettings? _paInstrument;
        private TransformerTest? _transformerTest;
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
            if (Drytype && !string.IsNullOrWhiteSpace(CmbWind.Text))
                parts.Add(CmbWind.Text.Trim());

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
            header.HotSpotRiseLimit = ParseDecimal(TxtCB.Text);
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
            header.HasT4Sensor = chkt4.Checked;
            header.UsePowerAnalyzer = ChkPa.Checked;
            header.Use2WattMeter = Chk2watt.Checked;
            header.HasWaterCooling = chkWater.Checked;
            header.HasNoCooler = ChkNoCooler.Checked;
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
                ReadingType = "C",
                PowerKW = ParseDecimal(row.Cells[(int)ColumnIndex.KW_1].Value?.ToString()),
                AverageVoltage = ParseDecimal(row.Cells[(int)ColumnIndex.AVGKV_2].Value?.ToString()),
                AverageCurrent = ParseDecimal(row.Cells[(int)ColumnIndex.AVGA_3].Value?.ToString()),
                Temperature1 = ParseDecimal(row.Cells[(int)ColumnIndex.t1_4].Value?.ToString()),
                Temperature2 = ParseDecimal(row.Cells[(int)ColumnIndex.t2_5].Value?.ToString()),
                Temperature3 = ParseDecimal(row.Cells[(int)ColumnIndex.t3_6].Value?.ToString()),
                Temperature4 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.t4_7].Value?.ToString()),
                AverageTemperature = ParseDecimal(row.Cells[(int)ColumnIndex.tAvg_8].Value?.ToString()),
                TopOilTemperature = ParseDecimal(row.Cells[(int)ColumnIndex.TOPOil_13].Value?.ToString()),
                TopOilTemperature2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.TopOil2_13_54].Value?.ToString()),
                TopOilTemperature3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.TopOil3_13_55].Value?.ToString()),
                AverageTopOilTemperature = ParseNullableDecimal(row.Cells[(int)ColumnIndex.AvgTopOil_13_56].Value?.ToString()),
                TopOilRise = ParseDecimal(row.Cells[(int)ColumnIndex.TOPOILRISE_14].Value?.ToString()),
                CoolerInletTemp1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.OT1_15].Value?.ToString()),
                CoolerOutletTemp1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI1_16].Value?.ToString()),
                CoolerInletTemp2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI2_17].Value?.ToString()),
                CoolerOutletTemp2 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI3_18].Value?.ToString()),
                CoolerInletTemp3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI4_19].Value?.ToString()),
                CoolerOutletTemp3 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI5_20].Value?.ToString()),
                WaterInletTemp1 = ParseNullableDecimal(row.Cells[(int)ColumnIndex.WTI6_21].Value?.ToString()),
                WaterOutletTemp1 = null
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

        // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ selchannel: populate channel comboboxes from chanel table ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
        // VB: DTTParm -- transformer parameters; now read from _transformerTest (TransformerTest entity)
        // Channels CH10ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€¦Ã¢â‚¬Å“CH15 commented out per requirement (only up to CH9 used)
        private async Task SelChannel()
        {
            try
            {
                // VB: ratedcap1/2 - per-winding cooling class code (e.g. "AN","ONAF")
                // No per-winding cooling field in InstrumentSettings or TransformerTest entity; use StarRating proxy
                string ratedCap1 = _transformerTest?.StarRating ?? string.Empty;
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
                            // NLL: CH1ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€¦Ã¢â‚¬Å“CH3 + CH13 (ordinal columns 0ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€¦Ã¢â‚¬Å“3)
                            Cmbch1.Text = row.CH1 ?? string.Empty;
                            Cmbch2.Text = row.CH2 ?? string.Empty;
                            Cmbch3.Text = row.CH3 ?? string.Empty;
                            // Cmbch13.Text = row.CH13 ?? string.Empty;
                        }
                        else if (testKey == "LL")
                        {
                            // LL: CH1ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€¦Ã¢â‚¬Å“CH4 + CH6 (ordinal columns 0ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€¦Ã¢â‚¬Å“5)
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

                string instName = _paInstrument?.InstrumentName ?? string.Empty;

                // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ Power / Veer data acquisition ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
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

                // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ Temperature channel acquisition ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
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
                    if (CmbWind.Text == "NL")
                    {
                        dgTrt.Rows[row].Cells[(int)ColumnIndex.TOPOil_13].Value = double.Parse(VarCh4).ToString("0.00");
                        dgTrt_CellEndEdit(dgTrt, new DataGridViewCellEventArgs((int)ColumnIndex.TOPOil_13, row));
                    }
                    else if (CmbWind.Text == "LL")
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

        // ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ Helper: read RS-485 channel (Radix fc=3 / Massibus fc=4) ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚ÂÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬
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

                // VB: ratedcap1/2 - per-winding cooling class code (e.g. "AN","ONAF")
                // No per-winding cooling field in InstrumentSettings or TransformerTest entity; use StarRating proxy
                string ratedCap1 = _transformerTest?.StarRating ?? string.Empty;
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

                if (Drytype)
                {
                    chkWater.Visible = false;
                    Chkwti.Visible = false;
                    ChkNoCooler.Visible = false;
                    ChkExtTopOilRise.Checked = false;
                    ChkExtTopOilRise.Visible = false;
                    ChkThirdTopOil.Checked = false;
                    ChkThirdTopOil.Visible = false;
                    TxtCB.Visible = false;
                    ChkCB.Visible = false;
                    label10.Visible = false;
                    TxtRadiators.Visible = false;
                    ChkMB.Visible = false;
                    txtMB.Visible = false;
                    chkt4.Visible = false;
                    ChkFiber.Location = new Point(Chkwti.Location.X, Chkwti.Location.Y);
                    txtfiber.Location = new Point(TxtWti.Location.X, TxtWti.Location.Y);
                    label11.Location = new Point(ChkMB.Location.X, ChkMB.Location.Y);
                    TxtFans.Location = new Point(txtMB.Location.X, txtMB.Location.Y);
                    GrpTempDetails.Text = "";
                    label12.Visible = false;
                    CmbShort.Visible = false;
                    label4.Visible = false;
                    cmbRatedCurrent.Visible = false;
                    BtnShowRatedP.Visible = true;
                    panel2.Visible = false;
                    BtnShowRatedP.Text = "Show Rated Parameter";
                    ChkMLAndAOT.Visible = false;
                    label11.Visible = false;

                    // Fan visibility: check if any winding has forced cooling ("F" in cooling code).
                    // ratedcap1-4 not in InstrumentSettings; StarRating on TransformerTest is the closest proxy.
                    bool hasFan = _transformerTest?.StarRating?.Contains("F", StringComparison.OrdinalIgnoreCase) == true;
                    label11.Visible = hasFan;
                    TxtFans.Visible = hasFan;
                }
                else
                {
                    ChkMLAndAOT.Visible = false;
                    chkWater.Visible = true;
                    Chkwti.Visible = true;
                    txtCooler.Text = "1";
                    ChkNoCooler.Visible = true;
                    ChkExtTopOilRise.Visible = true;
                    TxtCB.Visible = false;
                    ChkCB.Visible = true;
                    label10.Visible = true;
                    TxtRadiators.Visible = true;
                    ChkMB.Visible = true;
                    txtMB.Visible = false;
                    chkt4.Visible = true;
                    GrpTempDetails.Text = "Temperature (Â°C)";
                    label12.Visible = true;
                    CmbShort.Visible = true;
                    label4.Visible = true;
                    cmbRatedCurrent.Visible = true;
                    BtnShowRatedP.Visible = false;
                    panel2.Visible = false;
                    label11.Visible = true;
                    TxtFans.Visible = true;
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
                }
                catch { }

                GrpChannelSelect.Visible = false;
                CmbHSfact.Text = "1.3";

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

                BtnLog1.Visible = false;
                BtnLog1.Enabled = false;
                BtnAcquire1.Visible = false;
                BtnSelectChannel.Visible = false;
                cmbKey.Visible = false;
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

                    cmbKey.Items.Clear();
                    foreach (var test in testList)
                        cmbKey.Items.Add(test.TestKey);

                    _boolFormLoad = true;

                    if (cmbKey.Items.Count > 1)
                    {
                        cmbKey.Visible = true;
                        cmbKey.SelectedIndex = 1;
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
                            CmbWind.Text = (cmbKey.Text?.Contains("NL") == true) ? "NL" : "LL";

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
                                CmbWind.Text = "NL";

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

                // â”€â”€ Instrument / Auto settings â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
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

                // â”€â”€ wflag: winding flag from existing TRT header or transformer type â”€â”€â”€â”€â”€â”€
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

                // â”€â”€ Winding resistance prerequisite check â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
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

                // â”€â”€ Hot Losses panel position â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                PnlHotLosses.Location = new System.Drawing.Point(257, 100);
                PnlHotLosses.BringToFront();

                // â”€â”€ Temperature unit label substitution from CT Panel â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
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

                // â”€â”€ Top Oil column header and ChkThirdTopOil state â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                if (!ChkExtTopOilRise.Checked && !ChkThirdTopOil.Checked)
                {
                    ChkThirdTopOil.Enabled = false;
                    if (!Drytype)
                        dgTrt.Columns[(int)ColumnIndex.TOPOil_13].HeaderText = "Top Oil";
                }

                // â”€â”€ HideAndSetDryTypeControls â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                // HideAndSetDryTypeControls() - not yet defined in current arch; skipped
                // TODO: implement HideAndSetDryTypeControls() when dry-type logic is ported

                // â”€â”€ Supply voltage combobox visibility â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                // VB: win_descg1/rated_vol_p2 from DTTParm → TransformerTest.PrimaryOne/SecondaryVoltage
                if (_transformerTest != null)
                {
                    cmbSuppVolt.Visible = cmbSupply.Text == (_transformerTest.PrimaryOne ?? "")
                                       && _transformerTest.SecondaryVoltage != 0;
                }
                else
                {
                    cmbSuppVolt.Visible = false;
                }

                // â”€â”€ Tooltips â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                toolTip1.SetToolTip(chkTestPassed, "Check here to Print Test Passed Satisfactory in Report.");
                toolTip1.SetToolTip(chkAccCriteria, "Check here to Print Acceptance Criteria in Report.");

                // â”€â”€ Resistance unit default â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                CmbUnit.Text = "Ohms";

                // â”€â”€ Position from test table â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                // GetDataTable("select position1 from test where srno=... and mno=...")
                // GlobalState.Mno / position not in current arch - skipped
                // TODO: load position via ITestRepository when available
                // int position = 1;

                // â”€â”€ Final column visibility â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                dgTrt.Columns[(int)ColumnIndex.AvgTopOil_13_56].Visible =
                    ChkExtTopOilRise.Checked || ChkThirdTopOil.Checked;

                chkauto.Enabled = true;
                _formLoaded = true;
                list.Add("FrmLoad");

                this.Visible = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("TemperatureRiseTestForm.TemperatureRiseTestForm_Load", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelRow1_Click(object sender, EventArgs e)
        {
            try
            {
                list.Add("BtnDelRow1_Click"); // Added by Rohini on 11 Jan 2018 to maintain the list of events fired in Form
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
                        if (dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value.ToString().Contains("D"))
                        {
                            if (dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.x_28].Value.ToString().Substring(0, 1) == "C")
                            {
                                string[] strwind = dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.AVGA_3].Value.ToString().Split(' ');
                                CmbWind.Items.Add(strwind[0]);
                                cmbWinding.Items.Remove(strwind[0]);
                                if (arrlist.Count > 0)
                                {
                                    arrlist.Remove((strwind[3] + " " + strwind[4] + "_" + strwind[0]));
                                }
                                rowidentifier = "C";
                                BtnDownRated.Visible = false;
                                BtnShutDown.Visible = true;
                            }
                        }
                        if (dgTrt.Rows[dgTrt.RowCount - 1].Cells[(int)ColumnIndex.x_28].Value.ToString().Substring(0, 1) == "C")
                        {
                            if (dgTrt.Rows[dgTrt.RowCount - 2].Cells[(int)ColumnIndex.x_28].Value.ToString().Substring(0, 1) == "B")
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

                    chkt4.Checked = true;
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
            // TODO: implement OK logic for Excel import workflow.
        }

        private void BtnExtraPolate_Click(object sender, EventArgs e)
        {
            // TODO: implement extrapolation logic for imported phase data.
        }

        private void BtnGraph2_Click(object sender, EventArgs e)
        {
            // TODO: implement graph refresh logic for imported phase data.
        }

        private void BtnSave2_Click(object sender, EventArgs e)
        {
            // TODO: implement secondary save logic for imported phase data.
        }
    }
}

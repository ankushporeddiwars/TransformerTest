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
           ILogger logger)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _temperatureRiseTestRepository = temperatureRiseTestRepository;
            _transformerRepository = transformerRepository;
            _masterDataService = masterDataService;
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
    }
}
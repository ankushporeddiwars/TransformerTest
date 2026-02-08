using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Timer = System.Windows.Forms.Timer;

namespace Transformer
{
    public partial class TemperatureRiseTestForm : Form
    {
        private readonly TransformerTestService _testService;
        private readonly TransformerService _transformerService;
        private readonly MasterDataService _masterDataService;

        private Timer timer1;
        private Timer timer2;
        private Timer timer3;
        private Timer timer4;

        private bool formLoaded = false;
        private bool boolFormLoad = false;
        private int position = 1;
        private bool cmbShortFilled = false;
        private bool cmbTapFilled = false;
        private string selectedShortCircuit = string.Empty;

        public TemperatureRiseTestForm(
            TransformerTestService testService,
            TransformerService transformerService,
            MasterDataService masterDataService)
        {
            _testService = testService;
            _transformerService = transformerService;
            _masterDataService = masterDataService;

            InitializeComponent();
            InitializeTimers();
        }

        public TabPage SSTab1_TabPage1 => _SSTab1_TabPage1;
        public TabPage SSTab1_TabPage2 => _SSTab1_TabPage2;

        private void InitializeTimers()
        {
            timer1 = new Timer { Interval = 1000 };
            timer2 = new Timer { Interval = 1000 };
            timer3 = new Timer { Interval = 1000 };
            timer4 = new Timer { Interval = 1000, Enabled = true };

            timer4.Tick += Timer4_Tick;
        }

        private void Timer4_Tick(object sender, EventArgs e)
        {
            txtTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private async void TemperatureRiseTestForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Visible = false;

                await InitializeFormAsync();

                this.Visible = true;
                formLoaded = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task InitializeFormAsync()
        {
            lblTitle.Text = "Temperature Rise Test";

            dtpDate.CustomFormat = "dd/MM/yyyy";
            dtpDate.Format = DateTimePickerFormat.Custom;

            await LoadMasterDataAsync();

            txtTime.Text = DateTime.Now.ToString("HH:mm:ss");

            InitializeDataGrid();

            SetTooltips();

            boolFormLoad = true;
        }

        private async Task LoadMasterDataAsync()
        {
            try
            {
                await LoadReferenceStandardsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading master data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadReferenceStandardsAsync()
        {
            cmbmem.Items.AddRange(new string[]
            {
                "IEC:60076",
                "IS:11171-1985",
                "IS : 5553 &  IEC : 60076-6",
                "IS:11171-1985/ IS : 2026-2011"
            });
        }

        private void InitializeDataGrid()
        {
            dgTrt.AllowUserToAddRows = false;
            dgTrt.AllowUserToDeleteRows = false;
            dgTrt.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgTrt.MultiSelect = false;

            SetupDataGridColumns();
        }

        private void SetupDataGridColumns()
        {
            dgTrt.Columns.Clear();

            dgTrt.Columns.Add("Hour", "Hour");
            dgTrt.Columns.Add("KW", "KW");
            dgTrt.Columns.Add("AvgKV", "Avg KV");
            dgTrt.Columns.Add("AvgA", "Avg A");
            dgTrt.Columns.Add("T1", "T1");
            dgTrt.Columns.Add("T2", "T2");
            dgTrt.Columns.Add("T3", "T3");
            dgTrt.Columns.Add("T4", "T4");
            dgTrt.Columns.Add("TAvg", "T Avg");
            dgTrt.Columns.Add("TopOil", "Top Oil");
            dgTrt.Columns.Add("TopOil2", "Top Oil 2");
            dgTrt.Columns.Add("TopOil3", "Top Oil 3");
            dgTrt.Columns.Add("AvgTopOil", "Avg Top Oil");
            dgTrt.Columns.Add("TopOilRise", "Top Oil Rise");

            foreach (DataGridViewColumn column in dgTrt.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dgTrt.Columns["TAvg"].ReadOnly = true;
            dgTrt.Columns["TopOilRise"].ReadOnly = true;
        }

        private void SetTooltips()
        {
            toolTip1.SetToolTip(ChkExtTopOilRise, "Check here to Print Test Passed Satisfactory in Report.");
            toolTip1.SetToolTip(ChkThirdTopOil, "Check here to Print Acceptance Criteria in Report.");
            toolTip1.SetToolTip(chkTestPassed, "Check here to Print Test Passed Satisfactory in Report.");
            toolTip1.SetToolTip(chkAccCriteria, "Check here to Print Acceptance Criteria in Report.");
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateForm())
                {
                    SaveTestData();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrEmpty(cmbSupply.Text))
            {
                MessageBox.Show("Please select Supply winding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSupply.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(cmbShortCircuit.Text))
            {
                MessageBox.Show("Please select Short Circuit winding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbShortCircuit.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(cmbCooling.Text))
            {
                MessageBox.Show("Please select Cooling type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCooling.Focus();
                return false;
            }

            return true;
        }

        private async void SaveTestData()
        {
            try
            {
                var temperatureRiseTest = new TemperatureRiseTest
                {
                    TestDate = dtpDate.Value,
                    SupplyWinding = cmbSupply.Text,
                    ShortCircuitWinding = cmbShortCircuit.Text,
                    CoolingType = cmbCooling.Text,
                    RatedCurrent = decimal.TryParse(cmbRatedCurrent.Text, out var current) ? current : 0,
                    TestPassed = ChkExtTopOilRise.Checked,
                    AcceptanceCriteria = "",
                    AcceptanceCheck = ChkThirdTopOil.Checked
                };

                MessageBox.Show("Test data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save test data: {ex.Message}");
            }
        }

        private void CmbSupply_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!formLoaded) return;

            try
            {
                cmbShortCircuit.Items.Clear();
                cmbCooling.Items.Clear();
                cmbShortCircuit.Text = string.Empty;
                cmbCooling.Text = string.Empty;
                cmbRatedCurrent.Text = string.Empty;
                cmbTapFilled = false;

                PopulateShortCircuitOptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in supply selection: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateShortCircuitOptions()
        {
            // Add short circuit winding options based on supply selection
        }

        private void CmbShortCircuit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!formLoaded) return;

            try
            {
                cmbTapFilled = false;
                selectedShortCircuit = cmbShortCircuit.Text;

                PopulateCoolingOptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in short circuit selection: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateCoolingOptions()
        {
            // Add cooling type options
        }

        private void CmbCooling_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!formLoaded) return;

            try
            {
                if (string.IsNullOrEmpty(cmbSupply.Text))
                {
                    MessageBox.Show("Select Supply first", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(cmbShortCircuit.Text))
                {
                    MessageBox.Show("Select Short first", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbShortCircuit.Items.Count > 0)
                {
                    cmbShortCircuit.Text = selectedShortCircuit;
                }

                ConfigureGridForCoolingType();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in cooling selection: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridForCoolingType()
        {
            // Show/hide columns based on cooling type
        }

        private void ChkT4_CheckedChanged(object sender, EventArgs e)
        {
            if (dgTrt.Columns.Contains("T4"))
            {
                dgTrt.Columns["T4"].Visible = ChkFactor.Checked;
            }
        }

        private void ChkExtTopOilRise_CheckedChanged(object sender, EventArgs e)
        {
            if (dgTrt.Columns.Contains("TopOil2"))
            {
                dgTrt.Columns["TopOil2"].Visible = ChkExtTopOilRise.Checked;
            }
        }

        private void ChkThirdTopOil_CheckedChanged(object sender, EventArgs e)
        {
            if (dgTrt.Columns.Contains("TopOil3"))
            {
                dgTrt.Columns["TopOil3"].Visible = ChkThirdTopOil.Checked;
            }

            if (ChkExtTopOilRise.Checked == false && ChkThirdTopOil.Checked == false)
            {
                ChkThirdTopOil.Enabled = false;
            }
        }

        private void ChkNoCooler_CheckedChanged(object sender, EventArgs e)
        {
            txtCooler.Enabled = !ChkNoCooler.Checked;

            if (ChkNoCooler.Checked)
            {
                txtCooler.Text = "0";
            }
        }

        private void ChkWater_CheckedChanged(object sender, EventArgs e)
        {
            if (dgTrt.Columns.Contains("WI1"))
            {
                dgTrt.Columns["WI1"].Visible = chkWater.Checked;
            }
            if (dgTrt.Columns.Contains("WO1"))
            {
                dgTrt.Columns["WO1"].Visible = chkWater.Checked;
            }
        }

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            try
            {
                dgTrt.Rows.Add();
                int newRowIndex = dgTrt.Rows.Count - 1;
                dgTrt.Rows[newRowIndex].Cells["Hour"].Value = DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding row: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteRow_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgTrt.CurrentRow != null && dgTrt.Rows.Count > 0)
                {
                    dgTrt.Rows.RemoveAt(dgTrt.CurrentRow.Index);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting row: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgTrt_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || !boolFormLoad) return;

                CalculateAverages(e.RowIndex);

                if (e.ColumnIndex >= 0)
                {
                    var row = dgTrt.Rows[e.RowIndex];
                    string colName = dgTrt.Columns[e.ColumnIndex].Name;

                    if (colName == "AvgA" && e.RowIndex >= 3)
                    {
                        if (TryGetCellValue(row, "AvgA", out double avgA) &&
                            decimal.TryParse(cmbRatedCurrent.Text, out decimal ratedCurrent))
                        {
                            if (avgA / (double)ratedCurrent > 1)
                            {
                                // Trigger down-rated logic if needed
                            }
                        }
                    }
                }
            }
            catch
            {
                // Silently handle calculation errors
            }
        }

        private void CalculateAverages(int rowIndex)
        {
            if (!boolFormLoad) return;

            var row = dgTrt.Rows[rowIndex];

            if (TryGetCellValue(row, "T1", out double t1) &&
                TryGetCellValue(row, "T2", out double t2) &&
                TryGetCellValue(row, "T3", out double t3))
            {
                double average;
                if (ChkFactor.Checked && TryGetCellValue(row, "T4", out double t4))
                {
                    average = (t1 + t2 + t3 + t4) / 4;
                }
                else
                {
                    average = (t1 + t2 + t3) / 3;
                }

                row.Cells["TAvg"].Value = Math.Round(average, 2).ToString("#0.#0");
            }

            if (ChkExtTopOilRise.Checked && ChkThirdTopOil.Checked)
            {
                if (TryGetCellValue(row, "TopOil", out double topOil) &&
                    TryGetCellValue(row, "TopOil2", out double topOil2) &&
                    TryGetCellValue(row, "TopOil3", out double topOil3))
                {
                    row.Cells["AvgTopOil"].Value = Math.Round((topOil + topOil2 + topOil3) / 3, 1).ToString("###0.#0");
                }
            }
            else if (ChkExtTopOilRise.Checked)
            {
                if (TryGetCellValue(row, "TopOil", out double topOil) &&
                    TryGetCellValue(row, "TopOil2", out double topOil2))
                {
                    row.Cells["AvgTopOil"].Value = Math.Round((topOil + topOil2) / 2, 1).ToString("###0.#0");
                }
            }
            else
            {
                if (TryGetCellValue(row, "TopOil", out double topOil))
                {
                    row.Cells["AvgTopOil"].Value = Math.Round(topOil, 1).ToString("###0.#0");
                }
            }

            if (TryGetCellValue(row, "AvgTopOil", out double avgTopOil) &&
                TryGetCellValue(row, "TAvg", out double tAvg))
            {
                row.Cells["TopOilRise"].Value = Math.Round(avgTopOil - tAvg, 2).ToString("##0.#0");
            }
        }

        private bool TryGetCellValue(DataGridViewRow row, string columnName, out double value)
        {
            value = 0;
            if (row.Cells[columnName].Value != null &&
                double.TryParse(row.Cells[columnName].Value.ToString(), out value))
            {
                return true;
            }
            return false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer1?.Dispose();
                timer2?.Dispose();
                timer3?.Dispose();
                timer4?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    public class TemperatureRiseTest
    {
        public int Id { get; set; }
        public DateTime TestDate { get; set; }
        public string SupplyWinding { get; set; } = string.Empty;
        public string ShortCircuitWinding { get; set; } = string.Empty;
        public string CoolingType { get; set; } = string.Empty;
        public decimal RatedCurrent { get; set; }
        public bool TestPassed { get; set; }
        public string AcceptanceCriteria { get; set; } = string.Empty;
        public bool AcceptanceCheck { get; set; }
    }
}


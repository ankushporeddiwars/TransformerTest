using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class FrmLot : MaterialSkin.Controls.MaterialForm
    {
        private readonly LotService _lotService;
        private readonly ILogger _logger;
        private int cnt;
        private int LblTransNo1;
        private int LblTransComp1;

        public FrmLot(LotService lotService, ILogger logger)
        {
            InitializeComponent();
            SetupMaterialDesign();
            _lotService = lotService;
            _logger = logger;
        }

        private bool _isLoading = true;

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
        }

        private void SetTextBoxBackColors(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox tb) tb.BackColor = Color.White;
                if (ctrl.HasChildren) SetTextBoxBackColors(ctrl);
            }
        }

        private async void FrmLot_Load(object sender, EventArgs e)
        {
            try
            {
                SetTextBoxBackColors(this);
                this.TopMost = true;
                await InitializeLotEntryStateAsync(resetEntryFields: false);
            }
            catch (Exception ex)
            {
                LblTransNo.Text = "0";
                LblTransComp.Text = "0";
                LblTransNo1 = 0;
                LblTransComp1 = 0;
                _isLoading = false;
            }
        }

        // Resets the "new lot" entry tab: transformer counts, next default Lot-N name, and the
        // serial-number grid/Generate button. Originally this only ran once from FrmLot_Load, so
        // after saving a lot the user had to close and reopen FrmLot to start another one — now
        // BtnSave_Click also calls this so a second (third, ...) lot can be created in the same session.
        //
        // resetEntryFields: true when called right after a save — TxtAddTrafo and DgvTransNos are
        // forced blank (0 rows) instead of pre-filling from the "still pending" count, so the user
        // explicitly types a fresh trafo count into TxtAddTrafo and clicks Add to build the grid for
        // the next lot. false on the initial FrmLot_Load, where pre-filling from any pre-existing
        // pending count is still the desired behavior.
        private async Task InitializeLotEntryStateAsync(bool resetEntryFields)
        {
            var lots = await _lotService.GetAllAsync();
            var existingLots = lots.Where(l => l.MainID == GlobalState.BulkMainID).ToList();

            int totalTransformers = existingLots.SelectMany(l => l.LotTransformers).Count();
            int completedTransformers = existingLots.SelectMany(l => l.LotTransformers).Count(lt => lt.IsCompleted);

            LblTransNo.Text = totalTransformers.ToString();
            LblTransComp.Text = completedTransformers.ToString();
            LblTransNo1 = totalTransformers;
            LblTransComp1 = completedTransformers;

            PnlAutoSrNo.Visible = true;

            if (resetEntryFields)
            {
                TxtAddTrafo.Text = "";
                TxtNoTrans.Text = "0";
            }
            else
            {
                TxtNoTrans.Text = (int.Parse(LblTransNo.Text) - int.Parse(LblTransComp.Text)).ToString();
            }
            // WinForms only raises TextChanged when the string actually changes. For a
            // manufacturer's first lot (completed stays 0, and the just-saved lot's total ends up
            // exactly what TxtNoTrans already showed) the recomputed value is identical to the old
            // one, so the event never fires and DgvTransNos is left showing the just-saved serials.
            // Force the rebuild explicitly so the grid always reflects the value we just set.
            TxtNoTrans_TextChanged(TxtNoTrans, EventArgs.Empty);

            if (LblTransNo.Text == LblTransComp.Text)
            {
                TxtNoTrans.Enabled = false;
                TxtLot.Enabled = false;
            }
            else
            {
                TxtLot.Enabled = true;
                TxtNoTrans.Enabled = true;
            }

            var distinctLots = existingLots.Select(l => l.LotName).Distinct().Count();
            TxtLot.Text = "Lot-" + (distinctLots + 1);
            TxtLot.Enabled = false;

            // Re-arm the Generate/Save flow for a fresh lot.
            TxtSerialText.Text = "";
            BtnGenerate.Text = "Generate";
            BtnGenerate.Visible = true;
            SerialNoSaved = false;

            _isLoading = false;
        }

        private async void BtnAddLot_Click(object sender, EventArgs e)
        {
            try
            {
                var lots = await _lotService.GetAllAsync();
                if (lots.Any(l => l.MainID == GlobalState.BulkMainID && l.LotName == TxtLot.Text))
                {
                    MessageBox.Show("Lot No already exists");
                    return;
                }

                LblTransNo.Text = (LblTransNo1 + int.Parse(TxtAddTrafo.Text)).ToString();
                TxtNoTrans.Text = TxtAddTrafo.Text;
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmLot.BtnAddLot_Click: Data updation failed", ex);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            DgvTransNos.Rows.Clear();
            DgvTransNos.Columns.Clear();
            this.Close();
        }

        private bool SerialNoSaved = false;

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TxtLot.Text))
                {
                    MessageBox.Show("Lot Number is Empty");
                    return;
                }

                if (ChkAutoSrNo.Checked && PnlAutoSrNo.Visible && string.IsNullOrEmpty(TxtSerialText.Text) && TxtSerialText.Visible)
                {
                    MessageBox.Show("Please Enter Serial No. to Generate.");
                    return;
                }

                var strsql = new StringBuilder("select srno from BulkMainDET where srno in ('");
                for (int i = 0; i < DgvTransNos.RowCount; i++)
                {
                    for (int j = 0; j < DgvTransNos.ColumnCount; j++)
                    {
                        strsql.Append(DgvTransNos.Rows[i].Cells[j].Value + "','");
                    }
                }
                strsql.Remove(strsql.Length - 2, 2);
                strsql.Append(")");

                var lots = await _lotService.GetAllAsync();
                var existingSerial = lots.SelectMany(l => l.LotTransformers)
                    .FirstOrDefault(lt => lt.SerialNumber == DgvTransNos.Rows[0].Cells[0].Value?.ToString());

                if (existingSerial != null)
                {
                    MessageBox.Show($"Serial no {existingSerial.SerialNumber} already exists");
                    SerialNoSaved = false;
                    return;
                }

                var firstSerial = DgvTransNos.Rows[0].Cells[0].Value?.ToString();
                var checkSerial = lots.SelectMany(l => l.LotTransformers)
                    .FirstOrDefault(lt => lt.SerialNumber == firstSerial);

                if (checkSerial != null)
                {
                    MessageBox.Show("Please, Enter Other Serial No. to Generate. (This Serial No. already exists in TTP)");
                    SerialNoSaved = false;
                    return;
                }

                if (!SerialNoSaved)
                {
                    var ans = MessageBox.Show("Do you want to save this Records?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (ans == DialogResult.No)
                    {
                        SerialNoSaved = false;
                        return;
                    }

                    var lot = new Lot
                    {
                        MainID = GlobalState.BulkMainID,
                        LotName = TxtLot.Text,
                        TotalTransformers = int.Parse(TxtNoTrans.Text),
                        CompletedTransformers = int.Parse(LblTransComp.Text),
                        UnderTestTransformers = int.Parse(TxtNoTrans.Text),
                        TestDate = DateOnly.FromDateTime(DtptestDate.Value),
                        AutoGenerateSerial = ChkAutoSrNo.Checked,
                        SerialPrefix = TxtSerialText.Text
                    };

                    for (int i = 0; i < DgvTransNos.RowCount; i++)
                    {
                        for (int j = 0; j < DgvTransNos.ColumnCount; j++)
                        {
                            if (!DgvTransNos.Rows[i].Cells[j].ReadOnly)
                            {
                                var cellValue = DgvTransNos.Rows[i].Cells[j].Value?.ToString();
                                if (!string.IsNullOrEmpty(cellValue))
                                {
                                    lot.LotTransformers.Add(new LotTransformer
                                    {
                                        SerialNumber = cellValue,
                                        LotNumber = TxtLot.Text,
                                        IsCompleted = false
                                    });
                                }
                                else
                                {
                                    MessageBox.Show("Serial Number is Empty");
                                    return;
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }

                    await _lotService.CreateAsync(lot);
                    MessageBox.Show("Data saved Successfully");
                    await LoadLotGrid();
                    // Reset the entry tab (next Lot-N name, fresh/empty serial grid, SerialNoSaved=false)
                    // so the user can generate another lot without closing/reopening this form.
                    await InitializeLotEntryStateAsync(resetEntryFields: true);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmLot.BtnSave_Click", ex);
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (BtnGenerate.Text == "Generate")
                {
                    if (string.IsNullOrEmpty(TxtSerialText.Text))
                    {
                        MessageBox.Show("Please Enter Auto Generate Serial Number.");
                        return;
                    }

                    if (string.IsNullOrEmpty(TxtNoTrans.Text) || TxtNoTrans.Text == "0")
                    {
                        MessageBox.Show("Please Enter No of.Transformers under Test Greater Than Zero.");
                        return;
                    }

                    BtnGenerate.Text = "Clear";
                    int vart = int.Parse(LblTransComp.Text) + 1;

                    for (int i = 0; i < DgvTransNos.RowCount; i++)
                    {
                        for (int j = 0; j < DgvTransNos.ColumnCount; j++)
                        {
                            if (!string.IsNullOrEmpty(TxtSerialText.Text))
                            {
                                DgvTransNos.Rows[i].Cells[j].Value = TxtSerialText.Text + "-" + vart.ToString();
                                vart++;
                            }
                            else
                            {
                                DgvTransNos.Rows[i].Cells[j].Value = vart.ToString();
                                vart++;
                            }
                        }
                    }

                    for (int i = DgvTransNos.RowCount - 1; i <= DgvTransNos.RowCount - 1; i++)
                    {
                        for (int j = cnt; j < DgvTransNos.ColumnCount; j++)
                        {
                            if (cnt != 0)
                            {
                                DgvTransNos.Rows[i].Cells[j].Value = "";
                                DgvTransNos.Rows[i].Cells[j].ReadOnly = true;
                                DgvTransNos.Rows[i].Cells[j].Style.BackColor = Color.Gray;
                            }
                        }
                    }
                }
                else if (BtnGenerate.Text == "Clear")
                {
                    BtnGenerate.Text = "Generate";
                    TxtSerialText.Text = "";

                    foreach (DataGridViewRow dgrow in DgvTransNos.Rows)
                    {
                        foreach (DataGridViewCell dgcl in dgrow.Cells)
                        {
                            dgcl.Value = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmLot.BtnGenerate_Click", ex);
            }
        }

        private async void TabC_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (TabC.SelectedIndex == 1)
                    await LoadLotGrid();
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmLot.TabC_SelectedIndexChanged", ex);
            }
        }

        private async Task LoadLotGrid()
        {
            try
            {
                DgvLot.RowCount = 0;
                DgvLot.ColumnCount = 10;

                var lots = await _lotService.GetAllAsync();
                var mainLots = lots.Where(l => l.MainID == GlobalState.BulkMainID)
                    .Select(l => new { l.LotName, l.Id }).Distinct().ToList();

                foreach (var mainLot in mainLots)
                {
                    var lotTransformers = lots
                        .SelectMany(l => l.LotTransformers)
                        .Where(lt => lt.LotId == mainLot.Id)
                        .ToList();

                    int rowsNeeded = lotTransformers.Count == 0 ? 1 : (int)Math.Ceiling(lotTransformers.Count / 10.0);
                    int startRow = DgvLot.RowCount;
                    DgvLot.RowCount += rowsNeeded;

                    DgvLot.Rows[startRow].HeaderCell.Value = mainLot.LotName;

                    int row = startRow, col = 0;
                    foreach (var lt in lotTransformers)
                    {
                        DgvLot.Rows[row].Cells[col].Value = lt.SerialNumber;
                        col++;
                        if (col == 10) { col = 0; row++; }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmLot.LoadLotGrid", ex);
            }
        }

        private void lblTransNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                TxtNoTrans.Enabled = LblTransNo.Text != LblTransComp.Text;
            }
            catch { }
        }

        private void ChkAutoSrNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                PnlAutoSrNo.Visible = ChkAutoSrNo.Checked;
                TxtSerialText.Enabled = ChkAutoSrNo.Checked;
                BtnGenerate.Enabled = ChkAutoSrNo.Checked;
            }
            catch { }
        }

        private void TxtSerialText_Leave(object sender, EventArgs e)
        {
            try
            {
                DgvTransNos.Rows.Clear();
                DgvTransNos.ColumnCount = 10;
                DgvLot.ColumnCount = 10;

                if (!string.IsNullOrEmpty(TxtNoTrans.Text) && TxtNoTrans.Text != "0")
                    DgvTransNos.RowCount = (int)Math.Ceiling(int.Parse(TxtNoTrans.Text) / 10.0);
                else
                {
                    DgvTransNos.Rows.Clear();
                    DgvTransNos.Columns.Clear();
                }

                cnt = int.Parse(TxtNoTrans.Text) % 10;

                for (int i = DgvTransNos.RowCount - 1; i <= DgvTransNos.RowCount - 1; i++)
                {
                    if (cnt != 0)
                    {
                        for (int j = cnt; j < DgvTransNos.ColumnCount; j++)
                        {
                            DgvTransNos.Rows[i].Cells[j].Value = "";
                            DgvTransNos.Rows[i].Cells[j].ReadOnly = true;
                            DgvTransNos.Rows[i].Cells[j].Style.BackColor = Color.Gray;
                        }
                    }
                }
            }
            catch { }
        }

        private void TxtNoTrans_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (_isLoading) return;
                if (int.Parse(LblTransNo.Text) != 0 && int.Parse(LblTransComp.Text) != 0)
                {
                    if (int.Parse(TxtNoTrans.Text) > int.Parse(LblTransNo.Text) - int.Parse(LblTransComp.Text))
                    {
                        MessageBox.Show("Value out of range");
                        TxtNoTrans.Text = (int.Parse(LblTransNo.Text) - int.Parse(LblTransComp.Text)).ToString();
                        return;
                    }
                }

                DgvTransNos.Rows.Clear();
                DgvTransNos.ColumnCount = 10;
                DgvLot.ColumnCount = 10;

                if (!string.IsNullOrEmpty(TxtNoTrans.Text) && TxtNoTrans.Text != "0")
                    DgvTransNos.RowCount = (int)Math.Ceiling(int.Parse(TxtNoTrans.Text) / 10.0);
                else
                {
                    DgvTransNos.Rows.Clear();
                    DgvTransNos.Columns.Clear();
                }

                cnt = int.Parse(TxtNoTrans.Text) % 10;

                for (int i = DgvTransNos.RowCount - 1; i <= DgvTransNos.RowCount - 1; i++)
                {
                    if (cnt != 0)
                    {
                        for (int j = cnt; j < DgvTransNos.ColumnCount; j++)
                        {
                            DgvTransNos.Rows[i].Cells[j].Value = "";
                            DgvTransNos.Rows[i].Cells[j].ReadOnly = true;
                            DgvTransNos.Rows[i].Cells[j].Style.BackColor = Color.Gray;
                        }
                    }
                }
            }
            catch { }
        }

        private async void DgvTransNos_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var cellValue = DgvTransNos.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
                if (string.IsNullOrEmpty(cellValue)) return;

                var lots = await _lotService.GetAllAsync();
                if (lots.SelectMany(l => l.LotTransformers).Any(lt => lt.SerialNumber == cellValue))
                {
                    MessageBox.Show($"Serial No {cellValue} already exists in DB.");
                    DgvTransNos.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.Red;
                    return;
                }

                for (int i = 0; i < DgvTransNos.RowCount; i++)
                {
                    for (int j = 0; j < DgvTransNos.ColumnCount; j++)
                    {
                        if (!(e.RowIndex == i && e.ColumnIndex == j))
                        {
                            if (!string.IsNullOrEmpty(cellValue) && DgvTransNos.Rows[i].Cells[j].Value?.ToString() == cellValue)
                            {
                                MessageBox.Show($"Serial No {cellValue} already added");
                                return;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void pnlFooter_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


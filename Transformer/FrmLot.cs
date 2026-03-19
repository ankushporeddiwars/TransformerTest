using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class FrmLot : Form
    {
        private readonly LotService _lotService;
        private readonly ILogger _logger;
        private int cnt;
        private int LblTransNo1;
        private int LblTransComp1;

        public FrmLot(LotService lotService, ILogger logger)
        {
            InitializeComponent();
            _lotService = lotService;
            _logger = logger;
        }

        private async void FrmLot_Load(object sender, EventArgs e)
        {
            try
            {
                var lots = await _lotService.GetAllAsync();
                var existingLots = lots.Where(l => l.MainID == GlobalState.BulkMainID).ToList();

                LblTransNo.Text = existingLots.Sum(l => l.TotalTransformers).ToString();
                LblTransComp.Text = existingLots.Sum(l => l.CompletedTransformers).ToString();
                LblTransNo1 = int.Parse(LblTransNo.Text);
                LblTransComp1 = int.Parse(LblTransComp.Text);

                this.TopMost = true;
                PnlAutoSrNo.Visible = true;

                TxtNoTrans.Text = (int.Parse(LblTransNo.Text) - int.Parse(LblTransComp.Text)).ToString();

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
                //DgvTransNos.Rows.Clear();
            }
            catch (Exception ex)
            {
                LblTransNo.Text = "0";
                LblTransComp.Text = "0";
                LblTransNo1 = 0;
                LblTransComp1 = 0;
            }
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
                    BtnGenerate.Visible = false;
                    SerialNoSaved = true;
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
                {
                   // DgvTransNos.Rows.Clear();
                    //DgvTransNos.Columns.Clear();
                    DgvLot.Rows.Clear();
                    DgvLot.Columns.Clear();
                    DgvLot.ColumnCount = 11;
                    DgvLot.Columns[0].HeaderText = "Lot Number";

                    var lots = await _lotService.GetAllAsync();
                    var mainLots = lots.Where(l => l.MainID == GlobalState.BulkMainID)
                        .Select(l => new { l.MainID, l.LotName,l.Id }).Distinct().ToList();

                    if (mainLots.Count > 0)
                    {
                        foreach (var mainLot in mainLots)
                        {
                            var lotTransformers = lots.Where(l => l.Id == mainLot.Id)
                                .SelectMany(l => l.LotTransformers).ToList();

                            int rowsNeeded = (int)Math.Ceiling(lotTransformers.Count / 10.0);
                            int startRow = DgvLot.Rows.Count;
                            
                            for (int r = 0; r < rowsNeeded; r++)
                            {
                                int rowIndex = DgvLot.Rows.Add();
                                DgvLot.Rows[rowIndex].Cells[0].Value = mainLot.LotName;
                                
                                for (int col = 1; col <= 10; col++)
                                {
                                    int transformerIndex = r * 10 + (col - 1);
                                    if (transformerIndex < lotTransformers.Count)
                                    {
                                        DgvLot.Rows[rowIndex].Cells[col].Value = lotTransformers[transformerIndex].SerialNumber;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FrmLot.TabC_SelectedIndexChanged", ex);
            }
        }

        private void lblTransNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var count = (int.Parse(LblTransNo.Text) - int.Parse(LblTransComp.Text));
                if (count > 0 || LblTransNo.Text != LblTransComp.Text)
                {
                    TxtNoTrans.Enabled = true;
                }
                else
                {
                    TxtNoTrans.Enabled = false;
                }
            }
            catch { }
        }

        private void ChkAutoSrNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkAutoSrNo.Checked)
                {
                    PnlAutoSrNo.Visible = true;
                    TxtSerialText.Enabled = true;
                    BtnGenerate.Enabled = true;
                }
                else
                {
                    PnlAutoSrNo.Visible = false;
                }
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

                if (!string.IsNullOrEmpty(TxtNoTrans.Text) && TxtNoTrans.Text == "0")
                {
                    DgvTransNos.RowCount = (int)Math.Ceiling(int.Parse(TxtNoTrans.Text) / 10.0);
                }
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
                {
                    DgvTransNos.RowCount = (int)Math.Ceiling(int.Parse(TxtNoTrans.Text) / 10.0);
                }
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
                            if (!string.IsNullOrEmpty(cellValue))
                            {
                                if (DgvTransNos.Rows[i].Cells[j].Value?.ToString() == cellValue)
                                {
                                    MessageBox.Show($"Serial No {cellValue} already added");
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }
    }
}

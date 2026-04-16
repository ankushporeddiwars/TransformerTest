using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class TrippingSettingsForm : MaterialSkin.Controls.MaterialForm
    {
        private readonly TrippingSettingsService _trippingSettingsService;
        private readonly ILogger _logger;

        public TrippingSettingsForm(TrippingSettingsService trippingSettingsService, ILogger logger)
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager.Instance.AddFormToManage(this);
            _trippingSettingsService = trippingSettingsService;
            _logger = logger;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SetInputBackColorRecursive(this);
            SetFontRecursive(this, 10F);
        }

        private static void SetFontRecursive(Control parent, float size)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is not MaterialSkin.Controls.MaterialForm &&
                    c is not MaterialSkin.Controls.MaterialButton)
                    c.Font = new System.Drawing.Font(c.Font.FontFamily, size, c.Font.Style);
                if (c.HasChildren) SetFontRecursive(c, size);
            }
        }

        private static void SetInputBackColorRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox) c.BackColor = Color.White;
                if (c.HasChildren) SetInputBackColorRecursive(c);
            }
        }

        private async void TrippingSettingsForm_Load(object sender, EventArgs e)
        {
            try
            {
                var ctPanel = await _trippingSettingsService.GetCTPanelAsync();
                if (ctPanel != null)
                {
                    ChkNllLeadRes.Checked  = ctPanel.NLLChkTestLeadResist == 1;
                    TxtNllLeadRes.Text     = ctPanel.NLLTestLeadResist ?? "0";
                    TxtLeadRes.Checked     = ctPanel.ChkTestLeadResist == 1;
                    textBox4.Text          = ctPanel.TestLeadResist ?? "0";
                    TxtReportNo.Text       = ctPanel.ReportNo ?? "";
                    TxtULRno.Text          = ctPanel.ULRNo ?? "";
                    txtLocation.Text       = ctPanel.Location ?? "";
                }

                var trips = await _trippingSettingsService.GetAllTrippingSettingsAsync();
                var dt = System.Linq.Enumerable.FirstOrDefault(trips);
                if (dt != null)
                {
                    TxtNll_U_Curr.Text   = dt.Nll_U_Curr ?? "";
                    TxtNll_V_Curr.Text   = dt.Nll_V_Curr ?? "";
                    TxtNll_W_Curr.Text   = dt.Nll_W_Curr ?? "";
                    TxtNll_U_Vol.Text    = dt.Nll_U_Vol  ?? "";
                    TxtNll_V_Vol.Text    = dt.Nll_V_Vol  ?? "";
                    TxtNll_W_Vol.Text    = dt.Nll_W_Vol  ?? "";
                    TxtLL_U_Curr.Text    = dt.Ll_U_Curr  ?? "";
                    TxtLL_V_Curr.Text    = dt.Ll_V_Curr  ?? "";
                    TxtLL_W_Curr.Text    = dt.LL_W_Curr  ?? "";
                    TxtLL_U_Vol.Text     = dt.LL_U_Vol   ?? "";
                    TxtLL_V_Vol.Text     = dt.LL_V_Vol   ?? "";
                    TxtLL_W_Vol.Text     = dt.LL_W_Vol   ?? "";
                    txtindvol_cur1.Text  = dt.Iov_U_Curr ?? "0";
                    txtindvol_cur2.Text  = dt.Iov_V_Curr ?? "0";
                    txtindvol_cur3.Text  = dt.Iov_W_Curr ?? "0";
                    TxtIov_U_Vol.Text = dt.Iov_U_Vol ?? "";
                    TxtIov_V_Vol.Text = dt.Iov_V_Vol ?? "";
                    TxtIov_W_Vol.Text = dt.Iov_W_Vol ?? "";
                    txthvkv.Text         = dt.Hvkv        ?? "";
                    txtlvkv.Text         = dt.Lvkv        ?? "";
                    txthv_amp.Text       = dt.Hv_Amp      ?? "";
                    txtlv_amp.Text       = dt.Lv_Amp      ?? "";
                    txtNLLAvgVolt.Text   = dt.NLLAvgVolt  ?? "0";
                    txtIOVTAvgVolt.Text  = dt.IOVTAvgVolt ?? "0";
                    ChkAuto.Checked      = dt.ChkAuto ?? false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TrippingSettingsForm_Load", ex);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TxtReportNo.Text))
                {
                    MessageBox.Show("Please Enter Report Number.");
                    TxtReportNo.Focus();
                    return;
                }

                // Update TblCTPanel
                var ctPanel = await _trippingSettingsService.GetCTPanelAsync();
                if (ctPanel != null)
                {
                    ctPanel.NLLChkTestLeadResist = ChkNllLeadRes.Checked ? 1 : 0;
                    ctPanel.NLLTestLeadResist    = TxtNllLeadRes.Text;
                    ctPanel.ChkTestLeadResist    = TxtLeadRes.Checked ? 1 : 0;
                    ctPanel.TestLeadResist       = textBox4.Text;
                    ctPanel.ReportNo             = TxtReportNo.Text.Replace("'", "''");
                    ctPanel.ULRNo                = TxtULRno.Text.Replace("'", "''");
                    ctPanel.Location             = txtLocation.Text.Replace("'", "''");
                    await _trippingSettingsService.UpdateCTPanelAsync(ctPanel);
                }

                // Delete existing and insert new trip_settings
                var existing = System.Linq.Enumerable.FirstOrDefault(
                    await _trippingSettingsService.GetAllTrippingSettingsAsync());

                var settings = new TrippingSettings
                {
                    Id           = existing?.Id ?? 0,
                    Nll_U_Curr   = TxtNll_U_Curr.Text,
                    Nll_V_Curr   = TxtNll_V_Curr.Text,
                    Nll_W_Curr   = TxtNll_W_Curr.Text,
                    Nll_U_Vol    = TxtNll_U_Vol.Text,
                    Nll_V_Vol    = TxtNll_V_Vol.Text,
                    Nll_W_Vol    = TxtNll_W_Vol.Text,
                    Ll_U_Curr    = TxtLL_U_Curr.Text,
                    Ll_V_Curr    = TxtLL_V_Curr.Text,
                    LL_W_Curr    = TxtLL_W_Curr.Text,
                    LL_U_Vol     = TxtLL_U_Vol.Text,
                    LL_V_Vol     = TxtLL_V_Vol.Text,
                    LL_W_Vol     = TxtLL_W_Vol.Text,
                    Iov_U_Vol = TxtIov_U_Vol.Text,
                    Iov_V_Vol = TxtIov_V_Vol.Text,
                    Iov_W_Vol = TxtIov_W_Vol.Text,
                    Hvkv         = txthvkv.Text,
                    Lvkv         = txtlvkv.Text,
                    Hv_Amp       = txthv_amp.Text,
                    Lv_Amp       = txtlv_amp.Text,
                    Iov_U_Curr   = txtindvol_cur1.Text,
                    Iov_V_Curr   = txtindvol_cur2.Text,
                    Iov_W_Curr   = txtindvol_cur3.Text,
                    NLLAvgVolt   = txtNLLAvgVolt.Text,
                    ChkAuto      = ChkAuto.Checked,
                    IOVTAvgVolt  = txtIOVTAvgVolt.Text
                };

                if (existing == null)
                    await _trippingSettingsService.CreateTrippingSettingsAsync(settings);
                else
                    await _trippingSettingsService.UpdateTrippingSettingsAsync(settings);

                MessageBox.Show("Data Saved Successfully!!!");
                
            }
            catch (Exception ex)
            {
                _logger.LogError("TrippingSettingsForm.btnSave_Click", ex);
                MessageBox.Show($"Save failed: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();

        private void TxtNll_U_Curr_TextChanged(object sender, EventArgs e)
        {
            TxtNll_V_Curr.Text = TxtNll_U_Curr.Text;
            TxtNll_W_Curr.Text = TxtNll_U_Curr.Text;
        }

        private void TxtNll_U_Vol_TextChanged(object sender, EventArgs e)
        {
            TxtNll_V_Vol.Text = TxtNll_U_Vol.Text;
            TxtNll_W_Vol.Text = TxtNll_U_Vol.Text;
        }

        private void TxtLL_U_Curr_TextChanged(object sender, EventArgs e)
        {
            TxtLL_V_Curr.Text = TxtLL_U_Curr.Text;
            TxtLL_W_Curr.Text = TxtLL_U_Curr.Text;
        }

        private void TxtLL_U_Vol_TextChanged(object sender, EventArgs e)
        {
            TxtLL_V_Vol.Text = TxtLL_U_Vol.Text;
            TxtLL_W_Vol.Text = TxtLL_U_Vol.Text;
        }

        private void TxtIov_U_Vol_TextChanged(object sender, EventArgs e)
        {
            TxtIov_V_Vol.Text = TxtIov_U_Vol.Text;
            TxtIov_W_Vol.Text = TxtIov_U_Vol.Text;
        }

        private void txtindvol_cur1_TextChanged(object sender, EventArgs e)
        {
            txtindvol_cur2.Text = txtindvol_cur1.Text;
            txtindvol_cur3.Text = txtindvol_cur1.Text;
        }
    }
}

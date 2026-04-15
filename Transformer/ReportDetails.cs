using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transformer.Applications.Interfaces;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class ReportDetails : MaterialSkin.Controls.MaterialForm
    {
        private readonly ReportHeaderService _reportHeaderService;
        private readonly ILogger _logger;
        private ReportHeader _currentReportHeader;
        private bool _isEditMode = false;

        public ReportDetails(ReportHeaderService reportHeaderService, ILogger logger)
        {
            InitializeComponent();
            _reportHeaderService = reportHeaderService;
            _logger = logger;
            SetupMaterialDesign();
            SetupForm();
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
            SetFontRecursive(this, 9F);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Restore button BackColors overridden by MaterialSkin
            btnSave.BackColor  = Color.FromArgb(67, 160, 71);
            btnClose.BackColor = Color.FromArgb(244, 67, 54);
            foreach (var btn in new Button[] { btnSave, btnClose })
            {
                btn.ForeColor  = Color.White;
                btn.FlatStyle  = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font       = new Font("Segoe UI", 12F, FontStyle.Bold);
                btn.UseVisualStyleBackColor = false;
            }
            // Lock all AutoSize labels to fixed width to prevent overlap after Bold font applied
            LockLabelSizes(this);
            // White background for inputs, black text for labels
            SetInputBackColorRecursive(this);
        }

        private static void LockLabelSizes(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl && lbl.AutoSize)
                {
                    lbl.AutoSize = false;
                    lbl.Size = new Size(lbl.Width + 30, Math.Max(lbl.Height, 36));
                }
                if (c.HasChildren) LockLabelSizes(c);
            }
        }

        private static void SetFontRecursive(Control parent, float size)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MaterialSkin.Controls.MaterialButton ||
                    c is MaterialSkin.Controls.MaterialLabel  ||
                    c is MaterialSkin.Controls.MaterialTextBox)
                    continue;
                if (c is Label lbl && lbl.BorderStyle == BorderStyle.FixedSingle)
                    continue;
                var savedSize = c.Size;
                c.Font = new Font(c.Font.FontFamily, size, FontStyle.Bold);
                c.Size = savedSize;
                if (c.HasChildren) SetFontRecursive(c, size);
            }
        }

        private static void SetInputBackColorRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is ComboBox || c is RichTextBox)
                    c.BackColor = Color.White;
                else if (c is Label label && label.ForeColor != Color.White)
                    label.ForeColor = Color.Black;
                if (c.HasChildren) SetInputBackColorRecursive(c);
            }
        }

        private void SetupForm()
        {
            this.Load += ReportDetails_Load;
            btnClose.Click += BtnClose_Click;
            btnSave.Click += BtnSave_Click;
            btnPrintLogo.Click += BtnPrintLogo_Click;
            btnLoad1.Click += (s, e) => LoadLogo(pbLogo1);
            btnLoad2.Click += (s, e) => LoadLogo(pbLogo2);
            btnClear1.Click += (s, e) => ClearLogo(pbLogo1);
            btnClear2.Click += (s, e) => ClearLogo(pbLogo2);
        }

        private async void ReportDetails_Load(object sender, EventArgs e)
        {
            rbJobRating.Checked = true;
            rbFormat123.Checked = true;
            await LoadDefaultReportHeaderAsync();
        }

        private async Task LoadDefaultReportHeaderAsync()
        {
            try
            {
                var reportHeaders = await _reportHeaderService.GetAllReportHeadersAsync();
                var defaultHeader = reportHeaders.FirstOrDefault();
                if (defaultHeader != null)
                {
                    PopulateForm(defaultHeader);
                    _currentReportHeader = defaultHeader;
                    _isEditMode = true;
                }
                else
                {
                    _currentReportHeader = new ReportHeader();
                    _isEditMode = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ReportDetails: Error loading report configuration", ex);
                _currentReportHeader = new ReportHeader();
                _isEditMode = false;
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                await SaveReportConfiguration();
            }
        }

        private void BtnPrintLogo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print Logo functionality to be implemented", "Info", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadLogo(PictureBox pictureBox)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Select Logo Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBox.Image = Image.FromFile(openFileDialog.FileName);
                        pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                        pictureBox.Tag = openFileDialog.FileName;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("ReportDetails: Error loading image", ex);
                    }
                }
            }
        }

        private void ClearLogo(PictureBox pictureBox)
        {
            pictureBox.Image = null;
            pictureBox.Tag = null;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Company Name is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyName.Focus();
                return false;
            }
            return true;
        }

        private async Task SaveReportConfiguration()
        {
            try
            {
                _currentReportHeader.CompanyName = txtCompanyName.Text.Trim();
                _currentReportHeader.CompanyAddress = txtCompanyAddress.Text.Trim();
                _currentReportHeader.DocumentNo = txtDocumentNo.Text.Trim();
                _currentReportHeader.RevisionNo = txtRevisionNo.Text.Trim();
                _currentReportHeader.Division = txtDivision.Text.Trim();
                _currentReportHeader.ReportTitle = txtCertificateHeader.Text.Trim();
                _currentReportHeader.ReportSubtitle = txtCustomerName.Text.Trim();
                _currentReportHeader.SalesOrderNo = txtSalesOrderNo.Text.Trim();
                _currentReportHeader.SerialNo = txtSerialNo.Text.Trim();
                _currentReportHeader.RefStandard = txtRefStandard.Text.Trim();
                _currentReportHeader.ReportDate = txtDate.Text.Trim();
                _currentReportHeader.IsJobRating = rbJobRating.Checked;
                _currentReportHeader.ShowCertNo = chkCertNo.Checked;
                _currentReportHeader.CertNo = txtCertNo.Text.Trim();
                _currentReportHeader.Logo1MarginLeft = txtMarginLeft1.Value;
                _currentReportHeader.Logo1MarginTop = txtMarginTop1.Value;
                _currentReportHeader.ShowTagLine = chkTagLine.Checked;
                _currentReportHeader.TagLine = txtTagLine.Text.Trim();
                _currentReportHeader.Logo2MarginLeft = txtMarginLeft2.Value;
                _currentReportHeader.Logo2MarginTop = txtMarginTop2.Value;
                _currentReportHeader.ShowReportHeader = chkReportHeader.Checked;
                _currentReportHeader.ShowReportFooter = chkReportFooter.Checked;
                _currentReportHeader.ShowWitnessedBy = chkWitnessedBy.Checked;
                _currentReportHeader.WitnessedBy = txtWitnessedBy.Text.Trim();
                _currentReportHeader.ShowCol1_1 = chkCol1_1.Checked;
                _currentReportHeader.TestedBy = txtTestedBy.Text.Trim();
                _currentReportHeader.ShowCol1_2 = chkCol1_2.Checked;
                _currentReportHeader.Col1_2 = txtCol1_2.Text.Trim();
                _currentReportHeader.ShowCol3 = chkCol3.Checked;
                _currentReportHeader.ReviewedBy = txtReviewedBy.Text.Trim();
                _currentReportHeader.ShowCol4 = chkCol4.Checked;
                _currentReportHeader.HOL = txtHOL.Text.Trim();
                _currentReportHeader.PageNo = txtPageNo.Text.Trim();
                _currentReportHeader.IsPageFormat123 = rbFormat123.Checked;
                _currentReportHeader.ShowWitnessDesignation = chkShowWitnessDesignation.Checked;
                _currentReportHeader.AuthSignatureTitle = txtAuthSignatureTitle.Text.Trim();
                _currentReportHeader.FooterText = txtAuthSignatureTitle.Text.Trim();
                _currentReportHeader.Logo1Path = pbLogo1.Tag?.ToString();
                _currentReportHeader.Logo2Path = pbLogo2.Tag?.ToString();

                if (_isEditMode)
                {
                    await _reportHeaderService.UpdateReportHeaderAsync(_currentReportHeader);
                    MessageBox.Show("Report configuration updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _reportHeaderService.CreateReportHeaderAsync(_currentReportHeader);
                    MessageBox.Show("Report configuration saved successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isEditMode = true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ReportDetails: Error saving report configuration", ex);
            }
        }

        private void PopulateForm(ReportHeader reportHeader)
        {
            txtCompanyName.Text = reportHeader.CompanyName;
            txtCompanyAddress.Text = reportHeader.CompanyAddress;
            txtDocumentNo.Text = reportHeader.DocumentNo;
            txtRevisionNo.Text = reportHeader.RevisionNo;
            txtDivision.Text = reportHeader.Division;
            txtCertificateHeader.Text = reportHeader.ReportTitle;
            txtCustomerName.Text = reportHeader.ReportSubtitle;
            txtSalesOrderNo.Text = reportHeader.SalesOrderNo;
            txtSerialNo.Text = reportHeader.SerialNo;
            txtRefStandard.Text = reportHeader.RefStandard;
            txtDate.Text = reportHeader.ReportDate;
            rbJobRating.Checked = reportHeader.IsJobRating;
            rbUnit.Checked = !reportHeader.IsJobRating;
            chkCertNo.Checked = reportHeader.ShowCertNo;
            txtCertNo.Text = reportHeader.CertNo;
            txtMarginLeft1.Value = reportHeader.Logo1MarginLeft ?? 0;
            txtMarginTop1.Value = reportHeader.Logo1MarginTop ?? 0;
            chkTagLine.Checked = reportHeader.ShowTagLine;
            txtTagLine.Text = reportHeader.TagLine;
            txtMarginLeft2.Value = reportHeader.Logo2MarginLeft ?? 0;
            txtMarginTop2.Value = reportHeader.Logo2MarginTop ?? 0;
            chkReportHeader.Checked = reportHeader.ShowReportHeader;
            chkReportFooter.Checked = reportHeader.ShowReportFooter;
            chkWitnessedBy.Checked = reportHeader.ShowWitnessedBy;
            txtWitnessedBy.Text = reportHeader.WitnessedBy;
            chkCol1_1.Checked = reportHeader.ShowCol1_1;
            txtTestedBy.Text = reportHeader.TestedBy;
            chkCol1_2.Checked = reportHeader.ShowCol1_2;
            txtCol1_2.Text = reportHeader.Col1_2;
            chkCol3.Checked = reportHeader.ShowCol3;
            txtReviewedBy.Text = reportHeader.ReviewedBy;
            chkCol4.Checked = reportHeader.ShowCol4;
            txtHOL.Text = reportHeader.HOL;
            txtPageNo.Text = reportHeader.PageNo;
            rbFormat123.Checked = reportHeader.IsPageFormat123;
            rbFormatXofN.Checked = !reportHeader.IsPageFormat123;
            chkShowWitnessDesignation.Checked = reportHeader.ShowWitnessDesignation;
            txtAuthSignatureTitle.Text = reportHeader.AuthSignatureTitle;
            LoadLogoFromPath(pbLogo1, reportHeader.Logo1Path);
            LoadLogoFromPath(pbLogo2, reportHeader.Logo2Path);
        }

        private void LoadLogoFromPath(PictureBox pictureBox, string? path)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return;
            try
            {
                pictureBox.Image = Image.FromFile(path);
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox.Tag = path;
            }
            catch (Exception ex)
            {
                _logger.LogError("ReportDetails: Error loading logo from path", ex);
            }
        }
    }
}
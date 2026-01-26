using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;

namespace Transformer
{
    public partial class ReportDetails : Form
    {
        private readonly ReportHeaderService _reportHeaderService;
        private ReportHeader _currentReportHeader;
        private bool _isEditMode = false;

        public ReportDetails(ReportHeaderService reportHeaderService)
        {
            InitializeComponent();
            _reportHeaderService = reportHeaderService;
            SetupForm();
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
                MessageBox.Show($"Error loading report configuration: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ClearLogo(PictureBox pictureBox)
        {
            pictureBox.Image = null;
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
                _currentReportHeader.ReportTitle = txtCertificateHeader.Text.Trim();
                _currentReportHeader.ReportSubtitle = txtCustomerName.Text.Trim();
                _currentReportHeader.FooterText = txtAuthSignatureTitle.Text.Trim();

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
                MessageBox.Show($"Error saving report configuration: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateForm(ReportHeader reportHeader)
        {
            txtCompanyName.Text = reportHeader.CompanyName;
            txtCompanyAddress.Text = reportHeader.CompanyAddress;
            txtCertificateHeader.Text = reportHeader.ReportTitle;
            txtCustomerName.Text = reportHeader.ReportSubtitle;
            txtAuthSignatureTitle.Text = reportHeader.FooterText;
        }
    }
}
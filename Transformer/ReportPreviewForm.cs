using Microsoft.Reporting.WinForms;
using System.Drawing.Printing;

namespace Transformer
{
    public partial class ReportPreviewForm : Form
    {
        private readonly string _reportPath;
        private readonly IEnumerable<ReportDataSource> _dataSources;
        private readonly IEnumerable<ReportParameter>? _parameters;

        public ReportPreviewForm(
            string reportPath,
            IEnumerable<ReportDataSource> dataSources,
            IEnumerable<ReportParameter>? parameters = null)
        {
            InitializeComponent();
            _reportPath = reportPath;
            _dataSources = dataSources;
            _parameters = parameters;
        }

        private void ReportPreviewForm_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer.LocalReport.ReportPath = _reportPath;
                reportViewer.LocalReport.DataSources.Clear();

                foreach (var ds in _dataSources)
                    reportViewer.LocalReport.DataSources.Add(ds);

                if (_parameters?.Any() == true)
                    reportViewer.LocalReport.SetParameters(_parameters);

                reportViewer.LocalReport.Refresh();
                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading report: {ex.Message}", "Report Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                reportViewer.PrintDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing report: {ex.Message}", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}

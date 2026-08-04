using Microsoft.Reporting.WinForms;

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
            _reportPath  = reportPath;
            _dataSources = dataSources;
            _parameters  = parameters;
        }

        public Microsoft.Reporting.WinForms.LocalReport LocalReport => reportViewer.LocalReport;

        private void ReportPreviewForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.WindowState = FormWindowState.Maximized;
                this.BringToFront();

                reportViewer.LocalReport.EnableExternalImages = true;
                reportViewer.LocalReport.DataSources.Clear();

                // Load main report from stream — avoids .rdlc lookup for subreports
                using (var mainStream = File.OpenRead(_reportPath))
                    reportViewer.LocalReport.LoadReportDefinition(mainStream);

                foreach (var ds in _dataSources)
                    reportViewer.LocalReport.DataSources.Add(ds);

                // Load every .rdl in the same folder as a subreport definition
                string reportsDir = Path.GetDirectoryName(_reportPath)!;
                var streams = new List<FileStream>();
                try
                {
                    foreach (var rdlFile in Directory.GetFiles(reportsDir, "*.rdl"))
                    {
                        if (string.Equals(rdlFile, _reportPath, StringComparison.OrdinalIgnoreCase))
                            continue;
                        string subName = Path.GetFileNameWithoutExtension(rdlFile);
                        var stream = File.OpenRead(rdlFile);
                        streams.Add(stream);
                        reportViewer.LocalReport.LoadSubreportDefinition(subName, stream);
                    }

                    // Set only parameters the report actually defines — unknown names throw
                    if (_parameters?.Any() == true)
                    {
                        var defined = reportViewer.LocalReport.GetParameters()
                                          .Select(p => p.Name)
                                          .ToHashSet(StringComparer.OrdinalIgnoreCase);
                        var valid = _parameters.Where(p => defined.Contains(p.Name)).ToList();
                        if (valid.Count > 0)
                            reportViewer.LocalReport.SetParameters(valid);
                    }

                    reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                    reportViewer.ZoomMode    = ZoomMode.Percent;
                    reportViewer.ZoomPercent = 100;
                    reportViewer.ShowPrintButton = true;
                    reportViewer.RefreshReport();
                }
                finally
                {
                    foreach (var s in streams) s.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading report: {ex.Message}", "Report Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try { reportViewer.PrintDialog(); }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing: {ex.Message}", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}

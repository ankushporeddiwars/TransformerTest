$path = 'e:\Project\Transformer\Transformer\Transformer\FrmReportSelection.cs'
$content = [System.IO.File]::ReadAllText($path)

$old = @"
        private void OnSubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            if (_cache == null) return;



            string name       = Path.GetFileNameWithoutExtension(e.ReportPath);

            string reportsDir = Path.Combine(Application.StartupPath, "Reports");
            string rdlPath    = Path.Combine(reportsDir, name + ".rdl");

            if (File.Exists(rdlPath))
            {

                using var stream = File.OpenRead(rdlPath);
                (sender as Microsoft.Reporting.WinForms.LocalReport)?.LoadSubreportDefinition(name, stream);

            }

"@

$new = @"
        private void OnSubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            if (_cache == null) return;

            string name = Path.GetFileNameWithoutExtension(e.ReportPath);

"@

$content = $content.Replace($old, $new)
[System.IO.File]::WriteAllText($path, $content)
Write-Host "Done"

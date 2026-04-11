$path = 'e:\Project\Transformer\Transformer\Transformer\FrmReportSelection.cs'
$lines = [System.IO.File]::ReadAllLines($path)
$result = [System.Collections.Generic.List[string]]::new()
$skip = 0

for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($skip -gt 0) { $skip--; continue }

    # Detect start of the block to remove inside OnSubreportProcessing
    if ($lines[$i] -match '^\s+string name\s+=\s+Path\.GetFileNameWithoutExtension' -and
        $i + 1 -lt $lines.Count -and $lines[$i+1] -match 'reportsDir') {
        # Replace with clean single line
        $result.Add('            string name = Path.GetFileNameWithoutExtension(e.ReportPath);')
        # Skip lines until we pass the closing brace of the if block
        $j = $i + 1
        while ($j -lt $lines.Count -and $lines[$j] -notmatch '^\s+switch \(name\)') {
            $j++
        }
        $skip = $j - $i - 1
        continue
    }

    $result.Add($lines[$i])
}

[System.IO.File]::WriteAllLines($path, $result)
Write-Host "Done. Lines written: $($result.Count)"

$path = 'e:\Project\Transformer\Transformer\Transformer\FrmReportSelection.cs'
$lines = [System.IO.File]::ReadAllLines($path)
$result = [System.Collections.Generic.List[string]]::new()
$inBlock = $false

for ($i = 0; $i -lt $lines.Count; $i++) {
    # Start skipping at the comment line
    if ($lines[$i] -match '// Pre-load all subreport') {
        $inBlock = $true
    }
    # Stop skipping after the closing brace of the foreach
    if ($inBlock -and $lines[$i] -match '^\s+}\s*$' -and $i + 1 -lt $lines.Count -and $lines[$i+1] -match '^\s*$') {
        $inBlock = $false
        continue  # skip this closing brace too
    }
    if (-not $inBlock) {
        $result.Add($lines[$i])
    }
}

[System.IO.File]::WriteAllLines($path, $result)
Write-Host "Done. Lines: $($result.Count)"

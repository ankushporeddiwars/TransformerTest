$path = 'e:\Project\Transformer\Transformer\Transformer\FrmReportSelection.cs'
$content = [System.IO.File]::ReadAllText($path)

$old1 = "_cache.RptVecDataSet2       = rptVec2Task.Result != null ? new[] { rptVec2Task.Result }.ToList() : new();`n                _cache.PanelDto             = panelTask.Result != null ? new[] { panelTask.Result }.ToList() : new();"
$new1 = "_cache.RptVecDataSet2       = rptVec2Task.Result != null ? new[] { rptVec2Task.Result }.ToList() : new();" + "`r`n" + "                _cache.PanelDto             = panelTask.Result != null ? new[] { panelTask.Result }.ToList() : new();"

$old2 = "public List<Applications.DTOs.RptVecDataSet2Dto>           RptVecDataSet2       { get; set; } = new();`n        public List<Applications.DTOs.WindingResistancePanelDto>    PanelDto             { get; set; } = new();"
$new2 = "public List<Applications.DTOs.RptVecDataSet2Dto>           RptVecDataSet2       { get; set; } = new();" + "`r`n" + "        public List<Applications.DTOs.WindingResistancePanelDto>    PanelDto             { get; set; } = new();"

$content = $content.Replace($old1, $new1)
$content = $content.Replace($old2, $new2)

[System.IO.File]::WriteAllText($path, $content)
Write-Host "Done"

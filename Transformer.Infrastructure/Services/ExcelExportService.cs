using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Services
{
    public class ExcelExportService
    {
        private readonly AppDbContext _context;

        // Fixed left-side info columns always written before the test columns.
        private static readonly (string Header, string Desc)[] InfoColumns =
        {
            ("S.No",                   "Row number"),
            ("DATE OF RECEIPT",        "TOrderTAT.WoIssueDate"),
            ("NAME OF CUSTOMER",       "First line of TOrderTAT.CustAddr"),
            ("ADDRESS",                "Remaining lines of TOrderTAT.CustAddr"),
            ("STORE NEW/RCA/SUP/R DSS","TOrderTAT.SampleRemark"),
            ("MAKE OF DTR",            "TransformerTest.Make"),
            ("CAPACITY(KVA)",          "TransformerTest.KVA"),
            ("SERIAL NO. DTR",         "LotTransformer.SerialNumber"),
            ("DATE OF TESTING",        "TransformerTest.TestDate"),
            ("DATE OF ISSUE",          "TOrderTAT.WoIdate"),
            ("SAMPLE CODE",            "TOrderTAT.SampleCode"),
            ("REPORT NO.",             "TOrderTAT.WoId"),
            ("ULR NO.",                "GenerateULRno.ULRno"),
        };
        private const int INFO_COL_COUNT = 13;

        // Header row indices (1-based)
        private const int ROW_SECTION    = 2;
        private const int ROW_SUBGROUP   = 3;
        private const int ROW_COLHEADERS = 4;
        // Row 5 is the empty spacer row
        private const int ROW_DATA_START = 6;

        // Green used for section header backgrounds — #92D050 (R:146 G:208 B:80)
        private static readonly XLColor GreenFill = XLColor.FromArgb(146, 208, 80);

        public ExcelExportService(AppDbContext context) => _context = context;

        /// <summary>
        /// Exports data in the wide horizontal format (one row per transformer, test types as columns).
        /// Returns total data rows written.
        /// </summary>
        public async Task<int> ExportAsync(
            string filePath,
            DateOnly fromDate, DateOnly toDate,
            IReadOnlyDictionary<string, List<string>> selection)
        {
            // ── 1. Determine active test types in catalog order ────────────────
            var activeTypes = ExportColumnCatalog.TestTypes
                .Where(t => selection.TryGetValue(t.Key, out var sc) && sc.Count > 0)
                .ToList();

            // For each active type, resolve the selected columns in catalog order
            var typeLayouts = activeTypes.Select(t =>
            {
                var sel = selection[t.Key];
                var cols = t.Columns.Where(c => sel.Contains(c.PropertyName)).ToList();
                return (Type: t, Cols: cols);
            }).Where(x => x.Cols.Count > 0).ToList();

            // Compute column start positions (1-based)
            var startCols = new int[typeLayouts.Count];
            int nextCol = INFO_COL_COUNT + 1;
            for (int i = 0; i < typeLayouts.Count; i++)
            {
                startCols[i] = nextCol;
                nextCol += typeLayouts[i].Cols.Count;
            }

            // ── 2. Load base data ─────────────────────────────────────────────
            var testIds = await _context.TransformerTests
                .Where(t => t.TestDate >= fromDate && t.TestDate <= toDate)
                .Select(t => t.Id)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Export");

            if (testIds.Count == 0)
            {
                WriteHeaders(sheet, typeLayouts, startCols);
                workbook.SaveAs(filePath);
                return 0;
            }

            var testMap = await _context.TransformerTests
                .Where(t => testIds.Contains(t.Id))
                .ToDictionaryAsync(t => t.Id);

            var tatList = await _context.TOrderTATs
                .Where(t => t.MainID.HasValue && testIds.Contains(t.MainID!.Value))
                .ToListAsync();
            var tatMap = tatList
                .Where(t => t.MainID.HasValue)
                .ToDictionary(t => (t.MainID!.Value, t.Srno ?? ""), t => t);

            var ulrList = await _context.GenerateULRnos
                .Where(u => testIds.Contains(u.Mainid))
                .ToListAsync();
            var ulrMap = ulrList
                .ToDictionary(u => (u.Mainid, u.Srno ?? ""), u => u.ULRno);

            // ── 3. Load per-test-type data lookups ────────────────────────────
            var lookups = new Dictionary<string, Dictionary<(int TestId, string SrNo), object>>();
            foreach (var (type, _) in typeLayouts)
                lookups[type.Key] = await LoadLookupAsync(type, testIds);

            // Derive the row set from the test-entity lookups — no dependency on the
            // LotTransformer → Lot.MainID chain, which is not always populated.
            var rowKeySet = new HashSet<(int TestId, string SrNo)>();
            foreach (var lkp in lookups.Values)
                foreach (var k in lkp.Keys) rowKeySet.Add(k);
            var rowKeys = rowKeySet.OrderBy(k => k.TestId).ThenBy(k => k.SrNo).ToList();

            // ── 4. Write headers ──────────────────────────────────────────────
            WriteHeaders(sheet, typeLayouts, startCols);

            if (rowKeys.Count == 0)
            {
                workbook.SaveAs(filePath);
                return 0;
            }

            // ── 5. Write data rows ────────────────────────────────────────────
            int dataRow = ROW_DATA_START;
            int rowNum  = 1;

            foreach (var (testId, srNo) in rowKeys)
            {
                if (!testMap.TryGetValue(testId, out var test)) continue;

                tatMap.TryGetValue((testId, srNo), out var tat);
                ulrMap.TryGetValue((testId, srNo), out var ulrNo);

                WriteInfoCells(sheet, dataRow, rowNum++, srNo, test, tat, ulrNo);

                for (int i = 0; i < typeLayouts.Count; i++)
                {
                    var (type, cols) = typeLayouts[i];
                    if (!lookups.TryGetValue(type.Key, out var lkp)) continue;
                    if (!lkp.TryGetValue((testId, srNo), out var entity)) continue;

                    int sc = startCols[i];
                    for (int c = 0; c < cols.Count; c++)
                    {
                        var prop = type.EntityType.GetProperty(cols[c].PropertyName);
                        SetCellValue(sheet.Cell(dataRow, sc + c), prop?.GetValue(entity));
                    }
                }

                dataRow++;
            }

            // ── 6. Format and save ────────────────────────────────────────────
            // Fixed column width (8.43) and header row heights (49.50 pt) to match reference.
            int totalCols = typeLayouts.Count > 0
                ? startCols[^1] + typeLayouts[^1].Cols.Count - 1
                : INFO_COL_COUNT;
            for (int c = 1; c <= totalCols; c++)
                sheet.Column(c).Width = 8.43;
            sheet.Row(ROW_SECTION).Height    = 49.50;
            sheet.Row(ROW_SUBGROUP).Height   = 49.50;
            sheet.Row(ROW_COLHEADERS).Height = 49.50;

            workbook.SaveAs(filePath);
            return dataRow - ROW_DATA_START;
        }

        // ── Header writing ────────────────────────────────────────────────────

        private static void WriteHeaders(
            IXLWorksheet sheet,
            IReadOnlyList<(ExportTestTypeDefinition Type, List<ExportColumnDefinition> Cols)> typeLayouts,
            int[] startCols)
        {
            // Left info columns (S.No .. ULR NO.) have no section/sub-group split, so their
            // header is one cell merged across rows 2-4 — matching the total height of the
            // 3-row section headers to their right.
            WriteInfoColumnHeaders(sheet);

            // Row 2 — section headers (green merged cells, one per distinct SectionName group)
            WriteSectionHeaders(sheet, typeLayouts, startCols);

            // Row 3 — sub-group headers
            WriteSubGroupHeaders(sheet, typeLayouts, startCols);

            // Row 4 — individual column headers
            WriteColumnHeaders(sheet, typeLayouts, startCols);

            // Row 5 — deliberately empty (spacer)

            // Border every header cell, including gaps left by columns with no sub-group
            // text (e.g. "Avg.Oil Temp. °C"), so the whole header block forms one grid.
            int lastCol = typeLayouts.Count > 0
                ? startCols[^1] + typeLayouts[^1].Cols.Count - 1
                : INFO_COL_COUNT;
            var headerRange = sheet.Range(ROW_SECTION, 1, ROW_COLHEADERS, lastCol);
            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void WriteInfoColumnHeaders(IXLWorksheet sheet)
        {
            for (int c = 0; c < INFO_COL_COUNT; c++)
            {
                int col = c + 1;
                sheet.Range(ROW_SECTION, col, ROW_COLHEADERS, col).Merge();
                var cell = sheet.Cell(ROW_SECTION, col);
                cell.Value = InfoColumns[c].Header;
                ApplyColumnHeader(cell);
            }
        }

        private static void WriteSectionHeaders(
            IXLWorksheet sheet,
            IReadOnlyList<(ExportTestTypeDefinition Type, List<ExportColumnDefinition> Cols)> typeLayouts,
            int[] startCols)
        {
            // Build merged section ranges (consecutive types sharing the same SectionName merge)
            var sections = new List<(string Name, int Start, int End)>();
            for (int i = 0; i < typeLayouts.Count; i++)
            {
                int end = startCols[i] + typeLayouts[i].Cols.Count - 1;
                string name = typeLayouts[i].Type.SectionName;
                if (sections.Count > 0 && sections[^1].Name == name)
                    sections[^1] = (name, sections[^1].Start, end);
                else
                    sections.Add((name, startCols[i], end));
            }

            foreach (var (name, start, end) in sections)
            {
                if (end > start) sheet.Range(ROW_SECTION, start, ROW_SECTION, end).Merge();
                var cell = sheet.Cell(ROW_SECTION, start);
                cell.Value = name;
                ApplyGreenHeader(cell);
            }
        }

        private static void WriteSubGroupHeaders(
            IXLWorksheet sheet,
            IReadOnlyList<(ExportTestTypeDefinition Type, List<ExportColumnDefinition> Cols)> typeLayouts,
            int[] startCols)
        {
            for (int i = 0; i < typeLayouts.Count; i++)
            {
                var cols = typeLayouts[i].Cols;
                int sc   = startCols[i];

                // Group consecutive columns with the same non-null SubGroup
                var groups = new List<(string? SubGroup, int Start, int End)>();
                for (int c = 0; c < cols.Count; c++)
                {
                    int colIdx = sc + c;
                    string? sg = cols[c].SubGroup;
                    if (sg != null && groups.Count > 0 && groups[^1].SubGroup == sg)
                        groups[^1] = (sg, groups[^1].Start, colIdx);
                    else
                        groups.Add((sg, colIdx, colIdx));
                }

                foreach (var (sg, start, end) in groups)
                {
                    if (sg == null) continue; // leave blank cells for columns with no sub-group
                    if (end > start) sheet.Range(ROW_SUBGROUP, start, ROW_SUBGROUP, end).Merge();
                    var cell = sheet.Cell(ROW_SUBGROUP, start);
                    cell.Value = sg;
                    cell.Style.Font.Bold = true;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
            }
        }

        private static void WriteColumnHeaders(
            IXLWorksheet sheet,
            IReadOnlyList<(ExportTestTypeDefinition Type, List<ExportColumnDefinition> Cols)> typeLayouts,
            int[] startCols)
        {
            // Test column headers
            for (int i = 0; i < typeLayouts.Count; i++)
            {
                var cols = typeLayouts[i].Cols;
                int sc   = startCols[i];
                for (int c = 0; c < cols.Count; c++)
                {
                    var cell = sheet.Cell(ROW_COLHEADERS, sc + c);
                    cell.Value = cols[c].DisplayLabel;
                    ApplyColumnHeader(cell);
                }
            }
        }

        // ── Info cell writing ─────────────────────────────────────────────────

        private static void WriteInfoCells(
            IXLWorksheet sheet, int row, int rowNum,
            string srNo, TransformerTest test,
            TOrderTAT? tat, string? ulrNo)
        {
            (string custName, string addr) = ParseCustAddr(tat?.CustAddr);

            sheet.Cell(row, 1).Value  = rowNum;
            SetDateCell(sheet.Cell(row, 2),  tat?.WoIssueDate);
            sheet.Cell(row, 3).Value  = custName;
            sheet.Cell(row, 4).Value  = addr;
            sheet.Cell(row, 5).Value  = tat?.SampleRemark ?? "";
            sheet.Cell(row, 6).Value  = test.Make ?? "";
            sheet.Cell(row, 7).Value  = (double)test.KVA;
            sheet.Cell(row, 8).Value  = srNo;
            SetDateOnlyCell(sheet.Cell(row, 9),  test.TestDate);
            SetDateCell(sheet.Cell(row, 10), tat?.WoIdate);
            sheet.Cell(row, 11).Value = tat?.SampleCode ?? "";
            sheet.Cell(row, 12).Value = tat?.WoId ?? "";
            sheet.Cell(row, 13).Value = ulrNo ?? "";
        }

        // ── Test-data lookup loaders ──────────────────────────────────────────

        private async Task<Dictionary<(int, string), object>> LoadLookupAsync(
            ExportTestTypeDefinition type, List<int> testIds)
        {
            List<object> records;

            switch (type.Key)
            {
                case "WindingResistance":
                    records = (await _context.WindingResistanceTests
                        .Where(w => testIds.Contains(w.TransformerTestId))
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "VoltageRatio":
                    records = (await _context.VoltageRatioTests
                        .Where(v => testIds.Contains(v.TransformerTestId))
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "Insulation":
                    records = (await _context.InsulationTests
                        .Where(i => testIds.Contains(i.TransformerTestId))
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "NoLoadLoss":
                    records = (await _context.NoLoadLossTests
                        .Where(n => testIds.Contains(n.TransformerTestId))
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "LoadLoss":
                    records = (await _context.LoadLossTests
                        .Where(l => testIds.Contains(l.TransformerTestId) && l.Percentage50_100 == 0)
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "LoadLoss100":
                    records = (await _context.LoadLossTests
                        .Where(l => testIds.Contains(l.TransformerTestId) && l.Percentage50_100 == 1)
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "InducedOverVoltage":
                    records = (await _context.InducedOverVoltageTests
                        .Where(i => testIds.Contains(i.TransformerTestId))
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "HighVoltage":
                    records = (await _context.HighVoltageTests
                        .Where(h => testIds.Contains(h.TransformerTestId))
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                case "TemperatureRise":
                    records = (await _context.TemperatureRiseTests
                        .Where(t => testIds.Contains(t.TransformerTestId))
                        .ToListAsync()).Cast<object>().ToList();
                    break;

                default:
                    return new Dictionary<(int, string), object>();
            }

            // Build lookup: (TransformerTestId, SerialNumber) -> first record
            return records
                .GroupBy(e => (GetIntProp(e, "TransformerTestId"), GetStrProp(e, "SerialNumber")))
                .ToDictionary(g => g.Key, g => g.First());
        }

        // ── Style helpers ─────────────────────────────────────────────────────

        private static void ApplyGreenHeader(IXLCell cell)
        {
            cell.Style.Fill.BackgroundColor = GreenFill;
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Font.FontSize = 11;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.WrapText   = true;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void ApplyColumnHeader(IXLCell cell)
        {
            cell.Style.Font.Bold = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.WrapText   = true;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        // ── Cell value helpers ────────────────────────────────────────────────

        private static void SetCellValue(IXLCell cell, object? value)
        {
            switch (value)
            {
                case null:              cell.Value = Blank.Value; break;
                case DateTime dt:       SetDateCell(cell, dt); break;
                case DateOnly d:        SetDateOnlyCell(cell, d); break;
                case bool b:            cell.Value = b ? "Yes" : "No"; break;
                case decimal de:        cell.Value = (double)de; break;
                case double dbl:        cell.Value = dbl; break;
                case float f:           cell.Value = (double)f; break;
                case int or long or short:
                    cell.Value = Convert.ToDouble(value); break;
                default:               cell.Value = value.ToString(); break;
            }
        }

        private static void SetDateCell(IXLCell cell, DateTime? dt)
        {
            if (dt.HasValue)
            {
                cell.Value = dt.Value;
                cell.Style.DateFormat.Format = "dd-MM-yyyy";
            }
        }

        private static void SetDateOnlyCell(IXLCell cell, DateOnly d)
        {
            cell.Value = d.ToDateTime(TimeOnly.MinValue);
            cell.Style.DateFormat.Format = "dd-MM-yyyy";
        }

        // ═══════════════════════════════════════════════════════════════════
        // DTR FIXED-FORMAT EXPORT  (matches reference DTR DATA.xlsx exactly)
        // ═══════════════════════════════════════════════════════════════════

        private const int DTR_TOTAL_COLS  = 61;

        // Column positions (1-based)
        private const int C_INFO_END      = 13;
        private const int C_WR_START      = 14;  // Winding Resistance
        private const int C_WR_TEMP       = 14;
        private const int C_WR_HV_START   = 15;
        private const int C_WR_HV_END     = 19;
        private const int C_WR_LV_START   = 20;
        private const int C_WR_LV_END     = 24;
        private const int C_WR_END        = 24;
        private const int C_VR_START      = 25;  // Voltage Ratio
        private const int C_VR_END        = 28;
        private const int C_IR_START      = 29;  // Insulation Resistance
        private const int C_IR_END        = 31;
        private const int C_NLL_START     = 32;  // No Load Loss
        private const int C_NLL_END       = 38;
        private const int C_LL_START      = 39;  // Load Loss
        private const int C_LL_TEMP       = 39;
        private const int C_LL50_START    = 40;
        private const int C_LL50_END      = 45;
        private const int C_LL100_START   = 46;
        private const int C_LL100_END     = 51;
        private const int C_LL_END        = 51;
        private const int C_TL_START      = 52;  // Total Losses
        private const int C_TL_END        = 57;
        private const int C_HV_REM        = 58;  // HV Remark
        private const int C_IOVT_REM      = 59;  // IOVT Remark
        private const int C_AMB_TEMP      = 60;  // Ambient Temp
        private const int C_REL_HUMIDITY  = 61;  // Relative Humidity

        /// <summary>
        /// Exports data in the fixed DTR format matching the reference register.
        /// </summary>
        public async Task<int> ExportDtrFormatAsync(string filePath, DateOnly fromDate, DateOnly toDate)
        {
            // ── 1. Load base data ─────────────────────────────────────────────
            var testIds = await _context.TransformerTests
                .Where(t => t.TestDate >= fromDate && t.TestDate <= toDate)
                .Select(t => t.Id)
                .ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("DTR Data");

            if (testIds.Count == 0)
            {
                WriteDtrHeaders(ws);
                wb.SaveAs(filePath);
                return 0;
            }

            var testMap = await _context.TransformerTests
                .Where(t => testIds.Contains(t.Id))
                .ToDictionaryAsync(t => t.Id);

            var tatMap = (await _context.TOrderTATs
                .Where(t => t.MainID.HasValue && testIds.Contains(t.MainID!.Value))
                .ToListAsync())
                .Where(t => t.MainID.HasValue)
                .ToDictionary(t => (t.MainID!.Value, t.Srno ?? ""), t => t);

            var ulrMap = (await _context.GenerateULRnos
                .Where(u => testIds.Contains(u.Mainid))
                .ToListAsync())
                .ToDictionary(u => (u.Mainid, u.Srno ?? ""), u => u.ULRno);

            // ── 2. Load test-type lookups ─────────────────────────────────────
            static Dictionary<(int, string), T> Lkp<T>(
                List<T> list, Func<T, int> testId, Func<T, string?> srNo)
                => list.GroupBy(x => (testId(x), srNo(x) ?? ""))
                       .ToDictionary(g => g.Key, g => g.First());

            var wrMap  = Lkp(await _context.WindingResistanceTests.Where(x => testIds.Contains(x.TransformerTestId)).ToListAsync(),
                             x => x.TransformerTestId, x => x.SerialNumber);
            var vrMap  = Lkp(await _context.VoltageRatioTests.Where(x => testIds.Contains(x.TransformerTestId)).ToListAsync(),
                             x => x.TransformerTestId, x => x.SerialNumber);
            var irMap  = Lkp(await _context.InsulationTests.Where(x => testIds.Contains(x.TransformerTestId)).ToListAsync(),
                             x => x.TransformerTestId, x => x.SerialNumber);
            var nllMap = Lkp(await _context.NoLoadLossTests.Where(x => testIds.Contains(x.TransformerTestId)).ToListAsync(),
                             x => x.TransformerTestId, x => x.SerialNumber);
            var ll50Map = Lkp(await _context.LoadLossTests.Where(x => testIds.Contains(x.TransformerTestId) && x.Percentage50_100 == 0).ToListAsync(),
                             x => x.TransformerTestId, x => x.SerialNumber);
            var ll100Map = Lkp(await _context.LoadLossTests.Where(x => testIds.Contains(x.TransformerTestId) && x.Percentage50_100 == 1).ToListAsync(),
                             x => x.TransformerTestId, x => x.SerialNumber);
            var hvMap  = Lkp(await _context.HVTestResult.Where(x => testIds.Contains(x.TransformerTestID)).ToListAsync(),
                             x => x.TransformerTestID, x => x.Srno);
            var iovtMap = Lkp(await _context.IOVTTestResults.Where(x => x.MainID.HasValue && testIds.Contains(x.MainID!.Value)).ToListAsync(),
                             x => x.MainID!.Value, x => x.Srno);
            var nllResMap = Lkp(await _context.NLLTestResults.Where(x => x.MainID.HasValue && testIds.Contains(x.MainID!.Value)).ToListAsync(),
                             x => x.MainID!.Value, x => x.Srno);
            var llResMap  = Lkp(await _context.LLTestResults.Where(x => x.MainID.HasValue && testIds.Contains(x.MainID!.Value)).ToListAsync(),
                             x => x.MainID!.Value, x => x.Srno);

            // Derive the row set from the test-entity lookups — no dependency on LotTransformer.
            var dtrRowKeySet = new HashSet<(int, string)>();
            foreach (var k in wrMap.Keys)     dtrRowKeySet.Add(k);
            foreach (var k in vrMap.Keys)     dtrRowKeySet.Add(k);
            foreach (var k in irMap.Keys)     dtrRowKeySet.Add(k);
            foreach (var k in nllMap.Keys)    dtrRowKeySet.Add(k);
            foreach (var k in ll50Map.Keys)   dtrRowKeySet.Add(k);
            foreach (var k in ll100Map.Keys)  dtrRowKeySet.Add(k);
            foreach (var k in hvMap.Keys)     dtrRowKeySet.Add(k);
            foreach (var k in iovtMap.Keys)   dtrRowKeySet.Add(k);
            foreach (var k in nllResMap.Keys) dtrRowKeySet.Add(k);
            foreach (var k in llResMap.Keys)  dtrRowKeySet.Add(k);
            var dtrRowKeys = dtrRowKeySet.OrderBy(k => k.Item1).ThenBy(k => k.Item2).ToList();

            // ── 3. Write headers ──────────────────────────────────────────────
            WriteDtrHeaders(ws);

            if (dtrRowKeys.Count == 0)
            {
                wb.SaveAs(filePath);
                return 0;
            }

            // ── 4. Write data rows ────────────────────────────────────────────
            int dataRow = 6;
            int rowNum  = 1;

            foreach (var (testId, srNo) in dtrRowKeys)
            {
                var    key    = (testId, srNo);

                if (!testMap.TryGetValue(testId, out var test)) continue;

                tatMap.TryGetValue(key,  out var tat);
                ulrMap.TryGetValue(key,  out var ulrNo);
                wrMap .TryGetValue(key,  out var wr);
                vrMap .TryGetValue(key,  out var vr);
                irMap .TryGetValue(key,  out var ir);
                nllMap.TryGetValue(key,  out var nll);
                ll50Map .TryGetValue(key, out var ll50);
                ll100Map.TryGetValue(key, out var ll100);
                hvMap  .TryGetValue(key, out var hv);
                iovtMap.TryGetValue(key, out var iovt);
                nllResMap.TryGetValue(key, out var nllRes);
                llResMap .TryGetValue(key, out var llRes);

                // Info columns (C1-C13)
                var (custName, addr) = ParseCustAddr(tat?.CustAddr);
                ws.Cell(dataRow, 1).Value  = rowNum++;
                SetDateCell(ws.Cell(dataRow, 2),  tat?.WoIssueDate);
                ws.Cell(dataRow, 3).Value  = custName;
                ws.Cell(dataRow, 4).Value  = addr;
                ws.Cell(dataRow, 5).Value  = tat?.SampleRemark ?? "";
                ws.Cell(dataRow, 6).Value  = test.Make ?? "";
                ws.Cell(dataRow, 7).Value  = (double)test.KVA;
                ws.Cell(dataRow, 8).Value  = srNo;
                SetDateOnlyCell(ws.Cell(dataRow, 9),  test.TestDate);
                SetDateCell(ws.Cell(dataRow, 10), tat?.WoIdate);
                ws.Cell(dataRow, 11).Value = tat?.SampleCode ?? "";
                ws.Cell(dataRow, 12).Value = tat?.WoId ?? "";
                ws.Cell(dataRow, 13).Value = ulrNo ?? "";

                // Winding Resistance (C14-C24)
                if (wr != null)
                {
                    SetNum(ws.Cell(dataRow, 14), wr.Temperature);
                    ws.Cell(dataRow, 15).Value = wr.HV_1U ?? "";
                    ws.Cell(dataRow, 16).Value = wr.HV_1V ?? "";
                    ws.Cell(dataRow, 17).Value = wr.HV_1W ?? "";
                    SetNum(ws.Cell(dataRow, 18), wr.hvavg);
                    SetNum(ws.Cell(dataRow, 19), wr.hv75);
                    ws.Cell(dataRow, 20).Value = wr.LV_1U ?? "";
                    ws.Cell(dataRow, 21).Value = wr.LV_1V ?? "";
                    ws.Cell(dataRow, 22).Value = wr.LV_1W ?? "";
                    SetNum(ws.Cell(dataRow, 23), wr.lvavg);
                    SetNum(ws.Cell(dataRow, 24), wr.lv75);
                }

                // Voltage Ratio (C25-C28)
                if (vr != null)
                {
                    SetNum(ws.Cell(dataRow, 25), vr.UV);
                    SetNum(ws.Cell(dataRow, 26), vr.VW);
                    SetNum(ws.Cell(dataRow, 27), vr.WU);
                    ws.Cell(dataRow, 28).Value = vr.VectorDetected ?? "";
                }

                // Insulation Resistance (C29-C31)
                if (ir != null)
                {
                    SetNum(ws.Cell(dataRow, 29), ir.HVE);
                    SetNum(ws.Cell(dataRow, 30), ir.LVE);
                    SetNum(ws.Cell(dataRow, 31), ir.HVLV);
                }

                // No Load Loss (C32-C38)
                if (nll != null)
                {
                    SetNum(ws.Cell(dataRow, 32), nll.Vms);
                    SetNum(ws.Cell(dataRow, 33), nll.VMean);
                    SetNum(ws.Cell(dataRow, 34), nll.IAvg);
                    SetNum(ws.Cell(dataRow, 35), nll.Frequency);
                    SetNum(ws.Cell(dataRow, 36), nll.Losses);
                    ws.Cell(dataRow, 37).Value = nll.PCorr ?? "";
                }
                ws.Cell(dataRow, 38).Value = nllRes?.Result ?? "";

                // Load Loss - combined 50% and 100% on same row (C39-C51)
                if (ll50 != null)
                {
                    SetNum(ws.Cell(dataRow, 39), ll50.Temprature);
                    SetNum(ws.Cell(dataRow, 40), ll50.Freq);
                    SetNum(ws.Cell(dataRow, 41), ll50.V);
                    SetNum(ws.Cell(dataRow, 42), ll50.I3);
                    SetNum(ws.Cell(dataRow, 43), ll50.WAmb);
                    SetNum(ws.Cell(dataRow, 44), ll50.LL1At75);
                    SetNum(ws.Cell(dataRow, 45), ll50.Zamb);
                }
                else if (ll100 != null)
                {
                    // Only 100% exists — still write the ambient temp
                    SetNum(ws.Cell(dataRow, 39), ll100.Temprature);
                }

                if (ll100 != null)
                {
                    SetNum(ws.Cell(dataRow, 46), ll100.Freq);
                    SetNum(ws.Cell(dataRow, 47), ll100.VoltsAt100 ?? ll100.V);
                    SetNum(ws.Cell(dataRow, 48), ll100.I3);
                    SetNum(ws.Cell(dataRow, 49), ll100.WAmb);
                    SetNum(ws.Cell(dataRow, 50), ll100.LL2At75);
                    SetNum(ws.Cell(dataRow, 51), ll100.Z75);
                }

                // Total Losses (C52-C57)
                SetNum(ws.Cell(dataRow, 52), ll100?.Z75);
                ws.Cell(dataRow, 53).Value = llRes?.Result ?? "";

                if (nll != null && ll50 != null && ll50.LL1At75.HasValue &&
                    decimal.TryParse(nll.PCorr, out var pcorr50))
                {
                    ws.Cell(dataRow, 54).Value = (double)(pcorr50 + ll50.LL1At75.Value);
                }
                ws.Cell(dataRow, 55).Value = llRes?.Result ?? "";

                if (nll != null && ll100 != null && ll100.LL2At75.HasValue &&
                    decimal.TryParse(nll.PCorr, out var pcorr100))
                {
                    ws.Cell(dataRow, 56).Value = (double)(pcorr100 + ll100.LL2At75.Value);
                }
                ws.Cell(dataRow, 57).Value = llRes?.Result ?? "";

                // HV Remark (C58), IOVT Remark (C59)
                ws.Cell(dataRow, 58).Value = hv?.Result ?? "";
                ws.Cell(dataRow, 59).Value = iovt?.Result ?? "";

                // Ambient Temp (C60) = same as WR temperature
                SetNum(ws.Cell(dataRow, 60), wr?.Temperature);
                // Relative Humidity (C61) — not currently stored in DB, leave blank

                dataRow++;
            }

            // ── 5. Format and save ────────────────────────────────────────────
            // Fixed column width (8.43) and header row heights (49.50 pt) to match reference.
            for (int c = 1; c <= DTR_TOTAL_COLS; c++)
                ws.Column(c).Width = 8.43;
            ws.Row(2).Height = 49.50;
            ws.Row(3).Height = 49.50;
            ws.Row(4).Height = 49.50;

            wb.SaveAs(filePath);
            return dataRow - 6;
        }

        private static void WriteDtrHeaders(IXLWorksheet ws)
        {
            // ── Row 2: Section headers ────────────────────────────────────────

            // Info columns — individual headers in row 2 (merged rows 2-4 vertically)
            string[] infoHdrs = { "S.No", "DATE OF RECEIPT", "NAME OF CUSTOMER", "ADDRESS",
                                  "STORE NEW/RCA/SUP/RDSS", "MAKE OF DTR", "CAPACITY(KVA)",
                                  "SERIAL NO. DTR", "DATE OF TESTING", "DATE OF ISSUE",
                                  "SAMPLE CODE", "REPORT NO.", "ULR NO." };
            for (int c = 1; c <= 13; c++)
            {
                ws.Range(2, c, 4, c).Merge();
                var cell = ws.Cell(2, c);
                cell.Value = infoHdrs[c - 1];
                ApplyDtrInfoHeader(cell);
            }

            // Test section headers (green, merged horizontally in row 2)
            DtrMergeSection(ws, 2, C_WR_START,   C_WR_END,   "WINDING RESISTANCE");
            DtrMergeSection(ws, 2, C_VR_START,   C_VR_END,   "VOLTAGE RATIO");
            DtrMergeSection(ws, 2, C_IR_START,   C_IR_END,   "INSULATION RESISTANCE");
            DtrMergeSection(ws, 2, C_NLL_START,  C_NLL_END,  "NO LOAD LOSS");
            DtrMergeSection(ws, 2, C_LL_START,   C_LL_END,   "LOAD LOSS");
            DtrMergeSection(ws, 2, C_TL_START,   C_TL_END,   "TOTAL LOSSES");
            // These four are single columns with no sub-header rows — merge the
            // green title down through rows 2-4 like the info columns, instead
            // of leaving unstyled blank cells beneath a thin row-2 title.
            DtrMergeSectionTall(ws, C_HV_REM,        "HV (Remark)");
            DtrMergeSectionTall(ws, C_IOVT_REM,      "IOVT (Remark)");
            DtrMergeSectionTall(ws, C_AMB_TEMP,      "AMBIENT TEMP.°C");
            DtrMergeSectionTall(ws, C_REL_HUMIDITY,  "RELATIVE HUMIDITY%");

            // ── Row 3: Sub-group / column headers ─────────────────────────────

            // Winding Resistance
            DtrSubHdr(ws, 3, C_WR_TEMP, C_WR_TEMP,   "Avg.Oil Temp. °C");
            DtrSubHdr(ws, 3, C_WR_HV_START, C_WR_HV_END, "H.V  (Ω)");
            DtrSubHdr(ws, 3, C_WR_LV_START, C_WR_LV_END, "L.V  (mΩ)");

            // Voltage Ratio — column names go in row 3 (no row 4)
            DtrColHdr(ws, 3, C_VR_START,     "U-V / U-N");
            DtrColHdr(ws, 3, C_VR_START + 1, "V-W / V-N");
            DtrColHdr(ws, 3, C_VR_START + 2, "W-U / W-N");
            DtrColHdr(ws, 3, C_VR_START + 3, "Remark");

            // Insulation — column names in row 3
            DtrColHdr(ws, 3, C_IR_START,     "HV/E(MΩ)");
            DtrColHdr(ws, 3, C_IR_START + 1, "LV/E(MΩ)");
            DtrColHdr(ws, 3, C_IR_START + 2, "HV/LV(MΩ)");

            // No Load Loss — column names in row 3
            DtrColHdr(ws, 3, C_NLL_START,     "Vrms (V)");
            DtrColHdr(ws, 3, C_NLL_START + 1, "Vmean (V)");
            DtrColHdr(ws, 3, C_NLL_START + 2, "Meas.curr.(A)/(mA)");
            DtrColHdr(ws, 3, C_NLL_START + 3, "Test frequency(Hz)");
            DtrColHdr(ws, 3, C_NLL_START + 4, "Pm (W)");
            DtrColHdr(ws, 3, C_NLL_START + 5, "Pc(W)");
            DtrColHdr(ws, 3, C_NLL_START + 6, "Remark");

            // Load Loss
            DtrSubHdr(ws, 3, C_LL_TEMP,     C_LL_TEMP,     "Avg.Oil Temp. °C");
            DtrSubHdr(ws, 3, C_LL50_START,  C_LL50_END,    "50%");
            DtrSubHdr(ws, 3, C_LL100_START, C_LL100_END,   "100%");

            // Total Losses sub-headers in row 3
            DtrColHdr(ws, 3, C_TL_START,     "IMPEDANCE VOLTAGE(%)");
            DtrColHdr(ws, 3, C_TL_START + 1, "Remark");
            DtrColHdr(ws, 3, C_TL_START + 2, "50%");
            DtrColHdr(ws, 3, C_TL_START + 3, "Remark");
            DtrColHdr(ws, 3, C_TL_START + 4, "100%");
            DtrColHdr(ws, 3, C_TL_START + 5, "Remark");

            // ── Row 4: Individual column headers (WR and LL only) ─────────────

            // WR HV sub-group
            DtrColHdr(ws, 4, C_WR_HV_START,     "U-V");
            DtrColHdr(ws, 4, C_WR_HV_START + 1, "V-W");
            DtrColHdr(ws, 4, C_WR_HV_START + 2, "W-U");
            DtrColHdr(ws, 4, C_WR_HV_START + 3, "AVG RESIS.");
            DtrColHdr(ws, 4, C_WR_HV_START + 4, "PHASE RESIS @75 °C");
            // WR LV sub-group
            DtrColHdr(ws, 4, C_WR_LV_START,     "U-N");
            DtrColHdr(ws, 4, C_WR_LV_START + 1, "V-N");
            DtrColHdr(ws, 4, C_WR_LV_START + 2, "W-N");
            DtrColHdr(ws, 4, C_WR_LV_START + 3, "AVG RESIS.");
            DtrColHdr(ws, 4, C_WR_LV_START + 4, "PHASE RESIS @75 °C");

            // LL 50% group
            DtrColHdr(ws, 4, C_LL50_START,     "Test Frecuency");
            DtrColHdr(ws, 4, C_LL50_START + 1, "Meas. Volt (V)");
            DtrColHdr(ws, 4, C_LL50_START + 2, "Meas. Curr (A)");
            DtrColHdr(ws, 4, C_LL50_START + 3, "Pm (W)");
            DtrColHdr(ws, 4, C_LL50_START + 4, "Load Loss @75°C (W)");
            DtrColHdr(ws, 4, C_LL50_START + 5, "%Z @75°C (W)");
            // LL 100% group
            DtrColHdr(ws, 4, C_LL100_START,     "Test Frecuency");
            DtrColHdr(ws, 4, C_LL100_START + 1, "Meas. Volt (V)");
            DtrColHdr(ws, 4, C_LL100_START + 2, "Meas. Curr (A)");
            DtrColHdr(ws, 4, C_LL100_START + 3, "Pm (W)");
            DtrColHdr(ws, 4, C_LL100_START + 4, "Load Loss @75°C (W)");
            DtrColHdr(ws, 4, C_LL100_START + 5, "%Z @75°C (W)");

            // Row 5 is intentionally empty (spacer).

            // Border every header cell, including gaps left by sections that only use
            // row 3 (Voltage Ratio, Insulation, No Load Loss, Total Losses), so the
            // whole header block forms one grid.
            var headerRange = ws.Range(2, 1, 4, DTR_TOTAL_COLS);
            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void DtrMergeSection(IXLWorksheet ws, int row, int c1, int c2, string text)
        {
            if (c2 > c1) ws.Range(row, c1, row, c2).Merge();
            var cell = ws.Cell(row, c1);
            cell.Value = text;
            ApplyGreenHeader(cell);
        }

        private static void DtrMergeSectionTall(IXLWorksheet ws, int col, string text)
        {
            ws.Range(2, col, 4, col).Merge();
            var cell = ws.Cell(2, col);
            cell.Value = text;
            ApplyGreenHeader(cell);
        }

        private static void DtrSubHdr(IXLWorksheet ws, int row, int c1, int c2, string text)
        {
            if (c2 > c1) ws.Range(row, c1, row, c2).Merge();
            var cell = ws.Cell(row, c1);
            cell.Value = text;
            cell.Style.Font.Bold = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.WrapText   = true;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void DtrColHdr(IXLWorksheet ws, int row, int col, string text)
        {
            var cell = ws.Cell(row, col);
            cell.Value = text;
            cell.Style.Font.Bold = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.WrapText   = true;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void ApplyDtrInfoHeader(IXLCell cell)
        {
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(68, 114, 196);
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Font.FontSize = 9;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.WrapText   = true;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void SetNum(IXLCell cell, object? value)
        {
            switch (value)
            {
                case null:            break;
                case decimal d:       cell.Value = (double)d; break;
                case double dbl:      cell.Value = dbl; break;
                case float f:         cell.Value = (double)f; break;
                case int i:           cell.Value = (double)i; break;
                default:              cell.Value = value.ToString(); break;
            }
        }

        // ── Misc helpers ──────────────────────────────────────────────────────

        private static (string Name, string Address) ParseCustAddr(string? custAddr)
        {
            if (string.IsNullOrWhiteSpace(custAddr)) return ("", "");
            var nl = custAddr.IndexOf('\n');
            if (nl < 0) return (custAddr.Trim(), "");
            return (custAddr[..nl].Trim(), custAddr[(nl + 1)..].Trim());
        }

        private static int GetIntProp(object e, string prop) =>
            (int?)e.GetType().GetProperty(prop)?.GetValue(e) ?? 0;

        private static string GetStrProp(object e, string prop) =>
            (string?)e.GetType().GetProperty(prop)?.GetValue(e) ?? "";
    }
}

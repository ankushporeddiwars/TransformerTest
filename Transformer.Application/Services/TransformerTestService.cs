using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class TransformerTestService
    {
        private readonly IWindingResistanceTestRepository _windingResistanceRepo;
        private readonly IVoltageRatioTestRepository _voltageRatioRepo;
        private readonly IInsulationTestRepository _insulationRepo;
        private readonly INoLoadLossTestRepository _noLoadLossRepo;
        private readonly ILoadLossTestRepository _loadLossRepo;
        private readonly IInducedOverVoltageTestRepository _inducedOverVoltageRepo;
        private readonly IHighVoltageTestRepository _highVoltageRepo;
        private readonly ITemperatureRiseTestRepository _temperatureRiseRepo;
        private readonly ILLTestResultRepository _llTestResultRepo;
        private readonly INLLTestResultRepository _nllTestResultRepo;
        private readonly IIOVTTestResultRepository _iovtTestResultRepo;
        private readonly IHVTestResultRepository _hvTestResultRepo;
        private readonly ILogger _logger;

        public TransformerTestService(
            IWindingResistanceTestRepository windingResistanceRepo,
            IVoltageRatioTestRepository voltageRatioRepo,
            IInsulationTestRepository insulationRepo,
            INoLoadLossTestRepository noLoadLossRepo,
            ILoadLossTestRepository loadLossRepo,
            IInducedOverVoltageTestRepository inducedOverVoltageRepo,
            IHighVoltageTestRepository highVoltageRepo,
            ITemperatureRiseTestRepository temperatureRiseRepo,
            ILLTestResultRepository llTestResultRepo,
            INLLTestResultRepository nllTestResultRepo,
            IIOVTTestResultRepository iovtTestResultRepo,
            IHVTestResultRepository hvTestResultRepo,
            ILogger logger)
        {
            _windingResistanceRepo = windingResistanceRepo;
            _voltageRatioRepo = voltageRatioRepo;
            _insulationRepo = insulationRepo;
            _noLoadLossRepo = noLoadLossRepo;
            _loadLossRepo = loadLossRepo;
            _inducedOverVoltageRepo = inducedOverVoltageRepo;
            _highVoltageRepo = highVoltageRepo;
            _temperatureRiseRepo = temperatureRiseRepo;
            _llTestResultRepo = llTestResultRepo;
            _nllTestResultRepo = nllTestResultRepo;
            _iovtTestResultRepo = iovtTestResultRepo;
            _hvTestResultRepo = hvTestResultRepo;
            _logger = logger;
        }

        // When TapChanger == NONE (or a caller just doesn't populate a tap), different call
        // sites hand in different "no tap" spellings — null, "", "-", "N (NOR)", or an already-
        // normalized "0". Compared verbatim in a composite-key lookup, those spellings don't
        // match each other, so the "same" record fails to resolve on the next save and a
        // duplicate gets inserted anyway. Collapse every such spelling to "0" here — the single
        // choke point all tap-keyed saves go through — so what's persisted and what's compared
        // against are always the same value. Mirrors TransformerTestingForm.NormalizeTap.
        private static string NormalizeTap(string? tap)
        {
            if (string.IsNullOrWhiteSpace(tap)) return "0";
            string t = tap.Trim().Replace("(NOR)", "").Trim();
            return (t == "-" || t == "") ? "0" : t;
        }

        // LV side of a Winding Resistance test is only ever physically measured once per
        // serial, on the Normal tap ("3") — every other tap only records its own HV
        // readings. Acquisition can happen in any tap order (Tap 1 before Tap 3, etc.), so
        // the LV fields (LV_1U/V/W, LV_Unit, LV_TestCurrent, lv*phaseinput, lvavg, lv75) have
        // to be kept in sync between whichever row Tap 3 actually lives in and every other
        // tap row for that serial.
        private const string NormalTap = "3";

        private static void CopyLvFields(WindingResistanceTest target, WindingResistanceTest? source)
        {
            target.LV_1U = source?.LV_1U;
            target.LV_1V = source?.LV_1V;
            target.LV_1W = source?.LV_1W;
            target.LV_Unit = source?.LV_Unit;
            target.LV_TestCurrent = source?.LV_TestCurrent;
            target.lvuphaseinput = source?.lvuphaseinput;
            target.lvvphaseinput = source?.lvvphaseinput;
            target.lvwphaseinput = source?.lvwphaseinput;
            target.lvavg = source?.lvavg;
            target.lv75 = source?.lv75;
        }

        public async Task<WindingResistanceTest> SaveWindingResistanceTestAsync(WindingResistanceTest test, bool tapChangerActive = false)
        {
            try
            {
                // Resolve by MainId+LotId+SerialNumber+Tap rather than trusting a caller-supplied Id —
                // same rationale as SaveVoltageRatioTestAsync: with TapChanger != NONE the UI's cached
                // "saved id" can go stale across tap switches, which previously caused inserts (Id==0)
                // instead of updates and produced duplicate rows for the same tap.
                test.Tap = NormalizeTap(test.Tap);
                bool isNormalTap = test.Tap == NormalTap;

                // Saving a non-normal tap: LV columns are read-only in the UI for this tap, but
                // don't trust whatever LV values rode along on the incoming object (stale grid
                // state, a leftover default, etc.) — always resolve them fresh from the Tap 3 row.
                // If Tap 3 hasn't been captured yet, this correctly leaves LV blank rather than
                // inventing a value.
                if (tapChangerActive && !isNormalTap)
                {
                    var tap3 = await _windingResistanceRepo.GetByCompositeKeyWithTapAsync(
                        test.TransformerTestId, test.LotId, test.SerialNumber, NormalTap);
                    CopyLvFields(test, tap3);
                }

                var existing = await _windingResistanceRepo.GetByCompositeKeyWithTapAsync(
                    test.TransformerTestId, test.LotId, test.SerialNumber, test.Tap);
                WindingResistanceTest saved;
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _windingResistanceRepo.UpdateAsync(test);
                    saved = test;
                }
                else
                {
                    saved = await _windingResistanceRepo.AddAsync(test);
                }

                // Saving the normal tap: push its just-saved LV values out to every other tap row
                // already on file for this serial, so a reprint/report reading any tap row directly
                // sees the same LV data without depending on the UI's live "pull from Tap 3" lookup.
                if (tapChangerActive && isNormalTap)
                {
                    var otherTaps = (await _windingResistanceRepo.GetAllBySerialAsync(test.TransformerTestId, test.LotId, test.SerialNumber))
                        .Where(t => NormalizeTap(t.Tap) != NormalTap);
                    foreach (var other in otherTaps)
                    {
                        CopyLvFields(other, saved);
                        await _windingResistanceRepo.UpdateAsync(other);
                    }
                }

                return saved;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveWindingResistanceTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<WindingResistanceTest?> GetWindingResistanceByTapWithLotAsync(int mainId, int lotId, string tap)
        {
            try { return await _windingResistanceRepo.GetByTapWithLotAsync(mainId, lotId, tap); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetWindingResistanceByTapWithLotAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<WindingResistanceTest>> GetWindingResistanceTestsAsync(int transformerTestId)
        {
            try { return await _windingResistanceRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetWindingResistanceTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<WindingResistanceTest>> GetWindingResistancesBySerialAsync(int mainId, int lotId, string serialNumber)
        {
            try { return await _windingResistanceRepo.GetAllBySerialAsync(mainId, lotId, serialNumber); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetWindingResistancesBySerialAsync failed", ex); throw; }
        }

        public async Task<VoltageRatioTest> SaveVoltageRatioTestAsync(VoltageRatioTest test)
        {
            try
            {
                // Resolve the record from MainId+LotId+SerialNumber+TapNumber rather than trusting a
                // caller-supplied Id: when TapChanger != NONE the UI's cached _savedVoltageRatioId can
                // go stale across tap switches, which previously caused inserts (Id==0) instead of
                // updates and produced duplicate rows for the same tap. See SaveLoadLossTestAsync for
                // the same pattern keyed on percentage instead of tap.
                test.TapNumber = NormalizeTap(test.TapNumber);
                var existing = await _voltageRatioRepo.GetByCompositeKeyWithTapAsync(
                    test.TransformerTestId, test.LotId, test.SerialNumber, test.TapNumber);
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _voltageRatioRepo.UpdateAsync(test);
                    return test;
                }
                return await _voltageRatioRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveVoltageRatioTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<VoltageRatioTest>> GetVoltageRatioTestsAsync(int transformerTestId)
        {
            try { return await _voltageRatioRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetVoltageRatioTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<InsulationTest> SaveInsulationTestAsync(InsulationTest test)
        {
            try
            {
                if (test.Id == 0) return await _insulationRepo.AddAsync(test);
                await _insulationRepo.UpdateAsync(test); return test;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveInsulationTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<InsulationTest>> GetInsulationTestsAsync(int transformerTestId)
        {
            try { return await _insulationRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetInsulationTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<NoLoadLossTest> SaveNoLoadLossTestAsync(NoLoadLossTest test)
        {
            try
            {
                var existing = await _noLoadLossRepo.GetByCompositeKeyAsync(test.TransformerTestId, test.LotId, test.SerialNumber);
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _noLoadLossRepo.UpdateAsync(test);
                    return test;
                }
                return await _noLoadLossRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveNoLoadLossTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<NoLoadLossTest>> GetNoLoadLossTestsAsync(int transformerTestId, int lotId, string serialNumber)
        {
            try
            { 
                return await _noLoadLossRepo.GetByTransformerTestNLLAsync(transformerTestId,lotId, serialNumber);
            }
            catch (Exception ex) 
            {
                _logger.LogError($"TransformerTestService: GetNoLoadLossTestsAsync failed for ID={transformerTestId}", ex);
                throw;
            }
        }

        public async Task<LoadLossTest> SaveLoadLossTestAsync(LoadLossTest test)
        {
            try
            {
                // Keyed on Tap as well as Percentage50_100: the old lookup (percentage only) meant
                // saving the same percentage (50%/100%) at a different tap matched the *previous*
                // tap's row and silently overwrote it instead of inserting a new one — same family
                // of bug as SaveVoltageRatioTestAsync/SaveWindingResistanceTestAsync, but corrupting
                // data instead of duplicating it.
                // Same "NONE" spelling problem as NormalizeTap(string) above, just for the int? Tap
                // field here — a caller that never touches Tap leaves it null, which wouldn't equal
                // a previously-saved 0 in an exact-match lookup.
                test.Tap ??= 0;
                var existing = await _loadLossRepo.GetByCompositeKeyWithTapAndPercentageAsync(
                    test.TransformerTestId, test.LotId, test.SerialNumber, test.Tap, test.Percentage50_100);
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _loadLossRepo.UpdateAsync(test);
                    return test;
                }
                return await _loadLossRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveLoadLossTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<LoadLossTest>> GetLoadLossTestsAsync(int transformerTestId)
        {
            try { return await _loadLossRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetLoadLossTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<InducedOverVoltageTest> SaveInducedOverVoltageTestAsync(InducedOverVoltageTest test)
        {
            try
            {
                var existing = await _inducedOverVoltageRepo.GetByCompositeKeyAsync(test.TransformerTestId, test.LotId, test.SerialNumber);
                if (existing != null)
                {
                    test.Id = existing.Id;
                    await _inducedOverVoltageRepo.UpdateAsync(test);
                    return test;
                }
                return await _inducedOverVoltageRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveInducedOverVoltageTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<InducedOverVoltageTest>> GetInducedOverVoltageTestsAsync(int transformerTestId)
        {
            try { return await _inducedOverVoltageRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetInducedOverVoltageTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<HighVoltageTest> SaveHighVoltageTestAsync(HighVoltageTest test)
        {
            try
            {
                var existing = await _highVoltageRepo.GetByCompositeKeyAsync(test.TransformerTestId, test.LotId, test.SerialNumber);
                if (existing != null)
                {
                    test.Id = existing.Id;

                    // Remarks/LVRemarks are written by whichever side (HV/LV) is actually
                    // being tested this run — the other side's field comes in blank (reset
                    // at the start of LoadHVAsync/LoadLVAsync in the caller), so don't let a
                    // blank value here erase a previously saved narrative for the side that
                    // isn't currently under test.
                    if (string.IsNullOrWhiteSpace(test.Remarks))
                        test.Remarks = existing.Remarks;
                    if (string.IsNullOrWhiteSpace(test.LVRemarks))
                        test.LVRemarks = existing.LVRemarks;

                    await _highVoltageRepo.UpdateAsync(test);
                    return test;
                }
                return await _highVoltageRepo.AddAsync(test);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveHighVoltageTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<HighVoltageTest>> GetHighVoltageTestsAsync(int transformerTestId)
        {
            try { return await _highVoltageRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetHighVoltageTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<TestData> LoadTestsByCompositeKeyAsync(int mainId, int lotId, string serialNumber)
        {
            try
            {
                return new TestData
                {
                    // WindingResistanceTest, VoltageRatioTest and LoadLossTest are tap-swept — a serial
                    // can legitimately have several rows (one per tap, or per tap+percentage for Load
                    // Loss). GetByCompositeKeyAsync is a FirstOrDefault and only ever returns one of
                    // them, so wrapping it here silently dropped every other tap's row from TestData: a
                    // tap filter further down the pipeline (e.g. loading Load Loss for tap 3) would then
                    // find nothing and NullReferenceException on code that assumed a match. Fetch every
                    // row for these three instead so all taps are actually visible to the caller.
                    WindingResistanceTests   = await _windingResistanceRepo.GetAllBySerialAsync(mainId, lotId, serialNumber),
                    VoltageRatioTests        = await _voltageRatioRepo.GetAllBySerialAsync(mainId, lotId, serialNumber),
                    InsulationTests          = new[] { await _insulationRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    NoLoadLossTests          = new[] { await _noLoadLossRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    LoadLossTests            = await _loadLossRepo.GetAllBySerialAsync(mainId, lotId, serialNumber),
                    InducedOverVoltageTests  = new[] { await _inducedOverVoltageRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                    HighVoltageTests         = new[] { await _highVoltageRepo.GetByCompositeKeyAsync(mainId, lotId, serialNumber) }.Where(x => x != null).Select(x => x!),
                };
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: LoadTestsByCompositeKeyAsync failed for MainId={mainId} LotId={lotId} Serial={serialNumber}", ex); throw; }
        }

        public async Task<TemperatureRiseTest> SaveTemperatureRiseTestAsync(TemperatureRiseTest test)
        {
            try
            {
                if (test.Id == 0) return await _temperatureRiseRepo.AddAsync(test);
                await _temperatureRiseRepo.UpdateAsync(test); return test;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveTemperatureRiseTestAsync failed for TransformerTestId={test.TransformerTestId}", ex); throw; }
        }

        public async Task<IEnumerable<TemperatureRiseTest>> GetTemperatureRiseTestsAsync(int transformerTestId)
        {
            try { return await _temperatureRiseRepo.GetByTransformerTestIdAsync(transformerTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetTemperatureRiseTestsAsync failed for ID={transformerTestId}", ex); throw; }
        }

        public async Task<TemperatureRiseTest?> GetTemperatureRiseTestByIdAsync(int id)
        {
            try { return await _temperatureRiseRepo.GetByIdAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetTemperatureRiseTestByIdAsync failed for ID={id}", ex); throw; }
        }

        public async Task DeleteTemperatureRiseTestAsync(int id)
        {
            try { await _temperatureRiseRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteTemperatureRiseTestAsync failed for ID={id}", ex); throw; }
        }

        public async Task<TemperatureRiseTestReading> SaveTemperatureRiseTestReadingAsync(TemperatureRiseTestReading reading)
        {
            try
            {
                return reading.Id == 0
                    ? await _temperatureRiseRepo.AddReadingAsync(reading)
                    : await UpdateReadingAndReturn(reading);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveTemperatureRiseTestReadingAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<TemperatureRiseTestReading>> GetTemperatureRiseTestReadingsAsync(int temperatureRiseTestId)
        {
            try { return await _temperatureRiseRepo.GetReadingsByTestIdAsync(temperatureRiseTestId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetTemperatureRiseTestReadingsAsync failed for ID={temperatureRiseTestId}", ex); throw; }
        }

        public async Task DeleteTemperatureRiseTestReadingAsync(int readingId)
        {
            try { await _temperatureRiseRepo.DeleteReadingAsync(readingId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteTemperatureRiseTestReadingAsync failed for ID={readingId}", ex); throw; }
        }

        private async Task<TemperatureRiseTestReading> UpdateReadingAndReturn(TemperatureRiseTestReading reading)
        {
            await _temperatureRiseRepo.UpdateReadingAsync(reading);
            return reading;
        }

        public async Task<LLTestResult> SaveLLTestResultAsync(LLTestResult result)
        {
            try
            {
                // Resolve by MainID+Srno+Lot+TapNo+TestType instead of a blind Id==0 insert — callers
                // (e.g. TransformerTestingForm's SaveLLTestResultAsync) always hand in a fresh object
                // with Id 0, so every retry/re-evaluation of the same tap's Pass/Fail result inserted a
                // new duplicate row. IOVTTestResult/HVTestResult already resolve their existing row this
                // way; LL/NLL had been missed.
                result.TapNo = NormalizeTap(result.TapNo);
                if (result.Id == 0)
                {
                    var existing = await _llTestResultRepo.GetByCompositeKeyWithTapAsync(
                        result.MainID, result.Srno, result.Lot, result.TapNo, result.TestType);
                    if (existing != null) result.Id = existing.Id;
                }
                if (result.Id == 0) return await _llTestResultRepo.AddAsync(result);
                await _llTestResultRepo.UpdateAsync(result); return result;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveLLTestResultAsync failed for MainID={result.MainID}", ex); throw; }
        }
        public async Task<NLLTestResult> SaveNLLTestResultAsync(NLLTestResult result)
        {
            try
            {
                // See SaveLLTestResultAsync — same fix, same reason.
                result.TapNo = NormalizeTap(result.TapNo);
                if (result.Id == 0)
                {
                    var existing = await _nllTestResultRepo.GetByCompositeKeyWithTapAsync(
                        result.MainID, result.Srno, result.Lot, result.TapNo, result.TestType);
                    if (existing != null) result.Id = existing.Id;
                }
                if (result.Id == 0) return await _nllTestResultRepo.AddAsync(result);
                await _nllTestResultRepo.UpdateAsync(result); return result;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveNLLTestResultAsync failed for MainID={result.MainID}", ex); throw; }
        }

        public async Task<IEnumerable<NLLTestResult>> GetNLLTestResultsByMainIdAsync(int mainId)
        {
            try { return await _nllTestResultRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetNLLTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteNLLTestResultAsync(int id)
        {
            try { await _nllTestResultRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteNLLTestResultAsync failed for ID={id}", ex); throw; }
        }
        public async Task<IEnumerable<LLTestResult>> GetLLTestResultsByMainIdAsync(int mainId)
        {
            try { return await _llTestResultRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetLLTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteLLTestResultAsync(int id)
        {
            try { await _llTestResultRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteLLTestResultAsync failed for ID={id}", ex); throw; }
        }

        public async Task<IOVTTestResult> SaveIOVTTestResultAsync(IOVTTestResult result)
        {
            try
            {
                if (result.Id == 0) return await _iovtTestResultRepo.AddAsync(result);
                await _iovtTestResultRepo.UpdateAsync(result); return result;
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveIOVTTestResultAsync failed for MainID={result.MainID}", ex); throw; }
        }

        public async Task<IEnumerable<IOVTTestResult>> GetIOVTTestResultsByMainIdAsync(int mainId)
        {
            try { return await _iovtTestResultRepo.GetByMainIdAsync(mainId); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: GetIOVTTestResultsByMainIdAsync failed for MainID={mainId}", ex); throw; }
        }

        public async Task DeleteIOVTTestResultAsync(int id)
        {
            try { await _iovtTestResultRepo.DeleteAsync(id); }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: DeleteIOVTTestResultAsync failed for ID={id}", ex); throw; }
        }

        // Scoped by TestType ("HV"/"LV") as part of the composite key, so this only ever
        // replaces the row for the side actually under test — HV and LV are always two
        // separate rows.
        public async Task<HVTestResult> SaveHVTestResultAsync(HVTestResult result)
        {
            try
            {
                await _hvTestResultRepo.DeleteByCompositeKeyAsync(result.TransformerTestID, result.Srno, result.Lot, result.TapNo, result.TestType);
                return await _hvTestResultRepo.AddAsync(result);
            }
            catch (Exception ex) { _logger.LogError($"TransformerTestService: SaveHVTestResultAsync failed for MainID={result.TransformerTestID}", ex); throw; }
        }
    }
}

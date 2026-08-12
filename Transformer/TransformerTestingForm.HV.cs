using Communication;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Utility;

namespace Transformer
{
    public partial class TransformerTestingForm
    {
        private bool HV_save_complete = false;
        private bool _hvPendingSave = false;
        public double HVLV_Voltage = 0;
        public double HVLV_leakage = 0;
        private double HVTestTime = 0;
        private double HVTestSetTime = 0;
        private readonly StopWatch _stopWatchHV = new StopWatch();
        private System.Windows.Forms.Timer _timerHVWatch = new System.Windows.Forms.Timer();
        private string HVSeparate1Text = string.Empty;
        private string HVSeparate2Text = string.Empty;
        private double _hvTripVoltage = 0;
        private double _lvTripVoltage = 0;
        private double _hvAmp = 0;
        private double _lvAmp = 0;

        private async Task LoadHVAsync()
        {
            try
            {
                pass_fail = false;
                HVTestTime = 0;
                CurrentTest1 = "a9";
                Curr_Windng = "HV";

                var bulkDetail = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber));
                var tripSettings = (await _trippingSettingsService.GetAllTrippingSettingsAsync()).FirstOrDefault();

                HVSeparate1Text = string.Empty;
                HVSeparate2Text = string.Empty;

                var hvkv = (double)(transformer?.HV_IOVT ?? 0);
                //var lvkv = (double)(transformer?.LV_IOVT ?? 0);

                if (tripSettings != null)
                {
                    double hvKvPct = double.TryParse(tripSettings.Hvkv, out var hk) ? hk : 0;
                    //double lvKvPct = double.TryParse(tripSettings.Lvkv, out var lk) ? lk : 0;
                    _hvTripVoltage = (hvkv * (hvKvPct / 100)) + hvkv;
                    //_lvTripVoltage = (lvkv * (lvKvPct / 100)) + lvkv;

                    _hvAmp = double.TryParse(tripSettings.Hv_Amp, out var ha) ? ha : 0;
                    //_lvAmp = double.TryParse(tripSettings.Lv_Amp, out var la) ? la : 0;
                }

                if (PanelOn)
                {
                    string plcIp = UtilityClass.GetConfig("PlcIP");
                    var plc = new PLCEthernetReadWrite(plcIp, "502");

                    //int lvKvWord = lvkv == 2.5 ? 3 : (int)lvkv;
                    //plc.writeword("40015", lvKvWord);

                    int hvKvWord = hvkv == 2.5 ? 3 : (int)hvkv;
                    plc.writeword("40016", hvKvWord);

                    plc.writeword("40009", 2);

                    lblmsg2.Start = true;
                    lblmsg2.Visible = true;

                    if (_stopWatchHV.Parent == null)
                    {
                        _stopWatchHV.Size = new System.Drawing.Size(160, 50);
                        _stopWatchHV.Location = new System.Drawing.Point(
                            (pnlHV.Width - 160) / 2,
                            (pnlHV.Height - 50) / 2);
                        _stopWatchHV.Text = "00:00:000";
                        _stopWatchHV.Visible = false;
                        pnlHV.Controls.Add(_stopWatchHV);
                        _stopWatchHV.BringToFront();
                    }

                    _timerIOVTWatch.Start();
                    plc.modcom.TCPClose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.LoadHVAsync", ex);
            }
        }

        private async Task LoadLVAsync()
        {
            try
            {
                pass_fail = false;
                HVTestTime = 0;
                CurrentTest1 = "a9";
                Curr_Windng = "LV";
                HVLV_Voltage = 0;
                HVLV_leakage = 0;
                timestart = true;

                var bulkDetail = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber));
                var tripSettings = (await _trippingSettingsService.GetAllTrippingSettingsAsync()).FirstOrDefault();

               // var hvkv = (double)(transformer?.HV_IOVT ?? 0);
                var lvkv = (double)(transformer?.LV_IOVT ?? 0);

                if (tripSettings != null)
                {
                   // double hvKvPct = double.TryParse(tripSettings.Hvkv, out var hk) ? hk : 0;
                    double lvKvPct = double.TryParse(tripSettings.Lvkv, out var lk) ? lk : 0;
                    //_hvTripVoltage = (hvkv * (hvKvPct / 100)) + hvkv;
                    _lvTripVoltage = (lvkv * (lvKvPct / 100)) + lvkv;

                   // _hvAmp = double.TryParse(tripSettings.Hv_Amp, out var ha) ? ha : 0;
                    _lvAmp = double.TryParse(tripSettings.Lv_Amp, out var la) ? la : 0;
                }

                if (PanelOn)
                {
                    string plcIp = UtilityClass.GetConfig("PlcIP");
                    var plc = new PLCEthernetReadWrite(plcIp, "502");

                    int lvKvWord = lvkv == 2.5 ? 3 : (int)lvkv;
                    plc.writeword("40015", lvKvWord);

                    //int hvKvWord = hvkv == 2.5 ? 3 : (int)hvkv;
                    //plc.writeword("40016", hvKvWord);

                    plc.writeword("40009", 8);

                    lblmsg2.Start = true;
                    lblmsg2.Visible = true;

                    if (_stopWatchHV.Parent == null)
                    {
                        _stopWatchHV.Size = new System.Drawing.Size(160, 50);
                        _stopWatchHV.Location = new System.Drawing.Point(
                            (pnlHV.Width - 160) / 2,
                            (pnlHV.Height - 50) / 2);
                        _stopWatchHV.Text = "00:00:000";
                        _stopWatchHV.Visible = false;
                        pnlHV.Controls.Add(_stopWatchHV);
                        _stopWatchHV.BringToFront();
                    }

                    _timerIOVTWatch.Start();
                    plc.modcom.TCPClose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.LoadLVAsync", ex);
            }
        }

        private void SetUIHV(Action a) { if (InvokeRequired) BeginInvoke(a); else a(); }

        // Reported/saved voltage should never read above the transformer's configured
        // HV/LV setpoint — the PLC can momentarily sample a touch above it, but the
        // report must show the setpoint, not the overshoot.
        private static double ClampToDefaultVoltage(double captured, double defaultVoltage) =>
            (defaultVoltage > 0 && captured > defaultVoltage) ? defaultVoltage : captured;

        private async Task TimerHV(CancellationToken ct)
        {
            try
            {
                chktime = 0;

                var bulkDetail = await _transformerService.GetBulkMainDetailAsync(
                    GlobalState.BulkMainID, _currentSerialNumber);

                string winDescG1 = (_WindingPrimary).ToUpper() ?? string.Empty;
                string winDescG2 = (_WindingSecondary).ToUpper() ?? string.Empty;
                double hvDefaultVoltage = (double)(transformer?.HV_IOVT ?? 0);

                if (transformer.TimeVoltageTest != 0)
                {
                    var time = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.TimeVoltageTest));
                    HVTestTime = Convert.ToDouble(time);
                    HVTestSetTime = Convert.ToDouble(time);
                }

                string plcIp = UtilityClass.GetConfig("PlcIP");
                var PLCHv = new PLCEthernetReadWrite(plcIp, "502");

                workcompleted = false;

                do
                {
                    // MCB / winding current trip check (VB: ReadWord("40130") = 1)
                    if (PLCHv.ReadWord("40130") == "1")
                    {
                        GlobalState._HVTrip = true;
                        pass_fail = false;
                        HV_save_complete = false;
                        // timestart only flips false once voltage is confirmed applied (PLC
                        // word 40109) — if it's still true here, the timer never started, so
                        // report 0 seconds and the captured voltage (capped at the configured
                        // default, since it hadn't stabilised on setpoint yet). If timestart is
                        // already false the timer was running — HVSeparate1Text/HVTestTime/
                        // HVLV_Voltage already hold the exact values captured at the last poll
                        // before the trip, so leave them as-is.
                        if (timestart)
                        {
                            HVTestTime = 0;
                            HVLV_Voltage = ClampToDefaultVoltage(HVLV_Voltage, hvDefaultVoltage);
                            HVSeparate1Text = $"a) {HVLV_Voltage:0} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {HVTestTime:0} seconds.";
                        }
                        await SaveHVHighVoltageAsync();
                        if (HV_save_complete)
                            _mcbcurrent = true;
                    }

                    if (!emer && !dead_switch && !_isolator && !_contactor && !_barricade
                        && !_Crane && !_partition && !_system_over_temp)
                    {
                        if (!_system_curr && !_system_volt && !_over_load
                            && !GlobalState._HVTrip && !GlobalState._LVTrip && !_mcbcurrent && !_mastercurrent)
                        {
                            if (PLCHv.ReadWord("40103") == "1")
                            {
                                // Keep refreshing the live voltage/leakage every poll — including
                                // after the timer has started — so that if the test stops mid-run
                                // (point 3) the reported value is the exact reading at the moment
                                // it stopped, not the reading frozen from when the timer started.
                                HVLV_Voltage = Convert.ToDouble(PLCHv.ReadWord("40029")) / 100;
                                HVLV_leakage = Convert.ToDouble(PLCHv.ReadWord("40028")) / 10 * 10;
                                HVSeparate1Text = $"a) {HVLV_Voltage:0} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {HVTestTime:0} seconds.";

                                if (timestart && PLCHv.ReadWord("40109") == "1")
                                {
                                    test_started1 = true;
                                    timestart = false;
                                }
                                SetUIHV(() =>
                                {
                                    TxtHV.Visible = true;
                                    label71.Text = HVLV_Voltage.ToString("0");
                                    label72.Text = HVLV_leakage.ToString();
                                    TxtHV.Text = HVSeparate1Text;
                                });

                                if (test_complte1)
                                {
                                    // Test ran its full configured duration — always report the
                                    // configured default voltage/time (point 2), even if the PLC
                                    // read briefly above the default at some point.
                                    HVLV_Voltage = ClampToDefaultVoltage(HVLV_Voltage, hvDefaultVoltage);
                                    HVTestTime = HVTestSetTime;
                                    HVSeparate1Text = $"a) {HVLV_Voltage:0} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {HVTestTime:0} seconds.";

                                    pass_fail = true;

                                    Thread.Sleep(1000);
                                    PLCHv.writeword("40009", 4);
                                    Thread.Sleep(1000);

                                    // Wait for PLC word 40105 = 1 (ready for next step)
                                    while (PLCHv.ReadWord("40105") != "1")
                                        Thread.Sleep(1000);

                                    GlobalState._TestNo1 += 1;
                                    try { PLCHv.modcom.TCPClose(); } catch { }

                                    HVLV_Voltage = 0;
                                    HVLV_leakage = 0;
                                    timestart = true;
                                    test_complte1 = false;
                                    workcompleted = true;
                                    GlobalState.HVCompleted = true;

                                    // All PLC writes done — defer save to after loop (mirrors TimerLV)
                                    _hvPendingSave = true;
                                }
                            }
                            else
                            {
                                Thread.Sleep(1000);
                                PLCHv.writeword("40009", 8);
                                Thread.Sleep(500);
                                PLCHv.writeword("40009", 32);
                                Thread.Sleep(500);
                                PLCHv.writeword("40009", 0);
                                try { PLCHv.modcom.TCPClose(); } catch { }
                                _con2 = true;
                                timestart = true;
                                test_complte1 = false;
                                workcompleted = true;
                                GlobalState.HVCompleted = true;
                            }
                        }
                        else
                        {
                            Thread.Sleep(1000);
                            PLCHv.writeword("40009", 0);
                            pass_fail = false;
                            if (timestart)
                            {
                                HVTestTime = 0;
                                HVLV_Voltage = ClampToDefaultVoltage(HVLV_Voltage, hvDefaultVoltage);
                                HVSeparate1Text = $"a) {HVLV_Voltage:0} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {HVTestTime:0} seconds.";
                            }
                            await SaveHVHighVoltageAsync();
                            try { PLCHv.modcom.TCPClose(); } catch { }
                            timestart = true;
                            test_complte1 = false;
                            workcompleted = true;
                            GlobalState.HVCompleted = true;
                        }
                    }
                    else
                    {
                        // Emergency / dead-switch
                        Thread.Sleep(1000);
                        PLCHv.writeword("40009", 0);
                        try { PLCHv.modcom.TCPClose(); } catch { }
                        timestart = true;
                        test_complte1 = false;
                        workcompleted = true;
                        GlobalState.HVCompleted = true;
                    }

                } while (!workcompleted);

                workcompleted = false;

                // Deferred save: all PLC writes are complete, TCP is closed — no conflict
                if (_hvPendingSave)
                {
                    _hvPendingSave = false;
                    await SaveHVHighVoltageAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.TimerHV", ex);
            }
        }

        private async Task TimerLV(CancellationToken ct)
        {
            try
            {
                chktime = 0;

                var bulkDetail = await _transformerService.GetBulkMainDetailAsync(
                    GlobalState.BulkMainID, _currentSerialNumber);

                string winDescG1 = (_WindingPrimary).ToUpper() ?? string.Empty;
                string winDescG2 = (_WindingSecondary).ToUpper() ?? string.Empty;
                double lvDefaultVoltage = (double)(transformer?.LV_IOVT ?? 0);

                if (transformer.TimeVoltageTest != 0)
                {
                    var time = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.TimeVoltageTest));
                    HVTestTime = Convert.ToDouble(time);
                    HVTestSetTime = Convert.ToDouble(time);
                }

                string plcIp = UtilityClass.GetConfig("PlcIP");
                var PLCHv = new PLCEthernetReadWrite(plcIp, "502");

                workcompleted = false;

                do
                {
                    // MCB / winding current trip check
                    if (PLCHv.ReadWord("40130") == "1")
                    {
                        GlobalState._LVTrip = true;
                        pass_fail = false;
                        HV_save_complete = false;
                        // timestart only flips false once voltage is confirmed applied (PLC
                        // word 40110) — if it's still true here, the timer never started, so
                        // report 0 seconds and the captured voltage (capped at the configured
                        // default). If timestart is already false the timer was running —
                        // HVSeparate2Text/HVTestTime/HVLV_Voltage already hold the exact values
                        // captured at the last poll before the trip.
                        if (timestart)
                        {
                            HVTestTime = 0;
                            HVLV_Voltage = ClampToDefaultVoltage(HVLV_Voltage, lvDefaultVoltage);
                            HVSeparate2Text = $"b) {HVLV_Voltage:0} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {HVTestTime:0} seconds.";
                        }
                        await SaveHVHighVoltageAsync();
                        if (HV_save_complete)
                            _mcbcurrent = true;
                    }

                    if (!emer && !dead_switch && !_isolator && !_contactor && !_barricade
                        && !_Crane && !_partition && !_system_over_temp)
                    {
                        if (!_system_curr && !_system_volt && !_over_load
                            && !GlobalState._HVTrip && !GlobalState._LVTrip && !_mcbcurrent && !_mastercurrent)
                        {
                            if (PLCHv.ReadWord("40103") == "1")
                            {
                                // Keep refreshing the live voltage/leakage every poll — including
                                // after the timer has started — so that if the test stops mid-run
                                // (point 3) the reported value is the exact reading at the moment
                                // it stopped, not the reading frozen from when the timer started.
                                HVLV_Voltage = Convert.ToDouble(PLCHv.ReadWord("40029")) / 100;
                                HVLV_leakage = Convert.ToDouble(PLCHv.ReadWord("40028")) / 10 * 10;
                                HVSeparate2Text = $"b) {HVLV_Voltage:0} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {HVTestTime:0} seconds.";

                                if (timestart && PLCHv.ReadWord("40110") == "1")
                                {
                                    test_started1 = true;
                                    timestart = false;
                                }
                                SetUIHV(() =>
                                {
                                    TxtLV.Visible = true;
                                    label36.Text = HVLV_Voltage.ToString("0");
                                    label37.Text = HVLV_leakage.ToString();
                                    TxtLV.Text = HVSeparate2Text;
                                });

                                if (test_complte1)
                                {
                                    // Test ran its full configured duration — always report the
                                    // configured default voltage/time (point 2), even if the PLC
                                    // read briefly above the default at some point.
                                    HVLV_Voltage = ClampToDefaultVoltage(HVLV_Voltage, lvDefaultVoltage);
                                    HVTestTime = HVTestSetTime;
                                    HVSeparate2Text = $"b) {HVLV_Voltage:0} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {HVTestTime:0} seconds.";

                                    pass_fail = true;

                                    Thread.Sleep(1000);
                                    PLCHv.writeword("40009", 16);

                                    while (PLCHv.ReadWord("40105") != "1")
                                        Thread.Sleep(1000);
                                    Thread.Sleep(1000);
                                    PLCHv.writeword("40009", 32);

                                    GlobalState._TestNo2 += 1;
                                    try { PLCHv.modcom.TCPClose(); } catch { }

                                    // All PLC writes done — defer save to after loop
                                    _hvPendingSave = true;
                                    timestart = true;
                                    test_complte1 = false;
                                    workcompleted = true;
                                    GlobalState.HVCompleted = true;
                                }
                            }
                            else
                            {
                                Thread.Sleep(1000);
                                PLCHv.writeword("40009", 8);
                                Thread.Sleep(500);
                                PLCHv.writeword("40009", 32);
                                Thread.Sleep(500);
                                PLCHv.writeword("40009", 0);
                                try { PLCHv.modcom.TCPClose(); } catch { }
                                _con2 = true;
                                timestart = true;
                                test_complte1 = false;
                                workcompleted = true;
                                GlobalState.HVCompleted = true;
                            }
                        }
                        else
                        {
                            Thread.Sleep(1000);
                            PLCHv.writeword("40009", 0);
                            // Safety interlock tripped
                            pass_fail = false;
                            if (timestart)
                            {
                                HVTestTime = 0;
                                HVLV_Voltage = ClampToDefaultVoltage(HVLV_Voltage, lvDefaultVoltage);
                                HVSeparate2Text = $"b) {HVLV_Voltage:0} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {HVTestTime:0} seconds.";
                            }
                            await SaveHVHighVoltageAsync();
                            try { PLCHv.modcom.TCPClose(); } catch { }
                            timestart = true;
                            test_complte1 = false;
                            workcompleted = true;
                            GlobalState.HVCompleted = true;
                        }
                    }
                    else
                    {
                        // Emergency / dead-switch
                        Thread.Sleep(1000);
                        PLCHv.writeword("40009", 0);
                        try { PLCHv.modcom.TCPClose(); } catch { }
                        timestart = true;
                        test_complte1 = false;
                        workcompleted = true;
                        GlobalState.HVCompleted = true;
                    }

                } while (!workcompleted);

                workcompleted = false;

                // Deferred save: all PLC writes are complete, TCP is closed — no conflict
                if (_hvPendingSave)
                {
                    _hvPendingSave = false;
                    await SaveHVHighVoltageAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.TimerLV", ex);
            }
        }

        private async Task SaveHVHighVoltageAsync()
        {
            if (_isFrozenHV) return;
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                // Mirror VB: Save_AllTestResultHV("HV", IIf(pass_fail, "Pass", "Fail"))
                // Curr_Windng is "HV" or "LV" depending on which side is currently under
                // test (set in LoadHVAsync/LoadLVAsync) — this save runs from both TimerHV
                // and TimerLV, so the test type must reflect whichever one actually called.
                string result = pass_fail ? "Pass" : "Fail";
                string remark = result == "Pass"
                    ? string.Empty
                    : "Voltage is not stood as specified in the standard.";
                string conclusion = result == "Pass"
                    ? string.Empty
                    : "The sample tested does not comply with the requirements of the clause 10 of IS 2026 (Part-3) 2018 for the test conducted.";

                // Mirror VB: if Fail and _HVTrip, clear Separate2
                if (!pass_fail && GlobalState._HVTrip)
                    HVSeparate2Text = string.Empty;

                await _testManager.SaveHVTestResultAsync(
                    GlobalState.BulkMainID,
                    _currentSerialNumber,
                    _currentLotId.ToString(),
                    Curr_Windng,
                    GlobalState._TapNo2.ToString(),
                    result,
                    remark,
                    conclusion);

                // Save HighVoltageTest -- upsert: Id==0 inserts (HV winding), Id>0 updates (LV winding)
                var test = new HighVoltageTest
                {
                    Id = _savedHighVoltageId,
                    TransformerTestId = GlobalState.BulkMainID,
                    LotId = _currentLotId,
                    SerialNumber = _currentSerialNumber,
                    TestType = Curr_Windng,
                    TestVoltage = (decimal)HVLV_Voltage,
                    TestDuration = (int)HVTestTime,
                    Passed = pass_fail,
                    Remarks = HVSeparate1Text,
                    LVRemarks = HVSeparate2Text
                };
                var saved = await _testManager.SaveHighVoltageAsync(GlobalState.BulkMainID, _currentLotId, _currentSerialNumber, test);
                _savedHighVoltageId = saved.Id;

                // Mirror VB: update bulkmaindet enddate + torder_TAT (Added 5-April-2021)
                await _lotService.SetTestCompletedAsync(_currentSerialNumber, _currentLotId.ToString());
                await _testManager.UpdateTATEndDateAsync(
                    GlobalState.BulkMainID,
                    _currentSerialNumber,
                    _currentLotId.ToString(),
                    GlobalState.UpdatedReportNo);

                HV_save_complete = true;  // VB: set at end of BtnSave_Click (line 752) only on success
                HVTestTime = 0;
            }
            catch (Exception ex)
            {
                HV_save_complete = false;  // VB: stays false if exception occurred mid-save
                _logger.LogError("Error saving HV High Voltage", ex);
            }
            finally { _isSaving = false; }
        }
    }
}

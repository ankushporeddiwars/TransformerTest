using Communication;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using Transformer.Applications.Services;
using Transformer.Utility;

namespace Transformer
{
    public partial class TransformerTestingForm
    {
        // ── HV-specific state fields ──────────────────────────────────────────
        private bool   HVCompleted      = false;
        private bool   HV_save_complete = false;
        private double HVLV_Voltage     = 0;
        private double HVLV_leakage     = 0;
        private double HVTestTime       = 0;
        // TxtSeparate1 / TxtSeparate2 -- dynamic TextBox references in VB; mapped to string fields here
        private string HVSeparate1Text  = string.Empty;
        private string HVSeparate2Text  = string.Empty;
        // VB: hvtrip / lvtrip voltage trip thresholds
        private double _hvTripVoltage   = 0;
        private double _lvTripVoltage   = 0;
        // VB: Hv_amp / LV_amp current trip thresholds
        private double _hvAmp           = 0;
        private double _lvAmp           = 0;
        private async Task LoadHVAsync()
        {
            try
            {
                pass_fail   = false;
                HVTestTime  = 0;

                // VB: FrmBulkMain.SplitContainer2.Panel2.AutoScrollPosition = New Point(0, 50)
                // -- UI scroll not applicable in current architecture

                // VB: FrmBulkIOVSSVW.TimerPLC.Enabled = False / Stop
                // -- IOVT timer stop not applicable; IOVT uses CancellationToken in current architecture

                // VB: CurrentTest1 = "a9"
                // -- CurrentTest1 not in current architecture

                Curr_Windng = "HV";

                // VB: dtbulkmain = GetDataTable("select * from vwbulkmain where srno='...'")
                var bulkDetail = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<TransformerService>() ?? _transformerService)
                        .GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber));

                // VB: dtseperate = GetDataTable("select * from vwbulkseperate where MainID='...'")
                // VB: DtpTestDate.Value = IIf(IsDBNull(dtseperate.Rows(0)("startdate")), Today, ...)
                // -- DtpTestDate not in current architecture; date is set at save time

                HVSeparate1Text = string.Empty;
                HVSeparate2Text = string.Empty;

                // VB: lv1 = 0
                // -- lv1 not in current architecture

                // VB: hvtrip = (hvkv * (trip_settings.hvkv / 100)) + hvkv
                // VB: lvtrip = (lvkv * (trip_settings.lvkv / 100)) + lvkv
                var tripSettings = (await _trippingSettingsService.GetAllTrippingSettingsAsync()).FirstOrDefault();
                double hvKv = (double)(transformer?.HV_IOVT ?? 0);
                double lvKv = (double)(transformer?.LV_IOVT ?? 0);

                if (tripSettings != null)
                {
                    double hvKvPct = double.TryParse(tripSettings.Hvkv, out var hk) ? hk : 0;
                    double lvKvPct = double.TryParse(tripSettings.Lvkv, out var lk) ? lk : 0;
                    _hvTripVoltage = (hvKv * (hvKvPct / 100)) + hvKv;
                    _lvTripVoltage = (lvKv * (lvKvPct / 100)) + lvKv;
                    // VB: Hv_amp / LV_amp
                    _hvAmp = double.TryParse(tripSettings.Hv_Amp, out var ha) ? ha : 0;
                    _lvAmp = double.TryParse(tripSettings.Lv_Amp, out var la) ? la : 0;
                }

                if (PanelOn)
                {
                    string plcIp = UtilityClass.GetConfig("PlcIP");
                    var plc = new PLCEthernetReadWrite(plcIp, "502");

                    // VB: plc.writeword("40015", IIf(lvkv = "2.5", 3, lvkv))
                    int lvKvWord = lvKv == 2.5 ? 3 : (int)lvKv;
                    plc.writeword("40015", lvKvWord);

                    // VB: plc.writeword("40016", IIf(hvkv = "2.5", 3, hvkv))
                    int hvKvWord = hvKv == 2.5 ? 3 : (int)hvKv;
                    plc.writeword("40016", hvKvWord);

                    plc.writeword("40009", 2);

                    // VB: FrmBulkMain.lblmsg2.Start = True / Visible = True
                    lblmsg2.Visible = true;

                    // VB: FrmBulkMain.MyBtnHV.Image = Blink3  -- UI blink not applicable

                    // VB: ThrdHV.Start() -- launch HV test loop
                   
                    // VB: CurrentData1 = 1  -- not in current architecture

                    plc.modcom.TCPClose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.LoadHVAsync", ex);
            }
        }

        // ── HV test loop (converted from VB TimerHV) ─────────────────────────
        private async Task TimerHV(CancellationToken ct)
        {
            try
            {
                chktime = 0;

                // vwbulkmain data -- use already-loaded transformer + bulkDetail
                var bulkDetail = await _transformerService.GetBulkMainDetailAsync(
                    GlobalState.BulkMainID, _currentSerialNumber);

                string winDescG1 = bulkDetail?.win_descg1 ?? string.Empty;
                string winDescG2 = bulkDetail?.win_descg2 ?? string.Empty;

                // hvkv / lvkv / hvtime from transformer entity
                string hvKv   = transformer?.HV_IOVT?.ToString()       ?? string.Empty;
                string lvKv   = transformer?.LV_IOVT?.ToString()       ?? string.Empty;
                HVTestTime    = Convert.ToDouble(transformer?.TimeVoltageTest ?? 0);

                string plcIp  = UtilityClass.GetConfig("PlcIP");
                var PLCHv     = new PLCEthernetReadWrite(plcIp, "502");

                workcompleted = false;

                do
                {
                    // MCB / winding current trip check (VB: ReadWord("40130") = 1)
                    if (PLCHv.ReadWord("40130") == "1")
                    {
                        if (Curr_Windng == "HV")
                        {
                            GlobalState._HVTrip   = true;
                            pass_fail = false;
                        }
                        else if (Curr_Windng == "LV")
                        {
                            GlobalState._LVTrip   = true;
                            pass_fail = false;
                        }

                        // BtnSave_Click -- save HV test result
                        await SaveHVHighVoltageAsync();
                        HV_save_complete = true;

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
                                if (Curr_Windng == "HV")
                                {
                                    if (timestart)
                                    {
                                        HVLV_Voltage = Convert.ToDouble(PLCHv.ReadWord("40029")) / 100;
                                        HVLV_leakage = Convert.ToDouble(PLCHv.ReadWord("40028")) / 10 * 10;
                                        HVSeparate1Text = $"a) {HVLV_Voltage} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {HVTestTime} seconds.";

                                        if (PLCHv.ReadWord("40109") == "1")
                                        {
                                            test_started1 = true;
                                            timestart     = false;
                                        }
                                    }
                                    else
                                    {
                                        HVSeparate1Text = $"a) {HVLV_Voltage} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {HVTestTime} seconds.";
                                    }
                                }
                                else if (Curr_Windng == "LV")
                                {
                                    if (timestart)
                                    {
                                        HVLV_Voltage = Convert.ToDouble(PLCHv.ReadWord("40029")) / 100;
                                        HVLV_leakage = Convert.ToDouble(PLCHv.ReadWord("40028")) / 10 * 10;
                                        HVSeparate2Text = $"b) {HVLV_Voltage} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {HVTestTime} seconds.";

                                        if (PLCHv.ReadWord("40110") == "1")
                                        {
                                            test_started1 = true;
                                            timestart     = false;
                                        }
                                    }
                                    else
                                    {
                                        HVSeparate2Text = $"b) {HVLV_Voltage} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {HVTestTime} seconds.";
                                    }
                                }

                                // Test complete check (PLC word 40111 = 1)
                                if (PLCHv.ReadWord("40111") == "1")
                                {
                                    if (Curr_Windng == "HV")
                                    {
                                        HVSeparate1Text = $"a) {hvKv} kV was applied on {winDescG1} side, keeping {winDescG2} side shorted and earthed for {HVTestTime} seconds.";

                                        // BtnSave_Click -- save HV winding result
                                        await SaveHVHighVoltageAsync();

                                        PLCHv.writeword("40009", 4);

                                        // Wait for PLC word 40105 = 1
                                        while (PLCHv.ReadWord("40105") != "1")
                                            Thread.Sleep(100);

                                        // procwatch1 = Nothing -- not in current architecture
                                        Curr_Windng  = "LV";
                                        HVLV_Voltage = 0;
                                        HVLV_leakage = 0;
                                        PLCHv.writeword("40009", 8);
                                        timestart     = true;
                                        test_complte1 = false;
                                    }
                                    else if (Curr_Windng == "LV")
                                    {
                                        HVSeparate2Text = $"b) {lvKv} kV was applied on {winDescG2} side, keeping {winDescG1} side shorted and earthed for {HVTestTime} seconds.";

                                        pass_fail = true;

                                        // BtnSave_Click -- save LV winding result
                                        await SaveHVHighVoltageAsync();

                                        PLCHv.writeword("40009", 16);

                                        while (PLCHv.ReadWord("40105") != "1")
                                            Thread.Sleep(100);

                                        PLCHv.writeword("40009", 32);
                                        GlobalState._TestNo2 += 1;
                                        PLCHv.modcom.TCPClose();

                                        // CurrentForm1.Name = "" -- not in current architecture
                                        timestart     = true;
                                        test_complte1 = false;
                                        workcompleted = true;
                                        HVCompleted   = true;
                                        // procwatch1 = Nothing -- not in current architecture
                                    }
                                }
                            }
                            else
                            {
                                // PLC 40103 != 1 -- voltage not applied
                                PLCHv.writeword("40009", 8);
                                PLCHv.writeword("40009", 32);
                                PLCHv.writeword("40009", 0);
                                PLCHv.modcom.TCPClose();
                                _con2         = true;
                                timestart     = true;
                                test_complte1 = false;
                                workcompleted = true;
                                HVCompleted   = true;
                            }
                        }
                        else
                        {
                            // Safety interlock tripped
                            pass_fail = false;
                            await SaveHVHighVoltageAsync();
                            PLCHv.writeword("40009", 0);
                            PLCHv.modcom.TCPClose();
                            timestart     = true;
                            test_complte1 = false;
                            workcompleted = true;
                            HVCompleted   = true;
                        }
                    }
                    else
                    {
                        // Emergency / dead-switch
                        PLCHv.writeword("40009", 0);
                        PLCHv.modcom.TCPClose();
                        timestart     = true;
                        test_complte1 = false;
                        workcompleted = true;
                        HVCompleted   = true;
                    }

                } while (!workcompleted);

                workcompleted = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.TimerHV", ex);
            }
        }
    }
}

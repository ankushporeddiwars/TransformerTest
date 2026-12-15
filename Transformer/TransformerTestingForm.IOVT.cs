using Communication;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using Transformer.Applications.Services;
using Transformer.Domain.Entities;
using Transformer.Utility;

namespace Transformer
{
    public partial class TransformerTestingForm
    {
        // ── IOVT-specific state fields ────────────────────────────────────────
        //private IOVComplted _iovtPlc;
        private bool IOVTLoad = false;
        private double IOVTTestSetTime = 0;          // VB: IOVTTestSetTime from bulkmain.IOVTTime
        private int k = 0;          // VB: k counter used in IOVComplted block
        private int kHV = 0;
        private int h1 = 0;          // VB: h1 used after IOVTPageLoadCalled
        private string CurrentTest1 = string.Empty; // VB: CurrentTest1 ("a8"=IOVT, "a9"=HV)
        private bool CurrentData1 = false;      // VB: CurrentData1 (set when test data ready)
        private bool IOVTLoadStarted = false;
        private double IOV_Voltage = 0;
        private double IOV_Frq = 0;
        private double IOV_Curr1 = 0;
        private double IOV_Curr2 = 0;
        private double IOV_curr3 = 0;
        private double IOVTTestTime = 0;
        private double voltagetrip1_U = 0;
        private double voltagetrip1_V = 0;
        private double voltagetrip1_W = 0;
        private double voltagetrip1_AvgVolt_IOVT = 0;
        private double voltagetrip2_U = 0;
        private double voltagetrip2_V = 0;
        private double voltagetrip2_W = 0;
        private int chktime = 0;
        private bool loopcontinous = false;
        private bool test_complte1 = false;
        private bool test_started1 = false;
        private bool timestart = true;
        private bool pass_fail = false;
        private string varstring = string.Empty;
        private PowerAnalyser pa;
        // procwatch1 -- System.Diagnostics.Process not in current architecture

        // ── StopWatch instance (VB: StopWatch1 in FrmBulkIOVSSVW) ─────────────
        // Ptimer, Label48, PnlIOVT are VB designer controls not present in current arch.
        // Countdown logic is handled via StopWatch class; UI controls skipped.
        private readonly StopWatch _stopWatch1 = new StopWatch();

        // Shows a whole number without a trailing ".000" (IOVTTestTime is a duration in
        // seconds that's usually a round number) while still preserving genuinely
        // fractional values.
        private static string FormatTestTime(double value) =>
            value == Math.Truncate(value) ? ((int)value).ToString() : value.ToString("0.###");

        // Set (target) IOVT voltage = 2 × secondary rated voltage (e.g. 433 V → 866 V).
        private double IOVTSetVoltage = 0;
        private double IOVTSetFrequency = 0;

        // Builds the result sentence that is saved to InducedOverVoltageTests.AppliedVoltage
        // and printed on the report.
        //  Pass → set voltage (e.g. 866) and full set time (e.g. 40 s).
        //  Fail → voltage at trip, capped at the set voltage; elapsed time at trip
        //         (0 if the countdown never started, i.e. tripped during ramp-up).
        private string BuildIOVTResultText(bool passed)
        {
            double volt, freq, time;
            if (passed)
            {
                volt = IOVTSetVoltage > 0 ? IOVTSetVoltage : IOV_Voltage;
                freq = IOVTSetFrequency > 0 ? IOVTSetFrequency : IOV_Frq;
                time = IOVTTestSetTime;
            }
            else
            {
                volt = IOVTSetVoltage > 0 ? Math.Min(IOV_Voltage, IOVTSetVoltage) : IOV_Voltage;
                freq = IOV_Frq;
                time = IOVTTestTime;
            }
            static string Num(double v) => v == Math.Truncate(v) ? ((int)v).ToString() : v.ToString("F2");
            return $"Applied {Num(volt)} volts at {Num(freq)} HZ on LV side keeping HV side open for {FormatTestTime(time)} seconds.";
        }

        // Sets the final result text synchronously so SaveHVInducedOverVoltageAsync
        // (which reads txtInducedVoltage) saves the correct value.
        private void SetIOVTResultText(bool passed)
        {
            varstring = BuildIOVTResultText(passed);   // captures the elapsed time first
            if (InvokeRequired) Invoke(() => txtInducedVoltage.Text = varstring);
            else txtInducedVoltage.Text = varstring;

            // On a trip, freeze the countdown at the trip moment. Otherwise it keeps running,
            // finishes later and leaves IsCompleted = true, which the next unit's first watch
            // tick turns into test_complte1 = true (a Pass without the hold time).
            if (!passed) StopIOVTStopWatch();
        }

        private void StopIOVTStopWatch()
        {
            void Stop()
            {
                _stopWatch1.Running = false;
                _stopWatch1.Visible = false;
                _stopWatch1.IsCompleted = false;
            }
            if (InvokeRequired) Invoke(Stop); else Stop();
        }

        // ── Called after Load Loss completes to initialise and start IOVT ────
        public async Task Load_IOVTData()
        {
            try
            {
                string strcon = UtilityClass.GetConfig("ConnectionString");
                var con1 = new SqlConnection(strcon);
                pa = new PowerAnalyser(con1);


                IOVTLoad = false;
                IOVTLoadStarted = false;
                pass_fail = false;
                IOVTTestTime = 0;
                GlobalState.IOVComplted = false;
                GlobalState.IOVTPageLoadCalled = false;
                GlobalState.RTDMsgDisplay = false;
                GlobalState.RTDMsgDisplayMsg = 2;
                loopcontinous = false;
                test_complte1 = false;
                timestart = true;
                CurrentTest1 = "a8";   // VB: CurrentTest1 = "a8" for IOVT
                CurrentData1 = false;

                var bulkDetail = await _transformerService.GetBulkMainDetailAsync(GlobalState.BulkMainID, _currentSerialNumber);

                double secRatedVol = Convert.ToDouble(transformer?.SecondaryVoltage ?? 0);

                var rootValue = await DbScopeAsync(sp =>
                    (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                        .GetMasterValueById(transformer?.Root ?? 0));
                Root3 = Convert.ToDouble(rootValue);

                if (transformer?.Phase != 0)
                {
                    Phase_hv = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService)
                            .GetMasterValueById(transformer.Phase));
                }
                //if (transformer?.Time != 0)
                //{
                //    var iovtTime = await DbScopeAsync(sp =>
                //          (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(Convert.ToInt32(transformer.Time)));
                //    IOVTTestSetTime = Convert.ToDouble(iovtTime);
                //    IOVTTestTime = Convert.ToDouble(iovtTime);
                //}
                IOVTTestSetTime = Convert.ToDouble(transformer.Time);
                // Elapsed hold time — starts at 0 and is advanced by the stopwatch only once
                // the PLC signals the test voltage is reached. A trip before that reports 0 s.
                IOVTTestTime = 0;
                IOVTSetVoltage = secRatedVol * 2;
                IOVTSetFrequency = Convert.ToDouble(transformer?.FrqIOVT ?? 0);
                varstring = string.Empty;   // don't carry over the previous unit's result text
                test_started1 = false;
                StopIOVTStopWatch();        // clear any countdown/completion left from the previous unit
                IOV_Voltage = 0;
                IOV_Frq = 0;
                // TxtIndVol -- build default induced voltage description (vwbulkseperate.induceddesc not in current architecture)
                string iovtFreq = transformer?.FrqIOVT.ToString() ?? "";
                string winDescG1 = (_WindingPrimary).ToUpper() ?? string.Empty;
                string winDescG2 = (_WindingSecondary).ToUpper() ?? string.Empty;
                txtInducedVoltage.Text = $"{secRatedVol * 2} volts at {iovtFreq} HZ was applied on {winDescG1} side, keeping {winDescG2} side open for {FormatTestTime(IOVTTestSetTime)} seconds. Transformer Withstood the test.";
                // DtpTestDate.Value -- startdate from vwbulkseperate not in current architecture

                var tripSettings = (await _trippingSettingsService.GetAllTrippingSettingsAsync()).FirstOrDefault();
                if (tripSettings != null)
                {
                    double iovUVol = double.TryParse(tripSettings.Iov_U_Vol, out var uv) ? uv : 0;
                    double iovVVol = double.TryParse(tripSettings.Iov_V_Vol, out var vv) ? vv : 0;
                    double iovWVol = double.TryParse(tripSettings.Iov_W_Vol, out var wv) ? wv : 0;
                    double iovAvg = double.TryParse(tripSettings.IOVTAvgVolt, out var avg) ? avg : 0;

                    // VB: ((trip% * SecRatedVol) / 100 + SecRatedVol) * 2
                    voltagetrip1_U = (((iovUVol * secRatedVol) / 100) + secRatedVol) * 2;
                    voltagetrip1_V = (((iovVVol * secRatedVol) / 100) + secRatedVol) * 2;
                    voltagetrip1_W = (((iovWVol * secRatedVol) / 100) + secRatedVol) * 2;
                    voltagetrip1_AvgVolt_IOVT = (((iovAvg * secRatedVol) / 100) + secRatedVol) * 2;

                    // VB: voltagetrip2 taken directly from trip settings (raw amp value)
                    voltagetrip2_U = double.TryParse(tripSettings.Iov_U_Curr, out var uc) ? uc : 0;
                    voltagetrip2_V = double.TryParse(tripSettings.Iov_V_Curr, out var vc) ? vc : 0;
                    voltagetrip2_W = double.TryParse(tripSettings.Iov_W_Curr, out var wc) ? wc : 0;
                }

                if (transformer.PTRatioIOVT != 0)
                {
                    var ptVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.PTRatioIOVT));
                    txtinducedptr.Text = ptVal ?? "";
                }
                if (transformer.CTRatioIOVT != 0)
                {
                    var ctVal = await DbScopeAsync(sp =>
                        (sp?.GetRequiredService<MasterDataService>() ?? _masterDataService).GetMasterValueById(transformer.CTRatioIOVT));
                    txtinducedctr.Text = ctVal ?? "";
                }
                PTR = PtrCtr(txtinducedptr.Text);
                CTR = PtrCtr(txtinducedctr.Text);

                if (PanelOn)
                {
                    lblmsg2.Visible = true;
                    lblmsg2.Start = true;

                    // Add StopWatch to pnlHV so it renders on UI
                    if (_stopWatch1.Parent == null)
                    {
                        _stopWatch1.Size = new System.Drawing.Size(160, 50);
                        _stopWatch1.Location = new System.Drawing.Point(
                            (pnlHV.Width - 160) / 2,
                            (pnlHV.Height - 50) / 2);
                        _stopWatch1.Text = "00:00:000";
                        _stopWatch1.Visible = false;
                        pnlHV.Controls.Add(_stopWatch1);
                        _stopWatch1.BringToFront();
                    }

                    TimerPLC_IOVT.Interval = 500;
                    TimerPLC_IOVT.Start();
                    _timerIOVTWatch.Start();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Load_IOVTData", ex);
            }
        }

        // ── IOVT timer tick ───────────────────────────────────────────────────
        private async Task TimerPLC_IOVT_Tick(CancellationToken ct)
        {
            try
            {
                string plcIp = UtilityClass.GetConfig("PlcIP");

            CheckRTDRemoved:
                if (!IOVTLoad)
                {
                    GlobalState.RTDMsgDisplay = true;
                    await Task.Run(() =>
                    {
                        while (!(GlobalState.RTDMsgDisplay == false && GlobalState.RTDMsgDisplayMsg == 2))
                        {
                            Thread.Sleep(100);
                        }
                    });
                    IOVTLoad = true;
                }
                else if (!IOVTLoadStarted)
                {
                    var plcInit = new PLCEthernetReadWrite(plcIp, "502");
                    plcInit.writeword("40049", (int)(Convert.ToSingle(transformer?.SecondaryVoltage ?? 0) * 2));
                    plcInit.writeword("40013", (int)(transformer?.SecondaryVoltage ?? 0));
                    plcInit.writeword("40005", 16);
                    plcInit.writeword("40008", 1);
                    plcInit.modcom.TCPClose();
                    IOVTLoadStarted = true;
                }

                if (!(IOVTLoad && IOVTLoadStarted))
                    goto CheckRTDRemoved;

                // Instrument setup
                var instrumentSettings = await _instrumentSettingsService.GetAllInstrumentSettingsAsync();
                var paInstrument = instrumentSettings.FirstOrDefault(x => x.IsEnabled && x.InstrumentType == "Power Analyzer");
                PTR = PtrCtr(txtinducedptr.Text);
                CTR = PtrCtr(txtinducedctr.Text);
                if (paInstrument != null)
                {
                    switch (paInstrument.InstrumentType)
                    {
                        case "Power Analyzer":
                            pa?.senddata(Phase_hv == "Single" ? ":INPUT:WIRING P1W3" : ":INPUT:WIRING P3W4");
                            pa?.senddata(":INPUT:VOLTAGE:AUTO 1");
                            pa?.senddata($":INPUT:SCALING:VT:ALL {PTR}");
                            pa?.senddata($":INPUT:SCALING:CT:ALL {CTR}");
                            pa?.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                            break;
                    }
                }

                var PLCIov = new PLCEthernetReadWrite(plcIp, "502");
                chktime = 0;
                loopcontinous = false;

                do
                {
                    if (!emer && !dead_switch && !_isolator && !_contactor && !_barricade
                        && !_Crane && !_partition && !_system_over_temp)
                    {
                        if (!_system_curr && !_system_volt && !_over_load
                            && !GlobalState._HVTrip && !GlobalState._LVTrip && !_mcbcurrent && !_mastercurrent)
                        {
                            if (PLCIov.ReadWord("40103") == "1")
                            {
                                if (PLCIov.ReadWord("40108") == "1" && timestart)
                                {
                                    test_started1 = true;
                                    timestart = false;
                                }

                                if (pa != null)
                                {
                                    pa?.GetData_wt230();
                                    IOV_Voltage = Phase_hv == "Three" ? Convert.ToDouble(pa?.get_Vavg(Root3)) : Convert.ToDouble(pa?.V1);
                                    IOV_Frq = Convert.ToDouble(pa?.Frq);
                                    if (double.TryParse(pa?.C1?.ToString(), out double c1) && c1 != 0) IOV_Curr1 = c1;
                                    if (double.TryParse(pa?.C2?.ToString(), out double c2) && c2 != 0) IOV_Curr2 = c2;
                                    if (double.TryParse(pa?.C3?.ToString(), out double c3) && c3 != 0) IOV_curr3 = c3;
                                }
                                else
                                {
                                    // PA not connected — hardcoded test values for instrument-free testing
                                    IOV_Voltage = Phase_hv == "Three" ? 415.0 : 240.0;
                                    IOV_Frq = 100.0;
                                    IOV_Curr1 = 1.5;
                                    IOV_Curr2 = 1.5;
                                    IOV_curr3 = 1.5;
                                }

                                // Continuous live UI update on every poll cycle
                                void SetUIIovt(Action a) { if (InvokeRequired) BeginInvoke(a); else a(); }
                                SetUIIovt(() =>
                                {
                                    TxtLV.Visible = true;
                                    lbl_iov_curr1.Text = IOV_Curr1.ToString("0.00");
                                    lbl_iov_curr2.Text = IOV_Curr2.ToString("0.00");
                                    lbl_iov_curr3.Text = IOV_curr3.ToString("0.00");
                                    if (!string.IsNullOrEmpty(varstring))
                                        txtInducedVoltage.Text = varstring;
                                });

                                if (test_complte1)
                                {
                                    Thread.Sleep(1000);
                                    PLCIov.writeword("40005", 32);
                                    pass_fail = true;
                                    Thread.Sleep(500);
                                    pa?.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                    Thread.Sleep(500);
                                    TimerPLC_IOVT.Stop();
                                    GlobalState._TestNo2 += 1;
                                    Thread.Sleep(1000);
                                    while (PLCIov.ReadWord("40105") != "1")
                                        Thread.Sleep(500);

                                    pa?.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                    pa?.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                                    pa?.tmctl.Finish(0);
                                    Thread.Sleep(500);
                                    PLCIov.writeword("40005", 0);

                                    SetIOVTResultText(passed: true);
                                    await Save_AllTestResultIOVT("IOVT", "Pass");
                                    await SaveHVInducedOverVoltageAsync();

                                    timestart = true;
                                    test_complte1 = false;
                                    loopcontinous = true;

                                    if (HTHT.Count > GlobalState._TestNo2 || HTHT.Count != GlobalState._TestNo2)
                                        GlobalState.IOVTPageLoadCalled = true;
                                    else
                                    {
                                        GlobalState.IOVComplted = true;
                                        PLCIov.modcom.TCPClose();
                                    }
                                }
                                else
                                {
                                    // PLC writes using PA values — use IOV_Voltage when pa is null
                                    double v1 = pa != null ? Convert.ToDouble(pa?.V1) : IOV_Voltage;
                                    double v2 = pa != null ? Convert.ToDouble(pa?.V2) : IOV_Voltage;
                                    double v3 = pa != null ? Convert.ToDouble(pa?.V3) : IOV_Voltage;
                                    double vAvgRaw = pa != null ? Convert.ToDouble(pa?.get_Vavg(1.732)) : IOV_Voltage;

                                    PLCIov.writeword("40071", (int)(v1 < 32769 ? v1 * 10 : 0));
                                    PLCIov.writeword("40073", (int)(v2 < 32769 ? v2 * 10 : 0));
                                    PLCIov.writeword("40075", (int)(v3 < 32769 ? v3 * 10 : 0));
                                    PLCIov.writeword("40083", (int)(vAvgRaw < 32769 ? vAvgRaw * 10 : 0));
                                    PLCIov.writeword("40077", (int)(IOV_Curr1 < 32769 ? IOV_Curr1 * 100 : 0));
                                    PLCIov.writeword("40079", (int)(IOV_Curr2 < 32769 ? IOV_Curr2 * 100 : 0));
                                    PLCIov.writeword("40081", (int)(IOV_curr3 < 32769 ? IOV_curr3 * 100 : 0));
                                    Thread.Sleep(800);

                                    double uAvgForTripping = IOV_Voltage;

                                    if (Phase_hv == "Three")
                                    {
                                        bool currentTrip = IOV_Curr1 > voltagetrip2_U
                                                        || IOV_Curr2 > voltagetrip2_V
                                                        || IOV_curr3 > voltagetrip2_W;

                                        if (!currentTrip)
                                        {
                                            if (uAvgForTripping < voltagetrip1_AvgVolt_IOVT)
                                            {
                                                if (IOV_Voltage > 0)
                                                    varstring = $"Applied {IOV_Voltage:F2} volts at {IOV_Frq:F2} HZ on LV side keeping HV side open for {FormatTestTime(IOVTTestTime)} seconds.";
                                            }
                                            else
                                                await HandleOverVoltageTrip_Three(PLCIov, uAvgForTripping);
                                        }
                                        else
                                            await HandleOverCurrentTrip_Three(PLCIov);
                                    }
                                    else if (Phase_hv == "Single")
                                    {
                                        if (IOV_Curr1 < voltagetrip2_U)
                                        {
                                            if (uAvgForTripping < voltagetrip1_U)
                                            {
                                                if (IOV_Voltage > 0)
                                                    varstring = $"Applied {IOV_Voltage:F2} volts at {IOV_Frq:F2} HZ on LV side keeping HV side open for {FormatTestTime(IOVTTestTime)} seconds.";
                                            }
                                            else
                                                await HandleOverVoltageTrip_Single(PLCIov);
                                        }
                                        else
                                            await HandleOverCurrentTrip_Single(PLCIov);
                                    }
                                }
                            }
                            else
                            {
                                Thread.Sleep(500);
                                PLCIov.writeword("40005", 32);
                                Thread.Sleep(500);
                                PLCIov.writeword("40005", 0);
                                timestart = true;
                                test_complte1 = false;
                                loopcontinous = true;
                                GlobalState.IOVComplted = true;
                                _con2 = true;
                                pa?.tmctl.Finish(0);
                            }
                        }
                        else
                        {
                            pass_fail = false;
                            Thread.Sleep(500);
                            PLCIov.writeword("40005", 0);
                            SetIOVTResultText(passed: false);
                            await Save_AllTestResultIOVT("IOVT", "Fail");
                            await SaveHVInducedOverVoltageAsync();
                            timestart = true;
                            test_complte1 = false;
                            loopcontinous = true;
                            GlobalState.IOVComplted = true;
                            pa?.tmctl.Finish(0);
                        }
                    }
                    else
                    {
                        Thread.Sleep(500);
                        PLCIov.writeword("40005", 0);
                        timestart = true;
                        test_complte1 = false;
                        loopcontinous = true;
                        GlobalState.IOVComplted = true;
                        pa?.tmctl.Finish(0);
                    }

                } while (!loopcontinous);

                loopcontinous = false;
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.TimerPLC_IOVT_Tick", ex);
            }
        }

        // ── Trip helpers ──────────────────────────────────────────────────────

        // Routes IOVT trips through the shared FrmHVMessageBox (instead of a bare
        // MessageBox) so its "Reset" button can clear PLC word 40010 and the
        // _indvoltrip_vol/_indvoltrip_cur flags — otherwise those flags stay stuck
        // true forever and HVSequenceShouldStop() permanently blocks the HV sequence.
        // Called from a Task.Run background thread, so it must marshal to the UI thread.
        private void ShowHvTripMessage(string text)
        {
            this.BeginInvoke(() =>
            {
                if (hvmsgBox == null || hvmsgBox.IsDisposed)
                    hvmsgBox = new FrmHVMessageBox();
                hvmsgBox.Label1.Text = text;
                if (!hvmsgBox.Visible)
                {
                    hvmsgBox.Show(this);
                    hvmsgBox.BringToFront();
                }
            });
        }

        private async Task HandleOverVoltageTrip_Three(PLCEthernetReadWrite PLCIov, double uAvg)
        {
            PLCIov.writeword("40005", 32);
            PLCIov.writeword("40010", 1);
            GlobalState.vbtrip = true;
            GlobalState._indvoltrip_vol = true;
            pass_fail = false;
            pa?.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
            Thread.Sleep(100);

            double perErr = voltagetrip1_AvgVolt_IOVT != 0
                ? ((uAvg - voltagetrip1_AvgVolt_IOVT) / voltagetrip1_AvgVolt_IOVT) * 100 : 0;

            await _faultDataService.LogFaultAsync(GlobalState.SerialNo1, "Voltage", "Over Voltage Trip",
                transformer?.KVA.ToString() ?? "", voltagetrip1_AvgVolt_IOVT.ToString(),
                $"{uAvg:F2}", perErr, "Induced Over Voltage Test");

            SetIOVTResultText(passed: false);
            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            ShowHvTripMessage("Over Voltage Trip");
            pa?.tmctl.Finish(0);
            TimerPLC_IOVT.Stop();
            timestart = true;
            test_complte1 = false;
            loopcontinous = true;
            GlobalState.IOVComplted = true;
            chktime++;
        }

        private async Task HandleOverCurrentTrip_Three(PLCEthernetReadWrite PLCIov)
        {
            double currTripRatedCurr = (LVratedCurrA / 2) * 0.02;
            PLCIov.writeword("40010", 1);
            PLCIov.writeword("40005", 32);
            GlobalState.vbtrip = true;
            GlobalState._indvoltrip_cur = true;
            pass_fail = false;
            pa?.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
            Thread.Sleep(100);

            string tripPhase = IOV_Curr1 > voltagetrip2_U ? "R Phase Over Current Trip"
                             : IOV_Curr2 > voltagetrip2_V ? "Y Phase Over Current Trip"
                             : "B Phase Over Current Trip";
            double tripCurr = IOV_Curr1 > voltagetrip2_U ? IOV_Curr1
                             : IOV_Curr2 > voltagetrip2_V ? IOV_Curr2 : IOV_curr3;
            double tripLimit = IOV_Curr1 > voltagetrip2_U ? voltagetrip2_U
                             : IOV_Curr2 > voltagetrip2_V ? voltagetrip2_V : voltagetrip2_W;
            double perErr = currTripRatedCurr != 0
                ? ((tripCurr - currTripRatedCurr) / currTripRatedCurr) * 100 : 0;

            await _faultDataService.LogFaultAsync(GlobalState.SerialNo1, "Current", tripPhase,
                transformer?.KVA.ToString() ?? "", tripLimit.ToString(),
                tripCurr.ToString(), perErr, "Induced Over Voltage Test");

            SetIOVTResultText(passed: false);
            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            ShowHvTripMessage(tripPhase);
            timestart = true;
            test_complte1 = false;
            loopcontinous = true;
            GlobalState.IOVComplted = true;
            pa?.tmctl.Finish(0);
            TimerPLC_IOVT.Stop();
            chktime++;
        }

        private async Task HandleOverVoltageTrip_Single(PLCEthernetReadWrite PLCIov)
        {
            PLCIov.writeword("40005", 32);
            PLCIov.writeword("40010", 1);
            pa?.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
            Thread.Sleep(100);
            GlobalState.vbtrip = true;
            GlobalState._indvoltrip_vol = true;
            pass_fail = false;

            double secRatedVol = Convert.ToDouble(transformer?.SecondaryVoltage ?? 0);
            double perErr = secRatedVol != 0 ? ((voltagetrip1_U - secRatedVol) / secRatedVol) * 100 : 0;

            await _faultDataService.LogFaultAsync(GlobalState.SerialNo1, "Voltage", "Over Voltage Trip",
                transformer?.KVA.ToString() ?? "", (secRatedVol * 2).ToString(),
                voltagetrip1_U.ToString(), perErr, "Induced Over Voltage Test");

            SetIOVTResultText(passed: false);
            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            ShowHvTripMessage("Over Voltage Trip");
            timestart = true;
            test_complte1 = false;
            loopcontinous = true;
            GlobalState.IOVComplted = true;
            pa?.tmctl.Finish(0);
            TimerPLC_IOVT.Stop();
            chktime++;
        }

        private async Task HandleOverCurrentTrip_Single(PLCEthernetReadWrite PLCIov)
        {
            PLCIov.writeword("40010", 1);
            PLCIov.writeword("40005", 32);
            GlobalState.vbtrip = true;
            GlobalState._indvoltrip_cur = true;
            pass_fail = false;
            pa?.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
            Thread.Sleep(100);

            double secRatedCur = LVratedCurrA;
            double perErr = secRatedCur != 0 ? ((voltagetrip2_U - secRatedCur) / secRatedCur) * 100 : 0;

            await _faultDataService.LogFaultAsync(GlobalState.SerialNo1, "Current", "Over Current Trip",
                transformer?.KVA.ToString() ?? "", secRatedCur.ToString(),
                voltagetrip2_U.ToString(), perErr, "Induced Over Voltage Test");

            SetIOVTResultText(passed: false);
            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            ShowHvTripMessage("Over Current Trip");
            timestart = true;
            test_complte1 = false;
            loopcontinous = true;
            GlobalState.IOVComplted = true;
            pa?.tmctl.Finish(0);
            TimerPLC_IOVT.Stop();
            chktime++;
        }

        // ── Save IOVT result ──────────────────────────────────────────────────
        private async Task Save_AllTestResultIOVT(string testType, string result)
        {
            try
            {
                string remark = string.Empty;
                string conclusion = string.Empty;

                if (result != "Pass")
                {
                    remark = "Test Voltage is not withstood as specified in the standard.";
                    conclusion = "The sample tested does not comply with the requirements of the clause 11.2 of IS 2026 (Part-3) 2018 for the test conducted.";
                }

                await _testManager.SaveIOVTTestResultAsync(
                    mainId: GlobalState.BulkMainID,
                    srno: _currentSerialNumber,
                    lot: _currentLotId.ToString(),
                    testType: testType,
                    tapNo: GlobalState._TapNo2.ToString(),
                    result: result,
                    remark: remark,
                    conclusion: conclusion);
            }
            catch (Exception ex)
            {
                _logger.LogError("Save_AllTestResultIOVT", ex);
            }
        }
    }
}

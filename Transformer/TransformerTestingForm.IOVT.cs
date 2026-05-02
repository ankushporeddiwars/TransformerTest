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

                IOVTTestTime = Convert.ToDouble(transformer?.Time ?? 0);

                // TxtIndVol -- build default induced voltage description (vwbulkseperate.induceddesc not in current architecture)
                string iovtFreq = transformer?.FrqIOVT.ToString() ?? "";
                int winDescG1 = transformer.WindingPrimary;
                int winDescG2 = transformer.WindingSecondary;
                txtInducedVoltage.Text = $"{secRatedVol * 2} volts at {iovtFreq} HZ was applied on {winDescG1} side, keeping {winDescG2} side open for {IOVTTestTime} seconds. Transformer Withstood the test.";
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

                // PTR / CTR via PtrCtr helper -- VB: TxtCTR.Text = IovtCT, PTR = PtrCtr(TxtPTR.Text)
                string iovtCT = transformer?.CTRatioIOVT?.ToString() ?? "";
                string iovtPT = transformer?.PTRatioIOVT?.ToString() ?? "";
                CTR = PtrCtr(iovtCT);
                PTR = PtrCtr(iovtPT);

                if (PanelOn)
                {
                    lblmsg2.Visible = true;
                    // lblmsg2.Start = true; -- Start property not found on lblmsg2
                    // FrmBulkMain.MyBtnIOVT.Image = Blink3; -- not in current architecture
                    TimerPLC_IOVT.Interval = 500;
                    TimerPLC_IOVT.Start();
                    // Start the parallel watch timer (VB: FrmBulkIOVSSVW second timer)
                    _timerIOVTWatch.Start();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Load_IOVTData", ex);
            }
        }

        // ── IOVT timer tick ───────────────────────────────────────────────────
        private async void TimerPLC_IOVT_Tick(CancellationToken ct)
        {
            try
            {
                string plcIp = UtilityClass.GetConfig("PlcIP");

            CheckRTDRemoved:
                if (!IOVTLoad)
                {
                    GlobalState.RTDMsgDisplay = true;
                    while (!(GlobalState.RTDMsgDisplay == false && GlobalState.RTDMsgDisplayMsg == 2))
                    {
                        Application.DoEvents();
                        Thread.Sleep(100);
                    }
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
                PTR = 10;
                CTR = 2;
                if (paInstrument != null)
                {
                    switch (paInstrument.InstrumentType)
                    {
                        case "Power Analyzer":
                            pa.senddata(Phase_hv == "Single" ? ":INPUT:WIRING P1W3" : ":INPUT:WIRING P3W4");
                            pa.senddata(":INPUT:VOLTAGE:AUTO 1");
                            pa.senddata($":INPUT:SCALING:VT:ALL {PTR}");
                            pa.senddata($":INPUT:SCALING:CT:ALL {CTR}");
                            pa.senddata(":INPUT:SCALING:SFACtor:ALL 1");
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

                                pa.GetData_wt230();
                                IOV_Voltage = Phase_hv == "Three" ? Convert.ToDouble(pa.get_Vavg(Root3)) : Convert.ToDouble(pa.V1);
                                IOV_Frq = Convert.ToDouble(pa.Frq);
                                if (double.TryParse(pa.C1?.ToString(), out double c1) && c1 != 0) IOV_Curr1 = c1;
                                if (double.TryParse(pa.C2?.ToString(), out double c2) && c2 != 0) IOV_Curr2 = c2;
                                if (double.TryParse(pa.C3?.ToString(), out double c3) && c3 != 0) IOV_curr3 = c3;

                                if (test_complte1)
                                {
                                    PLCIov.writeword("40005", 32);
                                    pass_fail = true;
                                    varstring = $"Applied {IOV_Voltage:F2} volts at {IOV_Frq} HZ for {IOVTTestTime} seconds.";

                                    await Save_AllTestResultIOVT("IOVT", "Pass");
                                    await SaveHVInducedOverVoltageAsync();

                                    pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                    Thread.Sleep(100);
                                    TimerPLC_IOVT.Stop();
                                    GlobalState._TestNo2 += 1;

                                    while (PLCIov.ReadWord("40105") != "1")
                                        Thread.Sleep(100);

                                    pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
                                    pa.senddata(":INPUT:SCALING:SFACtor:ALL 1");
                                    pa.tmctl.Finish(0);
                                    PLCIov.writeword("40005", 0);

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
                                    PLCIov.writeword("40071", (int)(Convert.ToDouble(pa.V1)   < 32769 ? Convert.ToDouble(pa.V1)   * 10 : 0));
                                    PLCIov.writeword("40073", (int)(Convert.ToDouble(pa.V2)   < 32769 ? Convert.ToDouble(pa.V2)   * 10 : 0));
                                    PLCIov.writeword("40075", (int)(Convert.ToDouble(pa.V3)   < 32769 ? Convert.ToDouble(pa.V3)   * 10 : 0));
                                    string rawVavg = pa.get_Vavg(1.732);
                                    double vAvgVal = string.IsNullOrEmpty(rawVavg) ? 0 : Convert.ToDouble(rawVavg);
                                    int finalValue = (vAvgVal < 32769) ? (int)(vAvgVal * 10) : 0;
                                    PLCIov.writeword("40083", finalValue);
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
                                                    varstring = $"Applied {IOV_Voltage:F2} volts at {IOV_Frq} HZ for {IOVTTestTime} seconds.";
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
                                                    varstring = $"Applied {IOV_Voltage:F2} volts at {IOV_Frq} HZ for {IOVTTestTime} seconds.";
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
                                PLCIov.writeword("40005", 32);
                                PLCIov.writeword("40005", 0);
                                timestart = true;
                                test_complte1 = false;
                                loopcontinous = true;
                                GlobalState.IOVComplted = true;
                                _con2 = true;
                                pa.tmctl.Finish(0);
                            }
                        }
                        else
                        {
                            pass_fail = false;
                            await Save_AllTestResultIOVT("IOVT", "Fail");
                            await SaveHVInducedOverVoltageAsync();
                            PLCIov.writeword("40005", 0);
                            timestart = true;
                            test_complte1 = false;
                            loopcontinous = true;
                            GlobalState.IOVComplted = true;
                            pa.tmctl.Finish(0);
                        }
                    }
                    else
                    {
                        PLCIov.writeword("40005", 0);
                        timestart = true;
                        test_complte1 = false;
                        loopcontinous = true;
                        GlobalState.IOVComplted = true;
                        pa.tmctl.Finish(0);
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
        private async Task HandleOverVoltageTrip_Three(PLCEthernetReadWrite PLCIov, double uAvg)
        {
            PLCIov.writeword("40005", 32);
            PLCIov.writeword("40010", 1);
            GlobalState.vbtrip = true;
            GlobalState._indvoltrip_vol = true;
            pass_fail = false;
            pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
            Thread.Sleep(100);

            double perErr = voltagetrip1_AvgVolt_IOVT != 0
                ? ((uAvg - voltagetrip1_AvgVolt_IOVT) / voltagetrip1_AvgVolt_IOVT) * 100 : 0;

            await _faultDataService.LogFaultAsync(GlobalState.SerialNo1, "Voltage", "Over Voltage Trip",
                transformer?.KVA.ToString() ?? "", voltagetrip1_AvgVolt_IOVT.ToString(),
                $"{uAvg:F2}", perErr, "Induced Over Voltage Test");

            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            MessageBox.Show("Over Voltage Trip", "Trip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            pa.tmctl.Finish(0);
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
            pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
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

            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            MessageBox.Show(tripPhase, "Trip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            timestart = true;
            test_complte1 = false;
            loopcontinous = true;
            GlobalState.IOVComplted = true;
            pa.tmctl.Finish(0);
            TimerPLC_IOVT.Stop();
            chktime++;
        }

        private async Task HandleOverVoltageTrip_Single(PLCEthernetReadWrite PLCIov)
        {
            PLCIov.writeword("40005", 32);
            PLCIov.writeword("40010", 1);
            pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
            Thread.Sleep(100);
            GlobalState.vbtrip = true;
            GlobalState._indvoltrip_vol = true;
            pass_fail = false;

            double secRatedVol = Convert.ToDouble(transformer?.SecondaryVoltage ?? 0);
            double perErr = secRatedVol != 0 ? ((voltagetrip1_U - secRatedVol) / secRatedVol) * 100 : 0;

            await _faultDataService.LogFaultAsync(GlobalState.SerialNo1, "Voltage", "Over Voltage Trip",
                transformer?.KVA.ToString() ?? "", (secRatedVol * 2).ToString(),
                voltagetrip1_U.ToString(), perErr, "Induced Over Voltage Test");

            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            MessageBox.Show("Over Voltage Trip", "Trip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            timestart = true;
            test_complte1 = false;
            loopcontinous = true;
            GlobalState.IOVComplted = true;
            pa.tmctl.Finish(0);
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
            pa.senddata(":INPUT:VOLTAGE:RANGE 600.0E+00");
            Thread.Sleep(100);

            double secRatedCur = LVratedCurrA;
            double perErr = secRatedCur != 0 ? ((voltagetrip2_U - secRatedCur) / secRatedCur) * 100 : 0;

            await _faultDataService.LogFaultAsync(GlobalState.SerialNo1, "Current", "Over Current Trip",
                transformer?.KVA.ToString() ?? "", secRatedCur.ToString(),
                voltagetrip2_U.ToString(), perErr, "Induced Over Voltage Test");

            await Save_AllTestResultIOVT("IOVT", "Fail");
            await SaveHVInducedOverVoltageAsync();

            MessageBox.Show("Over Current Trip", "Trip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            timestart = true;
            test_complte1 = false;
            loopcontinous = true;
            GlobalState.IOVComplted = true;
            pa.tmctl.Finish(0);
            TimerPLC_IOVT.Stop();
            chktime++;
        }

        // ── Parallel IOVT watch timer tick (VB: FrmBulkIOVSSVW second timer) ──────
        // Runs at 500 ms in parallel with TimerPLC_IOVT, polling the flag fields
        // set by the PLC loop (test_started1, StopWatch completion, IOVComplted,
        // IOVTPageLoadCalled) — mirrors the VB two-timer parallel execution model.
        private async void TimerIOVTWatch_Tick(object sender, EventArgs e)
        {
            await HandleIOVTStopWatchLogic();
        }

        // ── IOVT StopWatch + IOVComplted + IOVTPageLoadCalled logic ─────────
        // VB source: FrmBulkIOVSSVW.TimerPLC_Tick (merged — single-form architecture).
        // Polled by _timerIOVTWatch running in parallel with TimerPLC_IOVT.
        private async Task HandleIOVTStopWatchLogic()
        {
            try
            {
                // VB: If test_started1 Then
                if (test_started1)
                {
                    test_started1 = false;

                    // VB: Ptimer.BringToFront() / Label48.BringToFront() / StopWatch1.BringToFront()
                    // Ptimer, Label48 not in current designer — skipped
                    Ptimer.BringToFront();
                    Ptimer.Visible = true;

                    IOVTTestSetTime = Convert.ToDouble(transformer?.Time ?? 0);

                    _stopWatch1.SetTime = (int)IOVTTestSetTime;
                    _stopWatch1.CurrentTest = CurrentTest1;

                    _stopWatch1.OnTick = (testKey, remaining) =>
                    {
                        //if (testKey == "a8")
                        IOVTTestTime = IOVTTestSetTime - remaining;
                    };

                    _stopWatch1.Running = true;
                }

                if (_stopWatch1.IsCompleted)
                {
                    Ptimer.Visible = false;

                    _stopWatch1.Running = false;
                    test_complte1 = true;
                    _stopWatch1.IsCompleted = false;
                }

                if (lblTrip2 != null) lblTrip2.Visible = false;

                if (splitContainer?.Panel2 != null)
                    splitContainer.Panel2.AutoScrollPosition = new System.Drawing.Point(0, 500);

                // VB: If k = 1 Then IOVHV()
                // IOVHV() not found in current architecture — commented
                // if (k == 1) IOVHV();

                // VB: If IOVComplted Then
                if (GlobalState.IOVComplted)
                {
                    test_started1 = false;
                    test_complte1 = false;

                    // VB: If k = 1 Then TxtIndVol.Text = varstring
                    if (k == 1)
                    {
                        txtInducedVoltage.Text = varstring;
                    }

                    // VB: If k = 10 Then (cleanup block)
                    if (k == 10)
                    {
                        GlobalState.IOVComplted = false;
                        IOV_Curr1 = 0;
                        IOV_Curr2 = 0;
                        IOV_curr3 = 0;
                        TimerPLC_IOVT.Stop();
                        _timerIOVTWatch.Stop();

                        label120.Visible = false;
                        lblsrno_1.Visible = false;

                        cmbHVsrno.Enabled = true;
                        cmbHVsrno.Enabled = true;

                        lblmsg2.Visible = false;

                        // VB: If Not _con2 Then Values_Chk()
                        // Values_Chk() not found in current architecture — commented
                        // if (!_con2) Values_Chk();

                        k = 0;
                    }
                    k += 1;
                }

                // VB: If IOVTPageLoadCalled Then
                if (GlobalState.IOVTPageLoadCalled)
                {
                    //lblmsg2.Start = false;
                    lblmsg2.Visible = false;

                    GlobalState.IOVTPageLoadCalled = false;
                    // Stop the parallel watch timer — next test will restart it
                    _timerIOVTWatch.Stop();

                    // VB: If HTHT.Keys(_TestNo2) = "11" Then _testName = "IOV"
                    //     ElseIf HTHT.Keys(_TestNo2) = "12" Then _testName = "HV"
                    if (HTHT.Count > GlobalState._TestNo2)
                    {
                        string nextKey = HTHT.Keys[GlobalState._TestNo2].ToString();
                        if (nextKey == "11") _testName = "IOV";
                        else if (nextKey == "12") _testName = "HV";
                    }
                    h1 = 1;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerTestingForm.HandleIOVTStopWatchLogic", ex);
            }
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
                    tapNo: (int)GlobalState._TapNo2,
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

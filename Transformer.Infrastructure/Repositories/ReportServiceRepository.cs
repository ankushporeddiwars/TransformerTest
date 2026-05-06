using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Infrastructure.Data;
using ILogger = Transformer.Applications.Interfaces.ILogger;

namespace Transformer.Infrastructure.Repositories
{
    public class ReportServiceRepository : IReportServiceRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger _logger;

        public ReportServiceRepository(IDbContextFactory<AppDbContext> contextFactory, ILogger logger)
        {
            _contextFactory = contextFactory;
            _logger         = logger;
        }

        private async Task<DatabaseFacade> Db() => (await _contextFactory.CreateDbContextAsync()).Database;

        public async Task<IEnumerable<WindingResistanceReportDto>> GetWindingResistanceReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        w.TransformerTestId,
                        w.SerialNumber,
                        w.LotName,
                        w.Tap,
                        w.Temperature,
                        w.WindingPrimary,
                        w.PrimaryVoltage,
                        w.HV_Unit,
                        w.hvuphaseinput      AS HVUPhaseInput,
                        w.hvwphaseinput      AS HVWPhaseInput,
                        w.hvvphaseinput      AS HVVPhaseInput,
                        w.resistnacehvuphase AS ResistanceHVU,
                        w.resistnacehvvphase AS ResistanceHVV,
                        w.resistnacehvwphase AS ResistanceHVW,
                        w.hv75               AS HV75,
                        w.hvavg              AS HVAvg,
                        w.material           AS Material,
                        w.Result
                    FROM dbo.WindingResistanceData(@mainid, @srno) w
                    INNER JOIN LotTransformers lt ON w.SerialNumber = lt.SerialNumber
                    WHERE w.TransformerTestId = @mainid
                      AND w.SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<WindingResistanceReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetWindingResistanceReportAsync failed", ex); throw; }
        }

        public async Task<WindingResistancePhaseDto?> GetWindingResistancePhaseAsync(int mainId)
        {
            try
            {
                const string sql = @"
                    SELECT mPhase.Value AS Phase, mTap.Value AS TapChanger
                    FROM TransformerTests T
                    LEFT JOIN MasterData mPhase ON mPhase.Id = T.Phase
                    LEFT JOIN MasterData mTap   ON mTap.Id   = T.TapChanger
                    WHERE T.Id = @mainid";

                return await (await Db()).SqlQueryRaw<WindingResistancePhaseDto>(sql,
                        new SqlParameter("@mainid", mainId))
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetWindingResistancePhaseAsync failed", ex); throw; }
        }

        public async Task<WindingResistancePanelDto?> GetWindingResistancePanelAsync()
        {
            try
            {
                return await (await Db()).SqlQueryRaw<WindingResistancePanelDto>("SELECT ChkShowResult FROM TblCTPanel")
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetWindingResistancePanelAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<CustomerInfoDto>> GetCustomerInfoAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        HeaderInfo_1.Make,
                        HeaderInfo_1.PoNumber,
                        HeaderInfo_1.PODate,
                        HeaderInfo_1.TransfomerQty,
                        HeaderInfo_1.TestDate,
                        Phase.Value AS Phase,
                        Wind.Value  AS Winding,
                        Vect.Value  AS Vector,
                        WP.Value    AS WindingPrimary,
                        WS.Value    AS WindingSecondary,
                        Cool.Value  AS Cooling,
                        HeaderInfo_1.PrimaryVoltage,
                        HeaderInfo_1.SecondaryVoltage,
                        HeaderInfo_1.PrimaryCurrent,
                        HeaderInfo_1.SecondaryCurrent,
                        HeaderInfo_1.Witness1,
                        HeaderInfo_1.Witness2,
                        Ref.Value   AS ReferenceStandard,
                        HeaderInfo_1.Rating,
                        HeaderInfo_1.TestedBy,
                        Typ.Value   AS [Type],
                        HeaderInfo_1.SerialNumber,
                        HeaderInfo_1.MainID,
                        HeaderInfo_1.KVA,
                        HeaderInfo_1.SecondaryKVA,
                        HeaderInfo_1.Frequency,
                        T.OilQuantity,
                        WM.Value    AS WindingMaterial,
                        Con.Value   AS Conditions,
                        T.StarRating,
                        Tap.Value   AS TapChanger,
                        T.PrimaryOne, T.PrimaryTwo, T.PrimaryThree, T.PrimaryFour,
                        T.SecondaryOne, T.SecondaryTwo, T.SecondaryThree, T.SecondaryFour,
                        T.TempRise, T.TemperatureWinding
                    FROM dbo.HeaderInfo(@srno, @mainid) AS HeaderInfo_1
                    JOIN  TransformerTests T   ON HeaderInfo_1.MainID = T.Id
                    LEFT JOIN MasterData Phase ON Phase.Id = T.Phase
                    LEFT JOIN MasterData Wind  ON Wind.Id  = T.Winding
                    LEFT JOIN MasterData Vect  ON Vect.Id  = T.Vector
                    LEFT JOIN MasterData WP    ON WP.Id    = T.WindingPrimary
                    LEFT JOIN MasterData WS    ON WS.Id    = T.WindingSecondary
                    LEFT JOIN MasterData Cool  ON Cool.Id  = T.Cooling
                    LEFT JOIN MasterData Ref   ON Ref.Id   = T.ReferenceStandard
                    LEFT JOIN MasterData Typ   ON Typ.Id   = T.Type
                    LEFT JOIN MasterData Con   ON Con.Id   = T.Conditions
                    LEFT JOIN MasterData WM    ON WM.Id    = T.WindingMaterial
                    LEFT JOIN MasterData Tap   ON Tap.Id   = T.TapChanger";

                return await (await Db()).SqlQueryRaw<CustomerInfoDto>(sql,
                        new SqlParameter("@srno",   srNo),
                        new SqlParameter("@mainid", mainId))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetCustomerInfoAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<ReportHeaderDto>> GetReportHeadersAsync()
        {
            try
            {
                return await (await Db()).SqlQueryRaw<ReportHeaderDto>("SELECT * FROM ReportHeaders")
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetReportHeadersAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<VoltageRatioReportDto>> GetVoltageRatioReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        VoltageRatioTests.TransformerTestId,
                        VoltageRatioTests.SerialNumber,
                        VoltageRatioTests.CreatedDate,
                        VoltageRatioTests.uphaseinput,
                        VoltageRatioTests.vphaseinput,
                        VoltageRatioTests.wphaseinput,
                        VoltageRatioTests.UV,
                        VoltageRatioTests.VW,
                        VoltageRatioTests.WU,
                        VoltageRatioTests.CalRatio,
                        T.PrimaryVoltage,
                        T.SecondaryVoltage,
                        T.WindingPrimary,
                        T.WindingSecondary,
                        T.Vector,
                        FunVectorHeader_1.mratio1, FunVectorHeader_1.mratio2,
                        FunVectorHeader_1.mratio3, FunVectorHeader_1.mratio4,
                        FunVectorHeader_1.mratio5, FunVectorHeader_1.mratio6,
                        VoltageRatioTests.TapNumber,
                        VoltageRatioTests.HVVoltage,
                        VoltageRatioTests.LVVoltage,
                        VoltageRatioTests.Ratio,
                        VoltageRatioTests.VectorDetected,
                        VoltageRatioTests.accCritData,
                        VoltageRatioTests.Result
                    FROM VoltageRatioTests
                    INNER JOIN TransformerTests T ON VoltageRatioTests.TransformerTestId = T.Id
                    JOIN Lots L ON L.MainID = T.Id
                    CROSS JOIN dbo.FunVectorHeader_TAT(@mainId) AS FunVectorHeader_1
                    WHERE VoltageRatioTests.TransformerTestId = @mainId
                      AND VoltageRatioTests.SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<VoltageRatioReportDto>(sql,
                        new SqlParameter("@mainId", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetVoltageRatioReportAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<InsulationReportDto>> GetInsulationReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT DISTINCT
                        INS.TransformerTestId,
                        INS.SerialNumber,
                        INS.CreatedDate,
                        INS.Temp,
                        INS.LVE,
                        INS.HVE,
                        INS.HVLV,
                        INS.InsulationTime,
                        INS.Result,
                        INS.HV_E_Volt,
                        INS.LV_E_Volt,
                        INS.HV_LV_Volt
                    FROM InsulationTests INS
                    WHERE INS.TransformerTestId = @mainid
                      AND INS.SerialNumber       = @srno";

                return await (await Db()).SqlQueryRaw<InsulationReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetInsulationReportAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<NoLoadLossReportDto>> GetNoLoadLossReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        NLL.TapNo,
                        NLL.I2,
                        NLL.I3,
                        NLL.I1,
                        NLL.W1,
                        NLL.W2,
                        NLL.W3,
                        NLL.Frequency,
                        NLL.Losses,
                        NLL.SerialNumber,
                        NLL.Vms,
                        T.Frequency  AS TransFrequency,
                        Temp.NllEnergised AS nllenergised,
                        M.Value      AS WindingPrimary,
                        M1.Value     AS WindingSecondary,
                        T.PrimaryVoltage,
                        T.SecondaryVoltage,
                        NLL.CTRatio,
                        NLL.PTRatio,
                        T.NoLoadLoass,
                        NLL.VMean,
                        NLL.GuarNoLoadLoss,	
	                    NLL.GuarNoLoadLossCurr,	
	                    NLL.Current100Phase1,
	                    NLL.Current100Phase2,	
	                    NLL.Current100Phase3,
	                    NLL.CurrentInput1,
	                    NLL.CurrentInput2,
	                    NLL.Frq,
	                    NLL.PCorr,
	                    NLL.Volts
                    FROM NoLoadLossTests AS NLL
                    INNER JOIN TransformerTests   AS T    ON T.Id = NLL.TransformerTestId
                    INNER JOIN Lots               AS l    ON NLL.TransformerTestId = l.MainID
                    INNER JOIN LotTransformers    AS Lot  ON l.Id = Lot.LotId AND NLL.SerialNumber = Lot.SerialNumber
                    LEFT JOIN  DesignDataEntities AS Temp ON Temp.DesignId = T.TemplateID
                    LEFT JOIN  MasterData         AS M   ON M.Id  = T.WindingPrimary
                    LEFT JOIN  MasterData         AS M1  ON M1.Id = T.WindingSecondary
                    WHERE NLL.TransformerTestId = @mainid
                      AND NLL.SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<NoLoadLossReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetNoLoadLossReportAsync failed", ex); throw; }
        }
        public async Task<IEnumerable<NoLoadLossReportListDto>> GetNoLoadLossReportListAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT        
                    Result, 
                    Remark,
                    Conclusion,
                    TapNo, 
                    TestType
                    FROM            
                    NLLTestResult NLL
                    WHERE NLL.MainID = @mainid
                      AND NLL.Srno      = @srno  AND (TestType = 'NLL')";

                return await (await Db()).SqlQueryRaw<NoLoadLossReportListDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetNoLoadLossReportListAsync failed", ex); throw; }
        }
        public async Task<IEnumerable<LoadLossReportDto>> GetLoadLossReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        LL.Id, LL.TransformerTestId, LL.LotId, LL.SerialNumber,
                        LL.PTRatio, LL.CTRatio, LL.Tap, LL.Freq,
                        LL.Temprature, LL.V, LL.I1, LL.I2, LL.I3,
                        LL.W1, LL.W2, LL.W3, LL.WAmb, LL.Temp,
                        LL.LoadLossAt50, LL.LoadLossAt100, LL.Percentage50_100,
                        LL.VoltsAt100, LL.LL1At75, LL.TLAt50, LL.LL2At75, LL.TLAt100,
                        LL.RatedVolt, LL.Rating, LL.Zamb, LL.Ramb, LL.Xamb,
                        LL.R75, LL.Z75, LL.Voltage1, LL.Voltage2, LL.Voltage3,
                        LL.CreatedDate, LL.ModifiedDate
                    FROM LoadLossTests LL
                    JOIN Lots L              ON L.MainID = LL.TransformerTestId
                    JOIN LotTransformers LTT ON LTT.Id   = L.MainID
                    WHERE LL.TransformerTestId = @mainid
                      AND LL.SerialNumber     = @srno";

                return await (await Db()).SqlQueryRaw<LoadLossReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetLoadLossReportAsync failed", ex); throw; }
        }

        public async Task<LoadLossTransformerDto?> GetLoadLossTransformerAsync(int mainId)
        {
            try
            {
                const string sql = @"
                    SELECT TotalLoss, GuaranteedLoadLoss100, GuaranteedImpedence,
                        TolerenceImpedence, Phase, Frequency, GuaranteedLoadLoss50
                    FROM TransformerTests
                    WHERE Id = @mainid";

                return await (await Db()).SqlQueryRaw<LoadLossTransformerDto>(sql,
                        new SqlParameter("@mainid", mainId))
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetLoadLossTransformerAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<TotalLossRemarkDto>> GetTotalLossRemarkAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT TLGuar_50, TLGuar_100, LLGuarImpTol, Zguar100_Plus, Zguar100_Minus,
                        Zguar50, Zguar100, Nl_Pc, LL75_50, LL75_100, TL75_50, TL75_100,
                        Z75_50, Z75_100, TfCondition, StarRating,nTAP
                    FROM dbo.LL_NLL_PassFail_TAT(@mainid, @srno) AS LL_NLL_PassFail_TAT_1";

                return await (await Db()).SqlQueryRaw<TotalLossRemarkDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTotalLossRemarkAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<LoadLossReportDto>> GetCalEffLoadLossAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        Id, TransformerTestId, LotId, SerialNumber,
                        PTRatio, CTRatio, Tap, Freq,
                        Temprature, V, I1, I2, I3, W1, W2, W3, WAmb, Temp,
                        LoadLossAt50, LoadLossAt100, Percentage50_100,
                        VoltsAt100, LL1At75, TLAt50, LL2At75, TLAt100,
                        RatedVolt, Rating, Zamb, Ramb, Xamb, R75, Z75,
                        Voltage1, Voltage2, Voltage3, CreatedDate, ModifiedDate
                    FROM LoadLossTests
                    WHERE TransformerTestId = @mainid
                      AND SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<LoadLossReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetCalEffLoadLossAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<CalEffRegulationDto>> GetCalEffRegulationAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT DISTINCT tap_position, rating, LV_Short, HV_Short, Cukw,
                        rnll, pz75, gvr, ll75, ratedvolt, cs, reg, h
                    FROM dbo.FunCalculationEfficiency(@mainid, @srno) AS FunCalculationEfficiencySai_1
                    ORDER BY cs DESC, CAST(HV_Short AS int) DESC";

                return await (await Db()).SqlQueryRaw<CalEffRegulationDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetCalEffRegulationAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<HighVoltageReportDto>> GetHighVoltageReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT Id, TransformerTestId, LotId, SerialNumber,
                        TestVoltage, TestDuration, TestType, Passed, Remarks, LVRemarks,
                        CreatedDate, ModifiedDate
                    FROM HighVoltageTests
                    WHERE TransformerTestId = @mainid
                      AND SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<HighVoltageReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetHighVoltageReportAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<HVTestResultDto>> GetHVTestResultAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT Result, Remark, Conclusion, TapNo, TestType
                    FROM HVTestResult
                    WHERE TransformerTestID = @mainid
                      AND Srno              = @srno
                      AND TestType          = 'HV'";

                return await (await Db()).SqlQueryRaw<HVTestResultDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetHVTestResultAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<InducedOverVoltageReportDto>> GetInducedOverVoltageReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        Id, TransformerTestId, Frequency, Time,
                        CTRatio, PTRatio, TimeVoltageTest, HV_IOVT, LV_IOVT,
                        AppliedVoltage, CreatedDate, ModifiedDate,
                        LotId, SerialNumber, Conclusion, Remark, Result, TapNo, TestType
                    FROM InducedOverVoltageTests
                    WHERE TransformerTestID = @mainid
                      AND SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<InducedOverVoltageReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetInducedOverVoltageReportAsync failed", ex); throw; }
        }

        public async Task<RptVecDataSet2Dto?> GetRptVecDataSet2Async(int mainId)
        {
            try
            {
                const string sql = @"
                    SELECT M.Value  AS Phase,
                           M1.Value AS TapChanger
                    FROM   TransformerTests T
                    LEFT JOIN MasterData M  ON M.Id  = T.Phase
                    LEFT JOIN MasterData M1 ON M1.Id = T.TapChanger
                    WHERE  T.Id = @mainid";

                return await (await Db()).SqlQueryRaw<RptVecDataSet2Dto>(sql,
                        new SqlParameter("@mainid", mainId))
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetRptVecDataSet2Async failed", ex); throw; }
        }

        public async Task<IEnumerable<TATReportDataSet1Dto>> GetTATReportDataSet1Async(int mainId)
        {
            try
            {
                const string sql = @"
                    SELECT T.Id, T.Make, T.PoNumber, T.PODate, T.TransfomerQty, T.TestDate,
                           Phase.Value Phase, Wind.Value Winding, Vect.Value Vector,
                           WP.Value WindingPrimary, WS.Value WindingSecondary, Cool.Value Cooling,
                           T.PrimaryOne, T.PrimaryTwo, T.PrimaryThree, T.PrimaryFour,
                           T.SecondaryOne, T.SecondaryTwo, T.SecondaryThree, T.SecondaryFour,
                           T.KVA, T.SecondaryKVA, T.PrimaryVoltage, T.SecondaryVoltage,
                           T.PrimaryCurrent, T.SecondaryCurrent, T.TempRise, T.TemperatureWinding,
                           Ref.Value ReferenceStandard, T.Witness1, T.Rating, T.Witness2,
                           Typ.Value [Type], Re.Value ReviewedBy, T.TestedBy, T.Frequency,
                           T.HV_1U, T.HV_1V, T.HV_1W, T.LV_1U, T.LV_1V, T.LV_1W,
                           T.AcceptanceTolerence, T.InsulationTime, T.AcceptanceCriteriavoltageRatio,
                           T.[Time], T.HV_Unit, T.LV_Unit, T.[Root], T.VectorVoltageRatio,
                           T.Efficiency, T.Notes
                    FROM TransformerTests T
                    LEFT JOIN MasterData Phase ON Phase.Id = T.Phase
                    LEFT JOIN MasterData Wind  ON Wind.Id  = T.Winding
                    LEFT JOIN MasterData Vect  ON Vect.Id  = T.Vector
                    LEFT JOIN MasterData WP    ON WP.Id    = T.WindingPrimary
                    LEFT JOIN MasterData WS    ON WS.Id    = T.WindingSecondary
                    LEFT JOIN MasterData Cool  ON Cool.Id  = T.Cooling
                    LEFT JOIN MasterData Ref   ON Ref.Id   = T.ReferenceStandard
                    LEFT JOIN MasterData Typ   ON Typ.Id   = T.Type
                    LEFT JOIN MasterData Re    ON Re.Id    = T.ReviewedBy
                    CROSS JOIN ReportHeaders
                    WHERE T.Id = @mainid";

                return await (await Db()).SqlQueryRaw<TATReportDataSet1Dto>(sql,
                        new SqlParameter("@mainid", mainId))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTATReportDataSet1Async failed", ex); throw; }
        }

        public async Task<IEnumerable<TATReportDataSet2Dto>> GetTATReportDataSet2Async(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT CreatedDate
                    FROM WindingResistanceTests
                    WHERE SerialNumber = @srno AND TransformerTestId = @mainid";

                return await (await Db()).SqlQueryRaw<TATReportDataSet2Dto>(sql,
                        new SqlParameter("@srno",   srNo),
                        new SqlParameter("@mainid", mainId))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTATReportDataSet2Async failed", ex); throw; }
        }

        public async Task<IEnumerable<ReportHeaderDto>> GetTATReportDataSet3Async()
        {
            try
            {
                return await (await Db()).SqlQueryRaw<ReportHeaderDto>("SELECT * FROM ReportHeaders")
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTATReportDataSet3Async failed", ex); throw; }
        }

        // ── Single Report New queries ─────────────────────────────────────────

        public async Task<CTpanelPrintDto?> GetCTPanelPrintAsync()
        {
            try
            {
                const string sql = @"
                    SELECT PageNoStart, PageNoTotal, PrintType
                    FROM   TblCTPanel";

                return await (await Db()).SqlQueryRaw<CTpanelPrintDto>(sql)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetCTPanelPrintAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<TOrderTATReportDto>> GetTOrderTATReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT approvedby, approvedbydesg, testedby, testedbydesg,
                           witnessby, witnessbydesg, WoId, SampleCode, ToTestDate
                    FROM   torder_TAT
                    WHERE  MainID = @mainid
                      AND  srno   = @srno";

                return await (await Db()).SqlQueryRaw<TOrderTATReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTOrderTATReportAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<FreezeDataReportDto>> GetFreezeDataReportAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT reportno, mainid, srno
                    FROM   FreezeData
                    WHERE  mainid = @mainid
                      AND  srno   = @srno";

                return await (await Db()).SqlQueryRaw<FreezeDataReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetFreezeDataReportAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<GenerateULRnoDto>> GetGenerateULRnoAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT ULRno
                    FROM   GenerateULRNo
                    WHERE  mainid = @mainid
                      AND  srno   = @srno";

                return await (await Db()).SqlQueryRaw<GenerateULRnoDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetGenerateULRnoAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<TOrderTATFullDto>> GetTOrderTATFullAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        torder_TAT.FromTestDate, torder_TAT.ToTestDate,
                        torder_TAT.WoIdate, torder_TAT.custaddr,
                        torder_TAT.note1, torder_TAT.note2,
                        torder_TAT.note3, torder_TAT.note4,
                        torder_TAT.WoId,
                        T.Make,
                        T.ReferenceStandard,
                        T.Rating, torder_TAT.srno,
                        TblCTPanel.DateFormat,
                        torder_TAT.headoflab,
                        torder_TAT.headoflabdesg,
                        H.HOL,
                        H.ShowCol4, H.WitnessedBy,
                        H.ShowWitnessedBy, torder_TAT.WitnessName1,
                        torder_TAT.WitnessDesg1, torder_TAT.WitnessName2, torder_TAT.WitnessDesg2,
                        torder_TAT.WitnessName3, torder_TAT.WitnessDesg3, torder_TAT.WitnessName4, torder_TAT.WitnessDesg4,
                        torder_TAT.WoIssueDate
                    FROM torder_TAT
                    INNER JOIN TransformerTests T ON torder_TAT.MainID = T.Id
                    CROSS JOIN TblCTPanel
                    CROSS JOIN ReportHeaders H
                    WHERE (torder_TAT.MainID = @mainid) AND (torder_TAT.srno = @srno)";

                return await (await Db()).SqlQueryRaw<TOrderTATFullDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTOrderTATFullAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<OrderSampleDetailTATDto>> GetOrderSampleDetailTATAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT MainID, srno, lot, SampleSrno, SampleDetails, SampleSpec
                    FROM   OrderSampleDetail_TAT
                    WHERE  MainID = @mainid
                      AND  srno   = @srno
                      AND  SampleSpec <> ''";

                return await (await Db()).SqlQueryRaw<OrderSampleDetailTATDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetOrderSampleDetailTATAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<OrderTestDetailTATDto>> GetOrderTestDetailTATAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT MainID, srno, lot, TestSrno, TestDetails, TestSpec, Showdata
                    FROM   OrderTestDetail_TAT
                    WHERE  MainID   = @mainid
                      AND  srno     = @srno
                      AND  Showdata = 'True'";

                return await (await Db()).SqlQueryRaw<OrderTestDetailTATDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetOrderTestDetailTATAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<SampleRemarkDto>> GetSampleRemarkAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT ISNULL(SampleRemark, '') AS Expr1
                    FROM   torder_TAT
                    WHERE  MainID = @mainid
                      AND  srno   = @srno";

                return await (await Db()).SqlQueryRaw<SampleRemarkDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno",   srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetSampleRemarkAsync failed", ex); throw; }
        }
    }
}

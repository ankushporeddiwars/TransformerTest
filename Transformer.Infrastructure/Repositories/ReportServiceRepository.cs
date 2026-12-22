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
            _logger = logger;
        }

        private async Task<DatabaseFacade> Db() => (await _contextFactory.CreateDbContextAsync()).Database;

        /// <summary>
        /// Builds a parameterized "AND &lt;column&gt; IN (@w0, @w1, ...)" clause for an
        /// optional winding filter (cmbWinding's selection, e.g. "HV", "LV", or both parts
        /// of a combined "HV/LV" selection), plus the matching SqlParameters. Returns an
        /// empty clause when windings is null/empty, so call sites without a winding
        /// selector (e.g. the full TAT report assembler) keep getting all windings, unfiltered.
        /// </summary>
        private static (string Clause, List<SqlParameter> Parameters) BuildWindingFilter(string column, List<string>? windings)
        {
            if (windings == null || windings.Count == 0)
                return (string.Empty, new List<SqlParameter>());

            var paramNames = new List<string>();
            var parameters = new List<SqlParameter>();
            for (int i = 0; i < windings.Count; i++)
            {
                string name = $"@w{i}";
                paramNames.Add(name);
                parameters.Add(new SqlParameter(name, windings[i]));
            }
            return ($" AND {column} IN ({string.Join(", ", paramNames)})", parameters);
        }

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
                        M.Value HV_Unit,
                        w.hvuphaseinput,
                        w.hvwphaseinput,
                        w.hvvphaseinput,
                        w.resistnacehvuphase,
                        w.resistnacehvvphase,
                        w.resistnacehvwphase,
                        w.hv75,
                        w.hvavg,
                        w.material,
                        w.Result
                    FROM dbo.WindingResistanceData(@mainid, @srno) w
                    INNER JOIN LotTransformers lt ON w.SerialNumber = lt.SerialNumber
                    LEFT JOIN MasterData M ON M.Id=w.HV_Unit
                    WHERE w.TransformerTestId = @mainid
                      AND w.SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<WindingResistanceReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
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
                return await (await Db()).SqlQueryRaw<WindingResistancePanelDto>("SELECT ChkShowResult,location FROM TblCTPanel")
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
                        HeaderInfo_1.testedby,
                        Typ.Value   AS [Type],
                        HeaderInfo_1.SerialNumber,
                        HeaderInfo_1.MainID,
                        HeaderInfo_1.KVA,
                        HeaderInfo_1.SecondaryKVA,
                        Frq.Value Frequency,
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
                    LEFT JOIN MasterData Tap   ON Tap.Id   = T.TapChanger
                    LEFT JOIN MasterData Frq ON Frq.Id = T.Frequency";

                return await (await Db()).SqlQueryRaw<CustomerInfoDto>(sql,
                        new SqlParameter("@srno", srNo),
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
                    JOIN LotTransformers LT ON LT.LotId =L.Id AND LT.SerialNumber=VoltageRatioTests.SerialNumber
                    CROSS JOIN dbo.FunVectorHeader_TAT(@mainId) AS FunVectorHeader_1
                    WHERE VoltageRatioTests.TransformerTestId = @mainId
                      AND VoltageRatioTests.SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<VoltageRatioReportDto>(sql,
                        new SqlParameter("@mainId", mainId),
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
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
	                    NLL.Volts,
	                    T.Conditions,
	                    (T.SecondaryCurrent * TRY_CONVERT(decimal(18,4), T.NoLoadCurrent)) / 100 AS NoLoadCurrentAmps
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
                        new SqlParameter("@srno", srNo))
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
                      AND NLL.srno      = @srno  AND (TestType = 'NLL')";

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
                        LL.PTRatio, LL.CTRatio, LL.Tap,
                        CAST(LL.Freq AS decimal(18,2)) AS Freq,
                        LL.Temprature, LL.V, LL.I1, LL.I2, LL.I3,
                        LL.W1, LL.W2, LL.W3, LL.WAmb, LL.Temp,
                        LL.LoadLossAt50, LL.LoadLossAt100, LL.Percentage50_100,
                        LL.VoltsAt100, LL.LL1At75, LL.TLAt50, LL.LL2At75, LL.TLAt100,
                        LL.RatedVolt, LL.Rating, LL.Zamb, LL.Ramb, LL.Xamb,
                        LL.R75, LL.Z75, LL.Voltage1, LL.Voltage2, LL.Voltage3,
                        LL.CreatedDate, LL.ModifiedDate,Tr.TotalLoss
                        FROM TransformerTests Tr 
                        JOIN LoadLossTests LL ON LL.TransformerTestId = Tr.Id
                        Join Lots L ON L.MainID =LL.TransformerTestId
                        Join LotTransformers LTT ON LTT.LotId = L.Id AND LL.SerialNumber=LTT.SerialNumber
                    WHERE LL.TransformerTestId = @mainid
                      AND LL.SerialNumber     = @srno";

                return await (await Db()).SqlQueryRaw<LoadLossReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTotalLossRemarkAsync failed", ex); throw; }
        }

        public async Task<TotalLossDataSet2Dto?> GetTotalLossDataSet2Async(int mainId)
        {
            try
            {
                const string sql = @"
                    SELECT TotalLoss, TotalLossCheckBox100
                    FROM TransformerTests
                    WHERE Id = @mainId";

                return await (await Db()).SqlQueryRaw<TotalLossDataSet2Dto>(sql,
                        new SqlParameter("@mainId", mainId))
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTotalLossDataSet2Async failed", ex); throw; }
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
                        Voltage1, Voltage2, Voltage3, CreatedDate, ModifiedDate,
                        CAST(NULL AS BIT) AS TotalLoss
                    FROM LoadLossTests
                    WHERE TransformerTestId = @mainid
                      AND SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<LoadLossReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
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
                      AND srno              = @srno";

                return await (await Db()).SqlQueryRaw<HVTestResultDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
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
                        IOT.Id, TransformerTestId, Frequency, Time,
                        CTRatio, PTRatio, TimeVoltageTest, HV_IOVT, LV_IOVT,
                        AppliedVoltage, CreatedDate, ModifiedDate,
                        LotId, SerialNumber,Res.Conclusion,Res.Remark,Res.Result,CAST(Res.TapNo AS NVARCHAR(50)) AS TapNo,Res.TestType
                        FROM  InducedOverVoltageTests IOT
                        Left JOIN IOVTTestResult Res ON Res.MainID=IOT.TransformerTestId AND IOT.LotId=Res.Lot AND IOT.SerialNumber=Res.srno
                        WHERE TransformerTestID = @mainid
                        AND SerialNumber      = @srno";

                return await (await Db()).SqlQueryRaw<InducedOverVoltageReportDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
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
                           Typ.Value [Type], Re.Value ReviewedBy, T.testedby, T.Frequency,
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
                        new SqlParameter("@srno", srNo),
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
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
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
                        torder_TAT.note3, torder_TAT.note4, torder_TAT.note5,
                        torder_TAT.WoId,
                        T.Make,
                        M.Value ReferenceStandard,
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
                    LEFT JOIN MasterData M ON M.Id=T.ReferenceStandard
                    CROSS JOIN TblCTPanel
                    CROSS JOIN ReportHeaders H
                    WHERE (torder_TAT.MainID = @mainid) AND (torder_TAT.srno = @srno)";

                return await (await Db()).SqlQueryRaw<TOrderTATFullDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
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
                        new SqlParameter("@srno", srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetOrderTestDetailTATAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<SampleRemarkDto>> GetSampleRemarkAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT ISNULL(SampleRemark, '') AS Expr1,
                           ISNULL(SampleRemark2, '') AS Expr2
                    FROM   torder_TAT
                    WHERE  MainID = @mainid
                      AND  srno   = @srno";

                return await (await Db()).SqlQueryRaw<SampleRemarkDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetSampleRemarkAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<AllTestDiagramImagesDto>> GetAllTestDiagramImagesAsync(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT MainID, srno, lot, TestName, FileName, UploadedImage
                    FROM   AllTest_UploadImage_TAT
                    WHERE  (MainID = @mainid) AND (srno = @srno)";

                return await (await Db()).SqlQueryRaw<AllTestDiagramImagesDto>(sql,
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@srno", srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetAllTestDiagramImagesAsync failed", ex); throw; }
        }

        // ── trt3 sub-report ───────────────────────────────────────────────────

        public async Task<IEnumerable<Trt3DataSet1Dto>> GetTrt3DataSet1Async(int mainId, int lotId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT
                        head.supp        AS supp,
                        head.short       AS short,
                        head.cool_type   AS cool_type,
                        head.rcurr       AS rcurr,
                        CAST(temp.NoLoadLoss AS NVARCHAR(50)) AS mnll,
                        CAST(temp.LoadLoss   AS NVARCHAR(50)) AS mll,
                        CAST(temp.TotalLoss  AS NVARCHAR(50)) AS tll,
                        head.tcp         AS tcp,
                        temp.TapPosition AS tapdesg,
                        head.mf          AS mf,
                        head.h1  AS h1,  head.h2  AS h2,  head.h3  AS h3,  head.h4  AS h4,
                        head.h5  AS h5,  head.h6  AS h6,  head.h7  AS h7,  head.h8  AS h8,
                        head.h9  AS h9,  head.h10 AS h10, head.h11 AS h11, head.h12 AS h12,
                        head.h13 AS h13, head.h14 AS h14, head.h15 AS h15, head.h16 AS h16,
                        head.h17 AS h17, head.h18 AS h18, head.h19 AS h19, head.h20 AS h20,
                        head.h155        AS h155,
                        head.fo1  AS fo1,  head.fo2  AS fo2,  head.fo3  AS fo3,  head.fo4  AS fo4,
                        head.fo5  AS fo5,  head.fo6  AS fo6,  head.fo7  AS fo7,  head.fo8  AS fo8,
                        head.fo9  AS fo9,  head.fo10 AS fo10, head.fo11 AS fo11, head.fo12 AS fo12,
                        head.fo13 AS fo13, head.fo14 AS fo14, head.fo15 AS fo15, head.fo16 AS fo16,
                        head.YrlyAvgTmp  AS YrlyAvgTmp,
                        head.MB1 AS MB1, head.MB2 AS MB2,
                        head.CB1 AS CB1, head.CB2 AS CB2, head.CB3 AS CB3,
                        head.w_i1 AS w_i1, head.w_i2 AS w_i2,
                        head.w_o1 AS w_o1, head.w_o2 AS w_o2,
                        det.F1  AS F1,  det.F2  AS F2,  det.F3  AS F3,  det.F4  AS F4,
                        det.F5  AS F5,  det.F6  AS F6,  det.F7  AS F7,  det.F8  AS F8,
                        det.F9  AS F9,  det.F10 AS F10, det.F11 AS F11, det.F12 AS F12,
                        det.F13 AS F13, det.F14 AS F14, det.F15 AS F15, det.F16 AS F16,
                        det.F17 AS F17, det.F18 AS F18,
                        det.F20 AS F20, det.F21 AS F21, det.F22 AS F22,
                        det.f23 AS f23, det.f24 AS f24, det.F205 AS F205,
                        det.ft4 AS ft4, det.pindex AS pindex, det.term AS term,
                        det.fo1  AS fo1data,  det.fo2  AS fo2data,  det.fo3  AS fo3data,
                        det.fo4  AS fo4data,  det.fo5  AS fo5data,  det.fo6  AS fo6data,
                        det.fo7  AS fo7data,  det.fo8  AS fo8data,  det.fo9  AS fo9data,
                        det.fo10 AS fo10data, det.fo11 AS fo11data, det.fo12 AS fo12data,
                        det.fo13 AS fo13data, det.fo14 AS fo14data, det.fo15 AS fo15data,
                        det.fo16 AS fo16data,
                        det.MB1  AS Expr13, det.MB2  AS Expr14,
                        det.CB1  AS Expr15, det.CB2  AS Expr16, det.CB3  AS Expr17,
                        det.w_i1 AS Expr18, det.w_i2 AS Expr19,
                        det.w_o1 AS Expr20, det.w_o2 AS Expr21,
                        det.fTopOil2 AS fTopOil2, det.fTopOil3 AS fTopOil3,
                        ''           AS RatingUnit,
                        ''           AS hvdesg,
                        ''           AS reftemp,
                        M.Value      AS ReferenceStandard
                    FROM   temp_trt_header head
                    INNER JOIN temp_trt_detail det
                           ON  (head.MainId = det.MainId OR (head.MainId IS NULL AND det.MainId IS NULL))
                           AND head.ll_key  = det.workno
                           AND (head.LotId  = det.LotId  OR (head.LotId  IS NULL AND det.LotId  IS NULL))
                           AND head.trsrno  = det.trsrno
                    INNER JOIN TransformerTests Tr ON head.MainId = Tr.Id
                    JOIN TemperatureRiseTests temp ON temp.TransformerTestId=head.MainId
                            AND temp.TestKey=head.ll_key
                            AND temp.SerialNumber=head.trsrno
                    LEFT  JOIN MasterData M ON M.Id = Tr.ReferenceStandard
                    WHERE  head.trsrno = @srno
                      AND  (head.MainId = @mainId OR head.MainId IS NULL)
                      AND  (head.LotId  = @LotId  OR head.LotId  IS NULL)
                    ORDER  BY det.pindex";

                return await (await Db()).SqlQueryRaw<Trt3DataSet1Dto>(sql,
                        new SqlParameter("@srno", srNo),
                        new SqlParameter("@mainId", mainId),
                        new SqlParameter("@LotId", lotId))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTrt3DataSet1Async failed", ex); throw; }
        }

        public async Task<IEnumerable<Trt3DataSet5Dto>> GetTrt3DataSet5Async(int mainId, string srNo)
        {
            try
            {
                const string sql = @"
                    SELECT CASE WHEN T.CoolingType IN ('AN','ANAN','ANAF')
                                THEN 'YES' ELSE '' END AS dry
                    FROM   TemperatureRiseTests T
                    WHERE  T.Id           = @mainId
                      AND  T.SerialNumber = @srno";

                return await (await Db()).SqlQueryRaw<Trt3DataSet5Dto>(sql,
                        new SqlParameter("@mainId", mainId),
                        new SqlParameter("@srno", srNo))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTrt3DataSet5Async failed", ex); throw; }
        }

        public async Task<Trt3ControlPanelDto?> GetTrt3ControlPanelAsync()
        {
            try
            {
                const string sql = @"
                    SELECT TempIn, HidekwkvA AS HidekwkvA
                    FROM   TblCTPanel";

                return await (await Db()).SqlQueryRaw<Trt3ControlPanelDto>(sql)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTrt3ControlPanelAsync failed", ex); throw; }
        }

        public async Task<IEnumerable<Trt3DataSet8Dto>> GetTrt3DataSet8Async(int mainId)
        {
            try
            {
                const string sql = @"
                    SELECT TestPassed    AS TestPassedCheck,
                           AcceptanceCriteria,
                           AcceptanceCheck
                    FROM   TemperatureRiseTests
                    WHERE  Id = @mainId";

                return await (await Db()).SqlQueryRaw<Trt3DataSet8Dto>(sql,
                        new SqlParameter("@mainId", mainId))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTrt3DataSet8Async failed", ex); throw; }
        }

        public async Task<IEnumerable<ResistCurveDs1Dto>> GetResistCurveDs1Async(string srNo, string phase, List<string>? windings = null)
        {
            try
            {
                var (windingClause, windingParams) = BuildWindingFilter("coolc", windings);

                string sql = @"
                    SELECT coolc,
                           image,
                           'KVA' AS RatingUnit
                    FROM   Trt_image
                    WHERE  trsrno = @srno AND phase = @phase" + windingClause;

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@srno", srNo),
                    new SqlParameter("@phase", phase),
                };
                parameters.AddRange(windingParams);

                return await (await Db()).SqlQueryRaw<ResistCurveDs1Dto>(sql, parameters.ToArray())
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetResistCurveDs1Async failed", ex); throw; }
        }

        public async Task<IEnumerable<ResistCurveDs5Dto>> GetResistCurveDs5Async(int mainId, string srNo, string phase, string llKey, List<string>? windings = null)
        {
            try
            {
                var (windingClause, windingParams) = BuildWindingFilter("c.coolc", windings);

                string sql = @"
                    SELECT c.sec       AS mva,
                           c.res       AS vector,
                           c.ex_res    AS cooling,
                           c.tnote     AS hv,
                           c.trsrno,
                           c.coolc,
                           c.ll_key,
                           c.cool_type,
                           c.curr,
                           c.volt,
                           c.rindex,
                           c.phase,
                           c.cool_unit,
                           i.image
                    FROM   dbo.trt_cool_curve c
                    LEFT JOIN Trt_image i
                           ON  i.trsrno = c.trsrno
                           AND i.coolc  = c.coolc
                           AND i.phase  = c.phase
                    WHERE  c.MainId  = @mainid
                      AND  c.phase   = @phase
                      AND  c.trsrno  = @srno
                      AND  c.ll_key  = @llkey" + windingClause + @"
                    ORDER BY CAST(c.sec AS int)";

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@mainid", mainId),
                    new SqlParameter("@srno", srNo),
                    new SqlParameter("@phase", phase),
                    new SqlParameter("@llkey", llKey),
                };
                parameters.AddRange(windingParams);

                return await (await Db()).SqlQueryRaw<ResistCurveDs5Dto>(sql, parameters.ToArray())
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetResistCurveDs5Async failed", ex); throw; }
        }

        public async Task<IEnumerable<ResistCurveDs10Dto>> GetResistCurveDs10Async(int mainId)
        {
            try
            {
                const string sql = @"
                    SELECT M.Value AS ReferenceStd
                    FROM   TransformerTests T
                    JOIN   MasterData M ON M.Id = T.ReferenceStandard
                    WHERE  T.Id = @mainid";

                return await (await Db()).SqlQueryRaw<ResistCurveDs10Dto>(sql,
                        new SqlParameter("@mainid", mainId))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetResistCurveDs10Async failed", ex); throw; }
        }

        public async Task<IEnumerable<TrtDetHeaderDs1Dto>> GetTrtDetHeaderDs1Async(int mainId, int lotId, string srNo, string llKey)
        {
            try
            {
                const string sql = @"
                    SELECT d.F1, d.F2, d.F3, d.F4, d.F5,
                           d.F6, d.F7, d.F8, d.F9,
                           h.totr, h.mwtr, h.hstr,
                           -- Winding names live in wind_h1..wind_h6 (written by Tab-3 Print).
                           -- Older designs saved before that column existed fall back to h1..h6.
                           COALESCE(NULLIF(h.wind_h1, ''), h.h1) AS h1,
                           COALESCE(NULLIF(h.wind_h2, ''), h.h2) AS h2,
                           COALESCE(NULLIF(h.wind_h3, ''), h.h3) AS h3,
                           COALESCE(NULLIF(h.wind_h4, ''), h.h4) AS h4,
                           COALESCE(NULLIF(h.wind_h5, ''), h.h5) AS h5,
                           COALESCE(NULLIF(h.wind_h6, ''), h.h6) AS h6
                    FROM   temp_trt_det    d
                    INNER JOIN temp_trt_header h
                           ON  h.trsrno = d.trsrno
                           AND h.ll_key = d.workno
                    WHERE  h.trsrno = @srno
                      AND  h.MainId = @mainid
                      AND  h.LotId  = @lotid
                      AND  h.ll_key = @key
                    ORDER BY CAST(d.cname4 AS int)";

                return await (await Db()).SqlQueryRaw<TrtDetHeaderDs1Dto>(sql,
                        new SqlParameter("@srno", srNo),
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@lotid", lotId),
                        new SqlParameter("@key", llKey))
                    .ToListAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTrtDetHeaderDs1Async failed", ex); throw; }
        }

        public async Task<TrtDetHeaderControlPanelDto?> GetTrtDetHeaderControlPanelAsync()
        {
            try
            {
                const string sql = @"
                    SELECT TempIn, PageNoStart, PageNoTotal
                    FROM   TblCTPanel";

                return await (await Db()).SqlQueryRaw<TrtDetHeaderControlPanelDto>(sql)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex) { _logger.LogError("GetTrtDetHeaderControlPanelAsync failed", ex); throw; }
        }

        public async Task<SubreportCountDto> GetSubreportCountsAsync(int mainId, int lotId, string srNo, string llKey, string phase)
        {
            try
            {
                const string sql = @"
                    SELECT
                        (SELECT COUNT(*)
                         FROM   temp_trt_det d
                         INNER JOIN temp_trt_header h
                                ON  d.trsrno = h.trsrno AND d.workno = h.ll_key
                         WHERE  h.trsrno = @srno AND h.MainId = @mainid
                           AND  h.LotId  = @lotid AND h.ll_key = @llkey
                        ) AS trt_det_count,

                        (SELECT COUNT(*)
                         FROM   temp_trt_header head
                         INNER JOIN temp_trt_detail det
                                ON  head.MainId = det.MainId AND head.ll_key = det.workno
                                AND head.LotId  = det.LotId  AND head.trsrno = det.trsrno
                         WHERE  head.trsrno = @srno AND head.MainId = @mainid
                           AND  head.LotId  = @lotid
                        ) AS trt3_count,

                        (SELECT COUNT(*)
                         FROM   trt_cool_curve c
                         WHERE  c.MainId = @mainid AND c.trsrno = @srno
                           AND  c.ll_key = @llkey  AND c.phase  = @phase
                        ) AS resistcurve_count";

                return await (await Db()).SqlQueryRaw<SubreportCountDto>(sql,
                        new SqlParameter("@srno", srNo),
                        new SqlParameter("@mainid", mainId),
                        new SqlParameter("@lotid", lotId),
                        new SqlParameter("@llkey", llKey),
                        new SqlParameter("@phase", phase))
                    .FirstOrDefaultAsync()
                    ?? new SubreportCountDto();
            }
            catch (Exception ex) { _logger.LogError("GetSubreportCountsAsync failed", ex); throw; }
        }
    }
}

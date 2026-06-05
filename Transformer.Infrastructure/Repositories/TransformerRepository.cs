using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Domain.Enums;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TransformerRepository : ITransformerRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public TransformerRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TransformerTest> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug($"TransformerRepository: GetByIdAsync ID={id}");
                return await _context.TransformerTests.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetByIdAsync failed for ID {id}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<TransformerTest>> GetAllAsync()
        {
            try
            {
                _logger.LogDebug("TransformerRepository: GetAllAsync");
                return await _context.TransformerTests.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("TransformerRepository: GetAllAsync failed", ex);
                throw;
            }
        }

        public async Task<TransformerTest> AddAsync(TransformerTest transformer)
        {
            try
            {
                _logger.LogInfo($"TransformerRepository: Adding transformer Make={transformer.Make}");
                await _context.TransformerTests.AddAsync(transformer);
                await _context.SaveChangesAsync();
                return transformer;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: AddAsync failed for Make={transformer.Make}", ex);
                throw;
            }
        }

        public async Task UpdateAsync(TransformerTest transformer)
        {
            try
            {
                _logger.LogInfo($"TransformerRepository: Updating transformer ID={transformer.Id}");
                var tracked = await _context.TransformerTests.FindAsync(transformer.Id);
                if (tracked == null) return;
                transformer.ModifiedDate = DateTime.Now;
                _context.Entry(tracked).CurrentValues.SetValues(transformer);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: UpdateAsync failed for ID={transformer.Id}", ex);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                _logger.LogInfo($"TransformerRepository: DeleteAsync ID={id}");
                var transformer = await GetByIdAsync(id);
                if (transformer != null)
                {
                    _context.TransformerTests.Remove(transformer);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: DeleteAsync failed for ID={id}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<VoltageVariationResult>> GetVoltageRatioBySerialNoAsync(string serialNo)
        {
            try
            {
                _logger.LogDebug($"TransformerRepository: GetVoltageRatioBySerialNoAsync SerialNo={serialNo}");
                return await _context.Set<VoltageVariationResult>()
                    .FromSqlInterpolated($"SELECT * FROM dbo.voltagevariation({serialNo}) WHERE not tapno = 0")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetVoltageRatioBySerialNoAsync failed for SerialNo={serialNo}", ex);
                throw;
            }
        }

        public async Task<IEnumerable<HeadersForVectorResult>> GetHeadersForVectorAsync(int bulkMainId)
        {
            try
            {
                _logger.LogDebug($"TransformerRepository: GetHeadersForVectorAsync BulkMainId={bulkMainId}");
                return await _context.Set<HeadersForVectorResult>()
                    .FromSqlInterpolated($"SELECT * FROM FunHeadersForVector_TAT({bulkMainId})")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetHeadersForVectorAsync failed for BulkMainId={bulkMainId}", ex);
                throw;
            }
        }

        public async Task<RatedVoltageResult> GetRatedVoltageAsync(int bulkMainId, double tapNo, bool isThreePhase)
        {
            try
            {
                string ratioExpr = isThreePhase ? "(rated_vol_p1/rated_vol_s1)*1.732" : "(rated_vol_p1/rated_vol_s1)";
                var sql = $"SELECT TapNo, VolVariation, vol_var1_wind AS VolVar1Wind, rated_vol_p1 AS RatedVolP1, rated_vol_s1 AS RatedVolS1, mainid AS MainId, {ratioExpr} AS Ratio FROM FunVoltageRatio_TAT('{bulkMainId}') WHERE TapNo={tapNo}";
                var results = await _context.Set<RatedVoltageResult>()
                    .FromSqlRaw(sql)
                    .ToListAsync();
                return results.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetRatedVoltageAsync failed for BulkMainId={bulkMainId}", ex);
                throw;
            }
        }

        public async Task<BulkMainDetailDto> GetBulkMainDetailAsync(int bulkMainId, string serialNo)
        {
            try
            {
                // LEFT JOINs to MasterData matching the SQL:
                //   M  ON M.Id  = t.RefTemprature   → RefTemp (string value → double)
                //   M1 ON M1.Id = t.WindingMaterial  → MetalvalPrim / MetalvalSec
                //   M2 ON M2.Id = t.WindingPrimary   → win_descg1
                //   M3 ON M3.Id = t.WindingSecondary → win_descg2
                // MasterData.Value is string so double conversion is done in-memory after materialising.
                var raw = await (
                    from t  in _context.TransformerTests
                    where t.Id == bulkMainId
                    join m  in _context.MasterData on t.RefTemprature    equals m.Id  into mGrp
                    from m  in mGrp.DefaultIfEmpty()
                    join m1 in _context.MasterData on t.WindingMaterial  equals m1.Id into m1Grp
                    from m1 in m1Grp.DefaultIfEmpty()
                    join m2 in _context.MasterData on t.WindingPrimary   equals m2.Id into m2Grp
                    from m2 in m2Grp.DefaultIfEmpty()
                    join m3 in _context.MasterData on t.WindingSecondary equals m3.Id into m3Grp
                    from m3 in m3Grp.DefaultIfEmpty()
                    select new
                    {
                        t.lblPrim,
                        t.lblSecondary,
                        t.PrimaryFour,
                        t.SecondaryFour,
                        t.ResistanceType,
                        RefTempStr    = m  == null ? null : m.Value,
                        MetalvalStr   = m1 == null ? null : m1.Value,
                        win_descg1Val = m2 == null ? null : m2.Value,
                        win_descg2Val = m3 == null ? null : m3.Value,
                    }
                ).FirstOrDefaultAsync();

                if (raw == null) return null;

                return new BulkMainDetailDto
                {
                    lblPrim       = raw.lblPrim,
                    lblSecondary  = raw.lblSecondary,
                    PrimaryFour   = raw.PrimaryFour,
                    SecondaryFour = raw.SecondaryFour,
                    Prim_Conn     = raw.PrimaryFour,
                    Sec_Conn      = raw.SecondaryFour,
                    WindPhConn    = raw.ResistanceType,
                    RefTemp       = double.TryParse(raw.RefTempStr, out double rt) ? rt : 75.0,
                    // "Al…" (Aluminium/Aluminum, any case) → WindingMaterial.Aluminium (225); else → Copper (235)
                    MetalvalPrim  = (double)(int)(raw.MetalvalStr?.StartsWith("Al", StringComparison.OrdinalIgnoreCase) == true
                                        ? WindingMaterial.Aluminium : WindingMaterial.Copper),
                    MetalvalSec   = (double)(int)(raw.MetalvalStr?.StartsWith("Al", StringComparison.OrdinalIgnoreCase) == true
                                        ? WindingMaterial.Aluminium : WindingMaterial.Copper),
                    win_descg1    = raw.win_descg1Val,
                    win_descg2    = raw.win_descg2Val,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"TransformerRepository: GetBulkMainDetailAsync failed for BulkMainId={bulkMainId}", ex);
                throw;
            }
        }
    }
}

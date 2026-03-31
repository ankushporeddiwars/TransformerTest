using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Infrastructure.Data;
using ILogger = Transformer.Applications.Interfaces.ILogger;

namespace Transformer.Infrastructure.Repositories
{
    public class ReportServiceRepository : IReportServiceRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public ReportServiceRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task<IEnumerable<WindingResistanceReportDto>> GetWindingResistanceReportAsync(int mainId, string srNo)
        {
            try
            {
                var result = await _context.WindingResistanceTests
                    .Join(
                        _context.LotTransformers,
                        w => w.SerialNumber,
                        lt => lt.SerialNumber,
                        (w, lt) => new { Winding = w, LotTransformer = lt }
                    )
                    .Where(x =>
                        x.Winding.TransformerTestId == mainId &&
                        x.Winding.SerialNumber == srNo &&
                        x.LotTransformer.TransformerTestId == mainId)
                    .Select(x => new WindingResistanceReportDto
                    {
                        MainId = x.Winding.TransformerTestId,
                        MainDetId = x.LotTransformer.Id,
                        SrNo = x.Winding.SerialNumber,
                        Lot = x.LotTransformer.LotNumber,
                        TapNo = x.Winding.Tap,
                        Temp = x.Winding.Temperature,
                        HVUnit = x.Winding.HV_Unit,
                        LVUnit = x.Winding.LV_Unit,
                        HVUPhaseInput = x.Winding.HV_1U,
                        HVVPhaseInput = x.Winding.HV_1V,
                        HVWPhaseInput = x.Winding.HV_1W,
                        ResistanceHVU = x.Winding.HV_1U,
                        ResistanceHVV = x.Winding.HV_1V,
                        ResistanceHVW = x.Winding.HV_1W,
                        ResistanceLVU = x.Winding.LV_1U,
                        ResistanceLVV = x.Winding.LV_1V,
                        ResistanceLVW = x.Winding.LV_1W,
                        ResistanceType = x.Winding.ResistanceType,
                        HVTestCurrent = x.Winding.HV_TestCurrent,
                        LVTestCurrent = x.Winding.LV_TestCurrent
                    })
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ReportDataService: GetWindingResistanceReportAsync failed for MainId={mainId}, SrNo={srNo}", ex);
                throw;
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;
using Transformer.Infrastructure.Data;

namespace Transformer.Infrastructure.Repositories
{
    public class TempTrtReportRepository : ITempTrtReportRepository
    {
        private readonly AppDbContext _ctx;

        public TempTrtReportRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task UpsertHeaderAsync(TempTrtHeader header)
        {
            // Match on MainId/LotId too, so a Save in one lot never overwrites another
            // lot's header that shares the same serial no. and test key.
            var existing = await _ctx.TempTrtHeaders
                .FirstOrDefaultAsync(h => h.TrSrNo == header.TrSrNo && h.LlKey == header.LlKey
                                       && h.MainId == header.MainId && h.LotId == header.LotId);

            if (existing == null)
            {
                _ctx.TempTrtHeaders.Add(header);
            }
            else
            {
                // wind_h1..wind_h6 belong to Tab-3 Print (winding names HV/LV...). Save does
                // not know them, so keep what is stored instead of overwriting with null.
                header.WindH1 ??= existing.WindH1;
                header.WindH2 ??= existing.WindH2;
                header.WindH3 ??= existing.WindH3;
                header.WindH4 ??= existing.WindH4;
                header.WindH5 ??= existing.WindH5;
                header.WindH6 ??= existing.WindH6;

                header.Id = existing.Id;
                _ctx.Entry(existing).CurrentValues.SetValues(header);
            }

            await _ctx.SaveChangesAsync();
        }

        public async Task ReplaceDetailsAsync(string serialNo, string llKey, IEnumerable<TempTrtDetail> details)
        {
            var existing = await _ctx.TempTrtDetails
                .Where(d => d.TrSrNo == serialNo && d.WorkNo == llKey)
                .ToListAsync();

            _ctx.TempTrtDetails.RemoveRange(existing);
            _ctx.TempTrtDetails.AddRange(details);
            await _ctx.SaveChangesAsync();
        }

        // ── trt_detail  (VB raw readings table — used by RDLC reports) ──────────
        public async Task ReplaceTrtDetailAsync(string serialNo, string llKey, IEnumerable<TrtDetail> details)
        {
            var existing = await _ctx.TrtDetails
                .Where(d => d.TrSrNo == serialNo && d.LlKey == llKey)
                .ToListAsync();

            _ctx.TrtDetails.RemoveRange(existing);
            _ctx.TrtDetails.AddRange(details);
            await _ctx.SaveChangesAsync();
        }

        // ── trt_dgv_header  (column-header captions used by RDLC reports) ───────
        public async Task UpsertTrtDgvHeaderAsync(TrtDgvHeader header)
        {
            var existing = await _ctx.TrtDgvHeaders
                .FirstOrDefaultAsync(h => h.TrSrNo == header.TrSrNo && h.LlKey == header.LlKey);

            if (existing == null)
            {
                _ctx.TrtDgvHeaders.Add(header);
            }
            else
            {
                header.Id = existing.Id;
                _ctx.Entry(existing).CurrentValues.SetValues(header);
            }

            await _ctx.SaveChangesAsync();
        }
    }
}

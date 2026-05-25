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
            var existing = await _ctx.TempTrtHeaders
                .FirstOrDefaultAsync(h => h.TrSrNo == header.TrSrNo && h.LlKey == header.LlKey);

            if (existing == null)
            {
                _ctx.TempTrtHeaders.Add(header);
            }
            else
            {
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
    }
}

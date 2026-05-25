using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface ITempTrtReportRepository
    {
        Task UpsertHeaderAsync(TempTrtHeader header);
        Task ReplaceDetailsAsync(string serialNo, string llKey, IEnumerable<TempTrtDetail> details);
    }
}

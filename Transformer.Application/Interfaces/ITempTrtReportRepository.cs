using System.Collections.Generic;
using System.Threading.Tasks;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Interfaces
{
    public interface ITempTrtReportRepository
    {
        Task UpsertHeaderAsync(TempTrtHeader header);
        Task ReplaceDetailsAsync(string serialNo, string llKey, IEnumerable<TempTrtDetail> details);

        // VB-equivalent: write to trt_detail (raw readings, named columns used by RDLC reports)
        Task ReplaceTrtDetailAsync(string serialNo, string llKey, IEnumerable<TrtDetail> details);

        // VB-equivalent: write column-header captions to trt_dgv_header
        Task UpsertTrtDgvHeaderAsync(TrtDgvHeader header);
    }
}

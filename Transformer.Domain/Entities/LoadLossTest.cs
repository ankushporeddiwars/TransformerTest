using System;

namespace Transformer.Domain.Entities
{
    public class LoadLossTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public decimal? GuaranteedLoadLoss50 { get; set; }
        public decimal? GuaranteedLoadLoss100 { get; set; }
        public decimal? GuaranteedImpedance { get; set; }
        public decimal? ToleranceImpedance { get; set; }
        public int? PTRatio { get; set; }
        public int? CTRatio { get; set; }
        public bool TotalLossCheckBox100 { get; set; }
        public bool TotalLossCheckBox75 { get; set; }
        public decimal? MeasuredLoss { get; set; }
        public decimal? MeasuredImpedance { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public LoadLossTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
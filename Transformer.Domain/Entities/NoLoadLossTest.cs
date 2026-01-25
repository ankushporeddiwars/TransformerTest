using System;

namespace Transformer.Domain.Entities
{
    public class NoLoadLossTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public string? NoLoadLoss { get; set; }
        public string? NoLoadCurrent { get; set; }
        public int? PTRatio { get; set; }
        public int? CTRatio { get; set; }
        public decimal? Voltage { get; set; }
        public decimal? Current { get; set; }
        public decimal? Power { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public NoLoadLossTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
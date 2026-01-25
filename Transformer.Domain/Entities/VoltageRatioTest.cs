using System;

namespace Transformer.Domain.Entities
{
    public class VoltageRatioTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public string? AcceptanceCriteria { get; set; }
        public decimal? HVVoltage { get; set; }
        public decimal? LVVoltage { get; set; }
        public decimal? Ratio { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public VoltageRatioTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
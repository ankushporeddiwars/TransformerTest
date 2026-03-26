using System;

namespace Transformer.Domain.Entities
{
    public class HighVoltageTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public int LotId { get; set; }
        public string? SerialNumber { get; set; }
        public decimal? TestVoltage { get; set; }
        public int? TestDuration { get; set; }
        public string? TestType { get; set; }
        public bool Passed { get; set; }
        public string? Remarks { get; set; }
        public string? LVRemarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public HighVoltageTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
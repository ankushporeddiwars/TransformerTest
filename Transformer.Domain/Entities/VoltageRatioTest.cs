using System;

namespace Transformer.Domain.Entities
{
    public class VoltageRatioTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public int LotId { get; set; }
        public string? SerialNumber { get; set; }
        public int? TapNumber { get; set; }
        public decimal? UV { get; set; }
        public decimal? VW { get; set; }
        public decimal? WU { get; set; }

        public string UPhaseInput { get; set; }
        public string VPhaseInput { get; set; }
        public string WPhaseInput { get; set; }
        public string VectorDetected { get; set; }

        public string accCritData { get; set; }
        public string CalRatio { get; set; }
        public string Result { get; set; }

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
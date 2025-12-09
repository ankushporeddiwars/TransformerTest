using System;

namespace Transformer.Domain.Entities
{
    public class TransformerTest
    {
        public int Id { get; set; }
        public string TransformerName { get; set; }
        public string SerialNumber { get; set; }
        public string Make { get; set; }
        public int ManufacturingYear { get; set; }
        public decimal Rating { get; set; }
        public string RatingUnit { get; set; }
        public string Type { get; set; }
        public string Cooling { get; set; }
        public int HVVoltage { get; set; }
        public int LVVoltage { get; set; }
        public string Vector { get; set; }
        public decimal Frequency { get; set; }
        public int Taps { get; set; }

        // Winding Resistance - Design Values
        public decimal? HV_1U { get; set; }
        public decimal? HV_1V { get; set; }
        public decimal? HV_1W { get; set; }
        public decimal? LV_1U { get; set; }
        public decimal? LV_1V { get; set; }
        public decimal? LV_1W { get; set; }

        // Acceptance Limits
        public decimal? HV_AcceptanceLimit { get; set; }
        public decimal? LV_AcceptanceLimit { get; set; }

        // Test Parameters
        public string HV_TestCurrent { get; set; }
        public string LV_TestCurrent { get; set; }
        public string ResistanceType { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}

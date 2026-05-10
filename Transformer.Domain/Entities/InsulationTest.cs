using System;

namespace Transformer.Domain.Entities
{
    public class InsulationTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public int LotId { get; set; }
        public string? SerialNumber { get; set; }
        public int? InsulationTime { get; set; }
        public decimal? HVE { get; set; }
        public decimal? LVE { get; set; }
        public decimal? HVLV { get; set; }
        public double? Temp { get; set; }
        public string? Result { get; set; }
        public string? HV_E_Volt { get; set; }
        public string? LV_E_Volt { get; set; }
        public string? HV_LV_Volt { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public InsulationTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
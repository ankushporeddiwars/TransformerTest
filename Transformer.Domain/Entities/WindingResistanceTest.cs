using System;

namespace Transformer.Domain.Entities
{
    public class WindingResistanceTest
    {
        public int Id { get; set; }
        public int Tap { get; set; }
        public int Temperature { get; set; }
        public int TransformerTestId { get; set; }
        public int LotId { get; set; }
        public string? SerialNumber { get; set; }
        public int? HV_Unit { get; set; }
        public int? LV_Unit { get; set; }
        public string? HV_1U { get; set; }
        public string? HV_1V { get; set; }
        public string? HV_1W { get; set; }
        public string? LV_1U { get; set; }
        public string? LV_1V { get; set; }
        public string? LV_1W { get; set; }
        public int HV_TestCurrent { get; set; }
        public int LV_TestCurrent { get; set; }
        public string ResistanceType { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public WindingResistanceTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
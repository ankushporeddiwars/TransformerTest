using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    public class WindingResistanceTest
    {
        public int Id { get; set; }
        public string Tap { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,4)")]
        public decimal? Temperature { get; set; }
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
        public string? hvuphaseinput { get; set; }
        public string? hvvphaseinput { get; set; }
        public string? hvwphaseinput { get; set; }
        public string? lvuphaseinput { get; set; }
        public string? lvvphaseinput { get; set; }
        public string? lvwphaseinput { get; set; }
        public int? HV_TestCurrent { get; set; }
        public int? LV_TestCurrent { get; set; }
        public string? ResistanceType { get; set; }
        public double? hvavg { get; set; }
        public double? lvavg { get; set; }
        public double? hv75 { get; set; }
        public double? lv75 { get; set; }
        public string? Result { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public WindingResistanceTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
using System;

namespace Transformer.Domain.Entities
{
    public class InducedOverVoltageTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public int LotId { get; set; }
        public string? SerialNumber { get; set; }
        public decimal? Frequency { get; set; }
        public decimal? Time { get; set; }
        public int? CTRatio { get; set; }
        public int? PTRatio { get; set; }
        public int? TimeVoltageTest { get; set; }
        public decimal? HV_IOVT { get; set; }
        public decimal? LV_IOVT { get; set; }
        public string? AppliedVoltage { get; set; }
        public string? TestType        { get; set; }
        public string? TapNo           { get; set; }
        public string? Result          { get; set; }
        public string? Remark          { get; set; }
        public string? Conclusion      { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public InducedOverVoltageTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
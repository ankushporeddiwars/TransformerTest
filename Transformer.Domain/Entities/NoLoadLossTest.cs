using System;

namespace Transformer.Domain.Entities
{
    public class NoLoadLossTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public int LotId { get; set; }
        public string? SerialNumber { get; set; }
        public decimal? Vms { get; set; }
        public decimal? VMean { get; set; }
        public int? PTRatio { get; set; }
        public int? CTRatio { get; set; }
        public decimal? I1 { get; set; }
        public decimal? I2 { get; set; }
        public decimal? I3 { get; set; }
        public decimal? IAvg { get; set; }
        public decimal? W1 { get; set; }

        public decimal? W2 { get; set; }
        public decimal? W3 { get; set; }
        public decimal? Losses { get; set; }
        public int? TapNo { get; set; }
        public decimal? Frequency { get; set; }
        public string? GuarNoLoadLoss { get; set; }
        public string? GuarNoLoadLossCurr { get; set; }
        public float? CurrentInput1 { get; set; }
        public float? CurrentInput2 { get; set; }
        public float? Volts { get; set; }
        public float? Current100Phase1 { get; set; }
        public float? Current100Phase2 { get; set; }
        public float? Current100Phase3 { get; set; }
        public string? PCorr { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public NoLoadLossTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
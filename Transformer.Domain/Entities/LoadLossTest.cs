using System;

namespace Transformer.Domain.Entities
{
    public class LoadLossTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public int LotId { get; set; }
        public string? SerialNumber { get; set; }
        public int? PTRatio { get; set; }
        public int? CTRatio { get; set; }
        public int? Tap { get; set; }
        public int? Freq { get; set; }
        public decimal Temprature { get; set; }
        public decimal V { get; set; }
        public decimal? I1 { get; set; }
        public decimal? I2 { get; set; }
        public decimal I3 { get; set; }
        public decimal W1 { get; set; }
        public decimal W2 { get; set; }
        public decimal W3 { get; set; }
        public decimal WAmb { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public LoadLossTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
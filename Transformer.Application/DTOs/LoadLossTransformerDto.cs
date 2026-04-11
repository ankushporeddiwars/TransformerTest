namespace Transformer.Applications.DTOs
{
    // Matches TransformerTest entity fields
    public class LoadLossTransformerDto
    {
        public bool     TotalLoss             { get; set; }
        public decimal? GuaranteedLoadLoss100 { get; set; }
        public decimal? GuaranteedImpedence   { get; set; }
        public decimal? TolerenceImpedence    { get; set; }
        public int      Phase                 { get; set; }
        public decimal  Frequency             { get; set; }
        public decimal? GuaranteedLoadLoss50  { get; set; }
    }
}

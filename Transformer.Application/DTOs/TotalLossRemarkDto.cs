namespace Transformer.Applications.DTOs
{
    public class TotalLossDataSet2Dto
    {
        public bool TotalLoss            { get; set; }
        public bool TotalLossCheckBox100 { get; set; }
    }

    public class TotalLossRemarkDto
    {
        // --- Guaranteed Values (Changed from string to decimal) ---
        public decimal? TLGuar_50 { get; set; }
        public decimal? TLGuar_100 { get; set; }
        public decimal? LLGuarImpTol { get; set; }
        public decimal? Zguar100_Plus { get; set; }
        public decimal? Zguar100_Minus { get; set; }
        public decimal? Zguar50 { get; set; }
        public decimal? Zguar100 { get; set; }

        // --- Calculated Percentages and Results ---
        public decimal? Nl_Pc { get; set; }
        public decimal? LL75_50 { get; set; }
        public decimal? LL75_100 { get; set; }
        public decimal? TL75_50 { get; set; }
        public decimal? TL75_100 { get; set; }
        public decimal? Z75_50 { get; set; }
        public decimal? Z75_100 { get; set; }

        // --- Descriptive Fields (Keep as string) ---
        public string? TfCondition { get; set; }
        public string? StarRating { get; set; }

        // Added nTAP to match your SQL table return
        public decimal? nTAP { get; set; }
    }
}

namespace Transformer.Applications.DTOs
{
    // Matches NoLoadLossTest entity + TransformerTest + MasterData
    public class NoLoadLossReportDto
    {
        public int? TapNo { get; set; }
        public decimal? I2 { get; set; }
        public decimal? I3 { get; set; }
        public decimal? I1 { get; set; }
        public decimal? W1 { get; set; }
        public decimal? W2 { get; set; }
        public decimal? W3 { get; set; }
        public decimal? Frequency { get; set; }
        public decimal? Losses { get; set; }
        public string? SerialNumber { get; set; }
        public decimal? Vms { get; set; }
        public decimal TransFrequency { get; set; }
        public string? nllenergised { get; set; }
        public string? WindingPrimary { get; set; }
        public string? WindingSecondary { get; set; }
        public decimal PrimaryVoltage { get; set; }
        public decimal SecondaryVoltage { get; set; }
        public int? CTRatio { get; set; }
        public int? PTRatio { get; set; }
        public string? NoLoadLoass { get; set; }
        public decimal? VMean { get; set; }
        public string? GuarNoLoadLoss { get; set; }
        public string? GuarNoLoadLossCurr { get; set; }
        public float? CurrentInput1 { get; set; }
        public float? CurrentInput2 { get; set; }
        public float? Volts { get; set; }
        public float? Current100Phase1 { get; set; }
        public float? Current100Phase2 { get; set; }
        public float? Current100Phase3 { get; set; }
        public string? PCorr { get; set; }
        public int Conditions { get; set; }
        public decimal? NoLoadCurrentAmps { get; set; }
    }

    public class NoLoadLossReportListDto
    {
        public string Result { get; set; }
        public string Remark { get; set; }
        public string Conclusion { get; set; }
        public string TapNo { get; set; }
        public string TestType { get; set; }
    }
}

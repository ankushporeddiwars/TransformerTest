namespace Transformer.Applications.DTOs
{
    // Matches HighVoltageTest entity
    public class HighVoltageReportDto
    {
        public int       Id                { get; set; }
        public int       TransformerTestId { get; set; }
        public int       LotId             { get; set; }
        public string?   SerialNumber      { get; set; }
        public decimal?  TestVoltage       { get; set; }
        public int?      TestDuration      { get; set; }
        public string?   TestType          { get; set; }
        public bool      Passed            { get; set; }
        public string?   Remarks           { get; set; }
        public string?   LVRemarks         { get; set; }
        public DateTime  CreatedDate       { get; set; }
        public DateTime? ModifiedDate      { get; set; }
    }

    public class HVTestResultDto
    {
        public string? Result     { get; set; }
        public string? Remark     { get; set; }
        public string? Conclusion { get; set; }
        public string? TapNo      { get; set; }
        public string? TestType   { get; set; }
    }
}

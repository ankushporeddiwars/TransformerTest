namespace Transformer.Applications.DTOs
{
    // Matches VoltageRatioTest entity + TransformerTest + FunVectorHeader_TAT
    public class VoltageRatioReportDto
    {
        public int       TransformerTestId { get; set; }
        public string?   SerialNumber      { get; set; }
        public DateTime  CreatedDate       { get; set; }
        public string?   uphaseinput       { get; set; }
        public string?   vphaseinput       { get; set; }
        public string?   wphaseinput       { get; set; }
        public decimal?  UV                { get; set; }
        public decimal?  VW                { get; set; }
        public decimal?  WU                { get; set; }
        public string?   CalRatio          { get; set; }
        public decimal   PrimaryVoltage    { get; set; }
        public decimal   SecondaryVoltage  { get; set; }
        public int       WindingPrimary    { get; set; }
        public int       WindingSecondary  { get; set; }
        public int       Vector            { get; set; }
        public string?   mratio1           { get; set; }
        public string?   mratio2           { get; set; }
        public string?   mratio3           { get; set; }
        public string?   mratio4           { get; set; }
        public string?   mratio5           { get; set; }
        public string?   mratio6           { get; set; }
        public int?      TapNumber         { get; set; }
        public decimal?  HVVoltage         { get; set; }
        public decimal?  LVVoltage         { get; set; }
        public decimal?  Ratio             { get; set; }
        public string?   VectorDetected    { get; set; }
        public string?   accCritData       { get; set; }
        public string?   Result            { get; set; }
    }
}

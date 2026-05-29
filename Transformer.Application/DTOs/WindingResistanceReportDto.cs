namespace Transformer.Applications.DTOs
{
    public class WindingResistanceReportDto
    {
        public int      TransformerTestId { get; set; }   // INT
        public string?  SerialNumber      { get; set; }   // VARCHAR(50)
        public string?  LotName           { get; set; }   // VARCHAR(50)
        public int      Tap               { get; set; }   // INT
        public decimal  Temperature       { get; set; }   // DECIMAL(18,2)
        public string?  WindingPrimary    { get; set; }   // VARCHAR(50)
        public decimal  PrimaryVoltage    { get; set; }   // DECIMAL(18,2)
        public string?  HV_Unit             { get; set; }   // VARCHAR(50)
        public string?  hvuphaseinput       { get; set; }   // VARCHAR(50)
        public string?  hvwphaseinput       { get; set; }   // VARCHAR(50)
        public string?  hvvphaseinput       { get; set; }   // VARCHAR(50)
        public decimal? resistnacehvuphase  { get; set; }   // DECIMAL(18,4)
        public decimal? resistnacehvvphase  { get; set; }   // DECIMAL(18,4)
        public decimal? resistnacehvwphase  { get; set; }   // DECIMAL(18,4)
        public decimal  hv75                { get; set; }   // DECIMAL(18,4)
        public decimal  hvavg               { get; set; }   // DECIMAL(18,4)
        public string?  material            { get; set; }   // VARCHAR(50)
        public string?  Result              { get; set; }   // VARCHAR(50)
    }

    public class WindingResistancePhaseDto
    {
        public string? Phase      { get; set; }
        public string? TapChanger { get; set; }
    }

    public class WindingResistancePanelDto
    {
        public int? ChkShowResult { get; set; }
        public string location { get; set; }
    }
}

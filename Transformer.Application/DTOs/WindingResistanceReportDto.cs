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
        public string?  HV_Unit           { get; set; }   // VARCHAR(50)
        public string?  HVUPhaseInput     { get; set; }   // VARCHAR(50)
        public string?  HVWPhaseInput     { get; set; }   // VARCHAR(50)
        public string?  HVVPhaseInput     { get; set; }   // VARCHAR(50)
        public decimal? ResistanceHVU     { get; set; }   // DECIMAL(18,4)
        public decimal? ResistanceHVV     { get; set; }   // DECIMAL(18,4)
        public decimal? ResistanceHVW     { get; set; }   // DECIMAL(18,4)
        public decimal  HV75              { get; set; }   // DECIMAL(18,4)
        public decimal  HVAvg             { get; set; }   // DECIMAL(18,4)
        public string?  Material          { get; set; }   // VARCHAR(50)
        public string?  Result            { get; set; }   // VARCHAR(50)
    }

    public class WindingResistancePhaseDto
    {
        public string? Phase      { get; set; }
        public string? TapChanger { get; set; }
    }

    public class WindingResistancePanelDto
    {
        public int? ChkShowResult { get; set; }
    }
}

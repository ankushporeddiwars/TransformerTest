namespace Transformer.Applications.DTOs
{
    // Matches InsulationTest entity
    public class InsulationReportDto
    {
        public int       TransformerTestId { get; set; }
        public string?   SerialNumber      { get; set; }
        public DateTime  CreatedDate       { get; set; }
        public int?      Temp              { get; set; }
        public decimal?  LVE               { get; set; }
        public decimal?  HVE               { get; set; }
        public decimal?  HVLV              { get; set; }
        public int?      InsulationTime    { get; set; }
        public string?   Result            { get; set; }
        public string?   HV_E_Volt         { get; set; }
        public string?   LV_E_Volt         { get; set; }
        public string?   HV_LV_Volt        { get; set; }
    }
}

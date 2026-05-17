namespace Transformer.Applications.DTOs
{
    public class CalEffRegulationDto
    {
        public string?  tap_position { get; set; }
        public int?     rating       { get; set; }  // SQL INT
        public string?  LV_Short     { get; set; }
        public int?     HV_Short     { get; set; }  // SQL INT
        public string?  Cukw         { get; set; }
        public string?  rnll         { get; set; }
        public decimal? pz75         { get; set; }  // SQL DECIMAL
        public string?  gvr          { get; set; }
        public string?  ll75         { get; set; }
        public string?  ratedvolt    { get; set; }
        public string?  cs           { get; set; }
        public decimal? reg          { get; set; }  // SQL DECIMAL
        public string?  h            { get; set; }
    }
}

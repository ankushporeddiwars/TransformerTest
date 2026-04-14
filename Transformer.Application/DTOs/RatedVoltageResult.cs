namespace Transformer.Applications.DTOs
{
    public class RatedVoltageResult
    {
        public int?     TapNo        { get; set; }
        public double?  VolVariation { get; set; }
        public string?  VolVar1Wind  { get; set; }
        public double?  RatedVolP1   { get; set; }
        public double?  RatedVolS1   { get; set; }
        public int?     MainId       { get; set; }
        public double?  Ratio        { get; set; }
    }
}

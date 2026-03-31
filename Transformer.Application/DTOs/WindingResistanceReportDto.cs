namespace Transformer.Applications.DTOs
{
    public class WindingResistanceReportDto
    {
        // From LotTransformer (BulkMainDET)
        public int    MainId          { get; set; }
        public int    MainDetId       { get; set; }
        public string SrNo            { get; set; }
        public string Lot             { get; set; }

        // From WindingResistanceTest
        public int    TapNo           { get; set; }
        public int    Temp            { get; set; }
        public int?   HVUnit          { get; set; }
        public int?   LVUnit          { get; set; }

        // HV Phase Inputs
        public string HVUPhaseInput   { get; set; }
        public string HVVPhaseInput   { get; set; }
        public string HVWPhaseInput   { get; set; }

        // HV Resistance Results
        public string ResistanceHVU   { get; set; }
        public string ResistanceHVV   { get; set; }
        public string ResistanceHVW   { get; set; }

        // LV Resistance Results
        public string ResistanceLVU   { get; set; }
        public string ResistanceLVV   { get; set; }
        public string ResistanceLVW   { get; set; }

        // Test Info
        public string ResistanceType  { get; set; }
        public int    HVTestCurrent   { get; set; }
        public int    LVTestCurrent   { get; set; }
    }
}

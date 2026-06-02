namespace Transformer.Applications.DTOs
{
    public class TATReportDataSet1Dto
    {
        public int      Id                           { get; set; }
        public string?  Make                         { get; set; }
        public string?  PoNumber                     { get; set; }
        public DateTime? PODate                      { get; set; }
        public decimal? TransfomerQty                { get; set; }
        public DateTime? TestDate                    { get; set; }
        public string?  Phase                        { get; set; }
        public string?  Winding                      { get; set; }
        public string?  Vector                       { get; set; }
        public string?  WindingPrimary               { get; set; }
        public string?  WindingSecondary             { get; set; }
        public string?  Cooling                      { get; set; }
        public string?  PrimaryOne                   { get; set; }
        public string?  PrimaryTwo                   { get; set; }
        public string?  PrimaryThree                 { get; set; }
        public string?  PrimaryFour                  { get; set; }
        public string?  SecondaryOne                 { get; set; }
        public string?  SecondaryTwo                 { get; set; }
        public string?  SecondaryThree               { get; set; }
        public string?  SecondaryFour                { get; set; }
        public decimal? KVA                          { get; set; }
        public decimal? SecondaryKVA                 { get; set; }
        public decimal? PrimaryVoltage               { get; set; }
        public decimal? SecondaryVoltage             { get; set; }
        public decimal? PrimaryCurrent               { get; set; }
        public decimal? SecondaryCurrent             { get; set; }
        public string?  TempRise                     { get; set; }
        public string?  TemperatureWinding           { get; set; }
        public string?  ReferenceStandard            { get; set; }
        public string?  Witness1                     { get; set; }
        public int?     Rating                       { get; set; }
        public string?  Witness2                     { get; set; }
        public string?  Type                         { get; set; }
        public string?  ReviewedBy                   { get; set; }
        public int?     TestedBy                     { get; set; }
        public decimal? Frequency                    { get; set; }
        public string?  HV_1U                        { get; set; }
        public string?  HV_1V                        { get; set; }
        public string?  HV_1W                        { get; set; }
        public string?  LV_1U                        { get; set; }
        public string?  LV_1V                        { get; set; }
        public string?  LV_1W                        { get; set; }
        public string?  AcceptanceTolerence          { get; set; }
        public int?     InsulationTime               { get; set; }
        public string?  AcceptanceCriteriavoltageRatio { get; set; }
        public decimal? Time                         { get; set; }
        public int?     HV_Unit                      { get; set; }
        public int?     LV_Unit                      { get; set; }
        public int?     Root                         { get; set; }
        public bool?    VectorVoltageRatio           { get; set; }
        public bool?    Efficiency                   { get; set; }
        public string?  Notes                        { get; set; }
    }

    public class TATReportDataSet2Dto
    {
        public DateTime? CreatedDate { get; set; }
    }

    public class SubreportCountDto
    {
        public int trt_det_count    { get; set; }
        public int trt3_count       { get; set; }
        public int resistcurve_count { get; set; }
    }
}

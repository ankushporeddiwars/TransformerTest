namespace Transformer.Applications.DTOs
{
    public class ResistCurveDs1Dto
    {
        public string? CoolC      { get; set; }
        public byte[]? Image      { get; set; }
        public string? RatingUnit { get; set; }
    }

    public class ResistCurveDs5Dto
    {
        public string? Mva      { get; set; }
        public string? Vector   { get; set; }
        public string? Cooling  { get; set; }
        public string? Hv       { get; set; }
        public string? TrSrNo   { get; set; }
        public string? CoolC    { get; set; }
        public string? LlKey    { get; set; }
        public string? CoolType { get; set; }
        public double? Curr     { get; set; }
        public double? Volt     { get; set; }
        public float?  RIndex   { get; set; }
        public string? Phase    { get; set; }
        public string? CoolUnit { get; set; }
        public byte[]? Image    { get; set; }
    }

    public class ResistCurveDs10Dto
    {
        public string? ReferenceStd { get; set; }
    }

    // trt_detHeader report — DataSet1 (temp_trt_det JOIN temp_trt_header)
    public class TrtDetHeaderDs1Dto
    {
        public string? F1   { get; set; }
        public string? F2   { get; set; }
        public string? F3   { get; set; }
        public string? F4   { get; set; }
        public string? F5   { get; set; }
        public string? F6   { get; set; }
        public string? F7   { get; set; }
        public string? F8   { get; set; }
        public string? F9   { get; set; }
        public string? Totr { get; set; }
        public string? Mwtr { get; set; }
        public string? Hstr { get; set; }
        public string? H1   { get; set; }
        public string? H2   { get; set; }
        public string? H3   { get; set; }
        public string? H4   { get; set; }
        public string? H5   { get; set; }
        public string? H6   { get; set; }
    }

    // trt_detHeader report — DataSetControlPanel
    public class TrtDetHeaderControlPanelDto
    {
        public string? TempIn      { get; set; }
        public string? PageNoStart { get; set; }
        public string? PageNoTotal { get; set; }
    }
}

namespace Transformer.Applications.DTOs
{
    public class ResistCurveDs1Dto
    {
        public string? coolc      { get; set; }
        public byte[]? image      { get; set; }
        public string? RatingUnit { get; set; }
    }

    public class ResistCurveDs5Dto
    {
        public string? mva       { get; set; }
        public string? vector    { get; set; }
        public string? cooling   { get; set; }
        public string? hv        { get; set; }
        public string? trsrno    { get; set; }
        public string? coolc     { get; set; }
        public string? ll_key    { get; set; }
        public string? cool_type { get; set; }
        public double? curr      { get; set; }
        public double? volt      { get; set; }
        public float?  rindex    { get; set; }
        public string? phase     { get; set; }
        public string? cool_unit { get; set; }
        public byte[]? image     { get; set; }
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
        public string? totr { get; set; }
        public string? mwtr { get; set; }
        public string? hstr { get; set; }
        public string? h1   { get; set; }
        public string? h2   { get; set; }
        public string? h3   { get; set; }
        public string? h4   { get; set; }
        public string? h5   { get; set; }
        public string? h6   { get; set; }
    }

    // trt_detHeader report — DataSetControlPanel
    public class TrtDetHeaderControlPanelDto
    {
        public string? TempIn      { get; set; }
        public string? PageNoStart { get; set; }
        public string? PageNoTotal { get; set; }
    }
}

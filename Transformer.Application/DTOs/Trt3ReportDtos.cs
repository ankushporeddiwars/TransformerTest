namespace Transformer.Applications.DTOs
{
    public class Trt3DataSet1Dto
    {
        // ── from temp_trt_header (head) ────────────────────────────────────────
        public string? Supp            { get; set; }
        public string? Short           { get; set; }
        public string? cool_type        { get; set; }
        public string? Rcurr           { get; set; }
        public string? Mnll            { get; set; }
        public string? Mll             { get; set; }
        public string? Tll             { get; set; }
        public string? Tcp             { get; set; }
        public string? TapDesg         { get; set; }
        public string? Mf              { get; set; }
        public string? H1              { get; set; }
        public string? H2              { get; set; }
        public string? H3              { get; set; }
        public string? H4              { get; set; }
        public string? H5              { get; set; }
        public string? H6              { get; set; }
        public string? H7              { get; set; }
        public string? H8              { get; set; }
        public string? H9              { get; set; }
        public string? H10             { get; set; }
        public string? H11             { get; set; }
        public string? H12             { get; set; }
        public string? H13             { get; set; }
        public string? H14             { get; set; }
        public string? H15             { get; set; }
        public string? H16             { get; set; }
        public string? H17             { get; set; }
        public string? H18             { get; set; }
        public string? H19             { get; set; }
        public string? H20             { get; set; }
        public string? H155            { get; set; }
        public string? Fo1             { get; set; }
        public string? Fo2             { get; set; }
        public string? Fo3             { get; set; }
        public string? Fo4             { get; set; }
        public string? Fo5             { get; set; }
        public string? Fo6             { get; set; }
        public string? Fo7             { get; set; }
        public string? Fo8             { get; set; }
        public string? Fo9             { get; set; }
        public string? Fo10            { get; set; }
        public string? Fo11            { get; set; }
        public string? Fo12            { get; set; }
        public string? Fo13            { get; set; }
        public string? Fo14            { get; set; }
        public string? Fo15            { get; set; }
        public string? Fo16            { get; set; }
        public float?  YrlyAvgTmp      { get; set; }
        public string? MB1             { get; set; }
        public string? MB2             { get; set; }
        public string? CB1             { get; set; }
        public string? CB2             { get; set; }
        public string? CB3             { get; set; }
        public string? w_i1             { get; set; }
        public string? w_i2             { get; set; }
        public string? w_o1             { get; set; }
        public string? w_o2             { get; set; }
        // ── from temp_trt_detail (det) ─────────────────────────────────────────
        public string? F1              { get; set; }
        public string? F2              { get; set; }
        public string? F3              { get; set; }
        public string? F4              { get; set; }
        public string? F5              { get; set; }
        public string? F6              { get; set; }
        public string? F7              { get; set; }
        public string? F8              { get; set; }
        public string? F9              { get; set; }
        public string? F10             { get; set; }
        public string? F11             { get; set; }
        public string? F12             { get; set; }
        public string? F13             { get; set; }
        public string? F14             { get; set; }
        public string? F15             { get; set; }
        public string? F16             { get; set; }
        public string? F17             { get; set; }
        public string? F18             { get; set; }
        public string? F20             { get; set; }
        public string? F21             { get; set; }
        public string? F22             { get; set; }
        public string? F23             { get; set; }
        public string? F24             { get; set; }
        public string? F205            { get; set; }
        public string? Ft4             { get; set; }
        public float?  PIndex          { get; set; }
        public string? Term            { get; set; }
        // ── det fo columns aliased as fo1data..fo16data ────────────────────────
        public string? Fo1Data         { get; set; }
        public string? Fo2Data         { get; set; }
        public string? Fo3Data         { get; set; }
        public string? Fo4Data         { get; set; }
        public string? Fo5Data         { get; set; }
        public string? Fo6Data         { get; set; }
        public string? Fo7Data         { get; set; }
        public string? Fo8Data         { get; set; }
        public string? Fo9Data         { get; set; }
        public string? Fo10Data        { get; set; }
        public string? Fo11Data        { get; set; }
        public string? Fo12Data        { get; set; }
        public string? Fo13Data        { get; set; }
        public string? Fo14Data        { get; set; }
        public string? Fo15Data        { get; set; }
        public string? Fo16Data        { get; set; }
        // ── det duplicates aliased as Expr13..Expr21 ───────────────────────────
        public string? Expr13          { get; set; }
        public string? Expr14          { get; set; }
        public string? Expr15          { get; set; }
        public string? Expr16          { get; set; }
        public string? Expr17          { get; set; }
        public string? Expr18          { get; set; }
        public string? Expr19          { get; set; }
        public string? Expr20          { get; set; }
        public string? Expr21          { get; set; }
        public string? FTopOil2        { get; set; }
        public string? FTopOil3        { get; set; }
        // ── constants / joined ─────────────────────────────────────────────────
        public string? RatingUnit      { get; set; }
        public string? HvDesg          { get; set; }
        public string? RefTemp         { get; set; }
        public string? ReferenceStandard { get; set; }
    }

    public class Trt3DataSet5Dto
    {
        public string? Dry { get; set; }
    }

    public class Trt3ControlPanelDto
    {
        public string? TempIn    { get; set; }
        public bool?   HideKwKvA { get; set; }
    }

    public class Trt3DataSet8Dto
    {
        public bool?   TestPassedCheck    { get; set; }
        public string? AcceptanceCriteria { get; set; }
        public bool?   AcceptanceCheck    { get; set; }
    }
}

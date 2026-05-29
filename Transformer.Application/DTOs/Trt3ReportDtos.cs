namespace Transformer.Applications.DTOs
{
    public class Trt3DataSet1Dto
    {
        // ── from temp_trt_header (head) ────────────────────────────────────────
        // Property names match RDL DataField names exactly (case-sensitive binding)
        public string? supp            { get; set; }
        public string? @short          { get; set; }
        public string? cool_type       { get; set; }
        public string? rcurr           { get; set; }
        public string? mnll            { get; set; }
        public string? mll             { get; set; }
        public string? tll             { get; set; }
        public string? tcp             { get; set; }
        public string? tapdesg         { get; set; }
        public string? mf              { get; set; }
        public string? h1              { get; set; }
        public string? h2              { get; set; }
        public string? h3              { get; set; }
        public string? h4              { get; set; }
        public string? h5              { get; set; }
        public string? h6              { get; set; }
        public string? h7              { get; set; }
        public string? h8              { get; set; }
        public string? h9              { get; set; }
        public string? h10             { get; set; }
        public string? h11             { get; set; }
        public string? h12             { get; set; }
        public string? h13             { get; set; }
        public string? h14             { get; set; }
        public string? h15             { get; set; }
        public string? h16             { get; set; }
        public string? h17             { get; set; }
        public string? h18             { get; set; }
        public string? h19             { get; set; }
        public string? h20             { get; set; }
        public string? h155            { get; set; }
        public string? fo1             { get; set; }
        public string? fo2             { get; set; }
        public string? fo3             { get; set; }
        public string? fo4             { get; set; }
        public string? fo5             { get; set; }
        public string? fo6             { get; set; }
        public string? fo7             { get; set; }
        public string? fo8             { get; set; }
        public string? fo9             { get; set; }
        public string? fo10            { get; set; }
        public string? fo11            { get; set; }
        public string? fo12            { get; set; }
        public string? fo13            { get; set; }
        public string? fo14            { get; set; }
        public string? fo15            { get; set; }
        public string? fo16            { get; set; }
        public float?  YrlyAvgTmp      { get; set; }
        public string? MB1             { get; set; }
        public string? MB2             { get; set; }
        public string? CB1             { get; set; }
        public string? CB2             { get; set; }
        public string? CB3             { get; set; }
        public string? w_i1            { get; set; }
        public string? w_i2            { get; set; }
        public string? w_o1            { get; set; }
        public string? w_o2            { get; set; }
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
        public string? f23             { get; set; }
        public string? f24             { get; set; }
        public string? F205            { get; set; }
        public string? ft4             { get; set; }
        public float?  pindex          { get; set; }
        public string? term            { get; set; }
        // ── det fo columns aliased as fo1data..fo16data ────────────────────────
        public string? fo1data         { get; set; }
        public string? fo2data         { get; set; }
        public string? fo3data         { get; set; }
        public string? fo4data         { get; set; }
        public string? fo5data         { get; set; }
        public string? fo6data         { get; set; }
        public string? fo7data         { get; set; }
        public string? fo8data         { get; set; }
        public string? fo9data         { get; set; }
        public string? fo10data        { get; set; }
        public string? fo11data        { get; set; }
        public string? fo12data        { get; set; }
        public string? fo13data        { get; set; }
        public string? fo14data        { get; set; }
        public string? fo15data        { get; set; }
        public string? fo16data        { get; set; }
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
        public string? fTopOil2        { get; set; }
        public string? fTopOil3        { get; set; }
        // ── constants / joined ─────────────────────────────────────────────────
        public string? RatingUnit      { get; set; }
        public string? hvdesg          { get; set; }
        public string? reftemp         { get; set; }
        public string? ReferenceStandard { get; set; }
    }

    public class Trt3DataSet5Dto
    {
        public string? dry { get; set; }
    }

    public class Trt3ControlPanelDto
    {
        public string? TempIn     { get; set; }
        public bool?   HidekwkvA  { get; set; }
    }

    public class Trt3DataSet8Dto
    {
        public bool?   TestPassedCheck    { get; set; }
        public string? AcceptanceCriteria { get; set; }
        public bool?   AcceptanceCheck    { get; set; }
    }
}

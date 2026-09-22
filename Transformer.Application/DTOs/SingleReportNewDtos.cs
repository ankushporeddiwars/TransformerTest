namespace Transformer.Applications.DTOs
{
    // Query 1: SELECT PageNoStart, PageNoTotal, PrintType FROM TblCTPanel
    public class CTpanelPrintDto
    {
        public string? PageNoStart { get; set; }
        public string? PageNoTotal { get; set; }
        public string? PrintType   { get; set; }
    }

    // Query 2: SELECT approvedby, approvedbydesg, testedby, testedbydesg,
    //          witnessby, witnessbydesg, WoId, SampleCode, ToTestDate
    //          FROM torder_TAT WHERE MainID=@mainid AND srno=@srno
    public class TOrderTATReportDto
    {
        public string?   approvedby     { get; set; }
        public string?   approvedbydesg { get; set; }
        public string?   testedby       { get; set; }
        public string?   testedbydesg   { get; set; }
        public string?   witnessby      { get; set; }
        public string?   witnessbydesg  { get; set; }
        public string?   WoId           { get; set; }
        public string?   SampleCode     { get; set; }
        public DateTime? ToTestDate     { get; set; }
    }

    // Full TAT order join query
    public class TOrderTATFullDto
    {
        public DateTime? FromTestDate   { get; set; }
        public DateTime? ToTestDate     { get; set; }
        public DateTime? WoIdate        { get; set; }
        public string?   custaddr       { get; set; }
        public string?   note1          { get; set; }
        public string?   note2          { get; set; }
        public string?   note3          { get; set; }
        public string?   note4          { get; set; }
        public string?   note5          { get; set; }
        public string?   WoId           { get; set; }
        public string?   Make           { get; set; }
        public string?      ReferenceStandard { get; set; }
        public int?      Rating         { get; set; }
        public string?   srno           { get; set; }
        public string?   DateFormat     { get; set; }
        public string?   HeadOfLab      { get; set; }
        public string?   HeadOfLabDesg  { get; set; }
        public string?   HOL            { get; set; }
        public bool?     ShowCol4       { get; set; }
        public string?   WitnessedBy    { get; set; }
        public bool?     ShowWitnessedBy { get; set; }
        public string?   WitnessName1   { get; set; }
        public string?   WitnessDesg1   { get; set; }
        public string?   WitnessName2   { get; set; }
        public string?   WitnessDesg2   { get; set; }
        public string?   WitnessName3   { get; set; }
        public string?   WitnessDesg3   { get; set; }
        public string?   WitnessName4   { get; set; }
        public string?   WitnessDesg4   { get; set; }
        public DateTime? WoIssueDate    { get; set; }
    }

    // Query 3: SELECT reportno, mainid, srno FROM FreezeData
    //          WHERE mainid=@mainid AND srno=@srno
    public class FreezeDataReportDto
    {
        public string? reportno { get; set; }
        public int     Mainid   { get; set; }
        public string? Srno     { get; set; }
    }

    // Query 4: SELECT ULRno FROM GenerateULRNo
    //          WHERE mainid=@mainid AND srno=@srno
    public class GenerateULRnoDto
    {
        public string? ULRno { get; set; }
    }

    // SELECT MainID, srno, lot, SampleSrno, SampleDetails, SampleSpec
    // FROM OrderSampleDetail_TAT WHERE MainID=@mainid AND srno=@srno AND SampleSpec <> ''
    public class OrderSampleDetailTATDto
    {
        public int     MainID        { get; set; }
        public string? Srno          { get; set; }
        public string? Lot           { get; set; }
        public int?    SampleSrno    { get; set; }
        public string? SampleDetails { get; set; }
        public string? SampleSpec    { get; set; }
    }

    // SELECT MainID, srno, lot, TestSrno, TestDetails, TestSpec, Showdata
    // FROM OrderTestDetail_TAT WHERE MainID=@mainid AND srno=@srno AND Showdata='True'
    public class OrderTestDetailTATDto
    {
        public int     MainID      { get; set; }
        public string? Srno        { get; set; }
        public string? Lot         { get; set; }
        public int?    TestSrno    { get; set; }
        public string? TestDetails { get; set; }
        public string? TestSpec    { get; set; }
        public bool?   Showdata    { get; set; }  // SQL BIT column
    }

    // SELECT ISNULL(SampleRemark, '') AS Expr1, ISNULL(SampleRemark2, '') AS Expr2
    // FROM torder_TAT WHERE MainID=@mainid AND srno=@srno
    public class SampleRemarkDto
    {
        public string? Expr1 { get; set; }
        public string? Expr2 { get; set; }
    }

    // SELECT MainID, srno, lot, TestName, FileName, UploadedImage
    // FROM AllTest_UploadImage_TAT WHERE MainID=@mainid AND srno=@srno
    public class AllTestDiagramImagesDto
    {
        public int?    MainID        { get; set; }
        public string? Srno          { get; set; }
        public string? Lot           { get; set; }
        public string? TestName      { get; set; }
        public string? FileName      { get; set; }
        public byte[]? UploadedImage { get; set; }
    }
}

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
        public string?   ApprovedBy     { get; set; }
        public string?   ApprovedByDesg { get; set; }
        public string?   TestedBy       { get; set; }
        public string?   TestedByDesg   { get; set; }
        public string?   WitnessBy      { get; set; }
        public string?   WitnessByDesg  { get; set; }
        public string?   WoId           { get; set; }
        public string?   SampleCode     { get; set; }
        public DateTime? ToTestDate     { get; set; }
    }

    // Query 3: SELECT reportno, mainid, srno FROM FreezeData
    //          WHERE mainid=@mainid AND srno=@srno
    public class FreezeDataReportDto
    {
        public string? Reportno { get; set; }
        public int     Mainid   { get; set; }
        public string? Srno     { get; set; }
    }

    // Query 4: SELECT ULRno FROM GenerateULRNo
    //          WHERE mainid=@mainid AND srno=@srno
    public class GenerateULRnoDto
    {
        public string? ULRno { get; set; }
    }
}

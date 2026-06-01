namespace Transformer.Applications.DTOs
{
    // Matches HeaderInfo TVF + TransformerTest + MasterData
    public class CustomerInfoDto
    {
        public string?   Make               { get; set; }
        public string?   PoNumber           { get; set; }
        public DateOnly  PODate             { get; set; }
        public decimal   TransfomerQty      { get; set; }
        public DateOnly  TestDate           { get; set; }
        public string?   Phase              { get; set; }
        public string?   Winding            { get; set; }
        public string?   Vector             { get; set; }
        public string?   WindingPrimary     { get; set; }
        public string?   WindingSecondary   { get; set; }
        public string?   Cooling            { get; set; }
        public decimal   PrimaryVoltage     { get; set; }
        public decimal   SecondaryVoltage   { get; set; }
        public decimal   PrimaryCurrent     { get; set; }
        public decimal   SecondaryCurrent   { get; set; }
        public string?   Witness1           { get; set; }
        public string?   Witness2           { get; set; }
        public string?   ReferenceStandard  { get; set; }
        public string?   Rating             { get; set; }
        public string?   TestedBy           { get; set; }
        public string?   Type               { get; set; }
        public string?   SerialNumber       { get; set; }
        public int       MainID             { get; set; }
        public decimal   KVA                { get; set; }
        public decimal   SecondaryKVA       { get; set; }
        public string?   Frequency          { get; set; }
        public string?   OilQuantity        { get; set; }
        public string?   WindingMaterial    { get; set; }
        public string?   Conditions         { get; set; }
        public string?   StarRating         { get; set; }
        public string?   TapChanger         { get; set; }
        public string?   PrimaryOne         { get; set; }
        public string?   PrimaryTwo         { get; set; }
        public string?   PrimaryThree       { get; set; }
        public string?   PrimaryFour        { get; set; }
        public string?   SecondaryOne       { get; set; }
        public string?   SecondaryTwo       { get; set; }
        public string?   SecondaryThree     { get; set; }
        public string?   SecondaryFour      { get; set; }
        public string?   TempRise           { get; set; }
        public string?   TemperatureWinding { get; set; }
    }

    // Matches ReportHeader entity
    public class ReportHeaderDto
    {
        public int      Id                     { get; set; }
        public string?  CompanyName            { get; set; }
        public string?  CompanyAddress         { get; set; }
        public string?  CompanyPhone           { get; set; }
        public string?  CompanyEmail           { get; set; }
        public string?  DocumentNo             { get; set; }
        public string?  RevisionNo             { get; set; }
        public string?  Division               { get; set; }
        public string?  ReportTitle            { get; set; }
        public string?  ReportSubtitle         { get; set; }
        public string?  SalesOrderNo           { get; set; }
        public string?  SerialNo               { get; set; }
        public string?  RefStandard            { get; set; }
        public string?  ReportDate             { get; set; }
        public bool     IsJobRating            { get; set; }
        public string?  Logo1Path              { get; set; }
        public byte[]?  Logo1Data              { get; set; }
        public bool     ShowCertNo             { get; set; }
        public string?  CertNo                 { get; set; }
        public decimal? Logo1MarginLeft        { get; set; }
        public decimal? Logo1MarginTop         { get; set; }
        public string?  Logo2Path              { get; set; }
        public byte[]?  Logo2Data              { get; set; }
        public bool     ShowTagLine            { get; set; }
        public string?  TagLine                { get; set; }
        public decimal? Logo2MarginLeft        { get; set; }
        public decimal? Logo2MarginTop         { get; set; }
        public bool     ShowReportFooter       { get; set; }
        public bool     ShowWitnessedBy        { get; set; }
        public string?  WitnessedBy            { get; set; }
        public bool     ShowCol1_1             { get; set; }
        public string?  TestedBy               { get; set; }
        public bool     ShowCol1_2             { get; set; }
        public string?  Col1_2                 { get; set; }
        public bool     ShowCol3               { get; set; }
        public string?  ReviewedBy             { get; set; }
        public bool     ShowCol4               { get; set; }
        public string?  HOL                    { get; set; }
        public string?  PageNo                 { get; set; }
        public bool     IsPageFormat123        { get; set; }
        public bool     ShowWitnessDesignation { get; set; }
        public bool     ShowReportHeader       { get; set; }
        public bool     ShowLogo               { get; set; }
        public bool     ShowDate               { get; set; }
        public bool     ShowPageNumber         { get; set; }
        public string?   FooterText             { get; set; }
        public string?   AuthSignatureTitle     { get; set; }
        public DateTime  CreatedDate            { get; set; }
        public DateTime? ModifiedDate           { get; set; }
    }
}

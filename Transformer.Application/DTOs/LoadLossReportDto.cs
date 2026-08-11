namespace Transformer.Applications.DTOs
{
    // Matches LoadLossTest entity
    public class LoadLossReportDto
    {
        public int       Id               { get; set; }
        public int       TransformerTestId { get; set; }
        public int       LotId            { get; set; }
        public string?   SerialNumber     { get; set; }
        public int?      PTRatio          { get; set; }
        public int?      CTRatio          { get; set; }
        public int?      Tap              { get; set; }
        public decimal?  Freq             { get; set; }
        // Non-nullable in the LoadLossTest entity, but this report reads the raw table via
        // SqlQueryRaw — EF calls SqlDataReader.GetDecimal() straight off the property's
        // declared type with no DBNull check, so any legacy/partial row that actually has
        // NULL here (this table isn't exclusively written through EF's validation) throws
        // "Data is Null" instead of the report just showing a blank. Nullable here purely to
        // survive that; I3 was already flagged by the same crash since the entity itself
        // declares it decimal? but this DTO had it as non-nullable.
        public decimal?  Temprature       { get; set; }
        public decimal?  V                { get; set; }
        public decimal?  I1               { get; set; }
        public decimal?  I2               { get; set; }
        public decimal?  I3               { get; set; }
        public decimal?  W1               { get; set; }
        public decimal?  W2               { get; set; }
        public decimal?  W3               { get; set; }
        public decimal?  WAmb             { get; set; }
        public decimal?  Temp             { get; set; }
        public decimal?  LoadLossAt50     { get; set; }
        public decimal?  LoadLossAt100    { get; set; }
        public int       Percentage50_100 { get; set; }
        public decimal?  VoltsAt100       { get; set; }
        public decimal?  LL1At75          { get; set; }
        public decimal?  TLAt50           { get; set; }
        public decimal?  LL2At75          { get; set; }
        public decimal?  TLAt100          { get; set; }
        public decimal?  RatedVolt        { get; set; }
        public decimal?  Rating           { get; set; }
        public decimal?  Zamb             { get; set; }
        public decimal?  Ramb             { get; set; }
        public decimal?  Xamb             { get; set; }
        public decimal?  R75              { get; set; }
        public decimal?  Z75              { get; set; }
        public decimal?  Voltage1         { get; set; }
        public decimal?  Voltage2         { get; set; }
        public decimal?  Voltage3         { get; set; }
        public bool? TotalLoss            { get; set; }
        public DateTime  CreatedDate      { get; set; }
        public DateTime? ModifiedDate     { get; set; }
    }
}

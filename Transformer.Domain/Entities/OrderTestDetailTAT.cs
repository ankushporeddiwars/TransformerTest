using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("OrderTestDetail_TAT")]
    public class OrderTestDetailTAT
    {
        [Key]
        public int    Id          { get; set; }
        public int?   MainID      { get; set; }
        public string? Srno       { get; set; }
        public string? Lot        { get; set; }
        public int?   TestSrno   { get; set; }
        public string? TestDetails { get; set; }
        public string? TestSpec   { get; set; }
        public bool?  Showdata   { get; set; }
    }
}

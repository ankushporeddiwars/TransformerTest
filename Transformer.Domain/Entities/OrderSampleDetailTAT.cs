using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("OrderSampleDetail_TAT")]
    public class OrderSampleDetailTAT
    {
        [Key]
        public int    Id            { get; set; }
        public int?   MainID        { get; set; }
        public string? Srno         { get; set; }
        public string? Lot          { get; set; }
        public int?   SampleSrno   { get; set; }
        public string? SampleDetails { get; set; }
        public string? SampleSpec   { get; set; }
    }
}

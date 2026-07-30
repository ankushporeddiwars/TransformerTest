using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("IOVTTestResult")]
    public class IOVTTestResult
    {
        [Key]
        public int Id { get; set; }
        public int? MainID { get; set; }
        public string? Srno { get; set; }
        public string? Lot { get; set; }
        public string? TestType { get; set; }
        public string? TapNo { get; set; }
        public string? Result { get; set; }
        public string? Remark { get; set; }
        public string? Conclusion { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("AllTest_UploadImage_TAT")]
    public class AllTestUploadImageTAT
    {
        [Key]
        public int     Id            { get; set; }
        public int?    MainID        { get; set; }
        public string? SrNo          { get; set; }
        public string? Lot           { get; set; }
        public string? TestName      { get; set; }
        public string? FileName      { get; set; }
        public byte[]? UploadedImage { get; set; }
    }
}

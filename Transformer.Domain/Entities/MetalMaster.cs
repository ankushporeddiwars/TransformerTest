using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("METALMASTER")]
    public class MetalMaster
    {
        [Key]
        [Column("METALID")]
        public int MetalId { get; set; }

        [Column("METALNAME")]
        [MaxLength(50)]
        public string? MetalName { get; set; }

        [Column("METALVAL")]
        public double? MetalVal { get; set; }
    }
}

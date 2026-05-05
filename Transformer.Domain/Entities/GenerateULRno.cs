using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("GenerateULRno")]
    public class GenerateULRno
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [StringLength(50)]
        public string? ULRno { get; set; }

        [Required]
        public int Mainid { get; set; }

        [StringLength(50)]
        public string? Srno { get; set; }

        [StringLength(50)]
        public string? Lot { get; set; }

        [Column(TypeName = "date")]
        public DateOnly? Testdate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("GenerateULRnoAuto")]
    public class GenerateULRnoAuto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int Id { get; set; }

        [Column("StartULRNo")]
        [MaxLength(50)]
        public string? StartULRNo { get; set; }

        [Column("CurrentULRNo")]
        public int CurrentULRNo { get; set; }

        [Column("Year")]
        public int Year { get; set; }
    }
}

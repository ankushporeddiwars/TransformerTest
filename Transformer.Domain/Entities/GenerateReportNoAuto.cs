using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("GenerateReportNoAuto")]
    public class GenerateReportNoAuto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int Id { get; set; }

        [Column("StartReportNo")]
        [MaxLength(50)]
        public string? StartReportNo { get; set; }

        [Column("CurrentReportNo")]
        public int CurrentReportNo { get; set; }

        [Column("Year")]
        public int Year { get; set; }
    }
}

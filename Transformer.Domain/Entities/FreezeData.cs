using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("FreezeData")]
    public class FreezeData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("autoreportno")]
        public int AutoReportNo { get; set; }

        [Column("reportno")]
        [MaxLength(50)]
        public string? ReportNo { get; set; }

        [Column("mainid")]
        public int MainId { get; set; }

        [Column("srno")]
        [MaxLength(50)]
        public string? SrNo { get; set; }

        [Column("lot")]
        [MaxLength(50)]
        public string? Lot { get; set; }

        [Column("testdate", TypeName = "date")]
        public DateTime? TestDate { get; set; }
    }
}

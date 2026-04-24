using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("FaultData")]
    public class FaultData
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("faulttime")]
        public DateTime? FaultTime { get; set; }

        [Column("rating")]
        [MaxLength(50)]
        public string? Rating { get; set; }

        [Column("designvalue")]
        [MaxLength(50)]
        public string? DesignValue { get; set; }

        [Column("overvalue")]
        [MaxLength(50)]
        public string? OverValue { get; set; }

        [Column("faultdesc")]
        [MaxLength(500)]
        public string? FaultDesc { get; set; }

        [Column("faulttype")]
        [MaxLength(20)]
        public string? FaultType { get; set; }

        [Column("srno")]
        [MaxLength(100)]
        public string? Srno { get; set; }

        [Column("per_error")]
        public double? PerError { get; set; }

        [Column("testname")]
        [MaxLength(250)]
        public string? TestName { get; set; }
    }
}

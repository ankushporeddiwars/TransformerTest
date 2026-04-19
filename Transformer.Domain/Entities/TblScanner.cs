using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("scanner")]
    public class TblScanner
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int? InstrumentID { get; set; }

        public DateTime? TimeStamp { get; set; }

        public double? Ch1 { get; set; }
        public double? Ch2 { get; set; }
        public double? Ch3 { get; set; }
        public double? Ch4 { get; set; }
        public double? Ch5 { get; set; }
        public double? Ch6 { get; set; }
        public double? Ch7 { get; set; }
        public double? Ch8 { get; set; }
        public double? Ch9 { get; set; }
        public double? Ch10 { get; set; }
        public double? Ch11 { get; set; }
        public double? Ch12 { get; set; }
        public double? Ch13 { get; set; }
        public double? Ch14 { get; set; }
        public double? Ch15 { get; set; }
        public double? Ch16 { get; set; }

        [MaxLength(2)]
        public string? Flag { get; set; }

        public DateTime? TestDate { get; set; }

        [MaxLength(50)]
        public string? PcName { get; set; }

        // FK navigation to InstrumentSettings
        [ForeignKey(nameof(InstrumentID))]
        public InstrumentSettings Instrument { get; set; }
    }
}

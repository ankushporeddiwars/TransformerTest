using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("Tblscanner")]
    public class TblScanner
    {
        [Key]
        public int InstrumentID { get; set; }
        public DateTime? TimeStamp { get; set; }
        public decimal? Ch1 { get; set; }
        public decimal? Ch2 { get; set; }
        public decimal? Ch3 { get; set; }
        public decimal? Ch4 { get; set; }
        public decimal? Ch5 { get; set; }
        public decimal? Ch6 { get; set; }
        public decimal? Ch7 { get; set; }
        public decimal? Ch8 { get; set; }
        public decimal? Ch9 { get; set; }
        public decimal? Ch10 { get; set; }
        public decimal? Ch11 { get; set; }
        public decimal? Ch12 { get; set; }
        public decimal? Ch13 { get; set; }
        public decimal? Ch14 { get; set; }
        public decimal? Ch15 { get; set; }
        public decimal? Ch16 { get; set; }
        public string? Flag { get; set; }
        public DateTime? TestDate { get; set; }
        public string? PcName { get; set; }
    }
}

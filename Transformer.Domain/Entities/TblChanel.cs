using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    [Table("chanel")]
    public class TblChanel
    {
        [Key]
        public int    Id   { get; set; }
        public string? Test { get; set; }   // 'NLL', 'LL', or null/empty for default
        public string? CH1  { get; set; }
        public string? CH2  { get; set; }
        public string? CH3  { get; set; }
        public string? CH4  { get; set; }
        public string? CH5  { get; set; }
        public string? CH6  { get; set; }
        public string? CH7  { get; set; }
        public string? CH8  { get; set; }
        public string? CH9  { get; set; }
        // CH10–CH15 exist in DB but are commented out per requirement (only up to CH9 used)
        public string? CH10 { get; set; }
        public string? CH11 { get; set; }
        public string? CH12 { get; set; }
        public string? CH13 { get; set; }
        public string? CH14 { get; set; }
        public string? CH15 { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Transformer.Domain.Entities
{
    public class MasterData
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string Value { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? Keyword { get; set; }
        
        public int SortOrder { get; set; } = 0;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
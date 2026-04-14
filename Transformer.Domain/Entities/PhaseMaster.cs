using System.ComponentModel.DataAnnotations;

namespace Transformer.Domain.Entities
{
    public class PhaseMaster
    {
        [Key]
        public int    PhaseID     { get; set; }
        public string PhaseName   { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}

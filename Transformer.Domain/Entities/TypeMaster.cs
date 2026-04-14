using System.ComponentModel.DataAnnotations;

namespace Transformer.Domain.Entities
{
    public class TypeMaster
    {
        [Key]
        public int    TypeID      { get; set; }
        public string TypeName    { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}

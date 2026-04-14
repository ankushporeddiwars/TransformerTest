using System.ComponentModel.DataAnnotations;

namespace Transformer.Domain.Entities
{
    public class ConnectionMaster
    {
        [Key]
        public int ConnectID { get; set; }
        public string ConnectName  { get; set; } = string.Empty;
        public string Description  { get; set; } = string.Empty;
    }
}

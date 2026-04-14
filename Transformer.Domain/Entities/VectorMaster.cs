using System.ComponentModel.DataAnnotations;

namespace Transformer.Domain.Entities
{
    public class VectorMaster
    {
        [Key]
        public int    VectorID        { get; set; }
        public string VectorName      { get; set; } = string.Empty;
        public string vectorGroup1    { get; set; } = string.Empty;
        public string vectorGroup2    { get; set; } = string.Empty;
        public int    PhaseID         { get; set; }
        public int    TypeID          { get; set; }
        public string Conn1           { get; set; } = string.Empty;
        public string Conn2           { get; set; } = string.Empty;
        public string Conn3           { get; set; } = string.Empty;
        public string Conn4           { get; set; } = string.Empty;
        public string TransformerType { get; set; } = string.Empty;
    }
}

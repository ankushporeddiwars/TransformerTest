using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    public class LotTransformer
    {
        public int Id { get; set; }
        public int LotId { get; set; }
        public string SerialNumber { get; set; }
        public string LotNumber { get; set; }
        public int? TransformerTestId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }

        [ForeignKey("LotId")]
        public virtual Lot Lot { get; set; }

        [ForeignKey("TransformerTestId")]
        public virtual TransformerTest TransformerTest { get; set; }

        public LotTransformer()
        {
            CreatedDate = DateTime.Now;
        }
    }
}

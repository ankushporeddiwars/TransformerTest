using System;
using System.Collections.Generic;

namespace Transformer.Domain.Entities
{
    public class Lot
    {
        public int Id { get; set; }
        public int MainID { get; set; }
        public string LotName { get; set; }
        public int TotalTransformers { get; set; }
        public int CompletedTransformers { get; set; }
        public int UnderTestTransformers { get; set; }
        public DateOnly TestDate { get; set; }
        public bool AutoGenerateSerial { get; set; }
        public string? SerialPrefix { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual ICollection<LotTransformer> LotTransformers { get; set; } = new List<LotTransformer>();

        public Lot()
        {
            CreatedDate = DateTime.Now;
            TestDate = DateOnly.FromDateTime(DateTime.Now);
        }
    }
}

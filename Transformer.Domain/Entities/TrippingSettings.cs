using System;

namespace Transformer.Domain.Entities
{
    public class TrippingSettings
    {
        public int Id { get; set; }
        public string TestType { get; set; }
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
        public string Unit { get; set; }
        public bool IsEnabled { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TrippingSettings()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
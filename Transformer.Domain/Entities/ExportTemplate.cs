using System;

namespace Transformer.Domain.Entities
{
    public class ExportTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SelectionJson { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ExportTemplate()
        {
            CreatedDate = DateTime.Now;
        }
    }
}

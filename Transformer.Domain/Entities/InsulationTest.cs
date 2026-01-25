using System;

namespace Transformer.Domain.Entities
{
    public class InsulationTest
    {
        public int Id { get; set; }
        public int TransformerTestId { get; set; }
        public int? InsulationTime { get; set; }
        public string? HV_AcceptanceLimit { get; set; }
        public string? AcceptanceTolerance { get; set; }
        public decimal? ResistanceValue { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }

        public InsulationTest()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
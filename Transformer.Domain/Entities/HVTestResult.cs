using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transformer.Domain.Entities
{
    public class HVTestResult
    {
        [Key]
        public int ID { get; set; }

        public int TransformerTestID { get; set; }
        public string Srno { get; set; }
        public string Lot { get; set; }
        public string TestType { get; set; }
        public string TapNo { get; set; }
        public string Result { get; set; }
        public string Remark { get; set; }
        public string Conclusion { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public TransformerTest TransformerTest { get; set; }
        public HVTestResult()
        {
            CreatedDate = DateTime.Now;
        }
    }
}

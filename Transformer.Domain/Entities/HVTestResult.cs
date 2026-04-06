using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transformer.Domain.Entities
{
    public class HVTestResult
    {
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transformer.Applications.DTOs
{
    public class VoltageVariationResult
    {
        public int     TapNo        { get; set; }
        public double? VolVariation { get; set; }
    }
}

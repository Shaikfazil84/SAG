using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class BGGMInput
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? Depth { get; set; }
        public DateTime? Date { get; set; }
        public string CoefficientInput { get; set; }
    }
}

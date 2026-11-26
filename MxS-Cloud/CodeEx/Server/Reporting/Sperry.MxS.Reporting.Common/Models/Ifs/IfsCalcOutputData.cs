using System.Collections.Generic;

namespace Sperry.MxS.Reporting.Common.Models
{
    public class IfsCalcOutputData
    {
        public List<IfsCalcFilteredCi> FilteredCi { get; set; } = new List<IfsCalcFilteredCi>();
        public List<IfsCalcSmoothedCi> SmoothedCi { get; set; } = new List<IfsCalcSmoothedCi>();
        public List<IfsCalcInterpolatedMwd> InterpolatedMwd { get; set; } = new List<IfsCalcInterpolatedMwd>();
        public List<IfsCalcTiedInc> TiedInc { get; set; } = new List<IfsCalcTiedInc>();
    }
}

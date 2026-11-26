using System.Collections.Generic;

namespace Sperry.MxS.Reporting.Common.Models
{
    public class IfsResultsResponse
    {
        public List<IfsInput> Inputs { get; set; } = new List<IfsInput>();
        public IfsResultsData Results { get; set; }
        public IfsCalcOutputData CalcOutput { get; set; }
        public IfsSession Configuration { get; set; }
        public List<IfsMwdStation> MwdData { get; set; } = new List<IfsMwdStation>();
    }
}

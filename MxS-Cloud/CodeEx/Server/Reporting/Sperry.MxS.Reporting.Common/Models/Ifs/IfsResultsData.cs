using System.Collections.Generic;

namespace Sperry.MxS.Reporting.Common.Models
{
    public class IfsResultsData
    {
        public List<IfsFinalSurvey> FinalSurvey { get; set; } = new List<IfsFinalSurvey>();
        public List<IfsMwdSurvey> MwdSurvey { get; set; } = new List<IfsMwdSurvey>();
    }
}

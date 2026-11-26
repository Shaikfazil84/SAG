using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench
{
    public class WorkBenchCalculationPayload
    {
        public CorrectedSurvey CalculationSurvey { get; set; }

        public PlanSurvey PlanSurvey { get; set; }

        public List<CorrectedSurvey> ReferenceSurveys { get; set; }

        public IList<CorrectedSurvey> OriginalReferenceSurveys { get; set; }

        public Well Well { get; set; }

        public Solution Solution { get; set; }

        public string ServiceTitle { get; set; }

        public WorkBenchSettingsBase WorkBenchSettingsBase { get; set; }

        public WorkBenchCalculationResult Result { get; set; }

        public List<object> InputSurveys { get; set; }  
    }
}

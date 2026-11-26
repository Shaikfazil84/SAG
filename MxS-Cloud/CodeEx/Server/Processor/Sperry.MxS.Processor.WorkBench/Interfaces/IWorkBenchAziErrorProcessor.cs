using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Workbench.Settings;

namespace Sperry.MxS.Processor.WorkBench.Interfaces
{
    public interface IWorkBenchAziErrorProcessor
    {
        ResultObject<WorkBenchResult> Initialize(IList<CorrectedSurvey> referenceSurveys, WorkBenchPayload workBenchPayload, CorrectedSurvey correctedSurvey, bool isUpdatedSolution,Well well);
        
        ResultObject<WorkBenchResult> InitializeForPlanSurvey(IList<CorrectedSurvey> ReferenceSurveys, IList<PlanSurvey> referenceSurveys,Well well, PlanSurvey planSurvey, string serviceTitle, string service,Solution InputSolution, bool isUpdatedSolution = true, WorkBenchSettingsBase workBenchSettingsBase = null);

        void WorkBenchResultChanged(WorkBenchCalculationPayload payload);

        ResultObject<WorkBenchResult> AutoComputeForPlanSurvey(WorkBenchCalculationPayload calculationPayload);
        
        ResultObject<WorkBenchResult> AutoComputeForCorrectedSurvey(WorkBenchCalculationPayload calculationPayload);

    }
}

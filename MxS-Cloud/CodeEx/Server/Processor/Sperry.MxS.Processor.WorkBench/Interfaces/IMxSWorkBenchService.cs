using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Interfaces
{
    public interface IMxSWorkBenchService
    {
        public ResultObject<WorkBenchResult> ProcessWorkBenchView(WorkBenchPayload workBenchPayload);

        public ResultObject<WorkBenchResult> OpenWorkBenchViewForPlanSurvey(WorkBenchPayload workBenchPayload);

        public ResultObject<WorkBenchResult> ProcessSurveysFromWorkBench(WorkBenchPayload workBenchPayload);
    }
}

using Sperry.MxS.Core.Common.Enums;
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

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSWorkBenchService
    {
        ResultObject<WorkBenchResult> ProcessWorkBenchView(string accessToken, WorkBenchPayload workBenchPayload);

        ResultObject<WorkBenchResult> OpenWorkBenchViewForPlanSurvey(string accessToken, WorkBenchPayload workBenchPayload);

        ResultObject<WorkBenchResult> ProcessSurveysFromWorkBench(string accessToken, WorkBenchPayload workBenchPayload);
    }
}

using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSWorkBenchService : IMxSWorkBenchService
    {
        private IMxSProcessorCommunicator _mxSProcessorCommunicator;
        private IMxSWellService _mxSWellService;
        public MxSWorkBenchService(IMxSProcessorCommunicator mxSProcessorCommunicator, IMxSWellService mxSWellService)
        {
            _mxSProcessorCommunicator = mxSProcessorCommunicator;
            _mxSWellService = mxSWellService;
        }


        public ResultObject<WorkBenchResult> ProcessWorkBenchView(string accessToken, WorkBenchPayload workBenchPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<WorkBenchResult>($"{MxSProcessorEndPointConstants.ProcessWorkBenchView}", workBenchPayload);
        }

        public ResultObject<WorkBenchResult> OpenWorkBenchViewForPlanSurvey(string accessToken, WorkBenchPayload workBenchPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<WorkBenchResult>($"{MxSProcessorEndPointConstants.OpenWorkBenchViewForPlanSurvey}", workBenchPayload);
        }

        public ResultObject<WorkBenchResult> ProcessSurveysFromWorkBench(string accessToken, WorkBenchPayload workBenchPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<WorkBenchResult>($"{MxSProcessorEndPointConstants.ProcessSurveysFromWorkBench}", workBenchPayload);
        }

    }
}

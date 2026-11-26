using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class ProcessSurveyRouteConstant
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;

        public const string ProcessRawSurveys = "ProcessSurveys/ProcessRawSurveys";

        public const string ProcessCorrectedSurveys = "ProcessSurveys/ProcessCorrectedSurveys";

        public const string ImportAndProcessRawSurveys = "ProcessSurveys/ImportAndProcessRawSurveys";

        public const string ImportRawSurveysSkipPreview = "ProcessSurveys/ImportRawSurveysSkipPreview";

        public const string ProcessSurveyTypeChange = "ProcessSurveys/ProcessSurveyTypeChange";

        public const string RestoreCorrectedSurveys = "ProcessSurveys/RestoreCorrectedSurveys";

        public const string ImportSurveysFromGrid = "ProcessSurveys/ImportSurveysFromGrid";

        public const string EnableOrDisableRawSurvey = "ProcessSurveys/EnableOrDisableRawSurvey";
    }
}

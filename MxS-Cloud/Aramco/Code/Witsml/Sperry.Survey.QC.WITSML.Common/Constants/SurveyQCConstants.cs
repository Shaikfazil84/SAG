using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Common.Constants
{
    public static class SurveyQCConstants
    {
        public static string CorsPolicyName = "CorsPolicy";

        public const string BaseRoute = "api/v1/";
        public const string VersionControllerRoute = BaseRoute + "version";

        public const string WellsControllerRoute = BaseRoute + "wells";
        public const string GetMonitoredWellboresRoute = "get-monitored-wellbores";
        public const string GetWellboreStateRoute = "get-wellbore-state";
        public const string GetWellboreSurveysRoute = "get-wellbore-surveys";
        public const string UpdateWellboreSurveyStatusRoute = "update-wellbore-survey-status";

        public const string ProcessManagerControllerRoute = BaseRoute + "process-manager";
        public const string ProcessRequestRoute = "process-request";
        public const string GetSurveyQueueCountRoute = "get-survey-queue";

        public const string WitsmlControllerRoute = BaseRoute + "witsml";
        public const string GetWitsmlConnectionRoute = "get-witsml-connection";
        public const string UpdateWitsmlConnectionRoute = "update-witsml-connection";
        public const string TestWitsmlConnectionRoute = "test-witsml-connection";
        public const string IsActiveWitsmlConnectionValidRoute = "active-witsml-connection-valid";

        public const string JobManagerControllerRoute = BaseRoute + "job-manager";
        public const string StartProcessingRoute = "start-processing";
        public const string StopProcessingRoute = "stop-processing";
    }
}

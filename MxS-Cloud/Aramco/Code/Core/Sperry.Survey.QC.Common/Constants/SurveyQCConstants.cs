using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Constants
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
        public const string GetSystemSummaryInformationRoute = "get-system-summary-information";

        public const string ProcessManagerControllerRoute = BaseRoute + "process-manager";
        public const string ProcessRequestRoute = "process-request";
        public const string GetSurveyQueueCountRoute = "get-survey-queue";
        public const string GetErrorSummaryRoute = "get-error-summary";

        public const string ConfigurationManagerControllerRoute = BaseRoute + "configuration-manager";
        public const string GetFACLimitsRoute = "get-fac-limits";
        public const string UpdateFACLimitsRoute = "update-fac-limits";
        public const string GetProcessConfigurationRoute = "get-process-configuration";
        public const string UpdateProcessConfigurationRoute = "update-process-configuration";
        public const string GetEmailConfigurationRoute = "get-email-configuration";
        public const string UpdateEmailConfigurationRoute = "update-email-configuration";

        public const string WitsmlControllerRoute = BaseRoute + "witsml";
        public const string GetWitsmlConnectionRoute = "get-witsml-connection";
        public const string UpdateWitsmlConnectionRoute = "update-witsml-connection";
        public const string TestWitsmlConnectionRoute = "test-witsml-connection";
        public const string IsActiveWitsmlConnectionValidRoute = "active-witsml-connection-valid";

        public const string GetWitsmlConfiguration = "get-witsml-configuration";
        public const string UpdateWitsmlConfiguration = "update-witsml-configuration";

        public const string JobManagerControllerRoute = BaseRoute + "job-manager";
        public const string StartProcessingRoute = "start-processing";
        public const string StopProcessingRoute = "stop-processing";
        public const string IsSimulationModeRoute = "is-simulation-mode";

        public const string HealthControllerRoute = BaseRoute + "health";
        public const string GetHealthRoute = "GetHealth";

        public const string MxSBaseRoute = "api/v3";
        public const string MSAProcessingControllerRoute = BaseRoute + "MSAProcessor";
        public const string ProcessWellboreForMSARoute = "Process-Wellbore-MSA";
    }
}

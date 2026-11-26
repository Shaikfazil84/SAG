using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Helper
{
    public static class PropertyNameHelper
    {
        public static Dictionary<string, Type> NameToTypeDict = new Dictionary<string, Type>()
        {
            {"AdminUsers", typeof(AdminUser)},
            {"AppUsers", typeof(AppUser)},
            {"AsaGlobalPreConditionRules", typeof(ASAGlobalPreConditionRule)},
            {"AsaGlobalRules", typeof(ASAGlobalRule)},
            {"AuditLogs", typeof(AuditLog)},
            {"BackupServerSettings", typeof(ApiServerSettings)},
            {"BgsDataPoints", typeof(BGSDataPoint)},
            {"BgsWebsiteInfos", typeof(BGSWebsiteInfo)},
            {"Bgswaypoints", typeof(BGSWaypoint)},
            {"BgswaypointsSummaries", typeof(BGSWaypointsSummary)},
            {"CorrectedSurvey", typeof(CorrectedSurvey)},
            {"Values", typeof(CorrectedSurveyValues)},
            {"CustomerImages", typeof(CustomerImages)},
            {"CustomerReports", typeof(CustomerReport)},
            {"CustomerReportData", typeof(CustomerReportData)},
            {"CustomerReportTemplates", typeof(CustomerReportTemplate)},
            {"CustomerReportTemplateData", typeof(CustomerReportTemplateData)},
            {"ExportImportTemplateInformations", typeof(ExportImportTemplateInformation)},
            {"HypercubeWebsiteInfos", typeof(HypercubeWebsiteInfo)},
            {"ActionResults", typeof(MaxSurveyActionResult)},
            {"ASAPreconditionRules", typeof(MaxSurveyPreConditionRule)},
            {"ASARules", typeof(MaxSurveyRule)},
            {"RulesResponse", typeof(MaxSurveyRuleResponse)},
            {"MaxSurveyRuleSetResponse", typeof(MaxSurveyRuleSetResponse)},
            {"RuleSetResponse", typeof(MaxSurveyRuleSetResponse)},
            {"ObservatoryReadings", typeof(ObservatoryReading)},
            {"ObservatoryStation", typeof(ObservatoryStation)},
            {"OdisseusToolCodes", typeof(OdisseusToolCode)},
            {"OdisseusToolCodeData", typeof(OdisseusToolCodeData)},
            {"OdisseusToolCodeParams", typeof(OdisseusToolCodeParams)},
            {"OdisseusToolCodeSections", typeof(OdisseusToolCodeSection)},
            {"PlanSurveys", typeof(PlanSurvey)},
            {"RawSurveys", typeof(RawSurvey)},
            {"ResourceGroups", typeof(ResourceGroup)},
            {"Runs", typeof(Run)},
            {"ShortSurveys", typeof(ShortSurvey)},
            {"Solutions", typeof(Solution)},
            {"Templates", typeof(TemplateInfo)},
            {"TraceLogs", typeof(TraceLog)},
            {"UncertaintyValues", typeof(Uncertainty)},
            {"WaitObservatoryCorrectedSurveys", typeof(WaitObservatoryCorrectedSurvey)},
            {"Waypoints", typeof(Waypoint)},
            {"Well", typeof(Well)}
        };

        public static Dictionary<string, string> PropertyToTableName = new Dictionary<string, string>
        {
            {"Well","Well"},
            {"Runs","Run"},
            {"Waypoints","Waypoint"},
            {"Solutions","Solution"},
            {"ShortSurveys","ShortSurvey"},
            {"RawSurveys","RawSurvey"},
            {"ASARules","MaxSurveyRule"},
            {"ASAPreconditionRules","MaxSurveyPreConditionRule"},
            {"PlanSurveys","PlanSurvey"},
            {"CorrectedSurvey","CorrectedSurvey"},
            {"BgsDataPoints","BgsDataPoint"},
            {"Values","CorrectedSurveyValues"},
            {"RuleSetResponse","MaxSurveyRuleSetResponse"},
            {"MaxSurveyRuleSetResponse","MaxSurveyRuleSetResponse"},
            {"RulesResponse","MaxSurveyRuleResponse"},
            {"ActionResults","MaxSurveyActionResult"},
            {"UncertaintyValues","Uncertainty"},
            {"OdisseusToolCodeSections","OdisseusToolCodeSection"},
            {"OdisseusToolCodeParams","OdisseusToolCodeParams"},
            {"OdisseusToolCode","OdisseusToolCode"},
            {"OdisseusToolCodeParameters","OdisseusToolCodeParams"},
        };
    }
}

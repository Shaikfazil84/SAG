using MaxSurvey.Agent.Common.Configuration;
using MaxSurvey.Agent.Common.Models.ASA;
using MaxSurvey.Agent.Common.Models.Odisseus;
using MaxSurvey.Agent.Common.Models.Surveys;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Helpers
{
    public static class PropertyNameHelper
    {
        public static Dictionary<string, Type> NameToTypeDict = new Dictionary<string, Type>()
        {
            {"AppUsers", typeof(AppUser)},
            {"AsaGlobalPreConditionRules", typeof(ASAGlobalPreConditionRule)},
            {"AsaGlobalRules", typeof(ASAGlobalRule)},
            {"BackupServerSettings", typeof(ApiServerSettings)},
            {"BgsDataPoints", typeof(BGSDataPoint)},
            {"BgsWebsiteInfos", typeof(BGSWebsiteInfo)},
            {"Bgswaypoints", typeof(BGSWaypoint)},
            {"BgswaypointsSummaries", typeof(BGSWaypointsSummary)},
            {"CorrectedSurvey", typeof(CorrectedSurvey)},
            {"Values", typeof(CorrectedSurveyValues)},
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
            {"Runs", typeof(Run)},
            {"ShortSurveys", typeof(ShortSurvey)},
            {"Solutions", typeof(Solution)},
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

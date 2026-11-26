using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class ASARouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string GetASAGlobalRules = "asa/globalrules";
        public const string GetASAGlobalMandatoryRules = "asa/globalmandatoryrules";
        public const string ResetASASession = "asa/resetasasession";
        public const string GetASAGlobalRulesWithId = "asa/globalrulesid";
        public const string GetSimulatedSurveys = "asa/GetSimulatedSurveys";
        public const string ConvertRulesForUnitSystem = "asa/ConvertRulesForUnitSystem";
    }
}

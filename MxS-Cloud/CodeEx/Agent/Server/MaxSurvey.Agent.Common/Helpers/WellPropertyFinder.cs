using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Surveys;
using System;
using System.Linq;

namespace MaxSurvey.Agent.Common.Helpers
{
    public class WellPropertyFinder
    {
        public static bool CheckFlag(MxSSolutionService service, int flag)
        {
            return (int)((uint)service & (uint)flag) > 0;
        }
    }

}

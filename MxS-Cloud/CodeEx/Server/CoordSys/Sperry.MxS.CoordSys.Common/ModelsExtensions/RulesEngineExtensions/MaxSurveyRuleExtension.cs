using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.ModelsExtensions.RulesEngineExtensions
{
    public static class MaxSurveyRuleExtension
    {
        public static void AddForeignKey(this MaxSurveyRule maxSurveyRule , Solution solution)
        {
            maxSurveyRule.SolutionId = solution.Id;
        }
    }
}

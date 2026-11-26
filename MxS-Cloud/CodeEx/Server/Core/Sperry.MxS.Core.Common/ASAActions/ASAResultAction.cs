using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.ASAActions
{
    public class ASAResultAction : IMxSEngineAction
    {
        public string Name
        {
            get { return "ASAResultAction"; }
        }

        public string Description
        {
            get { return "The Action sets the ASA result column in Corrected Survey."; }
        }

        public bool RunInSimulation
        {
            get { return true; }
        }

        public bool Execute(RuleSet ruleSet, RuleSetResponse ruleSetResponse, ref List<object> objects)
        {
            foreach (object obj in objects)
            {
                if (obj != null && obj is CorrectedSurvey)
                {
                    //TODO: Suhail - Removed TypeConverter
                    //var rulesetResponse = TypeConverter.DynamicMap<MaxSurveyRuleSetResponse>(ruleSetResponse);
                    var rulesetResponse = ruleSetResponse.MapRuleSetToMxSRuleSetResponse();
                    ((CorrectedSurvey)obj).ASAResult = ruleSetResponse.Result;
                    break;
                }
            }
            return true;
        }

    }
}

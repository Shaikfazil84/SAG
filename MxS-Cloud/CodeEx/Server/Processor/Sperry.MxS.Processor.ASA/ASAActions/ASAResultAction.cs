using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.RulesEngine.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.ASA.ASAActions
{
    [Serializable]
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
                    MaxSurveyRuleSetResponse rulesetResponse = ruleSetResponse.MapRuleSetToMxSRuleSetResponse();
                    ((CorrectedSurvey) obj).ASAResult = ruleSetResponse.Result;
                    ((CorrectedSurvey) obj).LastEditedTime = DateTime.UtcNow;
                    break;
                }
            }
            return true;
        }
    }
}

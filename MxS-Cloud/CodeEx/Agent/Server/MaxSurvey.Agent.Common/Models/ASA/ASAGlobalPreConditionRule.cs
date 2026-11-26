using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using MaxSurvey.Agent.Common.Models.ASA;

namespace MaxSurvey.Agent.Common.Models.ASA
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class ASAGlobalPreConditionRule : ASAGlobalRuleBase
    {
        public List<ASAGlobalRule> ASAGlobalRule { get; protected set; }
    }
}
 
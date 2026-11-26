using Newtonsoft.Json;
using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models.ASA
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class ASAReset
    {
        [JsonProperty] 
        public Well Well { get; set; }

        [JsonProperty]
        public int ASASessionCount { get; set; }

        [JsonProperty] 
        public MxSASAModeEnum ASAMode { get; set; }
    }
}

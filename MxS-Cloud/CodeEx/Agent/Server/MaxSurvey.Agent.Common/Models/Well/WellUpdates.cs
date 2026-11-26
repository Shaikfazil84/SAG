using MaxSurvey.Agent.Common.Models.JsonDiff;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    public class WellUpdates
    {
        [JsonProperty]
        public List<ChangeInfo> EntitiesToAdd { get; set; }

        [JsonProperty]
        public List<ChangeInfo> EntitiesToDelete { get; set; }

        [JsonProperty]
        public List<string> UpdateQuerys { get; set; }
    }
}

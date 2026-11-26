using Newtonsoft.Json;
using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class BroadcastWellPayload
    {
        public Guid WellId { get; set; }

        public MxSSaveCallerEnum SaveCallerEnum { get; set; }
    }
}

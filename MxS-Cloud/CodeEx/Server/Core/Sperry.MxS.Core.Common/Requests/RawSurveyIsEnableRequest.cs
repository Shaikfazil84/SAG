using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Common.Requests
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class RawSurveyIsEnableRequest
    {
        [JsonProperty]
        public byte[] CompressedWell { get; set; }

        [JsonProperty]
        public Guid RawSurveyId { get; set; }

        [JsonProperty]
        public List<Guid> RawSurveyIds { get; set; }
    }
}

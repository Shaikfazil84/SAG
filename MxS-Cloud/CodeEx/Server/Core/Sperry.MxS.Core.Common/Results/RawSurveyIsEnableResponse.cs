using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Results
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class RawSurveyIsEnableResponse
    {
        [JsonProperty]
        public byte[] Well { get; set; }
    }
}

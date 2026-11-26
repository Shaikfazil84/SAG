using Newtonsoft.Json;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Results
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class ProcessRawSurveyResponse
    {
        [JsonProperty]
        public byte[] Well{ get; set; }

        [JsonProperty]
        public string ImportLogs { get; set; } = string.Empty;

    }
}

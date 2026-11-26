using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Requests
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class ImportSurveysPayload
    {
        [JsonProperty]
        public byte[] CompressedWell { get; set; }

        [JsonProperty]
        public List<TempSurveys> SelectedRawSurveys { get; set; }

        [JsonProperty]
        public string SelectedRun { get; set; }

        [JsonProperty]
        public List<TempPlanSurveys> SelectedPlanSurveys { get; set; }

        [JsonProperty]
        public List<object> ImportGridData { get; set; }

        [JsonProperty]
        public bool IsAutoProcessed { get; set; }
    }
}

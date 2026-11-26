using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class SurveyQCAPIResult<T>
    {
        [JsonProperty]
        public bool State { get; set; } = true;

        [JsonProperty]
        public SurveyQCActionMessage Message { get; set; } = new SurveyQCActionMessage();

        [JsonProperty]
        public T Result { get; set; }
    }
}

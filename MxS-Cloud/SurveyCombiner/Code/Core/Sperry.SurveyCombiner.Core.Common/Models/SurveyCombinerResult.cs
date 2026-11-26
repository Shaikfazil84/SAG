using System;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class SurveyCombinerResult<T>
    {
        [JsonProperty]
        public bool State { get; set; } = true;

        [JsonProperty]
        public SurveyCombinerActionMessage Message { get; set; } = new SurveyCombinerActionMessage();

        [JsonProperty]
        public T Result { get; set; }
    }
}

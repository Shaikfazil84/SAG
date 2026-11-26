using System;
using Newtonsoft.Json;
using Sperry.SurveyCombiner.Core.Common.Enums;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class SurveyCombinerActionMessage
    {
        [JsonProperty]
        public DateTime DateTimeInUTC { get; set; } = DateTime.UtcNow;

        [JsonProperty]
        public MessageTypeEnum MessageType { get; set; } = MessageTypeEnum.Normal;

        [JsonProperty]
        public string Message { get; set; } = string.Empty;
    }
}

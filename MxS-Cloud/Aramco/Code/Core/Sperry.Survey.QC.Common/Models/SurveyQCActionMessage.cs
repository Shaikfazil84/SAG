using Newtonsoft.Json;
using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class SurveyQCActionMessage
    {
        [JsonProperty]
        public DateTime DateTimeInUTC { get; set; } = DateTime.UtcNow;

        [JsonProperty]
        public MessageTypeEnum MessageType { get; set; } = MessageTypeEnum.Normal;

        [JsonProperty]
        public string Message { get; set; } = string.Empty;
    }
}

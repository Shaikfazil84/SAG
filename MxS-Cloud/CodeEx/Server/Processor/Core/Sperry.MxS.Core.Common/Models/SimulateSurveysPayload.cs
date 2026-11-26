using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class SimulateSurveysPayload
    {
        [JsonProperty]
        public byte[] CompressedWell { get; set; }

        [JsonProperty]
        public Guid SelectedSolutionId { get; set; }

        [JsonProperty]
        public List<Guid>? CorrectedSurveyIds { get; set; }

        [JsonProperty]
        public bool SimulateFromSurvey { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Common.Requests
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class ProcessSurveyTypeChangeRequest
    {
        [JsonProperty]
        public byte[] CompressedWell { get; set; }

        [JsonProperty]
        public List<CorrectedSurvey> CorrectedSurveys { get; set; }

        [JsonProperty]
        public bool DefinitivePositionWarning { get; set; }

        [JsonProperty]
        public MxSProcessingOptions ProcessCorrectedSurveyForPosition { get; set; }

        [JsonProperty]
        public MxSProcessingOptions ProcessCorrectedSurveyForUncertainity { get; set; }

    }
}

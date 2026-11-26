using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Requests
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class ProcessingPayload
    {
        [JsonProperty]
        public MxSProcessingOptions ProcessingOptions { get; set; }
        
        [JsonProperty]
        public IList<RawSurvey> RawSurveys { get; set; }

        [JsonProperty]
        public Guid WellId { get; set; }

        [JsonProperty]
        public byte[] Compressedwell { get; set; }

        [JsonProperty]
        public IList<CorrectedSurvey> CorrectedSurveys { get; set; }
        
        [JsonProperty]
        public bool IsAutoProcessEnabled { get; set; }

        [JsonProperty]
        public IList<PlanSurvey> PlanSurveys { get; set; }
    }
}

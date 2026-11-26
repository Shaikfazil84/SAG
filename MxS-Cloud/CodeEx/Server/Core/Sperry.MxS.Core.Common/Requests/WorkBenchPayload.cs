using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench.Settings;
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
    public class WorkBenchPayload
    {
        [JsonProperty]
        public string ServiceTitle { get; set; }

        [JsonProperty]
        public string Service { get; set; }

        [JsonProperty]
        public byte[] CompressedWell { get; set; }

        [JsonProperty]
        public IList<CorrectedSurvey> CorrectedSurveys { get; set; }

        [JsonProperty]
        public List<Guid> CorrectedSurveyIds { get; set; }

        [JsonProperty]
        public MxSAziErrorSurveySource AziErrorSurveySource { get;set; }

        [JsonProperty]
        public IList<PlanSurvey> PlanSurveys { get; set; }

        [JsonProperty]
        public AziErrorSettings AziErrorSettings { get; set; }

        [JsonProperty]
        public IcarusSettings IcarusSettings { get; set; }

        [JsonProperty]
        public CazandraSettings CazandraSettings { get; set; }

        [JsonProperty]
        public Solution InputSolution { get; set; }

        [JsonProperty]
        public Guid InputSolutionId { get; set; }

        [JsonProperty]
        public bool IsInitialProcess { get; set; } = true;
    }
}

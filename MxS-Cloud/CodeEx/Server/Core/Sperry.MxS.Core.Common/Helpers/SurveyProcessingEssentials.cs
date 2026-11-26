using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Helpers
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class SurveyProcessingEssentials
    {
        public SurveyProcessingEssentials()
        {

        }
        [JsonProperty]
        public Well AssociatedWell { get; set; }
        [JsonProperty]
        public Run AssociatedRun { get; set; }
        [JsonProperty]
        public Solution AssociatedSolution { get; set; }
        [JsonProperty]
        public IList<CorrectedSurvey> ReferenceSurveys { get; set; }
        [JsonProperty]
        public IList<PlanSurvey> ReferencePlanSurveys { get; set; }
        [JsonProperty]
        public IList<CorrectedSurvey> SelectedSurveys { get; set; }
        [JsonProperty]
        public IList<PlanSurvey> SelectedPlanSurveys { get; set; }
        [JsonProperty]
        public IMxSProcessingOptions ProcessingOptions { get; set; }
    }
}

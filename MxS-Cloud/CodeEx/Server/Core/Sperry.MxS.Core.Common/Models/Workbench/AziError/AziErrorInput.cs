using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.AziError
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class AziErrorInput
    {
        public AziErrorInput()
        { }

        public AziErrorInput(CorrectedSurvey correctedSurvey)
        {
            DateTime = correctedSurvey.DateTime;
            Depth = correctedSurvey.Depth;
            AziErrorAzimuth = correctedSurvey.AziErrorAzimuth;
            AziErrorInclination = correctedSurvey.AziErrorInclination;
            AziErrorDipe = correctedSurvey.AziErrorDipe;
            AziErrorBe = correctedSurvey.AziErrorBe;
            AziErrorAzimuthMagnetic = correctedSurvey.AziErrorAzimuthMagnetic;
            AziErrordDecle = correctedSurvey.AziErrordDecle;
        }
        [JsonProperty]
        public DateTime DateTime { get; set; }
        [JsonProperty]
        public double? Depth { get; set; }
        [JsonProperty]
        public double? AziErrorAzimuth { get; set; }
        [JsonProperty]
        public double? AziErrorInclination { get; set; }
        [JsonProperty]
        public double AziErrorDipe { get; set; }
        [JsonProperty]
        public double AziErrorBe { get; set; }
        [JsonProperty]
        public double AziErrorAzimuthMagnetic { get; set; }
        [JsonProperty]
        public double AziErrordDecle { get; set; }
    }
}

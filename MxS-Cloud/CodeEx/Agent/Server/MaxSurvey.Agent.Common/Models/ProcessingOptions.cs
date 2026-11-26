using Newtonsoft.Json;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class MxSProcessingOptions : IMxSProcessingOptions
    {
        public MxSProcessingOptions()
        { }

        public MxSProcessingOptions(IMxSProcessingOptions processingOptions)
        {
            IsProcessMSA = processingOptions.IsProcessMSA;
            IsProcessPositionOnly = processingOptions.IsProcessPositionOnly;
            IsProcessUncertainityOnly = processingOptions.IsProcessUncertainityOnly;
            RunASA = processingOptions.RunASA;
            UseTieIn = processingOptions.UseTieIn;
            ProcessingCaller = processingOptions.ProcessingCaller;
        }

        [JsonProperty]
        public bool IsProcessMSA { get; set; }

        [JsonProperty]
        public bool IsProcessPositionOnly { get; set; } = false;

        [JsonProperty]
        public bool IsProcessUncertainityOnly { get; set; } = false;

        [JsonProperty]
        public bool RunASA { get; set; } = true;

        [JsonProperty]
        public bool UseTieIn { get; set; } = false;

        [JsonProperty]
        public MxSSurveyProcessCaller ProcessingCaller { get; set; }
    }
}

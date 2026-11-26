using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces
{
    public interface IMxSProcessingOptions
    {
        [JsonProperty]
        bool IsProcessMSA { get; set; }
        [JsonProperty]
        bool IsProcessPositionOnly { get; set; }
        [JsonProperty]
        bool IsProcessUncertainityOnly { get; set; }
        [JsonProperty]
        bool RunASA { get; set; }
        [JsonProperty]
        bool UseTieIn { get; set; }
        [JsonProperty]
        MxSSurveyProcessCaller ProcessingCaller { get; set; }
    }
}

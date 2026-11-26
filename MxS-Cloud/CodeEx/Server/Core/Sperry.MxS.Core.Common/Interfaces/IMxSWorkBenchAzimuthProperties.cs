using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces
{
    public interface IMxSWorkBenchAzimuthProperties
    {
        [JsonProperty]
        double? AzSc { get; set; }
        [JsonProperty]
        double? AzLc { get; set; }
        [JsonProperty]
        double? AzLcMAv { get; set; }
        [JsonProperty]
        double? AzScTrue { get; set; }
        [JsonProperty]
        double? AzLcTrue { get; set; }
        [JsonProperty]
        double? AzLcMavTrue { get; set; }
    }
}

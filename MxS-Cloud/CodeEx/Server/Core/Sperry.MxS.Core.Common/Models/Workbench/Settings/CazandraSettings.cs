using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Settings
{
    [Serializable]
    public class CazandraSettings : WorkBenchSettingsBase
    {
        [JsonProperty]
        public double DeltaBe { get; set; } 

        [JsonProperty]
        public double DeltaDip { get; set; } 
    }
}

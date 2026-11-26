using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models.Surveys;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraUpdateDataStatusParameter
    {
        [JsonProperty]
        public WorkBenchCalculationResult result { get; set; }
        [JsonProperty]
        public List<object> input { get; set; }
        [JsonProperty]
        public Well well { get; set; }
        [JsonProperty]
        public double? TheoreticGravity { get; set; }
    }
}

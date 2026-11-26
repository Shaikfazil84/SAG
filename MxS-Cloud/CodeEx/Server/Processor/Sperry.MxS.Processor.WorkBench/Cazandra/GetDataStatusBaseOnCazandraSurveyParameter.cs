using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class GetDataStatusBaseOnCazandraSurveyParameter
    {
        [JsonProperty]
        public List<object> InputSurveys { get; set; }
        public Func<CazandraSurvey, double?> Selector { get; set; }
        [JsonProperty]
        public double? ValueToCheck { get; set; }
        [JsonProperty]
        public double Range { get; set; }
        [JsonProperty]
        public double? Depth { get; set; }
        [JsonProperty]
        public DateTime DateTime { get; set; }
    }
}

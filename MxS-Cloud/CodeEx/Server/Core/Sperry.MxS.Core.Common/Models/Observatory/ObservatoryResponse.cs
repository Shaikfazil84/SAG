using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Observatory
{
    [Serializable]
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    public class ObservatoryResponse
    {
        [JsonProperty]
        public DateTime StartTime { get; set; } = DateTime.MinValue;

        [JsonProperty]
        public DateTime EndTime { get; set; } = DateTime.MinValue;
    }
}

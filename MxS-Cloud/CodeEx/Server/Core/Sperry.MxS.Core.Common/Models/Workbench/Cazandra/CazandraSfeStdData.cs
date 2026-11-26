using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraSfeStdData : CazandraStdBase
    {
        [JsonProperty]
        public double dBxStd { get; set; }
        [JsonProperty]
        public double dByStd { get; set; }
        [JsonProperty]
        public double dBzStd { get; set; }
        [JsonProperty]
        public double SxStd { get; set; }
        [JsonProperty]
        public double SyStd { get; set; }
    }
}

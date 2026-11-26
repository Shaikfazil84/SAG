using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public abstract class CazandraAvexBase
    {
        [JsonProperty]
        public double dBxAvex { get; set; }
        [JsonProperty]
        public double dByAvex { get; set; }
    }
}

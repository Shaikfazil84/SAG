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
    public abstract class CazandraStdxBase
    {
        [JsonProperty]
        public double dBxStdx { get; set; }
        [JsonProperty]
        public double dByStdx { get; set; }
    }
}

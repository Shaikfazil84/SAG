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
    public class CazandraSfeAvexData : CazandraAvexBase
    {
        [JsonProperty]
        public double SxAvex { get; set; }
        [JsonProperty]
        public double SyAvex { get; set; }
    }
}

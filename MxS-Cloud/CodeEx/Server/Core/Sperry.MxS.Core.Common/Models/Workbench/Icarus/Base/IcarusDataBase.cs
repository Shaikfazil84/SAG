using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Icarus.Base
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public  class IcarusDataBase : WorkBenchDataModel
    {
        [JsonProperty]
        public double? Gx { get; set; }
        [JsonProperty]
        public double? Gy { get; set; }
        [JsonProperty]
        public double? Gz { get; set; }
    }
}

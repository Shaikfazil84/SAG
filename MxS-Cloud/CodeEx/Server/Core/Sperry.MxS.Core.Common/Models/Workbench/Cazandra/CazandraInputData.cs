using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraInputData
    {
        [JsonProperty]
        public DateTime Time { get; set; }
        [JsonProperty]
        public double Depth { get; set; }
        [JsonProperty]
        public double Bx { get; set; }
        [JsonProperty]
        public double By { get; set; }
        [JsonProperty]
        public double Bz { get; set; }
        [JsonProperty]
        public double Gx { get; set; }
        [JsonProperty]
        public double Gy { get; set; }
        [JsonProperty]
        public double Gz { get; set; }
        [JsonProperty]
        public double Dipe { get; set; }
        [JsonProperty]
        public double Be { get; set; }
        [JsonProperty]
        public double Decle { get; set; }
        [JsonProperty]
        public double IcaGx { get; set; }
        [JsonProperty]
        public double IcaGy { get; set; }
        [JsonProperty]
        public double IcaGz { get; set; }
        [JsonProperty]
        public int Flag { get; set; }
    }

}

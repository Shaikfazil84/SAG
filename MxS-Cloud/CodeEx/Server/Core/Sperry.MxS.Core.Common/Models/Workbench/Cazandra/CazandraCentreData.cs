using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Workbench;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraCentreData : WorkBenchDataModel
    {
        [JsonProperty]
        public double Bx { get; set; }
        [JsonProperty]
        public double By { get; set; }
        [JsonProperty]
        public double Bz { get; set; }
        [JsonProperty]
        public double Tfc { get; set; }
        [JsonProperty]
        public double Inc { get; set; }
        [JsonProperty]
        public double Fld { get; set; }
        [JsonProperty]
        public double dX { get; set; }
        [JsonProperty]
        public double dY { get; set; }
        [JsonProperty]
        public double MisAng { get; set; }
        [JsonProperty]
        public double MisDir { get; set; }
        [JsonProperty]
        public double BxCor { get; set; }
        [JsonProperty]
        public double ByCor { get; set; }
        [JsonProperty]
        public double BzCor { get; set; }
        [JsonProperty]
        public double TfcCor { get; set; }
        [JsonProperty]
        public double IncCor { get; set; }
        [JsonProperty]
        public double FldCor { get; set; }
    }

}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Icarus
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class IcarusCentreData : WorkBenchDataModel
    {
        [JsonProperty]
        public double dX { get; set; }
        [JsonProperty]
        public double dY { get; set; }
        [JsonProperty]
        public double Fld { get; set; }
        [JsonProperty]
        public double Fld2 { get; set; }
        [JsonProperty]
        public double FldCor { get; set; }
        [JsonProperty]
        public double Gx { get; set; }
        [JsonProperty]
        public double GxCor { get; set; }
        [JsonProperty]
        public double Gy { get; set; }
        [JsonProperty]
        public double GyCor { get; set; }
        [JsonProperty]
        public double Gz { get; set; }
        [JsonProperty]
        public double GzCor { get; set; }
        [JsonProperty]
        public double Inc { get; set; }
        [JsonProperty]
        public double IncCor { get; set; }
        [JsonProperty]
        public double MisAng { get; set; }
        [JsonProperty]
        public double MisDir { get; set; }
        [JsonProperty]
        public double Tfc { get; set; }
        [JsonProperty]
        public double TfcCor { get; set; }
    }
}

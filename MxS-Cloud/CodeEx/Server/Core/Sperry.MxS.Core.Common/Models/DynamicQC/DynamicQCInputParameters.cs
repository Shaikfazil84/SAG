using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Common.Models.DynamicQC
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class DynamicQCInputParameters
    {
        public DynamicQCInputParameters()
        {
            NorthReference = MxSNorthReference.True; // InSite assumes True north
        }
        [JsonProperty]
        public double Sigma { get; set; }
        [JsonProperty]
        public MxSAzimuthTypeEnum AziType { get; set; }
        [JsonProperty]
        public MxSMSA MSA { get; set; }
        [JsonProperty]
        public double DBxyz { get; set; }
        [JsonProperty]
        public double DGxyz { get; set; }
        [JsonProperty]
        public double DBzMod { get; set; }
        [JsonProperty]
        public double DDipe { get; set; }
        [JsonProperty]
        public double DBe { get; set; }
        [JsonProperty]
        public double DEC { get; set; }
        [JsonProperty]
        public double DBH { get; set; }
        [JsonProperty]
        public double DBNoise { get; set; }
        [JsonProperty]
        public double DDipNoise { get; set; }
        [JsonProperty]
        public double Sxy { get; set; }
        [JsonProperty]
        public double? BGm { get; set; }
        [JsonProperty]
        public MxSMagneticModelType MagneticReference { get; set; }
        [JsonProperty]
        public string IPMToolCode { get; set; }
        [JsonProperty]
        public MxSNorthReference NorthReference { get; set; }
    }
}

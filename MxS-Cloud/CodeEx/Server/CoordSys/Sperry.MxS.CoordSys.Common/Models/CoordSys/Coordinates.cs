using Newtonsoft.Json;
using Sperry.MxS.CoordSys.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.CoordSys
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class Coordinates
    {
        [JsonProperty]
        public MxSCoordinateType CoordinateType { get; set; }

        [JsonProperty]
        public string ProjectionGridSystem { get; set; } = string.Empty;

        [JsonProperty]
        public double Northing { get; set; } = 0.0;

        [JsonProperty]
        public double Easting { get; set; } = 0.0;

        [JsonProperty]
        public double Latitude { get; set; } = 0.0;

        [JsonProperty]
        public double Longitude { get; set; } = 0.0;

        [JsonProperty]
        public double? WgsLongitude { get; set; }

        [JsonProperty]
        public double? WgsLatitude { get; set; }
    }
}

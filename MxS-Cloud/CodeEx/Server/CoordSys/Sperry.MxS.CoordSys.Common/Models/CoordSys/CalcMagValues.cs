using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.CoordSys
{
    [Serializable]
    public class CalcMagValues
    {
        [JsonProperty]
        public string ProjectionGridSystem { get; set; }

        [JsonProperty]
        public string MagneticModel { get; set; }

        [JsonProperty]
        public DateTime MagneticCalcDate { get; set; }

        [JsonProperty]
        public double Elevation { get; set; }

        [JsonProperty]
        public double Latitude { get; set; }

        [JsonProperty]
        public double Longitude { get; set; }

        [JsonProperty]
        public double Northing { get; set; }

        [JsonProperty]
        public double Easting { get; set; }

        // Result Properties
        [JsonProperty]
        public double MagneticFieldStrength { get; set; }

        [JsonProperty]
        public double MagneticDipAngle { get; set; }

        [JsonProperty]
        public double MagneticDeclination { get; set; }

        [JsonProperty]
        public bool MagneticValuesNeedsUpdating { get; set; }
    }
}

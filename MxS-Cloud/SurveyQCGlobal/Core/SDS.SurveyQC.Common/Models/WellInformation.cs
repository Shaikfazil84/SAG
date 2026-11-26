using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Models
{
    /// <summary>
    /// Contains detailed information about a well
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class WellInformation
    {
        /// <summary>
        /// Gets or sets the well identifier
        /// </summary>
        [JsonProperty]
        public string WellID { get; set; } = "";

        /// <summary>
        /// Gets or sets the job number
        /// </summary>
        [JsonProperty]
        public string JobNumber { get; set; } = "";

        /// <summary>
        /// Gets or sets the customer name
        /// </summary>
        [JsonProperty]
        public string CustomerName { get; set; } = "";

        /// <summary>
        /// Gets or sets the rig name
        /// </summary>
        [JsonProperty]
        public string RigName { get; set; } = "";

        /// <summary>
        /// Gets or sets the field name
        /// </summary>
        [JsonProperty]
        public string FieldName { get; set; } = "";

        /// <summary>
        /// Gets or sets the country name
        /// </summary>
        [JsonProperty]
        public string CountryName { get; set; } = "";

        /// <summary>
        /// Gets or sets the latitude in decimal degrees
        /// </summary>
        [JsonProperty]
        public double Latitude { get; set; }

        /// <summary>
        /// Gets or sets the longitude in decimal degrees
        /// </summary>
        [JsonProperty]
        public double Longitude { get; set; }

        /// <summary>
        /// Gets or sets the latitude as a string representation
        /// </summary>
        [JsonProperty]
        public string LatitudeStr { get; set; } = "";

        /// <summary>
        /// Gets or sets the longitude as a string representation
        /// </summary>
        [JsonProperty]
        public string LongitudeStr { get; set; } = "";

        /// <summary>
        /// Gets or sets the north reference (e.g., True North, Grid North)
        /// </summary>
        [JsonProperty]
        public string NorthReference { get; set; } = "";

        /// <summary>
        /// Gets or sets the unit system (e.g., Metric, Imperial)
        /// </summary>
        [JsonProperty]
        public string UnitSystem { get; set; } = "";

        /// <summary>
        /// Gets or sets the time zone label
        /// </summary>
        [JsonProperty]
        public string TimeZoneLabel { get; set; } = "";

        /// <summary>
        /// Gets or sets the grid convergence angle in degrees
        /// </summary>
        [JsonProperty]
        public float GridConvergence { get; set; }

        /// <summary>
        /// Gets or sets the northing coordinate
        /// </summary>
        [JsonProperty]
        public double Northing { get; set; }

        /// <summary>
        /// Gets or sets the easting coordinate
        /// </summary>
        [JsonProperty]
        public double Easting { get; set; }
    }
}

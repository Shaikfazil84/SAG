using System.Collections.Generic;
using System.Xml.Serialization;


namespace Sperry.Witsml.Service.CustomDataModels
{
    public class TrajectoryData
    {
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("nameWellbore")]
        public string NameWellbore { get; set; }

        [XmlElement("nameWell")]
        public string NameWell { get; set; }

        [XmlAttribute("uidWell")]
        public string UidWell { get; set; }

        [XmlAttribute("uidWellbore")]
        public string UidWellbore { get; set; }

        [XmlAttribute("uid")]
        public string Uid { get; set; }

        [XmlElement("mdMx")]
        public MeasuredDepthCoord MDMax { get; set; }

        [XmlElement("mdMn")]
        public MeasuredDepthCoord MDMin { get; set; }

        [XmlElement("trajectoryStation")]
        public List<TrajectoryStationData> TrajectoryStation { get; set; }
    }
}

using System;
using System.Xml.Serialization;

namespace Sperry.Witsml.Service.CustomDataModels
{
    public class TrajectoryStationData
    {
        [XmlAttribute("uid")] 
        public string Uid { get; set; }

        [XmlElement("md")] 
        public MeasuredDepthCoord MD { get; set; }

        [XmlElement("typeTrajStation")] 
        public string TrajectoryStationType { get; set; }

        [XmlElement("dTimStn")] 
        public DateTime? DateTimeStation { get; set; }

        [XmlElement("azi")]
        public PlaneAngleMeasure Azi { get; set; }

        [XmlElement("incl")]
        public PlaneAngleMeasure Incl { get; set; }
    }
}

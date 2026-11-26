using System.Collections.Generic;
using System.Xml.Serialization;

namespace Sperry.Witsml.Service.CustomDataModels
{
    [XmlRoot("trajectorys")]
    public class TrajectoryListData
    {
        public TrajectoryListData()
        {
            Trajectory = new List<TrajectoryData>();
        }
        
        [XmlElement("trajectory")]
        public List<TrajectoryData> Trajectory { get; set; }

        [XmlAttribute("version")]
        public string Version { get; set; }

        [XmlIgnore]
        public double QueryTimeInMilliSecs { get; set; }
    }
}

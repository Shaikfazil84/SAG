using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.WitsmlDataProvider.Models
{
    [XmlRoot(ElementName = "trajectory", Namespace = "http://www.witsml.org/schemas/1series")]
    public class Trajectory
    {
        [XmlElement(ElementName = "nameWell", Namespace = "http://www.witsml.org/schemas/1series")]
        public string NameWell { get; set; }
        
        [XmlElement(ElementName = "nameWellbore", Namespace = "http://www.witsml.org/schemas/1series")]
        public string NameWellbore { get; set; }
        
        [XmlElement(ElementName = "name", Namespace = "http://www.witsml.org/schemas/1series")]
        public string Name { get; set; }
        
        [XmlElement(ElementName = "objectGrowing", Namespace = "http://www.witsml.org/schemas/1series")]
        public string ObjectGrowing { get; set; }
        
        [XmlElement(ElementName = "mdMn", Namespace = "http://www.witsml.org/schemas/1series")]
        public MeasuredDepthMin MdMn { get; set; }
        
        [XmlElement(ElementName = "mdMx", Namespace = "http://www.witsml.org/schemas/1series")]
        public MeasuredDepthMax MdMx { get; set; }
        
        [XmlElement(ElementName = "serviceCompany", Namespace = "http://www.witsml.org/schemas/1series")]
        public string ServiceCompany { get; set; }
        
        [XmlElement(ElementName = "magDeclUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public MagDeclUsed MagDeclUsed { get; set; }
        
        [XmlElement(ElementName = "gridConUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public GridConUsed GridConUsed { get; set; }
        
        [XmlElement(ElementName = "aziVertSect", Namespace = "http://www.witsml.org/schemas/1series")]
        public AziVertSect AziVertSect { get; set; }
        
        [XmlElement(ElementName = "aziRef", Namespace = "http://www.witsml.org/schemas/1series")]
        public string AziRef { get; set; }
        
        [XmlElement(ElementName = "trajectoryStation", Namespace = "http://www.witsml.org/schemas/1series")]
        public List<TrajectoryStation> TrajectoryStation { get; set; }
        
        [XmlElement(ElementName = "commonData", Namespace = "http://www.witsml.org/schemas/1series")]
        public CommonData CommonData { get; set; }
        
        [XmlAttribute(AttributeName = "uidWell")]
        public string UidWell { get; set; }
        
        [XmlAttribute(AttributeName = "uidWellbore")]
        public string UidWellbore { get; set; }
        
        [XmlAttribute(AttributeName = "uid")]
        public string Uid { get; set; }
    }
}

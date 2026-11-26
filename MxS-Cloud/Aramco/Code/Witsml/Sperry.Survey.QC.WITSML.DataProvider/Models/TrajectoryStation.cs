using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.WitsmlDataProvider.Models
{
    [XmlRoot(ElementName = "trajectoryStation", Namespace = "http://www.witsml.org/schemas/1series")]
    public class TrajectoryStation
    {
        [XmlElement(ElementName = "typeTrajStation", Namespace = "http://www.witsml.org/schemas/1series")]
        public string TypeTrajStation { get; set; }
        
        [XmlElement(ElementName = "md", Namespace = "http://www.witsml.org/schemas/1series")]
        public MeasuredDepth Md { get; set; }
        
        [XmlElement(ElementName = "tvd", Namespace = "http://www.witsml.org/schemas/1series")]
        public TVD Tvd { get; set; }
        
        [XmlElement(ElementName = "incl", Namespace = "http://www.witsml.org/schemas/1series")]
        public Inclination Incl { get; set; }
        
        [XmlElement(ElementName = "azi", Namespace = "http://www.witsml.org/schemas/1series")]
        public Azimuth Azi { get; set; }
        
        [XmlElement(ElementName = "dispNs", Namespace = "http://www.witsml.org/schemas/1series")]
        public DispNS DispNs { get; set; }
        
        [XmlElement(ElementName = "dispEw", Namespace = "http://www.witsml.org/schemas/1series")]
        public DispEW DispEw { get; set; }
        
        [XmlElement(ElementName = "vertSect", Namespace = "http://www.witsml.org/schemas/1series")]
        public VerticalSection VertSect { get; set; }
        
        [XmlElement(ElementName = "dls", Namespace = "http://www.witsml.org/schemas/1series")]
        public DogLegSeverity Dls { get; set; }
        
        [XmlElement(ElementName = "rateTurn", Namespace = "http://www.witsml.org/schemas/1series")]
        public RateTurn RateTurn { get; set; }
        
        [XmlElement(ElementName = "rateBuild", Namespace = "http://www.witsml.org/schemas/1series")]
        public RateBuild RateBuild { get; set; }
        
        [XmlElement(ElementName = "gravAccelCorUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public string GravAccelCorUsed { get; set; }
        
        [XmlElement(ElementName = "magXAxialCorUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public string MagXAxialCorUsed { get; set; }
        
        [XmlElement(ElementName = "sagCorUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public string SagCorUsed { get; set; }
        
        [XmlElement(ElementName = "gravTotalFieldReference", Namespace = "http://www.witsml.org/schemas/1series")]
        public GravTotalFieldReference GravTotalFieldReference { get; set; }
        
        [XmlElement(ElementName = "magTotalFieldReference", Namespace = "http://www.witsml.org/schemas/1series")]
        public MagTotalFieldReference MagTotalFieldReference { get; set; }
        
        [XmlElement(ElementName = "magDipAngleReference", Namespace = "http://www.witsml.org/schemas/1series")]
        public MagDipAngleReference MagDipAngleReference { get; set; }
        
        [XmlElement(ElementName = "corUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public CorrectionUsed CorUsed { get; set; }
        
        [XmlElement(ElementName = "location", Namespace = "http://www.witsml.org/schemas/1series")]
        public List<Location> Location { get; set; }
        
        [XmlElement(ElementName = "commonData", Namespace = "http://www.witsml.org/schemas/1series")]
        public CommonData CommonData { get; set; }
        
        [XmlAttribute(AttributeName = "uid")]
        public string Uid { get; set; }
        
        [XmlElement(ElementName = "dTimStn", Namespace = "http://www.witsml.org/schemas/1series")]
        public string DTimStn { get; set; }
        
        [XmlElement(ElementName = "mtf", Namespace = "http://www.witsml.org/schemas/1series")]
        public MagneticToolface Mtf { get; set; }
        
        [XmlElement(ElementName = "gtf", Namespace = "http://www.witsml.org/schemas/1series")]
        public GravityToolface Gtf { get; set; }
        
        [XmlElement(ElementName = "magDrlstrCorUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public string MagDrlstrCorUsed { get; set; }
        
        [XmlElement(ElementName = "statusTrajStation", Namespace = "http://www.witsml.org/schemas/1series")]
        public string StatusTrajStation { get; set; }
        
        [XmlElement(ElementName = "rawData", Namespace = "http://www.witsml.org/schemas/1series")]
        public RawData RawData { get; set; }
        
        [XmlElement(ElementName = "valid", Namespace = "http://www.witsml.org/schemas/1series")]
        public Valid Valid { get; set; }
    }
}

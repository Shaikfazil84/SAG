using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.WitsmlDataProvider.Models
{
    [XmlRoot(ElementName = "location", Namespace = "http://www.witsml.org/schemas/1series")]
    public class Location
    {
        [XmlElement(ElementName = "latitude", Namespace = "http://www.witsml.org/schemas/1series")]
        public Latitude Latitude { get; set; }

        [XmlElement(ElementName = "longitude", Namespace = "http://www.witsml.org/schemas/1series")]
        public Longitude Longitude { get; set; }

        [XmlAttribute(AttributeName = "uid")]
        public string Uid { get; set; }

        [XmlElement(ElementName = "easting", Namespace = "http://www.witsml.org/schemas/1series")]
        public Easting Easting { get; set; }

        [XmlElement(ElementName = "northing", Namespace = "http://www.witsml.org/schemas/1series")]
        public Northing Northing { get; set; }

        [XmlElement(ElementName = "localX", Namespace = "http://www.witsml.org/schemas/1series")]
        public LocalX LocalX { get; set; }

        [XmlElement(ElementName = "localY", Namespace = "http://www.witsml.org/schemas/1series")]
        public LocalY LocalY { get; set; }
    }
}

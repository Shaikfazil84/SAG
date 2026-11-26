using System.Xml.Serialization;

namespace Sperry.Witsml.Service.CustomDataModels
{
    public class PlaneAngleMeasure
    {
        [XmlAttribute("uom")]
        public string Uom { get; set; }

        [XmlText]
        public double Value { get; set; }
    }
}

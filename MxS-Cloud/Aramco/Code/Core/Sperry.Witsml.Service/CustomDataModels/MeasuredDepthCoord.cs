using System.Xml.Serialization;

namespace Sperry.Witsml.Service.CustomDataModels
{
    public class MeasuredDepthCoord
    {
        [XmlAttribute("uom")]
        public string Uom { get; set; }

        [XmlAttribute("datum")]
        public string Datum { get; set; }

        [XmlText]
        public double Value { get; set; }
    }
}

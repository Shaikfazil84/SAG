using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.WitsmlDataProvider.Models
{
    [XmlRoot(ElementName = "commonData", Namespace = "http://www.witsml.org/schemas/1series")]
    public class CommonData
    {
        [XmlElement(ElementName = "dTimCreation", Namespace = "http://www.witsml.org/schemas/1series")]
        public string DTimCreation { get; set; }

        [XmlElement(ElementName = "dTimLastChange", Namespace = "http://www.witsml.org/schemas/1series")]
        public string DTimLastChange { get; set; }

        [XmlElement(ElementName = "itemState", Namespace = "http://www.witsml.org/schemas/1series")]
        public string ItemState { get; set; }

        [XmlElement(ElementName = "defaultDatum", Namespace = "http://www.witsml.org/schemas/1series")]
        public DefaultDatum DefaultDatum { get; set; }
    }
}

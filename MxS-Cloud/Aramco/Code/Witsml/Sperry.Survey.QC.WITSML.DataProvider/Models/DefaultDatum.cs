using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.WitsmlDataProvider.Models
{
    [XmlRoot(ElementName = "defaultDatum", Namespace = "http://www.witsml.org/schemas/1series")]
    public class DefaultDatum
    {
        [XmlAttribute(AttributeName = "uidRef")]
        public string UidRef { get; set; }

        [XmlText]
        public string Text
        {
            get => Value;
            set => Value = value;
        }

        public string Value { get; set; }
    }
}

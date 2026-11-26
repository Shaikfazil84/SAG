using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.WitsmlDataProvider.Models
{
    [XmlRoot(ElementName = "gravTotalFieldReference", Namespace = "http://www.witsml.org/schemas/1series")]
    public class GravTotalFieldReference
    {
        [XmlAttribute(AttributeName = "uom")]
        public string Uom { get; set; }

        [XmlText]
        public string Text
        {
            get => Value.ToString();
            set => Value = float.TryParse(value, out var result) ? (float?)result : null;
        }

        public float? Value { get; set; }
    }
}

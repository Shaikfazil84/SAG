using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.WitsmlDataProvider.Models
{
    [XmlRoot(ElementName = "corUsed", Namespace = "http://www.witsml.org/schemas/1series")]
    public class CorrectionUsed
    {
        [XmlElement(ElementName = "stnMagDeclUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public StnMagDeclUsed StnMagDeclUsed { get; set; }
        
        [XmlElement(ElementName = "stnGridConUsed", Namespace = "http://www.witsml.org/schemas/1series")]
        public StnGridConUsed StnGridConUsed { get; set; }
    }
}

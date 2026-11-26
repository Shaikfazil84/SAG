using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MaxSurvey.Agent.Common.Utilities
{
    [XmlRoot("FormatType"), Serializable]
    public class FormatTypeProperties
    {
        [XmlIgnore()]
        public MxSFormatType Type { get; set; }

        [XmlElement("Format")]
        public List<Format> Formats { get; set; }
    }
}

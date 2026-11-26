using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Sperry.MxS.CoordSys.Common.Extensions
{
    public static class XmlDocumentExtensions
    {
        public static void LoadXmlString(this XmlDocument xml, string xmlString)
        {
            // Load the XML into the XmlDocument
            xml.LoadXml(xmlString);
        }
    }
}

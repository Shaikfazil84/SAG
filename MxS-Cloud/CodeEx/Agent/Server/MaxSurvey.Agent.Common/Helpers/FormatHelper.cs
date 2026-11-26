using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using MaxSurvey.Agent.Common.Extensions;
using MaxSurvey.Agent.Common.Utilities;
using Newtonsoft.Json;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Models;
using System.IO;

namespace MaxSurvey.Agent.Common.Helpers
{
    public static class FormatHelper
    {
        private static readonly XmlDocument UnitSetsXml;

        private static readonly List<FormatTypeProperties> Formats;

        public static Format GetPrecision(MxSFormatType formatType, MxSUnitSystemEnum unitSystem)
        {
            Format result = new Format();
            string unitName = GetUnitName(formatType, unitSystem);
            if (string.IsNullOrEmpty(unitName))
            {
                return result;
            }

            FormatTypeProperties formatType2 = GetFormatType(formatType);
            if (formatType2 == null)
            {
                return result;
            }

            foreach (Format format in formatType2.Formats)
            {
                if (string.Equals(format.UnitName, unitName))
                {
                    return format;
                }
            }

            return result;
        }

        public static FormatTypeProperties GetFormatType(MxSFormatType formatType)
        {
            return Formats.FirstOrDefault((FormatTypeProperties format) => format.Type == formatType);
        }

        public static string GetUnitName(MxSFormatType formatType, MxSUnitSystemEnum unitSystem)
        {
            XmlDocument unitSetsXml = UnitSetsXml;
            int num = (int)formatType;
            XmlNode xmlNode = unitSetsXml.SelectSingleNode("/UnitSets/UnitSet[@type='" + num + "']");
            if (xmlNode == null)
            {
                return unitSystem.GetDescription();
            }

            if (xmlNode.ChildNodes.Count > 1)
            {
                XmlNode xmlNode2 = xmlNode.SelectSingleNode("Unit[@unitSystem='" + unitSystem.ToString() + "']");
                if (xmlNode2 == null)
                {
                    return unitSystem.GetDescription();
                }

                return xmlNode2.Attributes["name"].Value;
            }

            if (xmlNode.ChildNodes.Count == 1)
            {
                return xmlNode.ChildNodes[0].Attributes["name"].Value;
            }

            return unitSystem.GetDescription();
        }

        public static double GetRoundValueByPrecision(double value, int precision)
        {
            return Math.Round(value, precision, MidpointRounding.AwayFromZero);
        }
    }
}

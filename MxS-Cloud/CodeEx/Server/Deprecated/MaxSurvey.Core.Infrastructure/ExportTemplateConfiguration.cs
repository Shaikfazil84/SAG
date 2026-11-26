using MaxSurvey.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.Infrastructure.Models.Template
{
    [Serializable]
    public class ExportTemplateConfiguration : TemplateConfigurationBase
    {
        private string _outputFolder;

        public string OutputFolder
        {
            get { return _outputFolder; }
            set
            {
                if (_outputFolder != value)
                {
                    _outputFolder = value;
                }
            }
        }

        private TimeZoneTypes _timeZoneType;

        public TimeZoneTypes TimeZoneType
        {
            get { return _timeZoneType; }
            set
            {
                if (_timeZoneType != value)
                {
                    _timeZoneType = value;
                }
            }
        }

        private string _templateContent;

        public string TemplateContent
        {
            get { return _templateContent; }
            set
            {
                if (_templateContent != value)
                {
                    _templateContent = value;
                }
            }
        }
        private string _columnWidths;

        public string ColumnWidths
        {
            get { return _columnWidths; }
            set
            {
                if (_columnWidths != value)
                {
                    _columnWidths = value;
                }
            }
        }
        private bool _exportNonDefinitiveSurveys = false;

        public bool ExportNonDefinitiveSurveys
        {
            get { return _exportNonDefinitiveSurveys; }
            set
            {
                if (_exportNonDefinitiveSurveys != value)
                {
                    _exportNonDefinitiveSurveys = value;
                }
            }
        }
        public static ExportTemplateConfiguration Create()
        {
            return new ExportTemplateConfiguration { IsActive = true, TimeZoneType = TimeZoneTypes.RigTimeZone };
        }

        private const char Separator = 'á';

        public static string[] ConverToList(string variables)
        {
            if (string.IsNullOrEmpty(variables)) return new string[0];
            return variables.Split(Separator);
        }

        public static string ConverToString(string[] variables)
        {
            var result = string.Empty;
            if (variables != null && variables.Length > 0)
            {
                result = variables.Aggregate(result, (current, item) => current + (Separator + item));
                result = result.Substring(1);
            }
            return result;
        }
    }
}

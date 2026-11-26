using MaxSurvey.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MaxSurvey.Core.Infrastructure.Models.Template
{
    [Serializable]
    [XmlInclude(typeof(ExportTemplateConfiguration))]
    [XmlInclude(typeof(ImportTemplateConfiguration))]
    public class TemplateConfigurationBase
    {
        private string DefaultOption = System.Enum.GetName(typeof(ROCOptions), ROCOptions.Other);
        public virtual string UnitSystem { get; set; }

        private Guid _id;
        public Guid Id
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                }
            }
        }

        private Guid _wellId;

        public Guid WellId
        {
            get { return _wellId; }
            set
            {
                if (_wellId != value)
                {
                    _wellId = value;
                }
            }
        }


        private string _description;

        public string Description
        {
            get { return _description; }
            set
            {
                if (_description != value)
                {
                    _description = value;
                }
            }
        }

        private string _templateName;

        public string TemplateName
        {
            get { return _templateName; }
            set
            {
                if (_templateName != value)
                {
                    _templateName = value;
                }
            }
        }

        private string _importFileName;

        public string ImportFileName
        {
            get { return _importFileName; }
            set
            {
                if (_importFileName != value)
                {
                    _importFileName = value;
                }
            }
        }

        private bool _isActive;

        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                }
            }
        }

        private bool _isDefault = false;

        public bool IsDefault
        {
            get { return _isDefault; }
            set
            {
                if (_isDefault != value)
                {
                    _isDefault = value;
                }
            }
        }

        private string _changesMade = string.Empty;
        public string ChangesMade
        {
            get { return _changesMade; }
            set
            {
                if (_changesMade != value)
                {
                    _changesMade = value;
                }
            }
        }


        private ROCOptions? _roc = null;
        public string ROC
        {
            set
            {
                if (string.IsNullOrEmpty(value))
                    return;
                ROCOptions roc;
                if (!System.Enum.TryParse(value, out roc))
                {
                    _roc = null;
                    return;
                }
                _roc = roc;
            }
            get { return !_roc.HasValue ? DefaultOption : _roc.ToString(); }
        }

        public TemplateType TemplateType { get; set; }
    }
}

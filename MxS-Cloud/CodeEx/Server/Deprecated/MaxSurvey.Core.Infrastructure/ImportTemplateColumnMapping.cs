using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Model.Template;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Models.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MaxSurvey.Core.Infrastructure.Models.Template
{
    [Serializable]
    public class ImportTemplateColumnMapping
    {
        private Common.Model.Template.TemplateKeyValuePair<string, string> _variable = new Common.Model.Template.TemplateKeyValuePair<string, string>()
        {
            Key = string.Empty,
            Value = string.Empty
        };

        private string _unit = string.Empty;
        private string _conversion = string.Empty;
        private string _excelVariable = string.Empty;
        private bool _isUsableColumn = false;

        [NonSerialized]
        private UnitSystem _unitSystem;

        public ImportTemplateColumnMapping()
        {
            _unitSystem = new UnitSystem(new MxSMapInformation());
            _avaibleUnits = new List<string>();
        }

        [NonSerialized]
        private string _currentUnitSystem;

        public string CurrentUnitSystem
        {
            get { return _currentUnitSystem; }
            set { _currentUnitSystem = value; }
        }


        private List<string> _avaibleUnits;

        [XmlIgnore]
        public List<string> AvaibleUnits
        {
            get { return _avaibleUnits; }
            set
            {
                if (Equals(_avaibleUnits, value)) return;
                _avaibleUnits = value;
            }
        }

        public string Conversion
        {
            get { return _conversion; }
            set
            {
                if (_conversion != value)
                {
                    _conversion = value;
                }
            }
        }

        public Common.Model.Template.TemplateKeyValuePair<string, string> Variable
        {
            get { return _variable; }
            set
            {
                _variable = value;
                SyncRelatedUnits();

                //Ghanshyam:This is required as multidattrigger is not setting the value back to binding
                //Need to be fixed
                if (!string.IsNullOrEmpty(_variable.Key) && !string.IsNullOrEmpty(Unit))
                {
                    _isUsableColumn = true;
                }
            }
        }

        private void SyncRelatedUnits()
        {
            var original = Unit;
            if (!string.IsNullOrEmpty(_variable.Value))
            {
                AvaibleUnits = _unitSystem.GetUnitsByVariable(_variable.Value, true).Cast<string>().ToList();
                Unit = AvaibleUnits == null || AvaibleUnits.Contains(original)
                    ? original
                    : _unitSystem.GetDefaultUnitByVariable(_variable.Value, CurrentUnitSystem, true);
            }
        }

        public string ExcelVariable
        {
            get { return _excelVariable; }
            set
            {
                if (_excelVariable != value)
                {
                    _excelVariable = value;
                }
            }
        }

        public string Unit
        {
            get { return _unit; }
            set
            {
                if (_unit != value)
                {
                    _unit = value;
                    //Ghanshyam:This is required as multidattrigger is not setting the value back to binding
                    //Need to be fixed
                    if (!string.IsNullOrEmpty(_variable.Key) && !string.IsNullOrEmpty(Unit))
                    {
                        _isUsableColumn = true;
                    }
                }
            }
        }

        public bool IsUsableColumn
        {
            get { return _isUsableColumn; }
            set
            {
                if (_isUsableColumn != value)
                {
                    _isUsableColumn = value;
                }
            }
        }

        private bool _hyperLinkEnabled;

        public bool HyperLinkEnabled
        {
            get { return _hyperLinkEnabled; }
            set
            {
                if (_hyperLinkEnabled != value)
                {
                    _hyperLinkEnabled = value;
                }
            }
        }

        private string _columnName = string.Empty;
        public string ColumnName
        {
            get { return _columnName; }
            set
            {
                if (_columnName != value)
                {
                    _columnName = value;
                }
            }
        }

        private ScaleAndOffsetType _selectedScale;

        public ScaleAndOffsetType ScaleandOffsetType
        {
            get { return _selectedScale; }
            set
            {
                if (_selectedScale != value)
                {
                    _selectedScale = value;
                }
            }
        }

        private string _scale;

        public string Scale
        {
            get { return _scale; }
            set
            {
                if (_scale != value)
                {
                    _scale = value;
                }
            }
        }

        private string _offset;

        public string Offset
        {
            get { return _offset; }
            set
            {
                if (_offset != value)
                {
                    _offset = value;
                }
            }
        }
    }
}

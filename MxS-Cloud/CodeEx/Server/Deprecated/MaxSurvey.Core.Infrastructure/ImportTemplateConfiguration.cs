using MaxSurvey.Core.Common.Enums;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.Infrastructure.Models.Template
{
    [Serializable]
    public class ImportTemplateConfiguration : TemplateConfigurationBase
    {
        private const double DefaultTolerance = 0.01;

        public ImportTemplateConfiguration()
        { }

        private string _inputFolder;

        public string InputFolder
        {
            get { return _inputFolder; }
            set
            {
                if (_inputFolder != value)
                {
                    _inputFolder = value;
                }
            }
        }

        private string _selectedSheet = string.Empty;

        public string SelectedSheet
        {
            get { return _selectedSheet; }
            set
            {
                if (_selectedSheet != value)
                {
                    _selectedSheet = value;
                }
            }
        }

        private int _startRow = 0;

        public int StartRow
        {
            get { return _startRow; }
            set
            {
                if (_startRow != value)
                {
                    _startRow = value;
                }
            }
        }


        private string _excelFileNameSearchPattern = "";

        public string ExcelFileNameSearchPattern
        {
            get { return _excelFileNameSearchPattern; }
            set
            {
                if (_excelFileNameSearchPattern != value)
                {
                    _excelFileNameSearchPattern = value;
                }
            }
        }

        [NonSerialized] private double _totalCorrection;
        public double TotalCorrection
        {
            get { return _totalCorrection; }
            set { _totalCorrection = value; }
        }

        [NonSerialized] private bool _skipPreview = false;
        public bool SkipPreview
        {
            get { return _skipPreview; }
            set
            {
                if (_skipPreview != value)
                {
                    _skipPreview = value;
                }
            }
        }

        private string _runNumber;

        public string RunNumber
        {
            get { return _runNumber; }
            set
            {
                if (_runNumber != value)
                {
                    _runNumber = value;
                }
            }
        }

        private AzimuthTypeEnum _azimuthType = AzimuthTypeEnum.LongCollar;

        public AzimuthTypeEnum AzimuthType
        {
            get { return _azimuthType; }
            set
            {
                if (_azimuthType != value)
                {
                    _azimuthType = value;
                }
            }
        }

        private RunOption _runOption;

        public RunOption RunOption
        {
            get { return _runOption; }
            set
            {
                if (_runOption != value)
                {
                    _runOption = value;
                }
            }
        }

        private string _serialNumber;

        public string SerialNumber
        {
            get { return _serialNumber; }
            set
            {
                if (_serialNumber != value)
                {
                    _serialNumber = value;
                }
            }
        }


        private ObservableCollection<ImportTemplateColumnMapping> _mappingConfigurations = new ObservableCollection<ImportTemplateColumnMapping>();
        public ObservableCollection<ImportTemplateColumnMapping> MappingConfigurations
        {
            get { return _mappingConfigurations; }
            set
            {
                _mappingConfigurations = value;
                SyncConfigurationUnitSystem();
            }
        }

        private List<string> _allowedNullValues = new List<string>();
        public List<string> AllowedNullValues
        {
            get { return _allowedNullValues; }
            set
            {
                _allowedNullValues = value;
            }
        }

        public override string UnitSystem
        {
            get { return base.UnitSystem; }
            set
            {
                base.UnitSystem = value;
                SyncConfigurationUnitSystem();
            }
        }

        private void SyncConfigurationUnitSystem()
        {
            if (_mappingConfigurations != null)
                _mappingConfigurations.ToList().ForEach(item => item.CurrentUnitSystem = UnitSystem);
        }


        public static ImportTemplateConfiguration Create()
        {
            return new ImportTemplateConfiguration { IsActive = true };
        }
    }
}

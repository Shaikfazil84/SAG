using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.Windows.Input;
using Sperry.TempMgr.App.Views;
using MaxSurvey.Core.Common.Model.Template;
using Microsoft.Practices.Prism.ViewModel;
using MaxSurvey.Core.Common;
using MaxSurvey.Client.Common.Models;
using MaxSurvey.Client.Infrastructure.Command;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;

using AutoCommand = MaxSurvey.Core.Common.AutoCommand;

namespace Sperry.TempMgr.App.ViewModels
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]
    internal class ImportTemplateDetailsViewModel : NotificationObjectExtended
    {
        private readonly IImportTemplateDetailView _view;
        internal IImportTemplateDetailView View { get; private set; }

        [ImportingConstructor]
        public ImportTemplateDetailsViewModel(IImportTemplateDetailView view)
        {
            _view = view;
            _view.DataContext = this;
            View = _view;
            //Console.WriteLine($"[VIEWMODEL CREATED] Hash: {this.GetHashCode()} at {DateTime.Now:HH:mm:ss.fff}");
        }

        public ICommand OnlineHelpCommand { get; set; }

        public ICommand SaveTemplateConfigurationCommand { get; set; }
        public ICommand BrowseCommand { get; set; }
        public ICommand BrowseFileCommand { get; set; }
        public ICommand ClearMappingCommand { get; set; }
        public AutoCommand PopulateGrid { get; set; }
        public AutoCommand PopulatePreviewData { get; set; }
        public ICommand DefaultVariablesVisibilityCommand { get; set; }
        public ICommand PopulateScaleOffsetDialog { get; set; }
        public ICommand UsableColumnCommand { get; set; }
        public ICommand UsableColumnUnCheckCommand { get; set; }
        public ICommand SetStartRowDataFromGridCommand { get; set; }
        public ICommand SetStartRowCommand { get; set; }
        public ICommand SearchPatternChangedCommand { get; set; }
        public ICommand RefreshViewCommand { get; set; }

        public ICommand RunOptionSelected { get; set; }

        public ICommand IfsTemplateToggleCommand { get; set; }

        public void Show()
        {
            _view.ShowPopup();
        }

        public void Close()
        {
            _view.Close();
        }

        public string BrushColor { get; set; }

        private bool _isIfsTemplate;

        public bool IsIfsTemplate
        {
            get { return _isIfsTemplate; }
            set
            {
                if (_isIfsTemplate != value)
                {
                    _isIfsTemplate = value;
                    RaisePropertyChanged(() => this.IsIfsTemplate);
                }
            }
        }

        private bool _allowNull;

        public bool AllowNull
        {
            get { return _allowNull; }
            set
            {
                if (_allowNull != value)
                {
                    _allowNull = value;
                    RaisePropertyChanged(() => this.AllowNull);
                }
            }
        }
        private ImportTemplateConfiguration _item;

        public ImportTemplateConfiguration Item
        {
            get { return _item; }
            set
            {
                if (_item != value)
                {
                    _item = value;
                    RaisePropertyChanged(() => this.Item);
                }
            }
        }

        private bool _isIncludeExcelFileName = true;

        public bool IsIncludeExcelFileName
        {
            get { return _isIncludeExcelFileName; }
            set
            {
                if (_isIncludeExcelFileName != value)
                {
                    _isIncludeExcelFileName = value;
                    RaisePropertyChanged(() => this.IsIncludeExcelFileName);
                }
            }
        }

        private bool _isPreviewSelected = false;

        public bool IsPreviewSelected
        {
            get { return _isPreviewSelected; }
            set
            {
                if (_isPreviewSelected != value)
                {
                    _isPreviewSelected = value;
                    RaisePropertyChanged(() => this.IsPreviewSelected);
                    if (_isPreviewSelected)
                    {
                        PopulatePreviewData.Execute();
                    }
                }
            }
        }

        private bool _isSerialNumberVisible = true;

        public bool SerialNumberVisibility
        {
            get { return _isSerialNumberVisible; }
            set
            {
                if (_isSerialNumberVisible != value)
                {
                    _isSerialNumberVisible = value;
                    RaisePropertyChanged(() => this.SerialNumberVisibility);
                }
            }
        }

        private bool _isRunVisible = true;

        public bool RunVisibility
        {
            get { return _isRunVisible; }
            set
            {
                if (_isRunVisible != value)
                {
                    _isRunVisible = value;
                    RaisePropertyChanged(() => this.RunVisibility);
                }
            }
        }


        private bool _runOptionVisibility = true;
        public bool RunOptionVisibility
        {
            get { return _runOptionVisibility; }
            set
            {
                if (_runOptionVisibility != value)
                {
                    _runOptionVisibility = value;
                    RaisePropertyChanged(() => this.RunOptionVisibility);
                }
            }
        }

        private bool _isAzimuthTypeVisible = true;

        public bool AzimuthTypeVisibility
        {
            get { return _isAzimuthTypeVisible; }
            set
            {
                if (_isAzimuthTypeVisible != value)
                {
                    _isAzimuthTypeVisible = value;
                    RaisePropertyChanged(() => this.AzimuthTypeVisibility);
                }
            }
        }

        private List<TemplateKeyValuePair<string, string>> _mapVariable;

        public List<TemplateKeyValuePair<string, string>> MappingVariables
        {
            get { return _mapVariable; }
            set
            {
                if (_mapVariable != value)
                {
                    _mapVariable = value;
                    RaisePropertyChanged(() => this.MappingVariables);
                }
            }
        }

        private ObservableCollection<AutoCompleteEntry> _searchPatternRecommendations =
            new ObservableCollection<AutoCompleteEntry>();

        public ObservableCollection<AutoCompleteEntry> SearchPatternRecommendations
        {
            get { return _searchPatternRecommendations; }
            set
            {
                _searchPatternRecommendations = value;
                this.RaisePropertyChanged(() => this.SearchPatternRecommendations);
            }
        }


        public string WindowTitle { get; set; }
        public string Heading { get; set; }

        private ObservableCollection<string> _sheets;

        public ObservableCollection<string> Sheets
        {
            get { return _sheets; }
            set
            {
                if (_sheets != value)
                {
                    _sheets = value;
                    RaisePropertyChanged(() => this.Sheets);
                }
            }
        }

        public Well CurrentWell { get; set; }

        private DataTable _excelData = null;

        public DataTable ExcelData
        {
            get { return _excelData; }
            set
            {
                if (_excelData != value)
                {
                    _excelData = value;
                    RaisePropertyChanged(() => this.ExcelData);
                }
            }
        }

        private double _columnWidthForTemplate = 60.0;

        public double ColumnWidthForTemplate
        {
            get { return _columnWidthForTemplate; }
            set
            {
                if (_columnWidthForTemplate != value)
                {
                    _columnWidthForTemplate = value;
                    RaisePropertyChanged(() => this.ColumnWidthForTemplate);
                }
            }
        }

        private DataTable _previewdata = null;

        public DataTable PreviewData
        {
            get { return _previewdata; }
            set
            {
                if (_previewdata != value)
                {
                    _previewdata = value;
                    RaisePropertyChanged(() => this.PreviewData);
                }
            }
        }

        public Double _totalcorrection;

        public Double TotalCorrection
        {
            get { return _totalcorrection; }
            set
            {
                _totalcorrection = value;
                RaisePropertyChanged(() => this.TotalCorrection);
            }
        }

        public bool _moreOptionsExtendibility;

        public bool MoreOptionExtendibility
        {
            get { return _moreOptionsExtendibility; }
            set
            {
                _moreOptionsExtendibility = value;
                RaisePropertyChanged(() => this.MoreOptionExtendibility);
            }
        }

        public string _scaleandOffsetExpression;

        public string ScaleandOffsetExpression
        {
            get { return _scaleandOffsetExpression; }
            set
            {
                _scaleandOffsetExpression = value;
                RaisePropertyChanged(() => this.ScaleandOffsetExpression);
            }
        }

        private DataRowView _startRowData;

        public DataRowView StartRowData
        {
            get { return _startRowData; }
            set
            {
                _startRowData = value;
                RaisePropertyChanged(() => this.StartRowData);
            }
        }

        private bool _isClearEnabled = false;

        public bool IsClearEnabled
        {
            get { return _isClearEnabled; }
            set
            {
                _isClearEnabled = value;
                RaisePropertyChanged(() => this.IsClearEnabled);
            }
        }

        private bool _isSaveEnabled = false;

        public bool IsSaveEnabled
        {
            get { return _isSaveEnabled; }
            set
            {
                _isSaveEnabled = value;
                RaisePropertyChanged(() => this.IsSaveEnabled);
            }
        }

        private string _allowedNullValues = "";

        public string AllowedNullValues
        {
            get { return _allowedNullValues; }
            set
            {
                _allowedNullValues = value;
                RaisePropertyChanged(() => this.AllowedNullValues);
            }
        }
    }
}

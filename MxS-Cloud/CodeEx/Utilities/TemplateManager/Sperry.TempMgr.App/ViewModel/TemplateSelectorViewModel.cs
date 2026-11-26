using Sperry.TempMgr.App.Views;
using MaxSurvey.Core.Common.Enums;
using Microsoft.Practices.Prism.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Windows.Input;
using MaxSurvey.Client.Common.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;

namespace Sperry.TempMgr.App.ViewModels
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]

    internal class TemplateSelectorViewModel : NotificationObjectExtended
    {
        private const string DefaultOption = "All";
        private readonly ITemplateSelectorView _view;
        internal object View { get; private set; }

        public ICommand ApplyTemplateCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand SearchCommand { get; set; }
        public ICommand ServerSelectedItemChangedCommand { get; set; }

        [ImportingConstructor]
        public TemplateSelectorViewModel(ITemplateSelectorView view)
        {
            _view = view;
            _view.DataContext = this;
            View = _view;
        }
        public void Show()
        {
            if (_view != null)
                _view.ShowPopup();
        }

        public void Close()
        {
            if (_view != null)
                _view.Close();
        }


        private TemplateType _templateType;
        public TemplateType TemplateType
        {
            get { return _templateType; }
            set
            {
                if (_templateType != value)
                {
                    _templateType = value;
                    RaisePropertyChanged(() => TemplateType);
                }
            }
        }

        private ObservableCollection<TemplateDisplayInformation> _serverExportImportTemplateList = new ObservableCollection<TemplateDisplayInformation>();
        public ObservableCollection<TemplateDisplayInformation> ServerExportImportTemplateList
        {
            get { return _serverExportImportTemplateList; }
            set
            {
                if (_serverExportImportTemplateList != value)
                {
                    _serverExportImportTemplateList = value;
                    RaisePropertyChanged(() => this.ServerExportImportTemplateList);
                }
            }
        }

        public string TemplateHeading { get; set; }

        public string CurrentTemplateLabel { get; set; }

        public string NewTemplateLabel { get; set; }

        public string TemplateTitle { get; set; }

        private string _wellName;
        public string WellName
        {
            get { return _wellName; }
            set { _wellName = value; }
        }

        private string _currentTemplate = "None";
        public string CurrentTemplate
        {
            get { return _currentTemplate; }
            set
            {
                if (_currentTemplate != value)
                {
                    _currentTemplate = value;
                    RaisePropertyChanged(() => this.CurrentTemplate);
                }
            }
        }

        private string _newTemplate = "None";
        public string NewTemplate
        {
            get { return _newTemplate; }
            set
            {
                if (_newTemplate != value)
                {
                    _newTemplate = value;
                    RaisePropertyChanged(() => this.NewTemplate);
                }
            }
        }

        private TemplateDisplayInformation _serverExportImportSelectedTemplate;

        public TemplateDisplayInformation ServerExportImportSelectedTemplate
        {
            get { return _serverExportImportSelectedTemplate; }
            set
            {
                if (_serverExportImportSelectedTemplate != value)
                {
                    _serverExportImportSelectedTemplate = value;
                    if (_serverExportImportSelectedTemplate != null)
                    {
                        NewTemplate = _serverExportImportSelectedTemplate.Id.ToString();
                    }
                    RaisePropertyChanged(() => this.ServerExportImportSelectedTemplate);
                }
            }
        }

        private IEnumerable<string> _rocOptions;
        public IEnumerable<string> RocOptions
        {
            get { return _rocOptions; }
            set
            {
                if (_rocOptions != value)
                {
                    _rocOptions = value;
                    RaisePropertyChanged(() => this.RocOptions);
                }
            }
        }

        private IEnumerable<string> _displayOptions;
        public IEnumerable<string> DisplayOptions
        {
            get { return _displayOptions; }
            set
            {
                if (_displayOptions != value)
                {
                    _displayOptions = value;
                    RaisePropertyChanged(() => this.DisplayOptions);
                }
            }
        }

        private string _searchCriteria;
        public string SearchCriteria
        {
            get { return _searchCriteria; }
            set
            {
                if (_searchCriteria != value)
                {
                    _searchCriteria = value;
                    RaisePropertyChanged(() => this.SearchCriteria);
                }
            }
        }

        private ROCOptions? _selectedRoc = null;
        public string SelectedRoc
        {
            set
            {
                if (string.IsNullOrEmpty(value))
                    return;
                ROCOptions roc;
                if (value == DefaultOption || !Enum.TryParse(value, out roc))
                {
                    _selectedRoc = null;
                    return;
                }
                _selectedRoc = roc;
            }
            get { return !_selectedRoc.HasValue ? DefaultOption : _selectedRoc.ToString(); }
        }

        private string _selectedDisplayOption;
        public string SelectedDisplayOption
        {
            get { return _selectedDisplayOption; }
            set
            {
                if (_selectedDisplayOption != value)
                {
                    _selectedDisplayOption = value;
                    RaisePropertyChanged(() => this.SelectedDisplayOption);
                }
            }
        }

        private ObservableCollection<TemplateWellInformation> _templateWellInformationList = new ObservableCollection<TemplateWellInformation>();
        public ObservableCollection<TemplateWellInformation> TemplateWellInformationList
        {
            get { return _templateWellInformationList; }
            set
            {
                if (_templateWellInformationList != value)
                {
                    _templateWellInformationList = value;
                    RaisePropertyChanged(() => this.TemplateWellInformationList);
                }
            }
        }
    }
}

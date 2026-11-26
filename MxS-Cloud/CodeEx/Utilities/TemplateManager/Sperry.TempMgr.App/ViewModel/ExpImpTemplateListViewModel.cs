using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Windows.Input;
using Microsoft.Practices.Prism.ViewModel;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Common.Enums;
using System;
using MaxSurvey.Client.Common.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Client.Infrastructure.Constants;
using MaxSurvey.Client.Infrastructure;
using Sperry.TempMgr.App.Views;
using System.Diagnostics;

namespace Sperry.TempMgr.App.ViewModels
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]

    internal class ExpImpTemplateListViewModel : NotificationObjectExtended
    {
        private readonly ITemplateListView _view;

        private string _tempType = "Export";
        internal object View { get; private set; }

        private bool _isWellGridVisible = false;

        public bool IsWellGridVisible
        {
            get => _isWellGridVisible;
            set
            {
                if (_isWellGridVisible != value)
                {
                    _isWellGridVisible = value;
                    RaisePropertyChanged(nameof(IsWellGridVisible));
                }
            }
        }

        //public ITemplateListView View { get; private set; }

        public string TempType
        {
            get => _tempType;
            set
            {
                if (_tempType != value)
                {
                    _tempType = value;
                    RaisePropertyChanged(() => TempType); // Or use nameof(TemplateType)
                }
            }
        }


       
        private static int instanceCount = 0;
        [ImportingConstructor]
        public ExpImpTemplateListViewModel(ITemplateListView view)
        {
            //System.Diagnostics.Debug.WriteLine("ExpImpTemplateListViewModel Constructor Invoked");
            instanceCount++;
           // Debug.WriteLine($"ExpImpTemplateListViewModel instance count: {instanceCount}");
            _view = view ?? throw new ArgumentNullException(nameof(view));
            //Console.WriteLine($"[ExpImpTemplateListVIEWMODEL CREATED] Hash: {this.GetHashCode()}");
            _view.DataContext = this;
            View = _view;
        }

        public void Show()
        {
            _view.ShowPopup();
        }

        public void Close()
        {
            _view.Close();
        }

        public ICommand OkCommand { get; set; }
        public ICommand ApplyCommand { get; set; }
        public ICommand EditTemplateCommand { get; set; }
        public ICommand DeleteTemplateCommand { get; set; }
        public ICommand NewTemplateCommand { get; set; }
        public ICommand ImportTemplateCommand { get; set; }
        public ICommand PublishTemplateCommand { get; set; }
        public ICommand DownloadTemplateCommand { get; set; }
        public ICommand DeleteServerTemplateCommand { get; set; }
        public ICommand ServerTemplateViewCommand { get; set; }
        public ICommand ServerSelectedItemChangedCommand { get; set; }
        public ICommand ServerSearchCommand { get; set; }
        public ICommand LocalSearchCommand { get; set; }
        public string ShowName { get; set; }

        private ObservableCollection<TemplateDisplayInformation> _localExportImportTemplateList = new ObservableCollection<TemplateDisplayInformation>();
        public ObservableCollection<TemplateDisplayInformation> LocalExportImportTemplateList
        {
            get { return _localExportImportTemplateList; }
            set
            {
                if (_localExportImportTemplateList != value)
                {
                    _localExportImportTemplateList = value;
                    RaisePropertyChanged(() => this.LocalExportImportTemplateList);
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

        public string LocalTemplateMassage { get; set; }

        public string ServerTemplateMassage { get; set; }

        public string TemplateHeading { get; set; }

        private TemplateDisplayInformation _localExportImportSelectedTemplate;
        public TemplateDisplayInformation LocalExportImportSelectedTemplate
        {
            get { return _localExportImportSelectedTemplate; }
            set
            {
                if (_localExportImportSelectedTemplate != value)
                {
                    _localExportImportSelectedTemplate = value;
                    RaisePropertyChanged(() => this.LocalExportImportSelectedTemplate);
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

        private string _localSearchCriteria;
        public string LocalSearchCriteria
        {
            get { return _localSearchCriteria; }
            set
            {
                if (_localSearchCriteria != value)
                {
                    _localSearchCriteria = value;
                    RaisePropertyChanged(() => this.LocalSearchCriteria);
                }
            }
        }


        private string _serverSearchCriteria;
        public string ServerSearchCriteria
        {
            get { return _serverSearchCriteria; }
            set
            {
                if (_serverSearchCriteria != value)
                {
                    _serverSearchCriteria = value;
                    RaisePropertyChanged(() => this.ServerSearchCriteria);
                }
            }
        }

        private ROCOptions? _selecteServerdRoc = null;
        public string SelectedServerRoc
        {
            set
            {
                if (string.IsNullOrEmpty(value))
                    return;
                ROCOptions roc;
                if (value == AppConstants.DefaultOption || !Enum.TryParse(value, out roc))
                {
                    _selecteServerdRoc = null;
                    return;
                }
                _selecteServerdRoc = roc;
            }
            get { return !_selecteServerdRoc.HasValue ? AppConstants.DefaultOption : _selecteServerdRoc.ToString(); }
        }

        private string _selectedServerDisplayOption;
        public string SelectedServerDisplayOption
        {
            get { return _selectedServerDisplayOption; }
            set
            {
                if (_selectedServerDisplayOption != value)
                {
                    _selectedServerDisplayOption = value;
                    RaisePropertyChanged(() => this.SelectedServerDisplayOption);
                }
            }
        }

        public bool IsOnlineMode
        {
            get { return Global.Mode != ApiMode.OfflineMode; }
        }
    }
}

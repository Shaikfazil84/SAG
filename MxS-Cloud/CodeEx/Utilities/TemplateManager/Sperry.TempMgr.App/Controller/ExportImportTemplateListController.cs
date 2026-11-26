using MaxSurvey.Client.Common.Interfaces;
using MaxSurvey.Client.Common.Interfaces.Template;
using MaxSurvey.Client.Common.Models;
using MaxSurvey.Client.Infrastructure.Command;
using MaxSurvey.Client.Infrastructure.Events.Template;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Infrastructure.Models;
using Microsoft.Practices.Prism.Events;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Interfaces;
using MaxSurvey.Core.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models.Template;
using Hal.Core.Presentation.Infrastructure.Grid;
using IFileDialogService = MaxSurvey.Core.Common.Interfaces.IFileDialogService;
using System.Threading.Tasks;
using MaxSurvey.Client.Infrastructure.Constants;
using MaxSurvey.Core.Common.Extensions;
using MaxSurvey.Core.Infrastructure.Interfaces;
using MaxSurvey.Core.Infrastructure.Requests;
using MaxSurvey.Core.Infrastructure.Utilities;
using MaxSurvey.Client.Infrastructure;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Client.Infrastructure.Utilities;
using MaxSurvey.Core.Infrastructure.Events;
using MaxSurvey.Client.Infrastructure.Extensions;
using Sperry.TempMgr.App.Interfaces;
using Sperry.TempMgr.App.ViewModels;
using Sperry.TempMgr.App.Interfaces.Services;
using Sperry.TempMgr.App.Utilities;
using Sperry.TempMgr.App.TemplateConstants;
using Sperry.TempMgr.App.Views;

namespace Sperry.TempMgr.App.Controller
{
    [Export(typeof(IExpImpTemplateManager)), PartCreationPolicy(CreationPolicy.NonShared)]
    internal class ExportImportTemplateListController : IExpImpTemplateManager
    {
        private readonly IMessageService _messageService;
        private readonly IExportImportTemplateLocalListManager _templateManager;
        private readonly IEventAggregator _eventAggregator;
        private readonly IFileDialogService _fileDialogService;
       
        private IClientWellService _wellService;
        private List<Well> _wellCollection;
        private readonly IBusyIndicatorService _busyIndicatorService;

        private TemplateSearchHelper _templateSearchHelper;
        private SearchTemplateHelper _searchTemplateHelper;

        private List<TemplateWellInformation> _serverTemplateWellInformationList;
        private List<TemplateDisplayInformation> _serverTemplateDisplayInformationList;
        private List<TemplateDisplayInformation> _localTemplateDisplayInformationList;
        public ExpImpTemplateListViewModel ViewModel { get; private set; }
        static internal ColumnOptions DefaultColumnOptions { get; set; }
        private TemplateType _templateType;
        internal bool Result { get; set; }
        internal Well CurrentWell { get; set; }
        internal Window CurrentWindow { get; set; }
        internal bool IsExport { get; set; }

        private const string DefaultTitle = ImpExpConstants.DefaultTitle;

        private string statusMessage = "";
        CustomMessageBox msgBox = new CustomMessageBox();

        private string confirmQuery = "";

        public ExpImpTemplateListViewModel GetViewModel()
        {
            return ViewModel;
        }

       public IExportImportTemplateServerListManager _serverTemplateManager { get; set; }

        [ImportingConstructor]
        public ExportImportTemplateListController(ExpImpTemplateListViewModel viewModel,
                                                 IExportImportTemplateLocalListManager localManager,
                                                 [Import("TempBusyIndicatorService")] IBusyIndicatorService busyIndicatorService,
                                                 [Import("TempFileDialogService")] IFileDialogService fileDialogService,
                                                 IMessageService messageService,
                                                 IEventAggregator eventAggregator,
                                                 IExportImportTemplateServerListManager serverListManager)
        {
            ViewModel = viewModel;
            _templateManager = localManager;
            _serverTemplateManager = serverListManager;
            _messageService = messageService;
            _eventAggregator = eventAggregator;
            _fileDialogService = fileDialogService;
            _busyIndicatorService = busyIndicatorService;
            CurrentWell = new Well();
            CurrentWindow = ViewModel.View as Window;
            IniCommand();
        }

        private void IniCommand()
        {
            ViewModel.NewTemplateCommand = new AutoCommand(ShowCreateWindow);
            ViewModel.EditTemplateCommand = new AutoCommand<TemplateDisplayInformation>(ShowEditWindow, IsTemplateSelected);
            ViewModel.DeleteTemplateCommand = new AutoCommand<TemplateDisplayInformation>(ShowDeleteWindow, CanExecuteDeleteCommand);
            ViewModel.PublishTemplateCommand = new AutoCommand<TemplateDisplayInformation>(PublishSelectedTemplateToServer, CanExecutePublishTemplate);
            ViewModel.DownloadTemplateCommand = new AutoCommand<TemplateDisplayInformation>(DownloadSelectedTemplateToLocal, IsTemplateSelected);
            ViewModel.DeleteServerTemplateCommand = new AutoCommand<TemplateDisplayInformation>(DeleteSelectedServerTemplate, IsTemplateSelected);
            ViewModel.ServerTemplateViewCommand = new AutoCommand<TemplateDisplayInformation>(SelectedServerViewTemplate, IsTemplateSelected);
            ViewModel.ServerSelectedItemChangedCommand = new AutoCommand<TemplateDisplayInformation>(ServerSelectedItemChanged, IsTemplateSelected);
            ViewModel.ImportTemplateCommand = new AutoCommand(ImportTemplate);
            ViewModel.ServerSearchCommand = new AutoCommand(() => ServerSearchTemplates(ViewModel.ServerSearchCriteria, ViewModel.SelectedServerRoc, ViewModel.SelectedServerDisplayOption));
            ViewModel.LocalSearchCommand = new AutoCommand(() => LocalSearchTemplates(ViewModel.LocalSearchCriteria));
            Console.WriteLine("IniCommand()::well details::"+CurrentWell.Id);
            if (null == CurrentWell.Name)
            {
                CurrentWell.Name = "Test Well";
            }
            Console.WriteLine("IniCommand()::well name::" + CurrentWell.Name);
        }


        private bool CanExecutePublishTemplate(TemplateDisplayInformation config)
        {
            return ViewModel != null && config != null && Global.Mode == ApiMode.OnlineMode;
        }
        private bool IsTemplateSelected(TemplateDisplayInformation config)
        {
            return ViewModel != null && config != null;
        }
        public bool Show(TemplateType templateType)
        {
            _templateType = templateType;
             bool columnsFetched = GetDefaultColumns();
            if (columnsFetched)
            {
                Console.WriteLine("Show()::columns fetched from GlobalDefaultColumnOptions");
            }
            else
            {
                Console.WriteLine("Show()::no colums fetched from GlobalDefaultColumnOptions");
            }
            PrepareData();
            ViewModel.Show();
            return Result;
         }

        internal void ImportTemplate()
        {
            SafeInvoke(() => 
            {
                string filter = _templateType == TemplateType.Export ? TemplateConstant.ExportTemplateFilter : TemplateConstant.ImportTemplateFilter;
                var fileNames = _fileDialogService.ShowOpenFileDialog(filter, multiselect: false);
                if (fileNames.Length > 0)
                {
                    TemplateConfigurationBase importedTemplate = BuildTemplateConfiguration(fileNames[0]);
                    string errorMessage = "";
                    if(SaveLocalTemplateFile(importedTemplate, ref errorMessage))
                    {
                        statusMessage = "Template imported successfully";
                        CustomMessageBoxHelper.ShowInfo(statusMessage);

                       // _messageService.Show(statusMessage, DefaultTitle ,MessageType.Information);
                    }
                    else
                    {
                        CustomMessageBoxHelper.ShowWarning(errorMessage);
                        //_messageService.Show(errorMessage, DefaultTitle ,MessageType.Warning);
                    }
                }
            });
        }

        private bool SaveLocalTemplateFile(TemplateConfigurationBase importedTemplate, ref string errorMessage)
        {
            if (_templateManager.IsValidTemplateName(importedTemplate.TemplateName, ref errorMessage))
            {
                if (!_templateManager.IsTemplateNameExists(importedTemplate.TemplateName, _templateType))
                {
                    importedTemplate.Id = Guid.NewGuid();
                    _templateManager.SaveTemplate(importedTemplate, _templateType);
                    TemplateDisplayInformation newTemplate = new TemplateDisplayInformation(importedTemplate);
                    newTemplate.Id = importedTemplate.Id;
                    ViewModel.LocalExportImportTemplateList.Add(newTemplate);
                    return true;
                }
                else
                {
                    errorMessage = "The template name already exist. Please rename the file and try again.";
                }
            }
            else
            {
                errorMessage = "The template name is not valid";
            }
            return false;
        }

        private TemplateConfigurationBase BuildTemplateConfiguration(string fileName)
        {
             using (var stream = BuildStream(fileName))
            {
                //todo: from Lijun why need to split here
                var templatename = Path.GetFileNameWithoutExtension(fileName).Split('_').FirstOrDefault();
                var errorMessage = string.Empty;
                if (templatename == null)
                {
                    errorMessage = string.Format("{0} is empty or invalid.", templatename);
                    throw new ArgumentException(errorMessage);
                }
                var newItem = DeserializeItem(stream, errorMessage);
                if (newItem == null)
                {
                    throw new ArgumentException(errorMessage);
                }                  
                newItem.Id = Guid.NewGuid();
                if (templatename != null)
                {
                    newItem.TemplateName = templatename;
                }
                return newItem;
            }
        }

        private TemplateConfigurationBase DeserializeItem(Stream stream, string tips)
        {
            return stream.Deserialize<TemplateConfigurationBase>(tips);
        }

        private Stream BuildStream(string fileName)
        {
            return File.Open(fileName, FileMode.Open);
        }

         private bool GetDefaultColumns()
        {
            var columns = App.GlobalDefaultColumnOptions.TryGetValue(AppConstants.CorrectedSurveyGridName, out var defaultCols)
                          ? defaultCols : new ColumnOptions(); 
            /*columns?.ForEach(item =>
                      Console.WriteLine($"Variable: {item.Variable}, FriendlyName: {item.FriendlyName}")
             );*/

            if (columns == null || !columns.Any())
            {
                statusMessage = "Please first open one survey view to get the default columns.";
                CustomMessageBoxHelper.ShowWarning(statusMessage);
                //_messageService.Show(statusMessage,DefaultTitle, MessageType.Warning);
                return false;
            }
            DefaultColumnOptions = columns;
            return true;
        }


        private void PrepareData()
        {
            ViewModel.ShowName = string.Format("{0} Template Manager ", _templateType.ToString());
            ViewModel.TemplateHeading = string.Format("{0} Template Manager", _templateType.ToString());
            ViewModel.LocalTemplateMassage =
                string.Format(
                    "The templates below are stored on the local computer" + Environment.NewLine +
                    "Local templates can be published to the server, this will create a separate copy of the template on the server" + Environment.NewLine +
                    "Only local templates can be edited");

            ViewModel.ServerTemplateMassage =
                string.Format(
                    "The templates below are stored on the server and can be downloaded (to local) by any user" + Environment.NewLine +
                    "Server templates can be mapped to one or more wells for the 3rd party web interface" + Environment.NewLine +
                    "To make changes to a server template it must first be downloaded locally, then edited, then published back to the server ");
            
            InitLocalTemplateList();
            if (Global.Mode == ApiMode.OnlineMode)
            {
                InitServerTemplateList();
                _serverTemplateWellInformationList = _serverTemplateManager.GetTemplateWellInformation(_templateType);
            }
            else
            {
                _serverTemplateDisplayInformationList = new List<TemplateDisplayInformation>();
                _serverTemplateWellInformationList = new List<TemplateWellInformation>();
            }

            //_searchTemplateHelper = new SearchTemplateHelper(_templateType, _serverTemplateWellInformationList);
            //ViewModel.RocOptions =  _searchTemplateHelper.BuildRocOptions();
            //ViewModel.SelectedServerRoc = AppConstants.DefaultOption;
            //ViewModel.DisplayOptions = _searchTemplateHelper.BuildDisplayOptions();
            //ViewModel.SelectedServerDisplayOption = AppConstants.AllWells;

            _templateSearchHelper = new TemplateSearchHelper(_wellService, _templateType, _serverTemplateWellInformationList);
             ViewModel.RocOptions = _templateSearchHelper.BuildRocOptions();
             ViewModel.SelectedServerRoc = AppConstants.DefaultOption;
             ViewModel.DisplayOptions = _templateSearchHelper.BuildDisplayOptions();
             ViewModel.SelectedServerDisplayOption = AppConstants.AllWells;
        }

        private void InitServerTemplateList()
        {
            _serverTemplateDisplayInformationList = _serverTemplateManager.GetTemplatesDisplayInformation(_templateType).ToList();
            ViewModel.ServerExportImportTemplateList.Clear();
            ViewModel.ServerExportImportTemplateList.AddRange(_serverTemplateDisplayInformationList);
        }

        private void InitLocalTemplateList()
        {
            _localTemplateDisplayInformationList = _templateManager.GetTemplatesDisplayInformation(_templateType).ToList();
            ViewModel.LocalExportImportTemplateList.Clear();
            ViewModel.LocalExportImportTemplateList.AddRange(_localTemplateDisplayInformationList);

            TemplateDisplayInformation selectedTemplate = null;

            if (_templateType == TemplateType.Import)
            {
                selectedTemplate = _localTemplateDisplayInformationList.Where(template => !ViewModel.LocalExportImportTemplateList.Any(temp => temp.Id == template.Id)).FirstOrDefault();
            }
            else
            {
                 var selectedViewTemplate = Global.SelectedViewTemplate;
                if (!string.IsNullOrEmpty(selectedViewTemplate))
                {
                    selectedTemplate = _localTemplateDisplayInformationList.FirstOrDefault(template => selectedViewTemplate.Equals(template.TemplateName, StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    Console.WriteLine("InitLocalTemplateList()::Global.SelectedViewTemplate is null or empty.No template will be auto-selected.");
                }
            }

            if (selectedTemplate != null)
            {
                Console.WriteLine("InitLocalTemplateList()::selected template:"+ selectedTemplate.Description);
                ViewModel.LocalExportImportSelectedTemplate = selectedTemplate;
            }               
        }

        internal bool CanExecuteDeleteCommand(TemplateDisplayInformation config)
        {
            Console.WriteLine("CanExecuteDeleteCommand()::ViewModel info::"+ ViewModel?.GetType());
            //Console.WriteLine("CanExecuteDeleteCommand()::config info::" + config?.GetDescription());
            Console.WriteLine("CanExecuteDeleteCommand()::config != null? " + (config != null));
            if (config != null)
            {
                Console.WriteLine("TemplateName: " + config.TemplateName + ", IsDefault: " + config.IsDefault);
            }
            return ViewModel != null && config != null && !config.IsDefault;
        }

        internal void ShowCreateWindow()
        {
            Console.WriteLine("ShowCreateWindow()::invoking Detailed Contoller with null parameter");
            ShowDetailController(null);
        }

        internal void SelectedServerViewTemplate(TemplateDisplayInformation templateConfiguration)
        {
            TemplateConfigurationBase template = null;
            _busyIndicatorService.Show("Loading Template... Please Wait");
            try
            {
                template = _serverTemplateManager.GetTemplateConfiguration<TemplateConfigurationBase>(templateConfiguration, _templateType);
            }
            finally
            {
                _busyIndicatorService.Close();
            }
            if (template != null)
            {
                ShowTemplateEditorWindow(template);
            }
            else
            {
                statusMessage = "Failed to load template " + templateConfiguration.TemplateName;
                CustomMessageBoxHelper.ShowWarning(statusMessage);
                //_messageService.Show(statusMessage, DefaultTitle);
            }
        }

        private void ShowTemplateEditorWindow(TemplateConfigurationBase template)
        {
            ShowDetailController(template);
        }

        internal void ShowEditWindow(TemplateDisplayInformation templateConfiguration)
        {
            TemplateConfigurationBase template = null;
            _busyIndicatorService.Show("Loading Template... Please Wait");
            try
            {
                if(templateConfiguration == null)
                {
                   statusMessage = "Failed to load template. Template doesn't exist.";
                    CustomMessageBoxHelper.ShowError(statusMessage);
                    // _messageService.Show(statusMessage, DefaultTitle);
                    return;
                }
                template = _templateManager.GetTemplateConfiguration<TemplateConfigurationBase>(templateConfiguration.TemplateName, IsExport ? TemplateType.Export : _templateType);
                if (template != null)
                {
                    ShowTemplateEditorWindow(template);
                }
                else
                {
                    statusMessage = "Failed to load template " + templateConfiguration.TemplateName;
                    //_messageService.Show(statusMessage, DefaultTitle);
                    CustomMessageBoxHelper.ShowError(statusMessage);
                }
            }
            finally
            {
                _busyIndicatorService.Close();
                IsExport = false;
            }            
        }

        internal void LocalSearchTemplates(string searchCriteria)
        {
            List<TemplateDisplayInformation> filteredList = _templateSearchHelper.GetSearchCriteriaFilterList(searchCriteria, _localTemplateDisplayInformationList);
            ViewModel.LocalExportImportTemplateList.Clear();
            ViewModel.LocalExportImportTemplateList.AddRange(filteredList);
        }

        internal void ServerSearchTemplates(string searchCriteria, string selectedRoc, string selectedDisplayOption)
        {
            List<TemplateDisplayInformation> filteredList = _templateSearchHelper.ServerSearchTemplates(_serverTemplateDisplayInformationList, searchCriteria, selectedRoc, selectedDisplayOption);
            ViewModel.ServerExportImportTemplateList.Clear();
            ViewModel.ServerExportImportTemplateList.AddRange(filteredList);
        }

        internal void ServerSelectedItemChanged(TemplateDisplayInformation templateConfiguration)
        {
            ViewModel.TemplateWellInformationList.Clear();
            ViewModel.TemplateWellInformationList.AddRange(_serverTemplateWellInformationList.Where(t => _templateType == TemplateType.Export ? templateConfiguration.Id == t.ExportTemplateId : templateConfiguration.Id == t.ImportTemplateId));
        }

        internal void DeleteSelectedServerTemplate(TemplateDisplayInformation templateConfiguration)
        {
            confirmQuery = string.Format("Are you sure to delete the template {0}?", templateConfiguration.TemplateName);

            var resultConfirm = CustomMessageBoxHelper.Confirm(confirmQuery);

            //var resultConfirm = _messageService.Confirm(confirmQuery, DefaultTitle);
            //if (resultConfirm == MessageBoxResult.Yes)
            if(resultConfirm)
            {
                string errorMessage = "";
                bool result = false;
                _busyIndicatorService.Show("Deleting Template.. Please Wait");
                try
                {
                    result = _serverTemplateManager.DeleteTemplate(templateConfiguration.Id, ref errorMessage);
                }
                finally
                {
                    _busyIndicatorService.Close();
                }
                if (result)
                {
                    ViewModel.ServerExportImportTemplateList.Remove(templateConfiguration);
                    statusMessage = String.Format("The {0} template deleted successfully.", templateConfiguration.TemplateName);
                    CustomMessageBoxHelper.ShowInfo(statusMessage);
                    //_messageService.Show(String.Format, DefaultTitle,MessageType.Information);
                }
                else
                {
                    CustomMessageBoxHelper.ShowError(errorMessage);
                    //_messageService.Show(errorMessage, DefaultTitle,MessageType.Warning);
                }
            }
        }

        internal void DownloadSelectedTemplateToLocal(TemplateDisplayInformation templateConfiguration)
        {
            TemplateConfigurationBase template = null;
            _busyIndicatorService.Show("Downloading Template.. Please Wait");
            try
            {
                template = _serverTemplateManager.GetTemplateConfiguration<TemplateConfigurationBase>(templateConfiguration, _templateType);
            }
            finally
            {
                _busyIndicatorService.Close();
            }
            string errorMessage = "";
            if (template != null)
            {
                template.Id = Guid.NewGuid();
                
                if (SaveLocalTemplateFile(template, ref errorMessage))
                {
                    statusMessage = String.Format("The {0} template downloaded successfully.", templateConfiguration.TemplateName);
                    CustomMessageBoxHelper.ShowInfo(statusMessage);
                    //_messageService.Show(String.Format("The {0} template downloaded successfully.", templateConfiguration.TemplateName), DefaultTitle,MessageType.Information);

                }
                else
                {
                    errorMessage = String.Format("The {0} template downloaded successfully. But failed to save locally for the following reason\n", templateConfiguration.TemplateName) + errorMessage;
                    CustomMessageBoxHelper.ShowError(errorMessage);
                    //_messageService.Show(errorMessage, DefaultTitle,MessageType.Warning);
                }
            }
            else
            {
                errorMessage = String.Format("Failed to download {0} template.", templateConfiguration.TemplateName);
                CustomMessageBoxHelper.ShowError(errorMessage);

                //_messageService.Show(errorMessage, DefaultTitle, MessageType.Error);
            }
        }

        internal void PublishSelectedTemplateToServer(TemplateDisplayInformation templateConfiguration)
        {
            TemplateConfigurationBase template = _templateManager.GetTemplateConfiguration<TemplateConfigurationBase>(templateConfiguration.TemplateName, _templateType);
            string errorMessage = "";
            if (template == null)
            {
                errorMessage = "The template selected is Invalid.";
                CustomMessageBoxHelper.ShowError(errorMessage);
                // _messageService.Show(errorMessage, DefaultTitle,MessageType.Error);
                return;
            }
            ExportImportTemplateInformation info = null;
            try
            {
                //TemplateDisplayInformation serverTemplateWithSameName = _serverTemplateDisplayInformationList.FirstOrDefault(st => st.TemplateName.Equals(template.TemplateName));
                TemplateDisplayInformation serverTemplateWithSameName = null;
                foreach (var st in _serverTemplateDisplayInformationList)
                {
                     if (st.TemplateName.Equals(template.TemplateName, StringComparison.OrdinalIgnoreCase))
                    {
                        serverTemplateWithSameName = st;
                        break; // exit the loop as we found the first match
                    }
                }
                if (serverTemplateWithSameName != null)
                {
                    bool result = CustomMessageBoxHelper.Confirm($"The template {serverTemplateWithSameName.TemplateName} with same name already exist on the server.\n Do you want to overwrite?");
                    //MessageBoxResult result = _messageService.Confirm($"The template {serverTemplateWithSameName.TemplateName} with same name already exist on the server.\n Do you want to overwrite?",DefaultTitle);
                    if (!result)
                    {
                        return;
                    }
                }
            }
            catch { }

            _busyIndicatorService.Show("Publishing Template.. Please Wait");
            try
            {
                string emailId = Global.User.EmailId;
                info = _serverTemplateManager.PublishTemplate<TemplateConfigurationBase>(template, emailId, ref errorMessage);
                if(info != null)
                {
                    InitServerTemplateList();
                }                   
            }
            finally
            {
                _busyIndicatorService.Close();
            }
            if (info != null)
            {
                string statusMsg = String.Format("The {0} template has been published to the server successfully.", templateConfiguration.TemplateName);
                CustomMessageBoxHelper.ShowInfo(statusMsg);
                //_messageService.Show(statusMsg, DefaultTitle,MessageType.Information);
            }
            else
            {
                // _messageService.Show(errorMessage, DefaultTitle,MessageType.Error);
                CustomMessageBoxHelper.ShowError(errorMessage);
            }
        }


        
        /// This method is called to show the new/edit window
        /// <param name="templateConfiguration"></param>
        private void ShowDetailController(TemplateConfigurationBase templateConfiguration)
        {
            IExpImpTemplateDetailsManager detailsController = CreateDetailController(templateConfiguration);
            detailsController.ShowDetail(CurrentWell,templateConfiguration);
            InitLocalTemplateList();
        }

        private IExpImpTemplateDetailsManager CreateDetailController(TemplateConfigurationBase config)
        {
            IExpImpTemplateDetailsManager templateDetailMgr;
            if (_templateType.Equals(TemplateType.Import) && !IsExport)
            {
                templateDetailMgr = ServiceLocator.Current.GetInstance<ImportTemplateDetailsController>();
            }
            else
            {
                templateDetailMgr = ServiceLocator.Current.GetInstance<ExportTemplateDetailsController>();
            }
            templateDetailMgr.DefaultColumnOptions = DefaultColumnOptions;
            templateDetailMgr.WellId = CurrentWell.Id;
            templateDetailMgr.IsNewTemplateMode = (config == null);
            return templateDetailMgr;
        }

        internal void SafeInvoke(Action action)
        {
            this.SafeInvoke(action, _messageService, CurrentWindow);
        }

        internal void ShowDeleteWindow(TemplateDisplayInformation config)
        {
            Console.WriteLine("Trying to delete the selected template");
            string msg = string.Format("Are you sure to delete the template {0}?", config.TemplateName);
            var result = CustomMessageBoxHelper.Confirm(msg);
            if (result)
            {
                RemoveTemplate(config);
            }
            /*var result = _messageService.Confirm(string.Format("Are you sure to delete the template {0}?", config.TemplateName), DefaultTitle);
            if (result == MessageBoxResult.Yes)
            {
                RemoveTemplate(config);
            }     */           
        }

        private void RemoveTemplate(TemplateDisplayInformation config)
        {
            _templateManager.DeleteTemplate(config, _templateType);
            ViewModel.LocalExportImportTemplateList.Remove(item=>item.TemplateName==config.TemplateName);
         }

        public void ShowExportEditWindow(TemplateDisplayInformation templateConfiguration)
        {
            IsExport = true;
            ShowEditWindow(templateConfiguration);
        }
    }
}

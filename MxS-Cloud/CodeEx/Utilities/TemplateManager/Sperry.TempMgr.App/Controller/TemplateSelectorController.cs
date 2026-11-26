using MaxSurvey.Client.Common.Interfaces.Template;
using Sperry.TempMgr.App.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;

using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Client.Infrastructure.Command;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Client.Infrastructure.Events;

using System.Collections.ObjectModel;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models.Template;
using Constants = MaxSurvey.Client.Infrastructure.Constants;
using MaxSurvey.Core.Infrastructure.Interfaces;
using MaxSurvey.Client.Infrastructure.Constants;
using MaxSurvey.Core.Infrastructure.Requests;
using MaxSurvey.Client.Common.Interfaces;
using MaxSurvey.Core.Common.Extensions;
using MaxSurvey.Client.Infrastructure.Utilities;
using MaxSurvey.Core.Common.Interfaces;
using Sperry.TempMgr.App.TemplateConstants;

namespace Sperry.TempMgr.App.Controller
{
    [Export(typeof(IShowTemplateSelector)), PartCreationPolicy(CreationPolicy.NonShared)]
    internal class TemplateSelectorController : IShowTemplateSelector
    {
        private readonly IExportImportTemplateServerListManager _templateManager;
        private readonly IActiveService _activeService;
        private TemplateSearchHelper _templateSearchHelper;
        private IClientWellService _wellService;
        private List<TemplateDisplayInformation> _serverTemplateDisplayInformationList;
        private List<TemplateWellInformation> _serverTemplateWellInformationList;
        private IBusyIndicatorService _busyIndicatorService;
        private IMessageService _messageService;

        public TemplateSelectorViewModel ViewModel { get; private set; }

        [ImportingConstructor]
        public TemplateSelectorController(TemplateSelectorViewModel viewModel, 
                                          IExportImportTemplateServerListManager templateManager, 
                                          IActiveService activeService, 
                                          IBusyIndicatorService busyIndicatorService, 
                                          IMessageService messageService)
        {
            ViewModel = viewModel;
            _busyIndicatorService = busyIndicatorService;
            _templateManager = templateManager;
            _activeService = activeService;
            _messageService = messageService;
            InitCommand();
        }

        private void InitCommand()
        {
            ViewModel.ApplyTemplateCommand = new AutoCommand(MapTemplate);
            ViewModel.CancelCommand = new AutoCommand(CancelTemplate);
            ViewModel.SearchCommand = new AutoCommand(() => SearchTemplates(ViewModel.SearchCriteria, ViewModel.SelectedRoc, ViewModel.SelectedDisplayOption));
            ViewModel.ServerSelectedItemChangedCommand = new AutoCommand<TemplateDisplayInformation>(ServerSelectedItemChanged, IsTemplateSelected);
        }

        internal void ServerSelectedItemChanged(TemplateDisplayInformation templateConfiguration)
        {
            ViewModel.TemplateWellInformationList.Clear();
            if (templateConfiguration != null)
            {
                ViewModel.TemplateWellInformationList.AddRange(_serverTemplateWellInformationList.Where(t => ViewModel.TemplateType == TemplateType.Export ? templateConfiguration.Id == t.ExportTemplateId : templateConfiguration.Id == t.ImportTemplateId));
            }
        }

        private bool IsTemplateSelected(TemplateDisplayInformation config)
        {
            return ViewModel != null && config != null;
        }

        internal void SearchTemplates(string searchCriteria, string selectedRoc, string selectedDisplayOption)
        {
            if (_templateSearchHelper != null)
            {
                try
                {
                    List<TemplateDisplayInformation> filteredList = _templateSearchHelper.ServerSearchTemplates(_serverTemplateDisplayInformationList, searchCriteria, selectedRoc, selectedDisplayOption);
                    ViewModel.ServerExportImportTemplateList.Clear();
                    ViewModel.ServerExportImportTemplateList.AddRange(filteredList);
                }
                catch { }
            }
        }

        private void MapTemplate()
        {
            if (ViewModel.ServerExportImportSelectedTemplate != null)
            {
                if(ViewModel.TemplateType == TemplateType.Import)
                {
                    _activeService.ActiveWell.ImportTemplateId = ViewModel.ServerExportImportSelectedTemplate.Id;
                }
                else
                {
                    _activeService.ActiveWell.ExportTemplateId = ViewModel.ServerExportImportSelectedTemplate.Id;
                }
            }
            ViewModel.Close();
        }

        private void CancelTemplate()
        {
            ViewModel.Close();
        }

        
        /// import template selector or export template slector window is shown with title,current assigned template and list of available templates is shown 
        /// which can be assigned to the well
        
        public void Show(TemplateType templateType)
        {
            if (ViewModel != null)
            {
                _busyIndicatorService.Show("Loading Templates.. Please Wait");
                try
                {
                    var templatetype = templateType.ToString();
                    ViewModel.TemplateType = templateType;
                    if (templateType == TemplateType.Export)
                    {
                        ViewModel.NewTemplate = _activeService.ActiveWell.ExportTemplateId.ToString();
                        ViewModel.CurrentTemplate = _activeService.ActiveWell.ExportTemplateId.ToString();
                    }
                    else
                    {
                        ViewModel.NewTemplate = _activeService.ActiveWell.ImportTemplateId.ToString();
                        ViewModel.CurrentTemplate = _activeService.ActiveWell.ImportTemplateId.ToString();
                    }
                    ViewModel.TemplateHeading = string.Format("{0} {1}", templatetype, TemplateConstant.TemplateSelector);
                    ViewModel.TemplateTitle = string.Format("{0} {1}", templatetype, TemplateConstant.TemplateSelector);
                    ViewModel.CurrentTemplateLabel = string.Format("Current {0} template:", templatetype);
                    ViewModel.NewTemplateLabel = string.Format("New {0} template:", templatetype);
                    if (_templateManager != null)
                    {
                        ViewModel.WellName = _activeService.ActiveWell.Name;
                        _serverTemplateDisplayInformationList = _templateManager.GetTemplatesDisplayInformation(templateType).ToList();
                        ViewModel.ServerExportImportTemplateList.Clear();
                        ViewModel.ServerExportImportTemplateList.AddRange(_serverTemplateDisplayInformationList);
                        _serverTemplateWellInformationList = _templateManager.GetTemplateWellInformation(templateType);
                        _templateSearchHelper = new TemplateSearchHelper(_wellService, templateType, _serverTemplateWellInformationList);
                    }

                    ViewModel.RocOptions = _templateSearchHelper.BuildRocOptions();
                    ViewModel.SelectedRoc = AppConstants.DefaultOption;
                    ViewModel.DisplayOptions = _templateSearchHelper.BuildDisplayOptions();
                    ViewModel.SelectedDisplayOption = AppConstants.AllWells;
                }
                finally
                {
                    _busyIndicatorService.Close();
                }
                Guid templateGuid;
                if (Guid.TryParse(ViewModel.CurrentTemplate, out templateGuid) && ViewModel.ServerExportImportTemplateList != null && ViewModel.ServerExportImportTemplateList.Any())
                {
                    ViewModel.ServerExportImportSelectedTemplate = ViewModel.ServerExportImportTemplateList.FirstOrDefault(x => x.Id == templateGuid);
                    ServerSelectedItemChanged(ViewModel.ServerExportImportSelectedTemplate);
                    ViewModel.Show();
                }
                else
                {
                    _messageService.Show("There are no templates assigned to this well.", ImpExpConstants.DefaultTitle);
                }
            }
        }
    }
}


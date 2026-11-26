using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Interfaces;
using MaxSurvey.Core.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Helpers;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;
//using MaxSurvey.Core.TemplatesManager.Properties;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Core.Infrastructure.Events;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Results;
using System.Runtime.Serialization.Formatters.Binary;
using Sperry.TempMgr.App.Interfaces.Services;


namespace Sperry.TempMgr.App.Services
{
    [Export(typeof(IExportImportTemplateServerListManager))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class ExportImportTemplateServerListManager : IExportImportTemplateServerListManager
    {

        private readonly IEventAggregator _eventAggregator;
        private IMaxSurveyApiService _apiService;
        private object _lock = new object();
        private Dictionary<Guid, string> _templateIdToName = new Dictionary<Guid, string>();
        private ITempMaxSurApiService _tempApiService;

        [ImportingConstructor]
        public ExportImportTemplateServerListManager(IEventAggregator eventAggregator, 
                                                     [Import("TempOnLine")]IMaxSurveyApiService apiService,
                                                     [Import("TempMaxOnLine")] ITempMaxSurApiService tempApiService)
        {
            _eventAggregator = eventAggregator;
            _apiService = apiService;
            _tempApiService = tempApiService;
        }

        #region PublicMethods

        public bool DeleteTemplate(Guid id, ref string errorMessage)
        {
            lock (_lock)
            {
                //ResultObject result = _apiService.DeleteExportImportTemplate(id);
                ResultObject result = _tempApiService.DeleteExportImportTemplate(id);
                if (result != null)
                {
                    errorMessage = result.Message;
                    return result.Success;
                }
                return false;
            }
        }

        public T GetTemplateConfiguration<T>(TemplateDisplayInformation templateInformation, TemplateType templateType) where T : TemplateConfigurationBase
        {
            lock (_lock)
            {
                //Console.WriteLine("ExportImportTemplateServerListManager::GetTemplateConfiguration()::templateInfo Id::" + templateInformation.Id);
                //ResultObject<ExportImportTemplateInformation> result = _apiService.GetExportImportTemplate(templateInformation.Id);
                ResultObject<ExportImportTemplateInformation> result = _tempApiService.GetExportImportTemplate(templateInformation.Id);

                if (result.Success)
                {
                    Console.WriteLine("ExportImportTemplateServerListManager::GetTemplateConfiguration()::templateInfo Id::" + result.Message);
                     ExportImportTemplateInformation information = result.Data;
                   // Console.WriteLine("GetTemplateConfiguration()::information tempName::" + information.TemplateName);
                    //Console.WriteLine("GetTemplateConfiguration()::information description::" + information.Description);
                    //Console.WriteLine("GetTemplateConfiguration()::information tempType::" + information.TemplateType);
                   // Console.WriteLine("GetTemplateConfiguration()::information impFileName::" + information.ImportFileName);
                    //Console.WriteLine("GetTemplateConfiguration()::information description::" + information.Description);
                    return information.Data.ConvertToObject<T>();
                }
                return null;
            }
        }

        public List<TemplateDisplayInformation> GetTemplatesDisplayInformation(TemplateType templateType)
        {
            lock (_lock)
            {
                //ResultObject<List<TemplateDisplayInformation>> result = _apiService.GetExportImportTemplateDisplayInformation(templateType);
                ResultObject<List<TemplateDisplayInformation>> result = _tempApiService.GetExportImportTemplateDisplayInformation(templateType);
                
                if (result != null && result.Success)
                {
                    Console.WriteLine("ExportImportTemplateServerListManager::GetTemplatesDisplayInformation()::result details::" + result.Message);

                    _templateIdToName.Clear();
                    foreach (TemplateDisplayInformation info in result.Data)
                    {
                        if (!_templateIdToName.ContainsKey(info.Id))
                            _templateIdToName.Add(info.Id, info.TemplateName);
                    }
                    return result.Data.OrderBy(o => o.TemplateName).Distinct().ToList();
                }
                else
                {
                    return new List<TemplateDisplayInformation>();
                }
            }
        }

        public string GetTemplateExtention(TemplateType templateType)
        {
            lock (_lock)
            {
                if (TemplateType.Import == templateType)
                {
                    return TemplateConstant.ImportFileExtension;
                }
                else
                {
                    return TemplateConstant.ExportFileExtension;
                }
            }
        }

        public bool IsTemplateNameExists(string templateName, TemplateType templateType)
        {
            throw new NotImplementedException();
        }

        public bool IsValidTemplateName(string filename, ref string errorMessage)
        {
            lock (_lock)
            {
                errorMessage = "";
                if (string.IsNullOrEmpty(filename))
                {
                    errorMessage = TemplateConstant.TemplateNameEmptyValidationMessage;
                    return false;
                }
                if (!Regex.IsMatch(filename, TemplateConstant.AlphaNumericCharacters))
                {
                    errorMessage = TemplateConstant.TemplateNameValidationMessage;
                    return false;
                }
                return true;
            }
        }

        public ExportImportTemplateInformation PublishTemplate<T>(T template, string username, ref string errorMessage) where T : TemplateConfigurationBase
        {
            lock (_lock)
            {
                ExportImportTemplateInformation exportImportTemplateInformation = new ExportImportTemplateInformation(template);
                exportImportTemplateInformation.Id = Guid.NewGuid();
                exportImportTemplateInformation.Data = template.ConverToByteArray();
                //Console.WriteLine("ExpImpTempServerListMgr::PublishTemplate()::Template Name::" + exportImportTemplateInformation.TemplateName);
                //ResultObject result = _apiService.SaveExportImportTemplate(exportImportTemplateInformation);
                ResultObject result = _tempApiService.SaveExportImportTemplate(exportImportTemplateInformation);
                errorMessage = result.Message;
                if (result.Success)
                {
                    Console.WriteLine("ExportImportTemplateServerListManager::PublishTemplate()::result details::" + result.Message);
                    if (!_templateIdToName.ContainsKey(exportImportTemplateInformation.Id))
                    {
                        _templateIdToName.Add(exportImportTemplateInformation.Id, exportImportTemplateInformation.TemplateName);
                    }                      
                    return exportImportTemplateInformation;
                }
                else
                {
                    return null;
                }
            }
        }

        public List<TemplateWellInformation> GetTemplateWellInformation(TemplateType templateType)
        {
            //Console.WriteLine("GetTemplateWellInformation()::templateType::" + templateType);
            lock (_lock)
            {
                //ResultObject<List<TemplateWellInformation>> result = _apiService.GetTemplateWellInformation(templateType);
                ResultObject<List<TemplateWellInformation>> result = _tempApiService.GetTemplateWellInformation(templateType);
                if (result.Success)
                {
                    Console.WriteLine("ExportImportTemplateServerListManager::GetTemplateWellInformation()::result details::" + result.Data);
                    return result.Data;
                }
                return new List<TemplateWellInformation>();
            }
        }

        public string GetTemplateName(Guid id, TemplateType templateType)
        {
            try
            {
                if (_templateIdToName.ContainsKey(id))
                {
                    return _templateIdToName[id];
                }
                else
                {
                    GetTemplatesDisplayInformation(templateType); //Update the local cache and need not handle the return value
                    if (!_templateIdToName.ContainsKey(id))
                    {
                        _templateIdToName.Add(id, TemplateConstant.TemplateNotAssigned);
                    }
                    return _templateIdToName[id];
                }
            }
            catch { }
            return TemplateConstant.TemplateNotAssigned;
        }

        #endregion PublicMethods
    }
}

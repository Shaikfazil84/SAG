using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Repository;
using Sperry.MxS.DataProvider.Common.Interfaces;
using System.Text;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSExportImportTemplateService : IMxSExportImportTemplateService
    {
        private readonly ILogger _logger;
        private readonly IMxSExportImportRepository _exportImportRepository;
        private readonly IMxSWellRepository _wellRepository;
        private readonly IMxSWellService _wellService;
        public MxSExportImportTemplateService(ILoggerFactory loggerFactory,IMxSExportImportRepository exportImportRepository, IMxSWellRepository wellRepository, IMxSWellService wellService)
        {
            _logger = loggerFactory.CreateLogger<MxSExportImportTemplateService>();
            _exportImportRepository = exportImportRepository;
            _wellRepository = wellRepository;
            _wellService = wellService;
        }
        public ResultObject SaveExportImportTemplateFromJson(ExportImportTemplateInformation templateConfiguration, string networkid)
        {
            ResultObject result = new ResultObject();
            string templateName = templateConfiguration.TemplateName?.ToLower() ?? "";

            var existingTemplate = _exportImportRepository
                .GetExportImportTemplateInformation(i =>
                    i.TemplateName.ToLower() == templateName &&
                    i.TemplateType == templateConfiguration.TemplateType)
                .FirstOrDefault();

            var wellsUsingTemplate = existingTemplate != null
                ? GetWellsWithTemplateIdMapped(existingTemplate.Id)
                : new List<Well>();

            var lockedByOthers = wellsUsingTemplate
                .Where(w => w.Locked && !w.LockedBy.Equals(networkid));

            if (existingTemplate == null || !lockedByOthers.Any())
            {
                UpdateNewTemplateDataWithExistingData(existingTemplate, networkid, ref templateConfiguration);

                try
                {
                    if (templateConfiguration.TemplateType == MxSTemplateType.Import)
                    {
                        var jsonString = Encoding.UTF8.GetString(templateConfiguration.Data);
                        var newTemplate = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(jsonString);
                        templateConfiguration.JsonData = GZipCompression.SerializeAndCompress(newTemplate);
                    }
                    else // Export template
                    {
                        var jsonString = Encoding.UTF8.GetString(templateConfiguration.Data);
                        var newTemplate = JsonConvert.DeserializeObject<ExportTemplateConfiguration>(jsonString);
                        templateConfiguration.JsonData = GZipCompression.SerializeAndCompress(newTemplate);
                    }
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.AddError($"Failed to process template JSON data: {ex.Message}");
                    return result;
                }

                bool saveSuccess = _exportImportRepository.SaveExportImportTemplateInformation(templateConfiguration);

                if (!saveSuccess)
                {
                    result.AddError($"Error saving ExportImportTemplate {templateConfiguration.TemplateName}");
                    return result;
                }

                result.Success = true;
            }
            else
            {
                result.Success = false;
                string message = $"Failed to publish template '{templateConfiguration.TemplateName}' because the following wells are locked by other users:\n";
                foreach (var well in lockedByOthers)
                {
                    message += $"{well.Name} Locked By {well.LockedBy}\n";
                }
                message += "To update a template being used by a well, the well must either be unlocked or locked by you.";
                result.AddError(message);
            }

            return result;
        }

        public ResultObject SaveExportImportTemplate(ExportImportTemplateInformation templateConfiguration, string networkid)
        {
            ResultObject result = new ResultObject();
            string errorMsg = null;
            string temaplateName = templateConfiguration.TemplateName == null ? "" : templateConfiguration.TemplateName.ToLower();
            ExportImportTemplateInformation template = _exportImportRepository.GetExportImportTemplateInformation(i => i.TemplateName.ToLower().Equals(temaplateName) && i.TemplateType.Equals(templateConfiguration.TemplateType)).FirstOrDefault();
            List<Well> wells = template != null ? GetWellsWithTemplateIdMapped(template.Id) : new List<Well>();
            IEnumerable<Well> lockedByDifferentUser = wells.Where(w => w.Locked && !w.LockedBy.Equals(networkid));
            if (template == null || !lockedByDifferentUser.Any())
            {
                UpdateNewTemplateDataWithExistingData(template, networkid, ref templateConfiguration);
                //Convert xml to json and store in DB.

                if (MxSTemplateType.Import == templateConfiguration.TemplateType)
                {

                    MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration? oldTemplate = templateConfiguration.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();

                    ImportTemplateConfiguration newtemplate = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));

                    byte[] data = GZipCompression.SerializeAndCompress(newtemplate);

                    templateConfiguration.JsonData = data;
                }
                else
                {
                    MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration? oldTemplate = templateConfiguration.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration>();

                    ExportTemplateConfiguration newtemplate = JsonConvert.DeserializeObject<ExportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));

                    byte[] data = GZipCompression.SerializeAndCompress(newtemplate);

                    templateConfiguration.JsonData = data;
                }


                bool flag = _exportImportRepository.SaveExportImportTemplateInformation(templateConfiguration);
                if (!flag)
                {
                    string msg = $"Error on adding a ExportImportTemplate {templateConfiguration.TemplateName} " + errorMsg;
                    result.AddError(msg);
                    return result;
                }
                result.Success = true;
            }
            else
            {
                result.Success = false;
                string message = $"Failed to publish template as there are wells using the {templateConfiguration.TemplateName} template that locked by someone else. The wells are:";
                foreach (Well well in lockedByDifferentUser)
                {
                    message += well.Name + " Locked By " + well.LockedBy + "\n";
                }
                message += "To update a template being used by a well, the well must either be unlocked or locked by you.";
                result.AddError(message);
            }

            return result;
        }
        public List<Well> GetWellsWithTemplateIdMapped(Guid id)
        {
            List<Well> wells = _wellRepository.GetWells(w => w.ExportTemplateId == id || w.ImportTemplateId == id
                || w.IFSExportTemplateId == id || w.IFSImportTemplateId == id).ToList();
            return wells;
        }

        public void UpdateNewTemplateDataWithExistingData(ExportImportTemplateInformation currentTemplate, string networkid, ref ExportImportTemplateInformation templateConfiguration)
        {
            if (currentTemplate != null)
            {
                templateConfiguration.Id = currentTemplate.Id;
            }
        }
        public ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(MxSTemplateType templateType)
        {
            ResultObject<List<TemplateDisplayInformation>> result = new ResultObject<List<TemplateDisplayInformation>>();
            List<TemplateDisplayInformation> displayTemplatesInformation = new List<TemplateDisplayInformation>();
            List<ExportImportTemplateInformation> templates = _exportImportRepository.GetExportImportTemplateInformation(t => t.TemplateType == templateType);
            if (templates != null)
            {
                foreach (ExportImportTemplateInformation displayInformation in templates)
                {
                    TemplateDisplayInformation info = new TemplateDisplayInformation(displayInformation);
                    info.Id = displayInformation.Id;
                    displayTemplatesInformation.Add(info);
                }
                result.Data = displayTemplatesInformation;
                result.Success = true;
            }
            else
            {
                string message = $"ExportImportTemplate not found";
                result.AddError(message);

            }

            return result;
        }
        public ResultObject DeleteExportImportTemplate(Guid id, string networkid)
        {
            ResultObject result = new ResultObject();
            if(id == new Guid())
            {
                string message = $"ExportImportTemplate not found";
                result.AddError(message);
                return result;
            }

            List<Well> wells = GetWellsWithTemplateIdMapped(id);
            IEnumerable<Well> lockedByDifferentUser = wells.Where(w => w.Locked && !w.LockedBy.Equals(networkid));
            if (!lockedByDifferentUser.Any())
            {
                ExportImportTemplateInformation template = _exportImportRepository.GetExportImportTemplateInformation(i => i.Id == id).FirstOrDefault();
                if (template != null)
                {
                    ClearTemplateIdMapping(wells, template.TemplateType, id);
                    _exportImportRepository.DeleteExportImportTemplate(template);

                }
                else
                {
                    string message = $"ExportImportTemplate not found";
                    result.AddError(message);
                }
            }
            else
            {
                result.Success = false;
                string message = $"Failed to delete template as there are wells using the template that locked by someone else. The wells are:\n";
                foreach (Well well in lockedByDifferentUser)
                {
                    message += well.Name + " Locked By " + well.LockedBy + "\n";
                }
                message += "To delete a template being used by a well, the well must either be unlocked or locked by you.";
                result.AddError(message);
            }
            return result;
        }
        public void ClearTemplateIdMapping(List<Well> wells, MxSTemplateType templateType, Guid id)
        {
            foreach (Well well in wells)
            {
                if (templateType == MxSTemplateType.Import)
                {
                    if (well.ImportTemplateId == id) well.ImportTemplateId = Guid.Empty;
                    if (well.IFSImportTemplateId == id) well.IFSImportTemplateId = Guid.Empty;
                }
                else
                {
                    if (well.ExportTemplateId == id) well.ExportTemplateId = Guid.Empty;
                    if (well.IFSExportTemplateId == id) well.IFSExportTemplateId = Guid.Empty;
                }
                _wellService.SaveWell(well, isOnlyWellUpdate: true);
            }
        }

        public ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(Guid id)
        {
            ResultObject<ExportImportTemplateInformation> result = new ResultObject<ExportImportTemplateInformation>();

            ExportImportTemplateInformation template = _exportImportRepository.GetExportImportTemplateInformation(i => i.Id == id).FirstOrDefault();
            if (template != null)
            {
                // WPF requires Data field in binary format. If template has JsonData, convert it to binary Data format
                if (template.JsonData != null)
                {
                    try
                    {
                        if (template.TemplateType == MxSTemplateType.Import)
                        {
                            var newTemplate = GZipCompression.DecompressAndDeserialize<ImportTemplateConfiguration>(template.JsonData);
                            var oldTemplate = JsonConvert.DeserializeObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>(JsonConvert.SerializeObject(newTemplate));
                            template.Data = Sperry.MxS.Core.Infrastructure.Extensions.ObjectExtension.ConverToByteArray(oldTemplate);
                        }
                        else
                        {
                            var newTemplate = GZipCompression.DecompressAndDeserialize<ExportTemplateConfiguration>(template.JsonData);
                            var oldTemplate = JsonConvert.DeserializeObject<MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration>(JsonConvert.SerializeObject(newTemplate));
                            template.Data = Sperry.MxS.Core.Infrastructure.Extensions.ObjectExtension.ConverToByteArray(oldTemplate);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error converting JsonData to binary Data format for template {id}");
                        result.AddError($"Failed to convert template data: {ex.Message}");
                        return result;
                    }
                }

                result.Data = template;
                result.Success = true;
            }
            else
            {
                string message = $"ExportImportTemplate not found";
                result.AddError(message);
            }

            return result;
        }
        public ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(MxSTemplateType templateType)
        {
            ResultObject<List<TemplateWellInformation>> result = new ResultObject<List<TemplateWellInformation>>();

            List<TemplateWellInformation> wellInformation = new List<TemplateWellInformation>();
            List<Well> wells = GetWellsWithTemplateMapping(templateType);
            bool isImport = templateType == MxSTemplateType.Import;

            foreach (Well well in wells)
            {
                Guid regularId = isImport ? well.ImportTemplateId : well.ExportTemplateId;
                Guid ifsId = isImport ? well.IFSImportTemplateId : well.IFSExportTemplateId;

                if (regularId != Guid.Empty)
                {
                    wellInformation.Add(new TemplateWellInformation(well));
                }
                if (ifsId != Guid.Empty && ifsId != regularId)
                {
                    wellInformation.Add(new TemplateWellInformation(well, ifsId, isImport));
                }
            }
            result.Data = wellInformation;
            result.Success = true;

            return result;
        }
        public List<Well> GetWellsWithTemplateMapping(MxSTemplateType templateType)
        {
            List<Well> wells = _wellRepository.GetWells(w => templateType == MxSTemplateType.Import
                ? (w.ImportTemplateId != Guid.Empty || w.IFSImportTemplateId != Guid.Empty)
                : (w.ExportTemplateId != Guid.Empty || w.IFSExportTemplateId != Guid.Empty));

            return wells;
        }

        public ResultObject SaveExportImportTemplateFormUI(ExportImportTemplateInformation templateConfiguration, string networkid)
        {
            ResultObject result = new ResultObject();
            string errorMsg = null;
            string temaplateName = templateConfiguration.TemplateName == null ? "" : templateConfiguration.TemplateName.ToLower();
            ExportImportTemplateInformation template = _exportImportRepository.GetExportImportTemplateInformation(i => i.TemplateName.ToLower().Equals(temaplateName) && i.TemplateType.Equals(templateConfiguration.TemplateType)).FirstOrDefault();
            List<Well> wells = template != null ? GetWellsWithTemplateIdMapped(template.Id) : new List<Well>();
            IEnumerable<Well> lockedByDifferentUser = wells.Where(w => w.Locked && !w.LockedBy.Equals(networkid));
            if (template == null || !lockedByDifferentUser.Any())
            {
                UpdateNewTemplateDataWithExistingData(template, networkid, ref templateConfiguration);

                //Convert xml to json and store in DB.

                if (MxSTemplateType.Import == templateConfiguration.TemplateType)
                {

                    MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration? oldTemplate = templateConfiguration.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();

                    ImportTemplateConfiguration newtemplate = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));

                    byte[] data = GZipCompression.SerializeAndCompress(newtemplate);

                    templateConfiguration.JsonData = data;
                }
                else
                {
                    MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration? oldTemplate = templateConfiguration.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration>();

                    ExportTemplateConfiguration newtemplate = JsonConvert.DeserializeObject<ExportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));

                    byte[] data = GZipCompression.SerializeAndCompress(newtemplate);

                    templateConfiguration.JsonData = data;
                }

                bool flag = _exportImportRepository.SaveExportImportTemplateInformation(templateConfiguration);
                if (!flag)
                {
                    string msg = $"Error on adding a ExportImportTemplate {templateConfiguration.TemplateName} " + errorMsg;
                    result.AddError(msg);
                    return result;
                }
                result.Success = true;
            }
            else
            {
                result.Success = false;
                string message = $"Failed to publish template as there are wells using the {templateConfiguration.TemplateName} template that locked by someone else. The wells are:";
                foreach (Well well in lockedByDifferentUser)
                {
                    message += well.Name + " Locked By " + well.LockedBy + "\n";
                }
                message += "To update a template being used by a well, the well must either be unlocked or locked by you.";
                result.AddError(message);
            }

            return result;
        }

        public ResultObject<ExportImportTemplateInformationReponse> GetExportImportTemplateFromUI(Guid id)
        {
            ResultObject<ExportImportTemplateInformationReponse> result = new ResultObject<ExportImportTemplateInformationReponse>();

            ExportImportTemplateInformation template = _exportImportRepository.GetExportImportTemplateInformation(i => i.Id == id).FirstOrDefault();

            if (template != null)
            {
                ExportImportTemplateInformationReponse exportImportResponse = new ExportImportTemplateInformationReponse();

                if (template.TemplateType == MxSTemplateType.Import)
                {
                    if (template.JsonData != null)
                    {
                        exportImportResponse.ImportTemplateConfiguration = GZipCompression.DecompressAndDeserialize<ImportTemplateConfiguration>(template.JsonData);
                    }
                    else
                    {
                        MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration? oldTemplate = template.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();

                        ImportTemplateConfiguration newtemplate = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));

                        exportImportResponse.ImportTemplateConfiguration = newtemplate;
                    }
                }
                else
                {
                    if(template.JsonData != null)
                    {
                        exportImportResponse.ExportTemplateConfiguration =  GZipCompression.DecompressAndDeserialize<ExportTemplateConfiguration>(template.JsonData);
                    }
                    else
                    {
                        MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration? oldTemplate = template.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration>();

                        ExportTemplateConfiguration newtemplate = JsonConvert.DeserializeObject<ExportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));

                        exportImportResponse.ExportTemplateConfiguration = newtemplate;
                    }
                }

                result.Data = exportImportResponse;
                result.Success = true;
            }
            else
            {
                string message = $"ExportImportTemplate not found";
                result.AddError(message);
            }

            return result;
        }
    }
}

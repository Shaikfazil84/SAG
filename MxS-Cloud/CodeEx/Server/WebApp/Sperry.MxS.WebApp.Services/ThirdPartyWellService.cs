using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Results;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.WebApp.Common.Services;
using Sperry.MxS.Core.Common.Helpers;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Office2010.Excel;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.WebApp.Common.Models;

namespace Sperry.MxS.WebApp.Services
{
    public class ThirdPartyWellService : IThirdPartyWellService
    {
        private IMxSDataProviderCommunicator _dataProviderCommunicator;
        private ILocalCacheService _localCacheService;

        public ThirdPartyWellService(IMxSDataProviderCommunicator dataProviderCommunicator, ILocalCacheService localCacheService)
        {
            _localCacheService = localCacheService;
            _dataProviderCommunicator = dataProviderCommunicator;
        }

        public ResultObject<List<ThirdPartyWell>> GetThirdPartyAllWells(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<ThirdPartyWell>>($"{DataProviderRouteConstants.GetThirdPartyAllWells}", accessToken);
        }

        public ResultObject<Sperry.MxS.Core.Common.Models.Ifs.ThirdPartyIfsResult> GetThirdPartyIfsResult(string accessToken, Guid wellId, Guid? runId)
        {
            string route = $"{DataProviderRouteConstants.GetThirdPartyIfsResult}?wellId={wellId}";
            if (runId.HasValue && runId.Value != Guid.Empty)
            {
                route += $"&runId={runId.Value}";
            }
            return _dataProviderCommunicator.GetServerResponse<Sperry.MxS.Core.Common.Models.Ifs.ThirdPartyIfsResult>(route, accessToken);
        }

        public ResultObject<ThirdPartyWell> GetThirdPartyWell(MxSUser loggedInUser, string accessToken, Guid wellId)
        {
            //TODO: Suhail - Need to Update this cache code.
            ResultObject<ThirdPartyWell> thirdPartyWell = new ResultObject<ThirdPartyWell>();
            CacheData cacheData = _localCacheService.GetItem<CacheData>(wellId.ToString());
            if (cacheData?.CompressedWell == default(byte[]))
            {
                thirdPartyWell = _dataProviderCommunicator.GetServerResponse<ThirdPartyWell>($"{DataProviderRouteConstants.GetThirdPartyWell}?wellId={wellId}", accessToken);
            }
            else
            {
                Well well = GZipCompression.DecompressAndDeserialize<Well>(cacheData?.CompressedWell);
                if (well.MappedAppUsers != null)
                {
                    AppUser? match = well.MappedAppUsers.FirstOrDefault(user => user.Email.ToLower().Contains(loggedInUser.Email.ToLower()));
                    if (match != null)
                    {
                        thirdPartyWell = GetThirdPartyWellTemplates(accessToken, well);
                    }
                }
            }
            return thirdPartyWell;
        }
        private ResultObject<ThirdPartyWell> GetThirdPartyWellTemplates(string accessToken, Well well)
        {
            ResultObject<ThirdPartyWell> result = new ResultObject<ThirdPartyWell>();

            if (well.ExportTemplateId != Guid.Empty && well.ImportTemplateId != Guid.Empty)
            {
                ExportImportTemplateInformation exportTemplateInformation = _dataProviderCommunicator.PostToServer<ExportImportTemplateInformation>($"{DataProviderRouteConstants.GetExportImportTemplate}", well.ExportTemplateId, accessToken).Data;
                ExportImportTemplateInformation importTemplateInformation = _dataProviderCommunicator.PostToServer<ExportImportTemplateInformation>($"{DataProviderRouteConstants.GetExportImportTemplate}", well.ImportTemplateId, accessToken).Data;

                if (exportTemplateInformation != null && importTemplateInformation != null)
                {
                    // Use helper methods to handle both legacy and new formats
                    ExportTemplateConfiguration exportTemplate = GetExportTemplateConfiguration(exportTemplateInformation);
                    ImportTemplateConfiguration importTemplate = GetImportTemplateConfiguration(importTemplateInformation);

                    ThirdPartyWell thirdPartyWell = new ThirdPartyWell(well, exportTemplate, importTemplate);
                    result.Data = thirdPartyWell;
                }
                else
                {
                    result.AddMessage("There are currently no templates assigned to the well: " + well.Name);
                    result.Data = new ThirdPartyWell(well, new ExportTemplateConfiguration(), new ImportTemplateConfiguration());
                }
            }
            else
            {
                string message = "There are currently no templates assigned to the well: " + well.Name;
                result.AddMessage(message);
                result.Data = new ThirdPartyWell(well, new ExportTemplateConfiguration(), new ImportTemplateConfiguration());
            }
            return result;
        }

        private ExportTemplateConfiguration GetExportTemplateConfiguration(ExportImportTemplateInformation templateInformation)
        {
            if (templateInformation == null)
            {
                return new ExportTemplateConfiguration();
            }

            // Try new format first (JsonData)
            if (templateInformation.JsonData != null)
            {
                try
                {
                    return GZipCompression.DecompressAndDeserialize<ExportTemplateConfiguration>(templateInformation.JsonData);
                }
                catch (Exception ex)
                {
                    // Log warning if you have access to logger
                    // _logger.LogWarning(ex, "Failed to deserialize export template from JsonData, falling back to legacy format");
                }
            }

            // Fall back to legacy format (Data)
            if (templateInformation.Data != null)
            {
                try
                {
                    var oldTemplate = templateInformation.Data.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration>();
                    return JsonConvert.DeserializeObject<ExportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));
                }
                catch (Exception ex)
                {
                    // Log error if you have access to logger
                    // _logger.LogError(ex, "Failed to deserialize export template from legacy Data format");
                }
            }

            return new ExportTemplateConfiguration();
        }

        private ImportTemplateConfiguration GetImportTemplateConfiguration(ExportImportTemplateInformation templateInformation)
        {
            if (templateInformation == null)
            {
                return new ImportTemplateConfiguration();
            }

            // Try new format first (JsonData)
            if (templateInformation.JsonData != null)
            {
                try
                {
                    return GZipCompression.DecompressAndDeserialize<ImportTemplateConfiguration>(templateInformation.JsonData);
                }
                catch (Exception ex)
                {
                    // Log warning if you have access to logger
                    // _logger.LogWarning(ex, "Failed to deserialize import template from JsonData, falling back to legacy format");
                }
            }

            // Fall back to legacy format (Data)
            if (templateInformation.Data != null)
            {
                try
                {
                    var oldTemplate = templateInformation.Data.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();
                    return JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));
                }
                catch (Exception ex)
                {
                    // Log error if you have access to logger
                    // _logger.LogError(ex, "Failed to deserialize import template from legacy Data format");
                }
            }

            return new ImportTemplateConfiguration();
        }
    }
}
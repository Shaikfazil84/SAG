using MaxSurvey.Core.Infrastructure.Models.Template;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Infrastructure.Extensions;
using Sperry.MxS.WebApp.Common.Extensions;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSExportImportTemplateService : IMxSExportImportTemplateService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MxSExportImportTemplateService(IMxSDataProviderCommunicator mxSDataProviderServiceBase, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _dataProviderCommunicator = mxSDataProviderServiceBase;
            _httpContextAccessor = httpContextAccessor;
        }

        public ResultObject DeleteExportImportTemplate(string accessToken, Guid id)
        {
            string loggedInUserEmail = EnvironmentHelper.IsRigSite() ? _httpContextAccessor.HttpContext.GetMxSUser().Email : RequestInfoHelper.GetEmailFromToken(accessToken);
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteExportImportTemplate}?networkid={loggedInUserEmail}", id, accessToken);
        }

        public ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<ExportImportTemplateInformation>($"{DataProviderRouteConstants.GetExportImportTemplate}", id, accessToken);
        }

        public ResultObject<ExportImportTemplateInformationReponse> GetExportImportTemplateFromUI(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<ExportImportTemplateInformationReponse>($"{DataProviderRouteConstants.GetExportImportTemplateFromUI}", id, accessToken);
        }

        public ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(string accessToken, MxSTemplateType templateType)
        {
            return _dataProviderCommunicator.PostToServer<List<TemplateDisplayInformation>>($"{DataProviderRouteConstants.GetExportImportTemplateDisplayInformation}", templateType, accessToken);
        }

        public ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(string accessToken, MxSTemplateType templateType)
        {
            return _dataProviderCommunicator.PostToServer<List<TemplateWellInformation>>($"{DataProviderRouteConstants.GetTemplateWellInformation}", templateType, accessToken);
        }

        public ResultObject SaveExportImportTemplate(string accessToken, ExportImportTemplateInformation templateConfiguration)
        {
            string loggedInUserEmail = EnvironmentHelper.IsRigSite() ? _httpContextAccessor.HttpContext.GetMxSUser().Email : RequestInfoHelper.GetEmailFromToken(accessToken);
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.SaveExportImportTemplate}?networkid={loggedInUserEmail}", templateConfiguration, accessToken);
        }

        public ResultObject SaveExportImportTemplateFromUI(string accessToken, ExportImportTemplateInformation templateConfiguration)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.SaveExportImportTemplateFromUI}?networkid={RequestInfoHelper.GetEmailFromToken(accessToken)}", templateConfiguration, accessToken);
        }

        public ResultObject SaveExportImportTemplateFromJson(string accessToken, ExportImportTemplateInformation templateConfiguration)
        {
            string loggedInUserEmail = EnvironmentHelper.IsRigSite() ? _httpContextAccessor.HttpContext.GetMxSUser().Email : RequestInfoHelper.GetEmailFromToken(accessToken);
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.SaveExportImportTemplateFromJson}?networkid={loggedInUserEmail}", templateConfiguration, accessToken);
        }

        public ResultObject<MaxSurvey.Core.Infrastructure.Models.Template.TemplateConfigurationBase> GetExportImportTemplateInfo(string accessToken, Guid id)
        {
            ResultObject<ExportImportTemplateInformation> exportImportTemplateInfo = _dataProviderCommunicator.PostToServer<ExportImportTemplateInformation>($"{DataProviderRouteConstants.GetExportImportTemplate}", id, accessToken);
            ResultObject<MaxSurvey.Core.Infrastructure.Models.Template.TemplateConfigurationBase> result = new ResultObject<MaxSurvey.Core.Infrastructure.Models.Template.TemplateConfigurationBase>();
            if (exportImportTemplateInfo.Success)
            {
                ExportImportTemplateInformation information = exportImportTemplateInfo.Data;
                result.Data = information.Data.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.TemplateConfigurationBase>();
            }
            return result;
        }
    }
}

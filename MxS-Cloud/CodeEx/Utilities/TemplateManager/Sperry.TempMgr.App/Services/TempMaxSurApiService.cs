using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Helpers;
using MaxSurvey.Core.Common.Model;
using Microsoft.Practices.Prism.Events;
using Newtonsoft.Json;
using RestSharp;
using Sperry.TempMgr.App.Events;
using Sperry.TempMgr.App.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.TempMgr.App.RestSharp.Serializers;
using MaxSurvey.Core.Infrastructure;
using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Admin;
using MaxSurvey.Core.Infrastructure.Models.ASA;
using MaxSurvey.Core.Infrastructure.Models.CustomerReport;
using MaxSurvey.Core.Infrastructure.Models.Odisseus;
using MaxSurvey.Core.Infrastructure.Models.Report;
using MaxSurvey.Core.Infrastructure.Models.Security;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.ObsoleteResponses;
using MaxSurvey.Core.Infrastructure.Requests;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Core.Infrastructure.Security;
using Sperry.TempMgr.App.Utilities;

namespace Sperry.TempMgr.App.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export("TempMaxOnLine", typeof(ITempMaxSurApiService))]
    public class TempMaxSurApiService : ApiServiceBase, ITempMaxSurApiService
    {
        private IApiSettingsService _apiSettingsService;
        [ImportingConstructor]
        public TempMaxSurApiService(IRestClient client,
                                   [Import("TempApiSettingsService")] IApiSettingsService apiSettingsService,
                                   IEventAggregator eventAggregator,
                                   [Import("TempMxLogger")] Lazy<IMxLogger> logger)
            : base(client, apiSettingsService, logger)
        {
            eventAggregator.GetEvent<ApiServerSettingsChangedEvent>().Subscribe(UpdateClientConnectionSettings);
            _serializer = new ApiJsonSerializer();
            _apiSettingsService = apiSettingsService;
            Console.WriteLine("TempMaxSurveyApiService()::instance created.");
        }

        public void UpdateClientConnectionSettings(ApiServerSettings apiServerSettings)
        {
            _settings = apiServerSettings;
            _client.BaseUrl = _settings.GetBaseUri();
        }

        public IAuthenticationResult Token
        {
            get { return _token; }
            set
            {
                if (value == null)
                    _token = null;
                else if (value.IsValid())
                {
                    _token = value;
                    UpdateUser();
                }
                else
                {
                    throw new ArgumentException("Not a value token");
                }
            }
        }

        private void UpdateUser()
        {
            Task.Run(() =>
            {
                var result = GetLoggedInUser();
                if (result.Success)
                {
                    Token.LoggedInUser = result.Data;
                }
            });
        }

        public ResultObject<User> GetLoggedInUser()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetUserInfo);
            return Execute<ResultObject<User>>(request);
        }

        public ResultObject DeleteExportImportTemplate(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.DeleteExportImportTemplate);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetExportImportTemplate);

            Console.WriteLine("MaxSurveyApiService::GetExportImportTemplate()::request `method::" + request.Resource);

            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject<ExportImportTemplateInformation>>(request);
        }

        public ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(TemplateType templateType)
        {
            Console.WriteLine("MaxSurveyApiService::GetTemplateWellInformation::" + templateType);
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetTemplateWellInformation);
            request.AddUrlSegment("templateType", templateType.ToString());
            return Execute<ResultObject<List<TemplateWellInformation>>>(request);
        }

        public ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(TemplateType templateType)
        {
            if (!string.IsNullOrEmpty(AppSession.SelectedServer))
            {
                var selectedServer = _apiSettingsService.SelectServer(AppSession.SelectedServer);
                UpdateClientConnectionSettings(selectedServer);

            }
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetExportImportTemplateDisplayInformation);
            request.AddUrlSegment("templateType", templateType.ToString());
            return Execute<ResultObject<List<TemplateDisplayInformation>>>(request);
        }

        public ResultObject SaveExportImportTemplate(ExportImportTemplateInformation templateConfiguration)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.SaveExportImportTemplate);
            request.AddJsonBody(templateConfiguration);
            return Execute<ResultObject>(request);
        }

        public ResultObject<string> GetVersion()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetVersion);
            return Execute<ResultObject<string>>(request);
        }


    }
}

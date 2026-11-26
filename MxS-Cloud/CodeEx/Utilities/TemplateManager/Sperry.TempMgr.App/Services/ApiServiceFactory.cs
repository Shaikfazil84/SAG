using System;
using MaxSurvey.Core.Common.Enums;
using Sperry.TempMgr.App.Interfaces.Services;
using System.ComponentModel.Composition;
using Microsoft.Practices.ServiceLocation;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;

namespace Sperry.TempMgr.App.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IApiServiceFactory))]
    public class ApiServiceFactory //: IApiServiceFactory
    {
        /*private readonly IApiSettingsService _apiSettingsService;

        [ImportingConstructor]
        public ApiServiceFactory(IApiSettingsService apiSettingsService)
        {
            _apiSettingsService = apiSettingsService;
        }

        [Import("TempOnLine")] public Lazy<IMaxSurveyApiService> OnLineApiService;

        [Import("TempOffLine")] public Lazy<IMaxSurveyApiService> OffLineApiService;

        public IMaxSurveyApiService GetApiService()
        {
            return (_apiSettingsService.CurrentMode == ApiMode.OnlineMode) ? OnLineApiService.Value : OffLineApiService.Value;
        }

        private IMaxSurveyApiService _offlineMaxSurveyApiService;
        private IMaxSurveyApiService GetOfflineMaxSurveyApiService()
        {
            if (_offlineMaxSurveyApiService == null)
            {
                _offlineMaxSurveyApiService = ServiceLocator.Current.GetInstance<IMaxSurveyApiService>("OffLine");
            }
            return _offlineMaxSurveyApiService;
        }*/
    }

    public interface IApiServiceFactory
    {
        IMaxSurveyApiService GetApiService();
    }
}

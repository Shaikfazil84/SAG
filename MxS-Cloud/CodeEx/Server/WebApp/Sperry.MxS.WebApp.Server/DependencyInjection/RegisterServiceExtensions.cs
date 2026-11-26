using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.WebApp.Services;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Infrastructure.RealtimeService;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.Core.Infrastructure.Services;
using Sperry.MxS.WebApp.Common;
using Sperry.MxS.WebApp.Common.Services;

namespace Sperry.MxS.WebApp.Server.DependencyInjection
{
    public static class RegisterServiceExtensions
    {
        public static IServiceCollection AddWebAppServices(this IServiceCollection services)
        {
            services.AddSingleton<IServerRealtimeService, ServerRealtimeService>();
            services.AddSingleton<IMxSPayloadEncryptionService, MxSPayloadEncryptionService>();

            services.AddScoped<IMxSDataProviderCommunicator, MxSDataProviderCommunicatorService>();
            services.AddScoped<IMxSProcessorCommunicator, MxSProcessorCommunicatorService>(); 
            services.AddScoped<IMxSReportingCommunicator, MxSReportingCommunicatorService>();
            services.AddScoped<IMxSCoordSysCommunicator, MxSCoordSysCommunicatorService>();
            services.AddScoped<IMxSArchiveCommunicator, MxSArchiveCommunicatorService>();
            services.AddScoped<IMxSObservatoryServiceCommunicator, MxSObservatoryServiceCommunicator>();
            services.AddScoped<IMxSQueryInsiteCommunicator, MxSQueryInsiteCommunicator>();

            services.AddScoped<IThirdPartyWellService, ThirdPartyWellService>();
            services.AddScoped<IMxSSurveyImporterService, MxSSurveyImporterService>();
            services.AddScoped<IMxSOdisseusToolCodeService, MxSOdisseusToolCodeService>();
            services.AddScoped<IMxSExportImportTemplateService, MxSExportImportTemplateService>();
            services.AddScoped<IMxSASAService, MxSASAService>();
            services.AddScoped<IMxSObservatoryNotificationService, MxSObservatoryNotificationService>();
            services.AddScoped<IMxSBGSWaypointService, MxSBGSWaypointService>();
            services.AddScoped<IMxSServerSecurityService, MxSServerSecurityService>();
            services.AddScoped<IMxSBillingReportService, MxSBillingReportService>();
            services.AddScoped<IMxSWellService, MxSWellService>();
            services.AddScoped<IMxSObservatoryService, MxSObservatoryService>();
            services.AddScoped<IMxSBGSHyperCubeService, MxSBGSHyperCubeService>();
            services.AddScoped<IMxSBackupService, MxSBackupService>();
            services.AddScoped<IMxSBgsWebsiteService, MxSBgsWebsiteService>();
            services.AddScoped<IMxSConnectionUtility, MxSConnectionUtility>();
            services.AddScoped<IMxSHealthMoniterService, MxSHealthMoniterService>();
            services.AddScoped<IMxSQueryService, MxSQueryService>();
            services.AddScoped<IMxSWebAppHealthService, MxSWebAppHealthService>();
            services.AddScoped<IAuthenticationService, WSAuthenticationService>();
            services.AddScoped<IMxSCustomerReportService, MxSCustomerReportService>();
            services.AddScoped<IMxSCoordSysService, MxSCoordSysService>();
            services.AddScoped<IMxSWorkBenchService, MxSWorkBenchService>();
            services.AddScoped<IMxSSurveyProcessorService, MxSSurveyProcessorService>();
            services.AddScoped<IMxSIfsService, MxSIfsService>();
            services.AddScoped<IMxSSagService, MxSSagService>();
            services.AddScoped<IMxSArchiveService, MxSArchiveService>();
            services.AddScoped<IMxSWellBackupService, MxSWellBackupService>();
            services.AddScoped<IMXSInsiteQueryService, MXSInsiteQueryService>();
            services.AddScoped<IMxSQueryInsiteService, MxSQueryInsiteService>();
            services.AddScoped<IMxSUserStateService, MxSUserStateService>();
            services.AddScoped<IUserAccessService, UserAccessService>();
            services.AddScoped<IWebhookService, WebhookService>();
            
            services.AddHttpContextAccessor();
            services.AddTransient<HttpClient>();
            services.AddHttpClient();
            services.AddSingleton<ILocalCacheService, LocalCacheService>();
            services.AddSingleton<IMxSJobManagerService, MxSJobManagerService>();
            
            return services;
        }
    }
}

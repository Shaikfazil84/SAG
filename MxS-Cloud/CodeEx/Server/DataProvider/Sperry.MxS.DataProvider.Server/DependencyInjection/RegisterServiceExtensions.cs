using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Infrastructure.Charts;
using Sperry.MxS.Core.Infrastructure.Charts.Interfaces;
using Sperry.MxS.Core.Infrastructure.RealtimeService;
using Sperry.MxS.Core.Repository;
using Sperry.MxS.Core.Repository.Services;
using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine;
using Sperry.MxS.DataProvider.Services;
using Sperry.MxS.DataProvider.Services.ASAService;

namespace Sperry.MxS.DataProvider.Server.DependencyInjection
{
    public static class RegisterServiceExtensions
    {
        public static IServiceCollection AddDataProviderServices(this IServiceCollection services)
        {
            services.AddScoped<IMxSWellRepository, MxSWellRepository>();
            services.AddScoped<IMxSExportImportRepository, MxSExportImportRepository>();
            services.AddScoped<IMxSAppUserRepository, MxSAppUserRepository>();
            services.AddScoped<IMxSResourceGroupRepository, MxSResourceGroupRepository>();
            services.AddScoped<IMxSAdminUserRepository, MxSAdminUserRepository>();
            services.AddScoped<IMxsMxSAuthUserRepository, MxsMxSAuthUserRepository>();
            services.AddScoped<IMxSAppUserService, MxSAppUserService>();
            services.AddScoped<IMxSWellService, MxSWellService>();
            services.AddScoped<IMxSASAService, MxSASAService>();
            services.AddScoped<IMxSAppUserService, MxSAppUserService>();
            services.AddScoped<IMxSBgsHyperCubeService, MxSBgsHyperCubeService>();
            services.AddScoped<IMxSBGSWaypointService, MxSBGSWaypointService>();
            services.AddScoped<IMxSBgsWebsiteService, MxSBgsWebsiteService>();
            services.AddScoped<IMxSBillingReportService, MxSBillingReportService>();
            services.AddScoped<IMxSExportImportTemplateService, MxSExportImportTemplateService>();
            services.AddScoped<IMxSObservatoryService, MxSObservatoryService>();
            services.AddScoped<IMxSWaitObservatoryCorrectedSurveyRepository, MxSWaitObservatoryCorrectedSurveyRepository>();
            services.AddScoped<IMxSOdisseusToolCodeService, MxSOdisseusToolCodeService>();
            services.AddScoped<IMxSOdisseusRepository, MxSOdisseusRepository>();
            services.AddScoped<IMxSServerConfigurationRepository, MxSServerConfigurationRepository>();
            services.AddScoped<IMxSServerConfigurationService, MxSServerConfigurationService>();
            services.AddScoped<IMxSObservatoryRepository, MxSObservatoryRepository>();
            services.AddScoped<IMxSBgsWebsiteRepository, MxSBgsWebsiteRepository>();
            services.AddScoped<IMxSBillingReportRepository, MxSBillingReportRepository>();
            services.AddScoped<IMxSExportImportRepository, MxSExportImportRepository>();
            services.AddScoped<IMxSBGSWaypointRepository, MxSBGSWaypointRepository>();
            services.AddScoped<IMxSBGSHypercubeRepository, MxSBGSHypercubeRepository>();
            services.AddScoped<IMxSAuditLogRepository, MxSAuditLogRepository>();
            services.AddScoped<IMxSASARepository, MxSASARepository>();
            services.AddScoped<IMxSAuditService, MxSAuditService>();
            services.AddSingleton<IMxSClientRealtimeservice, MxSClientRealtimeservice>();
            services.AddScoped<IMxSAsaRuleEngineProvider, AsaRuleEngineProvider>();
            services.AddScoped<IMxSRulesEngineSessionManagerProvider, RulesEngineSessionManagerProvider>();
            services.AddScoped<IMxSHealthService, MxSHealthService>();
            services.AddScoped<IMxSHealthRepository, MxSHealthRepository>();
            services.AddScoped<IMxSCustomerReportService, MxSCustomerReportService>();
            services.AddScoped<IMxSCustomerReportRepository, MxSCustomerReportRepository>();
            services.AddScoped<IMxSChartService, MxSChartService>();
            services.AddScoped<IMxSCoordSysService, MxSCoordSysService>();
            services.AddScoped<IMxSCoordSysRepository, MxSCoordSysRepository>();
            services.AddScoped<IMxSWellBackupRepository, MxSWellBackupRepository>();
            services.AddScoped<IMxSWellBackupService, MxSWellBackupService>();
            services.AddScoped<IMxSUserStateRepository, MxSUserStateRepository>();
            services.AddScoped<IMxSUserStateService, MxSUserStateService>();
            services.AddScoped<IMxSIfsRepository, MxSIfsRepository>();
            services.AddScoped<IMxSIfsService, MxSIfsService>();
            services.AddScoped<IMxSSagRepository, MxSSagRepository>();
            services.AddScoped<IMxSSagService, MxSSagService>();
            services.AddScoped<IMxSWebhookRepository, MxSWebhookRepository>();
            services.AddScoped<IMxSWebhookConfigService, MxSWebhookConfigService>();
            services.AddScoped<ProxyInfo>();
            services.AddHostedService<WellBackupCleanupService>();
            services.AddHttpContextAccessor();
            return services;
        }
    }
}

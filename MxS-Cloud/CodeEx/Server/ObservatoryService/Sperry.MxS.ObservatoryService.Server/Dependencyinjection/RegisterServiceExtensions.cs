using MaxSurvey.Core.ASA;
using MaxSurvey.Core.SurveyProcessor;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Models.Units;
using Sperry.MxS.Core.Common.TemplatesManager;
using Sperry.MxS.Core.Infrastructure.Charts;
using Sperry.MxS.Core.Infrastructure.Charts.Interfaces;
using Sperry.MxS.Core.Infrastructure.RealtimeService;
using Sperry.MxS.Core.Infrastructure.Services;
using Sperry.MxS.Core.Repository;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using Sperry.MxS.ObservatoryService.Common.Models;
using Sperry.MxS.ObservatoryService.Services;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Processor.RulesEngine.SessionManager;
using Sperry.MxS.Processor.Services;
using Sperry.MxS.Processor.Services.Helpers;
using MxSHealthService = Sperry.MxS.ObservatoryService.Services.MxSHealthService;

namespace Sperry.MxS.ObservatoryService.Server.Dependencyinjection
{
    public static class RegisterServiceExtensions
    {
        public static IServiceCollection AddObservatoryServices(this IServiceCollection services)
        {
            services.AddScoped<IMxSBGSWaypointServerService, BGSWaypointService>();
            services.AddScoped<IMxSServerObservatoryService, Observatoryservice>();
            services.AddScoped<IMxSBgsWebsiteService, BgsWebsiteService>();
            services.AddScoped<IMxSWaitObservatoryProcessor, WaitObservatoryProcessor>();
            services.AddScoped<IMxSDataProcessor, DataProcessor>();
            services.AddScoped<IMxSBgsWebsiteRepository, MxSBgsWebsiteRepository>();
            services.AddScoped<IMxSObservatoryRepository, MxSObservatoryRepository>();
            services.AddScoped<IMxSWellService,MxSWellService>();
            services.AddScoped<IMxSWellRepository, MxSWellRepository>();
            services.AddScoped<IMxSAppUserService, MxSAppUserService>();
            services.AddScoped<IMxSAppUserRepository, MxSAppUserRepository>();
            services.AddScoped<IMxSResourceGroupRepository, MxSResourceGroupRepository>();
            services.AddScoped<IMxSWaitObservatoryCorrectedSurveyRepository, MxSWaitObservatoryCorrectedSurveyRepository>();            
            services.AddSingleton<IMxSProcessorTokenService, MxSProcessorTokenService>();
            services.AddScoped<ISurveyProcessorService, SurveyProcessorService>();
            services.AddScoped<IAsaRuleEngineProvider, AsaRuleEngineProvider>();
            services.AddScoped<IRulesEngineSessionManagerProvider, RulesEngineSessionManagerProvider>();
            services.AddSingleton<IMxSClientRealtimeservice,MxSClientRealtimeservice>();
            services.AddScoped<IMxSChartService, MxSChartService>();
            services.AddScoped<MaxSurveyServerObservatoryService>();
            services.AddScoped<IMxSExportImportRepository, MxSExportImportRepository>();
            services.AddScoped<IMxSWebAppCommunicator, MxSWebAppCommunicatorService>();
            services.AddScoped<IMxSCoordSysCommunicator, MxSCoordSysCommunicatorService>();
            services.AddScoped<IMxSHealthRepository, MxSHealthRepository>();
            services.AddScoped<IMxSHealthService, MxSHealthService>();
            services.AddScoped<IMxSServerExcelImportService, MxSServerExcelImportService>();
            services.AddScoped<IMxSImportTemplateDataFormatter, MxSImportTemplateDataFormatter>();
            services.AddScoped<IMxSWaitObservatoryProcessor, WaitObservatoryProcessor>();
            services.AddScoped<IMxSPreviewHelperService, PreviewHelperService>();
            services.AddScoped<IMxSUnitSystem, UnitSystem>();
            services.AddScoped<IMxSMapInformation, MxSMapInformation>();
            services.AddScoped<IMxSTemplatePreviewVerification, TemplatePreviewVerifcationService>();
            services.AddScoped<HttpClient>();
            services.AddScoped<ICloudObservatoryService,CloudObservatoryService>();
            services.AddHttpContextAccessor();

            return services;
        }
    }
}

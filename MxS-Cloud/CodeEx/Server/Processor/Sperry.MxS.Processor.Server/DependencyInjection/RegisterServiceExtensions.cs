using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Repository;
using Sperry.MxS.Processor.Services;
using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
using Sperry.MxS.Core.Common.TemplatesManager;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Core.Common.Models.Units;
using Sperry.MxS.Core.Common.Models.Template;
using MaxSurvey.Core.SurveyProcessor;
using Sperry.MxS.Processor.ASA.Interfaces;
using MaxSurvey.Core.ASA;
using Sperry.MxS.Processor.RulesEngine.SessionManager;
using Sperry.MxS.Core.Infrastructure.Services;
using Sperry.MxS.Core.Infrastructure.RealtimeService;
using Sperry.MxS.Core.Infrastructure.Charts.Interfaces;
using Sperry.MxS.Core.Infrastructure.Charts;
using Sperry.MxS.Processor.WorkBench.Services;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using Sperry.MxS.Processor.WorkBench.Models;
using Sperry.MxS.Processor.ASA;

namespace Sperry.MxS.Processor.Server.DependencyInjection
{
    public static class RegisterServiceExtensions
    {
        public static IServiceCollection AddProcessorServices(this IServiceCollection services)
        {
            services.AddSingleton<IMxSClientRealtimeservice, MxSClientRealtimeservice>();
            services.AddSingleton<IMxSProcessorTokenService, MxSProcessorTokenService>();
            services.AddScoped<IMxSWebAppCommunicator, MxSWebAppCommunicatorService>();
            services.AddScoped<IMxSCoordSysCommunicator, MxSCoordSysCommunicatorService>();
            services.AddScoped<IMxSDataProviderCommunicator, MxSDataProviderCommunicatorService>();
            services.AddScoped<IMxSWellRepository, MxSWellRepository>();
            services.AddScoped<IMxSSurveyImporterService, MxSSurveyImporterService>();
            services.AddScoped<IMxSExportImportRepository, MxSExportImportRepository>();
            services.AddScoped<IMxSServerExcelImportService, MxSServerExcelImportService>();
            services.AddScoped<IMxSImportTemplateDataFormatter, MxSImportTemplateDataFormatter>();
            services.AddScoped<IMxSPreviewHelperService, PreviewHelperService>();
            services.AddScoped<IMxSUnitSystem, UnitSystem>();
            services.AddScoped<IMxSTemplatePreviewVerification, TemplatePreviewVerifcationService>();
            services.AddScoped<IMxSMapInformation, MxSMapInformation>();
            services.AddScoped<IMxSWellProcessorService, MxSWellProcessorService>();
            services.AddScoped<ISurveyProcessorService, SurveyProcessorService>();
            services.AddScoped<IAsaRuleEngineProvider, AsaRuleEngineProvider>();
            services.AddScoped<IRulesEngineSessionManagerProvider, RulesEngineSessionManagerProvider>();
            services.AddScoped<IMxSHealthService, MxSHealthService>();
            services.AddScoped<IMxSHealthRepository, MxSHealthRepository>();
            services.AddScoped<IMxSAppUserRepository, MxSAppUserRepository>();
            services.AddScoped<IMxSResourceGroupRepository, MxSResourceGroupRepository>();
            services.AddScoped<IMxSObservatoryRepository, MxSObservatoryRepository>();
            services.AddScoped<IMxSWaitObservatoryCorrectedSurveyRepository, MxSWaitObservatoryCorrectedSurveyRepository>();
            services.AddScoped<IMxSChartService, MxSChartService>();
            services.AddScoped<IMxSWorkBenchService, MxSWorkBenchService>();
            services.AddScoped<IWorkBenchIcarusProcessor, WorkBenchIcarusProcessor>();
            services.AddScoped<IWorkBenchSetting, WorkBenchSettingBase>();
            services.AddScoped<IWorkBenchCazandraProcessor, WorkBenchCazandraProcessor>();
            services.AddScoped<IWorkBenchAziErrorProcessor, WorkBenchAziErrorProcessor>();
            services.AddScoped<ISurveyProcessorService, SurveyProcessorService>();
            services.AddScoped<IASAParameter, ASAParameter>();
            services.AddScoped<IMxSWebAppCommunicator, MxSWebAppCommunicatorService>();
            services.AddScoped<IMxSASAHelperService, MxSASAHelperService>();
            services.AddScoped<IASAEngine, ASAEngine>();
            // Cloud observatory service for RigSite environment to fetch observatory data from cloud
            services.AddScoped<ICloudObservatoryService, CloudObservatoryService>();
            services.AddScoped<IIfsIncOnlyProcessor, IfsIncOnlyProcessor>();
            services.AddScoped<IIfsIncAziProcessor, IfsIncAziProcessor>();
            services.AddScoped<IMxSIfsProcessorService, MxSIfsProcessorService>();
            services.AddTransient<HttpClient>();
            services.AddHttpContextAccessor();
            return services;
        }
    }
}

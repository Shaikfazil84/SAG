
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Infrastructure.Services;
using Sperry.MxS.Core.Repository;
using Sperry.MxS.Archive.Common.Interfaces;
using Sperry.MxS.Archive.Services;
using Sperry.MxS.Core.Infrastructure.RealtimeService;

namespace Sperry.MxS.Archive.Server.DependencyInjection
{
    public static class RegisterServiceExtensions
    {
        public static IServiceCollection AddObservatoryServices(this IServiceCollection services)
        {
            services.AddScoped<IMxSArchivingTargetObsRepository, MxSArchivingTargetObsRepository>();
            services.AddScoped<IMxSArchivingSourceObsRepository, MxSArchivingSourceObsRepository>();
            services.AddScoped<IMxSDataMigrationProcessor, DataMigrationProcessor>();
            services.AddScoped<IMxSSourceObservatoryService, SourceObservatoryService>();
            services.AddScoped<IMxSTargetObservatoryService, TargetObservatoryService>();
            services.AddScoped<IMxSArchiveService, MxSArchiveService>();
            services.AddScoped<IMxSWebAppCommunicator, MxSWebAppCommunicatorService>();
            services.AddScoped<ISourceWellService,SourceWellService>();
            services.AddScoped<ITargetWellService, TargetWellService>();
            services.AddScoped<IMxSArchivingSourceWellRepository, MxSArchivingSourceWellRepository>();
            services.AddScoped<IMxSArchivingTargetWellRepository, MxSArchivingTargetWellRepository>();
            services.AddScoped<DataMigrationObservatoryService>();
            services.AddScoped<IMxSHealthRepository, MxSHealthRepository>();
            services.AddScoped<IMxSHealthService, MxSHealthService>();
            services.AddScoped<IMxSWellRepository, MxSWellRepository>();
            services.AddScoped<IMxSResourceGroupRepository, MxSResourceGroupRepository>();
            services.AddScoped<IMxSAppUserRepository, MxSAppUserRepository>();
            services.AddScoped<IMxSClientRealtimeservice, MxSClientRealtimeservice>();
            services.AddScoped<IMxSExportImportRepository, MxSExportImportRepository>();
            services.AddScoped<HttpClient>();
            services.AddHttpContextAccessor();

            return services;
        }
    }
}

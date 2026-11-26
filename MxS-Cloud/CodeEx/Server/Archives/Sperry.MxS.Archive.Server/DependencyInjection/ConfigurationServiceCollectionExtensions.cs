using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;

namespace Sperry.MxS.Archive.Server.DependencyInjection
{
    public static class ConfigurationServiceCollectionExtensions
    {
        public static IServiceCollection AddObservatoryServiceConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<MxSWebAppCommunicationInfo>(config.GetSection("WebApp"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSWebAppCommunicationInfo>>().Value);

            services.Configure<MxSDatabaseConnectionInfo>(config.GetSection("Database"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSDatabaseConnectionInfo>>().Value);

            services.Configure<MxSArchiveDBConnectionInfo>(config.GetSection("ArchiveDBSettings"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSArchiveDBConnectionInfo>>().Value);

            services.Configure<MxSServerInfo>(config.GetSection("MxSWebAppServer:MxSServerInfo"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSServerInfo>>().Value);

            return services;
        }
    }
}

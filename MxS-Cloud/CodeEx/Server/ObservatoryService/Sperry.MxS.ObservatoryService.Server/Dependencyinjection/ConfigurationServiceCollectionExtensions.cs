using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Okta;
using Sperry.MxS.ObservatoryService.Common.Models;

namespace Sperry.MxS.ObservatoryService.Server.Dependencyinjection
{
    public static class ConfigurationServiceCollectionExtensions
    {
        public static IServiceCollection AddObservatoryServiceConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<MxSWebAppCommunicationInfo>(config.GetSection("WebApp"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSWebAppCommunicationInfo>>().Value);

            services.Configure<MxSCoordSysCommunicationInfo>(config.GetSection("CoordSys"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSCoordSysCommunicationInfo>>().Value);

            services.Configure<MxSCloudWebAppCommunicationInfo>(config.GetSection("CloudWebApp"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSCloudWebAppCommunicationInfo>>().Value);

            services.Configure<MxSDatabaseConnectionInfo>(config.GetSection("Database"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSDatabaseConnectionInfo>>().Value);

            services.Configure<AppSettings>(config.GetSection("appSettings"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<AppSettings>>().Value);
            
            services.Configure<MxSServerInfo>(config.GetSection("MxSWebAppServer:MxSServerInfo"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSServerInfo>>().Value);

            services.Configure<MxSArchiveDBConnectionInfo>(config.GetSection("ArchiveDBSettings"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSArchiveDBConnectionInfo>>().Value);

            services.Configure<ClientCredentials>(config.GetSection("ClientCredentials"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<ClientCredentials>>().Value);

            return services;
        }
    }
}

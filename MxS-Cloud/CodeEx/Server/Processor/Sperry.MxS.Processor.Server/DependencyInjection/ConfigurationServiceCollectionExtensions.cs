using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Okta;

namespace Sperry.MxS.Processor.Server.DependencyInjection
{
    public static class ConfigurationServiceCollectionExtensions
    {
        public static IServiceCollection AddProcessorConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<MxSDataProviderCommunicationInfo>(config.GetSection("DataProvider"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSDataProviderCommunicationInfo>>().Value);

            services.Configure<MxSWebAppCommunicationInfo>(config.GetSection("WebApp"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSWebAppCommunicationInfo>>().Value);

            services.Configure<MxSCoordSysCommunicationInfo>(config.GetSection("CoordSys"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSCoordSysCommunicationInfo>>().Value);

            services.Configure<MxSDatabaseConnectionInfo>(config.GetSection("Database"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSDatabaseConnectionInfo>>().Value);

            services.Configure<MxSArchiveDBConnectionInfo>(config.GetSection("ArchiveDBSettings"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSArchiveDBConnectionInfo>>().Value);

            services.Configure<MxSServerInfo>(config.GetSection("MxSWebAppServer:MxSServerInfo"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSServerInfo>>().Value);

            // CloudWebApp configuration - used only in RigSite environment to fetch observatory data from cloud
            services.Configure<MxSCloudWebAppCommunicationInfo>(config.GetSection("CloudWebApp"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSCloudWebAppCommunicationInfo>>().Value);

            // CloudClientCredentials - used only in RigSite environment for cloud API authentication
            services.Configure<ClientCredentials>(config.GetSection("ClientCredentials"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<ClientCredentials>>().Value);

            return services;
        }
    }
}

using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Okta;

namespace Sperry.MxS.DataProvider.Server.DependencyInjection
{
    public static class ConfigurationServiceCollectionExtensions
    {
        public static IServiceCollection AddDataProviderConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<MxSDatabaseConnectionInfo>(config.GetSection("Database"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSDatabaseConnectionInfo>>().Value);

            services.Configure<MxSServerInfo>(config.GetSection("MxSWebAppServer:MxSServerInfo"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSServerInfo>>().Value);

            services.Configure<MxSArchiveDBConnectionInfo>(config.GetSection("ArchiveDBSettings"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSArchiveDBConnectionInfo>>().Value);

            services.Configure<OktaGroupConfig>(config.GetSection("OktaGroupConfig"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<OktaGroupConfig>>().Value);

            return services;
        }
    }
}

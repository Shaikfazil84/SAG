using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Okta;

namespace Sperry.MxS.WebApp.Server.DependencyInjection
{
    public static class ConfigurationServiceCollectionExtensions
    {
        public static IServiceCollection AddWebAppConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<MxSDataProviderCommunicationInfo>(config.GetSection("DataProvider"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSDataProviderCommunicationInfo>>().Value);

            services.Configure<MxSProcessorCommunicationInfo>(config.GetSection("Processor"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSProcessorCommunicationInfo>>().Value);

            services.Configure<MxSReportingCommunicationInfo>(config.GetSection("Reporting"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSReportingCommunicationInfo>>().Value);

            services.Configure<MxSCoordSysCommunicationInfo>(config.GetSection("CoordSys"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSCoordSysCommunicationInfo>>().Value);

            services.Configure<MxSArchiveCommunicationInfo>(config.GetSection("Archive"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSArchiveCommunicationInfo>>().Value);

            services.Configure<MxSObservatoryServiceCommunicationInfo>(config.GetSection("ObservatoryService"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSObservatoryServiceCommunicationInfo>>().Value);

            services.Configure<MxSQueryInsiteCommunicationInfo>(config.GetSection("QueryInsiteService"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSQueryInsiteCommunicationInfo>>().Value);

            services.Configure<MxSServerInfo>(config.GetSection("MxSWebAppServer:MxSServerInfo"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSServerInfo>>().Value);

            services.Configure<OktaGroupConfig>(config.GetSection("OktaGroupConfig"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<OktaGroupConfig>>().Value);

            services.Configure<PayloadEncryptionOptions>(config.GetSection("PayloadEncryption"));

            return services;
        }
    }
}

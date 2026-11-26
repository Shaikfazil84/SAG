using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Sperry.MxS.CoordSys.Common.Models.Comms;

namespace Sperry.MxS.CoordSys.Server.DependencyInjection
{
    public static class ConfigurationServiceCollectionExtensions
    {
        public static IServiceCollection AddCoordSysConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<MxSDataProviderCommunicationInfo>(config.GetSection("DataProvider"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSDataProviderCommunicationInfo>>().Value);

            return services;
        }
    }
}

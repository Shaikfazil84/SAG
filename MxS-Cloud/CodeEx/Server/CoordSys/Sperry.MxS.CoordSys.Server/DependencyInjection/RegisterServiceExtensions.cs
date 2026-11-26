using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Sperry.MxS.CoordSys.Common.Interfaces.IServiceManager;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Utilities;
using Sperry.MxS.CoordSys.Service;
using System.Net.Http;
using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.Common.Interfaces.Services;

namespace Sperry.MxS.CoordSys.Server.DependencyInjection
{
    public static class RegisterServiceExtensions
    {
        public static IServiceCollection AddCoorSysServices(this IServiceCollection services)
        {
            services.AddScoped<IMxsCoordSysService, MxSCoordSysService>();
            services.AddScoped<IMxSCoordService, MxSCoordService>();
            services.AddScoped<IMxSWellService, MxSWellService>();
            services.AddScoped<IMxSMagneticModelService, MxSMagneticModelService>();
            services.AddScoped<IMxSDataProviderCommunicator, MxSDataProviderCommunicatorService>();
            services.AddScoped<IMxSHealthService, MxSHealthService>();
            services.AddScoped<HttpClient>();
            return services;
        }
    }
}

using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;
using Sperry.SurveyCombiner.ADI.Processor.DataReader;
using Sperry.SurveyCombiner.ADI.Processor.Services;
using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Helpers;
using Sperry.SurveyCombiner.Core.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models.Configuration;
using Sperry.SurveyCombiner.Core.Common.Services;

namespace Sperry.SurveyCombiner.ADI.Processor.Server
{
    public class Startup
    {
        private static IConfiguration Configuration { get; } = new ConfigurationBuilder()
             .SetBasePath(Directory.GetCurrentDirectory())
             .AddJsonFile(EnvironmentHelper.GetConfigFileName(), optional: true)
             .AddEnvironmentVariables()
             .Build();

        public void ConfigureServices(IServiceCollection services)
        {
            ApplicationConfiguration configuration = Configuration.Get<ApplicationConfiguration>();
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddScoped<IJobManagerService, JobManagerService>();
            services.AddScoped<IServerCommunicator, ServerCommunicator>();
            services.AddScoped<IHealthService, HealthService>();
            services.AddScoped<IAdiDataProvider, AdiDataProvider>();
            services.AddSingleton<IAdiDBConnection, AdiDBConnection>();
            services.AddSingleton<IAdiUnitStateManager, AdiUnitStateManager>();
            services.AddSingleton<IAdiUnitConverter, AdiUnitConverter>();
            services.AddSingleton(configuration);
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            app.UseExceptionHandler(RouteMapConstants.ErrorControllerRoute);
            app.UseCors(SurveyCombinerConstants.CorsPolicyName);
            app.UseMvcWithDefaultRoute();
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseMvc();
        }
       
    }
}


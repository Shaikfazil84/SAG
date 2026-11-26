using Microsoft.ApplicationInsights.AspNetCore.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Interfaces.IServiceManager;
using Sperry.MxS.CoordSys.Common.Models.Comms;
using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.Server.DependencyInjection;
using Sperry.MxS.CoordSys.Service;
using System.Net.Http;

namespace Sperry.MxS.CoordSys.Server
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddApplicationInsightsTelemetry(new ApplicationInsightsServiceOptions()
            {
                ConnectionString = Configuration["ApplicationInsights:ConnectionString"]
            });
            var data = Configuration["ApplicationInsights:ConnectionString"];
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddCoordSysConfiguration(Configuration);
            services.AddCoorSysServices();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
                var magneticModelService = serviceProvider.GetRequiredService<IMxSMagneticModelService>();
                magneticModelService.GenerateMagneticModelFiles();
            }

            app.UseMvc();
        }
    }
}

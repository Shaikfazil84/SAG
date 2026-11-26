using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sperry.Survey.QC.Witsml.Services;
using Sperry.Survey.QC.Witsml.DataProvider;
using Sperry.Survey.QC.Witsml.DataProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Services;
using Sperry.Survey.QC.WITSML.Services;
using System.Data.SqlClient;

namespace Sperry.Survey.QC.Witsml.Server
{
    public class Startup
    {
        private const string CorsPolicyName = "CorsPolicy";
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(options => //  The same cors policy is used in the MaxActivity poject
            {
                options.AddPolicy(CorsPolicyName, builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Sperry.Survey.QC.Witsml.Server",
                    Version = "v1"
                });
            });
            ApplicationConfiguration configuration = Configuration.Get<ApplicationConfiguration>();
            configuration.IsSimulation = Program.IsSimulation;
            if (!string.IsNullOrEmpty(configuration.ConnectionString))
            {
                var connBuilder = new SqlConnectionStringBuilder(configuration.ConnectionString);
                var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
                if (!string.IsNullOrEmpty(dbPassword))
                    connBuilder.Password = dbPassword;
                configuration.ConnectionString = connBuilder.ConnectionString;
            }
            services.AddSingleton(configuration);
            services.AddTransient<IWitsmlModelTranslator, WitsmlModelTranslator>();
            services.AddSingleton<IWitsmlConnectionInfoManager, WitsmlConnectionInfoManager>();
            services.AddSingleton<IProcessPayloadStateManager, ProcessPayloadStateManager>();
            services.AddSingleton<IJobManagerService, JobManagerService>();
            services.AddTransient<IServerCommunicator, ServerCommunicator>();
            services.AddTransient<ISurveyQCWitsmlHealthService, SurveyQCWitsmlHealthService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            app.UseCors(CorsPolicyName);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("http://localhost:54502/swagger/v1/swagger.json", "");
                c.RoutePrefix = "swagger";
            });
            app.UseMvc();
        }
    }
}

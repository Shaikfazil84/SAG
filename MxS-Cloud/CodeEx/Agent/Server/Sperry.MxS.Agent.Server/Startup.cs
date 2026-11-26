using MaxSurvey.Agent.AdiDataProvider;
using MaxSurvey.Agent.Common.BroadcastHub;
using MaxSurvey.Agent.Common.Configuration;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Comms;
using MaxSurvey.Agent.Common.Services;
using MaxSurvey.Agent.Infrastructure.Helpers;
using MaxSurvey.Agent.Services;
using MaxSurvey.Agent.Services.RealtimeService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Practices.Prism.Events;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sperry.MxS.Agent.Server
{
    public class Startup
    {
        private const string CorsPolicyName = "CorsPolicy";
        private const string OktaPKCESchemeName = "OktaPKCEJwtToken";

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(OktaPKCESchemeName, options =>
            {
                options.Audience = Configuration["AngularClient:PKCEScheme:Audience"];
                options.Authority = Configuration["AngularClient:PKCEScheme:Authority"];
            });

            services.AddCors(options => //  The same cors policy is used in the MaxActivity poject
            {
                options.AddPolicy(CorsPolicyName, builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });
            services.AddSignalR(s => s.EnableDetailedErrors = true);
            RegisterServicesInContainers(services);
            services.AddMvc(option => option.EnableEndpointRouting = false);
            AppTrackerConfiguration.AppTrackerOktaCredentials = Configuration.GetSection("AppTrackerAuthCredentials").Get<AppTrackerOktaConfiguration>();
        }

        private void RegisterServicesInContainers(IServiceCollection services)
        {
            //services.Configure<MxSWebAppCommunicationInfo>(Configuration.GetSection("WebApp"));
            //services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSWebAppCommunicationInfo>>().Value);


            services.Configure<List<ServerDetails>>(Configuration.GetSection("ServerDetails"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<List<ServerDetails>>>().Value);

            //services.Configure<MaxSurvey.Agent.Common.Models.MxSServerInfo>(Configuration.GetSection("MxSAgentAppServer:MxSServerInfo"));
            //services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MaxSurvey.Agent.Common.Models.MxSServerInfo>>().Value);


            services.AddSingleton<IDatabaseServerMonitor, AdiServerMonitor>();
            services.AddSingleton<IEventAggregator, EventAggregator>();
            services.AddSingleton<ISendService, SendService>();
            services.AddSingleton<ISurveyDataSchemaProvider, SurveyDataSchemaProvider>();
            services.AddSingleton<IWellMonitor, AdiWellMonitor>();
            services.AddSingleton<IUserSettings, UserSettingsService>();
            services.AddSingleton<IAudioPlayer, AudioPlayer>();
            services.AddSingleton<IMxSWebAppCommunicator, MxSWebAppCommunicatorService>();
            services.AddSingleton<IPersistent, PersistentHelper>();
            services.AddSingleton<IRigTimeProvider, RigTimeProvider>();
            services.AddSingleton<IMaxSurveySoundPlayer, MaxSurveySoundPlayer>();
            services.AddSingleton<IApiSettingsService, ApiSettingsService>();
            services.AddSingleton<MaxSurvey.Agent.Common.Interfaces.IConfigurationProvider, MaxSurvey.Agent.Common.Configuration.ConfigurationProvider>();
            services.AddSingleton<HttpClient>();
            services.AddSingleton<IReceiveService, ReceiveService>();
            services.AddSingleton<IEventChangehandlers, WellDataEventManager>();
            // services.AddSingleton<IConnectionStatusService, ConnectionStatusService>();
            services.AddSingleton<IMxSClientRealtimeservice, MxSClientRealtimeservice>();
            services.AddSingleton<ActiveWellRun>();
            services.AddSingleton<MxSWebAppCommunicationInfo>();
            services.AddSingleton<MxSServerInfo>();
            services.AddScoped<IMxSHealthService, MxSHealthService>();
            services.AddSingleton<IServerRealtimeService, ServerRealtimeService>();
            services.AddSingleton<IMxSServerInfo, MaxSurvey.Agent.Services.MxSWebServerInfo>();
            services.AddSingleton<IRestClient, RestClient>();
            services.AddSingleton<ILogService, LogService>();
            services.AddSingleton<IList<LogMessage>>(new List<LogMessage>());

            services.AddSingleton<IMemoryCleanerHelper, MemoryCleanerHelper>();
            services.AddSingleton<IIfsReceiveService, IfsReceiveService>();
            services.AddSingleton<IIfsService, IfsService>();
            services.AddSingleton<ISagInputService, SagInputService>();

            services.AddHttpContextAccessor();

            services.AddAuthorization(options =>
            {
                options.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(OktaPKCESchemeName)
                    .Build();
            });
        }
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            app.UseCors(CorsPolicyName);
            app.Use(async (context, next) =>
            {
                var disableCacheForResponse = !Regex.IsMatch(context.Request.Path.Value ?? string.Empty, @"\.(js|css|svg|png|jpg)$");
                if (disableCacheForResponse)
                {
                    context.Response.GetTypedHeaders().CacheControl =
                    new Microsoft.Net.Http.Headers.CacheControlHeaderValue()
                    {
                        NoCache = true
                    };
                }
                await next();
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();
            app.UseDefaultFiles();
            app.UseMvcWithDefaultRoute();

            app.UseAuthentication();
            // app.UseAuthorization();

            app.UseSignalR(routes =>
            {
                routes.MapHub<RealtimeServiceHub>(@"/ServerRealtimeService");
            });

            app.UseMvc();

            app.Run(async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync($"{MxSConstants.AgentFolderPath}wwwroot/index.html");
            });
        }
    }
}

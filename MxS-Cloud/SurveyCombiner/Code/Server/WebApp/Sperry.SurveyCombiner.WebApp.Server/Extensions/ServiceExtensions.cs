using Microsoft.AspNetCore.Authorization;
using Serilog;
using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models.Configuration;
using Sperry.SurveyCombiner.Core.Common.Services;
using Sperry.SurveyCombiner.WebApp.Services;
using Sperry.SurveyCombiner.WebApp.Services.Interfaces;

namespace Sperry.SurveyCombiner.WebApp.Server.Extensions
{
    public static class ServiceExtensions
    {
        public static void RegisterServices(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            ApplicationConfiguration configuration = configurationManager.Get<ApplicationConfiguration>();
            services.AddProblemDetails();

            services.AddCors(options =>
            {
                options.AddPolicy(SurveyCombinerConstants.CorsPolicyName, builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });

            services.AddAuthentication()
                .AddJwtBearer(SurveyCombinerConstants.OktaSchemeName, options =>
                {
                    options.Audience = configuration.OktaJwtTokenAuth.Audience;
                    options.Authority = configuration.OktaJwtTokenAuth.Authority;
                });

            services.AddAuthorization(options =>
            {
                options.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(SurveyCombinerConstants.OktaSchemeName)
                    .Build();
            });

            services.AddSignalR(options =>
            {
                options.EnableDetailedErrors = true;
                options.MaximumParallelInvocationsPerClient = 100;
                options.MaximumReceiveMessageSize = null;
            });

            var tempPath = Path.GetTempPath();
            string logfile = @"SurveyCombiner\Sperry.SurveyCombiner.WebApp.Server.txt";
            services.AddLogging(config =>
            {
                Log.Logger = new LoggerConfiguration()
                            .MinimumLevel.Error()
                            .WriteTo.File(Path.Combine(tempPath, logfile), rollingInterval: RollingInterval.Day)
                            .CreateLogger();
                config.AddSerilog();
            });

            services.AddScoped<IJobManagerService, JobManagerService>();
            services.AddScoped<IServerCommunicator, ServerCommunicator>();
            services.AddScoped<IHealthServiceStatus, HealthService>();
            services.AddSingleton(configuration);

            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

        }
    }
}

using Microsoft.ApplicationInsights.AspNetCore.Extensions;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.ObservatoryService.Server.Dependencyinjection;
using Sperry.MxS.ObservatoryService.Services;

namespace Sperry.MxS.ObservatoryService.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            const string CorsPolicyName = "CorsPolicy";
            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls("http://*:52330");

            builder.Host.ConfigureAppConfiguration(config =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("MAXSURVEY_ENVIRONMENT")}.json", optional: true)
                        .AddEnvironmentVariables();
            });

            if (Convert.ToBoolean(builder.Configuration["MxSWebAppServer:MxSServerInfo:IsCloudDeployment"]))
            {
                builder.Services.AddApplicationInsightsTelemetry(new ApplicationInsightsServiceOptions()
                {
                    ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"]
                });
            }

            MxSConstants.UserName = "MXSServer";

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddObservatoryServiceConfiguration(builder.Configuration);
            builder.Services.AddObservatoryServices();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(CorsPolicyName, builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });
            var app = builder.Build();
           
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors(CorsPolicyName);
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
                var ObservatoryService = serviceProvider.GetRequiredService<MaxSurveyServerObservatoryService>();
                ObservatoryService.OnStart();
            }
            app.Run();                      

        }
    }
}
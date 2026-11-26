using Microsoft.ApplicationInsights.AspNetCore.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Middleware;
using Sperry.MxS.DataProvider.Server.DependencyInjection;

namespace Sperry.MxS.DataProvider.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            const string CorsPolicyName = "CorsPolicy";
            const string OktaOldSchemeName = "OktaOldJwtToken";
            const string OktaPKCESchemeName = "OktaPKCEJwtToken";

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls("http://*:52315");
            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                serverOptions.Limits.MaxRequestBodySize = null;
            });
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


            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            });
            builder.Services.AddAuthentication()
                .AddJwtBearer(OktaOldSchemeName, options =>
                {
                    options.Audience = builder.Configuration["AngularClient:OldScheme:Audience"];
                    options.Authority = builder.Configuration["AngularClient:OldScheme:Authority"];
                })
                .AddJwtBearer(OktaPKCESchemeName, options =>
                {
                    options.Audience = builder.Configuration["AngularClient:PKCEScheme:Audience"];
                    options.Authority = builder.Configuration["AngularClient:PKCEScheme:Authority"];
                });
            // Add services to the container.
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(CorsPolicyName, builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });
            builder.Services.AddControllers().AddNewtonsoftJson();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDataProviderConfiguration(builder.Configuration);
            builder.Services.AddDataProviderServices();
            builder.Services.AddAuthorization(options =>
            {
                options.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(OktaOldSchemeName)
                    .AddAuthenticationSchemes(OktaPKCESchemeName)
                    .Build();
            });

            WebApplication? app = builder.Build();
            app.UseMiddleware<UserAuthorizationMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            if (EnvironmentHelper.IsRigSite())
            {
                using (var scope = app.Services.CreateScope())
                {
                    var wellRepository = scope.ServiceProvider.GetRequiredService<IMxSWellRepository>();
                    wellRepository.InitializeDatabase();
                }
            }

            app.UseCors(CorsPolicyName);

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
using Microsoft.ApplicationInsights.AspNetCore.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Okta.AspNetCore;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.WebApp.Server.DependencyInjection;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Sperry.MxS.Core.Common.Middleware;
using Newtonsoft.Json.Serialization;
using Sperry.MxS.WebApp.Common.BroadcastHub;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sperry.MxS.WebApp.Services;
using Sperry.MxS.Core.Common.Helpers;

namespace Sperry.MxS.WebApp.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            const string CorsPolicyName = "CorsPolicy";
            const string OktaOldSchemeName = "OktaOldJwtToken";
            const string OktaProdchemeName = "OktaProdJwtToken";

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls("http://*:52302");
            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                serverOptions.Limits.MaxRequestBodySize = null;
                serverOptions.AddServerHeader = false;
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
                    //options.Audience = builder.Configuration["AngularClient:OldScheme:Audience"];
                    options.Authority = builder.Configuration["AngularClient:OldScheme:Authority"];
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateLifetime = false,
                        ValidateAudience = false
                    };
                }).AddJwtBearer(OktaProdchemeName, options =>
                {
                    options.Authority = builder.Configuration["AngularClient:OldScheme:ProdAuthority"];
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateLifetime = false,
                        ValidateAudience = false
                    };
                });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(CorsPolicyName, builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });

            builder.Services.AddControllers(options => options.EnableEndpointRouting = false)
                .AddNewtonsoftJson(opts =>
                {
                    opts.SerializerSettings.ContractResolver = new DefaultContractResolver()
                    {
                        NamingStrategy = new PascalCaseNamingStrategy()
                    };
                });
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddWebAppConfiguration(builder.Configuration);
            builder.Services.AddWebAppServices();
            builder.Services.TryAddSingleton(sp => {
                string? appInsightURL = builder.Configuration["ApplicationInsights:AppInsightsAPIURL"];
                string? APIKey = builder.Configuration["ApplicationInsights:APIKey"];
                return new AppInsightsService(appInsightURL, APIKey);
            });

            if (builder.Configuration["DeployEnv"] == "Cloud")
            {
                builder.Services.AddSignalR(opts =>
                {
                    opts.EnableDetailedErrors = true;
                    opts.MaximumParallelInvocationsPerClient = 100;
                    opts.MaximumReceiveMessageSize = null;
                });//.AddAzureSignalR("Endpoint=https://sds-mxs-dev-scus-sgnlr-signalr.service.signalr.net;AccessKey=J9OwpkX8wMwYuuciJZTaQEaEKC0dBMTOKdNp47tzmNU=;Version=1.0;");
            }
            else if (builder.Configuration["DeployEnv"] == "Stage")
            {
                builder.Services.AddSignalR(opts =>
                {
                    opts.EnableDetailedErrors = true;
                    opts.MaximumParallelInvocationsPerClient = 100;
                    opts.MaximumReceiveMessageSize = null;
                });//.AddAzureSignalR("Endpoint=https://sds-mxs-stg-scus-sgnlr-signalr.service.signalr.net;AccessKey=vU35xhcwyZlVJC9NkKtxPkiXzTiZEsDqxX+vtIDu+Hs=;Version=1.0;");
            }
            else if (builder.Configuration["DeployEnv"] == "Prod")
            {
                builder.Services.AddSignalR(opts =>
                {
                    opts.EnableDetailedErrors = true;
                    opts.MaximumParallelInvocationsPerClient = 100;
                    opts.MaximumReceiveMessageSize = null;
                }); //.AddAzureSignalR("Endpoint=https://sds-mxs-prd-scus-sgnlr-signalr.service.signalr.net;AccessKey=kLOOrzUOsGxcA5JQf/2d29ys2TI9fq3uYFDPwkvqqsE=;Version=1.0;");
            }
            else
            {
                builder.Services.AddSignalR(opts =>
                {
                    opts.EnableDetailedErrors = true;
                    opts.MaximumParallelInvocationsPerClient = 50;
                    opts.MaximumReceiveMessageSize = null;
                });
            }

            builder.Services.AddAuthorization(options =>
            {
                options.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddAuthenticationSchemes(OktaOldSchemeName)
                    .AddAuthenticationSchemes(OktaProdchemeName)
                    .Build();
            });

            WebApplication? app = builder.Build();

            app.UseMiddleware<UserAuthorizationMiddleware>();

            app.Use(async (context, next) =>
            {
                var disableCacheForResponse = !Regex.IsMatch(context.Request.Path.Value, @"\.(js|css|svg|png|jpg)$");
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

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<SecurityHeadersMiddleware>();

            app.UseCors(CorsPolicyName);

            app.UseRouting();

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseDefaultFiles();

            app.UseStaticFiles();

            app.UseMvcWithDefaultRoute();

            app.UseMvc();

  

            if (EnvironmentHelper.IsRigSite())
            {
                Console.WriteLine("Rigsite is true in Program.cs");
                app.MapControllers().AllowAnonymous();
            }
            else
            {
                app.MapControllers();
            }

            app.MapGet("/home", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });

            app.MapGet("/login/callback", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });
            app.MapFallback(async context =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });


            app.MapHub<RealtimeServiceHub>(@"/ServerRealtimeService");

            app.Run();
        }
    }
}
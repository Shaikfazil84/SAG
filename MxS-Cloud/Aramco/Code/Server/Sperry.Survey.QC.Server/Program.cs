
using Microsoft.AspNetCore.Routing;
using Microsoft.VisualBasic;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Server.Extensions;
using Sperry.Survey.QC.Services;

namespace Sperry.Survey.QC.Server
{
    public class Program
    {
        public static bool IsSimulation { get; private set; } = false;
        public static void Main(string[] args)
        {
            foreach (var arg in args)
            {
                if (arg.StartsWith("--isSimulation=", StringComparison.OrdinalIgnoreCase))
                {
                    var value = arg.Split('=')[1];
                    if (bool.TryParse(value, out bool temp))
                        IsSimulation = temp;
                }
            }
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.ConfigureAppConfiguration(config =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory())
                         .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT_SurveyQC") ?? "Development"}.json", optional: false)
                        .AddEnvironmentVariables();
            });

            var tempPath = Path.GetTempPath();
            string logfile = @"SurveyQC\Sperry.SurveyQC.Server.txt";
            builder.Services.AddLogging(config =>
            {
                Log.Logger = new LoggerConfiguration()
                            .MinimumLevel.Error()
                            .WriteTo.File(Path.Combine(tempPath, logfile), fileSizeLimitBytes: 524288000, rollingInterval: RollingInterval.Infinite)
                            .CreateLogger();
                config.AddSerilog();
            });

            var prprotocol = builder.Configuration["protocol:Type"];
            builder.WebHost.UseUrls(prprotocol + "://*:54501");
            builder.Services.RegisterServices(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors(SurveyQCConstants.CorsPolicyName);

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseStaticFiles();

            app.UseDefaultFiles();

            app.MapControllers();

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
            app.MapGet("/", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });
            app.MapGet("/view-surveys", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });
            app.MapGet("/error-summary", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });

            app.MapHub<RealtimeServiceHub>(@"/ServerRealtimeService");

            app.Run();
        }
    }
}

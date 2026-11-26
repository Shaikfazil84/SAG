using SDS.SurveyQC.DataProvider.Domain.Constants;
using Serilog;
using System.Text.RegularExpressions;

namespace SDS.SurveyQC.DataProvider;

/// <summary>
/// Application entry point
/// </summary>
public class Program
{
    /// <summary>
    /// Main entry point of the application
    /// </summary>
    /// <param name="args">Command line arguments</param>
    public static void Main(string[] args)
    {
        // Configure Serilog for early initialization logging
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting SurveyQC Data Provider API");

            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls(SurveyQCConstants.DataProviderUrl);
            // Configure Serilog from configuration
            builder.Host.UseSerilog((context, services, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(context.Configuration)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .Enrich.WithProperty("Application", "SurveyQC-DataProvider")
                    .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName);
            });

            // Configure cascading configuration files
            builder.Configuration
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile("/etc/config/appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .AddUserSecrets<Program>(optional: true);

            // Create and configure startup
            var startup = new Startup(builder.Configuration, builder.Environment);
            startup.ConfigureServices(builder.Services);

            var app = builder.Build();
            startup.Configure(app);

            Log.Information("SurveyQC Data Provider API started successfully");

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

            app.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application start-up failed");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}

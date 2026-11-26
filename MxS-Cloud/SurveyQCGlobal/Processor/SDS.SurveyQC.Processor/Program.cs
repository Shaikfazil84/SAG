using SDS.SurveyQC.Processor.Domain.Configuration;
using Serilog;

namespace SDS.SurveyQC.Processor;

/// <summary>
/// Application entry point for the SurveyQC Processor service.
/// </summary>
public class Program
{
    /// <summary>
    /// Main entry point of the application.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    public static void Main(string[] args)
    {
        // Configure Serilog for early initialization logging
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting SurveyQC Processor API");

            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls(ProcessorConstants.ProcessorUrl);

            // Configure Serilog from configuration
            builder.Host.UseSerilog((context, services, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(context.Configuration)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .Enrich.WithProperty("Application", "SurveyQC-Processor")
                    .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName);
            });

            // Configure cascading configuration files
            builder.Configuration
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .AddUserSecrets<Program>(optional: true);

            // Create and configure startup
            var startup = new Startup(builder.Configuration, builder.Environment);
            startup.ConfigureServices(builder.Services);

            var app = builder.Build();
            startup.Configure(app);

            Log.Information("SurveyQC Processor API started successfully");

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

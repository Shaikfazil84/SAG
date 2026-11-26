using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.Composition;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.File;
using Sperry.TempMgr.App.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Client.Common.Interfaces;

namespace Sperry.TempMgr.App.Logging
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export("TempMxLogger", typeof(IMxLogger))]
    
    public class MxLogger : IMxLogger
    {
        private const string DefaultConfigFile = "ApiConfigSettings.json";

        [ImportingConstructor]
        public MxLogger()
        {
            ConfigureLogger("ApiConfigSettings.json");
        }

        /*public void ConfigureLogger(string logConfigurationFile)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(logConfigurationFile))
                {
                    Log.Logger = new LoggerConfiguration()
                        .MinimumLevel.Debug()
                        .WriteTo.File(
                            "Logs/log-.txt",
                            rollingInterval: RollingInterval.Day,
                            retainedFileCountLimit: 5,
                            restrictedToMinimumLevel: LogEventLevel.Information)
                        .CreateLogger();
                }
                else
                {
                    var configuration = new ConfigurationBuilder()
                        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                        .AddJsonFile(logConfigurationFile, optional: false, reloadOnChange: true)
                        .Build();

                    Log.Logger = new LoggerConfiguration()
                        .ReadFrom.Configuration(configuration)
                        .CreateLogger();
                }

                Log.Information("Logger initialized successfully.");
            }
            catch (Exception ex)
            {
                // Fallback to basic logger if configuration fails
                Log.Logger = new LoggerConfiguration()
                    .WriteTo.File("Logs/fallback-log.txt")
                    .CreateLogger();

                Log.Error(ex, "Failed to configure Serilog from file: {File}", logConfigurationFile);
            }
        }*/

        public void ConfigureLogger(string logConfigurationFile)
        {
            if (string.IsNullOrWhiteSpace(logConfigurationFile))
            {
                Log.Logger = new LoggerConfiguration()
                    .WriteTo.RollingFile("log-.txt", retainedFileCountLimit: 5)
                    .MinimumLevel.Information()
                    .CreateLogger();
            }
            else
            {
                var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile(logConfigurationFile, optional: false, reloadOnChange: true)
                .Build();

                Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration)
                    .CreateLogger();

            }
        }

        public void Debug(string messageTemplate) =>
            Log.Debug(messageTemplate);

        public void Debug(Exception exception, string messageTemplate) =>
            Log.Debug(exception, messageTemplate);

        public void Information(string messageTemplate) =>
            Log.Information(messageTemplate);

        public void Information(Exception exception, string messageTemplate) =>
            Log.Information(exception, messageTemplate);

        public void Warning(string messageTemplate) =>
            Log.Warning(messageTemplate);

        public void Warning(Exception exception, string messageTemplate) =>
            Log.Warning(exception, messageTemplate);

        public void Error(string messageTemplate) =>
            Log.Error(messageTemplate);

        public void Error(Exception exception, string messageTemplate) =>
            Log.Error(exception, messageTemplate);

        public void Fatal(string messageTemplate) =>
            Log.Fatal(messageTemplate);

        public void Fatal(Exception exception, string messageTemplate) =>
            Log.Fatal(exception, messageTemplate);
    }
}

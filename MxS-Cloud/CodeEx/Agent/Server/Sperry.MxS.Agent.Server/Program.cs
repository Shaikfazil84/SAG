using MaxSurvey.Agent.Common;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Infrastructure.Helpers;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Sperry.MxS.Agent.Server
{
    public class Program
    {
        private static IWebHost _hostServer;
        public static IConfiguration Configuration { get; } = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(GetConfigFileName(), optional: false)
            .AddEnvironmentVariables()
            .Build();

        private static string GetConfigFileName()
        {
            string environment = "Development";
#if !DEBUG
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT_MXSAGENT");
#endif
            return $"{MxSConstants.AgentFolderPath}appsettings.{environment}.json";
        }

        public static void Main(string[] args)
        {
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings()
            {
                TypeNameHandling = TypeNameHandling.Auto
            };

            try
            {
                //ILicenseCheckService licenseCheckService = new LicenseCheckService();
                string errorMessage = "";
                //if (licenseCheckService != null && licenseCheckService.LicenseCheck(out errorMessage))
                {
                    _hostServer = CreateWebHostBuilder(args, GetCurrentPath()).Build();
                    Log.Logger = new LoggerConfiguration()
                                .MinimumLevel.Verbose()
                                .WriteTo.Logger(c =>
                                    c.Filter.ByIncludingOnly(e => e.Exception == null)
                                        .WriteTo.File(
                                            "Sperry.MxS.Agent/Logs/AgentRollingDetail6.0.log",
                                            outputTemplate: "----------------------------------------{NewLine}{Timestamp:MM/dd/yyyy hh:mm:ss tt} {Level:u3}: {Message:lj}{NewLine}----------------------------------------{NewLine}",
                                            fileSizeLimitBytes: 5000 * 1024,
                                            rollOnFileSizeLimit: true,       
                                            retainedFileCountLimit: 5))
                                .WriteTo.Logger(c =>
                                    c.Filter.ByIncludingOnly(e => e.Exception != null)
                                        .WriteTo.File(
                                            "Sperry.MxS.Agent/Logs/AgentRolling.log6.0",
                                            outputTemplate: "----------------------------------------{NewLine}{Timestamp:MM/dd/yyyy hh:mm:ss tt} {Level:u3}: {Message:lj}{NewLine}{Exception}{NewLine}----------------------------------------{NewLine}",
                                            fileSizeLimitBytes: 5000 * 1024, 
                                            rollOnFileSizeLimit: true,     
                                            retainedFileCountLimit: 5))
                                .CreateLogger();

                    _hostServer.Run();
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, MethodNameHelper.GetMethodContextName());
            }
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args, string pathToContentRoot) =>
            WebHost.CreateDefaultBuilder(args)
                    .UseContentRoot(pathToContentRoot)
                    .UseConfiguration(Configuration)
                    .UseUrls("http://*:52335")
                    .UseStartup<Startup>();

        private static string GetCurrentPath()
        {
            return Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
        }
    }
}

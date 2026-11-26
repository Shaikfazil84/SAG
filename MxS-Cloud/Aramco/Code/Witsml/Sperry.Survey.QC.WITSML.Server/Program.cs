using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Server
{
    public class Program
    {
        public static bool IsSimulation { get; private set; } = false;

        public static IConfiguration Configuration { get; } = new ConfigurationBuilder()
             .SetBasePath(Directory.GetCurrentDirectory())
             .AddJsonFile(($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT_SurveyQC") ?? "Development"}.json"))
             .AddEnvironmentVariables()
             .Build();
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
            var tempPath = Path.GetTempPath();
            string logfile = @"WITSMLServer\Sperry.SurveyQC.WITSML.Server.txt";
            Log.Logger = new LoggerConfiguration()
           .MinimumLevel.Information()                    
           .Enrich.FromLogContext()                       
           .WriteTo.File(
               path: Path.Combine(tempPath, logfile),
               fileSizeLimitBytes: 524288000,             
               rollingInterval: RollingInterval.Infinite) 
           .CreateLogger();
            CreateWebHostBuilder(args).Build().Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
            .UseUrls("http://*:54502")
            .UseStartup<Startup>();
    }
}

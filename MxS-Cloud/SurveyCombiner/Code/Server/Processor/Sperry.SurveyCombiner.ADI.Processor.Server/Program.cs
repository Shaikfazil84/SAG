using System.IO;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog;
using Sperry.SurveyCombiner.Core.Common.Constants;

namespace Sperry.SurveyCombiner.ADI.Processor.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings()
            {
                TypeNameHandling = TypeNameHandling.Auto
            };
            CreateWebHostBuilder(args).Build().Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
           WebHost.CreateDefaultBuilder(args)
               .UseUrls(SurveyCombinerConstants.ADIProcessorUrl)
               .ConfigureLogging(logger =>
               {
                   logger.ClearProviders();
                   var tempPath = Path.GetTempPath();
                   string logfile = @"SurveyCombiner\Sperry.SurveyCombiner.ADI.Processor.Server.txt";
                   Log.Logger = new LoggerConfiguration()
                           .MinimumLevel.Information()
                           .WriteTo.File(Path.Combine(tempPath, logfile), rollingInterval: RollingInterval.Day)
                           .CreateLogger();
                   logger.AddSerilog(Log.Logger);
               })
               .UseStartup<Startup>();
    }
}

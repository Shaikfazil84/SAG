using System;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace Sperry.SurveyCombiner.Launcher
{
    internal class NLogManager
    {
        private static readonly ILogger _logger;

        static NLogManager()
        {
            var config = new LoggingConfiguration();

            var fileTarget = new FileTarget
            {
                FileName = "C:\\Logs\\SurveyCombiner\\Sperry.SurveyCombiner.Launcher--${date:format=yyyyMMdd}.log",
                Layout = "${longdate} [${level}] [${logger}] [${event-properties:EventId}] ${message}${exception:format=ToString}",
                ArchiveFileName = "C:\\Logs\\SurveyCombiner\\Sperry.SurveyCombiner.Launcher-${date:format=yyyyMMdd}.{##}.log",
                ArchiveNumbering = ArchiveNumberingMode.Sequence,
                ArchiveEvery = FileArchivePeriod.Day,
                MaxArchiveFiles = 15,
                ConcurrentWrites = true,
                KeepFileOpen = false,
                ArchiveAboveSize = 4194304
            };

            config.AddTarget("file", fileTarget);
            config.LoggingRules.Add(new LoggingRule("*", LogLevel.Debug, fileTarget));

            LogManager.Configuration = config;

            _logger = LogManager.GetCurrentClassLogger();
        }

        public static void LogDebug(string message)
        {
            _logger.Debug(message);
        }


        public static void LogFatal(string message, Exception ex)
        {
            _logger.Fatal(ex, message + " ");
        }

        public static void LogFatal(string message)
        {
            _logger.Fatal(message);
        }
    }
}

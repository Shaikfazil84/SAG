using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyMWD.Enums;
using MaxSurvey.ThirdPartyMWD.Models;

namespace MaxSurvey.ThirdPartyMWD
{
    internal class Program
    {
        private static FileSystemWatcher _watcher = new FileSystemWatcher();
        private static SurveyProcessingService _surveyProcessingService = new SurveyProcessingService();

        //The below credentials are only for test and will not work in production
        private static MxSConnectionCredentials _mxSConnectionCredentials = new MxSConnectionCredentials()
        {
            ClientSecret = "Fr-HsEwPj3V7sUCBJC_JTxgA_Zhy2UjGqOiqVdKNyfZpMlAp4IFoJ-jfKCbR5fs0",
            ClientId = "0oa1xgoipxdFNAhwb0h8",
            Scope = "default AppName",
            EnvironmentVariable = MxSEnvironmentEnum.AzureCloud //Update the enviorment as per the requirement.
        };

        static async Task Main(string[] args)
        {
            if (args.Count() > 0)
            {
                _surveyProcessingService = new SurveyProcessingService();
                try
                {
                    if (await _surveyProcessingService.Initialize(_mxSConnectionCredentials, args[0], NewWellDataHandler))
                    {
                        CreateFileWatcher(args[0]);
                        Console.WriteLine("Submitting file for processing");
                        _surveyProcessingService.ProcessFile();
                        Console.WriteLine("Successfully submitted file for processing");
                    }
                    else
                    {
                        Console.WriteLine("Failed to establish connection to server");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.WriteLine("Press any key to exit.");
            }
            else
            {
                Console.WriteLine("Please pass the file location as argument to the application");
            }
            Console.ReadKey();
        }

        private static void NewWellDataHandler(ThirdPartyWell well)
        {
            if (well != null)
            {
                Console.WriteLine($"Well change notification received for {well.WellName}");
            }
            else
            {
                Console.WriteLine($"Well change notification received but failed to get well. Please try again.");
            }
        }

        private static void CreateFileWatcher(string path)
        {
            _watcher = new FileSystemWatcher();
            _watcher.Path = Path.GetDirectoryName(path);
            _watcher.Filter = Path.GetFileName(path);
            _watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.CreationTime;
            _watcher.Changed += new FileSystemEventHandler(OnChanged);
            _watcher.Created += new FileSystemEventHandler(OnChanged);
            _watcher.EnableRaisingEvents = true;
        }

        private static void OnChanged(object source, FileSystemEventArgs e)
        {
            Console.WriteLine($"Notification for file {e.ChangeType} recevied. Triggering the processing for the file");
            _watcher.EnableRaisingEvents = false;
            _surveyProcessingService.ProcessFile();
            _watcher.EnableRaisingEvents = true;
        }
    }
}

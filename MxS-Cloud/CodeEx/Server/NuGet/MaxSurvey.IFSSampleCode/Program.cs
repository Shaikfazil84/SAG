using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyIFS.Enums;
using MaxSurvey.ThirdPartyIFS.Models;

namespace MaxSurvey.IFSSampleCode
{
    internal class Program
    {
        private static FileSystemWatcher _watcher = new FileSystemWatcher();
        private static IfsSurveyProcessingService _ifsSurveyProcessingService = new IfsSurveyProcessingService();

        //The below credentials are only for test and will not work in production
        private static MxSConnectionCredentials _mxSConnectionCredentials = new MxSConnectionCredentials()
        {
            ClientSecret = "q3TLWKtCpkZ8WxgjFzfPij3RbNodvhy2cdQFDMU4DelQkzF4izWs2xPyrN--_Nko",
            ClientId = "0oa290yx1mdwGKdfc0h8",
            Scope = "default AppName",
            EnvironmentVariable = MxSEnvironmentEnum.AzureStage //Update the enviorment as per the requirement.
        };

        static async Task Main(string[] args)
        {
            if (args.Count() > 0)
            {
                _ifsSurveyProcessingService = new IfsSurveyProcessingService();
                try
                {
                    if (await _ifsSurveyProcessingService.Initialize(_mxSConnectionCredentials, args[0], NewWellDataHandler))
                    {
                        CreateFileWatcher(args[0]);
                        Console.WriteLine("Submitting file for processing");
                        _ifsSurveyProcessingService.ProcessFile();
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
            _ifsSurveyProcessingService.ProcessFile();
            _watcher.EnableRaisingEvents = true;
        }
    }
}

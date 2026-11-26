using Sperry.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{
    public class DDEServerLauncher
    {
        private static readonly Lazy<DDEServerLauncher> _instance = new Lazy<DDEServerLauncher>(() => new DDEServerLauncher());
        private string DDE_SERVER_PATH = SperryUtils.GetInsitePath() + @"\Bin\DDEServer\Sperry.DDEWebServer.exe";
        private const string DDE_SERVER_PROCESS_NAME = "Sperry.DDEWebServer";
        private static readonly object _lock = new object();

        /// <summary>
        /// Gets the singleton instance of DDEServerLauncher
        /// </summary>
        public static DDEServerLauncher Instance => _instance.Value;

        /// <summary>
        /// Private constructor to prevent direct instantiation
        /// </summary>
        private DDEServerLauncher()
        {
        }

        /// <summary>
        /// Checks if the DDE Server is running and launches it if not
        /// </summary>
        /// <returns>True if server is running or was successfully started, false otherwise</returns>
        public bool EnsureDDEServerIsRunning()
        {
            lock (_lock)
            {
                if (IsDDEServerRunning())
                {
                    Debug.WriteLine("DDE Server is already running.");
                    return true;
                }

                return LaunchDDEServer();
            }
        }

        /// <summary>
        /// Checks if the DDE Server process is currently running
        /// </summary>
        /// <returns>True if running, false otherwise</returns>
        public bool IsDDEServerRunning()
        {
            try
            {
                Process[] processes = Process.GetProcessesByName(DDE_SERVER_PROCESS_NAME);
                return processes.Length > 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking if DDE Server is running: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Launches the DDE Server executable
        /// </summary>
        /// <returns>True if successfully started, false otherwise</returns>
        public bool LaunchDDEServer()
        {
            try
            {
                if (!File.Exists(DDE_SERVER_PATH))
                {
                    Debug.WriteLine($"DDE Server executable not found at: {DDE_SERVER_PATH}");
                    return false;
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = DDE_SERVER_PATH,
                    Arguments = "52130",
                    UseShellExecute = true,
                    //Verb = "runas",
#if DEBUG
                    WindowStyle = ProcessWindowStyle.Normal,
#else
                    WindowStyle = ProcessWindowStyle.Hidden,
#endif
                };

                Process process = Process.Start(startInfo);

                if (process != null)
                {
                    Debug.WriteLine($"DDE Server started successfully. Process ID: {process.Id}");
                    
                    // Wait a short time to ensure the process actually started
                    Thread.Sleep(2000);
                    
                    // Verify it's still running
                    if (IsDDEServerRunning())
                    {
                        return true;
                    }
                    else
                    {
                        Debug.WriteLine("DDE Server process started but is not running.");
                        return false;
                    }
                }
                else
                {
                    Debug.WriteLine("Failed to start DDE Server process.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error launching DDE Server: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Launches the DDE Server with custom path
        /// </summary>
        /// <param name="customPath">Custom path to the DDE Server executable</param>
        /// <returns>True if successfully started, false otherwise</returns>
        public bool LaunchDDEServer(string customPath)
        {
            try
            {
                if (!File.Exists(customPath))
                {
                    Debug.WriteLine($"DDE Server executable not found at: {customPath}");
                    return false;
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = customPath,
                    UseShellExecute = true,
                    //Verb = "runas",
#if DEBUG
                    WindowStyle = ProcessWindowStyle.Normal,
#else
                    WindowStyle = ProcessWindowStyle.Hidden,
#endif
                };

                Process process = Process.Start(startInfo);
                
                if (process != null)
                {
                    Debug.WriteLine($"DDE Server started successfully from {customPath}. Process ID: {process.Id}");
                    Thread.Sleep(2000);
                    return IsDDEServerRunning();
                }
                
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error launching DDE Server from custom path: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Stops the DDE Server if it's running
        /// </summary>
        /// <returns>True if successfully stopped or not running, false otherwise</returns>
        public bool StopDDEServer()
        {
            try
            {
                Process[] processes = Process.GetProcessesByName(DDE_SERVER_PROCESS_NAME);
                
                if (processes.Length == 0)
                {
                    Debug.WriteLine("DDE Server is not running.");
                    return true;
                }

                foreach (Process process in processes)
                {
                    try
                    {
                        process.Kill();
                        process.WaitForExit(5000); // Wait up to 5 seconds
                        Debug.WriteLine($"DDE Server process (ID: {process.Id}) terminated.");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error stopping DDE Server process (ID: {process.Id}): {ex.Message}");
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error stopping DDE Server: {ex.Message}");
                return false;
            }
        }
    }
}

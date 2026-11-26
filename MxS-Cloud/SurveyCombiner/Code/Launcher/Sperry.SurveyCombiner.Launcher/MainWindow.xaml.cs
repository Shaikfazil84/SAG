using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Launcher
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private NotifyIcon _notifyIcon = null;
        List<Process> _processes;
        private string _host = string.Empty;
        private const string DisplayName = "SurveyCombiner";
        private const string DebugClientPortNumber = "4200";
        private const string ReleaseClientPortNumber = "64100";
        private const string LauncherIconName = "Sperry.SurveyCombiner.Launcher.AgentIcon.ico";
        private const string ApplicationVersion = "1.0";
        private const string FeatureName = "SurveyCombiner_1_0_Version";
        private List<ServerConfiguration> _servers = new List<ServerConfiguration>();
        private const int DELAYFORSERVICECHECK = 1000 * 60 * 2; // 2 MIN
        private const int INTERVALFORSERVICECHECK = 1000 * 60 * 1; // 1 MIN
        private List<string> _processNames;

        public MainWindow()
        {
            try
            {
                NLogManager.LogDebug("Launcher started " + DateTime.Now.ToString());
                _servers = JsonConvert.DeserializeObject<List<ServerConfiguration>>(File.ReadAllText("ServersConfiguration.json"));
                InitializeComponent();
                SetupNotificationIcon();
                SetupContextMenu();
                ShutdownIfRunning();

                string errorMessage = string.Empty;
                //if (LicenseCheck(out errorMessage))
                {
                    StartServer();

                    Task.Factory.StartNew(async () =>
                    {
                        bool firstime = true;
                        await Task.Delay(DELAYFORSERVICECHECK);
                        while (true)
                        {
                            try
                            {
                                await Task.Delay(INTERVALFORSERVICECHECK);
                                if (firstime)
                                {
                                    NLogManager.LogDebug("Checking services status-");
                                    firstime = false;
                                }
                                ServiceHealthCheck();
                            }
                            catch (Exception e)
                            {
                                NLogManager.LogFatal("ServiceHealthCheck", e);
                            }
                        }
                    });
                }
               
            }
            catch (Exception e)
            {
                NLogManager.LogFatal("error", e);
                System.Windows.MessageBox.Show($"Critical error on launching application \n {e.ToString()}", "Critical error", MessageBoxButton.OK);
                System.Windows.Application.Current.Shutdown();
            }
        }

        private void SetupNotificationIcon()
        {
            _notifyIcon = new System.Windows.Forms.NotifyIcon();
            var myAssembly = System.Reflection.Assembly.GetExecutingAssembly();
            _notifyIcon.Icon = new System.Drawing.Icon(myAssembly.GetManifestResourceStream(LauncherIconName));
            _notifyIcon.Visible = true;
            _notifyIcon.BalloonTipIcon = ToolTipIcon.Info;
            _notifyIcon.Text = $"{DisplayName} is running.";
        }

        private void SetupContextMenu()
        {
            var contextMenu = new System.Windows.Forms.ContextMenu();
            var startClientMenuItem = new System.Windows.Forms.MenuItem("Start Web Client");
            startClientMenuItem.Click += new EventHandler(this.StartWebClient_Click);
            contextMenu.MenuItems.Add(startClientMenuItem);
            var exitMenuItem = new System.Windows.Forms.MenuItem("Exit and Stop Servers");
            exitMenuItem.Click += new EventHandler(this.Exit_Click);
            contextMenu.MenuItems.Add(exitMenuItem);
            _notifyIcon.ContextMenu = contextMenu;
            _notifyIcon.Click += _notifyIcon_Click;
        }

        private void ShutdownIfRunning()
        {
            if (Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location)).Count() > 1)
            {
                System.Windows.Forms.MessageBox.Show($"Another instance of this {DisplayName} is already running.");
                if (System.Windows.Application.Current != null)
                {
                    System.Windows.Application.Current.Shutdown();
                }
            }
            CloseServicesIfRunning();
        }

        private void CloseServicesIfRunning()
        {
            var _servers = JsonConvert.DeserializeObject<List<ServerConfiguration>>(File.ReadAllText("ServersConfiguration.json"));
            foreach (var _server in _servers)
            {
                try
                {
                    // CloseProcessByName(_server.ServerName);
                    var ServiceName = _server.ServerName.Trim().Replace(".exe", "").Replace("\\", "");
                    ShutdownProcessIfRunning(ServiceName);
                }
                catch (Exception e)
                {
                    NLogManager.LogFatal(e.ToString());
                }
            }
        }

        private bool ShutdownProcessIfRunning(string processName)
        {
            processName = processName.Contains(".exe") ? processName.Replace(".exe", "") : processName;
            try
            {
                Process[] processes = Process.GetProcessesByName(processName);

                foreach (var process in processes)
                {
                    if (!process.HasExited)
                    {
                        process.Kill();
                        NLogManager.LogDebug("Process with Name " + process.ProcessName + " has been shut down.");
                    }
                    else
                    {
                        NLogManager.LogDebug("Process with Name " + process.ProcessName + " is not running.");
                    }
                }

                if (Process.GetProcessesByName(processName).Count() > 1)
                {
                    System.Windows.Forms.MessageBox.Show($"Another instance of this {DisplayName} is already running.");
                    System.Windows.Application.Current.Shutdown();
                }

            }
            catch
            {
                _notifyIcon.ShowBalloonTip(3000, $"Critical Error", $"Unable to restart service {processName}, Please shutdown application and restart is again.", ToolTipIcon.Error);
                return false;
            }
            return true;
        }

        private void StartServer()
        {
            _processes = StartServers();
            _processNames = _processes.Select(p => p.ProcessName).ToList();
            _notifyIcon.ShowBalloonTip(3000, $"{DisplayName} Startup", $"{DisplayName} is running in the background.", ToolTipIcon.Info);
            int count = 5;
            Task.Run(() =>
            {
                bool serverCheck = false;
                Thread.Sleep(5000);
                foreach (ServerConfiguration server in _servers)
                {
                    do
                    {
                        serverCheck = CheckServer($"http://localhost:{server.PortNumber}", "api/v1/version");
                        if (serverCheck)
                        {
                            break;
                        }
                        count--;
                    } while (count >= 0);
                    if (!serverCheck)
                    {
                        _notifyIcon.ShowBalloonTip(10000, server.ServerName, "Unable To Reach Server", ToolTipIcon.Error);
                        break;
                    }
                }
                if (serverCheck)
                {
                    StartWebClient();
                }
                else
                {
                    _processes.ForEach(p =>
                    {
                        try
                        {
                            p.Kill();
                        }
                        catch (Exception e)
                        {
                            NLogManager.LogFatal("error on process kill", e);
                        }
                        p.Dispose();
                    });
                }
            });
        }

        private List<Process> StartServers()
        {
            var servers = _servers.Select(a => a.ReleasePath + a.ServerName).ToList();
#if DEBUG
            _host = $"http://localhost:{DebugClientPortNumber}";
#else
            _host = $"http://localhost:{ReleaseClientPortNumber}";
#endif
            var processes = new List<Process>();
            try
            {
                foreach (var s in servers)
                {
                    var p = new Process();
                    p.StartInfo.FileName = s;
                    p.StartInfo.CreateNoWindow = true;
                    p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    p.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(s);
                    p.StartInfo.UseShellExecute = false;
                    //p.StartInfo.Arguments = LicenseHelper.GetMxAKey("lcnuah.axm.lah.sau");
                    p.Start();
                    processes.Add(p);
                }
            }
            catch (Exception ex)
            {
                _notifyIcon.ShowBalloonTip(10000, "Failed to start servers", ex.Message, ToolTipIcon.Error);
            }
            return processes;
        }

        private void StartWebClient()
        {
            try
            {
                using (var p = Process.Start("msedge.exe", "--app=" + _host)) { }
            }
            catch (Exception) { using (var p = Process.Start("chrome.exe", "--app=" + _host)) { } }
        }

        private bool CheckServer(string host, string specificRoute)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    string url = host + "/" + specificRoute;
                    using (var content = client.GetAsync(url).Result)
                    {
                        return content.IsSuccessStatusCode;
                    }
                }
            }
            catch (Exception e)
            {
                NLogManager.LogFatal($"error on service health check  {host + "/" + specificRoute}", e);
                return false;
            }
        }

        private void ServiceHealthCheck()
        {
            foreach (var serviceInfo in _servers)
            {
                try
                {
                    string serviceName = serviceInfo.ServerName;
                    string servicePort = serviceInfo.PortNumber;
                    bool isSuccess = CheckServer($"http://localhost:{servicePort}", "api/v1/version");
                    if (!isSuccess)
                    {
                        _notifyIcon.ShowBalloonTip(3000, "Critical Error", $"Problem detected in {serviceName}, system is trying to resolve the issue.", ToolTipIcon.Warning);

                        NLogManager.LogFatal($"Service- {serviceName} failed to respond.");
                        NLogManager.LogDebug($"Service- {serviceName} stopping if running.");
                        ShutdownProcessIfRunning(serviceName);
                        NLogManager.LogDebug($"Service- {serviceName} starting");
                        string servicePath = "";
                        servicePath = serviceInfo.ReleasePath + serviceInfo.ServerName;
                        StartProcess(servicePath);
                        NLogManager.LogDebug($"Service- {serviceName} re-started.");
                    }
                }
                catch (Exception e)
                {
                    NLogManager.LogFatal("error on ServiceHealthCheck", e);
                }
            }
        }

        private Process StartProcess(string service)
        {
            var p = new Process();
            p.StartInfo.FileName = service;
            p.StartInfo.CreateNoWindow = true;
            p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            p.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(service);
            p.StartInfo.UseShellExecute = false;
            p.Start();
            return p;
        }

        private void StartWebClient_Click(object sender, EventArgs e)
        {
            StartWebClient();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            _notifyIcon.ShowBalloonTip(3000, "Shutting Down Servers", "All connected web clients will stop working.", ToolTipIcon.Info);

            if (_processes != null)
            {
                Parallel.ForEach(_processes, p =>
                {
                    try
                    {
                        if (!p.WaitForExit(1000))
                        {
                            p.Kill();
                        }
                        p.Dispose();
                    }
                    catch { }
                });
            }

            _notifyIcon.Visible = false;
            System.Windows.Application.Current.Shutdown();
        }

        private void _notifyIcon_Click(object sender, EventArgs e)
        {
            // do nothing for now.
            // in future, might want to create a monitoring GUI
        }
    }
}

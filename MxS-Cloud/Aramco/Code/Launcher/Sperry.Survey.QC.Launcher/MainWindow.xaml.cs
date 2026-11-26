using Halliburton.INSITE.License;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sperry.Survey.QC.Launcher
{
    public partial class MainWindow : Window
    {

        private const string ReleaseClientPortNumber = "54501";
        private const string LauncherIconName = "Sperry.Survey.QC.Launcher.AgentIcon.ico";
        private const string DisplayName = "Survey QC";
        private const string ServerPortNumber = "54501";
        private const string LauncherName = "Survey QC";
        private const string DebugClientPortNumber = "4200";
        private const string SurveyQCExeName = "Sperry.Survey.QC.Server.exe";
        private const string WitsmlServerExeName = "Sperry.Survey.QC.WITSML.Server.exe";
        private const string FeatureName = "SurveyQC_1_0_0_FULL_FINAL";
        private const string ApplicationVersion = "1.0";
        private bool _isSimulationMode = false;
        private bool _isShuttingDown = false;

        private NotifyIcon _notifyIcon = null;
        List<Process> _processes;
        private string _host = string.Empty;


        public MainWindow()
        {
            InitializeComponent();
            
            // Register the Closing event to handle proper cleanup
            this.Closing += MainWindow_Closing;
            
            ShutdownIfRunning();
            SetupNotificationIcon();
            SetupContextMenu();
            string errorMessage = string.Empty;
           // if (LicenseCheck(out errorMessage))
          //  {
                StartServer();
         //   }
            //else
            //{
            //    System.Windows.MessageBox.Show($"Invalid application License \n {errorMessage}", "License Error", MessageBoxButton.OK);
            //    System.Windows.Application.Current.Shutdown();
            //    _notifyIcon?.Dispose();
            //}
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_isShuttingDown)
            {
                _isShuttingDown = true;
                CleanupNotifyIcon();
                ShutDownServers();
            }
        }

        private void StartServer()
        {
            _processes = StartServers();
            _notifyIcon.ShowBalloonTip(3000, $"{DisplayName} Startup", $"{DisplayName} is running in the background.", ToolTipIcon.Info);
            Dictionary<string, string> serverPortNumber = new Dictionary<string, string>()
            {
                {"54501",SurveyQCExeName},
                {"54502",WitsmlServerExeName },

            };
            bool serverCheck = false;
            Thread.Sleep(5000);
            foreach (var server in serverPortNumber)
            {
                int count = 5;
                do
                {
                    serverCheck = CheckServer($"http://localhost:{server.Key}", "api/v1/version/GetVersion");
                    if (serverCheck)
                    {
                        break;
                    }
                    count--;
                } while (count >= 0);
                if (!serverCheck)
                {
                    _notifyIcon.ShowBalloonTip(10000, server.Value, "Unable To Reach Server", ToolTipIcon.Error);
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
                    catch { }
                    p.Dispose();
                });
            }
        }

        private bool CheckServer(string host, string specificRoute)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    string url = host + "/" + specificRoute;
                    using (var content = client.GetStringAsync(url))
                    {
                        content.Wait();
                        if (string.IsNullOrEmpty(content.Result))
                            return false;
                    }
                }
            }
            catch (Exception e)
            {
                //_notifyIcon.ShowBalloonTip(15000, "Check Server Failure", $"{serverText} failed to respond. You should exit and restart the launcher.", ToolTipIcon.Error);
                return false;
            }
            return true;
        }

        private List<Process> StartServers()
        {
#if DEBUG
            var servers = new[]
            {
               $@"{AppDomain.CurrentDomain.BaseDirectory}\..\..\..\..\..\Server\Sperry.Survey.QC.Server\bin\Release\net8.0\{SurveyQCExeName}",
    $@"{AppDomain.CurrentDomain.BaseDirectory}\..\..\..\..\..\Witsml\Sperry.Survey.QC.WITSML.Server\bin\Release\net48\{WitsmlServerExeName}"
            };
            _host = $"http://localhost:{DebugClientPortNumber}";
#else
            var servers = new[]
            {
                  $@"{SurveyQCExeName}",
                    $@"..\WITSML.Server\{WitsmlServerExeName}"
            };
            _host = $"http://localhost:{ReleaseClientPortNumber}";
#endif
            var processes = new List<Process>();
            foreach (var s in servers)
            {
                try
                {
                    var p = new Process();
                    p.StartInfo.FileName = s;
                    p.StartInfo.CreateNoWindow = true;
                    p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    p.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(s);
                    p.StartInfo.UseShellExecute = false;
                    p.StartInfo.Arguments = $"--isSimulation={_isSimulationMode.ToString().ToLower()}";
                    p.Start();
                    processes.Add(p);
                }
                catch (Exception ex)
                {
                    _notifyIcon.ShowBalloonTip(10000, "Failed to start servers__" + s + "__", ex.Message, ToolTipIcon.Error);
                }
            }

            return processes;
        }

        private void ShutdownIfRunning()
        {
            if (Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location)).Count() > 1)
            {
                System.Windows.Forms.MessageBox.Show($"Another instance of this {LauncherName} is already running.");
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

            var realtimeMenuItem = new System.Windows.Forms.MenuItem("Switch To Realtime Mode");
            realtimeMenuItem.Click += new EventHandler(this.HandleRealtimeMode);
            contextMenu.MenuItems.Add(realtimeMenuItem);

            var simulationMenuItem = new System.Windows.Forms.MenuItem("Switch To Simulation Mode");
            simulationMenuItem.Click += new EventHandler(this.HandleSimulationMode);
            contextMenu.MenuItems.Add(simulationMenuItem);

            _notifyIcon.ContextMenu = contextMenu;
            _notifyIcon.Click += _notifyIcon_Click;
        }

        private void HandleRealtimeMode(object sender, EventArgs e)
        {
            if (!_isSimulationMode) return;
            _isSimulationMode = false;
            RestartServers();
        }

        private void HandleSimulationMode(object sender, EventArgs e)
        {
            if (_isSimulationMode) return;

            _isSimulationMode = true;
            RestartServers();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            if (_isShuttingDown)
                return;

            _isShuttingDown = true;

            _notifyIcon.ShowBalloonTip(
                3000,
                "Shutting Down Servers",
                "All connected web clients will stop working.",
                ToolTipIcon.Info);

            // Do shutdown work in background to avoid blocking
            Task.Run(() =>
            {
                try
                {
                    // Dispose notify icon first on UI thread
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        CleanupNotifyIcon();
                    });

                    // Then shutdown servers
                    ShutDownServers();
                }
                catch { }
                finally
                {
                    // Finally shutdown the application
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        System.Windows.Application.Current.Shutdown();
                    });
                }
            });
        }

        private void CleanupNotifyIcon()
        {
            if (_notifyIcon != null)
            {
                try
                {
                    // Remove all event handlers to prevent callbacks after disposal
                    _notifyIcon.Click -= _notifyIcon_Click;
                    
                    // Hide the icon before disposing
                    _notifyIcon.Visible = false;
                    
                    // Dispose the context menu first
                    if (_notifyIcon.ContextMenu != null)
                    {
                        _notifyIcon.ContextMenu.Dispose();
                        _notifyIcon.ContextMenu = null;
                    }
                    
                    // Dispose the icon
                    if (_notifyIcon.Icon != null)
                    {
                        _notifyIcon.Icon.Dispose();
                        _notifyIcon.Icon = null;
                    }
                    
                    // Finally dispose the NotifyIcon itself
                    _notifyIcon.Dispose();
                    _notifyIcon = null;
                }
                catch { }
            }
        }

        private void StartWebClient()
        {
            try
            {
                using (var p = Process.Start("msedge.exe", "--app=" + _host)) { }
            }
            catch (Exception) { using (var p = Process.Start("chrome.exe", "--app=" + _host)) { } }
        }

        private void StartWebClient_Click(object sender, EventArgs e)
        {
            StartWebClient();
        }

        private bool LicenseCheck(out string errorMessage)
        {
            using (var flexLm = new FlexLM())
            {
                errorMessage = string.Empty;
                return flexLm.CheckOutLicense(FeatureName, ApplicationVersion, ref errorMessage);
            }
        }
        private void _notifyIcon_Click(object sender, EventArgs e)
        {
            // do nothing for now.
            // in future, might want to create a monitoring GUI
        }

        private void ShutDownServers()
        {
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
        }

        private void RestartServers()
        {
            ShutDownServers();
            Thread.Sleep(2000);
            _processes = StartServers();
        }

    }
}

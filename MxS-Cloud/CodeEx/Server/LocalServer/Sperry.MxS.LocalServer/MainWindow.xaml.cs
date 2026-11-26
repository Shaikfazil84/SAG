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

namespace Sperry.MxS.LocalServer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string DisplayName = "MaxSurvey Local Server";
        private const string DebugClientPortNumber = "4200";
        private const string ReleaseClientPortNumber = "52310";
        private const string ProcessorExeName = "Sperry.MxS.Processor.Server.exe";
        private const string CoordSysExeName = "Sperry.MxS.CoordSys.Server.exe";
        private const string CustomerReportExeName = "Sperry.MxS.Reporting.Server.exe";
        private const string DataProviderExeName = "Sperry.MxS.DataProvider.Server.exe";
        private const string ObservatoryServiceExeName = "Sperry.MxS.ObservatoryService.Server.exe";
        private const string LauncherName = "MaxSurvey Local Server";
        private const string LauncherIconName = "Sperry.MxS.LocalServer.MaxSurvey.ico";
        private NotifyIcon _notifyIcon = null;
        List<Process> _processes;
        private string _host = string.Empty;


        public MainWindow()
        {
            InitializeComponent();
            ShutdownIfRunning();
            SetupNotificationIcon();
            SetupContextMenu();
            //if (LicenseCheck())
            {
                StartServer();
            }
        }

        // TODO: Suhail Need to Implement LicenseCheckService when we have a proper License
        //private bool LicenseCheck()
        //{
        //    LicenseCheckService licenseCheckService = new LicenseCheckService();
        //    string errorMessage = "";
        //    if (licenseCheckService != null && licenseCheckService.LicenseCheck(out errorMessage))
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        _notifyIcon.ShowBalloonTip(10000, "License Check Failed", "No valid license found. Please order from TSORDERS", ToolTipIcon.Error);
        //        return false;
        //    }
        //}

        private void StartServer()
        {
            _processes = StartServers();
            _notifyIcon.ShowBalloonTip(3000, $"{DisplayName} Startup", $"{DisplayName} is running in the background.", ToolTipIcon.Info);
            Dictionary<string, string> serverPortNumber = new Dictionary<string, string>()
            {
                { "52310",ProcessorExeName },
                { "52325",CoordSysExeName },
                { "52320",CustomerReportExeName },
                { "52315",DataProviderExeName },
                { "52330",ObservatoryServiceExeName }
            };
            bool serverCheck = false;
            Thread.Sleep(5000);
            foreach (var server in serverPortNumber)
            {
                int count = 5;
                do
                {
                    serverCheck = CheckServer($"http://localhost:{server.Key}", "api/v3/serverVersion");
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
                //StartWebClient();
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
                $@"..\..\..\..\Processor\Sperry.MxS.Processor.Server\bin\Release\net7.0\{ProcessorExeName}",
                $@"..\..\..\..\CoordSys\Sperry.MxS.CoordSys.Server\bin\x86\Release\net472\{CoordSysExeName}",
                $@"..\..\..\..\Reporting\Sperry.MxS.Reporting.Server\bin\Release\net48\{CustomerReportExeName}",
                $@"..\..\..\..\DataProvider\Sperry.MxS.DataProvider.Server\bin\Release\net7.0\{DataProviderExeName}",
                $@"..\..\..\..\ObservatoryService\Sperry.MxS.ObservatoryService.Server\bin\Release\net7.0\{ObservatoryServiceExeName}"
            };
            _host = $"http://localhost:{DebugClientPortNumber}";
#else
            var servers = new[]
            {
                $@"{ProcessorExeName}",
                $@"..\CoordSys\{CoordSysExeName}",
                $@"..\Reporting\{CustomerReportExeName}",
                $@"..\DataProvider\{DataProviderExeName}",
                $@"..\ObservatoryService\{ObservatoryServiceExeName}"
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

            _notifyIcon.ContextMenu = contextMenu;
            _notifyIcon.Click += _notifyIcon_Click;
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

        private void _notifyIcon_Click(object sender, EventArgs e)
        {
            // do nothing for now.
            // in future, might want to create a monitoring GUI
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace Sperry.MxS.Agent.Launcher
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Process> _processes;
        private string _host = string.Empty;
        private NotifyIcon _notifyIcon = null;
        private const string DisplayName = " MaxSurvey Agent";
        private const string ServerPortNumber = "52335";
        private const string LauncherName = "Sperry.MxS.Agent.Launcher";
        private const string ServerExeName = "Sperry.MxS.Agent.Server.exe";
        private const string LauncherIconName = "Sperry.MxS.Agent.Launcher.AgentIcon.ico";
        public MainWindow()
        {
            InitializeComponent();
            ShutdownIfRunning();
            SetupNotificationIcon();
            SetupContextMenu();
            //if (CheckLicense())
            {
                StartServer();
            }
        }

        //TODO - Naveen, need to ask yuggu
        //private bool CheckLicense()
        //{
        //    LicenseCheckService licenseCheckService = new LicenseCheckService();
        //    string message = "";
        //    if (!licenseCheckService.LicenseCheck(out message))
        //    {
        //        System.Windows.Forms.MessageBox.Show($"No valid license found.\n{message}");
        //        System.Windows.Application.Current.Shutdown();
        //        return false;
        //    }
        //    else
        //    {
        //        return true;
        //    }
        //}

        private void StartServer()
        {
            _processes = StartServers();
            _notifyIcon.ShowBalloonTip(3000, $"{DisplayName} Startup", $"{DisplayName} is running in the background.", ToolTipIcon.Info);
            int count = 5;
            do
            {
                Thread.Sleep(2000);
                bool serverCheck = CheckServer($"http://localhost:{ServerPortNumber}", "api/v1/Version/GetVersion");
                if (serverCheck)
                {
                    StartWebClient();
                    break;
                }

                count--;
            } while (count >= 0);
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
            string[] servers = new[]
            {
                    $@"..\..\..\..\Agent\Sperry.MxS.Agent.Server\bin\x86\Debug\net48\{ServerExeName}",
                };
#else
            string[] servers = new[]
            {
                    $@"{ServerExeName}",
                };
#endif
            _host = $"http://localhost:{ServerPortNumber}";
            List<Process> processes = new List<Process>();
            try
            {
                foreach (string s in servers)
                {
                    Process p = new Process();
                    p.StartInfo.FileName = s;
                    p.StartInfo.CreateNoWindow = true;
                    p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    p.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(s);
                    p.StartInfo.UseShellExecute = false;
                    p.Start();
                    processes.Add(p);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //Log.Error(ex, MethodNameHelper.GetMethodContextName());
                _notifyIcon.ShowBalloonTip(10000, "Failed to start servers", ex.Message, ToolTipIcon.Error);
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
            System.Reflection.Assembly myAssembly = System.Reflection.Assembly.GetExecutingAssembly();
            _notifyIcon.Icon = new System.Drawing.Icon(myAssembly.GetManifestResourceStream(LauncherIconName));

            _notifyIcon.Visible = true;

            _notifyIcon.BalloonTipIcon = ToolTipIcon.Info;
            _notifyIcon.Text = $"{DisplayName} is running.";
        }
        private void SetupContextMenu()
        {
            System.Windows.Forms.ContextMenu contextMenu = new System.Windows.Forms.ContextMenu();

            System.Windows.Forms.MenuItem startClientMenuItem = new System.Windows.Forms.MenuItem("Open New MaxSurvey Agent Window");
            startClientMenuItem.Click += new EventHandler(this.StartClient_Click);
            contextMenu.MenuItems.Add(startClientMenuItem);

            System.Windows.Forms.MenuItem exitMenuItem = new System.Windows.Forms.MenuItem("Exit MaxSurvey Agent");
            exitMenuItem.Click += new EventHandler(this.Exit_Click);
            contextMenu.MenuItems.Add(exitMenuItem);

            _notifyIcon.ContextMenu = contextMenu;
            _notifyIcon.Click += _notifyIcon_Click;
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            _notifyIcon.ShowBalloonTip(3000, "Shutting Down Servers", "All connected web clients will stop working.", ToolTipIcon.Info);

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
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    //Log.Error(ex, MethodNameHelper.GetMethodContextName());
                }
            });
            try
            {
                Process[] clientProcess = Process.GetProcessesByName("Sperry.GMC.Client");
                if (clientProcess != null && clientProcess.Length > 0)
                {
                    if (!clientProcess[0].WaitForExit(1000))
                    {
                        clientProcess[0].Kill();
                    }
                    clientProcess[0].Dispose();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //Log.Error(ex, MethodNameHelper.GetMethodContextName());
            }
            _notifyIcon.Visible = false;
            System.Windows.Application.Current.Shutdown();
        }
        private void StartWebClient()
        {
            try
            {
                using (Process p = Process.Start("chrome.exe", "--app=" + _host)) { }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //Log.Error(ex, MethodNameHelper.GetMethodContextName());
                using (Process p = Process.Start("msedge.exe", "--app=" + _host)) { }
            }
        }
        private void StartClient_Click(object sender, EventArgs e)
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

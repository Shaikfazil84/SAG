using MaxSurvey.Client.Common.Models;
using MaxSurvey.Client.Infrastructure;
using MaxSurvey.Client.Infrastructure.Command;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Helpers;
using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Helpers;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Core.Infrastructure.Security;
using MaxSurvey.Core.Infrastructure.View;
using Sperry.TempMgr.App.Interfaces.Services;
using Sperry.TempMgr.App.Services;
using Sperry.TempMgr.App.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Sperry.TempMgr.App.Dialogs
{
    [Export]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class LogonViewModelAPI : NotificationObjectExtended, IDisposable
    {

        private readonly IClientLoginService _authenticationService;
        private readonly IApiSettingsService _apiSettingsService;
        private readonly ITempMaxSurApiService _tempMaxSurApiService;
        private bool _canSelectServer = true;
        private readonly bool _isServerEditable = false;
        private bool _okEnabled;
        private bool _isUserInputEnable = true;
        private string _selectedServer;
        private ObservableCollection<string> _servers;
        private readonly bool _showUserCredentials = true;
        private ApiServerStatus _status = ApiServerStatus.Unknown;
        private string _userName;
        private string _password;
        private const string DefaultServerVersionValue = "Unknown";
        private const string DefaultRequiredString = "6.0.0.0";
        private const string RequiredServerVersionKey = "RequiredServerVersion";
        private readonly Lazy<IApiServiceFactory> _apiServiceFactory;
        private string _requiredServerVersion;
        private string _serverVersion = DefaultServerVersionValue;
        private readonly IServerConfigurationService _serverConfigurationService;
        private const string Filename = "ServerConfigSettings.json";
        private readonly string _backupServerConfigfilepath = string.Empty;
        [ImportingConstructor]

        public LogonViewModelAPI(Lazy<IApiServiceFactory> apiServiceFactory,IApiSettingsService apiSettingsService, IClientLoginService authenticationService, [Import("TempMaxOnLine")] ITempMaxSurApiService tempMaxSurApiService)
        {
            _authenticationService = authenticationService;
            _apiSettingsService = apiSettingsService;
           _tempMaxSurApiService = tempMaxSurApiService;
            _apiServiceFactory = apiServiceFactory;
            _servers = new ObservableCollection<string>(_apiSettingsService.GetAvailableServers(true));
            this.Status = ApiServerStatus.Unknown;
            OkEnabled = false;
            ServerPassword = String.Empty;
            ServerVersion = DefaultServerVersionValue;
            Mode = ApiMode.OnlineMode;
            ServerUserName = GetLoggedInUserName();
            InitCommands();
            SetDefaultServer();
            LoadRequiredServerVersion();
            _backupServerConfigfilepath = GetBackupServerConfigFilePath();

        }
        public ICommand OkCommand { get; set; }

        public ICommand AddBackupServerCommand { get; set; }


        public ICommand OpenSpecialListCommand { get; set; }

        public ICommand LoadedCommand { get; set; }

        public bool IsServerEditable
        {
            get { return _isServerEditable; }
            set
            {
              
            }
        }

        public bool ShowUserCredentials
        {
            get { return _showUserCredentials; }
            set
            {
            }
        }

        public ApiMode Mode
        {
            get { return Global.Mode; }
            set
            {
                if (Global.Mode != value)
                {
                    Global.Mode = value;
                    CanSelectServer = Global.Mode == ApiMode.OnlineMode;
                    OkEnabled = Mode == ApiMode.OfflineMode;
                    IsUserInputEnable = Mode == ApiMode.OnlineMode;
                    _apiSettingsService.UseApiMode(Mode);
                    if (value == ApiMode.OnlineMode)
                    {
                        CheckServerStatus(SelectedServer);
                    }
                    else
                    {
                        Status = ApiServerStatus.Offline;
                    }
                    RaisePropertyChanged(() => Mode);
                }
            }
        }

        public bool IsUserInputEnable
        {
            get { return _isUserInputEnable; }
            set
            {
                if (_isUserInputEnable != value)
                {
                    _isUserInputEnable = value;
                    RaisePropertyChanged(() => IsUserInputEnable);
                }
            }
        }

        public bool CanSelectServer
        {
            get { return _canSelectServer; }
            set
            {
                if (_canSelectServer != value)
                {
                    _canSelectServer = value;
                    RaisePropertyChanged(() => CanSelectServer);
                }
            }
        }

        public ApiServerStatus Status
        {
            get { return _status; }
            set
            {
                if (_status != value)
                {
                    _status = value;
                    RaisePropertyChanged(() => Status);
                }
            }
        }

        public string RequiredServerVersion
        {
            get { return _requiredServerVersion; }
            set
            {
                if (_requiredServerVersion != value)
                {
                    _requiredServerVersion = value;
                    RaisePropertyChanged(() => RequiredServerVersion);
                }
            }
        }

        public string ServerVersion
        {
            get { return _serverVersion; }
            set
            {
                if (_serverVersion != value)
                {
                    _serverVersion = value;
                    RaisePropertyChanged(() => ServerVersion);
                }
            }
        }

        public bool OkEnabled
        {
            get { return _okEnabled || Mode == ApiMode.OfflineMode; }
            set
            {
                if (_okEnabled != value)
                {
                    _okEnabled = value;
                    RaisePropertyChanged(() => OkEnabled);

                }
            }
        }

        public string ServerPassword
        {
            get { return _password; }
            set
            {
                if (_password != value)
                {
                    _password = value;
                    RaisePropertyChanged(() => ServerPassword);
                }
            }
        }

        public ObservableCollection<string> Servers
        {
            get { return _servers; }
            set
            {
                if (_servers != value)
                {
                    _servers = value;
                    RaisePropertyChanged(() => Servers);
                }
            }
        }

        public string ServerUserName
        {
            get { return _userName; }
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    RaisePropertyChanged(() => ServerUserName);
                }
            }
        }

        public string UserName
        {
            get { return AuthenticationHelper.RemoveDomainFromNetworkId(Environment.UserName); }
        }

        public string SelectedServer
        {
            get
            {
                return _selectedServer;
            }
            set
            {
                if (_selectedServer != value)
                {
                    AppSession.SelectedServer = _selectedServer;
                    _selectedServer = value;
                    CheckServerStatus(_selectedServer);
                    RaisePropertyChanged(() => SelectedServer);
                }
            }
        }

        private string GetLoggedInUserName()
        {
            string name = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
            var sections = name.Split('\\');
            if (sections.Length == 2)
            {
                return sections[1];
            }
            return sections[0];
        }

        private void CheckServerStatus(string serverName)
        {
            if (!string.IsNullOrWhiteSpace(serverName))
            {
                try
                {
                    var selectedServer = _apiSettingsService.SelectServer(serverName);
                    _tempMaxSurApiService.UpdateClientConnectionSettings(selectedServer);
                    if (selectedServer != null)
                    {
                        OkEnabled = false;
                        Status = ApiServerStatus.Unknown;
                        Task.Factory.StartNew(GetServerVersion)
                            .ContinueWith(serverStatusResponse =>
                            {
                                var serverStatus = serverStatusResponse.Result;

                                if (serverStatus != null && serverStatus.Success && serverStatus.Data != null)
                                {
                                    ServerVersion = serverStatus.Data;
                                    Status = IsCurrentServerCompatible() ? ApiServerStatus.Online : ApiServerStatus.ServerNotCompatible;
                                    Global.ServerUri = _apiSettingsService.SelectedApiServerSettings.GetBaseUri().AbsoluteUri;
                                    OkEnabled = serverStatus.Success && IsCurrentServerCompatible();
                                }
                                else
                                {
                                    Status = ApiServerStatus.ServerStatusCheckFailed;
                                    ServerVersion = DefaultServerVersionValue;
                                }
                            }, TaskScheduler.FromCurrentSynchronizationContext());
                    }
                }
                catch
                {
                    Status = ApiServerStatus.ServerStatusCheckFailed;
                }

            }
        }

        private bool IsCurrentServerCompatible()
        {
            //Version clientVersion = GetType().Assembly.GetName().Version; ;
            //Version serverVersion = new Version(ServerVersion);
            //return clientVersion.Major == serverVersion.Major
            //    && clientVersion.Minor == serverVersion.Minor
            //     && clientVersion.Build == serverVersion.Build;
            return true;
        }

        private void UpdateBgsData()
        {
            Global.Setting.UserName = _apiSettingsService.SelectedApiServerSettings.BgsUserName;
            Global.Setting.Password = _apiSettingsService.SelectedApiServerSettings.BgsPassword;
            Global.Setting.ProxyUrl = _apiSettingsService.SelectedApiServerSettings.ProxyUrl;
            Global.Setting.WaypointsSiteUrl = _apiSettingsService.SelectedApiServerSettings.BgsObservatoryUrl;
        }

        private ResultObject<string> GetServerVersion()
        {
            try
            {
                return _tempMaxSurApiService.GetVersion();
            }
            catch
            { }
            return new ResultObject<string>() { Success = false };
        }

        private void LoadRequiredServerVersion()
        {
            RequiredServerVersion = DefaultRequiredString;
            if (ConfigurationManager.AppSettings.AllKeys.Contains(RequiredServerVersionKey))
                RequiredServerVersion = ConfigurationManager.AppSettings[RequiredServerVersionKey];
        }

        private void InitCommands()
        {
            OkCommand = new AutoCommand<object>(obj =>
            {
                if (Logon())
                {
                    UpdateBgsData();
                    var win = obj as Window;
                    if (win == null)
                    {
                        return;
                    }
                    win.DialogResult = true;
                    win.Close();
                }
            });

            OpenSpecialListCommand = new AutoCommand<object>((obj) =>
            {
                var availableServers = _apiSettingsService.GetAvailableServers();
                availableServers.AddRange(_apiSettingsService.GetServers());
                Servers = new ObservableCollection<string>(availableServers);

            });

            AddBackupServerCommand = new AutoCommand(AddBackupServer);
        }

        private void AddBackupServer()
        {
            var view = new ServerSettingEditorView();
            var viewModel = new ServerSettingEditorViewModel(null, null, null);
            viewModel.IsAdd = true;
            viewModel.EditedBackupServerSettingDetails = new ApiServerSettings();
            view.DataContext = viewModel;
            view.ShowDialogWithParent();

        }


        private bool Logon()
        {
            try
            {
                if (Mode == ApiMode.OnlineMode)
                {
                    var result = _authenticationService.Login();
                    TokenManager.SetToken(result);
                    if (true)
                    {
                        IUser user = null;
                        var loggedInuser = _tempMaxSurApiService.GetLoggedInUser();
                        if (loggedInuser.Success)
                        {
                            user = loggedInuser.Data;
                            if (user == null || string.IsNullOrWhiteSpace(user.NetworkId))
                            {
                                user = new User()
                                {
                                    NetworkId = Environment.UserName.ToLower()
                                };
                            }
                            Global.SetCurrentUser(user);
                            MaxSurveyConstants.UserName = Global.User.EmailId;
                            MaxSurveyConstants.SaveCaller = SaveCallerEnum.Client.ToString();
                            SetDisableAutomationPeer();
                        }
                        return !string.IsNullOrEmpty(result.Session);
                    }
                    Status = ApiServerStatus.AuthenticationFailed;
                    return false;
                }
                else
                {
                    SetDisableAutomationPeer();
                    //Todo: Need to verify
                    return true;
                }
            }
            catch (Exception exp)
            {
                _logger.Value.Information(exp.Message);
                Status = ApiServerStatus.AuthenticationFailed;
                return false;
            }
        }


        private void SetDisableAutomationPeer()
        {
            Global.DisableAutomationPeer = _apiSettingsService.DisableAutomationPeer;
        }
        private void SetDefaultServer()
        {
            if (_servers != null)
            {
                SelectedServer = _servers.FirstOrDefault();
            }
        }
        private string GetBackupServerConfigFilePath()
        {
            string settingFolderLocation = @"\Halliburton\MaxSurvey\ServerSettings";
            string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + settingFolderLocation;
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            return Path.Combine(path, Filename);
        }
        public void Dispose()
        {
            _selectedServer = string.Empty;
            _servers = null;
            _userName = string.Empty;
            _password = string.Empty;
            _requiredServerVersion = string.Empty;
            _serverVersion = string.Empty;
        }

        [Import]
        public Lazy<IMxLogger> _logger { get; set; }
    }
}

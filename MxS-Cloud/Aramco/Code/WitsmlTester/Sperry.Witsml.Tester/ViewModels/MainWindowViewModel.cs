using Energistics.DataAccess.WITSML141;
using Energistics.DataAccess.WITSML141.ComponentSchemas;
using Energistics.DataAccess.WITSML141.ReferenceData;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Witsml.DataProvider;
using Sperry.Survey.QC.WitsmlDataProvider.Models;
using Sperry.Witsml.Service;
using Sperry.Witsml.Service.CustomDataModels;
using Sperry.Witsml.Service.Enums;
using Sperry.Witsml.Service.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.Witsml.Tester.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public MainWindowViewModel()
        {
            BasicTestCommand = new RelayCommand(BasicTestCommandHandler);
            FullTestCommand = new RelayCommand(FullTestCommandHandler);
            DownloadLogsCommand = new RelayCommand(DownloadLogsCommandHandler);
            WMLSVersions = new ObservableCollection<WMLSVersionEnum>(
               Enum.GetValues(typeof(WMLSVersionEnum)).Cast<WMLSVersionEnum>());
            SelectedVersion = WMLSVersionEnum.WITSML141;
        }

        #region BindingProperties

        private int _timeout = 60000;
        private WMLSVersionEnum _selectedVersion;
        private bool _acceptInvalidCertificate = true;
        private string _proxyAddress;
        private int _proxyPort = 0;
        private string _proxyUserName;
        private string _proxyPassword = string.Empty;
        private bool _preAuthenticate;
        private bool _isAuthenticationBasic;
        private ObservableCollection<string> _logs = new ObservableCollection<string>();
        public ObservableCollection<WMLSVersionEnum> WMLSVersions { get; } = new ObservableCollection<WMLSVersionEnum>();
        public ObservableCollection<string> Logs
        {
            get
            {
                return _logs;
            }
            set
            {
                _logs = value;
            }
        }

        private string _witsmlUrl;// = "https://witsmlazuscnasoap.halliburton.com/halliburton/wmls.svc";
        public string WitsmlUrl
        {
            get
            {
                return _witsmlUrl;
            }
            set
            {
                _witsmlUrl = value;
                RaisePropertyChanged();
            }
        }

        private string _witsmlUsername;// = "yugandhar.reddy@halliburton.com";
        public string WitsmlUsername
        {
            get
            {
                return _witsmlUsername;
            }
            set
            {
                _witsmlUsername = value;
                RaisePropertyChanged();
            }
        }

        private string _witsmlPassword;// = "5627998088@Yuggr";
        public string WitsmlPassword
        {
            get
            {
                return _witsmlPassword;
            }
            set
            {
                _witsmlPassword = value;
                RaisePropertyChanged();
            }
        }

        private bool _isUIEnabled = true;
        public bool IsUIEnabled
        {
            get
            {
                return _isUIEnabled;
            }
            set
            {
                _isUIEnabled = value;
                RaisePropertyChanged();
            }
        }

        private string _selectedProtocol;
        public string SelectedProtocol
        {
            get
            {
                return _selectedProtocol;
            }
            set
            {
                _selectedProtocol = value;
                RaisePropertyChanged();
            }
        }
        private bool _showAdvancedSettings;

        private string _showAdvancedSettingsButtonText = "Show Advanced Settings";
        public bool ShowAdvancedSettings
        {
            get { return _showAdvancedSettings; }
            set
            {
                if (_showAdvancedSettings != value)
                {
                    _showAdvancedSettings = value;
                    RaisePropertyChanged(nameof(ShowAdvancedSettings));
                    ShowAdvancedSettingsButtonText = _showAdvancedSettings ? "Hide Advanced Settings" : "Show Advanced Settings";
                }
            }
        }

        public string ShowAdvancedSettingsButtonText
        {
            get { return _showAdvancedSettingsButtonText; }
            set
            {
                if (_showAdvancedSettingsButtonText != value)
                {
                    _showAdvancedSettingsButtonText = value;
                    RaisePropertyChanged(nameof(ShowAdvancedSettingsButtonText));
                }
            }
        }




        private RelayCommand _basicTestCommand;
        public RelayCommand BasicTestCommand
        {
            get
            {
                return _basicTestCommand;
            }
            set
            {
                _basicTestCommand = value;
                RaisePropertyChanged();
            }
        }

        private RelayCommand _fullTestCommand;
        public RelayCommand FullTestCommand
        {
            get
            {
                return _fullTestCommand;
            }
            set
            {
                _fullTestCommand = value;
                RaisePropertyChanged();
            }
        }
  
        public int Timeout
        {
            get { return _timeout; }
            set
            {
                if (_timeout != value)
                {
                    _timeout = value;
                    RaisePropertyChanged(nameof(Timeout));
                }
            }
        }

        public WMLSVersionEnum SelectedVersion
        {
            get => _selectedVersion;
            set
            {
                if (_selectedVersion != value)
                {
                    _selectedVersion = value;
                    RaisePropertyChanged();
                }
            }
        }

        public bool AcceptInvalidCertificate
        {
            get { return _acceptInvalidCertificate; }
            set
            {
                if (_acceptInvalidCertificate != value)
                {
                    _acceptInvalidCertificate = value;
                    RaisePropertyChanged(nameof(AcceptInvalidCertificate));
                }
            }
        }

        public string ProxyAddress
        {
            get { return _proxyAddress; }
            set
            {
                if (_proxyAddress != value)
                {
                    _proxyAddress = value;
                    RaisePropertyChanged(nameof(ProxyAddress));
                }
            }
        }

        public int ProxyPort
        {
            get { return _proxyPort; }
            set
            {
                if (_proxyPort != value)
                {
                    _proxyPort = value;
                    RaisePropertyChanged(nameof(ProxyPort));
                }
            }
        }

        public string ProxyUserName
        {
            get { return _proxyUserName; }
            set
            {
                if (_proxyUserName != value)
                {
                    _proxyUserName = value;
                    RaisePropertyChanged(nameof(ProxyUserName));
                }
            }
        }

        public string ProxyPassword
        {
            get { return _proxyPassword; }
            set
            {
                if (_proxyPassword != value)
                {
                    _proxyPassword = value;
                    RaisePropertyChanged(nameof(ProxyPassword));
                }
            }
        }

        public bool PreAuthenticate
        {
            get { return _preAuthenticate; }
            set
            {
                if (_preAuthenticate != value)
                {
                    _preAuthenticate = value;
                    RaisePropertyChanged(nameof(PreAuthenticate));
                }
            }
        }

        public bool IsAuthenticationBasic
        {
            get { return _isAuthenticationBasic; }
            set
            {
                if (_isAuthenticationBasic != value)
                {
                    _isAuthenticationBasic = value;
                    RaisePropertyChanged(nameof(IsAuthenticationBasic));
                }
            }
        }






        private RelayCommand _downloadLogsCommand;
        public RelayCommand DownloadLogsCommand
        {
            get
            {
                return _downloadLogsCommand;
            }
            set
            {
                _downloadLogsCommand = value;
                RaisePropertyChanged();
            }
        }

        #endregion BindingProperties

        #region SupportMethods

        private void DownloadLogsCommandHandler(object obj)
        {
            Task.Run(() =>
            {
                IsUIEnabled = false;
                try
                {
                    WriteLogsToFile();
                }
                catch (Exception ex)
                {
                    AddLog(ex.ToString());
                }
                finally
                {
                    IsUIEnabled = true;
                }
            });
        }

        private void FullTestCommandHandler(object obj)
        {
            Task.Run(() =>
            {
                IsUIEnabled = false;
                try
                {
                    WitsmlConnectionInfo witsmlConnectionInfo = GetWitsmlConnectionInfo();
                    if (SelectedProtocol.Contains("SOAP"))
                    {
                        ISoapConnectionService soapConnectionService = new SoapConnectionService();
                        soapConnectionService.CreateWITSMLConnection(WMLSVersionEnum.WITSML141, witsmlConnectionInfo);
                        var versions = soapConnectionService.GetVersion();
                        AddLog($"URL: {WitsmlUrl}");
                        AddLog($"Versions: {versions}");
                        var wells = soapConnectionService.GetWellListIds();
                        AddLog($"Wells Found: {wells.Well.Count}");
                        foreach (Well well in wells.Well)
                        {
                            //if (well.Name.Contains("HZEM_710412") || well.Name.Contains("MA_11Dec"))
                            {
                                AddLog($"Well Name: {well.Name} Well Id: {well.Uid}");
                                WellboreList wellboreList = soapConnectionService.GetWellboreListIds(well.Uid);
                                foreach (Wellbore wellbore in wellboreList.Wellbore)
                                {
                                    AddLog($"Wellbore Name: {wellbore.Name} Wellbore Id: {wellbore.Uid}");
                                    TrajectoryList trajectoryList = soapConnectionService.GetTrajectoryIds(well.Uid, wellbore.Uid);
                                    List<Energistics.DataAccess.WITSML141.Trajectory> trajectories= trajectoryList.Trajectory.Where(l => l.Name.Contains("Survey")).ToList();
                                    if (trajectories != null)
                                    {
                                        foreach (Energistics.DataAccess.WITSML141.Trajectory trajectory in trajectories)
                                        {
                                            if (trajectory != null)
                                            {
                                                AddLog($"Found survey trajectory with id {trajectory.Uid}");
                                                TrajectoryList trjectoryData = soapConnectionService.GetTrajectoryData(well.Uid, wellbore.Uid, trajectory.Uid);
                                                WriteLogToTempFolder($"{wellbore.Name}_{trajectory.Name}_trajectory", trjectoryData);
                                                WriteXMLToTempFolder($"{wellbore.Name}_{trajectory.Name}_trajectory", trjectoryData);

                                                try
                                                {
                                                    Energistics.DataAccess.WITSML141.Trajectory trajectoryFromWitsml = trjectoryData.Trajectory.FirstOrDefault();
                                                    Sperry.Survey.QC.WitsmlDataProvider.Models.Trajectory localTrajectoryModel = GetLocalTrajectoryModel(trajectoryFromWitsml);
                                                    WitsmlModelTranslator witsmlModelTranslator = new WitsmlModelTranslator();
                                                    WellboreInfo wellboreInfo = witsmlModelTranslator.GetWellboreState(localTrajectoryModel);
                                                    List<WellboreSurvey> surveys = new List<WellboreSurvey>();
                                                    foreach (Energistics.DataAccess.WITSML141.ComponentSchemas.TrajectoryStation trajectoryStation in trajectoryFromWitsml.TrajectoryStation)
                                                    {
                                                        Sperry.Survey.QC.WitsmlDataProvider.Models.TrajectoryStation localTrajectoryStationModel = GetLocalTrajectoryStationModel(trajectoryStation);
                                                        surveys.Add(witsmlModelTranslator.GetWellboreSurvey(localTrajectoryStationModel));
                                                    }
                                                    WriteLogToTempFolder($"{wellbore.Name}_{trajectory.Name}__Wellbore", wellboreInfo);
                                                    WriteLogToTempFolder($"{wellbore.Name}_{trajectory.Name}__Surveys", surveys);
                                                }
                                                catch(Exception ex)
                                                {
                                                    AddLog($"Failed to convert payload. {ex.Message}");
                                                    AddLog($"Failed to convert payload. {ex.InnerException?.Message}");
                                                    AddLog($"Failed to convert payload. {ex.StackTrace}");
                                                }
                                            }
                                        }
                                    }
                                }
                                AddLog("##########################");
                                AddLog("");
                            }
                        }
                    }
                    else
                    {
                        AddLog($"Not Supported");
                    }
                }
                catch (Exception ex)
                {
                    AddLog(ex.InnerException?.Message);
                    AddLog(ex.ToString());
                }
                finally
                {
                    IsUIEnabled = true;
                }
            });
        }

        private void WriteXMLToTempFolder(string uid, TrajectoryList trajectoryData)
        {
            if (trajectoryData != null)
            {
                if (!Directory.Exists(@"c:\temp\WitsmlTester"))
                {
                    Directory.CreateDirectory(@"c:\temp\WitsmlTester");
                }
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(TrajectoryList));
                using (FileStream fileStream = new FileStream($@"c:\temp\WitsmlTester\{uid}_{DateTime.Now.ToString("hh_mm_ss")}.xml", FileMode.CreateNew))
                {
                    xmlSerializer.Serialize(fileStream, trajectoryData);
                }
            }
        }

        private Survey.QC.WitsmlDataProvider.Models.TrajectoryStation GetLocalTrajectoryStationModel(Energistics.DataAccess.WITSML141.ComponentSchemas.TrajectoryStation trajectoryStationFromWitsml)
        {
            var converter = new StringEnumConverter();
            string content = JsonConvert.SerializeObject(trajectoryStationFromWitsml, converter);
            return JsonConvert.DeserializeObject<Survey.QC.WitsmlDataProvider.Models.TrajectoryStation>(content);
        }

        private Survey.QC.WitsmlDataProvider.Models.Trajectory GetLocalTrajectoryModel(Energistics.DataAccess.WITSML141.Trajectory trajectoryFromWitsml)
        {
            var converter = new StringEnumConverter();
            string content = JsonConvert.SerializeObject(trajectoryFromWitsml, converter);
            return JsonConvert.DeserializeObject<Survey.QC.WitsmlDataProvider.Models.Trajectory>(content);
        }

        private void WriteLogToTempFolder<T>(string uid, T trajectoryData)
        {
            if (trajectoryData != null)
            {
                if (!Directory.Exists(@"c:\temp\WitsmlTester"))
                {
                    Directory.CreateDirectory(@"c:\temp\WitsmlTester");
                }
                var converter = new StringEnumConverter();
                File.WriteAllText($@"c:\temp\WitsmlTester\{uid}_{DateTime.Now.ToString("hh_mm_ss")}.Json", JsonConvert.SerializeObject(trajectoryData, Formatting.Indented, converter));
            }
        }

        private void WriteLogsToFile()
        {
            if (Logs != null)
            {
                if (!Directory.Exists(@"c:\temp\WitsmlTester"))
                {
                    Directory.CreateDirectory(@"c:\temp\WitsmlTester");
                }
                File.WriteAllLines($@"c:\temp\WitsmlTester\Logs_{DateTime.Now.ToString("hh_mm_ss")}.txt", Logs.ToList());
            }
        }

        private void BasicTestCommandHandler(object obj)
        {
            Task.Run(() =>
            {
                IsUIEnabled = false;
                try
                {
                    WitsmlConnectionInfo witsmlConnectionInfo = GetWitsmlConnectionInfo();
                    if (SelectedProtocol.Contains("SOAP"))
                    {
                        ISoapConnectionService soapConnectionService = new SoapConnectionService();
                        soapConnectionService.CreateWITSMLConnection(WMLSVersionEnum.WITSML141, witsmlConnectionInfo);
                        var versions = soapConnectionService.GetVersion();
                        AddLog($"URL: {WitsmlUrl}");
                        AddLog($"Versions: {versions}");
                        var wells = soapConnectionService.GetWellListIds();
                        AddLog($"Wells Found: {wells.Well.Count}");
                        int totalWellboreCountWithSurvey = 0;
                        foreach (Well well in wells.Well)
                        {
                            AddLog($"Well Name: {well.Name} Well Id: {well.Uid}");
                            WellboreList wellboreList = soapConnectionService.GetWellboreListIds(well.Uid);
                            foreach (Wellbore wellbore in wellboreList.Wellbore)
                            {
                                AddLog($"Wellbore Name: {wellbore.Name} Wellbore Id: {wellbore.Uid}");
                                TrajectoryList trajectoryList = soapConnectionService.GetTrajectoryIds(well.Uid, wellbore.Uid);
                                List<Energistics.DataAccess.WITSML141.Trajectory> trajectories = trajectoryList.Trajectory.Where(l => l.Name.Contains("Survey")).ToList();
                                if (trajectories != null)
                                {
                                    totalWellboreCountWithSurvey++;
                                    foreach (Energistics.DataAccess.WITSML141.Trajectory trajectory in trajectories)
                                    {
                                        AddLog($"Trajectory Name: {trajectory.Name}");
                                    }
                                }
                            }
                            AddLog("##########################");
                            AddLog("");
                        }
                        AddLog($"Total wells with survey trajectory: {totalWellboreCountWithSurvey}");
                    }
                    else
                    {
                        AddLog($"Not Supported");
                    }
                }
                catch (Exception ex)
                {
                    AddLog(ex.InnerException?.Message);
                    AddLog(ex.ToString());
                }
                finally
                {
                    IsUIEnabled = true;
                }
            });
        }

        private void AddLog(string message)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() =>
            {
                Logs.Add(message);
            }));
        }

        private WitsmlConnectionInfo GetWitsmlConnectionInfo()
        {
            WitsmlConnectionInfo witsmlSoap = new WitsmlConnectionInfo();
            witsmlSoap.URL = WitsmlUrl;
            witsmlSoap.Username = WitsmlUsername;
            witsmlSoap.Password = WitsmlPassword;
            witsmlSoap.Timeout = Timeout;
            witsmlSoap.Version = SelectedVersion;
            witsmlSoap.AcceptInvalidCertificate = AcceptInvalidCertificate;
            witsmlSoap.ProxyAddress = ProxyAddress;
            witsmlSoap.ProxyPort = ProxyPort;
            witsmlSoap.ProxyUserName = ProxyUserName;
            witsmlSoap.ProxyPassword = ProxyPassword;
            witsmlSoap.PreAuthenticate = PreAuthenticate;
            witsmlSoap.IsAuthenticationBasic = IsAuthenticationBasic;
            return witsmlSoap;
        }

        #endregion SupportMethods

        #region PropertyChangeHandlers

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion PropertyChangeHandlers
    }
}

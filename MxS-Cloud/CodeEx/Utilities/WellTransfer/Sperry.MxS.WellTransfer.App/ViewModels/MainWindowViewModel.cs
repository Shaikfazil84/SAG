using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.WellTransfer.App.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Sperry.MxS.WellTransfer.App.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private const string FILENAME = "ApiConfigSettings.json";

        public MainWindowViewModel()
        {
            GetServers();
        }

        public ObservableCollection<ApiServerSettings> AvailableServers { get; set; } = new ObservableCollection<ApiServerSettings>();

        public ObservableCollection<ApiServerSettings> SourceServers { get; set; } = new ObservableCollection<ApiServerSettings>();

        public ObservableCollection<ApiServerSettings> DestinationServers { get; set; } = new ObservableCollection<ApiServerSettings>();

        public ApiServerSettings SelectedSourceServer { get; set; }

        public ApiServerSettings SelectedDestinationServer { get; set; }

        public ObservableCollection<Well> SourceWells { get; set; } = new ObservableCollection<Well>();

        public ObservableCollection<Well> DestinationWells { get; set; } = new ObservableCollection<Well>();

        public ObservableCollection<Well> WellsToView { get; set; } = new ObservableCollection<Well>();

        public ObservableCollection<LogEntry> EventLogList { get; set; } = new ObservableCollection<LogEntry>();

        private ObservableCollection<Well> _selectedWells = new ObservableCollection<Well>();
        public ObservableCollection<Well> SelectedWells
        {
            get { return _selectedWells; }
            set
            {
                _selectedWells = value;
                OnPropertyChanged(nameof(SelectedWells));
                OnPropertyChanged(nameof(TotalSelectedWells));
            }
        }

        private DateTime _selectedStartDate;

        public DateTime SelectedStartDate
        {
            get { return _selectedStartDate; }
            set
            {
                if (_selectedStartDate != value)
                {
                    _selectedStartDate = value;
                    OnPropertyChanged(nameof(SelectedStartDate));
                }
            }
        }
        private DateTime _selectedEndDate = DateTime.Now;

        public DateTime SelectedEndDate
        {
            get { return _selectedEndDate; }
            set
            {
                if (_selectedEndDate != value)
                {
                    _selectedEndDate = value;
                    OnPropertyChanged(nameof(SelectedEndDate));
                }
            }
        }

        public int TotalSelectedWells
        {
            get { return SelectedWells.Count; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void GetServers()
        {
            string configFilepath = GetServerConfigFilePath();
            using (StreamReader file = new StreamReader(configFilepath))
            {
                string json = file.ReadToEnd();
                AvailableServers = JsonConvert.DeserializeObject<ObservableCollection<ApiServerSettings>>(json);
                if (AvailableServers.Any() && AvailableServers.Count > 1)
                {
                    SourceServers.Add(AvailableServers[0]);
                    DestinationServers.Add(AvailableServers[1]);
                    SelectedSourceServer = AvailableServers[0];
                    SelectedDestinationServer = AvailableServers[1];
                }
            }
        }

        private string GetServerConfigFilePath()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            return Path.Combine(Path.GetDirectoryName(assembly.Location), FILENAME);
        }
    }
}

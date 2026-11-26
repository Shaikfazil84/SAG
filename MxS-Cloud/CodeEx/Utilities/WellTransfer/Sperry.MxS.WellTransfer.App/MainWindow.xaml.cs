using Halliburton.Visualization;
using Microsoft.Practices.Prism;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Reporting.Common.Extensions;
using Sperry.MxS.WellTransfer.App.Authentication;
using Sperry.MxS.WellTransfer.App.Interfaces;
using Sperry.MxS.WellTransfer.App.Models;
using Sperry.MxS.WellTransfer.App.Services;
using Sperry.MxS.WellTransfer.App.ViewModels;
using Sperry.MxS.WellTransfer.Common.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Sperry.MxS.WellTransfer.App
{
    public partial class MainWindow : SperryWindow
    {
        private readonly ICommunicationService _communicationService;
        private readonly IClientLoginService _authenticationService;
        private AuthenticationResult _auth;
        private DateTime _startDateForFilter;

        public MainWindow()
        {
            InitializeComponent();
            ViewModel = new MainWindowViewModel();
            DataContext = ViewModel;
            _communicationService = new CommunicationService();
            _authenticationService = new WinClientLoginService();
            _auth = _authenticationService.Login(ViewModel.SelectedSourceServer);
            GetWells();
        }

        public MainWindowViewModel ViewModel { get; }

        //private void SourceServerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (sender is ComboBox comboBox && comboBox.SelectedValue is ApiServerSettings selectedSourceServer)
        //    {
        //        //var re = ViewModel.AvailableServers.Where(x => x.Name != selectedSourceServer.Name);
        //        //ViewModel.DestinationServers.Clear();
        //        //ViewModel.DestinationServers.AddRange(re);
        //        ViewModel.SourceWells.Clear();
        //        //_loadingMessage = "Loading wells";
        //        var sourceResponse = _communicationService.GetWells(selectedSourceServer.HostUrl, _auth);
        //        if (sourceResponse.Success && sourceResponse.Data != null)
        //        {
        //            ViewModel.SourceWells.Clear();
        //            ViewModel.SourceWells.AddRange(sourceResponse.Data.OrderBy(w => w.Name));
        //        }
        //    }
        //}

        //private void DestinationServerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (sender is ComboBox comboBox && comboBox.SelectedValue is ApiServerSettings selectedDestinationServer)
        //    {
        //        //var re = ViewModel.AvailableServers.Where(x => x.Name != selectedDestinationServer.Name);
        //        //ViewModel.SourceServers.Clear();
        //        //ViewModel.SourceServers.AddRange(re);

        //        ViewModel.DestinationWells.Clear();
        //        //_loadingMessage = "Loading wells";
        //        //ShowLoadingSpinner(true);
        //        var destinationResponse = _communicationService.GetWells(selectedDestinationServer.HostUrl, _auth);
        //        if (destinationResponse.Success && destinationResponse.Data != null)
        //        {
        //            ViewModel.DestinationWells.Clear();
        //            ViewModel.DestinationWells.AddRange(destinationResponse.Data.OrderBy(w => w.Name));
        //        }
        //    }
        //}

        private async void GetWells()
        {
            try
            {
                DisableWindow("Loading Wells...");

                await GetSourceServerWells();
                await GetDestinationServerWells();
            }
            catch (Exception ex)
            {
                ShowException("Failed to get wells", ex);
            }
            finally
            {
                EnableWindow();
            }
        }

        private async Task GetSourceServerWells()
        {
            ShowLog("Fetching wells from server", LogLevel.Info);
            ViewModel.WellsToView.Clear();
            ViewModel.SourceWells.Clear();
            ResultObject<List<Well>> sourceResponse = await Task.Run(() =>
            {
                return _communicationService.GetWells(ViewModel.SelectedSourceServer, _auth);
            });
            if (sourceResponse.Success && sourceResponse.Data != null)
            {
                var sortedWells = sourceResponse.Data.OrderByDescending(x => x.LastEditedTime);
                ViewModel.WellsToView.Clear();
                ViewModel.SourceWells.Clear();
                ViewModel.WellsToView.AddRange(sortedWells);
                ViewModel.SourceWells.AddRange(sortedWells);
                _startDateForFilter = sortedWells.Last().LastEditedTime;
                ViewModel.SelectedStartDate = _startDateForFilter;
            }
            else
            {
                ShowLog($"Fetching wells from source server failed.", LogLevel.Failed);
                ShowLog("Error: " + sourceResponse.Message, LogLevel.Failed);
            }
        }
        private async Task GetDestinationServerWells()
        {
            ViewModel.DestinationWells.Clear();
            ResultObject<List<Well>> destinationResponse = await Task.Run(() =>
            {
                return _communicationService.GetWells(ViewModel.SelectedDestinationServer, _auth);
            });
            if (destinationResponse.Success && destinationResponse.Data != null)
            {
                ViewModel.DestinationWells.Clear();
                ViewModel.DestinationWells.AddRange(destinationResponse.Data);
                ShowLog("Fetching wells from server Completed", LogLevel.Success);
            }
            else
            {
                ShowLog($"Fetching wells from destination server failed.", LogLevel.Failed);
                ShowLog("Error: " + destinationResponse.Message, LogLevel.Failed);
            }
        }

        private void SourceWellsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.SelectedWells = new ObservableCollection<Well>(SourceWellsListBox.SelectedItems.Cast<Well>());
            }
        }

        private async void TransferWellsToDestinationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DisableWindow("Transfering Wells...");
                ShowLog("---------------------------------------", LogLevel.Info);
                ShowLog("Transfer started", LogLevel.Info);
                List<Well> selectedWells = new List<Well>();
                selectedWells.AddRange(ViewModel.SelectedWells);
                int i = selectedWells.Count;
                foreach (var well in selectedWells)
                {
                    ProgressBarContent.Content = $"Transfering Wells... {i--} wells left to transfer";
                    ResultObject<byte[]> getWellResponse = await Task.Run(() =>
                    {
                        return _communicationService.GetCompressedWell(ViewModel.SelectedSourceServer, well.Id, _auth);
                    });

                    if (getWellResponse.Success && getWellResponse.Data != null)
                    {
                        ShowLog($"Fetch well {well.Name} successfully.", LogLevel.Success);
                        SaveWellPayload payload = new SaveWellPayload
                        {
                            CompressedWell = getWellResponse.Data,
                            SaveFrom = "WellTransfer",
                            WellId = well.Id
                        };

                        ShowLog("Checking well can be transfered", LogLevel.Info);
                        if (CanTransferWell(well))
                        {
                            ShowLog($"Transfer of well {well.Name} started.", LogLevel.Success);
                            ResultObject<bool> saveWellResponse = await Task.Run(() =>
                            {
                                return _communicationService.SaveWell(ViewModel.SelectedDestinationServer, payload, _auth);
                            });
                            if (saveWellResponse != null && saveWellResponse.Success)
                            {
                                ShowLog($"Transfer of well {well.Name} succeeded.", LogLevel.Success);
                                ViewModel.DestinationWells.Add(well);
                                ViewModel.SelectedWells.Remove(well);
                            }
                            else
                            {
                                ShowLog($"Transfer well {well.Name} failed.", LogLevel.Failed);
                                ShowLog("Error: " + saveWellResponse.Message, LogLevel.Failed);
                            }
                        }
                        else
                        {
                            ShowLog($"Transfer of well {well.Name} skipped", LogLevel.Info);
                        }
                    }
                }
                ShowLog("Transfer completed", LogLevel.Info);

            }
            catch (Exception ex)
            {
                ShowException("Failed to Transfer wells", ex);
            }
            finally
            {
                EnableWindow();
            }
        }

        private void RefreshWellsButton_Click(object sender, RoutedEventArgs e)
        {
            GetWells();
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.WellsToView.Clear();
            ViewModel.WellsToView.AddRange(ViewModel.SourceWells.Where(x => x.LastEditedTime >= ViewModel.SelectedStartDate && x.LastEditedTime <= ViewModel.SelectedEndDate));
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.SelectedStartDate = _startDateForFilter;
            ViewModel.SelectedEndDate = DateTime.Now;
            ViewModel.WellsToView.Clear();
            ViewModel.WellsToView.AddRange(ViewModel.SourceWells);
        }

        void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex()).ToString();
        }

        private bool CanTransferWell(Well selectedWell)
        {
            if (selectedWell != null)
            {
                if (selectedWell.InsiteWellId.IsNotNullOrEmpty())
                {
                    if (!ViewModel.DestinationWells.Any())
                    {
                        return true;
                    }
                    if (!ViewModel.DestinationWells.Any(insite => insite.InsiteWellId == selectedWell.InsiteWellId))
                    {
                        return true;
                    }
                    else
                    {
                        string message = $"Well with insite id: {selectedWell.InsiteWellId} already exists in destination database";
                        if (ShowConfirmWindow(message, selectedWell))
                        {
                            Well existingWell = ViewModel.DestinationWells.FirstOrDefault(well => well.InsiteWellId == selectedWell.InsiteWellId);
                            return CheckLastEditedTime(existingWell, selectedWell);
                        }
                    }
                }
                if (!ViewModel.DestinationWells.Any(id => id.Id == selectedWell.Id))
                {
                    return true;
                }
                else
                {
                    string messsage = $"Well with id: {selectedWell.Id} already exists in destination database";
                    return ShowConfirmWindow(messsage, selectedWell);
                }
            }

            return false;
        }

        private bool CheckLastEditedTime(Well existingWell, Well selectedWell)
        {
            if (existingWell.LastEditedTime > selectedWell.LastEditedTime)
            {
                string message = "The selected well has been edited recently in the destination database";
                return ShowConfirmWindow(message, selectedWell);
            }
            return true;
        }

        private void ShowLog(string message, LogLevel level)
        {
            message = DateTime.Now + ": " + message;
            ViewModel.EventLogList.Insert(0, new LogEntry(message, level));
        }

        private bool ShowConfirmWindow(string message, Well well)
        {
            MessageBoxResult confirm = MessageBox.Show($"Error Message: {message} {Environment.NewLine}Do you wan't to overwrite the well", $"Error on transfer for well {well.Name}", MessageBoxButton.OKCancel, MessageBoxImage.Error);
            if (confirm == MessageBoxResult.OK)
            {
                return true;
            }
            return false;
        }

        private void ShowException(string message, Exception ex)
        {
            System.Windows.MessageBox.Show($"{message} {Environment.NewLine}Exception: {ex.Message}", "MxS Well Transfer", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void DisableWindow(string message)
        {
            ProgressBarContent.Content = message;
            ProgressBarGrid.Visibility = Visibility.Visible;
            TransferButton.IsEnabled = false;
            SourceWellsListBox.IsEnabled = false;
            DateFilterPanel.IsEnabled = false;
        }

        private void EnableWindow()
        {
            SourceWellsListBox.SelectedItems.Clear();
            TransferButton.IsEnabled = true;
            SourceWellsListBox.IsEnabled = true;
            DateFilterPanel.IsEnabled = true;
            ProgressBarGrid.Visibility = Visibility.Hidden;
        }
    }
}

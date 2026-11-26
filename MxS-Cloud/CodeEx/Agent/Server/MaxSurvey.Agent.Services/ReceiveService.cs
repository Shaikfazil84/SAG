using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.ObsoleteResponses;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Common.Models.Surveys;
using MaxSurvey.Agent.Infrastructure.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MaxSurvey.Agent.Common.Extensions;
using MaxSurvey.Agent.Infrastructure.Extensions;
using Microsoft.Practices.Prism.Logging;
using Microsoft.AspNetCore.Http;
using MaxSurvey.Agent.Common.Helpers;
using Sperry.AppTracker.Manager;
using Sperry.AppTracker.Manager.Enums;
using Sperry.AppTracker.Manager.Models;
using System.Net;
using Serilog;
using RestSharp;
using System.Collections.ObjectModel;

namespace MaxSurvey.Agent.Services
{
    public class ReceiveService : IReceiveService
    {
        private readonly IAudioPlayer _audioPlayer;
        private readonly IUserSettings _userSettings;
        private bool _isWellPinned = false;
        private int _totalDefinitiveSurveysInWell;
        private int _totalInsiteSurveys;
        private IWellMonitor _wellMonitor;
        private DateTime _lastReceiveTime = DateTime.MinValue;
        private readonly object _receiveLock = new object();
        private const int limitTimeRangeSecond = 600;
        private const int limitDepthRangeFeet = 50;
        private readonly ILogger<ReceiveService> _logger;
        private object _wellServiceLock = new object();
        private readonly IEventAggregator _eventAggregator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;
        private IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private string _token = "";
        private IServerRealtimeService _serverRealtimeservice;
        private readonly AppTrackerService _appTrackerService;
        private Timer _timer;
        private int _timerInterval;

        private SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1, 1); // Change the second parameter to limit concurrency
        private readonly IMemoryCleanerHelper _memoryCleaner;

        public ReceiveService(ILoggerFactory loggerFactory, IAudioPlayer audioPlayer, IUserSettings userSettings,
              IMxSWebAppCommunicator mxSWebAppCommunicator, IHttpContextAccessor httpContextAccessor,
            IWellMonitor wellMonitor, IEventAggregator eventAggregator, IServerRealtimeService serverRealtimeService, IMxSClientRealtimeservice mxSClientRealtimeservice, IMemoryCleanerHelper memoryCleaner)
        {
            _logger = loggerFactory.CreateLogger<ReceiveService>();
            _audioPlayer = audioPlayer;
            _userSettings = userSettings;
            _wellMonitor = wellMonitor;
            _eventAggregator = eventAggregator;
            _httpContextAccessor = httpContextAccessor;
            _serverRealtimeservice = serverRealtimeService;
            _clientRealtimeservice = mxSClientRealtimeservice;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _timerInterval = Convert.ToInt32(ConfigurationManager.AppSettings["ReceiveCheckPeriodicity"]) * 1000;
            _timer = new Timer(ReceiveSurveys, null, int.MaxValue, int.MaxValue);
            _memoryCleaner = memoryCleaner;
            _appTrackerService = new AppTrackerService();

            UpdateToken();
            // Cleanup();
        }


        private bool _isBusy = false;

        public bool IsBusy
        {
            get
            {
                return _isBusy;
            }
        }

        #region PublicMethods

        public void ReceiveAll()
        {
            //Task.Run(() =>
            {
                UpdateToken();
                lock (_receiveLock)
                {
                    Console.WriteLine("Test ReciveAll - 1");
                    try
                    {
                        Log.Information("Receiving all survey(s) from MaxSurvey server");
                        Console.WriteLine("Test 1");
                        _serverRealtimeservice.BroadcastAgentMessage("Receiving all survey(s) from MaxSurvey server", MxSSaveCallerEnum.Agent);
                        _lastReceiveTime = DateTime.MinValue;
                        Console.WriteLine("Test 2");
                        ReceiveSurveys(true);
                        Console.WriteLine("Test 3");
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to Receive survey(s) from MaxSurvey server");
                        _serverRealtimeservice.BroadcastAgentMessage("Failed to Receive survey(s) from MaxSurvey server", MxSSaveCallerEnum.Agent);
                    }
                }
            }
        }

        public async Task InitReceive(bool EnableReceive)
        {
            await Task.Run(() =>
            {
                UpdateToken();
                if (EnableReceive)
                {
                    StartReceiveService();
                }
                else
                {
                    StopReceiveService();
                }
            });
        }

        public void StartReceiveService()
        {
            UpdateToken();
            if (Start())
            {
                Log.Information("Receive service enabled successfully");
                _serverRealtimeservice.BroadcastAgentMessage("Receive service enabled successfully", MxSSaveCallerEnum.Agent);
            }
            else
            {
                Log.Information(string.Format("Receive service enable failed "));
                _serverRealtimeservice.BroadcastAgentMessage("Receive service enable failed ", MxSSaveCallerEnum.Agent);
            }
        }

        public void StopReceiveService()
        {
            UpdateToken();
            if (Stop())
            {
                Log.Information("Receive service disabled successfully");
                _serverRealtimeservice.BroadcastAgentMessage("Receive service disabled successfully", MxSSaveCallerEnum.Agent);
            }
            else
            {
                Log.Information("Receive service disable failed\n{0}");
                _serverRealtimeservice.BroadcastAgentMessage("Receive service disable failed\n{0}", MxSSaveCallerEnum.Agent);
            }
        }

        public ResultObject<CorrectedSurveyResponse> RetrieveSurveys(string insiteWellId, DateTime universalTime, out ICollection<CorrectedInsiteSurvey> surveys)
        {
            lock (_wellServiceLock)
            {
                surveys = new List<CorrectedInsiteSurvey>();
                //CorrectedSurveyRequest correctedSurveyRequest = new CorrectedSurveyRequest()
                //{
                //    InsiteWellId = insiteWellId,
                //    UniversalTime = universalTime
                //};

                Console.WriteLine($"universalTime - {universalTime}");
                var request = _mxSWebAppCommunicator.CreateRequest(Method.POST, MxSWebAppEndPointConstants.RetrieveSurvey);
                CorrectedSurveyRequest correctedSurveyRequest = new CorrectedSurveyRequest
                {
                    InsiteWellId = insiteWellId,
                    UniversalTime = universalTime
                };
                request.AddJsonBody(correctedSurveyRequest);
                var response = _mxSWebAppCommunicator.Execute<ResultObject<CorrectedSurveyResponse>>(request, _token);
                //var response = _mxSWebAppCommunicator.PostServerAsync<CorrectedSurveyResponse>($"{MxSWebAppEndPointConstants.RetrieveSurvey}", correctedSurveyRequest, _token).Result;
                if (response != null)
                {
                    if (response.Success && response.Data?.CorrectedSurveys != null)
                    {
                        surveys = response.Data.CorrectedSurveys;
                        Console.WriteLine($"Corrected surveys count : {response.Data.CorrectedSurveys.Count}");
                    }
                }
                return response;
            }
        }

        #endregion PublicMethods

        #region PrivateMethods

        private bool Start()
        {
            lock (_receiveLock)
            {
                try
                {
                    InitRealtimeService();
                    return _timer.Change(_timerInterval, _timerInterval);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to start well monitoring for data");
                    _serverRealtimeservice.BroadcastAgentMessage("Failed to start well monitoring for data", MxSSaveCallerEnum.Agent);
                    return false;
                }
            }
        }

        private void InitRealtimeService()
        {
            _eventAggregator.GetEvent<ReceiveBroadcastWellIDEvent>().SubscribeAfterUnsubscribe(HandleWellInstanceChange);
        }

        private void HandleWellInstanceChange(BroadcastWellPayload payload)
        {
            lock (_receiveLock)
            {
                try
                {
                    ReceiveSurveys(null);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to Receive survey(s) from MaxSurvey server");
                    _serverRealtimeservice.BroadcastAgentMessage("Failed to Receive survey(s) from MaxSurvey server", MxSSaveCallerEnum.Agent);
                }
            }
        }

        private bool Stop()
        {
            lock (_receiveLock)
            {
                try
                {
                    CloseRealtimeService();
                    return _timer.Change(int.MaxValue, int.MaxValue);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to stop well monitoring for data");
                    _serverRealtimeservice.BroadcastAgentMessage("Failed to stop well monitoring for data", MxSSaveCallerEnum.Agent);
                }
                return false;
            }
        }

        private void CloseRealtimeService()
        {
            _eventAggregator.GetEvent<ReceiveBroadcastWellIDEvent>().Unsubscribe(HandleWellInstanceChange);
            if (_isWellPinned)
            {
                try
                {
                    StopPingToAppTracker(GetAppInstanceKey(_wellMonitor.GetWellData().Id));
                    _clientRealtimeservice.Unpin(_wellMonitor.WellID);
                    _isWellPinned = false;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to UnPin Well.");
                    _serverRealtimeservice.BroadcastAgentMessage("Failed to UnPin Well.", MxSSaveCallerEnum.Agent);
                }
            }
        }

        private bool CheckInsiteSurveysAndWellSurveys(ICollection<CorrectedInsiteSurvey> surveys = null)
        {
            List<string> runs = _wellMonitor.GetWellRuns(_wellMonitor.WellID);
            if (surveys != null)
            {
                List<string> runNumbers = surveys.Select(s => s.RunNumber).ToList().Distinct().ToList();
                List<string> deletedRunsList = runs.Except(runNumbers).ToList();

                if (deletedRunsList.Any())
                {
                    foreach (string run in deletedRunsList)
                    {
                        DeleteAllDefinitiveSurveysFromInsite(run, MxSConstants.SurveyRecordName);
                    }
                    return true;
                }
            }
            else
            {
                if (runs != null)
                {
                    foreach (string run in runs)
                    {
                        DeleteAllDefinitiveSurveysFromInsite(run, MxSConstants.SurveyRecordName);
                    }
                    return true;
                }
            }
            return false;
        }

        private void DeleteAllDefinitiveSurveysFromInsite(string run, string recordName)
        {
            string key = _wellMonitor.WellID + "|" + run + "|" + recordName + "|" +
                         MxSConstants.MaxSurveySurveyDescription;
            DeleteSurveysFromDatabase(key);
        }

        private int _totalInsiteSurveysAreToBeSaved = 0;
        private void ReceiveSurveys(object state)
        {
            Task.Run(async () =>
            {
                Console.WriteLine("Test 4");
                await _semaphoreSlim.WaitAsync();
                lock (_receiveLock)
                {
                    Console.WriteLine("Test 5");
                    _isBusy = true;
                    _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(true);
                    _timer.Change(int.MaxValue, int.MaxValue);
                    try
                    {
                        string errorMessage = string.Empty;
                        ICollection<CorrectedInsiteSurvey> newSurveys = new List<CorrectedInsiteSurvey>();
                        if (GetDefinitiveSurveysFromServer(out newSurveys))
                        {
                            if (newSurveys.Any())
                            {
                                string message = "";
                                if (_lastReceiveTime != DateTime.MinValue)
                                {
                                    message = BuildMessageForDisplay(newSurveys);
                                }
                                if (newSurveys.Any())
                                {
                                    if (WriteNewSurveysToDatabase(newSurveys, ref errorMessage))
                                    {
                                        if (_lastReceiveTime == DateTime.MinValue)
                                        {
                                            Log.Information(
                                                 $"Total of {_totalDefinitiveSurveysInWell} surveys successfully synced back to database from MaxSurvey server");
                                            _serverRealtimeservice.BroadcastAgentMessage($"Total of {_totalDefinitiveSurveysInWell} surveys successfully synced back to database from MaxSurvey server", MxSSaveCallerEnum.Agent);

                                        }
                                        else
                                        {
                                            _serverRealtimeservice.BroadcastAgentMessage(string.Format(message, "OK"), MxSSaveCallerEnum.Agent);
                                            Log.Information(string.Format(message.Replace("<br>", "\n"), "OK"));
                                        }
                                    }
                                    else
                                    {

                                        if (_lastReceiveTime == DateTime.MinValue)
                                        {
                                            Log.Error(
                                               $"Total of {_totalDefinitiveSurveysInWell} surveys failed to sync back to database from MaxSurvey server");
                                            _serverRealtimeservice.BroadcastAgentMessage($"Total of {_totalDefinitiveSurveysInWell} surveys failed to sync back to database from MaxSurvey server", MxSSaveCallerEnum.Agent);

                                        }
                                        else
                                        {
                                            _serverRealtimeservice.BroadcastAgentMessage(string.Format(message, "Failed"), MxSSaveCallerEnum.Agent);
                                            Log.Information(string.Format(message.Replace("<br>", "\n"), "Failed"));
                                        }

                                        if (!String.IsNullOrEmpty(errorMessage))
                                        {
                                            _totalInsiteSurveysAreToBeSaved = 0;
                                            _lastReceiveTime = newSurveys.Max(time => time.LastEditedTime);
                                            _serverRealtimeservice.BroadcastAgentMessage("Unable to Open the Dataset", MxSSaveCallerEnum.Agent);
                                            return;
                                        }
                                    }

                                    if (_userSettings.EnableAudio)
                                    {
                                        _serverRealtimeservice.BroadcastPlayAudioStatus(_userSettings.EnableAudio, MxSSaveCallerEnum.Agent);
                                    }
                                    _lastReceiveTime = newSurveys.Max(time => time.LastEditedTime);
                                }

                            }
                            _totalInsiteSurveys = GetTotalSurveysInInSite();

                            if (_totalDefinitiveSurveysInWell != 0 && _totalDefinitiveSurveysInWell != int.MinValue)
                            {
                                if (_totalInsiteSurveys != _totalDefinitiveSurveysInWell)
                                {
                                    if (_totalInsiteSurveysAreToBeSaved != _totalDefinitiveSurveysInWell)
                                    {
                                        ICollection<CorrectedInsiteSurvey> surveys = new List<CorrectedInsiteSurvey>();
                                        if (GetDefinitiveSurveysFromServer(out surveys, true))
                                        {
                                            if (!CheckInsiteSurveysAndWellSurveys(surveys))
                                            {
                                                ReceiveAll();
                                            }
                                        }
                                        _totalInsiteSurveysAreToBeSaved = _totalDefinitiveSurveysInWell;
                                    }
                                }
                                else
                                {
                                    _totalInsiteSurveysAreToBeSaved = 0;
                                }
                            }
                            else
                            {
                                _totalInsiteSurveysAreToBeSaved = 0;
                                CheckInsiteSurveysAndWellSurveys();
                            }
                        }
                        else
                        {
                            Log.Information("Failed to receive survey(s) from MaxSurvey server");
                            _serverRealtimeservice.BroadcastAgentMessage("Failed to receive survey(s) from MaxSurvey server", MxSSaveCallerEnum.Agent);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to receive survey(s) from MaxSurvey server and save to InSite");
                        _serverRealtimeservice.BroadcastAgentMessage("Failed to receive survey(s) from MaxSurvey server and save to InSite", MxSSaveCallerEnum.Agent);

                    }
                    finally
                    {
                        if (state != null && state is bool && ((bool)state))
                        {
                            Log.Information("Receive All Done");
                            _serverRealtimeservice.BroadcastAgentMessage("Receive All Done", MxSSaveCallerEnum.Agent);

                        }
                        _timer.Change(_timerInterval, _timerInterval);
                        _isBusy = false;
                        _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(false);
                        _semaphoreSlim.Release();
                    }
                }
            });
        }

        private bool DeleteSurveysFromDatabase(string key, List<WriteDataPacket> maxSurveyRows = null)
        {
            bool returnValue = true;
            List<DataPacket> rows = GetMaxSurveyDatasetFromInsite(key);
            if (rows != null && rows.Any())
            {
                List<WriteDataPacket> maxSurveyDeletedRows = CreateTheRowsToBeDeleted(rows, maxSurveyRows);
                if (maxSurveyDeletedRows != null && maxSurveyDeletedRows.Any())
                {
                    string err = "";
                    returnValue &= _wellMonitor.WriteRows(maxSurveyDeletedRows, false, ref err);
                }
            }
            return returnValue;
        }

        private List<WriteDataPacket> CreateTheRowsToBeDeleted(List<DataPacket> insiteRows, List<WriteDataPacket> maxSurveyRows = null)
        {
            List<WriteDataPacket> maxSurveyDeletedRows = new List<WriteDataPacket>();
            foreach (DataPacket dataPacket in insiteRows)
            {
                if (dataPacket.DataRow.ContainsKey("CazUsed") && dataPacket.DataRow["CazUsed"] != null)
                {
                    int rowPos = insiteRows.FindIndex(r => r.RowDataTime == dataPacket.RowDataTime && r.DataRow["Depth"].ToString() == dataPacket.DataRow["Depth"].ToString());
                    WriteDataPacket writeDataPacket = new WriteDataPacket();
                    if (maxSurveyRows == null)
                    {
                        maxSurveyDeletedRows.Add(CreateWritePacket(writeDataPacket, dataPacket, rowPos));
                    }
                    else if (insiteRows.Count > maxSurveyRows.Count)
                    {
                        var survey = maxSurveyRows.Where(i => i.RowDataTime == dataPacket.RowDataTime && i.DataRow["Depth"].ToString() == dataPacket.DataRow["Depth"].ToString()).FirstOrDefault();
                        if (survey != null)
                        {
                            maxSurveyDeletedRows.Add(CreateWritePacket(writeDataPacket, dataPacket, rowPos));
                        }
                    }
                }
            }
            return maxSurveyDeletedRows;
        }

        private WriteDataPacket CreateWritePacket(WriteDataPacket writeDataPacket, DataPacket dataPacket, int rowPos)
        {
            writeDataPacket.RowPosition = rowPos;
            writeDataPacket.DataRow = dataPacket.DataRow;
            writeDataPacket.Key = dataPacket.Key;
            writeDataPacket.RowDataTime = dataPacket.RowDataTime;
            writeDataPacket.ServerName = dataPacket.ServerName;
            writeDataPacket.WellID = dataPacket.WellID;
            writeDataPacket.WriteOption = WriteOptionEnum.Delete;
            return writeDataPacket;
        }

        private int GetTotalSurveysInInSite()
        {
            List<string> runs = _wellMonitor.GetWellRuns(_wellMonitor.WellID);

            if (runs.Any())
            {
                List<DataPacket> insiteMaxSurveyRows = new List<DataPacket>();
                foreach (string run in runs)
                {
                    string key = _wellMonitor.WellID + "|" + run + "|" + MxSConstants.SurveyRecordName + "|" +
                                 MxSConstants.MaxSurveySurveyDescription;
                    insiteMaxSurveyRows.AddRange(GetMaxSurveyDatasetFromInsite(key));

                    insiteMaxSurveyRows.RemoveAll(r => r.DataRow.ContainsKey("Survey Enabled") && r.DataRow["Survey Enabled"].ToString().Equals("No"));
                    //Return only MaxSurvey added surveys as users also add survey to MaxSurvey dataset which should not be deleted.
                    insiteMaxSurveyRows.RemoveAll(r => !r.DataRow.ContainsKey("CazUsed") || r.DataRow["CazUsed"] == null);
                }

                //insiteMaxSurveyRows.RemoveAll(row =>
                //{
                //    if (row.DataRow.ContainsKey("Time & Date"))
                //    {
                //        DateTime time = Convert.ToDateTime(row.DataRow["Time & Date"]);
                //        return time > _lastReceiveTime;
                //    }
                //    return false;
                //});

                return insiteMaxSurveyRows.Count();
            }

            return int.MinValue;
        }

        private List<DataPacket> GetMaxSurveyDatasetFromInsite(string key)
        {
            return _wellMonitor.GetRows(key);
        }

        private bool isNewUndefinedSurvey(MxSSurveyType surveyType, int rowPosition)
        {
            if (surveyType == MxSSurveyType.Undefined && rowPosition < 0)
                return true;
            return false;
        }

        private WriteDataPacket GetSurveyRow(string key, List<DataPacket> existingRows, CorrectedInsiteSurvey correctedInsiteSurvey)
        {
            WriteDataPacket writeDataPacket = new WriteDataPacket() { Key = key, ServerName = _wellMonitor.ServerName, WellID = _wellMonitor.WellID, DataRow = new Dictionary<string, object>() };
            try
            {
                writeDataPacket.DataRow.Add("Time & Date", correctedInsiteSurvey.DateTime);
                writeDataPacket.DataRow.Add("Depth", correctedInsiteSurvey.Depth);
                writeDataPacket.RowPosition = existingRows.FindIndex(r => r.RowDataTime == correctedInsiteSurvey.DateTime && r.DataRow["Depth"].Equals(correctedInsiteSurvey.Depth));
                if (isNewUndefinedSurvey(correctedInsiteSurvey.SurveyType, writeDataPacket.RowPosition))
                {
                    return writeDataPacket;
                }
                if (correctedInsiteSurvey.Deleted)
                {
                    writeDataPacket.WriteOption = WriteOptionEnum.Delete;
                    return writeDataPacket;
                }
                writeDataPacket.WriteOption = writeDataPacket.RowPosition >= 0 ? WriteOptionEnum.Update : WriteOptionEnum.Add;
                if (correctedInsiteSurvey.SolInc.HasValue)
                {
                    writeDataPacket.DataRow.Add("Inclination", correctedInsiteSurvey.SolInc);
                }
                if (correctedInsiteSurvey.SolAzm.HasValue)
                {
                    writeDataPacket.DataRow.Add("Azimuth", correctedInsiteSurvey.SolAzm);
                }
                writeDataPacket.DataRow.Add("Survey Type", correctedInsiteSurvey.AzimuthType.GetDescription());
                if (correctedInsiteSurvey.SurveyType == MxSSurveyType.Undefined)
                {
                    writeDataPacket.DataRow.Add("Survey Enabled", "No");
                }
                else
                {
                    writeDataPacket.DataRow.Add("Survey Enabled", correctedInsiteSurvey.Enabled ? "Yes" : "No");
                }
                if (correctedInsiteSurvey.Gx.HasValue)
                {
                    writeDataPacket.DataRow.Add("Gx", correctedInsiteSurvey.Gx.Value);
                }
                if (correctedInsiteSurvey.Gy.HasValue)
                {
                    writeDataPacket.DataRow.Add("Gy", correctedInsiteSurvey.Gy.Value);
                }
                if (correctedInsiteSurvey.Gz.HasValue)
                {
                    writeDataPacket.DataRow.Add("Gz", correctedInsiteSurvey.Gz.Value);
                }
                if (correctedInsiteSurvey.SolGt.HasValue)
                {
                    writeDataPacket.DataRow.Add("Gtotal", correctedInsiteSurvey.SolGt.Value);
                }

                if (correctedInsiteSurvey.Bx.HasValue)
                {
                    writeDataPacket.DataRow.Add("Bx", correctedInsiteSurvey.Bx.Value);
                }
                if (correctedInsiteSurvey.By.HasValue)
                {
                    writeDataPacket.DataRow.Add("By", correctedInsiteSurvey.By.Value);
                }
                if (correctedInsiteSurvey.Bz.HasValue)
                {
                    writeDataPacket.DataRow.Add("Bz", correctedInsiteSurvey.Bz.Value);
                }
                if (correctedInsiteSurvey.BtMeasured.HasValue)
                {
                    writeDataPacket.DataRow.Add("Btotal", correctedInsiteSurvey.BtMeasured.Value);
                }
                if (correctedInsiteSurvey.SolBz.HasValue)
                {
                    writeDataPacket.DataRow.Add("Bz Calculated", correctedInsiteSurvey.SolBz.Value);
                }
                if (correctedInsiteSurvey.SolBt.HasValue)
                {
                    writeDataPacket.DataRow.Add("Btotal Calc", correctedInsiteSurvey.SolBt.Value);
                }
                if (correctedInsiteSurvey.Temperature.HasValue)
                {
                    writeDataPacket.DataRow.Add("Temperature", correctedInsiteSurvey.Temperature.Value);
                }
                if (correctedInsiteSurvey.SolAzmLc.HasValue)
                {
                    writeDataPacket.DataRow.Add("Azimuth/Raw", correctedInsiteSurvey.SolAzmLc.Value);
                }
                if (correctedInsiteSurvey.SolAzmSc.HasValue)
                {
                    writeDataPacket.DataRow.Add("Azimuth/Amb1", correctedInsiteSurvey.SolAzmSc.Value);
                }
                if (correctedInsiteSurvey.DipMeasured.HasValue)
                {
                    writeDataPacket.DataRow.Add("Dip, measured", correctedInsiteSurvey.DipMeasured.Value);
                }
                if (correctedInsiteSurvey.SolDip.HasValue)
                {
                    writeDataPacket.DataRow.Add("Dip, calculated", correctedInsiteSurvey.SolDip.Value);
                }
                if (correctedInsiteSurvey.GravityToolFace.HasValue)
                {
                    writeDataPacket.DataRow.Add("Toolface Grav", correctedInsiteSurvey.GravityToolFace.Value);
                }
                if (correctedInsiteSurvey.ToolfaceOffset.HasValue)
                {
                    writeDataPacket.DataRow.Add("Toolface Offset", correctedInsiteSurvey.ToolfaceOffset.Value);
                }
                writeDataPacket.DataRow.Add("Pump Status", correctedInsiteSurvey.PumpStatus.GetDescription());
                writeDataPacket.DataRow.Add("IncSolution", correctedInsiteSurvey.IcarusSolution);
                writeDataPacket.DataRow.Add("AzSolution", correctedInsiteSurvey.CazandraSolution);
                writeDataPacket.DataRow.Add("Service", correctedInsiteSurvey.Service);
                writeDataPacket.DataRow.Add("IcaUsed", correctedInsiteSurvey.IcaUsed);
                writeDataPacket.DataRow.Add("CazUsed", correctedInsiteSurvey.CazUsed);

                if (correctedInsiteSurvey.BtQcDelta.HasValue)
                {
                    writeDataPacket.DataRow.Add("BTQCDelta", correctedInsiteSurvey.BtQcDelta.Value);
                }
                if (correctedInsiteSurvey.DipQcDelta.HasValue)
                {
                    writeDataPacket.DataRow.Add("DipQCDelta", correctedInsiteSurvey.DipQcDelta.Value);
                }
                if (correctedInsiteSurvey.BtQcLimit.HasValue)
                {
                    writeDataPacket.DataRow.Add("BTQCLimit", correctedInsiteSurvey.BtQcLimit.Value);
                }
                if (correctedInsiteSurvey.DipQcLimit.HasValue)
                {
                    writeDataPacket.DataRow.Add("DipQCLimit", correctedInsiteSurvey.DipQcLimit.Value);
                }
                if (correctedInsiteSurvey.DistanceToBit.HasValue)
                {
                    writeDataPacket.DataRow.Add("Dist From Bit", correctedInsiteSurvey.DistanceToBit.Value);
                }
                if (correctedInsiteSurvey.NomGt.HasValue)
                {
                    writeDataPacket.DataRow.Add("Gravity Field", correctedInsiteSurvey.NomGt.Value);
                }
                if (correctedInsiteSurvey.NomGrid.HasValue)
                {
                    writeDataPacket.DataRow.Add("Grid Correction", correctedInsiteSurvey.NomGrid.Value);
                }
                if (correctedInsiteSurvey.Declination.HasValue)
                {
                    writeDataPacket.DataRow.Add("Magnetic Decl", correctedInsiteSurvey.Declination.Value);
                }
                if (correctedInsiteSurvey.NomDip.HasValue)
                {
                    writeDataPacket.DataRow.Add("Magnetic Dip", correctedInsiteSurvey.NomDip.Value);
                }
                if (correctedInsiteSurvey.NomBt.HasValue)
                {
                    writeDataPacket.DataRow.Add("Magnetic Field", correctedInsiteSurvey.NomBt.Value);
                }

                if (correctedInsiteSurvey.NorthReference.HasValue)
                {
                    if (correctedInsiteSurvey.NorthReference == MxSNorthReference.Grid)
                    {
                        writeDataPacket.DataRow.Add("North Reference", 2);
                    }
                    else if (correctedInsiteSurvey.NorthReference == MxSNorthReference.Magnetic)
                    {
                        writeDataPacket.DataRow.Add("North Reference", 0);
                    }
                    else if (correctedInsiteSurvey.NorthReference == MxSNorthReference.True)
                    {
                        writeDataPacket.DataRow.Add("North Reference", 1);
                    }
                }
                writeDataPacket.DataRow.Add("IPM", correctedInsiteSurvey.Ipm ?? string.Empty);
                writeDataPacket.DataRow.Add("SigmaQC", correctedInsiteSurvey.Sigma ?? 0);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to get write data packet: {ex.Message}");
                _serverRealtimeservice.BroadcastAgentMessage($"Failed to get write data packet: {ex.Message}", MxSSaveCallerEnum.Agent);
            }
            return writeDataPacket;
        }

        private bool WriteSurveysToDatabase(List<CorrectedInsiteSurvey> surveys, string wellname, string runNumber, string recordName, string description, ref string errMsg)
        {
            bool returnValue = true;
            string deletedRecordsMessage = String.Empty;
            if (surveys != null && surveys.Any())
            {
                string key = wellname + "|" + runNumber + "|" + recordName + "|" + description;
                List<DataPacket> rows = GetMaxSurveyDatasetFromInsite(key);
                List<WriteDataPacket> maxSurveyRows = new List<WriteDataPacket>();
                foreach (CorrectedInsiteSurvey insiteSurvey in surveys)
                {
                    var result = GetSurveyRow(key, rows, insiteSurvey);
                    if (insiteSurvey.SurveyType == MxSSurveyType.Definitive && CheckSurveyIsIdenticalDuplicate(surveys, insiteSurvey))
                    {
                        maxSurveyRows.Add(result);
                    }
                    else
                    {
                        if (result.RowPosition >= 0)
                        {
                            result.WriteOption = WriteOptionEnum.Delete;
                            maxSurveyRows.Add(result);
                        }
                    }
                }
                if (maxSurveyRows.Count > 0)
                {
                    if (_lastReceiveTime == DateTime.MinValue)
                    {
                        DeleteAllDefinitiveSurveysFromInsite(runNumber, recordName);
                        maxSurveyRows.ForEach(r => r.WriteOption = WriteOptionEnum.Add);
                    }
                    returnValue &= _wellMonitor.WriteRows(maxSurveyRows, false, ref errMsg);
                }
                else
                {
                    returnValue = false;
                }

                if (!string.IsNullOrEmpty(deletedRecordsMessage))
                {
                    Log.Information($"deletedRecordsMessage is - {deletedRecordsMessage} ");
                    _serverRealtimeservice.BroadcastAgentMessage(deletedRecordsMessage, MxSSaveCallerEnum.Agent);
                }
            }
            return returnValue;
        }

        private bool CheckSurveyIsIdenticalDuplicate(ICollection<CorrectedInsiteSurvey> surveys, CorrectedInsiteSurvey survey)
        {
            var identicalDuplicateCount = surveys.Count(rawSurvey =>
                rawSurvey.Gx.CompareDouble(survey.Gx)
                && rawSurvey.Gy.CompareDouble(survey.Gy)
                && rawSurvey.Gz.CompareDouble(survey.Gz)
                && rawSurvey.Bx.CompareDouble(survey.Bx)
                && rawSurvey.By.CompareDouble(survey.By)
                && rawSurvey.Bz.CompareDouble(survey.Bz)
                && Math.Abs((rawSurvey.DateTime - survey.DateTime).TotalSeconds) <= limitTimeRangeSecond
                && Math.Abs(rawSurvey.Depth - survey.Depth) <= limitDepthRangeFeet);

            return identicalDuplicateCount <= 1;
        }

        private bool WriteNewSurveysToDatabase(ICollection<CorrectedInsiteSurvey> newSurveys, ref string errorMsg)
        {
            bool returnValue = true;
            List<string> runNumbers = newSurveys.Select(s => s.RunNumber).ToList().Distinct().ToList();
            //Below code might delete other surveys in realtime scenario, hence commenting for now 
            //List<string> runs = _wellMonitor.GetWellRuns(_wellMonitor.WellID);
            //List<string> deletedRunsList = runs.Except(runNumbers).ToList();

            //if (deletedRunsList.Any())
            //{
            //    foreach (string run in deletedRunsList)
            //    {
            //        DeleteAllDefinitiveSurveysFromInsite(run, Constants.SurveyRecordName);
            //    }
            //}
            foreach (string runNumber in runNumbers)
            {
                var surveysInRun = newSurveys.FirstOrDefault(survey => survey.RunNumber == runNumber);
                if (surveysInRun != null)
                {
                    var enabledSurveys = (from survey in newSurveys where survey.Enabled && survey.RunNumber == runNumber select survey).ToList();
                    returnValue &= WriteSurveysToDatabase(enabledSurveys, _wellMonitor.WellID, runNumber, MxSConstants.SurveyRecordName, MxSConstants.MaxSurveySurveyDescription, ref errorMsg);
                    var disabledSurveys = (from survey in newSurveys where !survey.Enabled && survey.RunNumber == runNumber select survey).ToList();
                    returnValue &= WriteSurveysToDatabase(disabledSurveys, _wellMonitor.WellID, runNumber, MxSConstants.SurveyDisabledRecordName, MxSConstants.MaxSurveySurveyDescription, ref errorMsg);
                }
            }
            return returnValue;
        }

        private string BuildMessageForDisplay(ICollection<CorrectedInsiteSurvey> newSurveys)
        {
            string message = "";
            foreach (CorrectedInsiteSurvey survey in newSurveys)
            {
                if (survey.SurveyType == MxSSurveyType.Definitive )
                {
                    string depthUnitName = "";
                    double displayDepthValue = _wellMonitor.GetDisplayValue(survey.Depth, "Depth", ref depthUnitName);
                    if (message != "")
                    {
                        message += "<br>";
                    }
                    message += "Saved to ADI {0} : " + string.Format("DateTime: {0} Depth: {1} {2} Is Enabled: {3}",
                                   survey.DateTime.ToString(MxSConstants.DateTimeFormat), displayDepthValue, depthUnitName,
                                   survey.Enabled);
                }
            }

            return message;
        }

        private bool GetDefinitiveSurveysFromServer(out ICollection<CorrectedInsiteSurvey> surveys, bool isReceiveAll = false)
        {
            Console.WriteLine("Test 6");
            _totalDefinitiveSurveysInWell = int.MinValue;
            var result = isReceiveAll ? RetrieveSurveys(_wellMonitor.WellID, DateTime.MinValue, out surveys) : RetrieveSurveys(_wellMonitor.WellID, _lastReceiveTime, out surveys);
            Console.WriteLine("Test 7");
            if (result == null)
            {
                Log.Information("Failed to retrieve survey(s) from MaxSurvey server");
                _serverRealtimeservice.BroadcastAgentMessage("Failed to retrieve survey(s) from MaxSurvey server", MxSSaveCallerEnum.Agent);
                return false;
            }
            Console.WriteLine("Test 8");
            if (!result.Success)
            {
                if (result.Data == null || result.Data.ErrorCode != MxSSurveySubmissionErrorCodes.WellNotExisted)
                {
                    if (string.IsNullOrEmpty(result.Message) || !result.Message.Contains("trying to get instance of type ILogger, key \"EnterpriseLogger\""))
                    {
                        Log.Information($"Failed to retrieve survey(s) from MaxSurvey server\n{result.Message}");
                        _serverRealtimeservice.BroadcastAgentMessage($"Failed to retrieve survey(s) from MaxSurvey server\n{result.Message}", MxSSaveCallerEnum.Agent);
                    }
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Test 9");
                _totalDefinitiveSurveysInWell = result.Data.TotalDefinitiveCorrectedSurveysInWell;
                var reprocessSurveyCount = surveys.Count(survey => survey.SurveyStatus == MxSSurveyStatus.BackCorrected);
                if (reprocessSurveyCount > 0)
                {
                    Log.Information($"{reprocessSurveyCount} survey(s) are reprocessed survey(s)");
                    _serverRealtimeservice.BroadcastAgentMessage($"{reprocessSurveyCount} survey(s) are reprocessed survey(s)", MxSSaveCallerEnum.Agent);
                }
                var definitiveCount = surveys.Count(survey => survey.SurveyType == MxSSurveyType.Definitive);
                if (definitiveCount > 0)
                {
                    Log.Information($"Received {definitiveCount} survey(s) from MaxSurvey server");
                    _serverRealtimeservice.BroadcastAgentMessage($"Received {definitiveCount} survey(s) from MaxSurvey server", MxSSaveCallerEnum.Agent);
                    Console.WriteLine($"Test 10 - {definitiveCount}");
                }

                if (!_isWellPinned)
                {
                    try
                    {
                        var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetWellWithInsiteId);
                        request.AddUrlSegment("insitewellid", _wellMonitor.WellID);
                        ResultObject<Well> wellResult = _mxSWebAppCommunicator.Execute<ResultObject<Well>>(request, _token);
                        //ResultObject<Well> wellResult = _mxSWebAppCommunicator.GetServerResponse<Well>($"{MxSWebAppEndPointConstants.GetWellWithInsiteId.Replace("{insitewellid}", _wellMonitor.WellID)}", _token);
                        Console.WriteLine($"Get the Well from server {wellResult?.Data?.Name}");
                        if (wellResult != null && wellResult.Success && wellResult.Data != null)
                        {
                            PingWellToAppTracker(_wellMonitor.GetWellData());
                            _clientRealtimeservice.Pin(new List<string> { wellResult.Data.Id.ToString() });
                            _isWellPinned = true;
                        }
                        Console.WriteLine("PingWellToAppTracker is completed");
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to Pin Well.");
                        _serverRealtimeservice.BroadcastAgentMessage("Failed to Pin Well.", MxSSaveCallerEnum.Agent);
                    }
                }
                Console.WriteLine("Test 11");
            }
            return true;
        }

        private void UpdateToken()
        {
            string token = string.Empty;
            if (_httpContextAccessor?.HttpContext != null)
                token = RequestInfoHelper.GetToken(_httpContextAccessor.HttpContext);
            if (!string.IsNullOrEmpty(token))
                _token = token;
        }

        #endregion PrivateMethods

        #region AppTrackerSupportMethods

        private void PingWellToAppTracker(Well mxAWellInformation)
        {
            try
            {
                _appTrackerService.StartPing(GetApplicationRegisterInfo(mxAWellInformation), NotificationHandler);
            }
            catch (Exception ex)
            {

            }
        }

        private void StopPingToAppTracker(AppInstanceKey key)
        {
            try
            {
                _appTrackerService.StopPing(key);
            }
            catch (Exception)
            {

            }
        }

        private AppInstanceKey GetAppInstanceKey(Guid wellIdentifierInformation)
        {
            return new AppInstanceKey()
            {
                AppName = "MaxSurvey",
                AppVersion = GetType().Assembly.GetName().Version.ToString(),
                ComputerName = Dns.GetHostName(),
                WellId = wellIdentifierInformation.ToString()
            };
        }

        void NotificationHandler(AppPing appPing)
        {
            //Handle error messsage
        }
        private ApplicationRegisterInfo GetApplicationRegisterInfo(Well mxAWellInformation)
        {
            Dictionary<String, string> set1 = new Dictionary<string, string>()
              {
                  {"km1", "vm1" },
                  { "km2", "vm2" }
              };


            return new ApplicationRegisterInfo()
            {
                AppInstanceInfos = new List<AppInstanceInfo>()
                {
                    new AppInstanceInfo()
                    {
                        AppName = "MaxSurvey",
                        AppVersion = GetType().Assembly.GetName().Version.ToString(),
                        ComputerName = Dns.GetHostName(),
                        Country = mxAWellInformation?.Country,
                        CustomerName =mxAWellInformation?.Customer,
                        JobNumber = mxAWellInformation?.JobNumber,
                        Latitude = mxAWellInformation.Latitude,
                        Longitude = mxAWellInformation.Longitude,
                        PSL = PSLEnum.SDS,
                        Region = HALRegionEnum.AP,
                        RigName = mxAWellInformation.Rig,
                        WellId = mxAWellInformation.Name,
                        AppAdditionalDetails = GZipCompression.SerializeAndCompress(set1)
                    }
                },
                PeriodInMins = 6,
                ClientId = AppTrackerConfiguration.AppTrackerOktaCredentials.ClientId,
                ClientSecret = AppTrackerConfiguration.AppTrackerOktaCredentials.ClientSecret
            };
        }

        #endregion AppTrackerSupportMethods

        #region MemoryCleanUp

        private void Cleanup()
        {
            if (_memoryCleaner != null)
            {
                _memoryCleaner.Initialize();
            }
        }

        #endregion MemoryCleanUp
    }
}

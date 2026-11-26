using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Common.Models.Surveys;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.ObsoleteResponses;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Extensions;
using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Models.ASA;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models.ObsoleteResponses;
using System.ComponentModel.Composition;
using MaxSurvey.Agent.Infrastructure.Events;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Agent.Infrastructure.Extensions;
using Microsoft.Practices.Prism.Logging;
using System.Net.Http;
using MaxSurvey.Agent.Common.Helpers;
using Microsoft.AspNetCore.Http;
using System.Threading;
using MaxSurvey.Agent.Infrastructure.Helpers;
using Serilog;
using System.Collections;
using Newtonsoft.Json;
using RestSharp;

namespace MaxSurvey.Agent.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(ISendService))]
    public class SendService : ISendService
    {
        private readonly IWellMonitor _wellMonitor;
        private readonly IUserSettings _userSettings;
        private readonly IAudioPlayer _audioPlayer;
        private readonly IRigTimeProvider _rigTimeProvider;
        private IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private readonly ISurveyDataSchemaProvider _surveyDataSchemaProvider;
        private readonly IServerRealtimeService _clientRealtimeservice;
        private readonly IEventAggregator _eventAggregator;
        private object _wellServiceLock = new object();
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<SendService> _logger;
        private readonly object _sendLock = new object();
        private string _token = "";

        private readonly SemaphoreSlim _semaphoresendLock = new SemaphoreSlim(1);
        private readonly IMemoryCleanerHelper _memoryCleaner;
        private readonly IIfsService _ifsService;
        private readonly ISagInputService _sagInputService;

        [ImportingConstructor]
        public SendService(ILoggerFactory loggerFactory, IWellMonitor wellMonitor, ISurveyDataSchemaProvider surveyDataSchemaProvider,
            IUserSettings userSettings, IAudioPlayer audioPlayer, IMxSWebAppCommunicator mxSWebAppCommunicator,
            IRigTimeProvider rigTimeProvider, IServerRealtimeService mxSClientRealtimeservice,
            IEventAggregator eventAggregator, IHttpContextAccessor httpContextAccessor, IMemoryCleanerHelper memoryCleaner,
            IIfsService ifsService, ISagInputService sagInputService)
        {
            _logger = loggerFactory.CreateLogger<SendService>();
            _wellMonitor = wellMonitor;
            _userSettings = userSettings;
            _audioPlayer = audioPlayer;
            _rigTimeProvider = rigTimeProvider;
            _eventAggregator = eventAggregator;
            _clientRealtimeservice = mxSClientRealtimeservice;
            _httpContextAccessor = httpContextAccessor;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _surveyDataSchemaProvider = surveyDataSchemaProvider;
            _memoryCleaner = memoryCleaner;
            _ifsService = ifsService;
            _sagInputService = sagInputService;
            UpdateToken();
            //Cleanup();
        }

        private bool _isBusy = false;
        public bool IsBusy
        {
            get
            {
                return _isBusy;
            }
        }

        #region Public methods
        public async Task InitSend(bool EnableSend)
        {
            await Task.Run(() =>
            {
                UpdateToken();
                if (EnableSend)
                {
                    StartSendService();
                }
                else
                {
                    StopSendService();
                }
            });
        }

        public void StartSendService()
        {
            UpdateToken();
            if (Start())
            {
                //if (_token == null || _token == "")
                //{
                //    if (_httpContextAccessor?.HttpContext != null)
                //        _token = RequestInfoHelper.GetToken(_httpContextAccessor.HttpContext);
                //}
                Log.Information("Send service enabled successfully");
                _clientRealtimeservice.BroadcastAgentMessage("Send service enabled successfully", MxSSaveCallerEnum.Agent);
            }
            else
            {
                Log.Information(string.Format("Send service enable failed "));
                _clientRealtimeservice.BroadcastAgentMessage("Send service enable failed ", MxSSaveCallerEnum.Agent);
            }
        }

        public void StopSendService()
        {
            UpdateToken();
            if (Stop())
            {
                Log.Information("Send service disabled successfully");
                _clientRealtimeservice.BroadcastAgentMessage("Send service disabled successfully", MxSSaveCallerEnum.Agent);
            }
            else
            {
                Log.Information("Send service disable failed");
                _clientRealtimeservice.BroadcastAgentMessage("Send service disable failed", MxSSaveCallerEnum.Agent);
            }
        }

        public void SendAll()
        {
            UpdateToken();
            Task.Run(async () =>
            {
                await _semaphoresendLock.WaitAsync();
                Console.WriteLine("Test SendAll - 1");
                lock (_sendLock)
                {
                    Console.WriteLine("Test SendAll - 2");
                    _isBusy = true;
                    _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(true);
                    try
                    {
                        Log.Information("Send All started");
                        _clientRealtimeservice.BroadcastAgentMessage("Send All started", MxSSaveCallerEnum.Agent);
                        List<DataPacket> rows = new List<DataPacket>();
                        List<string> runs = _wellMonitor.GetWellRuns(_wellMonitor.WellID);
                        if (runs != null)
                        {
                            foreach (string run in runs)
                            {
                                string key = _wellMonitor.WellID + "|" + run + "|" + MxSConstants.SurveyRecordName + "|" +
                                             MxSConstants.SurveyDescription;
                                rows.AddRange(_wellMonitor.GetRows(key));
                            }
                        }
                        if (rows == null || rows.Count <= 0)
                        {
                            Log.Information("No surveys to send to MaxSurvey server");
                            _clientRealtimeservice.BroadcastAgentMessage("No surveys to send to MaxSurvey server", MxSSaveCallerEnum.Agent);
                        }
                        else
                        {
                            Console.WriteLine("Test SendAll - 3");
                            SendAllSurveys(rows);
                            Console.WriteLine("Test SendAll - 4");
                        }

                        // After surveys are sent, process IFS data if IFS is enabled
                        if (_userSettings.EnableIfs && !string.IsNullOrWhiteSpace(_userSettings.IfsRecordName) && !string.IsNullOrWhiteSpace(_userSettings.IfsDescription))
                        {
                            try
                            {
                                string well = _wellMonitor.WellID;
                                string run = _wellMonitor.RunNumber;
                                Log.Information("SendAll: Submitting IFS data for '{RecordName}/{Description}'", _userSettings.IfsRecordName, _userSettings.IfsDescription);
                                _clientRealtimeservice.BroadcastAgentMessage(
                                    $"SendAll: Processing IFS for '{_userSettings.IfsRecordName}/{_userSettings.IfsDescription}'", MxSSaveCallerEnum.Agent);

                                var ifsResult = _ifsService.SubmitIfsToWebApp(well, run, _userSettings.IfsRecordName, _userSettings.IfsDescription, _token);
                                if (ifsResult.Success)
                                {
                                    Log.Information("SendAll: IFS processing completed successfully");
                                    _clientRealtimeservice.BroadcastAgentMessage("SendAll: IFS processing completed successfully", MxSSaveCallerEnum.Agent);
                                }
                                else
                                {
                                    Log.Warning("SendAll: IFS processing failed: {Message}", ifsResult.Message);
                                    _clientRealtimeservice.BroadcastAgentMessage($"SendAll: IFS processing failed: {ifsResult.Message}", MxSSaveCallerEnum.Agent);
                                }
                            }
                            catch (Exception ifsEx)
                            {
                                Log.Error(ifsEx, "SendAll: IFS processing error");
                                _clientRealtimeservice.BroadcastAgentMessage($"SendAll: IFS processing error: {ifsEx.Message}", MxSSaveCallerEnum.Agent);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Send All Failed");
                        _clientRealtimeservice.BroadcastAgentMessage("Send All Failed", MxSSaveCallerEnum.Agent);
                    }
                    finally
                    {
                        _isBusy = false;
                        _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(false);
                        _semaphoresendLock.Release();
                    }
                }
            });
        }

        #endregion Public methods

        #region SupportMethods

        private bool Start()
        {
            try
            {
                SubscribeToWellMonitorEvents();
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to start well monitoring for data: " + ex.Message);
                _clientRealtimeservice.BroadcastAgentMessage("Failed to start well monitoring for data: " + ex.Message, MxSSaveCallerEnum.Agent);
                return false;
            }
        }

        private bool Stop()
        {
            try
            {
                UnSubscribeToWellMonitorEvents();
                if (_rigTimeProvider != null)
                    _rigTimeProvider.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to stop well monitoring for data");
                _clientRealtimeservice.BroadcastAgentMessage("Failed to stop well monitoring for data", MxSSaveCallerEnum.Agent);
                return false;
            }
        }

        private void Cleanup()
        {
            if (_memoryCleaner != null)
            {
                _memoryCleaner.Initialize();
            }
        }

        private void SubscribeToWellMonitorEvents()
        {
            _eventAggregator.GetEvent<RealtimeDataEvent>().SubscribeAfterUnsubscribe(RealtimeDataHandler);
            _eventAggregator.GetEvent<RecordChangeEvent>().SubscribeAfterUnsubscribe(RecordDataChangeHandler);
        }

        private void UnSubscribeToWellMonitorEvents()
        {
            _eventAggregator.GetEvent<RealtimeDataEvent>().Unsubscribe(RealtimeDataHandler);
            _eventAggregator.GetEvent<RecordChangeEvent>().Unsubscribe(RecordDataChangeHandler);
        }

        private bool IsSagCorrectedDescription(string description)
        {
            // When user has configured a custom sag description it is the exclusive trigger source.
            // The hardcoded constants are ignored so that only the user's chosen record fires SendAll.
            if (_userSettings.EnableSagMonitoring && !string.IsNullOrWhiteSpace(_userSettings.SagDescription))
            {
                return description.Equals(_userSettings.SagDescription.Trim(), StringComparison.OrdinalIgnoreCase);
            }
            // No custom description configured — fall back to the hardcoded defaults.
            return description.Equals(MxSConstants.SagCorrectedRecordDescription, StringComparison.OrdinalIgnoreCase) ||
                   description.Equals(MxSConstants.SagCorrectedRecordAdvancedDescription, StringComparison.OrdinalIgnoreCase);
        }

        private void RecordDataChangeHandler(List<DataPacket> data)
        {
            if (data.Any())
            {
                if (IsSagCorrectedDescription(GetDescriptionFromKey(data[0].Key)))
                {
                    SendAll();
                }
                else
                {
                    Task.Run(async () =>
                    {
                        await _semaphoresendLock.WaitAsync();
                        lock (_sendLock)
                        {
                            _isBusy = true;
                            _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(true);
                            try
                            {
                                SendAllSurveys(data);
                            }
                            finally
                            {
                                _isBusy = false;
                                _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(false);
                                //Memory clean Purpose
                                data.Clear();

                                _semaphoresendLock.Release();
                            }
                        }
                    });
                }
            }
        }

        private void RealtimeDataHandler(DataPacket data)
        {
            Log.Information("RealtimeDataHandler method is called");
            if (IsSagCorrectedDescription(GetDescriptionFromKey(data.Key)))
            {
                SendAll();
            }
            else
            {
                Task.Run(async () =>
                {
                    await _semaphoresendLock.WaitAsync();
                    lock (_sendLock)
                    {
                        _isBusy = true;
                        _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(true);
                        try
                        {
                            if (_surveyDataSchemaProvider.GetSurveyKeysToMonitor().Contains(GetRecordDescriptionKey(data.Key)))
                            {
                                RawSurvey survey = GetRawSurvey(data);
                                if (survey.Azimuth.HasValue && survey.Inclination.HasValue)
                                {
                                    List<SendData> sendRow = new List<SendData>() { new SendData() { WellID = data.WellID, RunNumber = GetRunFromKey(data.Key), RawSurveys = new List<RawSurvey>() { survey } } };
                                    SendSurveys(sendRow, false);
                                }

                            }
                        }
                        finally
                        {
                            _isBusy = false;
                            _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(false);
                            _semaphoresendLock.Release();
                        }
                    }
                });
            }
        }

        private string GetDescriptionFromKey(string key)
        {
            string[] parameters = key.Split('|');
            if (parameters.Length == 4)
            {
                return parameters[3];
            }
            return "";
        }

        private void SendAllSurveys(List<DataPacket> data)
        {
            //Kiran - The index zero is hard coded but need to be expanded once we have more records.
            if (data.Count > 0)
            {
                List<SendData> sendRows = new List<SendData>();
                foreach (DataPacket packet in data)
                {
                    string packetRunNumber = GetRunFromKey(packet.Key);
                    SendData row = sendRows.FirstOrDefault(sr => sr.WellID == packet.WellID && sr.RunNumber == packetRunNumber);
                    if (row == null)
                    {
                        row = new SendData() { WellID = packet.WellID, RunNumber = packetRunNumber, RawSurveys = new List<RawSurvey>() };
                        sendRows.Add(row);
                    }
                    row.RawSurveys.Add(GetRawSurvey(packet));
                }
                SendSurveys(sendRows, true);
            }
        }

        private void SendSurveys(List<SendData> sendRows, bool isSendAll)
        {
            try
            {
                lock (_wellServiceLock)
                {
                    InsiteWellSet insiteWellSet = GetWellSet(sendRows, isSendAll);
                    FilterInvalidSurvey(insiteWellSet);
                    LogSendMessage(insiteWellSet, isSendAll);
                    ResultObject<SubmitSurveysResponse> result = SubmitSurveys(insiteWellSet);
                    if (result != null)
                    {
                        ProcessSendResult(insiteWellSet, result, isSendAll);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to send sync the survey(s) to MaxSurvey server");
                _clientRealtimeservice.BroadcastAgentMessage("Failed to send sync the survey(s) to MaxSurvey server", MxSSaveCallerEnum.Agent);
            }
        }


        private ResultObject<SubmitSurveysResponse> SubmitSurveys(InsiteWellSet insiteWellSet)
        {
            lock (_wellServiceLock)
            {
                SurveysSubmission surveysToSend = insiteWellSet.GetSurveysToSubmit();

                var request = _mxSWebAppCommunicator.CreateRequest(Method.POST, MxSWebAppEndPointConstants.SubmitSurveys);
                var json = JsonConvert.SerializeObject(surveysToSend);
                request.AddParameter("application/json; charset=utf-8", json, ParameterType.RequestBody);
                request.RequestFormat = DataFormat.Json;
                return _mxSWebAppCommunicator.Execute<ResultObject<SubmitSurveysResponse>>(request,_token);
                // return _mxSWebAppCommunicator.PostServerAsync<SubmitSurveysResponse>($"{MxSWebAppEndPointConstants.SubmitSurveys}", surveysToSend, _token).Result;
            }
        }

        private InsiteWellSet GetWellSet(List<SendData> rowsToSend, bool isSendAll)
        {
            List<SurveyInfo> surveyInfos = new List<SurveyInfo>();
            foreach (SendData row in rowsToSend)
            {
                foreach (RawSurvey rawSurvey in row.RawSurveys)
                {
                    if (!isSendAll)
                        UpdateRigTimeoffset(rawSurvey);
                    surveyInfos.Add(new SurveyInfo(row.WellID, row.RunNumber, rawSurvey));
                }
                UpdateSagInclination(surveyInfos);
            }
            InsiteWellSet insiteWellSet = GetWellSet(surveyInfos);
            return insiteWellSet;
        }

        private void UpdateSagInclination(List<SurveyInfo> surveyInfos)
        {
            //Kiran - Read only DateTime and Inclination columns 
            Dictionary<string, List<DataPacket>> sagCorrectedRowsForAllWellRuns = new Dictionary<string, List<DataPacket>>();
            foreach (SurveyInfo surveyInfo in surveyInfos)
            {
                List<DataPacket> sagCorrectedRows = null;
                string surveyInfoKey = surveyInfo.WellId + "|" + surveyInfo.RunNumber;
                if (!sagCorrectedRowsForAllWellRuns.ContainsKey(surveyInfoKey))
                {
                    if (_userSettings.EnableSagMonitoring && !string.IsNullOrWhiteSpace(_userSettings.SagDescription))
                    {
                        // User has configured a custom sag description — read exclusively from it, no fallbacks.
                        sagCorrectedRows = _wellMonitor.GetRows(surveyInfoKey + "|" + MxSConstants.SurveyRecordName + "|" + _userSettings.SagDescription.Trim());
                    }
                    else
                    {
                        // No custom description configured — use hardcoded defaults.
                    sagCorrectedRows = _wellMonitor.GetRows(surveyInfoKey + "|" + MxSConstants.SurveyRecordName + "|" + MxSConstants.SagCorrectedRecordDescription);
                    if (sagCorrectedRows == null || sagCorrectedRows.Count <= 0)
                    {
                        sagCorrectedRows = _wellMonitor.GetRows(surveyInfoKey + "|" + MxSConstants.SurveyRecordName + "|" + MxSConstants.SagCorrectedRecordAdvancedDescription);
                    }
                    }
                    sagCorrectedRowsForAllWellRuns.Add(surveyInfoKey, sagCorrectedRows);
                }
                else
                {
                    sagCorrectedRows = sagCorrectedRowsForAllWellRuns[surveyInfoKey];
                }
                if (sagCorrectedRows != null && sagCorrectedRows.Any())
                {
                    DataPacket sagCorrectedPacket = sagCorrectedRows.FirstOrDefault(d => surveyInfo.RawSurvey.DateTime == d.RowDataTime);
                    if (sagCorrectedPacket != null && sagCorrectedPacket.DataRow.ContainsKey(MxSConstants.SagCorrectedInclinationVarName))
                    {
                        double sagValue = Convert.ToDouble(sagCorrectedPacket.DataRow[MxSConstants.SagCorrectedInclinationVarName]);
                        surveyInfo.RawSurvey.SagInclination = sagValue >= 0 ? sagValue : (double?)null;
                    }
                }
            }
            //memory clean purpose
            sagCorrectedRowsForAllWellRuns.Values.ToList().Clear();
            sagCorrectedRowsForAllWellRuns.Clear();
        }

        private InsiteWellSet GetWellSet(List<SurveyInfo> surveys)
        {
            var well = new InsiteWellSet { RunSet = new List<InsiteRunSet>() };
            if (surveys == null || !surveys.Any())
                return well;
            well.InsiteWellId = _wellMonitor.WellID;
            foreach (var survey in surveys)
            {
                var run = well.RunSet.FirstOrDefault(item => item.RunNumber == survey.RunNumber);
                if (run == null)
                {
                    run = new InsiteRunSet { RunNumber = survey.RunNumber, SurveySet = new List<InsiteSurveySet>() };
                    well.RunSet.Add(run);
                }
                run.SurveySet.Add(new InsiteSurveySet { Survey = survey.RawSurvey, SurveyId = survey.SurveyId });
            }
            return well;
        }

        private void UpdateRigTimeoffset(RawSurvey rawSurvey)
        {
            DateTime? atomicDateTime = GetAtomicTime().Data;
            DateTime? rigDateTime = _rigTimeProvider.GetRigDateTime();
            TimeSpan? timeOffset = null;
            if (rigDateTime != null && atomicDateTime != null)
                timeOffset = atomicDateTime - rigDateTime;
            rawSurvey.RigTimeOffset = timeOffset == null ? (long?)null : timeOffset.Value.Ticks;
        }

        private ResultObject<DateTime?> GetAtomicTime()
        {
            ResultObject<DateTime?> result = new ResultObject<DateTime?>();
            result.Data = DateTime.UtcNow;
            return result;
        }

        private void LogSendMessage(InsiteWellSet insiteWellSet, bool isSendAll)
        {
            int count = CountSurveys(insiteWellSet);
            string message = isSendAll ? String.Format("Syncing {0} survey(s) to MaxSurvey server", count) : String.Format("Sending {0} survey(s) to MaxSurvey server", count);
            _clientRealtimeservice.BroadcastAgentMessage(message, MxSSaveCallerEnum.Agent);
            Log.Information(message);
        }

        private InsiteWellSet FilterInvalidSurvey(InsiteWellSet insiteWellSet)
        {
            var timeZone = GetTimeZoneFromWell(insiteWellSet.InsiteWellId);
            insiteWellSet.RunSet.ForEach(runSet =>
            {
                if (runSet.SurveySet != null)
                {
                    var surveys = new List<InsiteSurveySet>();
                    runSet.SurveySet.ForEach(surveySetItem => RemoveSkippedSurveys(surveySetItem, surveys, timeZone));
                    runSet.SurveySet = surveys;
                }
            });

            return insiteWellSet;
        }

        private void RemoveSkippedSurveys(InsiteSurveySet insiteSurveySetItem, List<InsiteSurveySet> surveys, TimeZoneInfo timeZoneInfo)
        {
            if (insiteSurveySetItem.Survey.Depth <= 0)
            {
                string depthUnitName = "";
                double displayDepthValue = _wellMonitor.GetDisplayValue(insiteSurveySetItem.Survey.Depth, "Depth", ref depthUnitName);
                Log.Information(string.Format("Skipping survey invalid depth: {0} {1}", displayDepthValue, depthUnitName));
                _clientRealtimeservice.BroadcastAgentMessage(string.Format("Skipping survey invalid depth: {0} {1}", displayDepthValue, depthUnitName), MxSSaveCallerEnum.Agent);
            }
            else if (surveys.FirstOrDefault(x => x.Survey.DateTime == insiteSurveySetItem.Survey.DateTime && x.Survey.Depth.CompareDouble(insiteSurveySetItem.Survey.Depth)) != null)
            {
                Log.Information(string.Format("Skipping survey with same Depth ({0}) & DateTime ({1})", insiteSurveySetItem.Survey.Depth, insiteSurveySetItem.Survey.DateTime));
                _clientRealtimeservice.BroadcastAgentMessage(string.Format("Skipping survey with same Depth ({0}) & DateTime ({1})", insiteSurveySetItem.Survey.Depth, insiteSurveySetItem.Survey.DateTime), MxSSaveCallerEnum.Agent);
            }
            else if (insiteSurveySetItem.Survey.Azimuth == null || insiteSurveySetItem.Survey.Inclination == null)
            {
                Log.Information(string.Format("Skipping survey with invalid azimuth and inclination Depth at ({0}) & DateTime ({1})", insiteSurveySetItem.Survey.Depth, insiteSurveySetItem.Survey.DateTime));
                _clientRealtimeservice.BroadcastAgentMessage(string.Format("Skipping survey with invalid azimuth and inclination Depth at ({0}) & DateTime ({1})", insiteSurveySetItem.Survey.Depth, insiteSurveySetItem.Survey.DateTime), MxSSaveCallerEnum.Agent);
            }
            else
            {
                surveys.Add(insiteSurveySetItem);
            }
        }

        private static readonly ReadOnlyCollection<TimeZoneInfo> TimeZoneInfos = TimeZoneInfo.GetSystemTimeZones();
        private TimeZoneInfo GetTimeZoneFromWell(string insiteWellId)
        {
            object timeZoneValue = _wellMonitor.GetKeyValue(_wellMonitor.WellID + "|Well Based|Well Info|", "TimeZone Label");
            if (timeZoneValue != null)
            {
                string timeZoneDisplayName = Convert.ToString(timeZoneValue);
                if (!string.IsNullOrEmpty(timeZoneDisplayName))
                {
                    TimeZoneInfo timeZone = TimeZoneInfos.FirstOrDefault(item => item.DisplayName == timeZoneDisplayName);
                    if (timeZone != null)
                        return timeZone;
                }
            }
            return TimeZoneInfo.Local;
        }

        private bool HandleSaveSurveyFailed(SubmitSurveysResponse sendResponse)
        {
            if (!string.IsNullOrEmpty(sendResponse.ErrorMessage))
            {
                Log.Information("Failed to save the surveys\n" + sendResponse.ErrorMessage);
                _clientRealtimeservice.BroadcastAgentMessage("Failed to save the surveys\n" + sendResponse.ErrorMessage, MxSSaveCallerEnum.Agent);
            }
            else
            {
                Log.Information("Failed to save the surveys");
                _clientRealtimeservice.BroadcastAgentMessage("Failed to save the surveys", MxSSaveCallerEnum.Agent);
            }
            return false;
        }

        private string GetRunFromKey(string key)
        {
            string[] parameters = key.Split('|');
            if (parameters.Length == 4)
            {
                return parameters[1];
            }
            return "";
        }

        private string GetRecordDescriptionKey(string key)
        {
            string[] parameters = key.Split('|');
            if (parameters.Length == 4)
            {
                return parameters[2] + "|" + parameters[3];
            }
            return key;
        }

        private bool HandleRunsCreation(List<string> runNumbers)
        {
            List<Run> runs = new List<Run>();
            foreach (string runNumber in runNumbers)
            {
                runs.Add(_wellMonitor.GetRunData(runNumber));
            }
            ResultObject<RunResponse> result = CreateRun(runs);
            if (result.Success)
            {
                string completedRuns = "";
                foreach (string run in runNumbers)
                {
                    completedRuns += run + ",";
                }
                completedRuns = completedRuns.Trim(',');
                Log.Information(string.Format("Creating Run ({0}) successful", completedRuns));
                _clientRealtimeservice.BroadcastAgentMessage(string.Format("Creating Run ({0}) successful", completedRuns), MxSSaveCallerEnum.Agent);
            }
            else
            {
                Log.Information(string.Format("Creating Run Failed \n{0}", result.Message));
                _clientRealtimeservice.BroadcastAgentMessage(string.Format("Creating Run Failed \n{0}", result.Message), MxSSaveCallerEnum.Agent);
            }
            return result.Success;
        }

        private ResultObject<RunResponse> CreateRun(IList<Run> runs)
        {
            lock (_wellServiceLock)
            {
                var response = new ResultObject<RunResponse>();
                try
                {
                    if (runs == null || runs.Count == 0)
                    {
                        response.Data.Succeeded = false;
                        response.Data.ErrorCode = MxSSurveySubmissionErrorCodes.None;
                    }
                    else
                    {
                        bool broadcastWellChange = true;
                        var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetWellWithInsiteId);
                        request.AddUrlSegment("insitewellid", runs[0].Well.InsiteWellId);
                        ResultObject<Well> wellResult = _mxSWebAppCommunicator.Execute<ResultObject<Well>>(request, _token);
                        //ResultObject<Well> wellResult = _mxSWebAppCommunicator.GetServerResponse<Well>($"{MxSWebAppEndPointConstants.GetWellWithInsiteId.Replace("{insitewellid}", runs[0].Well.InsiteWellId)}", _token);

                        if (wellResult.Success)
                        {
                            var localRuns = new List<Run>();
                            foreach (var run in runs)
                            {
                                Solution solution = run.CreateSolution(GetMandatoryRules());
                                if (solution != null && wellResult != null && wellResult.Data != null)
                                {
                                    solution.TheoreticGravity = wellResult.Data.GTotal;
                                }
                                wellResult.Data.AddRun(run);
                                localRuns.Add(run);
                            }

                            //ResultObject<bool> result = SaveWell(wellResult.Data, MxSSaveCallerEnum.Agent);
                            ResultObject<bool> result = UpdateWell(wellResult.Data, MxSSaveCallerEnum.Agent);
                            if (!result.Success && response.Data != null)
                            {
                                response.Data.Succeeded = false;
                                response.AddError(result.Message);
                                return response;
                            }
                            response.Data = new RunResponse();
                            response.Data.Runs = localRuns.ToArray();
                            response.Data.Succeeded = true;

                            // Store sag correction inputs for each newly created run (best-effort; never fail run creation).
                            foreach (var createdRun in localRuns)
                            {
                                try
                                {
                                    _sagInputService.SubmitSagInputsToWebApp(wellResult.Data.InsiteWellId, createdRun.RunNumber, _token);
                                }
                                catch (Exception sagEx)
                                {
                                    Log.Error(sagEx, "Failed to submit sag inputs for run {RunNumber}", createdRun.RunNumber);
                                }
                            }
                        }
                        else
                        {
                            response.Data.Succeeded = false;
                            response.Data.ErrorCode = MxSSurveySubmissionErrorCodes.WellNotExisted;
                        }
                    }
                }
                catch (Exception ex)
                {
                    response.AddException(ex);
                }
                return response;
            }
        }

        private void ProcessSendResult(InsiteWellSet insiteWellSet, ResultObject<SubmitSurveysResponse> result, bool isSendAll)
        {
            if (result.Data != null && result.Data.SurveyIds == null)
            {
                result.Data.SurveyIds = new Dictionary<DateTime, Guid>();
            }

            if (result.Data != null)
            {
                InsiteWellSet retryWellSet = null;
                bool retrySendSurveys = HandleSendReponse(result.Data, insiteWellSet, out retryWellSet);
                if (retrySendSurveys)
                {
                    ResultObject<SubmitSurveysResponse> response = SubmitSurveys(retryWellSet);

                    if (response != null && response.Success)
                    {
                        WriteSendMessage(retryWellSet, true, isSendAll);
                    }
                    else
                    {
                        WriteSendMessage(retryWellSet, false, isSendAll);
                    }
                }
                else if (result.Data.ErrorSubmitSurveyResponses.Count <= 0 && result.Data.ErrorCode == MxSSurveySubmissionErrorCodes.None)
                {
                    WriteSendMessage(insiteWellSet, true, isSendAll);
                }
                else
                {
                    WriteSendMessage(insiteWellSet, false, isSendAll);
                }
            }
            else
            {
                WriteSendMessage(insiteWellSet, false, isSendAll);
            }
        }

        private void WriteSendMessage(InsiteWellSet insiteWellSet, bool isSuccess, bool isSendAll)
        {
            if (!isSendAll)
            {
                if (isSuccess)
                {
                    insiteWellSet.RunSet.ForEach(r =>
                    {
                        if (r.SurveySet != null && r.SurveySet.Count > 0)
                        {
                            foreach (InsiteSurveySet rawSurvey in r.SurveySet)
                            {
                                string depthUnitName = "";
                                double displayDepthValue = _wellMonitor.GetDisplayValue(rawSurvey.Survey.Depth, "Depth", ref depthUnitName);
                                Log.Information(string.Format("Sent OK: DateTime: {0} Depth: {1} {2} Is Enabled: {3}", rawSurvey.Survey.DateTime.ToString(MxSConstants.DateTimeFormat), displayDepthValue, depthUnitName, rawSurvey.Survey.Enabled));
                                _clientRealtimeservice.BroadcastAgentMessage(string.Format("Sent OK: DateTime: {0} Depth: {1} {2} Is Enabled: {3}", rawSurvey.Survey.DateTime.ToString(MxSConstants.DateTimeFormat), displayDepthValue, depthUnitName, rawSurvey.Survey.Enabled), MxSSaveCallerEnum.Agent);
                            }
                        }
                    });
                }
                else
                {
                    Log.Information("Failed to send realtime surveys to MaxSurvey server");
                    _clientRealtimeservice.BroadcastAgentMessage("Failed to send realtime surveys to MaxSurvey server", MxSSaveCallerEnum.Agent);
                }
                if (_userSettings.EnableAudio)
                {
                    _clientRealtimeservice.BroadcastPlayAudioStatus(_userSettings.EnableAudio, MxSSaveCallerEnum.Agent);
                }
            }
            else
            {
                Log.Information(isSuccess ? "Send All done" : "Send All Failed");
                _clientRealtimeservice.BroadcastAgentMessage(isSuccess ? "Send All done" : "Send All Failed", MxSSaveCallerEnum.Agent);
            }
        }

        private bool HandleSendReponse(SubmitSurveysResponse sendResponse, InsiteWellSet insiteWellSet, out InsiteWellSet outInsiteWellSet)
        {
            outInsiteWellSet = insiteWellSet;
            bool isSuccess = false;
            if (sendResponse.ErrorSubmitSurveyResponses.Any(x => x.ErrorCode == MxSSurveySubmissionErrorCodes.WellNotExisted))
            {
                isSuccess = HandleWellDoestNoExist(insiteWellSet);
            }
            else if (sendResponse.ErrorSubmitSurveyResponses.Any(x => x.ErrorCode == MxSSurveySubmissionErrorCodes.SaveSurveyFailed))
            {
                isSuccess = HandleSaveSurveyFailed(sendResponse);
            }
            else if (sendResponse.ErrorSubmitSurveyResponses.Any(x => x.ErrorCode == MxSSurveySubmissionErrorCodes.RunNotExisted))
            {
                var runTobeCreated = FindMissingRuns(sendResponse.ErrorSubmitSurveyResponses);
                isSuccess = HandleRunsCreation(runTobeCreated);
            }
            else if (sendResponse.ErrorSubmitSurveyResponses.Any(x => x.ErrorCode == MxSSurveySubmissionErrorCodes.Other))
            {
                isSuccess = HandleOtherErrorCode(insiteWellSet, sendResponse, out outInsiteWellSet);
            }
            else if (sendResponse.ErrorSubmitSurveyResponses.Any(x => x.ErrorCode == MxSSurveySubmissionErrorCodes.SurveyIsDisabled))
            {
                HandleOtherError(sendResponse);
                isSuccess = true;
            }
            return isSuccess;
        }

        private bool HandleOtherErrorCode(InsiteWellSet insiteWellSet, SubmitSurveysResponse response, out InsiteWellSet outInsiteWellSet)
        {
            outInsiteWellSet = null;
            HandleOtherError(response);
            var runTobeCreated = FindMissingRuns(response.ErrorSubmitSurveyResponses);
            if (runTobeCreated.Count == 0)
                return false;
            if (!HandleRunsCreation(runTobeCreated))
                return false;
            outInsiteWellSet = FilterByNewRun(insiteWellSet, runTobeCreated.ToList(), response.ErrorSubmitSurveyResponses);
            if (!IsCountValid(outInsiteWellSet))
                return false;
            return true;
        }

        private bool IsCountValid(InsiteWellSet insiteWellSet)
        {
            var count = CountSurveys(insiteWellSet);
            if (count != 0)
            {
                return true;
            }
            else
            {
                Log.Information("No survey(s) to sync to MaxSurvey server");
                _clientRealtimeservice.BroadcastAgentMessage("No survey(s) to sync to MaxSurvey server", MxSSaveCallerEnum.Agent);
                return false;
            }
        }

        private int CountSurveys(InsiteWellSet insiteWellSet)
        {
            int count = 0;
            if (insiteWellSet == null || insiteWellSet.RunSet == null)
                return count;
            foreach (var run in insiteWellSet.RunSet)
            {
                if (run == null || run.SurveySet == null)
                    continue;
                count += run.SurveySet.Count;
            }
            return count;
        }

        private InsiteWellSet FilterByNewRun(InsiteWellSet insiteWellSet, IEnumerable<string> newRuns, List<SubmitSurveyResult> errors)
        {
            var newWell = new InsiteWellSet()
            {
                InsiteWellId = insiteWellSet.InsiteWellId,
                RunSet = new List<InsiteRunSet>()
            };

            foreach (var run in newRuns)
            {
                var runset = new InsiteRunSet
                {
                    RunNumber = run,
                    SurveySet = new List<InsiteSurveySet>()
                };
                var oldRunset = insiteWellSet.RunSet.Find(item => item.RunNumber == run);
                foreach (var survey in oldRunset.SurveySet)
                {
                    var error = errors.Find(item => item.TransactionId == survey.TransactionId);
                    if (error != null && error.ErrorCode == MxSSurveySubmissionErrorCodes.RunNotExisted)
                        runset.SurveySet.Add(survey);
                }
                newWell.RunSet.Add(runset);
            }
            return newWell;
        }

        private void HandleOtherError(SubmitSurveysResponse response)
        {
            if (response.ErrorSubmitSurveyResponses == null || response.ErrorSubmitSurveyResponses.Count == 0)
            {
                var message = "No Survey Send.";
                if (!string.IsNullOrEmpty(response.ErrorMessage))
                {
                    message += "\n  " + response.ErrorMessage;
                }
                Log.Information(message);
                return;
            }

            HandleError(response, MxSSurveySubmissionErrorCodes.RunNotExisted, "Run does not exist. Survey Count:");
            HandleError(response, MxSSurveySubmissionErrorCodes.SurveyValuesInvalid, "Skipping Short Survey(s)! Survey Count:");
            HandleError(response, MxSSurveySubmissionErrorCodes.SolutionNotExisted, "Soulution does not exist. Survey Count:");
            HandleError(response, MxSSurveySubmissionErrorCodes.SurveyAlreadyExisted, "Survey already exists. Survey Count:");
            HandleError(response, MxSSurveySubmissionErrorCodes.SurveyIsDisabled, "Survey is disabled. Survey Count:");

            LogOtherMessages(response);
        }

        private void LogOtherMessages(SubmitSurveysResponse errorSubmitResponses)
        {
            foreach ( var error in errorSubmitResponses.ErrorSubmitSurveyResponses)
            {
                if(!string.IsNullOrEmpty(error.ErrorMessage) || error.TransactionId != null)
                {
                    Log.Warning(error.TransactionId + " " + error.ErrorMessage);
                }
            }

        }

        private void HandleError(SubmitSurveysResponse response, MxSSurveySubmissionErrorCodes code, string message)
        {
            IEnumerable<SubmitSurveyResult> filtered = response.ErrorSubmitSurveyResponses.Where(errorSubmitResponse => errorSubmitResponse.ErrorCode == code);
            var count = filtered.Count();
            if (count > 0)
            {
                Log.Information(message + count);
                _clientRealtimeservice.BroadcastAgentMessage(message + count, MxSSaveCallerEnum.Agent);
            }
        }

        private List<string> FindMissingRuns(IEnumerable<SubmitSurveyResult> errorSubmitSurveyResponses)
        {
            var runs = new List<string>();
            if (errorSubmitSurveyResponses == null)
                return runs;
            foreach (var response in errorSubmitSurveyResponses)
            {
                if (response == null)
                    continue;
                if (response.ErrorCode == MxSSurveySubmissionErrorCodes.RunNotExisted && !runs.Contains(response.RunNumber))
                    runs.Add(response.RunNumber);
            }
            return runs;
        }

        private MxSAzimuthTypeEnum GetAzimuthType(string azimuthType)
        {
            if (string.IsNullOrEmpty(azimuthType))
                return MxSAzimuthTypeEnum.NA;
            if (azimuthType.ToLower().Contains("short"))
                return MxSAzimuthTypeEnum.ShortCollar;
            if (azimuthType.ToLower().Contains("long"))
                return MxSAzimuthTypeEnum.LongCollar;
            return MxSAzimuthTypeEnum.NA;
        }

        private MxSSurveyPumpStatus GetPumpStatus(string pumpStatus)
        {
            if (pumpStatus.Equals("Off", StringComparison.OrdinalIgnoreCase) || pumpStatus.Equals("Down & Empty", StringComparison.OrdinalIgnoreCase) || pumpStatus.Equals("Down", StringComparison.OrdinalIgnoreCase))
            {
                return MxSSurveyPumpStatus.Off;
            }
            else if (pumpStatus.Equals("On", StringComparison.OrdinalIgnoreCase) || pumpStatus.Equals("Up", StringComparison.OrdinalIgnoreCase))
            {
                return MxSSurveyPumpStatus.On;
            }
            else
            {
                return MxSSurveyPumpStatus.NA;
            }
        }

        private bool HandleWellDoestNoExist(InsiteWellSet insiteWellSet)
        {
            Well well = _wellMonitor.GetWellData();
            if (well != null)
            {
                var hostName = Dns.GetHostName();
                well.Locked = true;
                well.IpAddress = hostName;
                well.Company = MxSConstants.DirectionalCompanyName;
            }

            List<string> runNumbers = FindAvailableRuns(insiteWellSet);
            List<Run> runs = new List<Run>();
            foreach (string runNumber in runNumbers)
            {
                runs.Add(_wellMonitor.GetRunData(runNumber));
            }
            ResultObject<bool> result = CreateWell(well, runs);
            if (result.Success) //actual condition is result.Success && result.Data != null
            {
                Log.Information(string.Format("Creating {0} well successful", insiteWellSet.InsiteWellId));
                _clientRealtimeservice.BroadcastAgentMessage(string.Format("Creating {0} well successful", insiteWellSet.InsiteWellId), MxSSaveCallerEnum.Agent);

            }
            else
            {
                string logMessage = string.Format(result.Message.Contains("saving") ? "Saving {1} Well Failed \n{0}" : "Creating {1} Well Failed \n{0}", result.Message, insiteWellSet.InsiteWellId);
                Log.Information(logMessage);
                _clientRealtimeservice.BroadcastAgentMessage(logMessage, MxSSaveCallerEnum.Agent);

            }
            return result.Success;
        }

        private ResultObject<bool> CreateWell(Well well, IList<Run> runs)
        {
            lock (_wellServiceLock)
            {
                //ResultObject<Well> response = new ResultObject<Well>();
                bool broadcastWellChange = true;
                ResultObject<bool> result = new ResultObject<bool>();
                try
                {
                    //Kiran
                    //todo: check the well exist or not?
                    well.OriginalInsiteWellId = well.InsiteWellId;
                    well.Locked = false;
                    CreateDefaultWaypoint(well);
                    foreach (var run in runs)
                    {
                        run.CreateSolution(GetMandatoryRules());
                        well.AddRun(run);
                    }
                    result = SaveWell(well, MxSSaveCallerEnum.Agent);
                }
                catch (Exception ex)
                {
                    result.AddException(ex);
                }
                return result;
            }
        }

        private List<MaxSurveyRule> GetMandatoryRules()
        {
            List<MaxSurveyRule> mandatoryRules = new List<MaxSurveyRule>();
            var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetASAGlobalMandatoryRules);
            var mandatoryRulesResponse = _mxSWebAppCommunicator.Execute<ResultObject<List<MaxSurveyRule>>>(request,_token);
            //var mandatoryRulesResponse = _mxSWebAppCommunicator.GetServerResponse<List<MaxSurveyRule>>($"{MxSWebAppEndPointConstants.GetASAGlobalMandatoryRules}", _token);
            if (mandatoryRulesResponse.Success && mandatoryRulesResponse.Data.Any())
            {
                mandatoryRules.AddRange(mandatoryRulesResponse.Data.OrderBy(rule => rule.RuleName).ToList());
            }
            return mandatoryRules;
        }

        private void CreateDefaultWaypoint(Well localWell)
        {
            var wp = localWell.CreateEmptyDefaultWaypoint();
            wp.CalculateTotalCorrection(wp.BGGMDeclination, wp.GridConvergence, localWell.NorthReference);
            wp.CalculateIFRValues();
        }

        private double? GetMWDShortCollar(string ambStat, double? amb1, double? amb2)
        {
            return string.IsNullOrEmpty(ambStat) ? amb1 : (ambStat == "Second" ? amb2 : amb1);
        }

        private static List<string> FindAvailableRuns(InsiteWellSet insiteWellSet)
        {
            return (from runSet in insiteWellSet.RunSet
                    where runSet.SurveySet != null && runSet.SurveySet.Count > 0
                    select runSet.RunNumber).ToList();
        }

        private RawSurvey GetRawSurvey(DataPacket data)
        {
            RawSurvey rawSurvey = new RawSurvey();
            SurveyDataSchema surveyDataSourceSchema = _surveyDataSchemaProvider.GetSurveyDataSchema(GetRecordDescriptionKey(data.Key));

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.DateTimeVarName) && data.DataRow[surveyDataSourceSchema.DateTimeVarName] != null)
            {
                rawSurvey.DateTime = Convert.ToDateTime(data.DataRow[surveyDataSourceSchema.DateTimeVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.DepthVarName) && data.DataRow[surveyDataSourceSchema.DepthVarName] != null)
            {
                rawSurvey.Depth = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.DepthVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.DipVarName) && data.DataRow[surveyDataSourceSchema.DipVarName] != null)
            {
                rawSurvey.Dip = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.DipVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.EnabledVarName) && data.DataRow[surveyDataSourceSchema.EnabledVarName] != null)
            {
                rawSurvey.Enabled = Convert.ToString(data.DataRow[surveyDataSourceSchema.EnabledVarName]).Equals("Yes", StringComparison.OrdinalIgnoreCase) ? true : false;
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.GTotalVarName) && data.DataRow[surveyDataSourceSchema.GTotalVarName] != null)
            {
                rawSurvey.GTotal = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.GTotalVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.AzimuthVarName) && data.DataRow[surveyDataSourceSchema.AzimuthVarName] != null)
            {
                rawSurvey.Azimuth = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.AzimuthVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.BtotalVarName) && data.DataRow[surveyDataSourceSchema.BtotalVarName] != null)
            {
                rawSurvey.BTotal = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.BtotalVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.BxVarName) && data.DataRow[surveyDataSourceSchema.BxVarName] != null)
            {
                rawSurvey.Bx = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.BxVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.ByVarName) && data.DataRow[surveyDataSourceSchema.ByVarName] != null)
            {
                rawSurvey.By = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.ByVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.BzVarName) && data.DataRow[surveyDataSourceSchema.BzVarName] != null)
            {
                rawSurvey.Bz = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.BzVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.GxVarName) && data.DataRow[surveyDataSourceSchema.GxVarName] != null)
            {
                rawSurvey.Gx = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.GxVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.GyVarName) && data.DataRow[surveyDataSourceSchema.GyVarName] != null)
            {
                rawSurvey.Gy = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.GyVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.GzVarName) && data.DataRow[surveyDataSourceSchema.GzVarName] != null)
            {
                rawSurvey.Gz = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.GzVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.PumpStatusVarName) && data.DataRow[surveyDataSourceSchema.PumpStatusVarName] != null)
            {
                rawSurvey.PumpStatus = GetPumpStatus(Convert.ToString(data.DataRow[surveyDataSourceSchema.PumpStatusVarName]));
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.SourceVarName) && data.DataRow[surveyDataSourceSchema.SourceVarName] != null)
            {
                rawSurvey.Source = Convert.ToString(data.DataRow[surveyDataSourceSchema.SourceVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.TemperatureVarName) && data.DataRow[surveyDataSourceSchema.TemperatureVarName] != null)
            {
                rawSurvey.Temperature = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.TemperatureVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.Triac1VarName) && data.DataRow[surveyDataSourceSchema.Triac1VarName] != null)
            {
                rawSurvey.Triac1 = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.Triac1VarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.Triac2VarName) && data.DataRow[surveyDataSourceSchema.Triac2VarName] != null)
            {
                rawSurvey.Triac2 = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.Triac2VarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.Triac3VarName) && data.DataRow[surveyDataSourceSchema.Triac3VarName] != null)
            {
                rawSurvey.Triac3 = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.Triac3VarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.AzimuthTypeVarName) && data.DataRow[surveyDataSourceSchema.AzimuthTypeVarName] != null)
            {
                rawSurvey.AzimuthType = GetAzimuthType(Convert.ToString(data.DataRow[surveyDataSourceSchema.AzimuthTypeVarName]));
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.MWDLongCollarVarName) && data.DataRow[surveyDataSourceSchema.MWDLongCollarVarName] != null)
            {
                rawSurvey.MWDLongCollar = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.MWDLongCollarVarName]);
            }

            double? azimuthAmb1 = null;
            if (data.DataRow.ContainsKey(surveyDataSourceSchema.AzimuthAmb1VarName) && data.DataRow[surveyDataSourceSchema.AzimuthAmb1VarName] != null)
            {
                azimuthAmb1 = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.AzimuthAmb1VarName]);
            }

            double? azimuthAmb2 = null;
            if (data.DataRow.ContainsKey(surveyDataSourceSchema.AzimuthAmb2VarName) && data.DataRow[surveyDataSourceSchema.AzimuthAmb2VarName] != null)
            {
                azimuthAmb2 = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.AzimuthAmb2VarName]);
            }

            string ambStat = String.Empty;
            if (data.DataRow.ContainsKey(surveyDataSourceSchema.MWDShortCollarVarName) && data.DataRow[surveyDataSourceSchema.MWDShortCollarVarName] != null)
            {
                ambStat = Convert.ToString(data.DataRow[surveyDataSourceSchema.MWDShortCollarVarName]);
            }

            rawSurvey.MWDShortCollar = GetMWDShortCollar(ambStat, azimuthAmb1, azimuthAmb2);

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.MWDInclinationVarName) && data.DataRow[surveyDataSourceSchema.MWDInclinationVarName] != null)
            {
                rawSurvey.MWDInclination = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.MWDInclinationVarName]);
            }

            if (data.DataRow.ContainsKey(surveyDataSourceSchema.InclinationVarName) && data.DataRow[surveyDataSourceSchema.InclinationVarName] != null)
            {
                rawSurvey.Inclination = Convert.ToDouble(data.DataRow[surveyDataSourceSchema.InclinationVarName]);
            }

            rawSurvey.ImportSource = MxSImportFileType.Realtime;

            return rawSurvey;
        }

        private ResultObject<bool> SaveWell(Well well, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            if (well != null)
            {

                SaveWellPayload saveWellPayload = new SaveWellPayload
                {
                    CompressedWell = GZipCompression.SerializeAndCompress(well),
                    InsiteWellId = well.InsiteWellId,
                    LockedBy = well.LockedBy,
                    MergeRequired = false,
                    SaveFrom = saveCallerEnum.ToString(),
                    WellId = well.Id
                };

                var request = _mxSWebAppCommunicator.CreateRequest(Method.POST, MxSWebAppEndPointConstants.SaveWellFromCompressedRequest);
                request.AddJsonBody(saveWellPayload);
                result = _mxSWebAppCommunicator.Execute<ResultObject<bool>>(request,_token);
                //result = _mxSWebAppCommunicator.PostToServerAsync<bool>($"{MxSWebAppEndPointConstants.SaveWellFromCompressedRequest}", saveWellPayload, _token).Result;

            }
            else
            {
                string message = "Error updating the well, the well object was null";
                result.AddError(message);
                Log.Error(message);
                _clientRealtimeservice.BroadcastAgentMessage(message, MxSSaveCallerEnum.Agent);
            }
            return result;
        }

        private ResultObject<bool> UpdateWell(Well well, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client)
        {
            ResultObject<bool> result = new ResultObject<bool>();


            var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetWellWithInsiteId);
            request.AddUrlSegment("insitewellid", well.InsiteWellId.ToString());
            ResultObject<Well> existingWellResult = _mxSWebAppCommunicator.Execute<ResultObject<Well>>(request, _token);

            //ResultObject<Well> existingWellResult = _mxSWebAppCommunicator.GetServerResponse<Well>($"{MxSWebAppEndPointConstants.GetWellWithInsiteId.Replace("{insitewellid}", well.InsiteWellId.ToString())}", _token);

            if (existingWellResult != null && existingWellResult.Success && existingWellResult.Data != null)
            {
                UpdateWellPayload payload = SaveWellHelper.GetUpdateWellPayload(existingWellResult.Data, well, saveCallerEnum.ToString(), MxSConstants.UserName);
                var updateWellRequest = _mxSWebAppCommunicator.CreateRequest(Method.POST, MxSWebAppEndPointConstants.UpdateWellRequest);
                updateWellRequest.AddJsonBody(payload);
                result = _mxSWebAppCommunicator.Execute<ResultObject<bool>>(updateWellRequest, _token);
                //result = _mxSWebAppCommunicator.PostToServerAsync<bool>($"{MxSWebAppEndPointConstants.UpdateWellRequest}", payload, _token).Result;
            }
            else
            {
                string message = "Error updating the well, the well object was null";
                result.AddError(message);
                Log.Error(message);
                _clientRealtimeservice.BroadcastAgentMessage(message, MxSSaveCallerEnum.Agent);
            }
            return result;
        }

        private void UpdateToken()
        {
            string token = string.Empty;
            if (_httpContextAccessor?.HttpContext != null)
                token = RequestInfoHelper.GetToken(_httpContextAccessor.HttpContext);
            if (!string.IsNullOrEmpty(token))
                _token = token;
        }

        #endregion SupportMethods

        #region MemoryCleanUp

        public void Dispose()
        {
            try
            {
                if (_rigTimeProvider != null)
                {
                    _rigTimeProvider.Dispose();
                }
            }
            catch
            { }
        }

        #endregion MemoryCleanUp
    }
}

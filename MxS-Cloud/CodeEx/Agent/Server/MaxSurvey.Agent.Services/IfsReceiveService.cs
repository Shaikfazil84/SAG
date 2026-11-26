using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Ifs;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Infrastructure.Events;
using MaxSurvey.Agent.Infrastructure.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Practices.Prism.Events;
using RestSharp;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    /// <summary>
    /// Timer-driven service that periodically retrieves IFS final survey results
    /// from the MaxSurvey WebApp and writes them back into InSite ADI as the
    /// MxsIFSResults record. Also supports immediate write-back after processing.
    /// 
    /// Pattern mirrors ReceiveService (survey results → InSite).
    /// </summary>
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IIfsReceiveService))]
    public class IfsReceiveService : IIfsReceiveService
    {
        private readonly IWellMonitor _wellMonitor;
        private readonly IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private readonly IServerRealtimeService _clientRealtimeservice;
        private readonly IMxSClientRealtimeservice _mxSClientRealtimeservice;
        private readonly IEventAggregator _eventAggregator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSettings _userSettings;
        private readonly ILogger<IfsReceiveService> _logger;

        private string _token = string.Empty;
        private Timer _timer;
        private int _timerInterval;

        private readonly SemaphoreSlim _receiveSemaphore = new SemaphoreSlim(1, 1);
        private readonly object _receiveLock = new object();

        /// <summary>
        /// Tracks the last known processing time from the server.
        /// If the server returns the same LastProcessedAt, results haven't changed — skip write.
        /// Same pattern as Survey Receive's _lastReceiveTime.
        /// </summary>
        private DateTime _lastReceiveTime = DateTime.MinValue;
        private readonly object _timeLock = new object();

        /// <summary>
        /// Fallback fingerprint used when server does not yet return LastProcessedAt.
        /// Stores (row count, last row's depth) from the last successful write.
        /// If these match the incoming data, skip the write — results haven't changed.
        /// </summary>
        private int _lastKnownCount = -1;
        private double _lastKnownLastDepth = double.MinValue;

        private bool _isBusy = false;
        public bool IsBusy => _isBusy;

        // Guards ReceiveAll — the controller calls it unconditionally on every Get All,
        // so skip IFS receive work when the IFS checkbox is OFF.
        private volatile bool _isReceiveEnabled = false;

        [ImportingConstructor]
        public IfsReceiveService(
            ILoggerFactory loggerFactory,
            IWellMonitor wellMonitor,
            IMxSWebAppCommunicator mxSWebAppCommunicator,
            IServerRealtimeService clientRealtimeservice,
            IMxSClientRealtimeservice mxSClientRealtimeservice,
            IEventAggregator eventAggregator,
            IHttpContextAccessor httpContextAccessor,
            IUserSettings userSettings)
        {
            _logger = loggerFactory.CreateLogger<IfsReceiveService>();
            _wellMonitor = wellMonitor;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _clientRealtimeservice = clientRealtimeservice;
            _mxSClientRealtimeservice = mxSClientRealtimeservice;
            _eventAggregator = eventAggregator;
            _httpContextAccessor = httpContextAccessor;
            _userSettings = userSettings;

            // Use same periodicity as Survey Receive, or default to 30 seconds
            string configValue = ConfigurationManager.AppSettings["IfsReceiveCheckPeriodicity"];
            _timerInterval = string.IsNullOrEmpty(configValue) ? 30000 : Convert.ToInt32(configValue) * 1000;
            _timer = new Timer(OnTimerTick, null, Timeout.Infinite, Timeout.Infinite);

            UpdateToken();
        }

        #region Public Methods

        public void StartReceiveService()
        {
            UpdateToken();
            _isReceiveEnabled = true;
            _timer.Change(_timerInterval, _timerInterval);
            _eventAggregator.GetEvent<IfsResultsReadyEvent>().SubscribeAfterUnsubscribe(OnIfsResultsReady);
            PinWellToWebAppHub();
            Log.Information("IFS Results Receive service enabled (interval: {Interval}ms)", _timerInterval);
            _clientRealtimeservice.BroadcastAgentMessage("IFS Results Receive service enabled", MxSSaveCallerEnum.Agent);
        }

        public void StopReceiveService()
        {
            _isReceiveEnabled = false;
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
            _eventAggregator.GetEvent<IfsResultsReadyEvent>().Unsubscribe(OnIfsResultsReady);
            Log.Information("IFS Results Receive service disabled");
            _clientRealtimeservice.BroadcastAgentMessage("IFS Results Receive service disabled", MxSSaveCallerEnum.Agent);
        }

        public void ReceiveAll()
        {
            if (!_isReceiveEnabled)
                return;

            UpdateToken();
            lock (_timeLock)
            {
                _lastReceiveTime = DateTime.MinValue;
                _lastKnownCount = -1;
                _lastKnownLastDepth = double.MinValue;
            }
            _clientRealtimeservice.BroadcastAgentMessage("IFS Results Receive All started", MxSSaveCallerEnum.Agent);
            Task.Run(() => ReceiveIfsResults());
        }

        /// <summary>
        /// Immediately writes IFS results to InSite after a successful IFS processing response.
        /// Called by IfsService directly after SubmitIfsToWebApp/SubmitRealtimeIfsRow succeeds,
        /// bypassing the timer for instant write-back.
        /// </summary>
        public void WriteIfsResultsToInsite(IfsCalculationResponse response, string description)
        {
            if (response?.Results?.FinalSurvey == null || !response.Results.FinalSurvey.Any())
            {
                return;
            }

            try
            {
                string run = _wellMonitor.RunNumber;
                string well = _wellMonitor.WellID;

                // --- Write Final Survey Results (IFSFinalResults description) ---
                string finalKey = well + "|" + run + "|" + IfsConstants.IfsResultsRecordName + "|" + IfsConstants.IfsResultsFinalDescription;
                List<IfsFinalSurveyRow> finalSurvey = response.Results.FinalSurvey;

                DeleteExistingRows(finalKey);
                bool finalSuccess = WriteIfsRowsToInsite(finalKey, finalSurvey.Select(r => (r.Depth, r.IncFinal, r.AzFinal ?? 0.0, r.North ?? 0.0, r.East ?? 0.0, r.TVD ?? 0.0, r.DL)).ToList());

                // --- Write MWD Reference Survey Results (IFSMWDResults description) ---
                List<IfsMwdReferenceRow> mwdSurvey = response.Results.MwdReferenceSurvey;
                bool mwdSuccess = true;
                int mwdCount = 0;

                if (mwdSurvey != null && mwdSurvey.Any())
                {
                    string mwdKey = well + "|" + run + "|" + IfsConstants.IfsResultsRecordName + "|" + IfsConstants.IfsResultsMwdDescription;
                    DeleteExistingRows(mwdKey);
                    mwdSuccess = WriteIfsRowsToInsite(mwdKey, mwdSurvey.Select(r => (r.Depth, r.Inc, r.Az, r.North ?? 0.0, r.East ?? 0.0, r.TVD ?? 0.0, r.DL)).ToList());
                    mwdCount = mwdSurvey.Count;
                }

                if (finalSuccess && mwdSuccess)
                {
                    lock (_timeLock)
                    {
                        _lastReceiveTime = DateTime.UtcNow;
                        _lastKnownCount = finalSurvey.Count;
                        _lastKnownLastDepth = finalSurvey.Count > 0 ? finalSurvey[finalSurvey.Count - 1].Depth : 0.0;
                    }

                    Log.Information("IFS Results: Wrote {FinalCount} final + {MwdCount} MWD rows to InSite",
                        finalSurvey.Count, mwdCount);
                    _clientRealtimeservice.BroadcastAgentMessage(
                        $"IFS Results: {finalSurvey.Count} final + {mwdCount} MWD rows written to InSite",
                        MxSSaveCallerEnum.Agent);
                }
                else
                {
                    Log.Warning("IFS Results: Failed to write rows to InSite (Final={FinalSuccess}, MWD={MwdSuccess})",
                        finalSuccess, mwdSuccess);
                    _clientRealtimeservice.BroadcastAgentMessage(
                        "IFS Results: Failed to write to InSite",
                        MxSSaveCallerEnum.Agent);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "IFS Results: Exception writing to InSite");
            }
        }

        #endregion

        #region Timer-Driven Polling

        private void OnTimerTick(object state)
        {
            Task.Run(async () =>
            {
                if (!await _receiveSemaphore.WaitAsync(0))
                {
                    // Already running, skip this tick
                    return;
                }

                try
                {
                    _isBusy = true;
                    _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(true);
                    _timer.Change(Timeout.Infinite, Timeout.Infinite); // Pause timer during execution
                    PinWellToWebAppHub();

                    ReceiveIfsResults();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "IFS Results Receive timer tick failed");
                }
                finally
                {
                    _isBusy = false;
                    _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(false);
                    _timer.Change(_timerInterval, _timerInterval); // Resume timer
                    _receiveSemaphore.Release();
                }
            });
        }

        /// <summary>
        /// Core receive logic: Fetches the latest IFS results from MaxSurvey WebApp
        /// for the current well/run and writes them into the MxsIFSResults record in InSite.
        /// Does NOT require a description — the server returns the latest session for the well+run.
        /// </summary>
        private void ReceiveIfsResults()
        {
            try
            {
                string well = _wellMonitor.WellID;
                string run = _wellMonitor.RunNumber;

                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return;
                }

                ReceiveIfsResultsForDescription(well, run);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "IFS Results Receive failed");
                _clientRealtimeservice.BroadcastAgentMessage(
                    $"IFS Results Receive failed: {ex.Message}", MxSSaveCallerEnum.Agent);
            }
        }

        /// <summary>
        /// Retrieves already-computed IFS results for a single description from the MaxSurvey DB
        /// (no re-processing) and writes them into InSite ADI.
        /// Pattern mirrors ReceiveService.RetrieveSurveys — pure fetch + write.
        /// </summary>
        private void ReceiveIfsResultsForDescription(string well, string run)
        {
            // Fetch stored results from MaxSurvey DB via GetIfsResultsByWell.
            // Server only needs insiteWellId + runNumber — it returns the latest session automatically.
            var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetIfsResultsByWell);
            request.AddQueryParameter("insiteWellId", well);
            request.AddQueryParameter("runNumber", run);

            var response = _mxSWebAppCommunicator.Execute<ResultObject<IfsResultsReceiveResponse>>(request, _token);

            if (response == null || !response.Success || response.Data?.Results?.FinalSurvey == null)
            {
                return;
            }

            string description = response.Data.Configuration?.Description ?? string.Empty;

            // Calculation succeeded — clear any "failed to build IFS calculation"/"insufficient MWD"
            // warning in the Agent UI as soon as results exist, regardless of approval state below
            // (approval only gates InSite sync-back, not calculation-feasibility reporting).
            _clientRealtimeservice.BroadcastIfsProcessingComplete(
                description,
                true,
                response.Data.Results.MwdReferenceSurvey?.Count ?? 0,
                response.Data.Results.FinalSurvey.Count,
                "IFS calculation successful");

            DateTime? serverProcessedAt = response.Data.Configuration?.LastProcessedAt;
            List<IfsFinalSurveyRow> finalSurvey = response.Data.Results.FinalSurvey;
            int newCount = finalSurvey.Count;
            double newLastDepth = newCount > 0 ? finalSurvey[newCount - 1].Depth : 0.0;

            // Skip check — mirrors Survey Receive's _lastReceiveTime pattern.
            // Primary:  server returns LastProcessedAt (future — when server is updated).
            // Fallback: compare row count + last row's depth against what we last wrote.
            //           If both match, results haven't changed — skip the delete+rewrite cycle.
            lock (_timeLock)
            {
                if (serverProcessedAt.HasValue)
                {
                    // Time-based: server tells us exactly when IFS last ran
                    if (serverProcessedAt.Value <= _lastReceiveTime)
                        return;
                }
                else
                {
                    // Content fingerprint fallback: same count + same last depth = nothing changed
                    if (_lastKnownCount >= 0
                        && newCount == _lastKnownCount
                        && Math.Abs(newLastDepth - _lastKnownLastDepth) < 0.001)
                    {
                        return;
                    }
                }
            }

            // Write Final Survey results to InSite (IFSFinalResults description)
            string finalKey = well + "|" + run + "|" + IfsConstants.IfsResultsRecordName + "|" + IfsConstants.IfsResultsFinalDescription;
            DeleteExistingRows(finalKey);
            bool finalSuccess = WriteIfsRowsToInsite(finalKey, finalSurvey.Select(r => (r.Depth, r.IncFinal, r.AzFinal ?? 0.0, r.North ?? 0.0, r.East ?? 0.0, r.TVD ?? 0.0, r.DL)).ToList());

            // Write MWD Reference Survey results to InSite (IFSMWDResults description)
            List<IfsMwdReferenceRow> mwdSurvey = response.Data.Results.MwdReferenceSurvey;
            if (mwdSurvey != null && mwdSurvey.Any())
            {
                string mwdKey = well + "|" + run + "|" + IfsConstants.IfsResultsRecordName + "|" + IfsConstants.IfsResultsMwdDescription;
                DeleteExistingRows(mwdKey);
                WriteIfsRowsToInsite(mwdKey, mwdSurvey.Select(r => (r.Depth, r.Inc, r.Az, r.North ?? 0.0, r.East ?? 0.0, r.TVD ?? 0.0, r.DL)).ToList());
            }

            WriteIfsConfigToInsite(response.Data.Configuration, well, run, description);

            if (finalSuccess)
            {
                lock (_timeLock)
                {
                    _lastReceiveTime = response.Data.Configuration?.LastProcessedAt ?? DateTime.UtcNow;
                    _lastKnownCount = newCount;
                    _lastKnownLastDepth = newLastDepth;
                }

                Log.Information("IFS Results Receive: Synced {Count} rows for '{Description}'", newCount, description);
                _clientRealtimeservice.BroadcastAgentMessage(
                    $"IFS Results: Synced {newCount} rows to InSite for '{description}'",
                    MxSSaveCallerEnum.Agent);
            }
            else
            {
                Log.Warning("IFS Results Receive: Failed to write results for '{Description}'", description);
            }
        }

        #endregion

        #region InSite Write Operations

        /// <summary>
        /// Writes IFS configuration parameters to the IFSConfig record in InSite.
        /// Uses the same delete+add row approach (WriteRows) that works for IFS results.
        /// The IFSConfig record is a single-row record — delete existing row, then add new row.
        /// Key format: well|run|IFSConfig|description
        /// </summary>
        private void WriteIfsConfigToInsite(IfsSessionInfo config, string well, string run, string description)
        {
            if (config == null)
                return;

            try
            {
                string configKey = well + "|" + run + "|" + IfsConstants.IfsConfigRecordName + "|" + description;

                // Delete existing config row(s)
                List<DataPacket> existingRows = _wellMonitor.GetRows(configKey);
                if (existingRows != null && existingRows.Any())
                {
                    List<WriteDataPacket> deletePackets = new List<WriteDataPacket>();
                    for (int i = 0; i < existingRows.Count; i++)
                    {
                        deletePackets.Add(new WriteDataPacket
                        {
                            Key = configKey,
                            ServerName = _wellMonitor.ServerName,
                            WellID = _wellMonitor.WellID,
                            RowPosition = i,
                            WriteOption = WriteOptionEnum.Delete,
                            DataRow = new Dictionary<string, object>
                            {
                                { IfsConstants.IfsIncDiffLimitVarName, existingRows[i].DataRow.ContainsKey(IfsConstants.IfsIncDiffLimitVarName) ? existingRows[i].DataRow[IfsConstants.IfsIncDiffLimitVarName] : 0.0 }
                            }
                        });
                    }
                    string deleteErr = string.Empty;
                    _wellMonitor.WriteRows(deletePackets, false, ref deleteErr);
                    if (!string.IsNullOrEmpty(deleteErr))
                        Log.Warning("IFS Config: Delete error for '{Description}': {Error}", description, deleteErr);
                }

                // Add new config row with updated values
                WriteDataPacket addPacket = new WriteDataPacket
                {
                    Key = configKey,
                    ServerName = _wellMonitor.ServerName,
                    WellID = _wellMonitor.WellID,
                    RowPosition = -1,
                    WriteOption = WriteOptionEnum.Add,
                    DataRow = new Dictionary<string, object>
                    {
                        { IfsConstants.IfsIncDiffLimitVarName, config.IncDiffLimit },
                        { IfsConstants.IfsDepthIncVarName, config.DepthIncrement },
                        { IfsConstants.IfsMinNMeasVarName, (double)config.MinNMeas },
                        { IfsConstants.IfsStartDepthVarName, config.StartDepth },
                        { IfsConstants.IfsTieMwdVarName, config.TieMWD ? 1.0 : 0.0 },
                        { IfsConstants.IfsUseAngDiffFilterVarName, config.UseAngDiffFilter ? 1.0 : 0.0 }
                    }
                };

                string addErr = string.Empty;
                bool success = _wellMonitor.WriteRows(new List<WriteDataPacket> { addPacket }, false, ref addErr);

                if (success)
                {
                    Log.Information("IFS Config: Written to InSite for '{Description}' (IncDiffLimit={IncDiffLimit}, DepthInc={DepthInc}, MinNMeas={MinNMeas}, StartDepth={StartDepth}, TieMWD={TieMWD})",
                        description, config.IncDiffLimit, config.DepthIncrement, config.MinNMeas, config.StartDepth, config.TieMWD);
                }
                else
                {
                    Log.Warning("IFS Config: WriteRows failed for '{Description}': {Error}", description, addErr);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "IFS Config: Failed to write config to InSite for '{Description}'", description);
            }
        }

        /// <summary>
        /// Deletes all existing rows from an ADI record for the given key.
        /// Full-replace strategy: delete all, then add all.
        /// </summary>
        private void DeleteExistingRows(string key)
        {
            List<DataPacket> existingRows = _wellMonitor.GetRows(key);
            if (existingRows == null || !existingRows.Any())
            {
                return;
            }

            List<WriteDataPacket> deletePackets = new List<WriteDataPacket>();
            for (int i = 0; i < existingRows.Count; i++)
            {
                WriteDataPacket deletePacket = new WriteDataPacket
                {
                    Key = key,
                    ServerName = _wellMonitor.ServerName,
                    WellID = _wellMonitor.WellID,
                    RowPosition = i,
                    WriteOption = WriteOptionEnum.Delete,
                    DataRow = new Dictionary<string, object>
                    {
                        { "Depth", existingRows[i].DataRow["Depth"] }
                    }
                };
                deletePackets.Add(deletePacket);
            }

            string errMsg = string.Empty;
            _wellMonitor.WriteRows(deletePackets, false, ref errMsg);
        }

        /// <summary>
        /// Writes IFS survey rows into the MxsIFSResults record in InSite ADI.
        /// Used for both IFSFinalResults and IFSMWDResults descriptions — same columns.
        /// </summary>
        private bool WriteIfsRowsToInsite(string key, List<(double Depth, double Inc, double Az, double North, double East, double TVD, double? Dl)> rows)
        {
            List<WriteDataPacket> writePackets = new List<WriteDataPacket>();

            foreach (var row in rows)
            {
                Dictionary<string, object> dataRow = new Dictionary<string, object>
                {
                    { IfsConstants.DepthVarName,        row.Depth },
                    { IfsConstants.IfsResultsIncVarName,   row.Inc   },
                    { IfsConstants.IfsResultsAzVarName,    row.Az    },
                    { IfsConstants.IfsResultsNorthVarName, row.North },
                    { IfsConstants.IfsResultsEastVarName,  row.East  },
                    { IfsConstants.IfsResultsTvdVarName,   row.TVD   }
                };

                // DL is null on the anchor / unscored rows — only write a value when present
                // so InSite leaves the cell empty rather than overwriting with 0.
                if (row.Dl.HasValue)
                    dataRow[IfsConstants.IfsResultsDlVarName] = row.Dl.Value;

                WriteDataPacket packet = new WriteDataPacket
                {
                    Key = key,
                    ServerName = _wellMonitor.ServerName,
                    WellID = _wellMonitor.WellID,
                    RowPosition = -1,
                    WriteOption = WriteOptionEnum.Add,
                    DataRow = dataRow
                };
                writePackets.Add(packet);
            }

            string errMsg = string.Empty;
            bool success = _wellMonitor.WriteRows(writePackets, false, ref errMsg);

            if (!success && !string.IsNullOrEmpty(errMsg))
                Log.Warning("IFS Results: WriteRows error: {Error}", errMsg);

            return success;
        }

        #endregion

        #region Helpers

        private void UpdateToken()
        {
            if (_httpContextAccessor?.HttpContext != null)
            {
                string token = RequestInfoHelper.GetToken(_httpContextAccessor.HttpContext);
                if (!string.IsNullOrEmpty(token))
                    _token = token;
            }
        }

        /// <summary>
        /// Pins the current well to the WebApp's SignalR hub group so the Agent
        /// receives "OnIfsComplete" broadcasts targeted to this well's group.
        /// Without this, the Agent is not in the well group and group-scoped
        /// messages (like OnIfsComplete) are never delivered.
        /// </summary>
        public void PinWellToWebAppHub()
        {
            Task.Run(() =>
            {
                try
                {
                    string insiteWellId = _wellMonitor.WellID;
                    if (string.IsNullOrWhiteSpace(insiteWellId))
                    {
                        return;
                    }

                    var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetWellWithInsiteId);
                    request.AddUrlSegment("insitewellid", insiteWellId);
                    var wellResult = _mxSWebAppCommunicator.Execute<ResultObject<Well>>(request, _token);

                    if (wellResult != null && wellResult.Success && wellResult.Data != null)
                    {
                        _mxSClientRealtimeservice.Pin(new List<string> { wellResult.Data.Id.ToString() });
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "IFS Results: Failed to pin well to WebApp hub");
                }
            });
        }

        /// <summary>
        /// Event handler for IfsResultsReadyEvent. Called when:
        /// 1. The WebApp broadcasts "OnIfsComplete" (IFS results updated in DB) — triggers immediate receive.
        /// 2. The SignalR connection reconnects (empty wellId) — re-pins the well to restore group membership.
        /// </summary>
        private void OnIfsResultsReady(string wellId)
        {
            // Re-pin on every event to ensure group membership (lost on reconnection)
            PinWellToWebAppHub();

            // Only trigger immediate receive if this is an actual IFS completion (not just reconnection)
            if (!string.IsNullOrEmpty(wellId))
            {
                ReceiveIfsResultsImmediate();
            }
        }

        /// <summary>
        /// Immediately fetches IFS results and config from the MaxSurvey DB and writes
        /// them to InSite ADI. Same logic as the 30s timer but triggered on-demand
        /// by the WebApp's OnIfsComplete notification.
        /// </summary>
        public void ReceiveIfsResultsImmediate()
        {
            Task.Run(async () =>
            {
                if (!await _receiveSemaphore.WaitAsync(0))
                {
                    // Already running (timer or another immediate call in progress), skip
                    return;
                }

                try
                {
                    _isBusy = true;
                    _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(true);

                    UpdateToken();
                    // Reset last receive time and fingerprint so results are written unconditionally
                    lock (_timeLock)
                    {
                        _lastReceiveTime = DateTime.MinValue;
                        _lastKnownCount = -1;
                        _lastKnownLastDepth = double.MinValue;
                    }

                    ReceiveIfsResults();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "IFS Results: Immediate receive failed");
                }
                finally
                {
                    _isBusy = false;
                    _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().Publish(false);
                    _receiveSemaphore.Release();
                }
            });
        }

        #endregion
    }
}

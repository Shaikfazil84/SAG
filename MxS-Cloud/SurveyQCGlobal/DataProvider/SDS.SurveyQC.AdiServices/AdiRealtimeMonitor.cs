using Halliburton.INSITE.ClassAdi;
using SDS.SurveyQC.AdiServices.Constants;
using SDS.SurveyQC.Common.Delegates;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SDS.SurveyQC.AdiServices
{
    public class AdiRealtimeMonitor : IRealtimeMonitor
    {
        private AdiDB? _adiConnection;
        List<string>? _recordsToMonitor = new List<string>();
        private object _registerDatasetNotificationLock = new object();
        private Dictionary<string, AdiRtRecord> _datasetsForRtDataMonitored = new Dictionary<string, AdiRtRecord>();
        private Dictionary<string, int> _datasetsForChangeMonitored = new Dictionary<string, int>();
        private RealtimeDataUpdatedEvent? _realtimeDataUpdatedEvent;
        private RunChangeEvent? _runChangeEvent;
        private object _lock = new object();
        private AdiEventHandler? _adiEventHandler;
        private readonly ILogger<AdiRealtimeMonitor> _logger;

        public List<string>? RecordsToMonitor
        {
            get
            {
                return _recordsToMonitor;
            }
        }

        public AdiRealtimeMonitor(ILogger<AdiRealtimeMonitor> logger)
        {
            _logger = logger;
            _logger.LogInformation("AdiRealtimeMonitor initialized");
        }

        public bool Initialize(List<string> recordsToMonitor, RealtimeDataUpdatedEvent realtimeDataUpdatedEvent, RunChangeEvent runChangeEvent)
        {
            lock (_lock)
            {
                _logger.LogInformation("Initialize called with {RecordCount} records to monitor: {Records}",
                    recordsToMonitor?.Count ?? 0,
                    string.Join(", ", recordsToMonitor ?? new List<string>()));
                
                Clean();
                _adiConnection = new AdiDB(true);
                _adiEventHandler = new AdiEventHandler();
                _adiEventHandler.RunChangeEvent += AdiEventHandler_RunChangeEvent;
                _adiConnection.EventHandler = _adiEventHandler;
                _adiConnection.SilentMode = true;
                if (_adiConnection.Initialize())
                {
                    _logger.LogInformation("ADI connection initialized for server: {Server}, well: {Well}",
                        _adiConnection.Server, _adiConnection.CurrentWell);
                    
                    _realtimeDataUpdatedEvent = realtimeDataUpdatedEvent;
                    _runChangeEvent = runChangeEvent;
                    _recordsToMonitor = recordsToMonitor;
                    AdiDataSetNotification.NotificationDelegate del = AdiDatasetNotification;
                    RegisterDatasetAddRemoveNotification(_adiConnection.Server, _adiConnection.CurrentWell, del);
                    RegisterDatasetForNotification(_adiConnection.Server, _adiConnection.CurrentWell, _recordsToMonitor);
                    return true;
                }
                else
                {
                    _logger.LogError("Failed to initialize ADI connection");
                }
                return false;
            }
        }

        private void AdiEventHandler_RunChangeEvent()
        {
            _logger.LogDebug("AdiEventHandler_RunChangeEvent triggered");
            if (_runChangeEvent != null)
            {
                _runChangeEvent();
            }
        }

        private void RegisterDatasetForNotification(string server, string well, List<string>? recordsToMonitor)
        {
            lock (_registerDatasetNotificationLock)
            {
                _logger.LogDebug("RegisterDatasetForNotification called for server: {Server}, well: {Well}, records: {RecordCount}",
                    server, well, recordsToMonitor?.Count ?? 0);
                
                try
                {
                    if (recordsToMonitor != null && recordsToMonitor?.Count > 0)
                    {
                        if (_adiConnection != null && _adiConnection.IsConnected())
                        {
                            List<AdiBasePrimaryKey> keys = _adiConnection.QueryPKMatches(new AdiBasePrimaryKey
                            {
                                Well = well
                            });
                            if (keys != null)
                            {
                                _logger.LogDebug("Found {KeyCount} datasets for well: {Well}", keys.Count, well);

                                List<AdiBasePrimaryKey> keysSelectedForMonitoring = keys.Where(k => recordsToMonitor.Contains(k.RecordName + "|" + k.Description)).ToList();
                                if (keysSelectedForMonitoring != null)
                                {
                                    _logger.LogInformation("Registering {SelectedCount} datasets for monitoring out of {TotalCount} available",
                                        keysSelectedForMonitoring.Count, keys.Count);

                                    List<string> currentKeys = keysSelectedForMonitoring.ConvertAll(k => k.Well + "|" + k.Run + "|" + k.RecordName + "|" + k.Description);
                                    RegisterDatasetNotificationForKeys(server, currentKeys);
                                }
                            }
                            else
                            {
                                _logger.LogWarning("QueryPKMatches returned null for well: {Well}", well);
                            }
                        }
                        else
                        {
                            _logger.LogWarning("ADI connection is null or not connected");
                        }
                    }
                    else
                    {
                        _logger.LogWarning("No records to monitor");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error registering dataset for notification");
                }
            }
        }

        private void RegisterDatasetNotificationForKeys(string server, List<string> currentKeys)
        {
            _logger.LogDebug("RegisterDatasetNotificationForKeys called with {KeyCount} keys", currentKeys?.Count ?? 0);
            
            try
            {
                if (currentKeys != null && currentKeys.Count > 0)
                {
                    foreach (string key in currentKeys)
                    {
                        string[] splitKeys = key.Split('|');
                        RegisterForRtDataNotification(server, key, splitKeys[0], splitKeys[1], splitKeys[2], splitKeys[3]);
                        RegisterForChangeDataNotification(server, key, splitKeys[0], splitKeys[1], splitKeys[2], splitKeys[3]);
                    }
                }
                else
                {
                    _logger.LogWarning("No keys provided for dataset notification registration");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering dataset notification for keys");
            }
        }

        private void NewChangeDataReceived()
        {
            try
            {
                _logger.LogDebug("NewChangeDataReceived - triggering realtime data updated event");
                if (_realtimeDataUpdatedEvent != null)
                {
                    _realtimeDataUpdatedEvent();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in NewChangeDataReceived");
            }
        }

        private void RegisterForChangeDataNotification(string server, string key, string well, string run, string record, string description)
        {
            try
            {
                if (_adiConnection != null && !_datasetsForChangeMonitored.ContainsKey(key))
                {
                    int id = GetNextId(_datasetsForChangeMonitored, AdiConstants.ADI_CHANGE_START_VALUE, int.MaxValue);
                    _datasetsForChangeMonitored.Add(key, id);
                    _adiConnection
                        .RequestDataSetNotification(
                            new AdiBasePrimaryKey
                            {
                                Well = well,
                                Run = run,
                                RecordName = record,
                                Description = description
                            }, AdiDataSetNotification.NotifyType.Change, id);
                    
                    _logger.LogDebug("Registered change notification for dataset: {Record}|{Description} with id: {Id}",
                        record, description, id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering for change data notification for record: {Record}", record);
            }
        }

        private int GetNextId(Dictionary<string, int> moniteredDatasets, int startValue, int endValue)
        {
            try
            {
                for (int i = startValue; i < endValue; i++)
                {
                    if (!moniteredDatasets.Values.Contains(i))
                        return i;
                }
                _logger.LogWarning("No available ID found in range {StartValue} to {EndValue}", startValue, endValue);
                return -1;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting next ID");
            }
            return 0;
        }

        private void RegisterForRtDataNotification(string server, string key, string well, string run, string record, string description)
        {
            try
            {
                if (_adiConnection != null && !_datasetsForRtDataMonitored.ContainsKey(key))
                {
                    AdiRtRecord realtimeRecord = new AdiRtRecord(_adiConnection, record, AdiConstants.AdiOpenMode, description, true, false, true);
                    realtimeRecord.Well = well;
                    realtimeRecord.Run = run;
                    realtimeRecord.RegisterOnRecordFunction(args => OnRealtimeData(server, well, run, record, description, args), realtimeRecord);
                    realtimeRecord.Open();

                    _datasetsForRtDataMonitored.Add(key, realtimeRecord);
                    
                    _logger.LogInformation("Registered realtime data notification for dataset: {Record}|{Description}",
                        record, description);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering for realtime data notification for record: {Record}", record);
            }
        }

        private object _realtimeDataLock = new object();
        private void OnRealtimeData(string server, string well, string run, string record, string description, object adiRtRecord)
        {
            try
            {
                lock (_realtimeDataLock)
                {
                    if (adiRtRecord is AdiRtRecord)
                    {
                        _logger.LogDebug("Realtime data received for dataset: {Record}|{Description}", record, description);
                        NewChangeDataReceived();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnRealtimeData for record: {Record}", record);
            }
        }

        private void RegisterDatasetAddRemoveNotification(string servername, string well, AdiDataSetNotification.NotificationDelegate del)
        {
            try
            {
                _logger.LogDebug("RegisterDatasetAddRemoveNotification called for server: {Server}, well: {Well}",
                    servername, well);
                
                if (_adiConnection != null)
                {
                    _adiConnection.RegisterDataSetNotificationDelegate(del, servername + "|" + well);
                    _adiConnection
                        .RequestDataSetNotification(
                            new AdiBasePrimaryKey
                            {
                                Well = well
                            }, AdiDataSetNotification.NotifyType.Create, (int)DataChangeEnum.NewDatasetCreated);

                    _adiConnection
                        .RequestDataSetNotification(
                            new AdiBasePrimaryKey
                            {
                                Well = well
                            }, AdiDataSetNotification.NotifyType.Delete, (int)DataChangeEnum.DatasetDeleted);
                    
                    _logger.LogInformation("Dataset add/remove notifications registered successfully");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering dataset add/remove notification");
            }
        }

        private object _datasetChangeDataLock = new object();
        private void AdiDatasetNotification(AdiDataSetNotification.NotifyType notifyType, int id, object param)
        {
            lock (_datasetChangeDataLock)
            {
                if (param is string)
                {
                    string[] splitValues = ((string)param).Split('|');
                    
                    _logger.LogDebug("AdiDatasetNotification received: NotifyType={NotifyType}, Id={Id}, Param={Param}",
                        notifyType, id, param);

                    if (id == (int)DataChangeEnum.NewDatasetCreated || id == (int)DataChangeEnum.DatasetDeleted)
                    {
                        _logger.LogInformation("Dataset {Action}: Server={Server}, Well={Well}",
                            id == (int)DataChangeEnum.NewDatasetCreated ? "created" : "deleted",
                            splitValues.Length > 0 ? splitValues[0] : "unknown",
                            splitValues.Length > 1 ? splitValues[1] : "unknown");
                        
                        RegisterDatasetForNotification(splitValues[0], splitValues[1], _recordsToMonitor);
                        NewChangeDataReceived();
                    }
                    else if (id >= AdiConstants.ADI_CHANGE_START_VALUE)
                    {
                        _logger.LogDebug("Dataset change notification received with id: {Id}", id);
                        NewChangeDataReceived();
                    }
                }
            }
        }

        #region Cleanup

        public void Dispose()
        {
            _logger.LogInformation("Disposing AdiRealtimeMonitor");
            Clean();
        }

        private void Clean()
        {
            _logger.LogDebug("Cleaning up AdiRealtimeMonitor resources");
            RemoveChangeDataNotification();
            CleanupRtRecords();
            CleanupDataServers();
        }

        private void RemoveChangeDataNotification()
        {
            try
            {
                _logger.LogDebug("Removing change data notifications");
                if (_adiEventHandler != null)
                {
                    _adiEventHandler.RunChangeEvent -= AdiEventHandler_RunChangeEvent;
                    if (_adiConnection != null)
                    {
                        _adiConnection.EventHandler = null;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing event handler");
            }
            try
            {
                if (_adiConnection != null)
                {
                    _logger.LogDebug("Cancelling {NotificationCount} dataset notifications", _datasetsForChangeMonitored.Count);
                    foreach (string key in _datasetsForChangeMonitored.Keys)
                    {
                        try
                        {
                            _adiConnection.CancelDataSetNotification(_datasetsForChangeMonitored[key]);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error cancelling dataset notification for key: {Key}", key);
                        }
                    }
                }
                _datasetsForChangeMonitored.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing change data notifications");
            }
        }

        private void CleanupRtRecords()
        {
            try
            {
                _logger.LogDebug("Cleaning up {RecordCount} realtime records", _datasetsForRtDataMonitored.Count);
                foreach (AdiRtRecord rtRecord in _datasetsForRtDataMonitored.Values)
                {
                    try
                    {
                        if (rtRecord != null)
                        {
                            rtRecord.Close();
                            rtRecord.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error disposing realtime record");
                    }
                }
                _datasetsForRtDataMonitored.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up realtime records");
            }
        }

        private void CleanupDataServers()
        {
            lock (_lock)
            {
                try
                {
                    _logger.LogDebug("Cleaning up data server connections");
                    if (_adiConnection != null)
                    {
                        if (_adiConnection.EventHandler != null)
                        {
                            _adiConnection.EventHandler.Dispose();
                        }
                        _adiConnection.Dispose();
                        _adiConnection = null;
                    }

                    if (_adiEventHandler != null)
                    {
                        _adiEventHandler.Dispose();
                        _adiEventHandler = null;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error cleaning up data servers");
                }
            }
        }

        #endregion Cleanup
    }
}

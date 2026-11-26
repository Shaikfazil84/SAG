using Halliburton.Core.Units;
using Halliburton.Core.Units.Interfaces;
using Halliburton.User.Units.Interfaces;
using Microsoft.AspNetCore.SignalR;
using SDS.SurveyQC.Common.Constants;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Helpers;
using SDS.SurveyQC.Common.Interfaces;
using SDS.SurveyQC.Common.Models.Configuration;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Common.Models.Database;
using SDS.SurveyQC.DataProvider.Domain.Models;
using SDS.SurveyQC.DataProvider.Hubs;
using SDS.SurveyQC.DataProvider.Interfaces;

namespace SDS.SurveyQC.DataProvider.Services
{
    /// <summary>
    /// Provides job management functionality for monitoring well data.
    /// </summary>
    public class JobManager : IJobManager
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IDataProvider? _dataProvider;
        private IRealtimeMonitor? _realtimeMonitor;
        private SurveyQCMonitorRequest? _surveyQCMonitorRequest;
        private readonly IServerCommunicator _serverCommunicator;
        private readonly ILogger<JobManager> _logger;
        private readonly IHubContext<SurveyQCHub> _hubContext;
        private readonly IUserUnitsManager _userUnitsManager;
        private readonly IUnitManager _unitManager;
        private readonly IConfigurationUnitsHelper _configurationUnitsHelper;
        private readonly object _monitoringLock = new object();

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="JobManager"/> class.
        /// </summary>
        /// <param name="serviceProvider">The service provider for resolving dependencies.</param>
        /// <param name="dataProvider">The data provider for accessing well data.</param>
        /// <param name="hubContext">The SignalR hub context for broadcasting messages.</param>
        /// <param name="userUnitsManager">The user units manager for accessing the active view option.</param>
        /// <param name="unitManager">The unit manager for unit conversions.</param>
        /// <param name="configurationUnitsHelper">The configuration units helper for unit conversions.</param>
        /// <param name="logger">The logger instance.</param>
        public JobManager(IServiceProvider serviceProvider, 
                            IDataProvider dataProvider, 
                            IHubContext<SurveyQCHub> hubContext, 
                            IUserUnitsManager userUnitsManager,
                            IUnitManager unitManager,
                            IConfigurationUnitsHelper configurationUnitsHelper,
                            ILogger<JobManager> logger)
        {
            _serviceProvider = serviceProvider;
            _serverCommunicator = serviceProvider.GetRequiredService<IServerCommunicator>();
            _dataProvider = dataProvider;
            _hubContext = hubContext;
            _userUnitsManager = userUnitsManager;
            _unitManager = unitManager;
            _configurationUnitsHelper = configurationUnitsHelper;
            _logger = logger;
            _logger.LogInformation("JobManager initialized");
        }

        #endregion Constructor

        #region PublicMethods

        /// <summary>
        /// Starts monitoring for the specified well.
        /// </summary>
        /// <param name="surveyQCMonitorRequest">The SurveyQC monitor request containing well identifier and configuration settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if monitoring started successfully; otherwise, false.</returns>
        public async Task<bool> StartMonitoring(SurveyQCMonitorRequest surveyQCMonitorRequest)
        {
            return await Task.Run(() =>
            {
                lock (_monitoringLock)
                {
                    if (_dataProvider != null && _dataProvider.IsConnected(surveyQCMonitorRequest?.Configuration?.WellIdentifier))
                    {
                        _logger.LogInformation("StartMonitoring called for well: {WellId}, run: {RunNumber}",
                            surveyQCMonitorRequest?.Configuration?.WellIdentifier?.WellId,
                            surveyQCMonitorRequest?.Configuration?.WellIdentifier?.RunNumber);

                        StopRealtimeMonitor();
                        _surveyQCMonitorRequest = surveyQCMonitorRequest;
                        _realtimeMonitor = _serviceProvider.GetService<IRealtimeMonitor>();

                        //if (_realtimeMonitor != null &&
                        //    surveyQCMonitorRequest?.Configuration != null &&
                        //    surveyQCMonitorRequest.Configuration.AzimuthSource != null &&
                        //    surveyQCMonitorRequest.Configuration.InclinationSource != null &&
                        //    surveyQCMonitorRequest.Configuration.WellIdentifier != null)
                        //{

                        //    _logger.LogInformation("Writing surveyQCMonitorRequest configuration to private data for well: {WellId}, run: {RunNumber}",
                        //        surveyQCMonitorRequest.Configuration.WellIdentifier.WellId,
                        //        surveyQCMonitorRequest.Configuration.WellIdentifier.RunNumber);

                        //    if (!_dataProvider.WriteMonitorConfiguration(surveyQCMonitorRequest.Configuration))
                        //    {
                        //        _logger.LogError("Failed to write monitor configuration to private data, continuing with monitoring");
                        //    }

                        //    List<string> recordToMonitor = new List<string>();
                        //    recordToMonitor.Add($"{surveyQCMonitorRequest.Configuration.AzimuthSource.RecordName.Trim()}|{surveyQCMonitorRequest.Configuration.AzimuthSource.RecordDescription.Trim()}");
                        //    recordToMonitor.Add($"{surveyQCMonitorRequest.Configuration.InclinationSource.RecordName.Trim()}|{surveyQCMonitorRequest.Configuration.InclinationSource.RecordDescription.Trim()}");
                        //    recordToMonitor = recordToMonitor.Distinct().ToList();

                        //    _logger.LogInformation("Initializing realtime monitor for {RecordCount} records: {Records}",
                        //        recordToMonitor.Count,
                        //        string.Join(", ", recordToMonitor));

                        //    _realtimeMonitor.Initialize(recordToMonitor, RealtimeDataUpdateEventHandler, RunChangeEventHandler);
                        //    Task.Run(() => RealtimeDataUpdateEventHandler());

                        //    _logger.LogInformation("Monitoring started successfully for well: {WellId}, run: {RunNumber}",
                        //        surveyQCMonitorRequest.Configuration.WellIdentifier.WellId,
                        //        surveyQCMonitorRequest.Configuration.WellIdentifier.RunNumber);
                        //    return true;
                        //}

                        //_logger.LogWarning("Failed to start monitoring - missing required configuration or realtime monitor. RealtimeMonitor: {HasMonitor}, AzimuthSource: {HasAzimuth}, InclinationSource: {HasInclination}",
                        //    _realtimeMonitor != null,
                        //    surveyQCMonitorRequest?.Configuration?.AzimuthSource != null,
                        //    surveyQCMonitorRequest?.Configuration?.InclinationSource != null);
                        //return false;
                    }
                    else
                    {
                        //_logger.LogError("Data provider is not connected for well: {WellId}, run: {RunNumber}. Cannot start monitoring.",
                        //    surveyQCMonitorRequest?.Configuration?.WellIdentifier?.WellId,
                        //    surveyQCMonitorRequest?.Configuration?.WellIdentifier?.RunNumber);
                        //return false;
                    }
                }
                return true;
            });
        }

        /// <summary>
        /// Stops the current monitoring operation.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if monitoring stopped successfully; otherwise, false.</returns>
        public async Task<bool> StopMonitoring()
        {
            return await Task.Run(() =>
            {
                lock (_monitoringLock)
                {
                    _logger.LogInformation("StopMonitoring called");
                    StopRealtimeMonitor();
                    _logger.LogInformation("Monitoring stopped successfully");
                    return true;
                }
            });
        }

        /// <summary>
        /// Gets a value indicating whether monitoring is currently enabled.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if monitoring is enabled; otherwise, false.</returns>
        public async Task<bool> IsMonitoringEnabled()
        {
            return await Task.Run(() =>
            {
                lock (_monitoringLock)
                {
                    _logger.LogDebug("IsMonitoringEnabled called");

                    var isMonitoring = _realtimeMonitor != null && _surveyQCMonitorRequest != null;

                    _logger.LogInformation("Monitoring enabled status: {IsMonitoring}", isMonitoring);

                    return isMonitoring;
                }
            });
        }

        #endregion PublicMethods

        #region PrivateMethods

        private void StopRealtimeMonitor()
        {
            if (_realtimeMonitor != null)
            {
                _logger.LogInformation("Disposing realtime monitor");
                _realtimeMonitor.Dispose();
                _realtimeMonitor = null;
            }
            _surveyQCMonitorRequest = null;
        }

        private void RunChangeEventHandler()
        {
                _logger.LogInformation("RunChangeEventHandler triggered - stopping current monitoring");
                if (_dataProvider != null &&
                        _surveyQCMonitorRequest != null && 
                        _surveyQCMonitorRequest.Configuration != null && 
                        _surveyQCMonitorRequest.Configuration.WellIdentifier != null)
                {
                    DatabaseServerInfo databaseServerInfo = new DatabaseServerInfo()
                    {
                        ServerName = _surveyQCMonitorRequest.Configuration.WellIdentifier.ServerName,
                        Username = _surveyQCMonitorRequest.Configuration.WellIdentifier.Username,
                        Password = _surveyQCMonitorRequest.Configuration.WellIdentifier.Password
                    };
                    _surveyQCMonitorRequest.Configuration.WellIdentifier = _dataProvider.GetActiveWellIdentifier(databaseServerInfo);
                    StartMonitoring(_surveyQCMonitorRequest).GetAwaiter().GetResult();
                }
        }

        private readonly object _realtimeDataLock = new object();
        private void RealtimeDataUpdateEventHandler()
        {
            lock (_realtimeDataLock)
            {
                if (_surveyQCMonitorRequest?.Configuration != null && _dataProvider != null)
                {
                    _logger.LogDebug("RealtimeDataUpdateEventHandler triggered for well: {WellId}, run: {RunNumber}",
                        _surveyQCMonitorRequest.Configuration.WellIdentifier?.WellId,
                        _surveyQCMonitorRequest.Configuration.WellIdentifier?.RunNumber);

                    try
                    {
                        // Create process packet from current survey data
                        var processPacket = CreateProcessPacket(_surveyQCMonitorRequest.Configuration);

                        if (processPacket != null && processPacket.SurveyDataPoints.Count > 0)
                        {
                            _logger.LogInformation("Sending {DataPointCount} survey points to QC Processor for well: {WellId}",
                                processPacket.SurveyDataPoints.Count,
                                _surveyQCMonitorRequest.Configuration.WellIdentifier?.WellId);

                            // Call the Agentic AI QC Processor service
                            var results = _serverCommunicator.PostAsync<List<SurveyQC.Common.Models.Data.SurveyQCResultDataset>>(
                                ServerEnum.Processor,
                                $"{ApiRoutes.SurveyQCProcessor.ControllerRoute}/{ApiRoutes.SurveyQCProcessor.Process}",
                                processPacket).GetAwaiter().GetResult();

                            if (results != null && results.Count > 0)
                            {
                                _logger.LogInformation("Received {ResultCount} result datasets from QC Processor",
                                    results.Count);

                                // Broadcast results via SignalR
                                var surveyQCResult = new SurveyQC.Common.Models.Data.SurveyQCResult
                                {
                                    SurveyQCProcessPacket = processPacket,
                                    ResultDatasets = results,
                                    Status = ProcessingStatus.Completed,
                                    StartedAt = DateTime.UtcNow,
                                    CompletedAt = DateTime.UtcNow
                                };

                                _hubContext.Clients.All.SendAsync("ReceiveSurveyQCResult", surveyQCResult).GetAwaiter().GetResult();
                                _logger.LogInformation("Published SurveyQC result via SignalR for well: {WellId}",
                                    _surveyQCMonitorRequest.Configuration.WellIdentifier?.WellId);
                            }
                            else
                            {
                                _logger.LogWarning("QC Processor returned no results for well: {WellId}",
                                    _surveyQCMonitorRequest.Configuration.WellIdentifier?.WellId);
                            }
                        }
                        else
                        {
                            _logger.LogDebug("No survey data points available for processing");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error calling QC Processor for well: {WellId}",
                            _surveyQCMonitorRequest.Configuration.WellIdentifier?.WellId);
                    }
                }
                else
                {
                    _logger.LogWarning("RealtimeDataUpdateEventHandler called but configuration or data provider is null. Configuration: {HasConfig}, DataProvider: {HasProvider}",
                        _surveyQCMonitorRequest?.Configuration != null,
                        _dataProvider != null);
                }
            }
        }

        /// <summary>
        /// Creates a process packet from the current configuration for QC processing.
        /// </summary>
        /// <param name="configuration">The SurveyQC configuration.</param>
        /// <returns>A process packet ready for the QC Processor service.</returns>
        private SurveyQCProcessPacket? CreateProcessPacket(SurveyQCConfiguration configuration)
        {
            if (configuration?.WellIdentifier == null || _dataProvider == null)
            {
                _logger.LogWarning("Cannot create process packet - configuration or data provider is null");
                return null;
            }

            try
            {
                // Get survey data from the data provider
                var surveyData = _dataProvider.GetSurveyData(configuration.WellIdentifier);

                if (surveyData == null || surveyData.Count == 0)
                {
                    _logger.LogDebug("No survey data available from data provider");
                    return null;
                }

                var processPacket = new SurveyQCProcessPacket
                {
                    Configuration = configuration,
                    SurveyDataPoints = surveyData,
                    Metadata = new Dictionary<string, object>
                    {
                        { "WellId", configuration.WellIdentifier.WellId ?? "Unknown" },
                        { "RunNumber", configuration.WellIdentifier.RunNumber ?? "Unknown" },
                        { "ProcessedAt", DateTime.UtcNow }
                    }
                };

                _logger.LogDebug("Created process packet with {DataPointCount} survey points",
                    surveyData.Count);

                return processPacket;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating process packet for well: {WellId}",
                    configuration.WellIdentifier?.WellId);
                return null;
            }
        }

        #endregion PrivateMethods

        #region Cleanup

        /// <summary>
        /// Disposes the JobManager and releases all resources.
        /// </summary>
        public void Dispose()
        {
            lock (_monitoringLock)
            {
                _logger.LogInformation("Disposing JobManager");
                StopRealtimeMonitor();
            }
        }

        #endregion Cleanup
    }
}
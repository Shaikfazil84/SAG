using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Comms;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Practices.Prism.Events;
using Serilog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sperry.MxS.Agent.Server.Controllers
{
    //[Authorize]
    [ApiController]
    [Route(MxSWebAppEndPointConstants.BaseUrl)]
    public class MxSAgentController : ControllerBase
    {
        private readonly IDatabaseServerMonitor _databaseServerMonitor;
        private readonly ISendService _sendService;
        private IWellMonitor _wellMonitor;
        private readonly IApiSettingsService _apiSettingsService;
        private readonly IReceiveService _receiveService;
        private readonly IEventChangehandlers _eventChangehandlers;
        private readonly ISurveyDataSchemaProvider _surveyDataSchemaProvider;
        private readonly IServerRealtimeService _clientRealtimeservice;
        private readonly ILogger<MxSAgentController> _logger;
        private readonly IUserSettings _userSettings;
        private readonly IEventAggregator _eventAggregator;
        private readonly IIfsService _ifsService;
        private readonly IIfsReceiveService _ifsReceiveService;
        private IMxSServerInfo _mxsServerVersion;
        private readonly ILogService _logService;
        private IList<LogMessage> _logs;

        public MxSAgentController(ILoggerFactory loggerFactory, IApiSettingsService apiSettingsService, IDatabaseServerMonitor databaseServerMonitor, IWellMonitor wellMonitor, IEventChangehandlers eventChangehandlers,
            ISendService sendService, IReceiveService receiveService, IUserSettings userSettings, IServerRealtimeService mxSClientRealtimeservice, IEventAggregator eventAggregator, ISurveyDataSchemaProvider surveyDataSchemaProvider, IMxSServerInfo mxsServerVersion, ILogService logService, IList<LogMessage> logs,
            IIfsService ifsService, IIfsReceiveService ifsReceiveService)
        {
            _logger = loggerFactory.CreateLogger<MxSAgentController>();
            _databaseServerMonitor = databaseServerMonitor;
            _surveyDataSchemaProvider = surveyDataSchemaProvider;
            _clientRealtimeservice = mxSClientRealtimeservice;
            _sendService = sendService;
            _receiveService = receiveService;
            _wellMonitor = wellMonitor;
            _userSettings = userSettings;
            _apiSettingsService = apiSettingsService;
            _eventAggregator = eventAggregator;
            _eventChangehandlers = eventChangehandlers;
            _mxsServerVersion = mxsServerVersion;
            _logService = logService;
            _logs = logs;
            _ifsService = ifsService;
            _ifsReceiveService = ifsReceiveService;
        }

        [HttpGet]
        public string Default()
        {
            return "You have reached the MxSAgent Controller";
        }

        [HttpGet]
        [Route(nameof(SendAll))]
        public IActionResult SendAll()
        {
            try
            {
                _sendService.SendAll();
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }

            return Ok();
        }


        [HttpGet]
        [Route(nameof(GetAll))]
        public IActionResult GetAll()
        {
            try
            {
                _receiveService.ReceiveAll();
                _ifsReceiveService.ReceiveAll();
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
            return Ok();
        }

        [HttpGet]
        [Route(nameof(GetAvailableservers))]
        public IActionResult GetAvailableservers()
        {
            try
            {
                var availableServers = _apiSettingsService.GetAvailableServers();
                return Ok(availableServers);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(nameof(GetSagDescriptions))]
        public IActionResult GetSagDescriptions([FromQuery] string well, [FromQuery] string run)
        {
            var result = new ResultObject<List<string>>();
            try
            {
                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return BadRequest("Well and Run are required");
                }

                List<string> descriptions = _wellMonitor.GetRecordDescriptions(MxSConstants.SurveyRecordName, well, run);
                result.Data = descriptions ?? new List<string>();
                result.Success = true;
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route(nameof(Apply))]
        public async Task<IActionResult> Apply([FromBody] UserSettingsService userSettings)
        {
            try
            {
                if (userSettings != null)
                {

                    if (_userSettings.EnableSend != userSettings.EnableSend)
                    {
                        await _sendService.InitSend(userSettings.EnableSend);
                    }
                    if (_userSettings.EnableReceive != userSettings.EnableReceive)
                    {
                        await _receiveService.InitReceive(userSettings.EnableReceive);
                    }

                    // Start/stop IFS auto-processing only when both Send AND IFS are enabled.
                    bool ifsNowEnabled = userSettings.EnableSend && userSettings.EnableIfs;
                    bool ifsWasEnabled = _userSettings.EnableSend && _userSettings.EnableIfs;
                    bool ifsRecordChanged = ifsNowEnabled && ifsWasEnabled &&
                        (!string.Equals(_userSettings.IfsRecordName, userSettings.IfsRecordName, StringComparison.OrdinalIgnoreCase) ||
                         !string.Equals(_userSettings.IfsDescription, userSettings.IfsDescription, StringComparison.OrdinalIgnoreCase) ||
                         !string.Equals(_userSettings.IfsDepthVariable, userSettings.IfsDepthVariable, StringComparison.OrdinalIgnoreCase) ||
                         !string.Equals(_userSettings.IfsInclinationVariable, userSettings.IfsInclinationVariable, StringComparison.OrdinalIgnoreCase) ||
                         !string.Equals(_userSettings.IfsAzimuthVariable, userSettings.IfsAzimuthVariable, StringComparison.OrdinalIgnoreCase));

                    if (ifsNowEnabled && (!ifsWasEnabled || ifsRecordChanged))
                    {
                        if (ifsRecordChanged)
                            _ifsService.StopAutoProcessing();
                        _userSettings.IfsRecordName = userSettings.IfsRecordName;
                        _userSettings.IfsDescription = userSettings.IfsDescription;
                        _userSettings.IfsDepthVariable = userSettings.IfsDepthVariable;
                        _userSettings.IfsInclinationVariable = userSettings.IfsInclinationVariable;
                        _userSettings.IfsAzimuthVariable = userSettings.IfsAzimuthVariable;
                        _ifsService.StartAutoProcessing(userSettings.IfsRecordName, userSettings.IfsDescription,
                            userSettings.IfsDepthVariable, userSettings.IfsInclinationVariable, userSettings.IfsAzimuthVariable);
                    }
                    else if (!ifsNowEnabled && ifsWasEnabled)
                        _ifsService.StopAutoProcessing();

                    // Start/stop IFS Receive polling (writes WebApp results+config back to InSite).
                    bool ifsReceiveNowEnabled = userSettings.EnableReceive && userSettings.EnableIfs;
                    bool ifsReceiveWasEnabled = _userSettings.EnableReceive && _userSettings.EnableIfs;
                    if (ifsReceiveNowEnabled && !ifsReceiveWasEnabled)
                        _ifsReceiveService.StartReceiveService();
                    else if (!ifsReceiveNowEnabled && ifsReceiveWasEnabled)
                        _ifsReceiveService.StopReceiveService();

                    // Start/stop Sag Correction monitoring — requires Send enabled.
                    bool sagNowEnabled = userSettings.EnableSend && userSettings.EnableSagMonitoring && !string.IsNullOrWhiteSpace(userSettings.SagDescription);
                    bool sagWasEnabled = _userSettings.EnableSend && _userSettings.EnableSagMonitoring && !string.IsNullOrWhiteSpace(_userSettings.SagDescription);
                    if (sagNowEnabled && !sagWasEnabled)
                    {
                        string sagKey = MxSConstants.SurveyRecordName + "|" + userSettings.SagDescription.Trim();
                        _wellMonitor.AddNewRecordsForMonitoring(new List<string> { sagKey });
                        Log.Information($"Sag correction monitoring enabled for description: {userSettings.SagDescription}");
                        _clientRealtimeservice.BroadcastAgentMessage($"Sag correction monitoring enabled for: {userSettings.SagDescription}", MxSSaveCallerEnum.Agent);
                    }
                    else if (sagNowEnabled && sagWasEnabled && !_userSettings.SagDescription.Equals(userSettings.SagDescription, StringComparison.OrdinalIgnoreCase))
                    {
                        // Description changed — register the new one (old remains registered but won't match in SendService)
                        string sagKey = MxSConstants.SurveyRecordName + "|" + userSettings.SagDescription.Trim();
                        _wellMonitor.AddNewRecordsForMonitoring(new List<string> { sagKey });
                        Log.Information($"Sag correction monitoring changed to description: {userSettings.SagDescription}");
                        _clientRealtimeservice.BroadcastAgentMessage($"Sag correction monitoring changed to: {userSettings.SagDescription}", MxSSaveCallerEnum.Agent);
                    }
                    else if (!sagNowEnabled && sagWasEnabled)
                    {
                        Log.Information("Sag correction monitoring disabled");
                        _clientRealtimeservice.BroadcastAgentMessage("Sag correction monitoring disabled", MxSSaveCallerEnum.Agent);
                    }

                    _userSettings.EnableSend = userSettings.EnableSend;
                    _userSettings.EnableReceive = userSettings.EnableReceive;
                    _userSettings.EnableIfs = userSettings.EnableIfs;
                    _userSettings.IfsRecordName = userSettings.IfsRecordName;
                    _userSettings.IfsDescription = userSettings.IfsDescription;
                    _userSettings.IfsDepthVariable = userSettings.IfsDepthVariable;
                    _userSettings.IfsInclinationVariable = userSettings.IfsInclinationVariable;
                    _userSettings.IfsAzimuthVariable = userSettings.IfsAzimuthVariable;
                    _userSettings.EnableSagMonitoring = userSettings.EnableSagMonitoring;
                    _userSettings.SagDescription = userSettings.SagDescription;

                    return Ok(_userSettings);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
            return BadRequest();
        }

        [HttpGet]
        [Route(nameof(GetActiveWellRunServer))]
        public IActionResult GetActiveWellRunServer()
        {
            try
            {
                return Ok(_eventChangehandlers.GetActiveServerWellRun());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
            }
            return BadRequest();
        }

        [HttpGet]
        [Route(nameof(GetDefaultConfigurations))]
        public IActionResult GetDefaultConfigurations()
        {
            try
            {
                return Ok(_eventChangehandlers.GetActiveServerWellRun());
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(nameof(UpdateServer))]
        public async Task<IActionResult> UpdateServer([FromQuery] string serverName)
        {
            try
            {
                ResultObject<MxSServerDeatils> mxsServer = await _mxsServerVersion.GetMxSServerDetails(serverName);
                if (mxsServer?.Data != null && mxsServer.Success)
                {
                    Log.Information($"{serverName} server authenticated successfully ");
                    _clientRealtimeservice.BroadcastAgentMessage($"{serverName} server authenticated successfully ", MxSSaveCallerEnum.Agent);
                    return Ok(mxsServer);
                }
                Log.Information($"Connected to {serverName} server is failed");
                _clientRealtimeservice.BroadcastAgentMessage($"Connected to {serverName} server is failed", MxSSaveCallerEnum.Agent);
                return BadRequest(mxsServer);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
            }

            return Ok();
        }

        [HttpGet]
        [Route(nameof(PlayAudio))]
        public IActionResult PlayAudio([FromQuery] bool playAudio)
        {
            try
            {
                if (_userSettings != null)
                {
                    _userSettings.EnableAudio = playAudio;
                    return Ok(playAudio);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
            return BadRequest();
        }

        [HttpGet]
        [Route(nameof(OpenFolder))]
        public IActionResult OpenFolder([FromQuery] string path)
        {
            path = Uri.UnescapeDataString(path);
            try
            {
                if (!FileHelper.OpenFolder(path))
                {
                    return BadRequest("Folder does not exist");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
            }
            return Ok();
        }

        [HttpGet]
        [Route(nameof(GetLatestLogs))]
        public IActionResult GetLatestLogs([FromQuery] string path)
        {
            ResultObject<List<string>> result = new ResultObject<List<string>>();
            try
            {
                path = Uri.UnescapeDataString(path);
                result.Data = _logService.GetLatestLogMessages(path, 100).Result;
                if (result.Data.Count > 0)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            { }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(nameof(GetMxSWebApp))]
        public IActionResult GetMxSWebApp()
        {
            try
            {
                return Ok(_mxsServerVersion.GetMxSWebApp());

            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(nameof(GetLogs))]
        public IActionResult GetLogs()
        {
            try
            {
                ResultObject<IList<LogMessage>> resultObject = new ResultObject<IList<LogMessage>>()
                {
                    Data = _logs,
                    Success = true
                };
                return Ok(resultObject);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }
    }
}

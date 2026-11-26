using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
   // [Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class BackupServerSettingController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSServerConfigurationService _serverConfigurationService;

        public BackupServerSettingController(ILoggerFactory loggerFactory, IMxSServerConfigurationService serverConfigurationService)
        {
            _logger = loggerFactory.CreateLogger<BackupServerSettingController>();
            _serverConfigurationService = serverConfigurationService;
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddBackupServer)]
        public IActionResult AddBackupServerSetting([FromBody] ApiServerSettings apiServerSettings)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _serverConfigurationService.AddBackupServer(apiServerSettings);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                string errorMsg = $"Error on adding a apiServerSettings {apiServerSettings.Name}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
        [HttpGet]
        [Route(DataProviderRouteConstants.GetBackupServers)]
        public IActionResult GetBackupServers()
        {
            ResultObject<List<ApiServerSettings>> result = new ResultObject<List<ApiServerSettings>>();
            try
            {
                result = _serverConfigurationService.GetBackupServers();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ApiServerSettings>>();
                string errorMsg = "Error on getting GetBackupServerSettings";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteBackupServer)]
        public IActionResult DeleteBackupServer([FromBody] Guid id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _serverConfigurationService.DeleteBackupServer(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                string errorMsg = $"Error on adding a apiServerSettings {id}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}

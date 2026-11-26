using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.WebApp.Services;

namespace Sperry.MxS.WebApp.Server.Controllers
{

    [Authorize]
    [Route(VersionRouteConstants.BaseRoute)]
    [ApiController]
    public class AppInsightsController : ControllerBase
    {
        private readonly ILogger _logger;
        private AppInsightsService _appInsightsService;
        public AppInsightsController(AppInsightsService appInsightsService, ILoggerFactory loggerFactory)
        {
            _appInsightsService = appInsightsService;
            _logger = loggerFactory.CreateLogger<AppInsightsController>();
        }

        [HttpPost]
        [Route(nameof(GetLogs))]
        public IActionResult GetLogs([FromBody] string encryptedQuery)
        {
            Func<string> function = () => _appInsightsService.GetLogs(encryptedQuery);
            return HandleException(function);
        }

        private IActionResult HandleException(Func<string> function)
        {
            try
            {
                string answer = function.Invoke();
                return Ok(answer);
            }
            catch (Exception ex)
            {
                var c = MethodNameHelper.GetMethodContextName();
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                return BadRequest(ex);
            }
        }
    }
}

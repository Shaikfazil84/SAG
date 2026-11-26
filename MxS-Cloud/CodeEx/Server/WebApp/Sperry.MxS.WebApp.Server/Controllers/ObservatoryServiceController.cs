using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(ObservatoryServiceRouteMapConstants.BaseRoute)]
    public class ObservatoryServiceController : ControllerBase
    {
        private readonly ILogger _logger;
        private IMxSObservatoryNotificationService _observatoryNotificationService;

        public ObservatoryServiceController(ILoggerFactory loggerFactory, IMxSObservatoryNotificationService observatoryNotificationService)
        {
            _logger = loggerFactory.CreateLogger<ObservatoryServiceController>();
            _observatoryNotificationService = observatoryNotificationService;
        }

        [HttpPost]
        [Route(ObservatoryServiceRouteMapConstants.BroadcastWellChange)]
        public IActionResult BroadcastWellChange(Guid id, [FromBody] List<Guid> correctedSurveyIds)
        {
            ResultObject result;
            try
            {
                result = _observatoryNotificationService.BroadcastWellChange(GetAccessToken(Request),id, correctedSurveyIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in BroadcastWellChange with id {id}");
            }
            return BadRequest(result);
        }
    }
}

using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(SagRouteConstants.BaseRoute)]
    public class SagController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSSagService _sagService;

        public SagController(IMxSSagService sagService, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<SagController>();
            _sagService = sagService;
        }

        /// <summary>
        /// Stores the sag correction input set for a run. Called by the Agent on CreateRun.
        /// </summary>
        [HttpPost]
        [Route(SagRouteConstants.ProcessSagInputs)]
        public IActionResult ProcessSagInputs([FromBody] SagProcessRequest request)
        {
            var result = new ResultObject<SagInputResponse>();
            try
            {
                if (request == null || request.WellInfo == null)
                {
                    result.AddError("Sag input request is missing well/run information");
                    return BadRequest(result);
                }

                result = _sagService.ProcessSagInputs(GetAccessToken(Request), request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error processing sag inputs");
            }
            return BadRequest(result);
        }
    }
}

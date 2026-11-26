using System;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class SagController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSSagService _sagService;

        public SagController(ILoggerFactory loggerFactory, IMxSSagService sagService)
        {
            _logger = loggerFactory.CreateLogger<SagController>();
            _sagService = sagService;
        }

        /// <summary>
        /// Persists the sag correction input set for a run. Called internally by WebApp.
        /// </summary>
        [HttpPost]
        [Route(DataProviderRouteConstants.SaveSagInputs)]
        public IActionResult SaveSagInputs([FromBody] SagProcessRequest request)
        {
            var result = new ResultObject<SagInputResponse>();
            try
            {
                result = _sagService.SaveSagInputs(request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<SagInputResponse>();
                var errorMsg = "Error saving sag inputs";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}

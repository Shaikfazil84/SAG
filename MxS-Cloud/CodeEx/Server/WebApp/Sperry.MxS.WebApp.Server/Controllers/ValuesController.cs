using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(ValuesConstants.BaseRoute)]
    public class ValuesController : ControllerBase
    {
        private ILogger _logger;
        private readonly IMxSWellService _wellService;

        public ValuesController(ILoggerFactory loggerFactory, IMxSWellService mxSWellService)
        {
            _logger = loggerFactory.CreateLogger<ValuesController>();
            _wellService = mxSWellService;
        }

        [HttpGet]
        [Route(ValuesConstants.Get)]
        public ResultObject<Well> Get(Guid id)
        {
            var result = new ResultObject<Well>();
            if (!ModelState.IsValid)
            {
                result.AddModelBindingErrors(ModelState);
                _logger.LogCritical(result.Message);
                return result;
            }

            _logger.LogInformation($"Get Well with id {id}");
            result = _wellService.BuildWell(GetAccessToken(Request), id);
            result.AddMessage($"Get Well with id {id}");
            return result;
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Processor.Common.Interfaces;

namespace Sperry.MxS.Processor.Server.Controllers
{
    [Route(MxSProcessorEndPointConstants.BaseRoot)]
    public class IfsProcessorController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSIfsProcessorService _ifsProcessorService;  

        public IfsProcessorController(IMxSIfsProcessorService ifsProcessorService, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<IfsProcessorController>();
            _ifsProcessorService = ifsProcessorService;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ProcessIfsCalculation)]
        public IActionResult ProcessIfsCalculation([FromBody] IfsCalculationRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();
            try
            {
                result = _ifsProcessorService.ProcessIfsCalculation(request);
                if (result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error in IFS calculation endpoint");
            }

            return BadRequest(result);
        }
    }
}

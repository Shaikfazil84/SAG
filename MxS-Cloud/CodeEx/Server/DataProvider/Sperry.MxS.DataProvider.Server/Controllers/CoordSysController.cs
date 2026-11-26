using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.DataProvider.Common.Interfaces;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.CoordSys;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class CoordSysController : Controller
    {
        private readonly IMxSCoordSysService _magneticModelService;
        private readonly ILogger _logger;

        public CoordSysController(IMxSCoordSysService magneticModelService, ILoggerFactory loggerFactory)
        {
            _magneticModelService = magneticModelService;
            _logger = loggerFactory.CreateLogger<CoordSysController>();
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetMagneticModelsInfo)]
        public IActionResult GetMagneticModelsInfo()
        {
            ResultObject<Dictionary<string, string>> result;
            try
            {
                result = _magneticModelService.GetMagneticModelsInfo();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Dictionary<string, string>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddMagneticModel)]
        public IActionResult AddMagneticModel([FromBody] MagneticModel magneticModel)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _magneticModelService.AddMagneticModel(magneticModel);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error on adding magnetic model";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetMagneticModels)]
        public IActionResult GetMagneticModels()
        {
            ResultObject<List<MagneticModel>> result = new ResultObject<List<MagneticModel>>();
            try
            {
                result = _magneticModelService.GetMagneticModels();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<MagneticModel>>();
                var errorMsg = $"Error on getting magnetic models";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}

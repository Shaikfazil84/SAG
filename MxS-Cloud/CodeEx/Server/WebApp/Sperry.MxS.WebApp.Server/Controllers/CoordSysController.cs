using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(CoordSysRouteConstants.BaseRoute)]
    public class CoordSysController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSCoordSysService _coordSysService;
        public CoordSysController(ILoggerFactory loggerFactory,IMxSCoordSysService coordSysService)
        {
            _logger = loggerFactory.CreateLogger<CoordSysController>();
            _coordSysService = coordSysService;
        }

        [HttpPost]
        [Route(CoordSysRouteConstants.AddMagneticModel)]
        public IActionResult AddMagneticModel()
        {
            ResultObject result;
            try
            {
                var model = Request.Form["model"];
                MagneticModel magneticModel = JsonConvert.DeserializeObject<MagneticModel>(model);
                magneticModel.Data = ReadFilesFromContext();

                result = _coordSysService.AddMagneticModel(magneticModel);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(nameof(GetMagneticModelsInfo))]
        public IActionResult GetMagneticModelsInfo()
        {
            ResultObject<Dictionary<string, string>> result;
            try
            {
                result = _coordSysService.GetMagneticModelsInfo();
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
        [Route(CoordSysRouteConstants.CalculateMagValues)]
        public IActionResult CalculateMagValues([FromBody] CalcMagValues magValues)
        {
            ResultObject<CalcMagValues> result;
            try
            {
                result = _coordSysService.CalculateMagValues(magValues);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CalcMagValues>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CoordSysRouteConstants.CalculateMFMValues)]
        public IActionResult CalculateMFMValues([FromBody] Waypoint waypoint)
        {
            ResultObject<Waypoint> result = new ResultObject<Waypoint>();
            try
            {
                result = _coordSysService.CalculateMFMValues(GetAccessToken(Request), waypoint);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in Getting CalculateMFMValues ");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CoordSysRouteConstants.CalculateGridConvergence)]
        public IActionResult CalculateGridConvergence([FromBody] Waypoint waypoint)
        {
            ResultObject<Waypoint> result = new ResultObject<Waypoint>();
            try
            {
                result = _coordSysService.CalculateGridConvergence(GetAccessToken(Request), waypoint);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in Getting CalculateMFMValues ");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(CoordSysRouteConstants.GetZoneData)]
        public IActionResult GetZoneData(string zoneId)
        {
            ResultObject<GridCoordSystem> result;
            try
            {
                result = _coordSysService.GetZoneData(zoneId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<GridCoordSystem>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CoordSysRouteConstants.GetCoordinates)]
        public IActionResult GetCoordinates([FromBody] Coordinates coordinates)
        {
            ResultObject<Coordinates> result;
            try
            {
                result = _coordSysService.GetCoordinates(coordinates);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Coordinates>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(nameof(GetCoordinate2D))]
        public IActionResult GetCoordinate2D([FromBody] BasicCoordInput basicCoordInput)
        {
            ResultObject<Coordinate2D> result;
            try
            {
                result = _coordSysService.CalculateMapCoordinates(basicCoordInput);
                if (result != null && result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Coordinate2D>();
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(nameof(CalculateMagneticParameters))]
        public IActionResult CalculateMagneticParameters([FromBody] AdvancedCoordInput advancedCoordInput)
        {
            ResultObject<CalcMagValues> result;
            try
            {
                CalcMagValues magValues = new CalcMagValues();
                result = _coordSysService.CalculateMagneticParameters(advancedCoordInput);
                if (result != null && result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CalcMagValues>();
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        private byte[] ReadFilesFromContext()
        {
            if (Request.Form.Files.Count > 0)
            {
                foreach (IFormFile streamFile in Request.Form.Files)
                {
                    if (streamFile != null)
                    {
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            streamFile.OpenReadStream();
                            streamFile.CopyTo(memoryStream);
                            return memoryStream.ToArray();
                        }
                    }
                }
            }

            return default;
        }
    }
}

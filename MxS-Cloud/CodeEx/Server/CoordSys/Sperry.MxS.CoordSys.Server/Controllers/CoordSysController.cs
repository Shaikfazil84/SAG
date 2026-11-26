using CoordSys;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.ThirdPartyWrapper;
using System.IO;
using System;
using Sperry.MxS.CoordSys.Common.Models;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Sperry.MxS.CoordSys.Common.Models.Results;
using Sperry.MxS.CoordSys.Common.Constants.Routes.DataProvider;
using Sperry.MxS.CoordSys.Common.Interfaces.Services;

namespace Sperry.MxS.CoordSys.Server.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CoordSysController : ControllerBase
    {
        private IMxsCoordSysService _coordSysService;
        private readonly IMxSMagneticModelService _magneticModelService;
        private readonly ILogger _logger;
        private IMxSCoordService _mxSCoordService;
        public CoordSysController(ILoggerFactory loggerFactory, IMxsCoordSysService coordSysService, IMxSMagneticModelService magneticModelService,IMxSCoordService mxSCoordService)
        {
            _coordSysService = coordSysService;
            _logger = loggerFactory.CreateLogger<CoordSysController>();
            _magneticModelService = magneticModelService;
            _mxSCoordService = mxSCoordService;
        }
        [AllowAnonymous]
        [HttpGet]
        public string Default()
        {
            return "You have reached the CoordSys Controller!";
        }

        [HttpPost]
        [Route(nameof(AddMagneticModel))]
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
                //_logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(nameof(CalculateMFMValues))]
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
        [Route(nameof(CalculateGridConvergence))]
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

        [HttpPost]
        [Route(nameof(CalculateMagValues))]
        public IActionResult CalculateMagValues(CalcMagValues magValues)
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
                //_log.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(nameof(GetZoneData))]
        public IActionResult GetZoneData(string zoneId)
        {
            _logger.LogCritical($"Cordsys microservcice GetZoneData method called");
            ResultObject<GridCoordSystem> result = new ResultObject<GridCoordSystem>();
            try
            {
                result = _coordSysService.GetCoordSysString(zoneId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in getting CoordSysString");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(nameof(GetCoordinates))]
        public IActionResult GetCoordinates(Coordinates coordinates)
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
                //_log.LogCritical(0, ex, "Error searching for wells");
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
                if(result != null && result.Success)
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

        [HttpPost]
        [Route(nameof(CalculateGeographicCoordinates))]
        public IActionResult CalculateGeographicCoordinates([FromBody] BasicCoordInput basicCoordInput)
        {
            ResultObject<Coordinate2D> result= new ResultObject<Coordinate2D>();
            try
            {
                result.Data = _mxSCoordService.CalculateGeographicCoordinates(basicCoordInput);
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
    }
}

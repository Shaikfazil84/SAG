using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Observatory;
using Sperry.MxS.Core.Common.Results;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(ObservatoryRouteConstants.BaseRoute)]

    public class ObservatoryController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSObservatoryService _observatoryService;
        public ObservatoryController(ILoggerFactory loggerFactory, IMxSObservatoryService mxSObservatory)
        {
            _logger = loggerFactory.CreateLogger<ObservatoryController>();
            _observatoryService = mxSObservatory;
        }

        [HttpGet]
        [Route(ObservatoryRouteConstants.GetBgsFirstObservatoryReadingDate)]
        public IActionResult GetBgsFirstObservatoryReadingDate(Guid stationId)
        {
            ResultObject<DateTime?> result = new ResultObject<DateTime?>();
            try
            {
                result = _observatoryService.GetBgsFirstObservatoryReadingDate(GetAccessToken(Request), stationId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsFirstObservatoryReadingDate with stationId {stationId}");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ObservatoryRouteConstants.GetObservatoryStations)]
        public IActionResult GetObservatoryStations()
        {
            ResultObject<List<ObservatoryStation>> result = new ResultObject<List<ObservatoryStation>>();
            try
            {
                result = _observatoryService.GetObservatoryStations(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetObservatoryStations");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ObservatoryRouteConstants.GetBgsObservatoryStationWithoutReadings)]
        public IActionResult GetBgsObservatoryStationWithoutReadings(Guid stationId)
        {
            ResultObject<ObservatoryStation> result = new ResultObject<ObservatoryStation>();
            try
            {
                result = _observatoryService.GetBgsObservatoryStationWithoutReadings(GetAccessToken(Request),stationId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsObservatoryStationWithoutReadings with stationId {stationId}");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ObservatoryRouteConstants.GetBgsObservatoryReadings)]
        public IActionResult GetBgsObservatoryReadings([FromBody] ObservatoryReadingsRequest observatoryReadingsRequest)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();
            try
            {
                result = _observatoryService.GetBgsObservatoryReadings(GetAccessToken(Request), observatoryReadingsRequest);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsObservatoryReadings with stationId {observatoryReadingsRequest.StationId}, startTime {observatoryReadingsRequest.StartTime}, endTime {observatoryReadingsRequest.EndTime}");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ObservatoryRouteConstants.GetFutureObservatoryReadings)]
        public IActionResult GetFutureObservatoryReadings([FromQuery] Guid stationId)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();
            try
            {
                result = _observatoryService.GetFutureObservatoryReadings(GetAccessToken(Request),stationId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetFutureObservatoryReadings with stationId {stationId}");
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(ObservatoryRouteConstants.DeleteObservatoryReadings)]
        public IActionResult DeleteObservatoryReadings([FromBody] List<Guid> readingIds)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _observatoryService.DeleteObservatoryReadings(GetAccessToken(Request),readingIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on deleting ObservatoryReadings");
            }
            return BadRequest(result);
        }
        
        [HttpGet]
        [Route(ObservatoryRouteConstants.GetBgsStartAndEndObservatoryReadingDate)]
        public IActionResult GetBgsStartAndEndObservatoryReadingDate(Guid stationId)
        {
            ResultObject<ObservatoryResponse> result = new ResultObject<ObservatoryResponse>();
            try
            {
                result = _observatoryService.GetBgsStartAndEndObservatoryReadingDate(GetAccessToken(Request), stationId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsFirstObservatoryReadingDate with stationId {stationId}");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ObservatoryRouteConstants.GetFirstObservatoryReadingDate)]
        public IActionResult GetFirstObservatoryReadingDate(Guid stationId)
        {
            ResultObject<ObservatoryDateInfo> result = new ResultObject<ObservatoryDateInfo>();
            try
            {
                result = _observatoryService.GetFirstObservatoryReadingDate(GetAccessToken(Request), stationId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsFirstObservatoryReadingDate with stationId {stationId}");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ObservatoryRouteConstants.GetFirstAndLastValue)]
        public IActionResult GetFirstAndLastValue(Guid stationId)
        {
            ResultObject<ObservatoryDateInfo> result = new ResultObject<ObservatoryDateInfo>();
            try
            {
                result = _observatoryService.GetFirstAndLastValue(GetAccessToken(Request), stationId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsFirstObservatoryReadingDate with stationId {stationId}");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ObservatoryRouteConstants.GetCurrentObservatoryStationDate)]
        public IActionResult GetCurrentObservatoryStationDate(Guid stationId)
        {
            ResultObject<ObservatoryDateInfo> result = new ResultObject<ObservatoryDateInfo>();
            try
            {
                result = _observatoryService.GetCurrentObservatoryStationDate(GetAccessToken(Request), stationId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsFirstObservatoryReadingDate with stationId {stationId}");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ObservatoryRouteConstants.GetObservatoryReadings)]
        public IActionResult GetObservatoryReadings([FromBody] ObservatoryReadingsRequest observatoryReadingsRequest)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();
            try
            {
                result = _observatoryService.GetObservatoryReadings(GetAccessToken(Request), observatoryReadingsRequest);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetObservatoryReadings with stationId {observatoryReadingsRequest.StationId}, startTime {observatoryReadingsRequest.StartTime}, endTime {observatoryReadingsRequest.EndTime}");
            }
            return BadRequest(result);
        }
    }
}


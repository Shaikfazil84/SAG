using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Observatory;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
  //  [Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class ObservatoryController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSObservatoryService _observatoryService;

        public ObservatoryController(ILoggerFactory loggerFactory, IMxSObservatoryService observatoryService)
        {
            _logger = loggerFactory.CreateLogger<ObservatoryController>();
            _observatoryService = observatoryService;
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetObservatoryReadingDate)]
        public IActionResult GetBgsFirstObservatoryReadingDate([FromBody] Guid stationId)
        {
            ResultObject<DateTime?> result = new ResultObject<DateTime?>();
            try
            {
                result = _observatoryService.GetBgsFirstObservatoryReadingDate(stationId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<DateTime?>();
                string errorMsg = $"exception getting ObservatoryStation with stationId {stationId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetObservatoryStations)]
        public IActionResult GetObservatoryStations()
        {
            ResultObject<List<ObservatoryStation>> result = new ResultObject<List<ObservatoryStation>>();
            try
            {
                result = _observatoryService.GetObservatoryStations();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ObservatoryStation>>();
                string errorMsg = $"exception getting ObservatoryStations";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetBgsObservatoryStationWithoutReadings)]
        public IActionResult GetBgsObservatoryStationWithoutReadings([FromBody] Guid stationId)
        {
            ResultObject<ObservatoryStation> result = new ResultObject<ObservatoryStation>();
            try
            {
                result = _observatoryService.GetBgsObservatoryStationWithoutReadings(stationId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ObservatoryStation>();
                string errorMsg = $"exception getting ObservatoryStation with Id {stationId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetBgsObservatoryReadings)]
        public IActionResult GetBgsObservatoryReadings([FromBody] ObservatoryReadingsRequest observatoryReadingsRequest)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();
            try
            {
                result = _observatoryService.GetBgsObservatoryReadings(observatoryReadingsRequest.StationId, observatoryReadingsRequest.StartTime, observatoryReadingsRequest.EndTime);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ObservatoryReading>>();
                string errorMsg = $"exception getting Observatory readings with stationId {observatoryReadingsRequest.StationId}, startTime {observatoryReadingsRequest.StartTime}, endTime {observatoryReadingsRequest.EndTime}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetFutureObservatoryReadings)]
        public IActionResult GetFutureObservatoryReadings([FromBody] Guid stationId)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();
            try
            {
                result = _observatoryService.GetFutureObservatoryReadings(stationId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ObservatoryReading>>();
                string errorMsg = $"exception getting ObservatoryStation with stationId {stationId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteObservatoryReadings)]
        public IActionResult DeleteObservatoryReadings([FromBody] List<Guid> futureReadingIds)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _observatoryService.DeleteObservatoryReadings(futureReadingIds);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                string errorMsg = $"exception deleting Future Date Observatory Readings" + ex.ToString();
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, "Error on getting DeleteObservatoryReadings");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetObservatoryStationsWithState)]
        public IActionResult GetObservatoryStationsWithState([FromBody] bool isActive)
        {
            ResultObject<List<ObservatoryStation>> result = new ResultObject<List<ObservatoryStation>>();
            try
            {
                result = _observatoryService.GetObservatoryStationsWithState(isActive);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ObservatoryStation>>();
                string errorMsg = $"exception getting ObservatoryStations";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetBgsStartAndEndObservatoryReadingDate)]
        public IActionResult GetBgsStartAndEndObservatoryReadingDate([FromBody] Guid stationId)
        {
            ResultObject<ObservatoryResponse> result = new ResultObject<ObservatoryResponse>();
            try
            {
                result = _observatoryService.GetBgsStartAndEndObservatoryReadingDate(stationId);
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


    }
}

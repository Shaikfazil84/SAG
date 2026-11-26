using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(RouteMapConstants.BaseRoute)]
    public class CacheController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly ILocalCacheService _localCacheService;
        private readonly IMxSJobManagerService _jobManagerService;

        public CacheController(ILoggerFactory loggerFactory, ILocalCacheService localCacheService, IMxSJobManagerService jobManagerService)
        {
            _logger = loggerFactory.CreateLogger<CacheController>();
            _localCacheService = localCacheService;
            _jobManagerService = jobManagerService;
        }

        [HttpGet]
        [Route(nameof(GetCacheItem))]
        public IActionResult GetCacheItem()
        {
            ResultObject<List<GetCacheWellData>> result = new ResultObject<List<GetCacheWellData>>();
            try
            {
                result.Data = _localCacheService.GetCacheItem();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on GetCacheItem");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(nameof(GetCacheData))]
        public IActionResult GetCacheData(string key)
        {
            ResultObject<CacheData> result = new ResultObject<CacheData>();
            try
            {
                result.Data = _localCacheService.GetItem<CacheData>(key);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error on Getting CacheData with key: {key}");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(nameof(DeleteCache))]
        public IActionResult DeleteCache([FromBody] List<GetCacheWellData> wellList)
        {
            ResultObject result = new ResultObject();
            try
            {
                result.Success = _localCacheService.RemoveWellCache(wellList);
                return Ok(result);
            }

            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on Deleting Cache");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(nameof(ClearCache))]
        public IActionResult ClearCache()
        {
            ResultObject result = new ResultObject();
            try
            {
                result.Success = _localCacheService.RemoveAll();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on Clearing Cache");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(nameof(GetSaveWellInProgressData))]
        public IActionResult GetSaveWellInProgressData()
        {
            ResultObject<List<SaveWellInProgressData>> result = new ResultObject<List<SaveWellInProgressData>>();
            try
            {
                result.Data = _jobManagerService.GetSaveWellInProgressData();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on GetSaveWellInProgressData");
                result.AddException(ex);
            }
            return BadRequest(result);
        }
    }
}

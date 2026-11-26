using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class BgsWebsiteController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSBgsWebsiteService _bgsWebsiteService;
        public BgsWebsiteController(ILoggerFactory loggerFactory, IMxSBgsWebsiteService bgsWebsiteService)
        {
            _logger = loggerFactory.CreateLogger<BgsWebsiteController>();
            _bgsWebsiteService = bgsWebsiteService;
        }
        [HttpPost]
        [Route(DataProviderRouteConstants.AddBgsWebsiteInfo)]
        public IActionResult AddBgsWebsiteInfo([FromBody] BGSWebsiteInfo website, [FromQuery] string username = null)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _bgsWebsiteService.AddBgsWebsiteInfo(website, username);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                string errorMsg = $"Error on adding a website {website.Websitename}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAllBgsWebsiteInfo)]
        public IActionResult GetAllBgsWebsiteInfo()
        {
            ResultObject<List<BGSWebsiteInfo>> result = new ResultObject<List<BGSWebsiteInfo>>();
            try
            {
                result = _bgsWebsiteService.GetAllBgsWebsiteInfo();
                if(result != null) 
                {
                    return Ok(result);
                }
            }
            catch (Exception ex) 
            {
                result = new ResultObject<List<BGSWebsiteInfo>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetAllBgsWebsiteInfo");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetBgsWebsiteInfo)]
        public IActionResult GetBgsWebsiteInfo([FromBody] Guid id)
        {
            ResultObject<BGSWebsiteInfo> result = new ResultObject<BGSWebsiteInfo>();
            try
            {
                result = _bgsWebsiteService.GetBgsWebsiteInfo(id);
                if(result != null) 
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result = new ResultObject<BGSWebsiteInfo>();
                string errorMsg = "Error on getting GetBgsWebsiteInfo";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteWebsiteInfo)]
        public IActionResult DeleteWebsiteInfo([FromBody] Guid id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _bgsWebsiteService.DeleteWebsiteInfo(id);
                if(result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result = new ResultObject();
                string errorMsg = $"Error deleting website";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Results;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    //ToDo: Kiran - Remove once the new client and agent is deployed
    [Authorize]
    [Route(KeepAliveRouteMapConstants.BaseRoute)]
    public class KeepAliveController : Controller
    {
        [HttpGet]
        [Route(KeepAliveRouteMapConstants.PingToServer)]
        public IActionResult Ping()
        {
            var check = new ResultObject<bool>(true);
            return Ok(check);
        }
    }
}

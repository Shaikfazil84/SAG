using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;
using System.Collections;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Route(VersionRouteConstants.BaseRoute)]
    public class VersionController : Controller
    {
        private const string CLIENTVERSION = "ClientVersion";
        private static Version _version = null;
        private readonly ILogger _logger;

        public VersionController(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<VersionController>();
            if (_version == null)
            {
                _version = GetType().Assembly.GetName().Version;
            }
        }

        [HttpGet]
        [Route(VersionRouteConstants.GetVersion)]
        public IActionResult GetVersion()
        {
            var result = new ResultObject<string>();
            try
            {
                result.Data = _version.ToString();
                return Ok(result);
            }
            catch (Exception ex)
            {
                string message = "Error on get server version";
                result.AddMessageWithException(message, ex);
                _logger.LogCritical(0, ex, message);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(nameof(GetBaseUrl))]
        public string GetBaseUrl()
        {
            var baseUrl = $"{this.Request.Scheme}://{this.Request.Host.Value.ToString()}{this.Request.PathBase.Value}";
            return baseUrl;
        }
    }
}

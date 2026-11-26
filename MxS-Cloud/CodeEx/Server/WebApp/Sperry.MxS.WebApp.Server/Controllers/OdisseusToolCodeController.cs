using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using System.Linq;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(OdisseusToolRouteConstants.BaseRoute)]
    public class OdisseusToolCodeController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSOdisseusToolCodeService _odisseusToolCodeService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        string _toolCodeFile = string.Empty;
        public OdisseusToolCodeController(ILoggerFactory loggerFactory, IMxSOdisseusToolCodeService odisseusToolCodeService, IHttpContextAccessor httpContextAccessor)
        {
            _odisseusToolCodeService = odisseusToolCodeService;
            _logger = loggerFactory.CreateLogger<OdisseusToolCodeController>();
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpDelete]
        [Route(OdisseusToolRouteConstants.ToolCode)]
        public IActionResult DeleteToolCode(Guid id)
        {
            ResultObject result;
            try
            {
                result = _odisseusToolCodeService.DeleteToolCode(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on deleting toolCode file");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(OdisseusToolRouteConstants.DownloadToolCode)]
        public IActionResult DownloadToolCode(Guid id)
        {
            ResultObject<OdisseusToolCodeData> result;
            try
            {
                result = _odisseusToolCodeService.DownloadToolCode(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<OdisseusToolCodeData>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on DownloadToolCode file");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(OdisseusToolRouteConstants.AddToolCode)]
        public IActionResult AddToolCode()
        {
            ResultObject<Guid> result;
            try
            {
                var a = HttpContext.Request;
                OdisseusToolCode odisseusToolCode = null;
                if (_httpContextAccessor.HttpContext.Request.HasFormContentType && _httpContextAccessor.HttpContext.Request.Form.ContainsKey("jsonstring"))
                {
                    string? jobRequestPacket = _httpContextAccessor.HttpContext.Request.Form["jsonstring"].ToString();
                    odisseusToolCode = JsonConvert.DeserializeObject<OdisseusToolCode>(jobRequestPacket) ?? new OdisseusToolCode();
                }
                var file = _odisseusToolCodeService.GetFilefromRequest(Request);
                var toolCodeData = new OdisseusToolCodeData() { Data = file.Item2 };
                _toolCodeFile = Path.GetTempFileName();
                System.IO.File.WriteAllBytes(_toolCodeFile, toolCodeData.Data);
                List<OdisseusToolCodeParams> odisseusToolCodesList = ToolCodeFileParser.Parse(_toolCodeFile);
                odisseusToolCode.OdisseusToolCodeParameters = new List<OdisseusToolCodeParams>();
                odisseusToolCode.OdisseusToolCodeParameters.AddRange(odisseusToolCodesList);
                result = _odisseusToolCodeService.AddToolCode(GetAccessToken(Request), odisseusToolCode);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on adding toolcode file");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(OdisseusToolRouteConstants.GetToolCodeFiles)]
        public IActionResult GetAllToolCodeFiles()
        {
            ResultObject<List<OdisseusToolCode>> result;
            try
            {
                result = _odisseusToolCodeService.GetAllToolCodeFiles(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<OdisseusToolCode>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting tool code files");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(OdisseusToolRouteConstants.GetToolCodeParamsById)]
        public IActionResult GetAllToolCodeParamsById(Guid toolCodeId)
        {
            ResultObject<List<OdisseusToolCodeParams>> result;
            try
            {
                result = _odisseusToolCodeService.GetAllToolCodeParamsById(GetAccessToken(Request), toolCodeId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<OdisseusToolCodeParams>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting toolcode params");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(OdisseusToolRouteConstants.ToolCode)]
        public IActionResult GetToolCodeMetaData(Guid id)
        {
            ResultObject<OdisseusToolCode> result;
            try
            {
                result = _odisseusToolCodeService.GetToolCodeMetaData(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<OdisseusToolCode>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetToolCodeMetaData");
            }
            return BadRequest(result);
        }
    }
}

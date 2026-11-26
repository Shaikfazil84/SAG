using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
   // [Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class OdisseusToolCodeController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSOdisseusToolCodeService _odisseusToolCodeService;

        public OdisseusToolCodeController(ILoggerFactory loggerFactory, IMxSOdisseusToolCodeService odisseusToolCodeService)
        {
            _logger = loggerFactory.CreateLogger<OdisseusToolCodeController>();
            _odisseusToolCodeService = odisseusToolCodeService;
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DownloadToolCode)]
        public IActionResult DownloadToolCode([FromBody] Guid fileId)
        {
            ResultObject<OdisseusToolCodeData> result = new ResultObject<OdisseusToolCodeData>();
            try
            {
                result = _odisseusToolCodeService.DownloadToolCode(fileId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<OdisseusToolCodeData>();
                string errorMsg = $"Error in downloading toolCode file";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetToolCodeMetaData)]
        public IActionResult GetToolCodeMetaData([FromBody] Guid fileId)
        {
            ResultObject<OdisseusToolCode> result = new ResultObject<OdisseusToolCode>();
            try
            {
                result = _odisseusToolCodeService.GetToolCodeMetaData(fileId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<OdisseusToolCode>();
                string errorMsg = $"Error in GetToolCodeMetaData";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAllToolCodeFiles)]
        public IActionResult GetAllToolCodeFiles()
        {
            ResultObject<List<OdisseusToolCode>> result = new ResultObject<List<OdisseusToolCode>>();
            try
            {
                result = _odisseusToolCodeService.GetAllToolCodeFiles();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<OdisseusToolCode>>();
                string errorMsg = "Error on getting toolCodes";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetAllToolCodeParamsById)]
        public IActionResult GetAllToolCodeParamsById([FromBody] Guid toolCodeId)
        {
            ResultObject<List<OdisseusToolCodeParams>> result = new ResultObject<List<OdisseusToolCodeParams>>();
            try
            {
                result = _odisseusToolCodeService.GetAllToolCodeParamsById(toolCodeId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<OdisseusToolCodeParams>>();
                string errorMsg = "Error on getting AllToolCodeParams";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteToolCode)]
        public IActionResult DeleteToolCode([FromBody] Guid fileId)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _odisseusToolCodeService.DeleteToolCode(fileId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                string errorMsg = "Error deleting toolCode file";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddToolCode)]
        public IActionResult AddToolCode([FromBody] OdisseusToolCode toolCodeFile)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _odisseusToolCodeService.AddToolCode(toolCodeFile);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                string errorMsg = $"Error on adding a toolCode file {toolCodeFile.FileName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.UploadToolCode)]
        public IActionResult UploadToolCode([FromBody] OdisseusToolCodeData fileData)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _odisseusToolCodeService.UploadToolCode(fileData);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"Error in uploading toolCode file";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetToolCodeParams)]
        public IActionResult GetToolCodeParams([FromBody] List<Guid> toolCodeIds)
        {
            ResultObject<List<OdisseusToolCodeParams>> result = new ResultObject<List<OdisseusToolCodeParams>>();
            try
            {
                result = _odisseusToolCodeService.GetToolCodeParams(toolCodeIds);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = "Error on getting AllToolCodeParams";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetMissingToolCodeParamsIds)]
        public IActionResult GetMissingToolCodeParamsIds([FromBody] List<Guid> toolCodeIds)
        {
            ResultObject<List<Guid>> result = new ResultObject<List<Guid>>();
            try
            {
                result = _odisseusToolCodeService.GetMissingToolCodeParamsIds(toolCodeIds);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = "Error on getting GetMissingToolCodeFileIds";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}

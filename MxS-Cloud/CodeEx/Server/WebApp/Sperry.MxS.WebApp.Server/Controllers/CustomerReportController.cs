using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Infrastructure.Services;
using Sperry.MxS.WebApp.Common.Models;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(CustomerReportRouteConstants.BaseRoute)]
    public class CustomerReportController : ControllerBase
    {
        #region Private Members
        private readonly IMxSCustomerReportService _customerReportService;
        private readonly ILogger _logger;

        #endregion

        #region Constructor

        public CustomerReportController(ILoggerFactory loggerFactory, IMxSCustomerReportService mxSCustomerReportService)
        {
            _logger = loggerFactory.CreateLogger<CustomerReportController>();
            _customerReportService = mxSCustomerReportService;
        }

        #endregion

        #region GET Methods

        [HttpGet]
        [Route(CustomerReportRouteConstants.GetCustomerReport)]
        public IActionResult GetCustomerReport(Guid wellId)
        {
            ResultObject<CustomerReport> result = new ResultObject<CustomerReport>();
            try
            {
                result = _customerReportService.GetCustomerReport(GetAccessToken(Request), wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReport>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetCustomerReport");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(CustomerReportRouteConstants.DownloadCustomerReport)]
        public IActionResult DownloadReport(Guid wellId)
        {
            ResultObject<CustomerReportData> result = new ResultObject<CustomerReportData>();
            try
            {
                result = _customerReportService.DownloadReport(GetAccessToken(Request), wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportData>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on DownloadCustomerReport");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(CustomerReportRouteConstants.DownloadTemplate)]
        public IActionResult DownloadTemplate(Guid id)
        {
            ResultObject<CustomerReportTemplateData> result = new ResultObject<CustomerReportTemplateData>();
            try
            {
                result = _customerReportService.DownloadTemplate(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportTemplateData>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on DownloadTemplate");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(CustomerReportRouteConstants.GetReportTemplate)]
        public IActionResult GetReportTemplate(Guid id)
        {
            ResultObject<CustomerReportTemplate> result = new ResultObject<CustomerReportTemplate>();
            try
            {
                result = _customerReportService.GetReportTemplate(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportTemplate>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on CustomerReportTemplate");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(CustomerReportRouteConstants.GenerateTemplate)]
        public IActionResult GenerateTemplate(Guid id)
        {
            ResultObject<CustomerReportTemplateData> result = new ResultObject<CustomerReportTemplateData>();
            try
            {
                result = _customerReportService.DownloadTemplate(GetAccessToken(Request), id);
                if (result.Success && result.Data != null && result.Data.Data != null && result.Data.Data.Length > 0)
                {
                    return File(result.Data.Data, "application/vnd.openxmlformats-officedocument.wordprocessingml.document");
                }
                else
                {
                    return NotFound(new { message = "Template not found" });
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error in downloading file";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.GetCharts)]
        public IActionResult GetChartsForTemplates([FromBody] List<Guid> templates)
        {
            ResultObject<List<CustomerReportTemplateData>> result = new ResultObject<List<CustomerReportTemplateData>>();
            try
            {
                result = _customerReportService.GetChartsForTemplatesWpf(GetAccessToken(Request), templates);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<CustomerReportTemplateData>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetChartsForTemplates");
            }
            return BadRequest(result);
        }


        [HttpPost]
        [Route(CustomerReportRouteConstants.GetChartsWebclient)]
        public IActionResult GetChartsForTemplatesWebclient([FromBody] List<Guid> templates)
        {
            ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> result;
            try
            {
                result = _customerReportService.GetChartsForTemplatesWebclient(GetAccessToken(Request), templates);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetChartsForTemplates");
            }
            return BadRequest(result);
        }
        [HttpGet]
        [Route(CustomerReportRouteConstants.GetMetadata)]
        public IActionResult DownloadMetaData(Guid wellid, Guid? ifsSessionId = null)
        {
            ResultObject<ReportPayload> result = new ResultObject<ReportPayload>();
            try
            {
                result.Data = _customerReportService.DownloadMetaData(GetAccessToken(Request), wellid, ifsSessionId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on DownloadMetaData");
            }
            return BadRequest(result);
        }

        #endregion

        #region Delete Methods

        [HttpDelete]
        [Route(CustomerReportRouteConstants.DeleteImages)]
        public IActionResult DeleteImages(Guid wellid)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _customerReportService.DeleteImages(GetAccessToken(Request), wellid);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on DeleteImages");
            }
            return BadRequest(result);
        }

        #endregion

        #region PUT Methods

        #endregion

        #region POST Methods

        [HttpPost]
        [Route(CustomerReportRouteConstants.GenerateFromMasterTemplateWebclient)]
        public IActionResult GenerateFromMasterTemplateWebclient(Guid templateId, Guid wellId, [FromBody] ReportParameters reportParameters)
        {
            ResultObject<CustomerReportResult<CustomerReport>> result = null;
            try
            {
                result = _customerReportService.GenerateFromMasterTemplate(GetAccessToken(Request), templateId, wellId, reportParameters);
                if (result.Data != null && result.Success)
                {
                    return Ok(result.Data);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "reporting webApp Error on GenerateFromMasterTemplate templates");
            }
            return BadRequest(result.Data);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.GenerateCustomerReportFromMaster)]
        public IActionResult GenerateFromMasterTemplate(Guid templateId, Guid wellId, [FromBody] ReportParameters reportParameters)
        {
            ResultObject<ReportPayload> result = new ResultObject<ReportPayload>();
            try
            {
                result.Data = _customerReportService.GenerateFromMasterTemplateWpf(GetAccessToken(Request), templateId, wellId, reportParameters);
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "reporting webApp Error on GenerateFromMasterTemplate templates");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.GenerateCustomerReportFromSubReport)]
        public IActionResult GenerateFromSubReportTemplates(Guid wellId, [FromBody] SubReportPayload subReportBody)
        {
            ResultObject<CustomerReportResult<CustomerReport>> result = new ResultObject<CustomerReportResult<CustomerReport>>();
            try
            {
                result = _customerReportService.GenerateFromSubReportTemplates(GetAccessToken(Request), subReportBody.subreportTemplates, wellId, subReportBody.ReportParameters);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportResult<CustomerReport>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GenerateFromSubReportTemplates");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.GetImagesForTemplatesWebclient)]
        public IActionResult GetImagesForTemplatesWebclient([FromBody] List<Guid> templateIds, Guid wellid)
        {
            ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> result = null;
            try
            {
                result = _customerReportService.GetImagesForTemplatesWebclient(GetAccessToken(Request), wellid, templateIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetImagesForTemplates");
            }
            return BadRequest(result);
        }


        [HttpPost]
        [Route(CustomerReportRouteConstants.GetImagesForTemplates)]
        public IActionResult GetImagesForTemplates([FromBody] List<Guid> templateIds, Guid wellid)
        {
            ResultObject<List<CustomerReportTemplateData>> result;
            try
            {
                result = _customerReportService.GetImagesForTemplatesWpf(GetAccessToken(Request), wellid, templateIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<CustomerReportTemplateData>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetImagesForTemplates");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(CustomerReportRouteConstants.GetImage)]
        public IActionResult GetImage(Guid wellId, string imageName)
        {
            ResultObject<CustomerImages> result = null;
            try
            {
                result = _customerReportService.GetImage(GetAccessToken(Request), wellId, imageName);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerImages>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetImage");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.SaveCustomerReportData)]
        public IActionResult SaveCustomerReportData(Guid wellId, [FromBody] CustomerReportResult<CustomerReport> reportResult)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _customerReportService.SaveCustomerReportData(GetAccessToken(Request), wellId, reportResult);
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "reporting webApp Error on GenerateFromMasterTemplate templates");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.ProcessMetadata)]
        public IActionResult ProcessMetaData(Guid wellId)
        {
            ResultObject<CustomerReportTemplateData> result = new ResultObject<CustomerReportTemplateData>();
            try
            {
                result = _customerReportService.ProcessMetaData(GetAccessToken(Request), wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportTemplateData>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on ProcessMetaData");
            }
            return BadRequest(result);
        }


        #endregion
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System;
using Sperry.MxS.Reporting.Common.Constants.Routes.CustomerReport;
using Sperry.MxS.Reporting.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Reporting.ReportDoc;
using Sperry.MxS.Reporting.Common.Models.Report;

namespace Sperry.MxS.Reporting.Server.Controllers
{
    //[Authorize]
    [Route(CustomerReportRouteConstants.BaseUrl)]
    public class CustomerReportController : Controller
    {
        #region Private Members
        private readonly IMxSCustomerReportService _customerReportService;

        private static bool _isProcessing = false;
        private readonly ILogger _logger;
        #endregion

        #region Constructor

        public CustomerReportController(ILoggerFactory loggerFactory, IMxSCustomerReportService customerReportService)
        {
            _logger = loggerFactory.CreateLogger<CustomerReportController>();
            _customerReportService = customerReportService;
        }

        #endregion


        [HttpPost]
        [Route(CustomerReportRouteConstants.GenerateFromMasterTemplate)]
        public IActionResult GenerateFromMasterTemplate(string userName, [FromBody] ReportPayload payload)
        {
           CustomerReportResult<CustomerReport> result = new CustomerReportResult<CustomerReport>();
            try
            {
                result = _customerReportService.GenerateMasterTemplate(payload, userName, _isProcessing);
                if (result.Success && result.Data != null)
                {
                    result.AddMessage("Succes");
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _isProcessing = false;
                result.AddMessageWithException("GenerateFromMasterTemplate first", ex);
                _logger.LogCritical(0, ex, "Error on GenerateFromMasterTemplate templates");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.GenerateFromMasterTemplateWebclient)]
        public IActionResult GenerateFromMasterTemplateWebclient([FromQuery] string userName, [FromBody] ReportPayload payload)
        {
            ResultObject<CustomerReportResult<CustomerReport>> result = new ResultObject<CustomerReportResult<CustomerReport>>();
            try
            {
                result.Data = _customerReportService.GenerateMasterTemplate(payload, userName, _isProcessing);
                if (result.Success && result.Data != null)
                {
                    result.AddMessage("Succes");
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _isProcessing = false;
                result.AddMessageWithException("GenerateFromMasterTemplate first", ex);
                _logger.LogCritical(0, ex, "Error on GenerateFromMasterTemplate templates");
            }
            return BadRequest(result);
        }
        [HttpPost]
        [Route(CustomerReportRouteConstants.GetImagesForTemplates)]
        public IActionResult GetImagesForTemplates([FromBody] List<CustomerReportTemplateData> templatesData)
        {
            ResultObject<Dictionary<Guid, List<string>>> result;
            try
            {
                result = _customerReportService.GetImagesForTemplatesWpf(templatesData);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Dictionary<Guid, List<string>>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetImagesForTemplates");
            }
            return BadRequest(result);
        }


        [HttpPost]
        [Route(CustomerReportRouteConstants.GetImagesForTemplatesWebclient)]
        public IActionResult GetImagesForTemplatesForWebclient([FromQuery] Guid wellId, [FromBody] List<Guid> templateIds)
        {
            ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> result = null;
            try
            {
                result = _customerReportService.GetImagesForTemplates(wellId, templateIds);
                if (result != null)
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
        [Route(CustomerReportRouteConstants.GetChartsForTemplatesWebclient)]
        public IActionResult GetChartsForTemplatesWebClient([FromBody] List<Guid> templates)
        {
            ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> result;
            try
            {
                result = _customerReportService.GetChartsForTemplates(templates);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>();
                string errorMsg = $"GetChartsForTemplates";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.GetChartsForTemplates)]
        public IActionResult GetChartsForTemplates([FromBody] List<CustomerReportTemplateData> templatesData)
        {
            ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> result;
            try
            {
                result = _customerReportService.GetChartsForTemplatesWpf(templatesData);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>();
                string errorMsg = $"GetChartsForTemplates";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.GenerateFromSubReportTemplates)]
        public IActionResult GenerateFromSubReportTemplates([FromQuery] string username, [FromBody] ReportPayload payload)
        {
            CustomerReportResult<CustomerReport> result = null;
            try
            {
                result = _customerReportService.GenerateSubReportTemplates(payload, username);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new CustomerReportResult<CustomerReport>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GenerateFromSubReportTemplates");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(CustomerReportRouteConstants.DownloadMetaData)]
        public IActionResult DownloadMetaData([FromBody] ReportPayload payload)
        {
            ResultObject<CustomerReportTemplateData> result;
            try
            {
                result = _customerReportService.DownloadMetaData(payload);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportTemplateData>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on DownloadMetaData");
            }
            return BadRequest(result);
        }
    }
}

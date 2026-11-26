using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class CustomerReportController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSCustomerReportService _customerReportService;

        public CustomerReportController(ILoggerFactory loggerFactory, IMxSCustomerReportService customerReportService)
        {
            _logger = loggerFactory.CreateLogger<WellController>();
            _customerReportService = customerReportService;
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetCustomerReport)]
        public IActionResult GetCustomerReport([FromQuery]Guid wellId)
        {
            ResultObject<CustomerReport> result = new ResultObject<CustomerReport>();
            try
            {
                result = _customerReportService.GetCustomerReport(wellId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReport>();
                string errorMsg = "Error on GetCustomerReport";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.DownloadReport)]

        public IActionResult DownloadReport([FromQuery]Guid wellId)
        {
            ResultObject<CustomerReportData> result = new ResultObject<CustomerReportData>();
            try
            {
                result = _customerReportService.DownloadReport(wellId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportData>();
                string errorMsg = "Error on DownloadReport";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetReportTemplate)]

        public IActionResult GetReportTemplate([FromQuery]Guid templateId)
        {
            ResultObject<CustomerReportTemplate> result = new ResultObject<CustomerReportTemplate>();
            try
            {
                result = _customerReportService.GetReportTemplate(templateId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportTemplate>();
                string errorMsg = "Error on GetReportTemplate";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.DownloadTemplate)]
        public IActionResult DownloadTemplate([FromQuery] Guid templateId)
        {
            ResultObject<CustomerReportTemplateData> result = new ResultObject<CustomerReportTemplateData>();
            try
            {
                result = _customerReportService.DownloadTemplate(templateId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CustomerReportTemplateData>();
                string errorMsg = $"Error in downloading file";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAllCustomerImages)]
        public IActionResult GetAllCustomerImages([FromQuery] Guid storeId)
        {
            ResultObject<List<CustomerImages>> result = new ResultObject<List<CustomerImages>>();
            try
            {
                result = _customerReportService.GetAllCustomerImages(storeId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"Error in downloading file";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetImage)]
        public IActionResult GetImage(Guid wellId, string ImageName)
        {
            ResultObject<CustomerImages> result = new ResultObject<CustomerImages>();
            try
            {
                result = _customerReportService.GetImage(wellId, ImageName);
                if (result != null)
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
        [Route(DataProviderRouteConstants.DeleteImages)]
        public IActionResult DeleteImage([FromBody]Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _customerReportService.DeleteImages(wellId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result = new ResultObject<bool>();
                String errorMsg = $"Error on deleting images";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveCustomerReportData)]
        public IActionResult SaveCustomerReportData([FromBody] CustomerReportData customerReportData)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _customerReportService.SaveCustomerReportData(customerReportData);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                String errorMsg = $"Error on Saveing CustomerReportData";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveCustomerReport)]
        public IActionResult SaveCustomerReport([FromBody] CustomerReport customerReport)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _customerReportService.SaveCustomerReport(customerReport);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                String errorMsg = $"Error on Saveing CustomerReport";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}

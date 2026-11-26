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
    public class BillingReportController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSBillingReportService _billingReportService;

        public BillingReportController(ILoggerFactory loggerFactory, IMxSBillingReportService billingReportService)
        {
            _logger = loggerFactory.CreateLogger<BillingReportController>();
            _billingReportService = billingReportService;
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GenernateBillingReport)]
        public IActionResult GenernateBillingReport([FromBody] BillingReportRequest billingReport)
        {
            ResultObject<IEnumerable<BillingReport>> result = new ResultObject<IEnumerable<BillingReport>>();
            try
            {
                result = _billingReportService.GenernateBillingReport(billingReport.StartDate, billingReport.EndDate, billingReport.IsDefinitive);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IEnumerable<BillingReport>>();
                string errorMsg = $"exception generating BillingReport with startDate {billingReport.StartDate} and {billingReport.EndDate}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}

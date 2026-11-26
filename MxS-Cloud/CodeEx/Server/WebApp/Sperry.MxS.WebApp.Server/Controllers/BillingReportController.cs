using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(BillingReportRouteConstants.BaseRoute)]
    public class BillingReportController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSBillingReportService _billingReportSevice;
        public BillingReportController(ILoggerFactory loggerFactory, IMxSBillingReportService mxSBillingReportService)
        {
            _logger = loggerFactory.CreateLogger<BillingReportController>();
            _billingReportSevice = mxSBillingReportService;
        }

        [HttpPost]
        [Route(BillingReportRouteConstants.GetBillingReports)]
        public IActionResult GenernateBillingReport([FromBody] BillingReportRequest billingReport)
        {
            ResultObject<IEnumerable<BillingReport>> result = new ResultObject<IEnumerable<BillingReport>>();
            try
            {
                result = _billingReportSevice.GenernateBillingReport(GetAccessToken(Request), billingReport);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in genererating billingReport  with startDate {billingReport.StartDate} and endTime {billingReport.EndDate}");
            }
            return BadRequest(result);
        }
    }
}

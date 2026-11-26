using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Interfaces.Repositories;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSBillingReportService : IMxSBillingReportService
    {
        private readonly IMxSBillingReportRepository _billingReportRepository;
        public MxSBillingReportService(IMxSBillingReportRepository billingReportRepository)
        {
            _billingReportRepository = billingReportRepository;
        }

        public ResultObject<IEnumerable<BillingReport>> GenernateBillingReport(DateTime startDate, DateTime endDate, bool isDefinitive = false)
        {
            ResultObject<IEnumerable<BillingReport>> result = new ResultObject<IEnumerable<BillingReport>>();

            IEnumerable<BillingReport> billingReport = GetBillingReports(startDate, endDate, isDefinitive);

            if (billingReport.Count() != 0)
            {
                result.Data = billingReport;
            }
            else
            {
                string message = $"BillingReports were not found on startDate {startDate} and {endDate}";
                result.AddError(message);
            }
            return result;
        }

        public IEnumerable<BillingReport> GetBillingReports(DateTime startDateTime, DateTime endDateTime, bool isDefinitive = false)
        {
            List<BillingReport> billingReports = new List<BillingReport>();
            List<ReportItem> correctedSurveys = _billingReportRepository.GenerateBillingReports(startDateTime, endDateTime, isDefinitive);
            correctedSurveys.ForEach(correctedSurvey => correctedSurvey.DateTime = correctedSurvey.DateTime);
            List<Guid> wellIds = correctedSurveys.Select(correctedSurvey => correctedSurvey.Id).Distinct().ToList();
            wellIds.ForEach(id =>
            {
                Well well = _billingReportRepository.GetWellData(id);
                List<ReportItem> surveys = correctedSurveys.Where(survey => survey.Id == id).ToList();
                List<BillingReport> reports = (from survey in surveys
                                               group survey by survey.DateTime.Date into g
                                               select new BillingReport
                                               {
                                                   ROC = well.ROC,
                                                   WellName = well.Name,
                                                   Region = well.Region,
                                                   Country = well.Country,
                                                   District = well.District,
                                                   DateTime = g.First().DateTime.Date,
                                                   StartDateTime = surveys.Min(c => c.DateTime),
                                                   EndDateTime = surveys.Max(c => c.DateTime),
                                                   SurveyCount = g.Count(),
                                                   JobNumber = well.JobNumber
                                               }).ToList();
                billingReports.AddRange(reports);

            });
            return billingReports.OrderBy(report => report.WellName).ThenBy(report => report.DateTime);
        }
    }
}

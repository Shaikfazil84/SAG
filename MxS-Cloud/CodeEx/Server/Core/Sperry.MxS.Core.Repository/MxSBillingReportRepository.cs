using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Repository
{
    public class MxSBillingReportRepository : IMxSBillingReportRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;

        public MxSBillingReportRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSBillingReportRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public List<ReportItem> GenerateBillingReports(DateTime startDateTime, DateTime endDateTime, bool isDefinitive)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (isDefinitive)
                        {
                            List<ReportItem> result = (from c in context.CorrectedSurvey
                                                       join r in context.Rawsurvey on c.RawSurveyId equals r.Id
                                                       join ra in context.Run on r.RunId equals ra.Id
                                                       join w in context.Well on ra.WellId equals w.Id
                                                       where c.SurveyType == MxSSurveyType.Definitive && c.Deleted.Equals(false) && c.DateTime >= startDateTime && c.DateTime <= endDateTime
                                                       select new ReportItem
                                                       {
                                                           Id = w.Id,
                                                           DateTime = c.DateTime

                                                       }).ToList();
                            return result;
                        }
                        else
                        {
                            List<ReportItem> result = (from c in context.CorrectedSurvey
                                                       join r in context.Rawsurvey on c.RawSurveyId equals r.Id
                                                       join ra in context.Run on r.RunId equals ra.Id
                                                       join w in context.Well on ra.WellId equals w.Id
                                                       where c.Deleted.Equals(false) && c.DateTime >= startDateTime && c.DateTime <= endDateTime
                                                       select new ReportItem
                                                       {
                                                           Id = w.Id,
                                                           DateTime = c.DateTime

                                                       }).ToList();
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    string errorMsg = $"exception getting while getting WellDetails";
                    _logger.LogCritical(0, ex, errorMsg);
                }

            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public Well GetWellData(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well? data = context.Well.FirstOrDefault(x => x.Id == id);
                        return data;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    string errorMsg = $"exception getting while getting WellData";
                    _logger.LogCritical(0, ex, errorMsg);
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
    }

}
//for (int i = 0; i < RETRY_COUNT; i++)
//{
//    try
//    {
//        using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
//        {
//            var query = context.CorrectedSurvey
//                .Join(context.Rawsurvey, c => c.RawSurveyId, r => r.Id, (c, r) => new { CorrectedSurvey = c, Rawsurvey = r })
//                .Join(context.Run, cr => cr.Rawsurvey.RunId, ra => ra.Id, (cr, ra) => new { cr.CorrectedSurvey, cr.Rawsurvey, Run = ra })
//                .Join(context.Well, crr => crr.Run.WellId, w => w.Id, (crr, w) => new ReportItem { Id = w.Id, DateTime = crr.CorrectedSurvey.DateTime });

//            if (isDefinitive)
//            {
//                query = query.Where(r => r.SurveyType == MxSSurveyType.Definitive && !r.Deleted);
//            }
//            else
//            {
//                query = query.Where(r => !r.Deleted);
//            }

//            return query.Where(r => r.DateTime >= startDateTime && r.DateTime <= endDateTime).ToList();
//        }
//    }
//    catch (Exception ex)
//    {
//        string errorMsg = $"Exception occurred while getting well details.";
//        _log.LogCritical(0, ex, errorMsg);
//    }
//}

//return null;
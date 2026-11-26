using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Repository
{
    public class MxSWaitObservatoryCorrectedSurveyRepository : IMxSWaitObservatoryCorrectedSurveyRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;

        public MxSWaitObservatoryCorrectedSurveyRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSWaitObservatoryCorrectedSurveyRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }
        public bool AddWaitObservatory(WaitObservatoryCorrectedSurvey waitObservatoer)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        WaitObservatoryCorrectedSurvey waitObs = context.WaitObservatoryCorrectedSurvey.FirstOrDefault(waitObs => waitObs.Id == waitObservatoer.Id);
                        if (waitObs == null) 
                        {
                            context.WaitObservatoryCorrectedSurvey.Add(waitObservatoer);
                        }
                        else
                        {
                            context.WaitObservatoryCorrectedSurvey.Update(waitObservatoer);
                        }
                        int rowsAffected = context.SaveChanges();
                        bool isSaved = rowsAffected > 0;
                        return isSaved;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on getting WaitObservatoryCorrectedSurveyRepository2 : {ex.Message}-{ex.InnerException.Message}"); ;
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }


        public bool UpdateWaitObservatory(WaitObservatoryCorrectedSurvey waitObservatoer)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.WaitObservatoryCorrectedSurvey.Update(waitObservatoer);
                        int rowsAffected = context.SaveChanges();
                        bool isSaved = rowsAffected > 0;
                        return isSaved;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on getting in UpdateWaitObservatory : {ex.Message}-{ex.InnerException.Message}");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool SaveWaitObservatory()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting WaitObservatoryCorrectedSurveyRepository"); ;
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public List<WaitObservatoryCorrectedSurvey> GetAllWaitObservatoryCorrectedSurveys()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.WaitObservatoryCorrectedSurvey.Where(x => !x.Deleted).ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAllWaitObservatoryCorrectedSurveys"); ;
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool DeleteWaitObservatory(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if(surveysWaitingToProcess.Count > 0 && surveysWaitingToProcess != null)
                        {
                            context.WaitObservatoryCorrectedSurvey.RemoveRange(surveysWaitingToProcess);
                            return context.SaveChanges() > 0;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting in DeleteWaitObservatory "); ;
                }
            }
            if (exception != null)
            {
                throw exception;
            }     
            return false;   
        }
    }
}

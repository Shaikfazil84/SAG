using Serilog;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.Witsml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Repository
{
    public class WitsmlRepository : IWitsmlRepository
    {
        private readonly DatabaseConnectionInfo _connectionInfo;
        private readonly int RETRY_COUNT = 3;
        public WitsmlRepository(DatabaseConnectionInfo databaseConnectionInfo)
        {
            _connectionInfo = databaseConnectionInfo;
        }

        #region InterfaceImplementation

        public WitsmlConnectionInfo? GetWitsmlConfiguration()
        {
            return RetryOperation(() =>
            {
                using (SurveyQCDbContext surveyQCDbContext = new SurveyQCDbContext(_connectionInfo))
                {
                    return surveyQCDbContext.WitsmlConfiguration.FirstOrDefault();
                }
            }) ?? new WitsmlConnectionInfo();
        }

        public bool UpdateWitsmlConfiguration(WitsmlConnectionInfo witsmlConnectionInfo)
        {
            return RetryOperation(() =>
            {
                using (SurveyQCDbContext surveyQCDbContext = new SurveyQCDbContext(_connectionInfo))
                {
                    WitsmlConnectionInfo existingWitsmlConnectionInfo = surveyQCDbContext.WitsmlConfiguration.Where(w => w.Id == witsmlConnectionInfo.Id).FirstOrDefault();
                    if (existingWitsmlConnectionInfo == null)
                    {
                        witsmlConnectionInfo.Id = Guid.NewGuid();
                        surveyQCDbContext.WitsmlConfiguration.Add(witsmlConnectionInfo);
                    }
                    else
                    {
                        surveyQCDbContext.WitsmlConfiguration.Update(witsmlConnectionInfo);
                    }
                    return surveyQCDbContext.SaveChanges() > 0;
                }
            });
        }

        #endregion InterfaceImplementation

        #region SupportMethods

        private T? RetryOperation<T>(Func<T> operation)
        {
            Exception? exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    return operation();
                }
                catch (Exception ex)
                {
                    exception = ex;
                    Log.Error(ex, ex.Message);
                }
            }
            Log.Error("Operation failed after {RetryCount} attempts", RETRY_COUNT);
            if (exception != null)
            {
                throw exception;
            }
            return default;
        }
        #endregion SupportMethods
    }
}

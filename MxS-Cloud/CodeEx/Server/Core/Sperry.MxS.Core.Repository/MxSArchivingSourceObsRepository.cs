using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository
{
    public class MxSArchivingSourceObsRepository : IMxSArchivingSourceObsRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        
        public MxSArchivingSourceObsRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSArchivingSourceObsRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }
        
        #region ObservtoryStation
        public List<ObservatoryStation> GetSourceObservatoryStations()
        {
            Exception exception = null;
            var result = new List<ObservatoryStation>();
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        result = context.ObservatoryStation.ToList();
                        if (result.Count > 0) break;
                    }
                }
                catch (Exception ex)
                {
                    if (i == 0)
                        exception = ex;
                    _logger.LogCritical(0, ex, $"Error occured while fetching observatory station records in source Database.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return result;
        }
        #endregion
        
        #region ObservatoryReading
        
        public int GetObservatoryReadingCountForArchiving(DateTime cutOffDateTime)
        {
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        int count = context.ObservatoryReading.Count(x => x.DateTime < cutOffDateTime);
                        _logger.LogCritical($"[GetObsReadingCount] CutoffDate: {cutOffDateTime:yyyy-MM-dd HH:mm:ss} UTC, ReadingCount: {count}");
                        return count;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, $"Error getting observatory reading count for archiving, attempt {i + 1}/{RETRY_COUNT}");
                }
            }
            return 0;
        }
        
        public List<ObservatoryReading> GetSourceObservatoryReadings(DateTime cutOffDateTime)
        {
            Exception exception = null;
            var result = new List<ObservatoryReading>();
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        _logger.LogCritical($"[GetSourceObsReadings] CutoffDate: {cutOffDateTime:yyyy-MM-dd HH:mm:ss} UTC, Fetching up to 100,000 readings");
                        result = context.ObservatoryReading.Where(x => x.DateTime < cutOffDateTime).Take(100000).ToList();
                        _logger.LogCritical($"[GetSourceObsReadings] FetchComplete - ReadingsFetched: {result.Count}");
                        if (result.Count > 0) break;
                    }
                }
                catch (Exception ex)
                {
                    if (i == 0)
                        exception = ex;
                    _logger.LogCritical(0, ex, $"Error occured while fetching observatory reading records in source Database.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return result;
        }
        
        public bool DeleteArchivedSourceObsReadings(List<ObservatoryReading> observatoryReadings)
        {
            bool isDeleted = false;
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo);
                    using var transaction = context.Database.BeginTransaction();
                    try
                    {
                        if (observatoryReadings != null && observatoryReadings.Count > 0)
                        {
                            context.RemoveRange(observatoryReadings);
                            int rowsAffected = context.SaveChanges();
                            isDeleted = rowsAffected > 0;
                            transaction.Commit();
                            if (isDeleted) break;
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        isDeleted = false;
                    }
                }
                catch (Exception ex)
                {
                    if (i == 0)
                        exception = ex;
                    _logger.LogCritical(0, ex, $"Error on deleting observatory reading records in source Database.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return isDeleted;
        }

        public bool ForceDeleteArchivedObservatoryReadings(DateTime cutOffDateTime)
        {
            bool isDeleted = false;
            Exception exception = null;
            _logger.LogCritical($"[ForceDeleteObsReadings] Starting deletion of readings older than {cutOffDateTime:yyyy-MM-dd HH:mm:ss} UTC at {DateTime.UtcNow:HH:mm:ss} UTC");
            
            while (true)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ObservatoryReading> readingsToDelete = context.ObservatoryReading
                         .Where(reading => reading.DateTime < cutOffDateTime).Take(100000)
                                .ToList();
                        if (readingsToDelete.Count > 0)
                        {
                            context.ObservatoryReading.RemoveRange(readingsToDelete);
                            int rowsAffected = context.SaveChanges();
                            _logger.LogCritical($"[ForceDeleteObsReadings] Deleted batch of {rowsAffected} readings");
                        }
                        else
                        {
                            _logger.LogCritical($"[ForceDeleteObsReadings] Deletion completed at {DateTime.UtcNow:HH:mm:ss} UTC");
                            isDeleted = true;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, $"[ForceDeleteObsReadings] Error: {ex.Message}");
                    isDeleted = false;
                    exception = ex;
                }
            }
            
            _logger.LogCritical($"[ForceDeleteObsReadings] Ended deletion process at {DateTime.UtcNow:HH:mm:ss} UTC");
            return isDeleted;
        }
        #endregion
    }
}

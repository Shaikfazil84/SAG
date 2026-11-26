using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Bibliography;

namespace Sperry.MxS.Core.Repository
{
    public class MxSArchivingTargetObsRepository : IMxSArchivingTargetObsRepository
    {
        private readonly ILogger _logger;
        private readonly MxSArchiveDBConnectionInfo _mxSArchiveDBConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        public MxSArchivingTargetObsRepository(ILoggerFactory loggerFactory, MxSArchiveDBConnectionInfo mxSArchiveDBConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSArchivingTargetObsRepository>();
            _mxSArchiveDBConnectionInfo = mxSArchiveDBConnectionInfo;
        }
        #region ObservatoryReading
        public bool ArchiveObservatoryReadings(List<ObservatoryReading> observatoryReadings)
        {
            bool isSaved = false;
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                    {
                        ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                    };
                    using MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo);
                    using var transaction = context.Database.BeginTransaction();

                    try
                    {
                        if (observatoryReadings != null && observatoryReadings.Count > 0)
                        {
                            _logger.LogInformation($"start save observatory reading records in target Database on {DateTime.Now:HH:mm:ss}");

                            List<Guid> obsIds = observatoryReadings.Select(obs => obs.Id).ToList();

                            List<ObservatoryReading> existingObservatoryReadings = new List<ObservatoryReading>();
                            foreach (var chunk in obsIds.Chunk(10000))
                            {
                                var readingsChunk = context.ObservatoryReading.Where(reading => chunk.Contains(reading.Id)).ToList();
                                existingObservatoryReadings.AddRange(readingsChunk);
                            }

                            foreach (var observatoryReading in observatoryReadings)
                            {
                                var existingObsReading = existingObservatoryReadings.FirstOrDefault(obs => obs.Id == observatoryReading.Id);

                                if (existingObsReading != null)
                                {
                                    context.ObservatoryReading.Update(observatoryReading);
                                }
                                else
                                {
                                    context.ObservatoryReading.Add(observatoryReading);
                                }
                            }
                            int rowsAffected = context.SaveChanges();
                            _logger.LogInformation($"end save observatory reading records in target Database on {DateTime.Now:HH:mm:ss}");
                            isSaved = rowsAffected > 0;
                            transaction.Commit();
                            if (isSaved) break;
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        isSaved = false;
                    }
                }
                catch (Exception ex)
                {
                    if (i == 0)
                        exception = ex;
                    _logger.LogCritical(0, ex, $"Error occured while saving observatory reading records in target Database.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return isSaved;
        }
        public bool DeleteArchivedTargetObsReadings(List<ObservatoryReading> observatoryReadings)
        {
            bool isDeleted = false;
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                    {
                        ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                    };
                    using MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo);
                    using var transaction = context.Database.BeginTransaction();
                    try
                    {
                        if (observatoryReadings != null && observatoryReadings.Count > 0)
                        {
                            context.RemoveRange(observatoryReadings);
                            int rowsAffected = context.SaveChanges();
                            isDeleted = rowsAffected > 0;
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
                    _logger.LogCritical(0, ex, $"Error occured while deleting observatory reading records in target Database.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return isDeleted;
        }
        #endregion
        #region ObservtoryStation
        public List<ObservatoryStation> GetTargetObservatoryStations()
        {
            Exception exception = null;
            var result = new List<ObservatoryStation>();
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                    {
                        ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                    };
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        _logger.LogInformation($"start fetching observatory station records in target Database on {DateTime.Now.Ticks}");
                        result = context.ObservatoryStation.ToList();
                        _logger.LogInformation($"end fetching observatory station records in target Database on {DateTime.Now.Ticks}");
                        if (result.Count > 0) break;
                    }
                }
                catch (Exception ex)
                {
                    if (i == 0)
                        exception = ex;
                    _logger.LogCritical(0, ex, $"Error occured while fetching observatory station records in target Database.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return result;
        }
        public bool ArchiveObservatoryStation(List<ObservatoryStation> ObservatoryStations)
        {
            bool isSaved = false;
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                    {
                        ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                    };
                    using MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo);
                    using var transaction = context.Database.BeginTransaction();

                    try
                    {
                        if (ObservatoryStations != null && ObservatoryStations.Count > 0)
                        {
                            context.AddRange(ObservatoryStations);
                            int rowsAffected = context.SaveChanges();
                            isSaved = rowsAffected > 0;
                            transaction.Commit();
                            if (isSaved) break;
                        }
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        isSaved = false;
                    }
                }
                catch (Exception ex)
                {
                    if (i == 0)
                        exception = ex;
                    _logger.LogCritical(0, ex, $"Error occured while saving observatory stations records in target Database.");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return isSaved;
        }

        public List<ObservatoryReading> GetArchiveObservatoryReadings(List<Guid> observatoryIds)
        {
            try
            {
                MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                {
                    ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                };

                using MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo);
                List<ObservatoryReading> retrievedReadings = new List<ObservatoryReading>();
                foreach (var chunk in observatoryIds.Chunk(10000))
                {
                    var readingsChunk = context.ObservatoryReading.Where(reading => chunk.Contains(reading.Id)).ToList();
                    retrievedReadings.AddRange(readingsChunk);
                }
                return retrievedReadings;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error occured while deleting observatory reading records in target Database.");
            }
            return null;

        }
        public bool ForceDeleteObsReadingsInTargetDB()
        {
            DateTime cutOffDateTime = new DateTime(2023, 01, 01);
            bool isDeleted = false;
            Exception exception = null;
            _logger.LogCritical($"ForceDeleteArchivedObservatoryReadings - start deleting  observatory reading records in target Database on {DateTime.Now:HH:mm:ss}");
            while (true)
            {
                try
                {
                    MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                    {
                        ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                    };
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ObservatoryReading> readingsToDelete = context.ObservatoryReading
                         .Where(reading => reading.DateTime > cutOffDateTime).Take(100000)
                                .ToList();
                        if (readingsToDelete.Count > 0)
                        {
                            context.ObservatoryReading.RemoveRange(readingsToDelete);
                            int rowsAffected = context.SaveChanges();
                        }
                        else
                        {
                            _logger.LogCritical("ForceDeleteReadings- OBS Readings Deletion Completed In target database ");
                            isDeleted = true;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("likely due to a transient failure"))
                        break;
                    _logger.LogCritical($"Archive {ex.Message}");
                    isDeleted = false;
                }
            }
            _logger.LogCritical($"ForceDeleteArchivedObservatoryReadings - end deleting  observatory reading records in target Database on {DateTime.Now:HH:mm:ss}");
            return isDeleted;
        }
        #endregion
    }
}

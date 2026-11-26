using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.EMMA;

namespace Sperry.MxS.Core.Repository
{
    public class MxSObservatoryRepository : IMxSObservatoryRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        public MxSObservatoryRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSObservatoryRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }
        public List<ObservatoryReading> GetObservatoryReadingDate(Guid stationId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ObservatoryReading.Where(x => x.ObservatoryStationId.Equals(stationId)).ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Observatory reading date is not found");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;

        }
        public List<ObservatoryStation> GetAllObservatoryStations()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ObservatoryStation.ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Observatory stations are not found");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public ObservatoryStation GetObservatoryStationWithoutReadings(Guid stationId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ObservatoryStation.FirstOrDefault(x => x.Id.Equals(stationId));
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "StationIds are not found");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public List<ObservatoryReading> GetObservatoryReadings(Guid stationId, DateTime startTime, DateTime endTime)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ObservatoryReading
                               .Where(x => x.ObservatoryStationId.Equals(stationId) && x.DateTime >= startTime && x.DateTime <= endTime)
                               .ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Readings are not found");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;

        }
        public List<ObservatoryReading> GetFutureObservatoryReadings(Guid stationId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    try
                    {
                        return context.ObservatoryReading.Where(x => x.ObservatoryStationId == stationId).ToList();

                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                        _logger.LogCritical(0, ex, "FutureObservatory Readings are not found");
                    }
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;

        }
        public ObservatoryReading GetObservatoryReadingToDelete(Guid readingId)
        {
            Exception exception = null;
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ObservatoryReading.FirstOrDefault(x => x.Id == readingId);
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Removing Readings");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;

        }
        public bool Delete(ObservatoryReading objectToDelete)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Remove(objectToDelete);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Removing reading");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public bool UpdateObservatoryStation(ObservatoryStation station)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.ObservatoryStation.Update(station);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting updated the stations");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public List<ObservatoryStation> GetObservatoryStationsWithState()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ObservatoryStation.ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Observatory stations are not found");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public ObservatoryStation GetObservatoryStationByNameWithoutReading(string stationName)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ObservatoryStation obsvatoryData = context.ObservatoryStation.Where(x => x.Name == stationName).FirstOrDefault();
                        return obsvatoryData;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, " Error on GetObservatoryStationByNameWithoutReading");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool AddObservatoryStationData(ObservatoryStation observatoryStation)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ObservatoryStation obsData = context.ObservatoryStation.FirstOrDefault(x => x.Id == observatoryStation.Id);                        
                        if (obsData == null)
                        {
                            context.ObservatoryStation.Add(observatoryStation);
                        }
                        else
                        {                           
                            context.ObservatoryStation.Update(observatoryStation);

                            if (observatoryStation.Data.Count > 0 && observatoryStation.Data != null)
                            {
                                context.ObservatoryReading.AddRange(observatoryStation.Data);
                            }
                            if (observatoryStation.ReadingsToUpdate.Count > 0 && observatoryStation.ReadingsToUpdate != null)
                            {
                                context.ObservatoryReading.UpdateRange(observatoryStation.ReadingsToUpdate);
                            }
                        }
                        int rowsAffected = context.SaveChanges();                       
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, " Error on AddObservatoryStationData");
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

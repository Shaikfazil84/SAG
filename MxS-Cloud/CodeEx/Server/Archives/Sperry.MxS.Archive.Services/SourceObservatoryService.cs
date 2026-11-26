using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Archive.Common.Interfaces;

namespace Sperry.MxS.Archive.Services
{  
    public class SourceObservatoryService : IMxSSourceObservatoryService
    {
        private readonly IMxSArchivingSourceObsRepository _observatorySourceRepository;
        
        public SourceObservatoryService(IMxSArchivingSourceObsRepository observatorySourceRepository)
        {
            _observatorySourceRepository = observatorySourceRepository;
        }

        #region ObservtoryReading
        
        public int GetObservatoryReadingCountForArchiving(DateTime cutoffDate)
        {
            return _observatorySourceRepository.GetObservatoryReadingCountForArchiving(cutoffDate);
        }
        
        public ResultObject<List<ObservatoryReading>> GetSourceObservatoryReadings(DateTime cutoffDate)
        {
            var result = new ResultObject<List<ObservatoryReading>>();
            try
            {
                result.Data = _observatorySourceRepository.GetSourceObservatoryReadings(cutoffDate);
            }
            catch (Exception ex) 
            {
                var errorMsg = "exception in fetching observatoryReadings in source Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }

        public ResultObject DeleteArchivedSourceObsReadings(List<ObservatoryReading> observatoryReadings)
        {
            var result = new ResultObject();
            try
            {
                _observatorySourceRepository.DeleteArchivedSourceObsReadings(observatoryReadings);
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in deleting migrated observatoryReadings in source Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }

        public ResultObject ForceDeleteArchivedObservatoryReadings(DateTime cutoffDate)
        {
            var result = new ResultObject();
            try
            {
                result.Success = _observatorySourceRepository.ForceDeleteArchivedObservatoryReadings(cutoffDate);
            }
            catch (Exception ex)
            {
                var errorMsg = $"Exception in deleting observatory readings older than {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC in source Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }
        #endregion

        #region ObservtoryStation
        public ResultObject<List<ObservatoryStation>> GetSourceObservatoryStations()
        {
            var result = new ResultObject<List<ObservatoryStation>>();
            try
            {
                result.Data = _observatorySourceRepository.GetSourceObservatoryStations();
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in fetching observatoryStations in source Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }
        #endregion
    }
}

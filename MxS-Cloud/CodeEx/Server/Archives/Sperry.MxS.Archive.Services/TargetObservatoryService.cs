using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Archive.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;

namespace Sperry.MxS.Archive.Services
{
    public class TargetObservatoryService : IMxSTargetObservatoryService
    {
        private readonly IMxSArchivingTargetObsRepository _observatoryTargetRepository;
        public TargetObservatoryService(IMxSArchivingTargetObsRepository observatoryTargetRepository)
        {
            _observatoryTargetRepository = observatoryTargetRepository;
        }
        #region ObservtoryReading
        public ResultObject ArchiveObservatoryReadings(List<ObservatoryReading> observatoryReadings)
        {
            var result = new ResultObject();
            try
            {
               var isSaved = _observatoryTargetRepository.ArchiveObservatoryReadings(observatoryReadings);
                if(isSaved)
                {
                    result.Success = true;
                }
                else
                    result.Success = false;
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in saving historical observatoryReadings in target Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }
        public ResultObject DeleteArchivedSourceObsReadings(List<ObservatoryReading> observatoryReadings)
        {
            var result = new ResultObject();
            try
            {
                var isDeleted = _observatoryTargetRepository.DeleteArchivedTargetObsReadings(observatoryReadings);
                if (isDeleted)
                {
                    result.Success = true;
                }
                else
                    result.Success = false;
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in deleting migrated observatoryReadings in target Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }

        public ResultObject ForceDeleteObsReadings()
        {
            var result = new ResultObject();
            try
            {
                bool isDeleted = _observatoryTargetRepository.ForceDeleteObsReadingsInTargetDB();
                if(isDeleted) 
                {
                    result.Success = true;
                }
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in deleting  observatoryReadings in target Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }
        #endregion
        #region ObservtoryStation
        public ResultObject<List<ObservatoryStation>> GetTargetObservatoryStations()
        {
            var result = new ResultObject<List<ObservatoryStation>>();
            try
            {
                result.Data = _observatoryTargetRepository.GetTargetObservatoryStations();
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in fetching observatoryStations in target Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }
        public ResultObject ArchiveObservatoryStation(List<ObservatoryStation> ObservatoryStations)
        {
            var result = new ResultObject();
            try
            {
                var isSaved = _observatoryTargetRepository.ArchiveObservatoryStation(ObservatoryStations);
                if (isSaved)
                {
                    result.Success = true;
                }
                else
                    result.Success = false;
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in saving historical observatoryStations in target Database.";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }

        public List<ObservatoryReading> GetArchiveObservatoryReadings(List<Guid> savedIds)
        {
            try
            {
                return _observatoryTargetRepository.GetArchiveObservatoryReadings(savedIds);
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in getting  historical observatoryStations in target Database.";
                throw;
            }
        }
        #endregion
    }
}

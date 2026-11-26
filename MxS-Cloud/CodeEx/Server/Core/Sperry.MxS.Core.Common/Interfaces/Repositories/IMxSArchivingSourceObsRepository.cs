using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSArchivingSourceObsRepository
    {
        List<ObservatoryReading> GetSourceObservatoryReadings(DateTime cutOffDateTime);
        bool DeleteArchivedSourceObsReadings(List<ObservatoryReading> observatoryReadings);
        List<ObservatoryStation> GetSourceObservatoryStations();
        bool ForceDeleteArchivedObservatoryReadings(DateTime cutOffDateTime);
        int GetObservatoryReadingCountForArchiving(DateTime cutOffDateTime);
    }
}

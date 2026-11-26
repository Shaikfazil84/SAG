using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSArchivingTargetObsRepository
    {
        bool ArchiveObservatoryReadings(List<ObservatoryReading> observatoryReadings);
        bool DeleteArchivedTargetObsReadings(List<ObservatoryReading> observatoryReadings);
        List<ObservatoryStation> GetTargetObservatoryStations();
        bool ArchiveObservatoryStation(List<ObservatoryStation> ObservatoryStations);
        List<ObservatoryReading> GetArchiveObservatoryReadings(List<Guid> observatoryIds);
        bool ForceDeleteObsReadingsInTargetDB();

    }
}

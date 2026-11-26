using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Common.Interfaces
{
    public interface IMxSTargetObservatoryService
    {
        ResultObject ArchiveObservatoryReadings(List<ObservatoryReading> observatoryReadings);
        ResultObject DeleteArchivedSourceObsReadings(List<ObservatoryReading> observatoryReadings);
        ResultObject<List<ObservatoryStation>> GetTargetObservatoryStations();
        ResultObject ArchiveObservatoryStation(List<ObservatoryStation> ObservatoryStations);
        List<ObservatoryReading> GetArchiveObservatoryReadings(List<Guid> savedIds);
        ResultObject ForceDeleteObsReadings();
    }
}

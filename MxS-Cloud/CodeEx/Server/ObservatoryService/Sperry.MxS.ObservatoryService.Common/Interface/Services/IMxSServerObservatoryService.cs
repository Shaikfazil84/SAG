using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Interface.Services
{
    public interface IMxSServerObservatoryService
    {
        ResultObject<ObservatoryStation> SaveObservatoryStation(ObservatoryStation station);

        ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings(Guid stationId, DateTime startTime, DateTime endTime);
    }
}

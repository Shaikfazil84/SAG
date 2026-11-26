using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Common.Interfaces
{
    public interface IMxSArchiveService
    {
        ResultObject SyncObservatoryStations();

        ResultObject SyncObservatoryReadings(DateTime cutoffDate);

    }
}

using Halliburton.INSITE.ClassAdi;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.QueryInsite.Server.Domain.Interfaces
{
    public interface IInsiteRunImporter
    {
        Run GetRun(string serverIp, string wellId, string runNumber, MxSToolTypeOptions toolType, bool showDialog = true);

        String GetADIServer();

        void UpdateRunFromImportedRun(Run importedRun, Run existingRun);

        void InitializeAdiDB(string serverIp);

        AdiDB Db { get; set; }

        List<Run> GetRuns(string wellId);

        List<Run> GetRuns(string serverIp, string wellId, string runId);

        List<string> GetWells();

        bool TryGetTimeRange(AdiDB db, string wellId, string run, out DateTime startDate, out DateTime endDate);

        
    }
}

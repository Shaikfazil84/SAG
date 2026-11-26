using Energistics.DataAccess.WITSML141;
using Energistics.DataAccess.WITSML141.ComponentSchemas;
using Energistics.DataAccess.WITSML141.ReferenceData;
using Sperry.Witsml.Service.Enums;
using Sperry.Witsml.Service.Models;
using System.Collections.Generic;

namespace Sperry.Witsml.Service
{
    public interface ISoapConnectionService
    {
        bool CreateWITSMLConnection(WMLSVersionEnum wmlsEnumVersion, WitsmlConnectionInfo commConnection);

        string GetVersion();

        Dictionary<string, List<LogList>> GetAllLogHeadersPerWellbore(string wellId);
        
        LogList GetDepthBasedLogDataPoints(string wellId, string wellBoreId, string logId, GenericMeasure startIndex, GenericMeasure endIndex);
        
        LogList GetLogData(string wellId, string wellBoreId, string logId, LogIndexType indexType);
        
        LogList GetLogHeader(string wellId, string wellBoreId, string logId, LogIndexType indexType);
        
        Dictionary<string, List<LogList>> GetLogHeadersPerWellbore(string wellId);
        
        LogList GetLogIndexes(string wellId, string wellBoreId, string logId, LogIndexType indexType);
        
        LogList GetLogListIds(string wellId, string wellBoreId, LogIndexType indexType);
        
        LogList GetTimeBasedLogDataPoints(string wellId, string wellBoreId, string logId, string startDateTimeIndex, string endDateTimeIndex);
        
        TrajectoryList GetTrajectoryHeaders(string wellId, string wellboreId, string trajectoryId);
        
        Dictionary<string, List<TrajectoryList>> GetTrajectoryHeadersPerWellbore(string wellId);
        
        TrajectoryList GetTrajectoryIds(string wellId, string wellboreId);

        TrajectoryList GetTrajectoryData(string wellId, string wellboreId, string trajectoryId);

        WellboreList GetWellboreListIds(string wellId);
        
        WellboreList GetWellHoleDepth(string wellId, string wellBoreId);
        
        WellList GetWellListIds();
    }
}
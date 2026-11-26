using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IWellMonitor
    {
        string ServerName { get; }
        string WellID { get; }
        string RunNumber { get; }
        bool IsConnectionActive { get; }
        List<DataPacket> GetRows(string databaseKey);
        List<string> GetWellRuns(string wellId);
        bool StartMonitor(WellConnectionInfo serverInfo, List<string> recordsToMonitor, ref string errorMessage);
        bool StopMonitoring();
        void SetMonitoredRun(WellConnectionInfo serverInfo);
        void AddNewRecordsForMonitoring(List<string> newRecordKeys);
        void SetIfsRecordKey(string recordName, string description);
        DataPacket GetLastRow(string databaseKey);
        object GetKeyValue(string databaseKey, string key);
        double GetBagDataDouble(string databaseKey, string variableName);
        Well GetWellData();
        Run GetRunData(string runNumber);
        bool WriteRows(List<WriteDataPacket> rows, bool deleteExistingRows, ref string errMsg);
        bool WriteKeyValue(string databaseKey, string key, object value);
        bool WriteBagDataAll(string databaseKey, Dictionary<string, object> keyValues);
        double GetDisplayValue(double baseValue, string varName, ref string displayUnitName);
        List<string> GetRecordDescriptions(string recordName, string well, string run);
        List<string> GetRecordNames(string well, string run);
        List<string> GetVariableNames(string well, string run, string recordName, string description);
    }
}

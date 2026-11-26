using MaxSurvey.Agent.Common.Models.Ifs;
using MaxSurvey.Agent.Common.Models.Results;
using System.Collections.Generic;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IIfsService
    {
        ResultObject<List<string>> GetRecordNames(string well, string run);
        List<string> GetDescriptionsForRecord(string well, string run, string recordName);
        ResultObject<List<IfsRecordInfo>> GetAvailableIfsRecords(string well, string run);
        ResultObject<List<string>> GetVariableNames(string well, string run, string recordName, string description);
        ResultObject<IfsProcessRequest> GetIfsDataFromInsite(string well, string run, string recordName, string description);
        ResultObject<IfsCalculationResponse> SubmitIfsToWebApp(string well, string run, string recordName, string description, string token);

        /// <summary>
        /// Submits a single new IFS row (MWD or CI) to the WebApp for realtime processing.
        /// Only the newly arrived row is sent — the server aggregates existing data from DB.
        /// </summary>
        ResultObject<IfsCalculationResponse> SubmitRealtimeIfsRow(IfsRealtimeRowRequest request, string token);

        /// <summary>
        /// Subscribe to IfsRecordChangeEvent so IFS is processed automatically
        /// whenever InSite ADI notifies a change to any IFS record.
        /// Should be called when Send is enabled (well/run already exist in MaxSurvey).
        /// </summary>
        void StartAutoProcessing(string recordName, string description, string depthVar, string incVar, string azVar);

        /// <summary>
        /// Unsubscribe from IfsRecordChangeEvent and cancel any pending auto-processing.
        /// </summary>
        void StopAutoProcessing();
    }
}

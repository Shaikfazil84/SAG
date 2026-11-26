using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSIfsRepository
    {
        ResultObject<IfsSession> SaveSession(IfsSession session, List<IfsInput> inputs);
        ResultObject<IfsSession> SaveSessionOnly(IfsSession session);
        ResultObject<IfsSession> GetSession(Guid sessionId);
        ResultObject<List<IfsInput>> GetInputsBySession(Guid sessionId);
        ResultObject<bool> SaveResults(Guid sessionId, List<IfsFinalSurvey> finalSurvey, List<IfsMwdSurvey> mwdSurvey);
        ResultObject<bool> SaveResultsWithInputs(Guid sessionId, List<IfsFinalSurvey> finalSurvey, List<IfsMwdSurvey> mwdSurvey, List<IfsInput> inputs);
        ResultObject<bool> AppendResultsWithInputs(Guid sessionId, List<IfsFinalSurvey> finalSurvey, List<IfsMwdSurvey> mwdSurvey, List<IfsInput> inputs, List<IfsInput> inputsToUpdate);
        ResultObject<List<IfsFinalSurvey>> GetFinalSurveyBySession(Guid sessionId);
        ResultObject<List<IfsMwdSurvey>> GetMwdSurveyBySession(Guid sessionId);
        ResultObject<List<IfsSession>> GetSessionsByWell(Guid wellId);
        ResultObject<List<IfsSession>> GetSessionsByWells(List<Guid> wellIds);
        ResultObject<List<Guid>> GetSessionIdsWithResults(List<Guid> sessionIds);
        ResultObject<Dictionary<Guid, Guid>> GetLatestRunIdByWells(List<Guid> wellIds);
        ResultObject<List<IfsStaleInfo>> MarkApprovedSessionsStaleByInputIds(List<Guid> inputIds, bool markStale = true);
        ResultObject<List<IfsSession>> GetSessionsByWellAndRun(Guid wellId, Guid runId);
        ResultObject<Well> GetWellByInsiteId(string insiteWellId);
        ResultObject<Well> GetWellById(Guid wellId);
        ResultObject<IfsWellRunInfo> GetWellRunInfo(Guid wellId, Guid runId);
        ResultObject<Run> GetRunByWellAndNumber(Guid wellId, string runNumber);
        ResultObject<Run> GetRunByWellNumberAndSerial(Guid wellId, string runNumber, string serialNumber);

        /// <summary>
        /// Appends a single IFS input row to an existing session.
        /// Used by realtime flow to store one new row at a time.
        /// </summary>
        ResultObject<IfsInput> AddInputRow(IfsInput input);

        ResultObject<List<IfsInput>> GetInputRowsByDepthInc(Guid sessionId, double depth, double inc);

        ResultObject<bool> UpdateInputRowAz(Guid inputId, double? az);

        /// <summary>
        /// Applies the Enabled flag to a batch of IFS input rows.
        /// Disabled rows are excluded from IFS processing but remain visible in the Inputs grid.
        /// </summary>
        ResultObject<bool> UpdateInputEnabled(List<IfsInputEnabledUpdate> updates);

        /// <summary>
        /// Gets the active IFS session for a well/run combination.
        /// Returns the most recent session if multiple exist.
        /// </summary>
        ResultObject<IfsSession> GetActiveSessionByWellAndRun(Guid wellId, Guid runId);

        /// <summary>
        /// Gets an existing session by the unique combination of WellId + RunId + RecordName + Description.
        /// Used by the find-or-create pattern to prevent duplicate sessions.
        /// </summary>
        ResultObject<IfsSession> GetSessionByWellRunAndRecordDescription(Guid wellId, Guid runId, string recordName, string description);

        /// <summary>
        /// Updates an existing session's config and status fields.
        /// Used when a session is reused for realtime processing with potentially updated config.
        /// </summary>
        ResultObject<IfsSession> UpdateSession(IfsSession session);

        /// <summary>
        /// Checks if an input row with the same identity already exists in a session.
        /// Identity is an exact match on Depth + Inc, plus Azimuth when present (no tolerance).
        /// </summary>
        ResultObject<bool> InputRowExists(Guid sessionId, double depth, double inc, double? az);

        /// <summary>
        /// Saves intermediate calculation outputs (filtered CI, smoothed CI, interpolated MWD, tied Inc) for a session.
        /// Replaces any existing calculation outputs for the session.
        /// </summary>
        ResultObject<bool> SaveCalcOutputs(Guid sessionId, List<IfsCalcFilteredCi> filteredCi, List<IfsCalcSmoothedCi> smoothedCi, List<IfsCalcInterpolatedMwd> interpolatedMwd, List<IfsCalcTiedInc> tiedInc);

        /// <summary>
        /// Retrieves filtered CI calculation outputs for a session.
        /// </summary>
        ResultObject<List<IfsCalcFilteredCi>> GetCalcFilteredCiBySession(Guid sessionId);

        /// <summary>
        /// Retrieves smoothed CI calculation outputs for a session.
        /// </summary>
        ResultObject<List<IfsCalcSmoothedCi>> GetCalcSmoothedCiBySession(Guid sessionId);

        /// <summary>
        /// Retrieves interpolated MWD calculation outputs for a session.
        /// </summary>
        ResultObject<List<IfsCalcInterpolatedMwd>> GetCalcInterpolatedMwdBySession(Guid sessionId);

        /// <summary>
        /// Retrieves tied inclination calculation outputs for a session.
        /// </summary>
        ResultObject<List<IfsCalcTiedInc>> GetCalcTiedIncBySession(Guid sessionId);

        /// <summary>
        /// Retrieves raw surveys for a given run. Used to source MWD data (Azimuth, Depth, Inclination).
        /// </summary>
        ResultObject<List<RawSurvey>> GetRawSurveysByRunId(Guid runId);

        /// <summary>
        /// Retrieves short surveys for a given run. Used to source MWD data when full survey (B/G values) is not available.
        /// </summary>
        ResultObject<List<ShortSurvey>> GetShortSurveysByRunId(Guid runId);
        ResultObject<bool> DeleteInput(List<Guid> inputIds);

        /// <summary>
        /// Resolves the distinct IFS session ids that the given input rows belong to.
        /// Must be called BEFORE deleting the inputs (while the input→session link still exists).
        /// </summary>
        ResultObject<List<Guid>> GetSessionIdsByInputIds(List<Guid> inputIds);

        /// <summary>
        /// For each given session that no longer has any inputs, removes its orphaned results
        /// (final/MWD surveys and calc outputs) so a run with no IFS data reports NA.
        /// </summary>
        ResultObject<bool> ClearResultsForEmptySessions(List<Guid> sessionIds);

    }
}

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Sperry.MxS.Core.Repository
{
    public class MxSIfsRepository : IMxSIfsRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;

        public MxSIfsRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSIfsRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public ResultObject<IfsSession> SaveSession(IfsSession session, List<IfsInput> inputs)
        {
            var result = new ResultObject<IfsSession>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        using (var transaction = context.Database.BeginTransaction())
                        {
                            context.IfsSession.Add(session);
                            context.SaveChanges();

                            context.IfsInput.AddRange(inputs);
                            context.SaveChanges();

                            transaction.Commit();
                        }
                    }

                    result.Data = session;
                    _logger.LogInformation("Saved IFS session {SessionId} with {Count} input rows", session.Id, inputs.Count);
                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "SaveSession attempt {Attempt} failed for session {SessionId}", i + 1, session.Id);
                }
            }

            var errorMsg = $"Failed to save IFS session after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<IfsSession> GetSession(Guid sessionId)
        {
            var result = new ResultObject<IfsSession>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var session = context.IfsSession
                            .FirstOrDefault(s => s.Id == sessionId);

                        if (session == null)
                        {
                            result.AddError($"IFS session {sessionId} not found");
                            return result;
                        }

                        result.Data = session;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetSession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            var errorMsg = $"Failed to retrieve IFS session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<List<IfsInput>> GetInputsBySession(Guid sessionId)
        {
            var result = new ResultObject<List<IfsInput>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var inputs = context.IfsInput
                            .Where(inp => inp.SessionId == sessionId)
                            .OrderBy(inp => inp.Depth)
                            .ToList();

                        result.Data = inputs;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetInputsBySession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            var errorMsg = $"Failed to retrieve IFS inputs for session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<bool> SaveResults(Guid sessionId, List<IfsFinalSurvey> finalSurvey, List<IfsMwdSurvey> mwdSurvey)
        {
            var result = new ResultObject<bool>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        using (var transaction = context.Database.BeginTransaction())
                        {
                            // Remove existing results for this session (re-run scenario)
                            var existingFinal = context.IfsFinalSurvey.Where(r => r.SessionId == sessionId).ToList();
                            if (existingFinal.Any())
                            {
                                context.IfsFinalSurvey.RemoveRange(existingFinal);
                                context.SaveChanges();
                            }

                            var existingMwd = context.IfsMwdSurvey.Where(r => r.SessionId == sessionId).ToList();
                            if (existingMwd.Any())
                            {
                                context.IfsMwdSurvey.RemoveRange(existingMwd);
                                context.SaveChanges();
                            }

                            context.IfsFinalSurvey.AddRange(finalSurvey);
                            context.IfsMwdSurvey.AddRange(mwdSurvey);
                            context.SaveChanges();

                            // Update session status and LastProcessedDate
                            var session = context.IfsSession.FirstOrDefault(s => s.Id == sessionId);
                            if (session != null)
                            {
                                session.Status = 2; // Processed
                                session.LastProcessedDate = DateTime.UtcNow;
                                context.SaveChanges();
                            }

                            transaction.Commit();
                        }
                    }

                    result.Data = true;
                    _logger.LogInformation(
                        "Saved IFS results for session {SessionId}: {FinalCount} final, {MwdCount} MWD",
                        sessionId, finalSurvey.Count, mwdSurvey.Count);
                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "SaveResults attempt {Attempt} failed for session {SessionId}", i + 1, sessionId);
                }
            }

            var errorMsg = $"Failed to save IFS results after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<List<IfsFinalSurvey>> GetFinalSurveyBySession(Guid sessionId)
        {
            var result = new ResultObject<List<IfsFinalSurvey>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var results = context.IfsFinalSurvey
                            .Where(r => r.SessionId == sessionId)
                            .OrderBy(r => r.Depth)
                            .ToList();

                        result.Data = results;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetFinalSurveyBySession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            var errorMsg = $"Failed to retrieve IFS final survey for session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<List<IfsMwdSurvey>> GetMwdSurveyBySession(Guid sessionId)
        {
            var result = new ResultObject<List<IfsMwdSurvey>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var results = context.IfsMwdSurvey
                            .Where(r => r.SessionId == sessionId)
                            .OrderBy(r => r.Depth)
                            .ToList();

                        result.Data = results;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetMwdSurveyBySession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            var errorMsg = $"Failed to retrieve IFS MWD survey for session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<List<IfsSession>> GetSessionsByWell(Guid wellId)
        {
            var result = new ResultObject<List<IfsSession>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var sessions = context.IfsSession
                            .Where(s => s.WellId == wellId)
                            .OrderByDescending(s => s.CreatedDate)
                            .ToList();

                        result.Data = sessions;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetSessionsByWell attempt {Attempt} failed for WellId {WellId}", i + 1, wellId);
                }
            }

            var errorMsg = $"Failed to retrieve IFS sessions for well {wellId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<List<IfsSession>> GetSessionsByWells(List<Guid> wellIds)
        {
            var result = new ResultObject<List<IfsSession>>();

            if (wellIds == null || wellIds.Count == 0)
            {
                result.Data = new List<IfsSession>();
                return result;
            }

            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var sessions = context.IfsSession
                            .Where(s => wellIds.Contains(s.WellId))
                            .OrderByDescending(s => s.CreatedDate)
                            .ToList();

                        result.Data = sessions;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetSessionsByWells attempt {Attempt} failed for {Count} wells", i + 1, wellIds.Count);
                }
            }

            var wellsErrorMsg = $"Failed to retrieve IFS sessions for {wellIds.Count} wells after {RETRY_COUNT} attempts";
            result.AddMessageWithException(wellsErrorMsg, exception);
            _logger.LogError(exception, wellsErrorMsg);
            return result;
        }

        public ResultObject<Dictionary<Guid, Guid>> GetLatestRunIdByWells(List<Guid> wellIds)
        {
            var result = new ResultObject<Dictionary<Guid, Guid>>();

            if (wellIds == null || wellIds.Count == 0)
            {
                result.Data = new Dictionary<Guid, Guid>();
                return result;
            }

            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // Latest (current) run per well = highest run number (matches the client's
                        // Number(RunNumber) descending sort). CreatedTime is an unreliable ordering key:
                        // imported/test runs can be created out of run-number order or share a timestamp,
                        // which would let an edit to a newer run stale an older (lower-numbered) approved run.
                        var runs = context.Run
                            .Where(r => wellIds.Contains(r.WellId) && !r.Deleted)
                            .Select(r => new { r.Id, r.WellId, r.RunNumber, r.CreatedTime })
                            .ToList();

                        result.Data = runs
                            .GroupBy(r => r.WellId)
                            .ToDictionary(
                                g => g.Key,
                                g => g.OrderByDescending(r => ParseRunNumber(r.RunNumber))
                                      .ThenByDescending(r => r.CreatedTime)
                                      .First().Id);
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetLatestRunIdByWells attempt {Attempt} failed for {Count} wells", i + 1, wellIds.Count);
                }
            }

            var latestRunErrorMsg = $"Failed to retrieve latest runs for {wellIds.Count} wells after {RETRY_COUNT} attempts";
            result.AddMessageWithException(latestRunErrorMsg, exception);
            _logger.LogError(exception, latestRunErrorMsg);
            return result;
        }

        // Run numbers are zero-padded strings ("0100", "0200", "0.26"). Parse to a number so run ordering
        // matches the client (Number(RunNumber)); unparseable values sort last.
        private static double ParseRunNumber(string runNumber)
        {
            return double.TryParse(runNumber, out double value) ? value : double.MinValue;
        }

        public ResultObject<List<Guid>> GetSessionIdsWithResults(List<Guid> sessionIds)
        {
            var result = new ResultObject<List<Guid>>();

            if (sessionIds == null || sessionIds.Count == 0)
            {
                result.Data = new List<Guid>();
                return result;
            }

            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // "IFS surveys present" = the session has imported input rows OR processed results.
                        var withResults = context.IfsFinalSurvey
                            .Where(r => sessionIds.Contains(r.SessionId))
                            .Select(r => r.SessionId)
                            .Distinct()
                            .ToList();

                        var withInputs = context.IfsInput
                            .Where(r => sessionIds.Contains(r.SessionId))
                            .Select(r => r.SessionId)
                            .Distinct()
                            .ToList();

                        result.Data = withResults.Union(withInputs).Distinct().ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetSessionIdsWithResults attempt {Attempt} failed for {Count} sessions", i + 1, sessionIds.Count);
                }
            }

            var resultsErrorMsg = $"Failed to check IFS result presence for {sessionIds.Count} sessions after {RETRY_COUNT} attempts";
            result.AddMessageWithException(resultsErrorMsg, exception);
            _logger.LogError(exception, resultsErrorMsg);
            return result;
        }

        public ResultObject<List<IfsStaleInfo>> MarkApprovedSessionsStaleByInputIds(List<Guid> inputIds, bool markStale = true)
        {
            var result = new ResultObject<List<IfsStaleInfo>>();
            result.Data = new List<IfsStaleInfo>();

            if (inputIds == null || inputIds.Count == 0)
            {
                return result;
            }

            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var sessionIds = context.IfsInput
                            .Where(inp => inputIds.Contains(inp.Id))
                            .Select(inp => inp.SessionId)
                            .Distinct()
                            .ToList();

                        if (sessionIds.Count == 0)
                        {
                            return result;
                        }

                        // Context is NoTracking, so persist via ExecuteUpdate (modifying queried entities + SaveChanges is a no-op).
                        var approved = context.IfsSession
                            .Where(s => sessionIds.Contains(s.Id) && s.IsApproved)
                            .Select(s => new { s.Id, s.WellId })
                            .ToList();

                        if (approved.Count == 0)
                        {
                            return result;
                        }

                        var approvedIds = approved.Select(a => a.Id).ToList();
                        context.IfsSession
                            .Where(s => approvedIds.Contains(s.Id))
                            .ExecuteUpdate(setters => setters
                                .SetProperty(s => s.IsApproved, false)
                                .SetProperty(s => s.ApprovedDate, (DateTime?)null)
                                .SetProperty(s => s.ApprovedBy, (string)null)
                                .SetProperty(s => s.IsStale, markStale));

                        result.Data = approved
                            .Select(a => new IfsStaleInfo { WellId = a.WellId, SessionId = a.Id })
                            .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "MarkApprovedSessionsStaleByInputIds attempt {Attempt} failed for {Count} inputs", i + 1, inputIds.Count);
                }
            }

            var staleErrorMsg = $"Failed to mark sessions stale for {inputIds.Count} disabled IFS inputs after {RETRY_COUNT} attempts";
            result.AddMessageWithException(staleErrorMsg, exception);
            _logger.LogError(exception, staleErrorMsg);
            return result;
        }

        public ResultObject<List<IfsSession>> GetSessionsByWellAndRun(Guid wellId, Guid runId)
        {
            var result = new ResultObject<List<IfsSession>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var sessions = context.IfsSession
                            .Where(s => s.WellId == wellId && s.RunId == runId)
                            .OrderByDescending(s => s.CreatedDate)
                            .ToList();

                        result.Data = sessions;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetSessionsByWellAndRun attempt {Attempt} failed for WellId {WellId}, RunId {RunId}", i + 1, wellId, runId);
                }
            }

            var errorMsg = $"Failed to retrieve IFS sessions for well {wellId}, run {runId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<IfsSession> SaveSessionOnly(IfsSession session)
        {
            ResultObject<IfsSession> result = new ResultObject<IfsSession>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.IfsSession.Add(session);
                        context.SaveChanges();
                    }

                    result.Data = session;

                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "SaveSessionOnly attempt {Attempt} failed for session {SessionId}", i + 1, session.Id);
                }
            }

            string saveErrorMsg = $"Failed to save IFS session after {RETRY_COUNT} attempts";
            result.AddMessageWithException(saveErrorMsg, exception);
            _logger.LogError(exception, saveErrorMsg);
            return result;
        }

        public ResultObject<bool> SaveResultsWithInputs(Guid sessionId, List<IfsFinalSurvey> finalSurvey, List<IfsMwdSurvey> mwdSurvey, List<IfsInput> inputs)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        using (var transaction = context.Database.BeginTransaction())
                        {
                            // Remove existing results for this session (re-run scenario)
                            List<IfsFinalSurvey> existingFinal = context.IfsFinalSurvey.Where(r => r.SessionId == sessionId).ToList();
                            if (existingFinal.Any())
                            {
                                context.IfsFinalSurvey.RemoveRange(existingFinal);
                                context.SaveChanges();
                            }

                            List<IfsMwdSurvey> existingMwd = context.IfsMwdSurvey.Where(r => r.SessionId == sessionId).ToList();
                            if (existingMwd.Any())
                            {
                                context.IfsMwdSurvey.RemoveRange(existingMwd);
                                context.SaveChanges();
                            }

                            // Remove existing input data for this session (re-run scenario)
                            List<IfsInput> existingInputs = context.IfsInput.Where(r => r.SessionId == sessionId).ToList();
                            if (existingInputs.Any())
                            {
                                context.IfsInput.RemoveRange(existingInputs);
                                context.SaveChanges();
                            }

                            context.IfsFinalSurvey.AddRange(finalSurvey);
                            context.IfsMwdSurvey.AddRange(mwdSurvey);
                            context.IfsInput.AddRange(inputs);
                            context.SaveChanges();

                            transaction.Commit();
                        }
                    }

                    result.Data = true;

                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "SaveResultsWithInputs attempt {Attempt} failed for session {SessionId}", i + 1, sessionId);
                }
            }

            string saveWithInputsErrorMsg = $"Failed to save IFS results with inputs after {RETRY_COUNT} attempts";
            result.AddMessageWithException(saveWithInputsErrorMsg, exception);
            _logger.LogError(exception, saveWithInputsErrorMsg);
            return result;
        }

        public ResultObject<bool> AppendResultsWithInputs(Guid sessionId, List<IfsFinalSurvey> finalSurvey, List<IfsMwdSurvey> mwdSurvey, List<IfsInput> inputs, List<IfsInput> inputsToUpdate)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        using (var transaction = context.Database.BeginTransaction())
                        {
                            // Remove existing results for this session (re-run scenario)
                            List<IfsFinalSurvey> existingFinal = context.IfsFinalSurvey.Where(r => r.SessionId == sessionId).ToList();
                            if (existingFinal.Any())
                            {
                                context.IfsFinalSurvey.RemoveRange(existingFinal);
                                context.SaveChanges();
                            }

                            List<IfsMwdSurvey> existingMwd = context.IfsMwdSurvey.Where(r => r.SessionId == sessionId).ToList();
                            if (existingMwd.Any())
                            {
                                context.IfsMwdSurvey.RemoveRange(existingMwd);
                                context.SaveChanges();
                            }

                            // Append mode: keep existing input rows and add only the new unique rows.
                            context.IfsFinalSurvey.AddRange(finalSurvey);
                            context.IfsMwdSurvey.AddRange(mwdSurvey);
                            if (inputs != null && inputs.Any())
                            {
                                context.IfsInput.AddRange(inputs);
                            }

                            if (inputsToUpdate != null && inputsToUpdate.Any())
                            {
                                foreach (IfsInput row in inputsToUpdate.GroupBy(u => u.Id).Select(g => g.Last()))
                                {
                                    context.IfsInput.Attach(row);
                                    context.Entry(row).Property(r => r.Az).IsModified = true;
                                }
                            }
                            context.SaveChanges();

                            transaction.Commit();
                        }
                    }

                    result.Data = true;

                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "AppendResultsWithInputs attempt {Attempt} failed for session {SessionId}", i + 1, sessionId);
                }
            }

            string appendWithInputsErrorMsg = $"Failed to append IFS results with inputs after {RETRY_COUNT} attempts";
            result.AddMessageWithException(appendWithInputsErrorMsg, exception);
            _logger.LogError(exception, appendWithInputsErrorMsg);
            return result;
        }

        public ResultObject<Well> GetWellByInsiteId(string insiteWellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well well = context.Well
                            .FirstOrDefault(w => w.InsiteWellId == insiteWellId);

                        if (well == null)
                        {
                            result.AddError($"Well with InsiteWellId '{insiteWellId}' not found. Ensure the Send service has run and the well exists in MaxSurvey.");
                            return result;
                        }

                        result.Data = well;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetWellByInsiteId attempt {Attempt} failed for '{InsiteWellId}'", i + 1, insiteWellId);
                }
            }

            string wellErrorMsg = $"Failed to look up well with InsiteWellId '{insiteWellId}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(wellErrorMsg, exception);
            _logger.LogError(exception, wellErrorMsg);
            return result;
        }

        public ResultObject<Well> GetWellById(Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well well = context.Well
                            .FirstOrDefault(w => w.Id == wellId);

                        if (well == null)
                        {
                            result.AddError($"Well with Id '{wellId}' not found.");
                            return result;
                        }

                        result.Data = well;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetWellById attempt {Attempt} failed for '{WellId}'", i + 1, wellId);
                }
            }

            string errorMsg = $"Failed to look up well with Id '{wellId}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<IfsWellRunInfo> GetWellRunInfo(Guid wellId, Guid runId)
        {
            ResultObject<IfsWellRunInfo> result = new ResultObject<IfsWellRunInfo>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // Project only the needed columns to avoid loading the full well/run graph.
                        var wellInfo = context.Well
                            .Where(w => w.Id == wellId)
                            .Select(w => new { w.UnitSystem, w.InsiteWellId })
                            .FirstOrDefault();

                        if (wellInfo == null)
                        {
                            result.AddError($"Well with Id '{wellId}' not found.");
                            return result;
                        }

                        var runInfo = context.Run
                            .Where(r => r.Id == runId && r.WellId == wellId)
                            .Select(r => new { r.RunNumber, r.SerialNumber })
                            .FirstOrDefault();

                        if (runInfo == null)
                        {
                            result.AddError($"Run with Id '{runId}' not found for well '{wellId}'.");
                            return result;
                        }

                        result.Data = new IfsWellRunInfo
                        {
                            UnitSystem = wellInfo.UnitSystem,
                            InsiteWellId = wellInfo.InsiteWellId,
                            RunNumber = runInfo.RunNumber,
                            SerialNumber = runInfo.SerialNumber
                        };
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetWellRunInfo attempt {Attempt} failed for Well '{WellId}', Run '{RunId}'", i + 1, wellId, runId);
                }
            }

            string wellRunErrorMsg = $"Failed to look up well/run info for well '{wellId}', run '{runId}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(wellRunErrorMsg, exception);
            _logger.LogError(exception, wellRunErrorMsg);
            return result;
        }

        public ResultObject<Run> GetRunByWellAndNumber(Guid wellId, string runNumber)
        {
            ResultObject<Run> result = new ResultObject<Run>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Run run = context.Run
                            .FirstOrDefault(r => r.WellId == wellId && r.RunNumber == runNumber);

                        if (run == null)
                        {
                            result.AddError($"Run number '{runNumber}' not found for the specified well");
                            return result;
                        }

                        result.Data = run;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetRunByWellAndNumber attempt {Attempt} failed for WellId {WellId}, RunNumber '{RunNumber}'", i + 1, wellId, runNumber);
                }
            }

            string runErrorMsg = $"Failed to look up run '{runNumber}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(runErrorMsg, exception);
            _logger.LogError(exception, runErrorMsg);
            return result;
        }

        public ResultObject<Run> GetRunByWellNumberAndSerial(Guid wellId, string runNumber, string serialNumber)
        {
            ResultObject<Run> result = new ResultObject<Run>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Run run = context.Run
                            .FirstOrDefault(r => r.WellId == wellId && r.RunNumber == runNumber && r.SerialNumber == serialNumber);

                        if (run == null)
                        {
                            result.AddError($"Run number '{runNumber}' with serial number '{serialNumber}' not found for the specified well");
                            return result;
                        }

                        result.Data = run;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetRunByWellNumberAndSerial attempt {Attempt} failed for WellId {WellId}, RunNumber '{RunNumber}', SerialNumber '{SerialNumber}'", i + 1, wellId, runNumber, serialNumber);
                }
            }

            string errorMsg = $"Failed to look up run '{runNumber}' with serial '{serialNumber}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }
        public ResultObject<IfsInput> AddInputRow(IfsInput input)
        {
            var result = new ResultObject<IfsInput>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.IfsInput.Add(input);
                        context.SaveChanges();
                    }

                    result.Data = input;
                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "AddInputRow attempt {Attempt} failed for session {SessionId}", i + 1, input.SessionId);
                }
            }

            var errorMsg = $"Failed to add IFS input row after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<List<IfsInput>> GetInputRowsByDepthInc(Guid sessionId, double depth, double inc)
        {
            var result = new ResultObject<List<IfsInput>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {

                        result.Data = context.IfsInput
                            .Where(inp => inp.SessionId == sessionId
                                && inp.Depth == depth
                                && inp.Inc == inc)
                            .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetInputRowsByDepthInc attempt {Attempt} failed for session {SessionId}", i + 1, sessionId);
                }
            }

            var getByDepthIncErrorMsg = $"Failed to get IFS input rows by depth/inc after {RETRY_COUNT} attempts";
            result.AddMessageWithException(getByDepthIncErrorMsg, exception);
            _logger.LogError(exception, getByDepthIncErrorMsg);
            return result;
        }

        public ResultObject<bool> UpdateInputRowAz(Guid inputId, double? az)
        {
            var result = new ResultObject<bool>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        IfsInput input = context.IfsInput.FirstOrDefault(inp => inp.Id == inputId);
                        if (input == null)
                        {
                            result.AddError("No matching IFS input found");
                            return result;
                        }

                        input.Az = az;

                        context.IfsInput.Update(input);
                        context.SaveChanges();
                    }

                    result.Data = true;
                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "UpdateInputRowAz attempt {Attempt} failed for input {InputId}", i + 1, inputId);
                }
            }

            var updateAzErrorMsg = $"Failed to update IFS input azimuth after {RETRY_COUNT} attempts";
            result.AddMessageWithException(updateAzErrorMsg, exception);
            _logger.LogError(exception, updateAzErrorMsg);
            return result;
        }

        private const int BATCH_CHUNK_SIZE = 2000;
        private static readonly TimeSpan BULK_OPERATION_TIMEOUT = TimeSpan.FromSeconds(120);

        public ResultObject<bool> UpdateInputEnabled(List<IfsInputEnabledUpdate> updates)
        {
            var result = new ResultObject<bool>();

            if (updates == null || updates.Count == 0)
            {
                result.AddError("No IFS input updates provided");
                return result;
            }

            var idsByEnabled = updates
                .GroupBy(u => u.Id)
                .Select(g => g.Last())
                .GroupBy(u => u.Enabled)
                .ToDictionary(g => g.Key, g => g.Select(u => u.Id).ToList());

            int totalUpdated = 0;
            Exception exception = null;

            foreach (var group in idsByEnabled)
            {
                bool enabled = group.Key;

                foreach (var chunk in group.Value.Chunk(BATCH_CHUNK_SIZE))
                {
                    bool chunkSucceeded = false;

                    for (int i = 0; i < RETRY_COUNT; i++)
                    {
                        try
                        {
                            using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                            {
                                context.Database.SetCommandTimeout(BULK_OPERATION_TIMEOUT);

                                var chunkIds = chunk;
                                totalUpdated += context.IfsInput
                                    .Where(inp => chunkIds.Contains(inp.Id))
                                    .ExecuteUpdate(s => s.SetProperty(x => x.Enabled, enabled));
                            }

                            chunkSucceeded = true;
                            break;
                        }
                        catch (Exception ex)
                        {
                            exception = ex;
                            _logger.LogWarning(ex, "UpdateInputEnabled attempt {Attempt} failed for chunk of {Count} inputs", i + 1, chunk.Length);
                        }
                    }

                    if (!chunkSucceeded)
                    {
                        var errorMsg = $"Failed to update Enabled flag on IFS inputs after {RETRY_COUNT} attempts";
                        result.AddMessageWithException(errorMsg, exception);
                        _logger.LogError(exception, errorMsg);
                        return result;
                    }
                }
            }

            if (totalUpdated == 0)
            {
                result.AddError("No matching IFS inputs found");
                return result;
            }

            result.Data = true;
            return result;
        }

        public ResultObject<IfsSession> GetActiveSessionByWellAndRun(Guid wellId, Guid runId)
        {
            var result = new ResultObject<IfsSession>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var session = context.IfsSession
                            .Where(s => s.WellId == wellId && s.RunId == runId)
                            .OrderByDescending(s => s.CreatedDate)
                            .FirstOrDefault();

                        result.Data = session;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetActiveSessionByWellAndRun attempt {Attempt} failed for WellId {WellId}, RunId {RunId}", i + 1, wellId, runId);
                }
            }

            var errorMsg = $"Failed to get active IFS session for well {wellId}, run {runId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<bool> InputRowExists(Guid sessionId, double depth, double inc, double? az)
        {
            var result = new ResultObject<bool>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {

                        bool exists;
                        if (az.HasValue)
                        {
                            double azValue = az.Value;
                            exists = context.IfsInput
                                .Any(inp => inp.SessionId == sessionId
                                    && inp.Depth == depth
                                    && inp.Inc == inc
                                    && inp.Az.HasValue && inp.Az.Value == azValue);
                        }
                        else
                        {
                            exists = context.IfsInput
                                .Any(inp => inp.SessionId == sessionId
                                    && inp.Depth == depth
                                    && inp.Inc == inc
                                    && !inp.Az.HasValue);
                        }

                        result.Data = exists;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "InputRowExists attempt {Attempt} failed for session {SessionId}", i + 1, sessionId);
                }
            }

            var errorMsg = $"Failed to check input row existence after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<IfsSession> GetSessionByWellRunAndRecordDescription(Guid wellId, Guid runId, string recordName, string description)
        {
            var result = new ResultObject<IfsSession>();
            Exception exception = null;
            string key = recordName + "|" + description;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var session = context.IfsSession
                            .FirstOrDefault(s => s.WellId == wellId && s.RunId == runId && s.RecordDescriptionKey == key);

                        result.Data = session;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetSessionByWellRunAndRecordDescription attempt {Attempt} failed for key '{Key}'", i + 1, key);
                }
            }

            var errorMsg2 = $"Failed to get IFS session by key '{key}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg2, exception);
            _logger.LogError(exception, errorMsg2);
            return result;
        }

        public ResultObject<IfsSession> UpdateSession(IfsSession session)
        {
            var result = new ResultObject<IfsSession>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.IfsSession.Attach(session);
                        context.Entry(session).Property(s => s.RecordName).IsModified = true;
                        context.Entry(session).Property(s => s.Description).IsModified = true;
                        context.Entry(session).Property(s => s.IncDiffLimit).IsModified = true;
                        context.Entry(session).Property(s => s.DepthIncrement).IsModified = true;
                        context.Entry(session).Property(s => s.MinNMeas).IsModified = true;
                        context.Entry(session).Property(s => s.StartDepth).IsModified = true;
                        context.Entry(session).Property(s => s.TieMWD).IsModified = true;
                        context.Entry(session).Property(s => s.UseAngDiffFilter).IsModified = true;
                        context.Entry(session).Property(s => s.LastProcessedDate).IsModified = true;
                        context.Entry(session).Property(s => s.IsApproved).IsModified = true;
                        context.Entry(session).Property(s => s.ApprovedDate).IsModified = true;
                        context.Entry(session).Property(s => s.ApprovedBy).IsModified = true;
                        context.Entry(session).Property(s => s.IsStale).IsModified = true;
                        context.SaveChanges();
                    }

                    result.Data = session;
                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "UpdateSession attempt {Attempt} failed for session {SessionId}", i + 1, session.Id);
                }
            }

            var errorMsg3 = $"Failed to update IFS session {session.Id} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg3, exception);
            _logger.LogError(exception, errorMsg3);
            return result;
        }

        public ResultObject<bool> SaveCalcOutputs(Guid sessionId, List<IfsCalcFilteredCi> filteredCi, List<IfsCalcSmoothedCi> smoothedCi, List<IfsCalcInterpolatedMwd> interpolatedMwd, List<IfsCalcTiedInc> tiedInc)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = context.Database.BeginTransaction())
                        {
                            // Remove existing calc outputs for this session (re-run scenario)
                            List<IfsCalcFilteredCi> existingFiltered = context.IfsCalcFilteredCi.Where(r => r.SessionId == sessionId).ToList();
                            if (existingFiltered.Any())
                            {
                                context.IfsCalcFilteredCi.RemoveRange(existingFiltered);
                                context.SaveChanges();
                            }

                            List<IfsCalcSmoothedCi> existingSmoothed = context.IfsCalcSmoothedCi.Where(r => r.SessionId == sessionId).ToList();
                            if (existingSmoothed.Any())
                            {
                                context.IfsCalcSmoothedCi.RemoveRange(existingSmoothed);
                                context.SaveChanges();
                            }

                            List<IfsCalcInterpolatedMwd> existingInterp = context.IfsCalcInterpolatedMwd.Where(r => r.SessionId == sessionId).ToList();
                            if (existingInterp.Any())
                            {
                                context.IfsCalcInterpolatedMwd.RemoveRange(existingInterp);
                                context.SaveChanges();
                            }

                            List<IfsCalcTiedInc> existingTied = context.IfsCalcTiedInc.Where(r => r.SessionId == sessionId).ToList();
                            if (existingTied.Any())
                            {
                                context.IfsCalcTiedInc.RemoveRange(existingTied);
                                context.SaveChanges();
                            }

                            if (filteredCi != null && filteredCi.Count > 0)
                                context.IfsCalcFilteredCi.AddRange(filteredCi);

                            if (smoothedCi != null && smoothedCi.Count > 0)
                                context.IfsCalcSmoothedCi.AddRange(smoothedCi);

                            if (interpolatedMwd != null && interpolatedMwd.Count > 0)
                                context.IfsCalcInterpolatedMwd.AddRange(interpolatedMwd);

                            if (tiedInc != null && tiedInc.Count > 0)
                                context.IfsCalcTiedInc.AddRange(tiedInc);

                            context.SaveChanges();
                            transaction.Commit();
                        }
                    }

                    result.Data = true;
                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "SaveCalcOutputs attempt {Attempt} failed for session {SessionId}", i + 1, sessionId);
                }
            }

            string calcErrorMsg = $"Failed to save IFS calc outputs after {RETRY_COUNT} attempts";
            result.AddMessageWithException(calcErrorMsg, exception);
            _logger.LogError(exception, calcErrorMsg);
            return result;
        }

        public ResultObject<List<IfsCalcFilteredCi>> GetCalcFilteredCiBySession(Guid sessionId)
        {
            ResultObject<List<IfsCalcFilteredCi>> result = new ResultObject<List<IfsCalcFilteredCi>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<IfsCalcFilteredCi> data = context.IfsCalcFilteredCi
                            .Where(r => r.SessionId == sessionId)
                            .OrderBy(r => r.Depth)
                            .ToList();

                        result.Data = data;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetCalcFilteredCiBySession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            string filteredErrorMsg = $"Failed to retrieve IFS calc filtered CI for session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(filteredErrorMsg, exception);
            _logger.LogError(exception, filteredErrorMsg);
            return result;
        }

        public ResultObject<List<IfsCalcSmoothedCi>> GetCalcSmoothedCiBySession(Guid sessionId)
        {
            ResultObject<List<IfsCalcSmoothedCi>> result = new ResultObject<List<IfsCalcSmoothedCi>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<IfsCalcSmoothedCi> data = context.IfsCalcSmoothedCi
                            .Where(r => r.SessionId == sessionId)
                            .OrderBy(r => r.Depth)
                            .ToList();

                        result.Data = data;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetCalcSmoothedCiBySession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            string smoothedErrorMsg = $"Failed to retrieve IFS calc smoothed CI for session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(smoothedErrorMsg, exception);
            _logger.LogError(exception, smoothedErrorMsg);
            return result;
        }

        public ResultObject<List<IfsCalcInterpolatedMwd>> GetCalcInterpolatedMwdBySession(Guid sessionId)
        {
            ResultObject<List<IfsCalcInterpolatedMwd>> result = new ResultObject<List<IfsCalcInterpolatedMwd>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<IfsCalcInterpolatedMwd> data = context.IfsCalcInterpolatedMwd
                            .Where(r => r.SessionId == sessionId)
                            .OrderBy(r => r.Depth)
                            .ToList();

                        result.Data = data;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetCalcInterpolatedMwdBySession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            string interpErrorMsg = $"Failed to retrieve IFS calc interpolated MWD for session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(interpErrorMsg, exception);
            _logger.LogError(exception, interpErrorMsg);
            return result;
        }

        public ResultObject<List<IfsCalcTiedInc>> GetCalcTiedIncBySession(Guid sessionId)
        {
            ResultObject<List<IfsCalcTiedInc>> result = new ResultObject<List<IfsCalcTiedInc>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<IfsCalcTiedInc> data = context.IfsCalcTiedInc
                            .Where(r => r.SessionId == sessionId)
                            .OrderBy(r => r.Depth)
                            .ToList();

                        result.Data = data;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetCalcTiedIncBySession attempt {Attempt} failed for {SessionId}", i + 1, sessionId);
                }
            }

            string tiedErrorMsg = $"Failed to retrieve IFS calc tied inc for session {sessionId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(tiedErrorMsg, exception);
            _logger.LogError(exception, tiedErrorMsg);
            return result;
        }

        public ResultObject<List<RawSurvey>> GetRawSurveysByRunId(Guid runId)
        {
            ResultObject<List<RawSurvey>> result = new ResultObject<List<RawSurvey>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // IFS feeds ALL enabled raw surveys of the run into TieToMWD
                        // (matches the macro, which ties against every MWD row in the input).
                        // CorrectedSurvey is Included so the service layer can read SurveyType
                        // and flag the first Definitive station as the position-plot anchor.
                        List<RawSurvey> data = context.Rawsurvey
                            .Include(rs => rs.CorrectedSurvey)
                            .Where(rs => rs.RunId == runId
                                         && rs.Enabled
                                         && !rs.Deleted)
                            .OrderBy(rs => rs.Depth)
                            .ToList();

                        result.Data = data;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetRawSurveysByRunId attempt {Attempt} failed for RunId {RunId}", i + 1, runId);
                }
            }

            string errorMsg = $"Failed to retrieve raw surveys for run {runId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<List<ShortSurvey>> GetShortSurveysByRunId(Guid runId)
        {
            ResultObject<List<ShortSurvey>> result = new ResultObject<List<ShortSurvey>>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // IFS feeds ALL enabled short surveys of the run into TieToMWD; the
                        // service layer projects SurveyType so the Processor can identify the
                        // first Definitive station as the position-plot anchor.
                        List<ShortSurvey> data = context.ShortSurvey
                            .Where(ss => ss.RunId == runId
                                         && ss.Enabled)
                            .OrderBy(ss => ss.Depth)
                            .ToList();

                        result.Data = data;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetShortSurveysByRunId attempt {Attempt} failed for RunId {RunId}", i + 1, runId);
                }
            }

            string errorMsg = $"Failed to retrieve short surveys for run {runId} after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }
        public ResultObject<bool> DeleteInput(List<Guid> inputIds)
        {
            var result = new ResultObject<bool>();

            if (inputIds == null || inputIds.Count == 0)
            {
                result.AddError("No IFS input ids provided");
                return result;
            }

            int totalDeleted = 0;
            Exception exception = null;

            foreach (var chunk in inputIds.Distinct().Chunk(BATCH_CHUNK_SIZE))
            {
                bool chunkSucceeded = false;

                for (int i = 0; i < RETRY_COUNT; i++)
                {
                    try
                    {
                        using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                        {
                            context.Database.SetCommandTimeout(BULK_OPERATION_TIMEOUT);

                            var chunkIds = chunk;
                            totalDeleted += context.IfsInput
                                .Where(inp => chunkIds.Contains(inp.Id))
                                .ExecuteDelete();
                        }

                        chunkSucceeded = true;
                        break;
                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                        _logger.LogWarning(ex, "DeleteInput attempt {Attempt} failed for chunk of {Count} inputs", i + 1, chunk.Length);
                    }
                }

                if (!chunkSucceeded)
                {
                    var deleteErrorMsg = $"Failed to delete IFS inputs after {RETRY_COUNT} attempts";
                    result.AddMessageWithException(deleteErrorMsg, exception);
                    _logger.LogError(exception, deleteErrorMsg);
                    return result;
                }
            }

            if (totalDeleted == 0)
            {
                result.AddError("No matching IFS inputs found");
                return result;
            }

            result.Data = true;
            return result;
        }

        public ResultObject<List<Guid>> GetSessionIdsByInputIds(List<Guid> inputIds)
        {
            var result = new ResultObject<List<Guid>>();

            if (inputIds == null || inputIds.Count == 0)
            {
                result.Data = new List<Guid>();
                return result;
            }

            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        result.Data = context.IfsInput
                            .Where(inp => inputIds.Contains(inp.Id))
                            .Select(inp => inp.SessionId)
                            .Distinct()
                            .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetSessionIdsByInputIds attempt {Attempt} failed for {Count} inputs", i + 1, inputIds.Count);
                }
            }

            var errorMsg = $"Failed to resolve sessions for {inputIds.Count} IFS inputs after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<bool> ClearResultsForEmptySessions(List<Guid> sessionIds)
        {
            var result = new ResultObject<bool>();

            if (sessionIds == null || sessionIds.Count == 0)
            {
                result.Data = true;
                return result;
            }

            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Database.SetCommandTimeout(BULK_OPERATION_TIMEOUT);

                        foreach (var sessionId in sessionIds.Distinct())
                        {
                            // A session that still has inputs legitimately has data (e.g. imported but not
                            // yet reprocessed) - leave it. Only sessions whose inputs were all deleted are
                            // cleaned up, so a run with no IFS data reads NA instead of a stuck status.
                            bool hasInputs = context.IfsInput.Any(inp => inp.SessionId == sessionId);
                            if (hasInputs) continue;

                            context.IfsFinalSurvey.Where(r => r.SessionId == sessionId).ExecuteDelete();
                            context.IfsMwdSurvey.Where(r => r.SessionId == sessionId).ExecuteDelete();
                            context.IfsCalcFilteredCi.Where(r => r.SessionId == sessionId).ExecuteDelete();
                            context.IfsCalcSmoothedCi.Where(r => r.SessionId == sessionId).ExecuteDelete();
                            context.IfsCalcInterpolatedMwd.Where(r => r.SessionId == sessionId).ExecuteDelete();
                            context.IfsCalcTiedInc.Where(r => r.SessionId == sessionId).ExecuteDelete();
                        }

                        result.Data = true;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "ClearResultsForEmptySessions attempt {Attempt} failed for {Count} sessions", i + 1, sessionIds.Count);
                }
            }

            var errorMsg = $"Failed to clear orphaned IFS results for {sessionIds.Count} sessions after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }
    }
}

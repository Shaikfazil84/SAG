using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.DataProvider.Services.Ifs
{
    /// <summary>
    /// Encapsulates the "IFS Stale" workflow: any well edit invalidates an already-approved IFS session,
    /// forcing a human re-review (re-approve) before it can sync out again.
    /// </summary>
    public sealed class IfsStaleDetector
    {
        private readonly IMxSIfsRepository _ifsRepository;
        private readonly ILogger _logger;

        public IfsStaleDetector(IMxSIfsRepository ifsRepository, ILogger logger)
        {
            _ifsRepository = ifsRepository;
            _logger = logger;
        }

        /// <summary>True when the well has at least one approved IFS session.</summary>
        public bool HasApprovedSessions(Guid wellId)
        {
            return _ifsRepository.GetSessionsByWell(wellId).Data?.Any(s => s.IsApproved) ?? false;
        }

        /// <summary>
        /// The current (latest) run's id for the well, or null if it has no runs. Uses the SAME definition as
        /// the dashboard status (most recently created non-deleted Run), so the two never disagree on "current".
        /// Capture this BEFORE an edit so a run deletion can't shift "current" onto a surviving older run.
        /// </summary>
        public Guid? GetCurrentRunId(Guid wellId)
        {
            var latestByWell = _ifsRepository.GetLatestRunIdByWells(new List<Guid> { wellId }).Data;
            if (latestByWell != null && latestByWell.TryGetValue(wellId, out Guid runId))
                return runId;

            return null;
        }

        /// <summary>
        /// Stales the current run's approved session(s) only when the current run is unchanged by the edit.
        /// Pass the run that was current BEFORE the save; if the edit added a newer run or deleted the current
        /// run, "current" shifts onto a different run and nothing is staled - so deleting one run never
        /// invalidates another surviving run's approval. Returns true if any session changed.
        /// </summary>
        public bool StaleCurrentRunIfUnchanged(Guid wellId, Guid? currentRunIdBeforeSave)
        {
            if (!currentRunIdBeforeSave.HasValue) return false;

            if (GetCurrentRunId(wellId) != currentRunIdBeforeSave) return false;

            return StaleApprovedSessionsForRun(wellId, currentRunIdBeforeSave);
        }

        /// <summary>
        /// Marks the given run's approved IFS session(s) Stale (and unapproves them). Returns true if any changed.
        /// </summary>
        private bool StaleApprovedSessionsForRun(Guid wellId, Guid? runId)
        {
            if (!runId.HasValue) return false;

            try
            {
                var approved = _ifsRepository.GetSessionsByWell(wellId).Data?
                    .Where(s => s.RunId == runId && s.IsApproved)
                    .ToList();
                if (approved == null || approved.Count == 0) return false;

                foreach (var session in approved)
                {
                    session.IsApproved = false;
                    session.ApprovedDate = null;
                    session.ApprovedBy = null;
                    session.IsStale = true;
                    _ifsRepository.UpdateSession(session);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Failed to stale IFS approved sessions for well {wellId}");
                return false;
            }
        }
    }
}

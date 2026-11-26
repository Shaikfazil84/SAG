using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    /// <summary>
    /// Timer-driven service that periodically retrieves IFS results from the MaxSurvey
    /// WebApp and writes them back into the InSite ADI MxsIFSResults record.
    /// Pattern mirrors IReceiveService (survey results write-back).
    /// </summary>
    public interface IIfsReceiveService
    {
        bool IsBusy { get; }

        /// <summary>
        /// Start the timer-driven polling for IFS results.
        /// Called when Send is enabled (well/run exist in MaxSurvey).
        /// </summary>
        void StartReceiveService();

        /// <summary>
        /// Stop the timer-driven polling.
        /// </summary>
        void StopReceiveService();

        /// <summary>
        /// Force an immediate receive of all IFS results (full sync).
        /// Clears last-receive tracking so all data is re-fetched and written.
        /// </summary>
        void ReceiveAll();

        /// <summary>
        /// Write IFS results to InSite immediately after a successful IFS processing response.
        /// Called directly by IfsService after SubmitIfsToWebApp / SubmitRealtimeIfsRow.
        /// This provides immediate write-back without waiting for the timer tick.
        /// </summary>
        /// <param name="response">The IFS calculation response with final survey data.</param>
        /// <param name="description">The IFS description (used as InSite record description).</param>
        void WriteIfsResultsToInsite(Models.Ifs.IfsCalculationResponse response, string description);

        /// <summary>
        /// Immediately fetches IFS results and config from the MaxSurvey DB and writes
        /// them to InSite ADI. Triggered when the WebApp notifies the Agent that IFS
        /// has been reprocessed (config edit, manual reprocess, raw survey delete).
        /// Uses the same logic as the 30s timer-driven receive but executes on-demand.
        /// </summary>
        void ReceiveIfsResultsImmediate();

        /// <summary>
        /// Pins the current well to the WebApp's SignalR hub group so the Agent
        /// receives group-scoped broadcasts (OnSimpleReceive, OnIfsComplete).
        /// </summary>
        void PinWellToWebAppHub();
    }
}

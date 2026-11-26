using Microsoft.Practices.Prism.Events;

namespace MaxSurvey.Agent.Infrastructure.Events
{
    /// <summary>
    /// Published when the WebApp broadcasts "OnIfsComplete" via SignalR,
    /// indicating that IFS results have been updated in the MaxSurvey DB
    /// (e.g., after a config edit, manual reprocess, or raw survey deletion).
    /// IfsReceiveService subscribes to this event to immediately fetch
    /// the updated results and write them back to InSite ADI.
    /// </summary>
    public class IfsResultsReadyEvent : CompositePresentationEvent<string>
    { }
}

using Microsoft.Practices.Prism.Events;

namespace MaxSurvey.Agent.Infrastructure.Events
{
    /// <summary>
    /// Published whenever an IFS record is created or modified in InSite ADI,
    /// both from a real-time (RT) row arrival and a full change notification.
    /// The payload is the full ADI key: "well|run|IFS|description".
    /// IfsService subscribes to this event and triggers automatic IFS processing.
    /// </summary>
    public class IfsRecordChangeEvent : CompositePresentationEvent<string>
    { }
}

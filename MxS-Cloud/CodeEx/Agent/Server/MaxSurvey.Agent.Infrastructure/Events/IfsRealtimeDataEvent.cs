using MaxSurvey.Agent.Common.Models;
using Microsoft.Practices.Prism.Events;

namespace MaxSurvey.Agent.Infrastructure.Events
{
    /// <summary>
    /// Published when a new IFS row arrives via ADI's realtime buffer.
    /// Carries a single DataPacket with the row data — same pattern as RealtimeDataEvent for surveys.
    /// IfsService subscribes to process each new row individually.
    /// </summary>
    public class IfsRealtimeDataEvent : CompositePresentationEvent<DataPacket>
    { }
}

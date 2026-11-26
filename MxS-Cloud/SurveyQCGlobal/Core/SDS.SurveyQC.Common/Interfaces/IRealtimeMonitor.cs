using SDS.SurveyQC.Common.Delegates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Interfaces
{
    /// <summary>
    /// Interface for realtime data monitoring
    /// </summary>
    public interface IRealtimeMonitor : IDisposable
    {
        /// <summary>
        /// Gets the list of records to monitor
        /// </summary>
        List<string>? RecordsToMonitor { get; }

        /// <summary>
        /// Initializes the realtime monitor
        /// </summary>
        /// <param name="recordsToMonitor">List of record names to monitor</param>
        /// <param name="realtimeDataUpdatedEvent">Event handler for data updates</param>
        /// <param name="runChangeEvent">Event handler for run change</param>
        /// <returns>True if initialization was successful, false otherwise</returns>
        bool Initialize(List<string> recordsToMonitor, RealtimeDataUpdatedEvent realtimeDataUpdatedEvent, RunChangeEvent runChangeEvent);
    }
}

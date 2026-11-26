using SDS.SurveyQC.Common.Models;
using SDS.SurveyQC.Common.Models.Configuration;
using SDS.SurveyQC.DataProvider.Domain.Models;
using System.Configuration;

namespace SDS.SurveyQC.DataProvider.Interfaces
{
    /// <summary>
    /// Manages monitoring jobs for well data.
    /// </summary>
    public interface IJobManager : IDisposable
    {
        /// <summary>
        /// Starts monitoring for the specified well.
        /// </summary>
        /// <param name="surveyQCMonitorRequest">The SurveyQC monitor request containing well identifier and configuration settings.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if monitoring started successfully; otherwise, false.</returns>
        Task<bool> StartMonitoring(SurveyQCMonitorRequest surveyQCMonitorRequest);

        /// <summary>
        /// Stops the current monitoring operation.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if monitoring stopped successfully; otherwise, false.</returns>
        Task<bool> StopMonitoring();

        /// <summary>
        /// Gets a value indicating whether monitoring is currently enabled.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if monitoring is enabled; otherwise, false.</returns>
        Task<bool> IsMonitoringEnabled();
    }
}

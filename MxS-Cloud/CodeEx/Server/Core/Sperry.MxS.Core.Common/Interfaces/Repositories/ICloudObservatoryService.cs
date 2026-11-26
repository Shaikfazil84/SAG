using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    /// <summary>
    /// Interface for fetching observatory readings from cloud WebApp API.
    /// Used only in RigSite environment where local database doesn't have observatory data.
    /// </summary>
    public interface ICloudObservatoryService
    {
        /// <summary>
        /// Gets observatory readings from cloud WebApp API.
        /// Should only be called when in RigSite environment (use EnvironmentHelper.IsRigSite() to check).
        /// Token is managed internally by the service using ClientCredentials.
        /// </summary>
        /// <param name="stationId">The observatory station ID</param>
        /// <param name="startTime">Start time for readings</param>
        /// <param name="endTime">End time for readings</param>
        /// <returns>List of observatory readings from cloud</returns>
        List<ObservatoryReading> GetObservatoryReadingsFromCloud(ObservatoryReadingsRequest observatoryReadingsRequest);
    }
}

using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.UserState;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    /// <summary>
    /// Service interface for User State Management
    /// Communicates with DataProvider for user preference storage
    /// </summary>
    public interface IMxSUserStateService
    {
        /// <summary>
        /// Get complete state for user (global + all wells)
        /// </summary>
        ResultObject<UserStateResponse> GetUserState(string accessToken, string email);

        /// <summary>
        /// Get state for specific well
        /// </summary>
        ResultObject<WellStateInfo> GetWellState(string accessToken, string email, Guid wellId);

        /// <summary>
        /// Get list of wells with saved states for a user (for dropdown)
        /// </summary>
        ResultObject<List<WellStateListItem>> GetWellsWithState(string accessToken, string email);

        /// <summary>
        /// Save global user state
        /// </summary>
        ResultObject<bool> SaveGlobalState(string accessToken, string email, string settings);

        /// <summary>
        /// Save well-specific state
        /// </summary>
        ResultObject<bool> SaveWellState(string accessToken, string email, Guid wellId, string settings);

        /// <summary>
        /// Delete all state for user (CASCADE deletes all wells)
        /// </summary>
        ResultObject<bool> DeleteUserState(string accessToken, string email);

        /// <summary>
        /// Delete state for specific well
        /// </summary>
        ResultObject<bool> DeleteWellState(string accessToken, string email, Guid wellId);

        /// <summary>
        /// Cleanup specific user's state if not updated in X days
        /// Returns CleanupUserStateResponse with deleted flag
        /// </summary>
        ResultObject<CleanupUserStateResponse> CleanupUserStateIfOld(string accessToken, string email, int daysOld = 30);
    }
}

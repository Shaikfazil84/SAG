using System;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Models.UserState;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSUserStateService
    {
        /// <summary>
        /// Get complete user state (global + all wells)
        /// </summary>
        ResultObject<UserStateResponse> GetUserStateAsync(string email);

        /// <summary>
        /// Get state for specific well
        /// </summary>
        ResultObject<WellStateInfo> GetWellStateAsync(string email, Guid wellId);

        /// <summary>
        /// Get list of wells with saved states for user (for dropdown)
        /// </summary>
        ResultObject<List<WellStateListItem>> GetWellsWithStateAsync(string email);

        /// <summary>
        /// Save global state
        /// </summary>
        ResultObject<bool> SaveGlobalStateAsync(string email, string settings);

        /// <summary>
        /// Save well-specific state
        /// </summary>
        ResultObject<bool> SaveWellStateAsync(string email, Guid wellId, string settings);

        /// <summary>
        /// Delete all state for user (CASCADE deletes all wells)
        /// </summary>
        ResultObject<bool> DeleteUserStateAsync(string email);

        /// <summary>
        /// Delete state for specific well
        /// </summary>
        ResultObject<bool> DeleteWellStateAsync(string email, Guid wellId);

        /// <summary>
        /// Cleanup user state if not updated in X days (specific user only)
        /// </summary>
        ResultObject<bool> CleanupUserStateIfOldAsync(string email, int daysOld);
    }
}

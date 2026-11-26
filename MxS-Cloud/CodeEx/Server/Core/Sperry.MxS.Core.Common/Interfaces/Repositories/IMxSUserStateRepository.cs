using System;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Models.UserState;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSUserStateRepository
    {
        /// <summary>
        /// Get complete user state (global + all wells)
        /// </summary>
        UserStateResponse GetUserState(string email);

        /// <summary>
        /// Get global state for user
        /// </summary>
        UserState GetGlobalState(string email);

        /// <summary>
        /// Get state for specific well
        /// </summary>
        WellState GetWellState(string email, Guid wellId);

        /// <summary>
        /// Get all well states for user
        /// </summary>
        List<WellState> GetAllWellStates(string email);

        /// <summary>
        /// Get list of wells with saved states for user (for dropdown)
        /// </summary>
        List<WellStateListItem> GetWellsWithState(string email);

        /// <summary>
        /// Save global state
        /// </summary>
        bool SaveGlobalState(string email, string settings);

        /// <summary>
        /// Save well-specific state
        /// </summary>
        bool SaveWellState(string email, Guid wellId, string settings);

        /// <summary>
        /// Delete all state for user (CASCADE deletes all wells)
        /// </summary>
        bool DeleteUserState(string email);

        /// <summary>
        /// Delete state for specific well
        /// </summary>
        bool DeleteWellState(string email, Guid wellId);

        /// <summary>
        /// Cleanup user state if not updated in X days (specific user only)
        /// </summary>
        bool CleanupUserStateIfOld(string email, int daysOld);
    }
}

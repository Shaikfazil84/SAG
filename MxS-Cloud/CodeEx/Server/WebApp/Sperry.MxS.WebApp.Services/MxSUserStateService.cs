using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.UserState;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.WebApp.Services
{
    /// <summary>
    /// Service implementation for User State Management
    /// Communicates with DataProvider API endpoints
    /// </summary>
    public class MxSUserStateService : IMxSUserStateService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MxSUserStateService(IMxSDataProviderCommunicator dataProviderCommunicator, IHttpContextAccessor httpContextAccessor)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Get complete state for user (global + all wells)
        /// GET /api/v1/UserState/GetUserState?email={email}
        /// </summary>
        public ResultObject<UserStateResponse> GetUserState(string accessToken, string email)
        {
            return _dataProviderCommunicator.GetServerResponse<UserStateResponse>(
                $"{DataProviderRouteConstants.GetUserState}?email={email}", 
                accessToken);
        }

        /// <summary>
        /// Get state for specific well
        /// GET /api/v1/UserState/GetWellState?email={email}&wellId={wellId}
        /// </summary>
        public ResultObject<WellStateInfo> GetWellState(string accessToken, string email, Guid wellId)
        {
            return _dataProviderCommunicator.GetServerResponse<WellStateInfo>(
                $"{DataProviderRouteConstants.GetWellState}?email={email}&wellId={wellId}", 
                accessToken);
        }

        /// <summary>
        /// Get list of wells with saved states for a user (for dropdown)
        /// GET /api/v1/UserState/GetWellsWithState?email={email}
        /// </summary>
        public ResultObject<List<WellStateListItem>> GetWellsWithState(string accessToken, string email)
        {
            return _dataProviderCommunicator.GetServerResponse<List<WellStateListItem>>(
                $"{DataProviderRouteConstants.GetWellsWithState}?email={email}", 
                accessToken);
        }

        /// <summary>
        /// Save global user state
        /// POST /api/v1/UserState/SaveUserState
        /// </summary>
        public ResultObject<bool> SaveGlobalState(string accessToken, string email, string settings)
        {
            var request = new SaveUserStateRequest
            {
                Email = email,
                Settings = settings,
                WellId = null
            };

            return _dataProviderCommunicator.PostToServer<bool>(
                $"{DataProviderRouteConstants.SaveUserState}", 
                request, 
                accessToken);
        }

        /// <summary>
        /// Save well-specific state
        /// POST /api/v1/UserState/SaveUserState
        /// </summary>
        public ResultObject<bool> SaveWellState(string accessToken, string email, Guid wellId, string settings)
        {
            var request = new SaveUserStateRequest
            {
                Email = email,
                Settings = settings,
                WellId = wellId
            };

            return _dataProviderCommunicator.PostToServer<bool>(
                $"{DataProviderRouteConstants.SaveUserState}", 
                request, 
                accessToken);
        }

        /// <summary>
        /// Delete all state for user (CASCADE deletes all wells)
        /// DELETE /api/v1/UserState/DeleteUserState?email={email}
        /// </summary>
        public ResultObject<bool> DeleteUserState(string accessToken, string email)
        {
            return _dataProviderCommunicator.DeleteFromServer<bool>(
                $"{DataProviderRouteConstants.DeleteUserState}?email={email}", 
                accessToken);
        }

        /// <summary>
        /// Delete state for specific well
        /// DELETE /api/v1/UserState/DeleteWellState?email={email}&wellId={wellId}
        /// </summary>
        public ResultObject<bool> DeleteWellState(string accessToken, string email, Guid wellId)
        {
            return _dataProviderCommunicator.DeleteFromServer<bool>(
                $"{DataProviderRouteConstants.DeleteWellState}?email={email}&wellId={wellId}", 
                accessToken);
        }

        /// <summary>
        /// Cleanup specific user's state if not updated in X days
        /// Returns CleanupUserStateResponse with deleted flag
        /// DELETE /api/v1/UserState/CleanupOldStates?email={email}&daysOld={daysOld}
        /// </summary>
        public ResultObject<CleanupUserStateResponse> CleanupUserStateIfOld(string accessToken, string email, int daysOld = 30)
        {
            return _dataProviderCommunicator.DeleteFromServer<CleanupUserStateResponse>(
                $"{DataProviderRouteConstants.CleanupOldStates}?email={email}&daysOld={daysOld}", 
                accessToken);
        }
    }
}

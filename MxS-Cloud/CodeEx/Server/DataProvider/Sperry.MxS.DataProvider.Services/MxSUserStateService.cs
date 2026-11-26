using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.UserState;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSUserStateService : IMxSUserStateService
    {
        private readonly ILogger _logger;
        private readonly IMxSUserStateRepository _userStateRepository;

        public MxSUserStateService(ILoggerFactory loggerFactory, IMxSUserStateRepository userStateRepository)
        {
            _logger = loggerFactory.CreateLogger<MxSUserStateService>();
            _userStateRepository = userStateRepository;
        }

        public ResultObject<UserStateResponse> GetUserStateAsync(string email)
        {
            ResultObject<UserStateResponse> result = new ResultObject<UserStateResponse>();
            try
            {
                var userState = _userStateRepository.GetUserState(email);
                result.Data = userState;
                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error getting user state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }

        public ResultObject<WellStateInfo> GetWellStateAsync(string email, Guid wellId)
        {
            ResultObject<WellStateInfo> result = new ResultObject<WellStateInfo>();
            try
            {
                var wellState = _userStateRepository.GetWellState(email, wellId);
                
                if (wellState != null)
                {
                    result.Data = new WellStateInfo
                    {
                        WellId = wellState.WellId,
                        Settings = wellState.StateJson,
                        LastUpdated = wellState.LastUpdated
                    };
                }
                
                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error getting well state for {email}, wellId: {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }

        public ResultObject<bool> SaveGlobalStateAsync(string email, string settings)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                var success = _userStateRepository.SaveGlobalState(email, settings);
                result.Data = success;
                result.Success = success;
                
                if (!success)
                {
                    result.AddError($"Failed to save global state for {email}");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error saving global state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }

        public ResultObject<bool> SaveWellStateAsync(string email, Guid wellId, string settings)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                var success = _userStateRepository.SaveWellState(email, wellId, settings);
                result.Data = success;
                result.Success = success;
                
                if (!success)
                {
                    result.AddError($"Failed to save well state for {email}, wellId: {wellId}");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error saving well state for {email}, wellId: {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }

        public ResultObject<bool> DeleteUserStateAsync(string email)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                var success = _userStateRepository.DeleteUserState(email);
                result.Data = success;
                result.Success = success;
                
                if (!success)
                {
                    result.AddError($"No state found for user {email}");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error deleting user state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }

        public ResultObject<bool> DeleteWellStateAsync(string email, Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                var success = _userStateRepository.DeleteWellState(email, wellId);
                result.Data = success;
                result.Success = success;
                
                if (!success)
                {
                    result.AddError($"No state found for well {wellId}, user {email}");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error deleting well state for {email}, wellId: {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }

        public ResultObject<bool> CleanupUserStateIfOldAsync(string email, int daysOld)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return result;
                }

                if (daysOld < 0)
                {
                    result.AddError("DaysOld must be a positive number");
                    return result;
                }

                var deleted = _userStateRepository.CleanupUserStateIfOld(email, daysOld);
                result.Data = deleted;
                result.Success = true;
                
                if (deleted)
                {
                    _logger.LogInformation($"Successfully cleaned up user state for {email} (older than {daysOld} days)");
                }
                else
                {
                    _logger.LogInformation($"No cleanup performed for {email} - data is within {daysOld} days threshold or doesn't exist");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error cleaning up user state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }

        public ResultObject<List<WellStateListItem>> GetWellsWithStateAsync(string email)
        {
            ResultObject<List<WellStateListItem>> result = new ResultObject<List<WellStateListItem>>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return result;
                }

                var wells = _userStateRepository.GetWellsWithState(email);
                result.Data = wells ?? new List<WellStateListItem>();
                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error getting wells with state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                return result;
            }
        }
    }
}

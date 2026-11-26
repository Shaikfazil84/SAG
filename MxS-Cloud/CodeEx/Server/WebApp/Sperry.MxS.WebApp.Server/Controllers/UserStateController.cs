using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.UserState;
using Sperry.MxS.WebApp.Common.Helpers;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    /// <summary>
    /// UserState Controller - WebApp Layer
    /// Handles user preference operations and communicates with DataProvider
    /// Route: /api/userstate
    /// </summary>
    [Authorize]
    [Route(UserStateRouteConstants.BaseRoute)]
    public class UserStateController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSUserStateService _userStateService;

        public UserStateController(ILoggerFactory loggerFactory, IMxSUserStateService userStateService)
        {
            _logger = loggerFactory.CreateLogger<UserStateController>();
            _userStateService = userStateService;
        }

        /// <summary>
        /// GET /api/userstate/getuserstate
        /// Get complete state for user (global + all wells)
        /// </summary>
        [HttpGet]
        [Route(UserStateRouteConstants.GetUserState)]
        public IActionResult GetUserState([FromQuery] string email)
        {
            ResultObject<UserStateResponse> result;
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result = new ResultObject<UserStateResponse>();
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                result = _userStateService.GetUserState(GetAccessToken(Request), email);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<UserStateResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error getting user state for {email}");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// GET /api/userstate/getwellstate
        /// Get state for specific well
        /// </summary>
        [HttpGet]
        [Route(UserStateRouteConstants.GetWellState)]
        public IActionResult GetWellState([FromQuery] string email, [FromQuery] Guid wellId)
        {
            ResultObject<WellStateInfo> result;
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result = new ResultObject<WellStateInfo>();
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (wellId == Guid.Empty)
                {
                    result = new ResultObject<WellStateInfo>();
                    result.AddError("WellId is required");
                    return BadRequest(result);
                }

                result = _userStateService.GetWellState(GetAccessToken(Request), email, wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<WellStateInfo>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error getting well state for {email}, wellId: {wellId}");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// GET /api/userstate/getwellswithstate
        /// Get list of wells with saved states for a user (for dropdown)
        /// </summary>
        [HttpGet]
        [Route(UserStateRouteConstants.GetWellsWithState)]
        public IActionResult GetWellsWithState([FromQuery] string email)
        {
            ResultObject<List<WellStateListItem>> result;
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result = new ResultObject<List<WellStateListItem>>();
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                result = _userStateService.GetWellsWithState(GetAccessToken(Request), email);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<WellStateListItem>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error getting wells with state for {email}");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// POST /api/userstate/saveuserstate
        /// Save state (global or well-specific based on request)
        /// </summary>
        [HttpPost]
        [Route(UserStateRouteConstants.SaveUserState)]
        public IActionResult SaveUserState([FromBody] SaveUserStateRequest request)
        {
            ResultObject<bool> result;
            try
            {
                // Validate request
                if (string.IsNullOrEmpty(request.Email))
                {
                    result = new ResultObject<bool>();
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (string.IsNullOrEmpty(request.Settings))
                {
                    result = new ResultObject<bool>();
                    result.AddError("Settings JSON is required");
                    return BadRequest(result);
                }

                // Determine if saving global or well-specific state
                if (request.WellId.HasValue && request.WellId.Value != Guid.Empty)
                {
                    // Save well-specific state
                    result = _userStateService.SaveWellState(
                        GetAccessToken(Request), 
                        request.Email, 
                        request.WellId.Value, 
                        request.Settings);
                }
                else
                {
                    // Save global state
                    result = _userStateService.SaveGlobalState(
                        GetAccessToken(Request), 
                        request.Email, 
                        request.Settings);
                }

                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error saving state for {request?.Email}");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// DELETE /api/userstate/deleteuserstate
        /// Delete all state for user (CASCADE deletes all wells)
        /// </summary>
        [HttpDelete]
        [Route(UserStateRouteConstants.DeleteUserState)]
        public IActionResult DeleteUserState([FromQuery] string email)
        {
            ResultObject<bool> result;
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result = new ResultObject<bool>();
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                result = _userStateService.DeleteUserState(GetAccessToken(Request), email);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error deleting user state for {email}");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// DELETE /api/userstate/deletewellstate
        /// Delete state for specific well
        /// </summary>
        [HttpDelete]
        [Route(UserStateRouteConstants.DeleteWellState)]
        public IActionResult DeleteWellState([FromQuery] string email, [FromQuery] Guid wellId)
        {
            ResultObject<bool> result;
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result = new ResultObject<bool>();
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (wellId == Guid.Empty)
                {
                    result = new ResultObject<bool>();
                    result.AddError("WellId is required");
                    return BadRequest(result);
                }

                result = _userStateService.DeleteWellState(GetAccessToken(Request), email, wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error deleting well state for {email}, wellId: {wellId}");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// DELETE /api/userstate/cleanupoldstates
        /// Cleanup specific user's state if not updated in X days
        /// Returns information about whether data was deleted
        /// Testing: ?email=test@example.com&daysOld=0.007 (10 minutes)
        /// Production: ?email=test@example.com&daysOld=30 (default)
        /// </summary>
        [HttpDelete]
        [Route(UserStateRouteConstants.CleanupOldStates)]
        public IActionResult CleanupUserStateIfOld([FromQuery] string email, [FromQuery] int daysOld = 30)
        {
            ResultObject<CleanupUserStateResponse> result;
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result = new ResultObject<CleanupUserStateResponse>();
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (daysOld < 0)
                {
                    result = new ResultObject<CleanupUserStateResponse>();
                    result.AddError("DaysOld must be a positive number");
                    return BadRequest(result);
                }

                result = _userStateService.CleanupUserStateIfOld(GetAccessToken(Request), email, daysOld);
                
                if (result.Success && result.Data != null)
                {
                    if (result.Data.Deleted)
                    {
                        _logger.LogInformation($"User state cleaned up successfully for {email} (older than {daysOld} days)");
                    }
                    else
                    {
                        _logger.LogInformation($"No cleanup needed for {email} - data is within {daysOld} days threshold or doesn't exist");
                    }
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CleanupUserStateResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error cleaning up user state for {email}");
            }
            return BadRequest(result);
        }
    }
}

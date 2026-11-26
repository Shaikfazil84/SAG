using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.UserState;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    /// <summary>
    /// UserState Controller - Handles user preference operations
    /// Route: /api/v1/UserState
    /// </summary>
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class UserStateController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSUserStateService _userStateService;

        public UserStateController(ILoggerFactory loggerFactory, IMxSUserStateService userStateService)
        {
            _logger = loggerFactory.CreateLogger<UserStateController>();
            _userStateService = userStateService;
        }

        /// <summary>
        /// GET /api/v1/UserState/GetUserState
        /// Get complete state for user (global + all wells)
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetUserState)]
        public IActionResult GetUserState([FromQuery] string email)
        {
            ResultObject<UserStateResponse> result = new ResultObject<UserStateResponse>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                result = _userStateService.GetUserStateAsync(email);

                if (result.Data == null)
                {
                    // Return empty structure with message
                    return Ok(new
                    {
                        message = "No saved state found - using defaults",
                        email = email,
                        globalSettings = "{}",
                        wellSettings = Array.Empty<object>(),
                        lastUpdated = DateTime.UtcNow
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<UserStateResponse>();
                var errorMsg = $"Error getting user state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// GET /api/v1/UserState/GetWellState
        /// Get state for specific well
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetWellState)]
        public IActionResult GetWellState([FromQuery] string email, [FromQuery] Guid wellId)
        {
            ResultObject<WellStateInfo> result = new ResultObject<WellStateInfo>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (wellId == Guid.Empty)
                {
                    result.AddError("WellId is required");
                    return BadRequest(result);
                }

                result = _userStateService.GetWellStateAsync(email, wellId);

                if (result.Data == null)
                {
                    // Return empty structure with message
                    return Ok(new
                    {
                        message = "No saved state found for this well - using defaults",
                        wellId = wellId,
                        settings = "{}",
                        lastUpdated = DateTime.UtcNow
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<WellStateInfo>();
                var errorMsg = $"Error getting well state for {email}, wellId: {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// GET /api/v1/UserState/GetWellsWithState
        /// Get list of wells that have saved state for this user (for dropdown)
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetWellsWithState)]
        public IActionResult GetWellsWithState([FromQuery] string email)
        {
            ResultObject<List<WellStateListItem>> result = new ResultObject<List<WellStateListItem>>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                result = _userStateService.GetWellsWithStateAsync(email);

                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<WellStateListItem>>();
                var errorMsg = $"Error getting wells with state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// POST /api/v1/UserState/SaveUserState
        /// Save state (global or well-specific based on request)
        /// </summary>
        [HttpPost]
        [Route(DataProviderRouteConstants.SaveUserState)]
        public IActionResult SaveUserState([FromBody] SaveUserStateRequest request)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                // Validate request
                if (string.IsNullOrEmpty(request.Email))
                {
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (string.IsNullOrEmpty(request.Settings))
                {
                    result.AddError("Settings JSON is required");
                    return BadRequest(result);
                }

                // Determine if saving global or well-specific state
                if (request.WellId.HasValue && request.WellId.Value != Guid.Empty)
                {
                    // Save well-specific state
                    result = _userStateService.SaveWellStateAsync(request.Email, request.WellId.Value, request.Settings);
                }
                else
                {
                    // Save global state
                    result = _userStateService.SaveGlobalStateAsync(request.Email, request.Settings);
                }

                if (result.Success)
                {
                    return Ok(new
                    {
                        message = "State saved successfully",
                        email = request.Email,
                        wellId = request.WellId,
                        timestamp = DateTime.UtcNow,
                        success = true
                    });
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error saving state for {request?.Email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// DELETE /api/v1/UserState/DeleteUserState
        /// Delete all state for user (CASCADE deletes all wells)
        /// </summary>
        [HttpDelete]
        [Route(DataProviderRouteConstants.DeleteUserState)]
        public IActionResult DeleteUserState([FromQuery] string email)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                result = _userStateService.DeleteUserStateAsync(email);

                if (result.Success)
                {
                    return Ok(new
                    {
                        message = "User state deleted successfully",
                        email = email,
                        success = true
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        message = "No state found for this user",
                        email = email,
                        success = false
                    });
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error deleting user state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// DELETE /api/v1/UserState/DeleteWellState
        /// Delete state for specific well
        /// </summary>
        [HttpDelete]
        [Route(DataProviderRouteConstants.DeleteWellState)]
        public IActionResult DeleteWellState([FromQuery] string email, [FromQuery] Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (wellId == Guid.Empty)
                {
                    result.AddError("WellId is required");
                    return BadRequest(result);
                }

                result = _userStateService.DeleteWellStateAsync(email, wellId);

                if (result.Success)
                {
                    return Ok(new
                    {
                        message = "Well state deleted successfully",
                        email = email,
                        wellId = wellId,
                        success = true
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        message = "No state found for this well",
                        email = email,
                        wellId = wellId,
                        success = false
                    });
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error deleting well state for {email}, wellId: {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// DELETE /api/v1/UserState/CleanupUserStateIfOld
        /// Cleanup specific user's state if not updated in X days
        /// Usage: DELETE /api/v1/UserState/CleanupUserStateIfOld?email=user@example.com&daysOld=30
        /// This only affects the specified user, not all users
        /// </summary>
        [HttpDelete]
        [Route(DataProviderRouteConstants.CleanupOldStates)]
        public IActionResult CleanupUserStateIfOld([FromQuery] string email, [FromQuery] int daysOld = 30)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                if (string.IsNullOrEmpty(email))
                {
                    result.AddError("Email is required");
                    return BadRequest(result);
                }

                if (daysOld < 0)
                {
                    result.AddError("DaysOld must be a positive number");
                    return BadRequest(result);
                }

                result = _userStateService.CleanupUserStateIfOldAsync(email, daysOld);

                if (result.Success && result.Data)
                {
                    return Ok(new
                    {
                        message = $"User state cleaned up successfully for {email}",
                        email = email,
                        daysOld = daysOld,
                        deleted = true,
                        success = true
                    });
                }
                else if (result.Success && !result.Data)
                {
                    return Ok(new
                    {
                        message = $"No cleanup needed - data for {email} is within {daysOld} days threshold or doesn't exist",
                        email = email,
                        daysOld = daysOld,
                        deleted = false,
                        success = true
                    });
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error cleaning up user state for {email}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }
    }
}


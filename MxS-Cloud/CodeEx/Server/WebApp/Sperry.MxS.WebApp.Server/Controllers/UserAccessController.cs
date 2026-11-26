using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Okta;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Route(UserAccessRouteConstants.BaseRoute)]
    public class UserAccessController : ControllerBase
    {
        private readonly IUserAccessService _userAccessService;
        private readonly ILogger _logger;

        public UserAccessController(IUserAccessService userAccessService, ILoggerFactory loggerFactory)
        {
            _userAccessService = userAccessService;
            _logger = loggerFactory.CreateLogger<UserAccessController>();
        }

        /// <summary>
        /// Submit an access request. This endpoint is NOT authorized because
        /// the user hasn't been assigned to the app yet (they can't get a token).
        /// Validates @halliburton.com domain server-side.
        /// </summary>
        [AllowAnonymous]
        [HttpPost]
        [Route(UserAccessRouteConstants.RequestAccess)]
        public async Task<IActionResult> RequestAccess([FromBody] AccessRequestPayload payload)
        {
            ResultObject result;
            try
            {
                result = await _userAccessService.SubmitAccessRequest(payload?.Email);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on RequestAccess");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Get all pending access requests. Admin only.
        /// </summary>
        [Authorize]
        [HttpGet]
        [Route(UserAccessRouteConstants.GetPendingRequests)]
        public IActionResult GetPendingRequests()
        {
            ResultObject<List<UserAccessRequest>> result;
            try
            {
                result = _userAccessService.GetPendingRequests();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<UserAccessRequest>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetPendingRequests");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Approve an access request — adds the user to the Okta internal group.
        /// </summary>
        [Authorize]
        [HttpPost]
        [Route(UserAccessRouteConstants.ApproveRequest)]
        public async Task<IActionResult> ApproveRequest([FromBody] ApproveRejectPayload payload)
        {
            ResultObject result;
            try
            {
                result = await _userAccessService.ApproveRequest(payload.RequestId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on ApproveRequest");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Reject/dismiss an access request.
        /// </summary>
        [Authorize]
        [HttpPost]
        [Route(UserAccessRouteConstants.RejectRequest)]
        public IActionResult RejectRequest([FromBody] ApproveRejectPayload payload)
        {
            ResultObject result;
            try
            {
                result = _userAccessService.RejectRequest(payload.RequestId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on RejectRequest");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Manually add an internal user to the Okta group.
        /// </summary>
        [Authorize]
        [HttpPost]
        [Route(UserAccessRouteConstants.AddInternalUser)]
        public async Task<IActionResult> AddInternalUser([FromBody] AccessRequestPayload payload)
        {
            ResultObject result;
            try
            {
                result = await _userAccessService.AddInternalUser(payload?.Email);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on AddInternalUser");
            }
            return BadRequest(result);
        }
    }
}

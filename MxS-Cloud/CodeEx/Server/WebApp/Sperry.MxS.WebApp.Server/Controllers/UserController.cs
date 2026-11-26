using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.WebApp.Common.Extensions;
using Sperry.MxS.WebApp.Common.Helpers;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(UserRouteConstants.BaseRoute)]
    public class UserController : ControllerBase
    {
        private readonly IMxSServerSecurityService _serverSecurityService;
        private ILogger _logger;
        public UserController(IMxSServerSecurityService serverSecurityService, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<UserController>();
            _serverSecurityService = serverSecurityService;
        }

        [HttpGet]
        [Route(UserRouteConstants.GetUserInfo)]
        public IActionResult Get()
        {
            var result = new ResultObject<MxSUser>();
            if (User.Identity.IsAuthenticated)
            {
                //TODO Sandeep
                //MxSUser user = this.User.Claims.GetUser(GetAccessToken(Request));
                MxSUser user = Request.HttpContext.GetMxSUser();
                result.Data = user;
                result.Success = true;
                return Ok(result);
            }
            else
            {
                result.Success = false;
                result.AddError("No Authenticated user");
                return BadRequest(result);
            }
        }

        [HttpGet]
        [Route(UserRouteConstants.GetAll3MWDUsers)]
        public IActionResult GetAll3MWDUsers()
        {
            ResultObject<List<AppUser>> result;
            try
            {
                result = _serverSecurityService.GetAll3MWDUsers(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<AppUser>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetAll3MWDUsers");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(UserRouteConstants.GetWellMappedFor3MWDUser)]
        public IActionResult GetWellMappedFor3MWDUser(Guid userId)
        {
            ResultObject<Guid> result;
            try
            {
                result = _serverSecurityService.GetWellMappedFor3MWDUser(GetAccessToken(Request), userId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetWellMappedFor3MWDUser");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(UserRouteConstants.GetUsersByActiveStatus)]
        public IActionResult GetUsersByActiveStatus(bool isActive, Guid wellId)
        {
            ResultObject<List<AppUser>> result;
            try
            {
                result = _serverSecurityService.GetUsersByActiveStatus(GetAccessToken(Request), isActive, wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<AppUser>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetUsersByActiveStatus");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(UserRouteConstants.UpdateUsersStatus)]
        public IActionResult UpdateUsersStatus([FromBody] List<Guid> userIds, bool isActive)
        {
            ResultObject<bool> result;
            try
            {
                result = _serverSecurityService.UpdateUsersStatus(GetAccessToken(Request), userIds, isActive);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting UpdateUsersStatus");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(UserRouteConstants.IsAdminUser)]
        public IActionResult IsAdminUser()
        {

            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _serverSecurityService.IsAdmin(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }

            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting IsAdminUser");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(UserRouteConstants.AddAdminUser)]
        public IActionResult AddAdminUser([FromBody] AdminUser adminUser)
        {
            ResultObject<bool> result;
            try
            {
                result = _serverSecurityService.AddAdminUser(GetAccessToken(Request), adminUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting AddAdminUser");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(UserRouteConstants.RemoveAdminUser)]
        public IActionResult RemoveAdminUser([FromBody] AdminUser adminUser)
        {
            ResultObject<bool> result;
            try
            {
                result = _serverSecurityService.RemoveAdminUser(GetAccessToken(Request), adminUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting RemoveAdminUser");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(UserRouteConstants.GetAllAdminUsers)]
        public IActionResult GetAllAdminUsers()
        {
            ResultObject<List<AdminUser>> result;
            try
            {
                result = _serverSecurityService.GetAllAdminUsers(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<AdminUser>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetAllAdminUsers");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(UserRouteConstants.GetAllMxSAuthUsers)]
        public IActionResult GetAllMxSAuthUsers()
        {
            ResultObject<List<MxSAuthUser>> result;
            try
            {
                result = _serverSecurityService.GetAllMxSAuthUsers(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<MxSAuthUser>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetAllMxSAuthUsers");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(UserRouteConstants.AddMxSAuthUser)]
        public IActionResult AddMxSAuthUser([FromBody] MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result;
            try
            {
                result = _serverSecurityService.AddMxSAuthUser(GetAccessToken(Request), mxsAuthUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on AddMxSAuthUser");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(UserRouteConstants.RemoveMxSAuthUser)]
        public IActionResult RemoveMxSAuthUser([FromBody] MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result;
            try
            {
                result = _serverSecurityService.RemoveMxSAuthUser(GetAccessToken(Request), mxsAuthUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on RemoveMxSAuthUser");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(UserRouteConstants.UpdateMxSAuthUser)]
        public IActionResult UpdateMxSAuthUser([FromBody] MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result;
            try
            {
                result = _serverSecurityService.UpdateMxSAuthUser(GetAccessToken(Request), mxsAuthUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on UpdateMxSAuthUser");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(UserRouteConstants.IsMxSAuthUser)]
        public IActionResult IsMxSAuthUser()
        {
            ResultObject<MxSAuthUser> result;
            try
            {
                result = _serverSecurityService.IsMxSAuthUser(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<MxSAuthUser>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on IsMxSAuthUser");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(UserRouteConstants.GetMxSAuthUsersByRole)]
        public IActionResult GetMxSAuthUsersByRole([FromQuery] string role)
        {
            ResultObject<List<MxSAuthUser>> result;
            try
            {
                if (Enum.TryParse<MxSAuthRole>(role, true, out MxSAuthRole authRole))
                {
                    result = _serverSecurityService.GetMxSAuthUsersByRole(GetAccessToken(Request), authRole);
                    if (result.Success)
                    {
                        return Ok(result);
                    }
                }
                else
                {
                    result = new ResultObject<List<MxSAuthUser>>();
                    result.AddError($"Invalid role: {role}. Valid roles are: {string.Join(", ", Enum.GetNames(typeof(MxSAuthRole)))}");
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<MxSAuthUser>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetMxSAuthUsersByRole");
            }
            return BadRequest(result);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
   // [Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class AppUserController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSAppUserService _appUserService;

        public AppUserController(ILoggerFactory loggerFactory, IMxSAppUserService appUserService)
        {
            _logger = loggerFactory.CreateLogger<AppUserController>();
            _appUserService = appUserService;
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAll3MWDUsers)]
        public IActionResult GetAll3MWDUsers()
        {
            ResultObject<List<AppUser>> result = new ResultObject<List<AppUser>>();
            try
            {
                result = _appUserService.GetAll3MWDUsers();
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
        [Route(DataProviderRouteConstants.GetWellMappedFor3MWDUser)]
        public IActionResult GetWellMappedFor3MWDUser([FromQuery] Guid userId)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _appUserService.GetWellMappedFor3MWDUser(userId);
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
        [Route(DataProviderRouteConstants.GetUsersByActiveStatus)]
        public IActionResult GetUsersByActiveStatus([FromQuery] bool isActive, [FromQuery] Guid wellId)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _appUserService.GetUsersByActiveStatus(Convert.ToBoolean(isActive), wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                string errorMsg = $"Error on GetHideAndUnHideUsers";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.UpdateUsersStatus)]
        public IActionResult UpdateUsersStatus([FromQuery] bool isActive, [FromBody] List<Guid> userIds)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _appUserService.UpdateUsersStatus(userIds, Convert.ToBoolean(isActive));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                string errorMsg = $"exception ManageHideAndUnHideUsersByIds ";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, errorMsg, ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAllAdminUsers)]
        public IActionResult GetAllAdminUsers()
        {
            ResultObject<List<AdminUser>> result = new ResultObject<List<AdminUser>>();
            try
            {
                result = _appUserService.GetAllAdminUsers();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<AdminUser>>();
                string errorMsg = $"Error on GetAllAdminUsers";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddAdminUser)]
        public IActionResult AddAdminUser([FromBody] AdminUser adminUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _appUserService.AddAdminUser(adminUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                string errorMsg = $"exception AddAdminUser ";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.RemoveAdminUser)]
        public IActionResult RemoveAdminUser([FromBody] AdminUser adminUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _appUserService.RemoveAdminUser(adminUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                string errorMsg = $"exception RemoveAdminUser ";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet(DataProviderRouteConstants.IsAdmin)]
        public IActionResult IsAdminUser([FromQuery] string Emailid)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _appUserService.IsAdmin(Emailid);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                string errorMsg = $"exception IsAdmin ";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAllMxSAuthUsers)]
        public IActionResult GetAllMxSAuthUsers()
        {
            ResultObject<List<MxSAuthUser>> result = new ResultObject<List<MxSAuthUser>>();
            try
            {
                result = _appUserService.GetAllMxSAuthUsers();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<MxSAuthUser>>();
                string errorMsg = $"Error on GetAllMxSAuthUsers";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddMxSAuthUser)]
        public IActionResult AddMxSAuthUser([FromBody] MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _appUserService.AddMxSAuthUser(mxsAuthUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                string errorMsg = $"exception AddMxSAuthUser ";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.RemoveMxSAuthUser)]
        public IActionResult RemoveMxSAuthUser([FromBody] MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _appUserService.RemoveMxSAuthUser(mxsAuthUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                string errorMsg = $"exception RemoveMxSAuthUser ";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.UpdateMxSAuthUser)]
        public IActionResult UpdateMxSAuthUser([FromBody] MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _appUserService.UpdateMxSAuthUser(mxsAuthUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                string errorMsg = $"exception UpdateMxSAuthUser ";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.IsMxSAuthUser)]
        public IActionResult IsMxSAuthUser([FromQuery] string email)
        {
            ResultObject<MxSAuthUser> result = new ResultObject<MxSAuthUser>();
            try
            {
                result = _appUserService.IsMxSAuthUser(email);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<MxSAuthUser>();
                string errorMsg = $"Error on IsMxSAuthUser";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetMxSAuthUsersByRole)]
        public IActionResult GetMxSAuthUsersByRole([FromQuery] string role)
        {
            ResultObject<List<MxSAuthUser>> result = new ResultObject<List<MxSAuthUser>>();
            try
            {
                if (Enum.TryParse<MxSAuthRole>(role, true, out MxSAuthRole authRole))
                {
                    result = _appUserService.GetMxSAuthUsersByRole(authRole);
                    if (result.Success)
                    {
                        return Ok(result);
                    }
                }
                else
                {
                    result.AddError($"Invalid role: {role}. Valid roles are: {string.Join(", ", Enum.GetNames(typeof(MxSAuthRole)))}");
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<MxSAuthUser>>();
                string errorMsg = $"Error on GetMxSAuthUsersByRole";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}

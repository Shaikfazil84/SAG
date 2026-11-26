using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.WebApp.Common.Extensions;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSServerSecurityService : IMxSServerSecurityService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MxSServerSecurityService(IMxSDataProviderCommunicator dataProviderCommunicator, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _dataProviderCommunicator = dataProviderCommunicator;
        }
        public ResultObject<bool> AddAdminUser(string accessToken, AdminUser adminUser)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.AddAdminUser}", adminUser, accessToken);
        }
        public ResultObject<List<AppUser>> GetAll3MWDUsers(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<AppUser>>($"{DataProviderRouteConstants.GetAll3MWDUsers}", accessToken);
        }
        public ResultObject<List<AdminUser>> GetAllAdminUsers(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<AdminUser>>($"{DataProviderRouteConstants.GetAllAdminUsers}", accessToken);
        }
        public ResultObject<List<AppUser>> GetUsersByActiveStatus(string accessToken, bool isActive, Guid wellId)
        {
            return _dataProviderCommunicator.GetServerResponse<List<AppUser>>($"{DataProviderRouteConstants.GetUsersByActiveStatus}?isActive={isActive}&wellId={wellId}", accessToken);
        }
        public ResultObject<Guid> GetWellMappedFor3MWDUser(string accessToken, Guid userId)
        {
            return _dataProviderCommunicator.GetServerResponse<Guid>($"{DataProviderRouteConstants.GetWellMappedFor3MWDUser}?userId={userId}", accessToken);
        }
        public ResultObject<bool> RemoveAdminUser(string accessToken, AdminUser adminUser)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.RemoveAdminUser}", adminUser, accessToken);
        }
        public ResultObject<bool> UpdateUsersStatus(string accessToken, List<Guid> userIds, bool isActive)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.UpdateUsersStatus}?IsActive={isActive}", userIds, accessToken);
        }
        public ResultObject<bool> IsAdmin(string accessToken)
        {
            string loggedInUserEmail = EnvironmentHelper.IsRigSite() ? _httpContextAccessor.HttpContext.GetMxSUser().Email : RequestInfoHelper.GetEmailFromToken(accessToken);
            return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.IsAdmin}?Emailid={loggedInUserEmail}", accessToken);
        }

        public ResultObject<bool> AddMxSAuthUser(string accessToken, MxSAuthUser mxsAuthUser)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.AddMxSAuthUser}", mxsAuthUser, accessToken);
        }

        public ResultObject<List<MxSAuthUser>> GetAllMxSAuthUsers(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<MxSAuthUser>>($"{DataProviderRouteConstants.GetAllMxSAuthUsers}", accessToken);
        }

        public ResultObject<bool> RemoveMxSAuthUser(string accessToken, MxSAuthUser mxsAuthUser)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.RemoveMxSAuthUser}", mxsAuthUser, accessToken);
        }

        public ResultObject<bool> UpdateMxSAuthUser(string accessToken, MxSAuthUser mxsAuthUser)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.UpdateMxSAuthUser}", mxsAuthUser, accessToken);
        }

        public ResultObject<MxSAuthUser> IsMxSAuthUser(string accessToken)
        {
            string loggedInUserEmail = EnvironmentHelper.IsRigSite() ? _httpContextAccessor.HttpContext.GetMxSUser().Email : RequestInfoHelper.GetEmailFromToken(accessToken);
            return _dataProviderCommunicator.GetServerResponse<MxSAuthUser>($"{DataProviderRouteConstants.IsMxSAuthUser}?email={loggedInUserEmail}", accessToken);
        }

        public ResultObject<List<MxSAuthUser>> GetMxSAuthUsersByRole(string accessToken, MxSAuthRole role)
        {
            return _dataProviderCommunicator.GetServerResponse<List<MxSAuthUser>>($"{DataProviderRouteConstants.GetMxSAuthUsersByRole}?role={role}", accessToken);
        }
    }
}

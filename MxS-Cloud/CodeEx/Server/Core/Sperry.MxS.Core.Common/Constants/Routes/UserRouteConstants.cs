using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class UserRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string GetUserInfo = "user/get";
        public const string GetAll3MWDUsers = "user/getall3mwdusers";
        public const string GetWellMappedFor3MWDUser = "user/getwellmappedfor3mwduser/{userId}";
        public const string GetUsersByActiveStatus = "user/getusers/{isActive}/{wellid}";
        public const string UpdateUsersStatus = "user/UpdateUsersStatus/users/{isActive}";
        public const string IsAdminUser = "adminusermanagement/isadmin";
        public const string AddAdminUser = "adminusermanagement/addadminuser";
        public const string RemoveAdminUser = "adminusermanagement/removeadminuser";
        public const string GetAllAdminUsers = "adminusermanagement/getalladminusers";
        public const string GetAllMxSAuthUsers = "mxsauthuserusermanagement/getallmxsauthusers";
        public const string AddMxSAuthUser = "mxsauthuserusermanagement/addmxsauthuser";
        public const string RemoveMxSAuthUser = "mxsauthuserusermanagement/removemxsauthuser";
        public const string UpdateMxSAuthUser = "mxsauthuserusermanagement/updatemxsauthuser";
        public const string IsMxSAuthUser = "mxsauthuserusermanagement/ismxsauthuser";
        public const string GetMxSAuthUsersByRole = "mxsauthuserusermanagement/getmxsauthusersbyRole";
    }
}

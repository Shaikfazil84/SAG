using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class UserStateRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        
        // User State Management Routes
        public const string GetUserState = "userstate/getuserstate";
        public const string GetWellState = "userstate/getwellstate";
        public const string GetWellsWithState = "userstate/getwellswithstate";
        public const string SaveUserState = "userstate/saveuserstate";
        public const string DeleteUserState = "userstate/deleteuserstate";
        public const string DeleteWellState = "userstate/deletewellstate";
        public const string CleanupOldStates = "userstate/cleanupoldstates";
    }
}

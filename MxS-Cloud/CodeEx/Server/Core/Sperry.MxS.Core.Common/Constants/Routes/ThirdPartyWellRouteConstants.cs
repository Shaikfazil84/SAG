using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class ThirdPartyWellRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string GetThirdPartyAllWellsForUser = "wells/getthirdpartyallwellsforuser";
        public const string GetThirdPartyWellForUser = "wells/getthirdpartywellforuser/{wellId}";
        public const string GetThirdPartyIfsResultForUser = "wells/getthirdpartyifsresult/{wellId}";
    }
}

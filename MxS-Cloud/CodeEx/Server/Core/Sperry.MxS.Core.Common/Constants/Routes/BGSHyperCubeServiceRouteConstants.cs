using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class BGSHyperCubeServiceRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string GetHyperCubeWebSites = "BgsHyperCube/GetHyperCubeWebSites/{showActiveOnly}";
        public const string AddHyperCubeWebSite = "BgsHyperCube/AddHyperCubeWebSite";
        public const string GetHyperCubePoints = "BgsHyperCube/GetHyperCubePoints/{HypercubeID}";
        public const string GetHyperCubePoint = "BgsHyperCube/GetHyperCubePoint/{HypercubeID}";
        public const string DeleteHyperCubeWebSite = "BgsHyperCube/DeleteHyperCubeWebSite/{hyperCubeId}";
    }
}

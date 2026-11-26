using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
      public static class BGSWaypointRouteConstants
      {
            public const string BaseRoute = RouteMapConstants.BaseRoute;
            public const string GetBGSWaypoints = "bgswaypoints/{bgssummaryid}";
            public const string GetBgsWaypointsSummaries = "bgswaypoints/summary";
            public const string AddBgsWaypointsSummary = "bgswaypoints/add";
            public const string GetWaypointsFileNamesFromWebsite = "bgswaypoints/GetWaypointsFileNamesFromWebsite";
            public const string GetWaypointsFromWebsite = "bgswaypoints/GetWaypointsFromWebsite";
      }
}

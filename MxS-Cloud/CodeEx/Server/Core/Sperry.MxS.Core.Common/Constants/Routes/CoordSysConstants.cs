using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class CoordSysRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute + @"/CoordSys";
        public const string AddMagneticModel = "AddMagneticModel";
        public const string GetMagneticModelsNames = "GetMagneticModelsNames";
        public const string CalculateMagValues = "CalculateMagValues";
        public const string CalculateMFMValues = "CalculateMFMValues";
        public const string GetZoneData = "GetZoneData/{zoneId}";
        public const string GetCoordinates = "GetCoordinates";
        public const string CalculateGridConvergence = "CalculateGridConvergence";
    }
}

using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSCoordSysService
    {
        ResultObject<bool> AddMagneticModel(MagneticModel magneticModel);

        ResultObject<Dictionary<string, string>> GetMagneticModelsInfo();

        ResultObject<CalcMagValues> CalculateMagValues(CalcMagValues magValues);

        ResultObject<GridCoordSystem> GetZoneData(string zoneId);

        ResultObject<Coordinates> GetCoordinates(Coordinates coordinates);

        ResultObject<Waypoint> CalculateMFMValues(string accessToken, Waypoint waypoint);

        ResultObject<Coordinate2D> CalculateMapCoordinates(BasicCoordInput basicCoordInput);

        ResultObject<CalcMagValues> CalculateMagneticParameters(AdvancedCoordInput advancedCoordInput);

        ResultObject<Waypoint> CalculateGridConvergence(string accessToken, Waypoint waypoint);
    }
}

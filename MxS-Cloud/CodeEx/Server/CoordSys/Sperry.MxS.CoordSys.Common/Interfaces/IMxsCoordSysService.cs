using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Models.Results;
using System.Security.Policy;

namespace Sperry.MxS.CoordSys.Common.Interfaces
{
    public interface IMxsCoordSysService
    {
        CoordResults CalculateCoordinateParameters(BasicCoordInput para);
        
        ResultObject<GridCoordSystem> GetCoordSysString(string zoneId);

        ResultObject<Coordinates> GetCoordinates(Coordinates coordinates);

        ResultObject<CalcMagValues> CalculateMagValues(CalcMagValues magValues);

        ResultObject<Waypoint> CalculateMFMValues(string accessToken, Waypoint waypoint);

        ResultObject<Coordinate2D> CalculateMapCoordinates(BasicCoordInput basicCoordInput);

        ResultObject<CalcMagValues> CalculateMagneticParameters(AdvancedCoordInput advancedCoordInput);

        ResultObject<Waypoint> CalculateGridConvergence(string accessToken, Waypoint waypoint);

    }
}

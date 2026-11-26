using DocumentFormat.OpenXml.Office2010.Excel;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSCoordSysService : IMxSCoordSysService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IMxSCoordSysCommunicator _coordSysCommunicator;

        public MxSCoordSysService(IMxSDataProviderCommunicator mxSDataProviderServiceBase, IMxSCoordSysCommunicator mxSCoordSysCommunicator)
        {
            _dataProviderCommunicator = mxSDataProviderServiceBase;
            _coordSysCommunicator = mxSCoordSysCommunicator;
        }
        public ResultObject<bool> AddMagneticModel(MagneticModel magneticModel)
        {
            return _coordSysCommunicator.PostToServer<bool>($"CoordSys/AddMagneticModel", magneticModel);
        }

        public ResultObject<CalcMagValues> CalculateMagneticParameters(AdvancedCoordInput advancedCoordInput)
        {
            return _coordSysCommunicator.PostToServer<CalcMagValues>($"CoordSys/CalculateMagneticParameters", advancedCoordInput);
        }

        public ResultObject<CalcMagValues> CalculateMagValues(CalcMagValues magValues)
        {
            return _coordSysCommunicator.PostToServer<CalcMagValues>($"CoordSys/CalculateMagValues", magValues);
        }

        public ResultObject<Coordinate2D> CalculateMapCoordinates(BasicCoordInput basicCoordInput)
        {
            return _coordSysCommunicator.PostToServer<Coordinate2D>($"CoordSys/GetCoordinate2D", basicCoordInput);
        }

        public ResultObject<Waypoint> CalculateMFMValues(string accessToken, Waypoint waypoint)
        {
            return _coordSysCommunicator.PostToServer<Waypoint>($"CoordSys/CalculateMFMValues", waypoint);
        }

        public ResultObject<Waypoint> CalculateGridConvergence(string accessToken, Waypoint waypoint)
        {
            return _coordSysCommunicator.PostToServer<Waypoint>($"CoordSys/CalculateGridConvergence", waypoint);
        }
        public ResultObject<Coordinates> GetCoordinates(Coordinates coordinates)
        {
            return _coordSysCommunicator.PostToServer<Coordinates>($"CoordSys/getCoordinates", coordinates);
        }

        public ResultObject<Dictionary<string, string>> GetMagneticModelsInfo()
        {
            return _dataProviderCommunicator.GetServerResponse<Dictionary<string, string>>($"{DataProviderRouteConstants.GetMagneticModelsInfo}");
        }

        public ResultObject<GridCoordSystem> GetZoneData(string zoneId)
        {
            return _coordSysCommunicator.GetServerResponse<GridCoordSystem>($"CoordSys/GetZoneData?zoneId={zoneId}");
        }
    }
}

using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Interfaces.Services
{
    public interface IMxSCoordService
    {
        MagCoordResults CalculateMagneticParameters(AdvancedCoordInput para);

        CoordResults CalculateCoordinateParameters(BasicCoordInput para);

        Coordinate2D CalculateMapCoordinates(BasicCoordInput para);

        Coordinate2D CalculateGeographicCoordinatesFromWgs84(BasicCoordInput para);

        Coordinate2D CalculateGeographicCoordinates(BasicCoordInput para);

        Coordinate2D ConvertGeographicCoordinates(AdvancedCoordInput para);

        Coordinate2D CalculateMapCoordinatesFromWgs84(BasicCoordInput para);

        Coordinate2D CalculateWgsCoordinates(BasicCoordInput para);

        //string GetCoordSystemID(int gridId, int ellipsoidId, double centerMeridian, int zoneKey, bool hemisphereSouthern);
        
        double CalculateScaleFactor(BasicCoordInput para);
        
        double CalculateGridConvergence(BasicCoordInput para);
        
        //int GetEpsgCode(string sCoordSys);
        
        string VerifyCentralMeridian(int systemid, double centralMeridian);
        
        //string GetUserDefinedCoordSys(int ellipsoidId, double centerMeridian);
        
        //bool AddNewMagneticModel(MagneticModel model);
        
        //MagneticModel GetMageticModel(string id);
        
        //List<MagneticModel> GetMagneticModels();
        
        //bool ImportMagneticModel(string fileFullName, string newName, string newDescription, bool bkupExisting);
        
        //bool DeleteMagneticModel(string modelID);
        
        //bool UpdateMagneticModel(MagneticModel model);
        
        //MagneticModel ParseMagneticModelFile(string fileFullName, string newName, string newDescription);
        
        //SortedDictionary<int, string> GetZones(int ellipsoidId);
        
        //SortedDictionary<int, string> GetEllipsoids(int systemId);
        
        //SortedDictionary<int, string> GetGeographicProjectSystem();
        
        //string GetZoneID(int zoneKey);
        
        double ParseGeographicLongitude(string longitude, bool isDecimal);
        
        double ParseGeographicLatitude(string latitude, bool isDecimal);
        
        string ToGeoLongitudeString(double longitude, bool isInDecimal);
        
        string ToGeoLatitudeString(double latitude);
        
        string ToGeoLongitudeString(double longitude);
        
        string GetCoordSysPath();
        
        double Mod360(double dValue);
        
        string ToGeoLatitudeString(double latitude, bool isInDecimal);

    }
}

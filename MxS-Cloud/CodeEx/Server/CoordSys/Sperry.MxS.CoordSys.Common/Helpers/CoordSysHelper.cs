using CoordSys;
using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.Infrastructure.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Helpers
{
    public class CoordSysHelper
    {
        public static MagCoordResults CalculateMagneticParameters(AdvancedCoordInput para)
        {
            try
            {
                var coordSysPath = GetCoordSysPath();
                var moCoordSys = new clsMagCalc(coordSysPath);
                moCoordSys.CoordSysPath = coordSysPath;//GetCoordSysPath();
                moCoordSys.CoordSys = para.CoordSys;
                moCoordSys.MagModel = para.MagModel;
                moCoordSys.MagDate = para.Date;
                moCoordSys.MslTvd = para.Tvd;
                //moCoordSys.MapLat = para.Lat;
                //moCoordSys.MapDep = para.Lng;
                moCoordSys.MapLat = para.North;
                moCoordSys.MapDep = para.East;
                moCoordSys.GeoLat = para.Lat;
                moCoordSys.GeoLng = para.Lng;
                moCoordSys.CalculateMagneticParameters();
                var mr = new MagCoordResults(ExtendHelper.Radian2Degree((double)moCoordSys.GridConvergence),
                    ExtendHelper.Radian2Degree((double)moCoordSys.MagDip), ExtendHelper.Radian2Degree((double)moCoordSys.MagDeclination),
                    moCoordSys.MagFieldStrength);
                return mr;
            }
            catch (Exception ex)
            {
                var s = ex.Message;
            }
            return new MagCoordResults();
        }
        public static string GetCoordSysPath()
        {
            // [CommonAppDataFolder]Halliburton\MaxSurvey\MagUTMForWindows
            // Don't need the ability to put the MXS data in some other location than ProgramData
            var result = "MagUTMForWindows\\";
            //if (!Directory.Exists(result))
            //{
            //    Console.WriteLine("Created Halliburton");
            //    Directory.CreateDirectory(result);
            //}
            //result = Path.Combine(result, "MaxSurvey\\");
            //if (!Directory.Exists(result))
            //{
            //    Console.WriteLine("Created MaxSurvey");
            //    Directory.CreateDirectory(result);
            //}
            //result = Path.Combine(result, "MagUTMForWindows\\");
            //if (!Directory.Exists(result))
            //{
            //    Console.WriteLine("Created MagUTMForWindows");
            //    Directory.CreateDirectory(result);
            //}
            return result;

            //string common = Environment.GetFolderPath(System.Environment.SpecialFolder.CommonApplicationData);
            //string envPath = Environment.GetEnvironmentVariable("PATH");
            //string[] paths = envPath.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries); 
            //string coordDataPath = common + "\\Halliburton\\MaxSurvey\\MagUTMForWindows\\";
            //if (!System.IO.Directory.Exists(coordDataPath) || GetFileCount(coordDataPath) < 10)
            //{
            //    DirectoryCopy("C:\\INSITE\\Programs\\MagUTMForWindows\\", coordDataPath, true);                
            //}
            //return coordDataPath;
        }
        public static string ToGeoLongitudeString(double longitude, bool isInDecimal)
        {
            if (double.IsInfinity(longitude) || double.IsNaN(longitude) || longitude < -180 || longitude > 360)
                return string.Empty;
            if (longitude > 180)
            {
                longitude -= 360;
            }
            return (isInDecimal ? Math.Abs(longitude).ToString("##0.00000000") + " " : ToDegMinSec(longitude)) + (Math.Sign(longitude) < 0 ? "W" : "E");
        }
        public static string ToGeoLatitudeString(double latitude, bool isInDecimal)
        {
            if (double.IsInfinity(latitude) || double.IsNaN(latitude))
                return string.Empty;
            if (Math.Abs(latitude) > 90)
            {
                latitude = 0;
            }
            return (isInDecimal ? Math.Abs(latitude).ToString("##0.00000000") + " " : ToDegMinSec(latitude)) + (Math.Sign(latitude) < 0 ? "S" : "N");
        }

        private static string ToDegMinSec(double value)
        {
            return ToDegMinSec(value, 4);
        }
        private static string ToDegMinSec(double value, int digits)
        {
            var s = value * 3600;
            var abs = Math.Abs(s);
            var ns = (int)Math.Round(abs, digits);
            var fr = abs - ns;
            var d = ns / 3600;
            var m = ns % 3600 / 60;
            var se = ns % 60;
            return String.Format("{0:#0}° {1:#0}\' {2:#0}{3:.0000}\" ", d, m, se, fr);
        }
    }
}

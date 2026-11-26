using Sperry.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Models
{
    public class StbVarInfo
    {
        public string GaugeVar { get; set; }
        public string DistVar { get; set; }
        public string BladesVar { get; set; }
        public string LengthVar { get; set; }

        public StbVarInfo(string g, string d, string b, string l = "")
        {
            GaugeVar = g;
            DistVar = d;
            BladesVar = b;
            LengthVar = l;
        }
    }

    public class GeoUtils
    {
        public const double LOW_DENSITY = 0.05;
        public const double HIGH_DENSITY = 1.5;

        public static double GetWeight(DSComponent comp)
        {
            Object obj = comp.Parameters["Weight"].Base;
            if (obj != null)
                return Convert.ToDouble(obj);
            return 0;
        }

        public static double GetDensity(double od, double id, double weight)
        {
            var density = weight / (12 * 12 * 3 * Math.PI * (od * od - id * id));
            if (density < LOW_DENSITY || density > HIGH_DENSITY)
            {
                density = 0.284;
            }
            return density;
        }

        public static double GetSteelEbstress(DSComponent comp, bool nonMagnetic)
        {
            double steel_ebstress = 0;

            // add endurance bending stress -- add by xiaobin song, 05/31/2009
            Object obj = comp.Parameters["E_B_Stress"].Base;
            if (obj != null)
            {
                if (Convert.ToDouble(obj) != 0)
                {
                    steel_ebstress = Convert.ToDouble(obj);
                }
                else
                {
                    if (nonMagnetic)
                        steel_ebstress = 4320028;
                    else
                        steel_ebstress = 5760037;
                }
            }
            else
            {
                if (nonMagnetic)
                    steel_ebstress = 4320028;
                else
                    steel_ebstress = 5760037;
            }

            return steel_ebstress;
        }

        public static double GetDisfrmbtm(DSComponent comp, double length)
        {
            double distfrmbtm = 0;

            try
            {
                Object obj = comp.Parameters["Dist From Btm"].Base;
                if (obj != null) distfrmbtm = (double)obj;

                if (distfrmbtm > length)
                {
                    //_output.DataIncorrectError += comp.Name + " has incorrect data of distance from bottom.\n";
                }

                if (distfrmbtm <= 0.0)
                {
                    distfrmbtm = length / 2;
                }
            }
            catch
            {

            }

            return distfrmbtm;
        }

        public static List<StbVarInfo> GetStabilizerParameters(string compClass, string compCategory, object gauge)
        {
            var szModClassLookUp = compClass;
            var stbDefs = UtilsGeometry.GetStabilizerTypes(compClass, compCategory, gauge, out szModClassLookUp);

            List<StbVarInfo> stabTypes = new List<StbVarInfo>();
            foreach (var csNames in stbDefs)
            {
                stabTypes.Add(new StbVarInfo(csNames[0], csNames[1], csNames[2], csNames[4]));
            }

            return stabTypes;
        }
    }
}

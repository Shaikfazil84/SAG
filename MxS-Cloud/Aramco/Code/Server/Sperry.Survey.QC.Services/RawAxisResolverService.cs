using Sperry.Survey.QC.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public class RawAxisResolverService : IRawAxisResolverService
    {
        public double[] AutoRawFormat(double Inc, double Azi, double HSG, double Bt, double Dip, double A1, double A2, double A3, double M1, double M2, double M3)
        {
            double[] Raw = new double[6];
            double[] Gs = new double[3];
            double[] Bs = new double[3];
            double[] Gxc;
            double[] Gyc;
            double[] Gzc;
            double[] Bxc;
            double[] Byc;
            double[] Bzc;
            double Bv;
            double Bh;

            // Create Gs and Bs Array
            Gs[0] = A1;
            Gs[1] = A2;
            Gs[2] = A3;
            Bs[0] = M1;
            Bs[1] = M2;
            Bs[2] = M3;

            // Magentic Horizontal and Vertical Fields. Needs for Calculating Magnetics
            Bh = Bt * Math.Cos(Rad(Dip));
            Bv = Bt * Math.Sin(Rad(Dip));

            // Finds Nominal Raw Values, Conversion, and Postion
            Gxc = FindVal(-Math.Sin(Rad(Inc)) * Math.Cos(Rad(HSG)), Gs);
            Gyc = FindVal(Math.Sin(Rad(Inc)) * Math.Sin(Rad(HSG)), Gs);
            Gzc = FindVal(Math.Cos(Rad(Inc)), Gs);
            Bxc = FindVal(Bh * (Math.Cos(Rad(HSG)) * Math.Cos(Rad(Inc)) * Math.Cos(Rad(Azi)) - Math.Sin(Rad(HSG)) * Math.Sin(Rad(Azi))) - Bv * Math.Cos(Rad(HSG)) * Math.Sin(Rad(Inc)), Bs);
            Byc = FindVal(-Bh * (Math.Sin(Rad(HSG)) * Math.Cos(Rad(Inc)) * Math.Cos(Rad(Azi)) + Math.Cos(Rad(HSG)) * Math.Sin(Rad(Azi))) + Bv * Math.Sin(Rad(HSG)) * Math.Sin(Rad(Inc)), Bs);
            Bzc = FindVal(Bh * Math.Sin(Rad(Inc)) * Math.Cos(Rad(Azi)) + Bv * Math.Cos(Rad(Inc)), Bs);

            // Returns Sperry Format
            Raw[0] = Gxc[1];
            Raw[1] = Gyc[1];
            Raw[2] = Gzc[1];
            Raw[3] = Bxc[1];
            Raw[4] = Byc[1];
            Raw[5] = Bzc[1];

            return Raw;
        }


        private double[] FindVal(double nominalNum, double[] n) // Returns an array with Nominal Raw Value, Converted Raw Value, and Conversion
        {
            double[] RawVal = new double[3];
            double min;
            int counter;

            min = 100000;   // Start with high minimum difference value
            counter = 0;    // Position Counter
            RawVal[0] = nominalNum;   // Nominal Raw Value
            foreach (var num in n)   // Cycle through the possible values
            {
                counter = counter + 1;
                if (Math.Abs(Math.Abs(nominalNum) - Math.Abs(num)) < Math.Abs(min))
                {
                    min = Math.Abs(Math.Abs(nominalNum) - Math.Abs(num));
                    if ((nominalNum > 0 & num > 0) | (nominalNum < 0 & num < 0))
                    {
                        RawVal[1] = num;
                        RawVal[2] = counter;   // Records Raw Postion
                    }
                    else
                    {
                        RawVal[1] = -num;
                        RawVal[2] = -counter;  // Records Raw Postion
                    }
                }
            }
            return RawVal;
        }


        private double Rad(double n)
        {
            return n * 0.017453292519943; // Converts from Degrees to Radians
        }
    }
}

using MathNet.Numerics.Distributions;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Utilities
{
    public static class CalcHelper
    {
        public static double[,] CalcSineCurve(double[,] dData)
        {
            // Nathan: this calculation came from MaxSurvey 3.0.
            double[,] dSineCurve = new double[25, 2];

            //----- calculates the sine curve for a serias of points
            int nElement;
            int nElements;
            int nCount = 0;

            double dSumYVals;
            double dAveYVals;
            double dSin;
            double dCos;
            double dSumSin2 = 0;
            double dSumCos2 = 0;
            double dSumSinCos = 0;
            double dSumGtSin = 0;
            double dSumGtCos = 0;

            double dTemp0;
            double dTemp11;
            double dTemp12;
            double dTemp21;
            double dTemp22;

            double dTemp41;
            double dTemp42;

            double dACalc;
            double dBCalc;

            nElement = 0;
            //nElements = dData.Length - 1;
            nElements = dData.Length / 2; //Lalit--> Calculate array size in case of multi column
            double[,] dTemp = new double[nElements + 1, 5];

            dSumYVals = 0;
            double dValue = 0.0;

            for (nElement = 0; nElement <= nElements - 1; nElement++)
            {
                //if (dData[nElement, 1] != 0)

                dValue = (double)dData.GetValue(nElement, 1);
                if (dValue != 0.0)
                {
                    nCount++;
                    dSumYVals += dValue; // dData[nElement, 1];
                }
            }

            dAveYVals = dSumYVals / nCount;

            //----- calculate the sine curve
            for (nElement = 0; nElement <= nElements - 1; nElement++)
            {
                if (dData[nElement, 1] != 0)
                {
                    dSin = System.Math.Sin(dData[nElement, 0]);
                    dCos = System.Math.Cos(dData[nElement, 0]);

                    dTemp[nElement, 0] = Math.Pow(dSin, 2);
                    dTemp[nElement, 1] = Math.Pow(dCos, 2);

                    dTemp[nElement, 2] = dSin * dCos;

                    dTemp[nElement, 3] = (dData[nElement, 1] - dAveYVals) * dSin;
                    dTemp[nElement, 4] = (dData[nElement, 1] - dAveYVals) * dCos;

                    dSumSin2 = dSumSin2 + dTemp[nElement, 0];
                    dSumCos2 = dSumCos2 + dTemp[nElement, 1];
                    dSumSinCos = dSumSinCos + dTemp[nElement, 2];
                    dSumGtSin = dSumGtSin + dTemp[nElement, 3];
                    dSumGtCos = dSumGtCos + dTemp[nElement, 4];
                }
            }

            dTemp0 = dSumSin2 * dSumCos2 - Math.Pow(dSumSinCos, 2);
            dTemp11 = dSumCos2 / dTemp0;
            dTemp12 = -dSumSinCos / dTemp0;
            dTemp21 = -dSumSinCos / dTemp0;
            dTemp22 = dSumSin2 / dTemp0;

            dTemp41 = dTemp11 * dSumGtSin + dTemp12 * dSumGtCos;
            dTemp42 = dTemp21 * dSumGtSin + dTemp22 * dSumGtCos;

            dACalc = System.Math.Sqrt(Math.Pow(dTemp41, 2) + Math.Pow(dTemp42, 2));
            dBCalc = System.Math.Atan2(dTemp42, dTemp41);

            for (nElement = 0; nElement <= 24; nElement++)
            {
                double degree = nElement * 15;
                dSineCurve[nElement, 0] = degree.Degree2Radian();
                dSineCurve[nElement, 1] = dACalc * System.Math.Sin(dSineCurve[nElement, 0] + dBCalc) + dAveYVals;
            }

            return dSineCurve;
        }

        public static double CalculateTotalCorrection(double source, double declination, double gridConvergence,
            MxSNorthReference northReference)
        {
            return
                (source + TotalCorrectionHelper.CalculateTotalCorrection(declination, gridConvergence, northReference))
                .Limit360();
        }

        public static bool BitGet(int flag, int bit)
        {
            return System.Convert.ToBoolean(flag & (1 << bit));
        }

        public static double GetCertainityValueFromSigmaValue(double sigma)
        {
            try
            {
                if (sigma > 4.0)
                {
                    return 99.99;
                }
                else
                {
                    var chive = new ChiSquared(1); // 1 degree of freedom
                    return Math.Round((chive.CumulativeDistribution(Math.Pow(sigma, 2)) * 100), 2);
                }
            }
            catch
            {
            }
            return 0.0;
        }
    }
}

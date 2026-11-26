using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Models.DynamicQC;
using System;

namespace Sperry.MxS.Processor.Services.Processing
{
    public class DynamicQCProcessingService
    {
        private const double defaultSinI = 0.0523;
    /*    public const double NomDipMax = 89.0f;
        public const double Constants.KValue = 0.0001;
        public const double SinIMax = 0.0523;*/

        /// <summary>
        /// Calculate all Dynamic QC Limit values - Master method
        /// </summary>       
        public DynamicQCOutput CalculateDynamicQCLimits(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters)
        {
            if (Math.Abs(survey.NomDip) > MxSConstant.NomDipMax)
            {
                return null;
            }

            var ben = survey.NomBt * Math.Cos(Conversions.DiameterToRadians(survey.NomDip));
            var azM = survey.SolAzm.Value - GetTotalDeclination(survey, parameters);
            var sinI = Math.Sin(Conversions.DiameterToRadians(survey.SolInc.Value));
            var cosI = Math.Cos(Conversions.DiameterToRadians(survey.SolInc.Value));
            var sinA = Math.Sin(Conversions.DiameterToRadians(azM));
            var cosA = Math.Cos(Conversions.DiameterToRadians(azM));
            var sinD = Math.Sin(Conversions.DiameterToRadians(survey.NomDip));
            var cosD = Math.Cos(Conversions.DiameterToRadians(survey.NomDip));
            var sIsA = sinI * sinA;
            var p = cosD * sinI * cosA + sinD * cosI;
            var q = cosD * cosI - sinD * sinI * cosA;
            var decErr = Math.Sqrt(Math.Pow(parameters.DBH / ben, 2) + Math.Pow(parameters.DEC, 2));

            var dBtRSS = 0.0;
            var dDipRSS = 0.0;
            var dAZRSS = 0.0;
            var dBtDipRSS = 0.0;

            if (parameters.AziType.Equals(MxSAzimuthTypeEnum.LongCollar))
            {
                dBtRSS = CalculateLongCollarBtLimit(survey, parameters, ben, sinI, sinA, cosD, sIsA, p, q, decErr);
                dDipRSS = CalculateLongCollarDipLimit(survey, parameters, ben, sinI, sinA, cosD, sIsA, p, q, decErr);
                dBtDipRSS = CalculateBtDipLimit(dBtRSS, dDipRSS, survey.NomBt);
                dAZRSS = CalculateLongCollarAzLimit(survey, parameters, ben, sinI, sinA, cosD, sIsA, p, q, decErr);
            }
            else
            {
                dBtRSS = CalculateShortCollarBtLimit(survey, parameters, ben, sinI, cosI, sinA, cosD, sIsA, p, q, decErr);
                dDipRSS = CalculateShortCollarDipLimit(survey, parameters, ben, sinI, cosI, sinA, cosD, sIsA, p, q, decErr);
                dBtDipRSS = CalculateBtDipLimit(dBtRSS, dDipRSS, survey.NomBt);
                dAZRSS = CalculateShortCollarAzLimit(survey, parameters, ben, sinI, cosI, sinA, cosD, sIsA, p, q, decErr);
            }

            return new DynamicQCOutput()
            {
                DipRssDynamicLimit = dDipRSS,
                BtRssDynamicLimit = dBtRSS,
                AzRssDynamicLimit = dAZRSS,
                BtDipRssDynamicLimit = dBtDipRSS
            };
        }

        private double GetTotalDeclination(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters)
        {
            if (parameters.NorthReference == MxSNorthReference.Magnetic)
            {
                return 0.0;
            }
            if (parameters.NorthReference == MxSNorthReference.True)
            {
                return survey.NomDeclination;
            }
            if (parameters.NorthReference == MxSNorthReference.Grid)
            {
                return survey.NomDeclination - survey.NomGrid;
            }
            return 0.0;
        }

        /// <summary>
        /// Converts Infinity value to 0
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public double ConvertInfinty(double input)
        {
            return (double.IsInfinity(input) || double.IsNaN(input)) ? 0 : input;
        }

        /// <summary>
        /// Calculate BtDip for Longcollar and Short collar
        /// </summary>
        /// <returns></returns>
        private double CalculateBtDipLimit(double bTotal, double dip, double nomBt)
        {
            var btDipRss = ConvertInfinty(Math.Sqrt(Math.Pow(bTotal, 2) + Math.Pow(dip * Conversions.DiameterToRadians(nomBt), 2)));
            return btDipRss;
        }

        /// <summary>
        /// Calculate Long collar Bt limit
        /// </summary>       
        private double CalculateLongCollarBtLimit(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters, double ben, double sinI, double sinA, double cosD, double sIsA, double P, double Q, double decErr)
        {
            var dB_B = parameters.DBxyz;
            var dB_G = 0.0;
            var dB_Sxy = ConvertInfinty(survey.NomBt * (1 - P * P) * parameters.Sxy / 100.0);
            var dB_dBz = ConvertInfinty(P * parameters.DBzMod);
            var dB_dBe = parameters.DBe;
            var dB_dDipe = 0.0;

            return ConvertInfinty(parameters.Sigma * Math.Sqrt(Math.Pow(dB_B, 2) + Math.Pow(dB_G, 2) + Math.Pow(dB_Sxy, 2) + Math.Pow(dB_dBz, 2) + Math.Pow(dB_dBe, 2) + Math.Pow(dB_dDipe, 2) + Math.Pow(parameters.DBNoise, 2)));
        }

        /// <summary>
        /// Calculate Longal collar Dip Limit
        /// </summary>       
        private double CalculateLongCollarDipLimit(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters, double ben, double sinI, double sinA, double cosD, double sIsA, double P, double Q, double decErr)
        {
            var dDip_B = ConvertInfinty(Conversions.RadiansToDiameter(parameters.DBxyz / survey.NomBt));
            var dDip_G = ConvertInfinty(Conversions.RadiansToDiameter(parameters.DGxyz));
            var dDip_Sxy = ConvertInfinty(Conversions.RadiansToDiameter(-P * Q * parameters.Sxy / 100.0));
            var dDip_dBz = ConvertInfinty(Conversions.RadiansToDiameter(Q / survey.NomBt) * parameters.DBzMod);
            var dDip_dBe = 0.0;
            var dDip_dDipe = parameters.DDipe;

            return ConvertInfinty(parameters.Sigma * Math.Sqrt(Math.Pow(dDip_B, 2) + Math.Pow(dDip_G, 2) + Math.Pow(dDip_Sxy, 2) + Math.Pow(dDip_dBz, 2) + Math.Pow(dDip_dBe, 2) + Math.Pow(dDip_dDipe, 2) + Math.Pow(parameters.DDipNoise, 2)));
        }

        /// <summary>
        /// Calculate Longal collar Az Limit
        /// </summary>        
        private double CalculateLongCollarAzLimit(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters, double ben, double sinI, double sinA, double cosD, double sIsA, double P, double Q, double decErr)
        {
            var dAZ_B = ConvertInfinty(Conversions.RadiansToDiameter(parameters.DBxyz / ben));
            if (sinI < defaultSinI)
            {
                sinI = defaultSinI;
            }

            var temp1 = ConvertInfinty(Q / (cosD * sinI));
            var temp2 = ConvertInfinty(Math.Tan(Conversions.DiameterToRadians(survey.NomDip)) * sinA);
            var dAZ_G = ConvertInfinty(Conversions.RadiansToDiameter(Math.Sqrt(Math.Pow(temp1, 2) + Math.Pow(temp2, 2)) * parameters.DGxyz));
            var dAZ_Sxy = ConvertInfinty(Conversions.RadiansToDiameter(P * sIsA / cosD * parameters.Sxy / 100));
            var dAZ_dBz = ConvertInfinty(Conversions.RadiansToDiameter(-sIsA / ben * parameters.DBzMod));
            var dAZ_dBe = 0.0;
            var dAZ_dDipe = 0.0;
            var dAZ_dDecle = decErr;

            return ConvertInfinty(parameters.Sigma * Math.Sqrt(ConvertInfinty(Math.Pow(dAZ_B, 2)) + ConvertInfinty(Math.Pow(dAZ_G, 2)) + ConvertInfinty(Math.Pow(dAZ_Sxy, 2)) + ConvertInfinty(Math.Pow(dAZ_dBz, 2)) + ConvertInfinty(Math.Pow(dAZ_dBe, 2)) + ConvertInfinty(Math.Pow(dAZ_dDipe, 2)) + ConvertInfinty(Math.Pow(dAZ_dDecle, 2))));
        }

        /// <summary>
        /// Calculate Short collar Bt Limit
        /// </summary>       
        private double CalculateShortCollarBtLimit(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters, double ben, double sinI, double cosI, double sinA, double cosD, double sIsA, double P, double Q, double decErr)
        {
            var k = ConvertInfinty(1 - Math.Pow(sIsA, 2));
            k = k < MxSConstant.KValue ? MxSConstant.KValue : k;
            var sqrK = ConvertInfinty(Math.Sqrt(k));

            var dB_B = ConvertInfinty(Q / sqrK * parameters.DBxyz);
            var dB_G = ConvertInfinty(survey.NomBt * P * Q / k * parameters.DGxyz);
            var dB_Sxy = ConvertInfinty(survey.NomBt * (1 - P * P / k) * parameters.Sxy / 100.0);
            var dB_dBz = 0.0;
            var dB_dDipe = ConvertInfinty(Conversions.DiameterToRadians(survey.NomBt * P * Q / k) * parameters.DDipe);
            var dB_dBe = ConvertInfinty((P * P / k - 1) * parameters.DBe);
            return ConvertInfinty(parameters.Sigma * Math.Sqrt(Math.Pow(dB_B, 2) + Math.Pow(dB_G, 2) + Math.Pow(dB_Sxy, 2) + Math.Pow(dB_dBz, 2) + Math.Pow(dB_dBe, 2) + Math.Pow(dB_dDipe, 2) + Math.Pow(parameters.DBNoise, 2)));
        }

        /// <summary>
        /// Calculate short collar Dip limit
        /// </summary>        
        private double CalculateShortCollarDipLimit(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters, double ben, double sinI, double cosI, double sinA, double cosD, double sIsA, double P, double Q, double decErr)
        {
            var k = ConvertInfinty(1 - Math.Pow(sIsA, 2));
            k = k < MxSConstant.KValue ? MxSConstant.KValue : k;
            var sqrK = ConvertInfinty(Math.Sqrt(k));

            var dDip_B = ConvertInfinty(Conversions.RadiansToDiameter(P / (survey.NomBt * sqrK) * parameters.DBxyz));
            var dDip_G = ConvertInfinty(Conversions.RadiansToDiameter(P * P / k * parameters.DGxyz));
            var dDip_Sxy = ConvertInfinty(Conversions.RadiansToDiameter(-P * Q / k * parameters.Sxy / 100.0));
            var dDip_dBz = 0.0;
            var dDip_dDipe = ConvertInfinty((Q * Q / k - 1) * parameters.DDipe);
            var dDip_dBe = ConvertInfinty(Conversions.RadiansToDiameter(P * Q / (k * survey.NomBt)) * parameters.DBe);

            return ConvertInfinty(parameters.Sigma * Math.Sqrt(Math.Pow(dDip_B, 2) + Math.Pow(dDip_G, 2) + Math.Pow(dDip_Sxy, 2) + Math.Pow(dDip_dBz, 2) + Math.Pow(dDip_dBe, 2) + Math.Pow(dDip_dDipe, 2) + Math.Pow(parameters.DDipNoise, 2)));
        }

        /// <summary>
        /// Calculate Az limit
        /// </summary>
        private double CalculateShortCollarAzLimit(DynamicQCSurveyInput survey, DynamicQCInputParameters parameters, double ben, double sinI, double cosI, double sinA, double cosD, double sIsA, double P, double Q, double decErr)
        {
            var k = ConvertInfinty(1 - Math.Pow(sIsA, 2));
            k = k < MxSConstant.KValue ? MxSConstant.KValue : k;
            var sqrK = Math.Sqrt(k);

            var dAZ_B = ConvertInfinty(Conversions.RadiansToDiameter(1 / (ben * sqrK) * parameters.DBxyz));

            if (sinI < MxSConstant.SinIMax)
            {
                sinI = 0.0523;
            }

            var temp1 = ConvertInfinty(Q / (cosD * sinI));
            var temp2 = ConvertInfinty(P * cosI * sinA / cosD);
            var dAZ_G = ConvertInfinty(Conversions.RadiansToDiameter(Math.Sqrt(Math.Pow(temp1, 2) + Math.Pow(temp2, 2)) / k * parameters.DGxyz));
            var dAZ_Sxy = ConvertInfinty(Conversions.RadiansToDiameter(sIsA * P / (k * cosD) * parameters.Sxy / 100.0));
            var dAZ_dBz = 0.0;
            var dAZ_dDipe = ConvertInfinty(- sIsA / k * Q / cosD * parameters.DDipe);
            var dAZ_dBe = ConvertInfinty(Conversions.RadiansToDiameter(-sIsA / k * P / cosD * parameters.DBe / survey.NomBt));
            var dAZ_dDecle = decErr;

            return parameters.Sigma * Math.Sqrt(ConvertInfinty(Math.Pow(dAZ_B, 2)) + ConvertInfinty(Math.Pow(dAZ_G, 2)) + ConvertInfinty(Math.Pow(dAZ_Sxy, 2)) + ConvertInfinty(Math.Pow(dAZ_dBz, 2)) + ConvertInfinty(Math.Pow(dAZ_dBe, 2)) + ConvertInfinty(Math.Pow(dAZ_dDipe, 2)) + ConvertInfinty(Math.Pow(dAZ_dDecle, 2)));
        }
    }
}

using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Models.MFM;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Sperry.MxS.Processor.Services.Processing
{
    public class MFMProcessingService
    {
        #region Calculation
       
        public CorrectedSurveyValues Calculate(MFMInputParameter parameter)
        {
            ParametersHelper.CheckItemIsNotNull(parameter.ReferenceSurvey, "parameter.ReferenceSurvey");
            ParametersHelper.CheckItemIsNotNull(parameter.Survey, "parameter.Survey");
            parameter.Degree2Radian();

            #region Pre-process, all angle unit to radian

            //AngleToRadian(ref refSurveys);
            //sourceSurvey = AngleToRadian(sourceSurvey);
            //_dip *= Math.PI / 180.0;
            //_declination *= Math.PI / 180.0;
            //_totalCorrection *= Math.PI / 180.0;

            #endregion

            double gx, gy, gz, bx, by, bz;
            gx = parameter.Survey.Gx;
            gy = parameter.Survey.Gy;
            gz = parameter.Survey.Gz;
            bx = parameter.Survey.Bx;
            by = parameter.Survey.By;
            bz = parameter.Survey.Bz;

            var btMeasured = CommonCalculation.CalcBTotal(bx, by, bz);
            var dipMeasured = CommonCalculation.CalcDip(gx, gy, gz, bx, by, bz);
            var btDipBzMeasured = CommonCalculation.CalcBtDip(btMeasured, parameter.BTotal, dipMeasured, parameter.Dip);
            var lcAzim = CommonCalculation.CalcLcAzm(gx, gy, gz, bx, by, bz);
            var scAzim = CommonCalculation.CalcScAzm(gx, gy, gz, bx, by, bz, parameter.BTotal, parameter.Dip);
            var bvCalc = CommonCalculation.CalcBv(parameter.BTotal, parameter.Dip);
            var bhCalc = CommonCalculation.CalcBh(parameter.BTotal, parameter.Dip);
            var bzCalc = CommonCalculation.CalcBz(parameter.BTotal, parameter.Dip, parameter.Inclination, scAzim);
            var btBzCalc = CommonCalculation.CalcBtotalBz(bx, by, bzCalc);
            var dipBzCalc = CommonCalculation.CalcDipBz(bx, by, gx, gy, gz, bzCalc, btBzCalc);
            var btDipBzCalc = CommonCalculation.CalcBtDip(btBzCalc, parameter.BTotal, dipBzCalc, parameter.Dip);
            var bvBzCalc = CommonCalculation.CalcBv(btMeasured, dipMeasured);
            var bhBzCalc = CommonCalculation.CalcBh(btMeasured, dipMeasured);
            var positionValues = CommonCalculation.CalcPositionValues(parameter.Inclination, parameter.ReferenceInclination, scAzim, parameter.ReferenceSurvey.MFMScAzm, parameter.Survey.Depth, parameter.ReferenceSurvey.Depth);

            lcAzim += parameter.TotalCorrection;
            scAzim += parameter.TotalCorrection;

            parameter.Survey.Btotal = btMeasured;
            parameter.Survey.Dip = dipMeasured;
            parameter.Survey.MFMScAzm = scAzim;

            parameter.Radian2Degree();
            lcAzim = lcAzim.Radian2Degree();
            scAzim = scAzim.Radian2Degree();
            dipBzCalc = dipBzCalc.Radian2Degree();
            var result = new CorrectedSurveyValues()
            {
                BTotal = parameter.BTotal,
                Dip = parameter.Dip,
                Declination = parameter.Declination,
                Bv = bvCalc,
                Bh = bhCalc,
                BTotalBzCalc = btBzCalc,
                DipBzCalc = dipBzCalc,
                BTotalDipBzCalc = btDipBzCalc,
                BTotalDipBzMeasured = btDipBzMeasured,
                BvBzCalc = bvBzCalc,
                BhBzCalc = bhBzCalc,
                BzCalc = bzCalc,
                LongCollarAzimuth = lcAzim,
                ShortCollarAzimuth = scAzim,
                TVD = positionValues.TVD,
                NSDeparture = positionValues.NSDeparture,
                EWDeparture = positionValues.EWDeparture,
                GridConvergence = parameter.GridConvergence,
                CalculationType = MxSCalculationType.MFM
            };

            #region Post process, result angle to degree

            //AngleToDegree(ref refSurveys);
            //sourceSurvey = AngleToDegree(sourceSurvey);
            //return AngleToDegree(result);
            return result;
            #endregion
        }


        public CorrectedSurveyValues Calculate(MFMInputParameter parameter, MxSNorthReference northReference = MxSNorthReference.Magnetic)
        {
            ParametersHelper.CheckItemIsNotNull(parameter.Survey, "parameter.Survey");
            parameter.Degree2Radian();
            var totalCorrection = CommonCalculation.GetTotalCorrection(northReference, parameter.Survey.Declination, parameter.Survey.GridConvergence);
            parameter.TotalCorrection = totalCorrection;
            parameter.Radian2Degree();
            return Calculate(parameter);
        }

        #endregion

        #region Pre-process

        private Survey AngleTo(Survey angle, bool trueRadianFalseDegree)
        {
            var factor = trueRadianFalseDegree ? Math.PI / 180.0 : 180.0 / Math.PI;
            angle.Dip *= factor;
            angle.IFRDip *= factor;
            angle.IFRDec *= factor;
            angle.IIFRDec *= factor;
            angle.IIFRDec *= factor;
            angle.MFMDip *= factor;
            angle.MFMDec *= factor;
            angle.MWDInclination *= factor;
            angle.GridConvergence *= factor;
            return angle;
        }

        private Survey AngleToRadian(Survey angleInDegree)
        {
            return AngleTo(angleInDegree, true);
        }

        private Survey AngleToDegree(Survey angleInRadian)
        {
            return AngleTo(angleInRadian, false);
        }

        private CorrectedSurveyValues AngleTo(CorrectedSurveyValues surveyValue, bool trueRadianFalseDegree)
        {
            var factor = trueRadianFalseDegree ? Math.PI / 180.0 : 180.0 / Math.PI;

            surveyValue.DipCalc *= factor;
            surveyValue.DipBzCalc *= factor;

            surveyValue.Dip *= factor;
            surveyValue.Azimuth *= factor;
            surveyValue.BTotalDip *= factor;
            surveyValue.Declination *= factor;
            surveyValue.GridConvergence *= factor;
            surveyValue.Inclination *= factor;
            surveyValue.LongCollarAzimuth *= factor;
            surveyValue.ShortCollarAzimuth *= factor;
            return surveyValue;
        }

        private CorrectedSurveyValues AngleToRadian(CorrectedSurveyValues angleInDegree)
        {
            return AngleTo(angleInDegree, true);
        }

        private CorrectedSurveyValues AngleToDegree(CorrectedSurveyValues angleInRadian)
        {
            return AngleTo(angleInRadian, false);
        }

        #endregion
    }

}

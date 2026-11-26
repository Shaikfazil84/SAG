using Sperry.MxS.Core.Common.Models.Odisseus;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Sperry.MxS.Processor.Odisseus.Modules
{

    public class OdmFormat
    {
        #region Constants

        public const double RAD = 3.141592654 / 180.00;
        public const double DEGREE = 180.00 / 3.141592654;
        public const double ERATE = 15.041;
        #endregion

        #region Properties

        public bool IsModelP { get; set; }
        public bool IsEnviroP { get; set; }
        public bool IsSLdata { get; set; }
        public bool IsSDdata { get; set; }
        public virtual bool IsCopyRightAccepted { get; set; }

        #endregion

        /// <summary>
        /// Checks for validation
        /// </summary>
        /// <param name="lstParam">List of Param Objects</param>
        /// <returns>false if any list of Pparam Objects fail in validation</returns>
        public bool IsParamListEmpty(ObservableCollection<OdisseusToolCodeParams> lstParam)
        {
            foreach (OdisseusToolCodeParams param in lstParam)
            {
                if (IsParamEmpty(param))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// True if Param validation is failed
        /// </summary>
        /// <param name="param">current param</param>
        /// <returns>Validation Stauts</returns>
        private bool IsParamEmpty(OdisseusToolCodeParams param)
        {
            if (string.IsNullOrEmpty(param.SurveyLegNo.ToString())
                || param.ToolType == 0
                || param.LongSCC == 0
                || param.SAGCorrected == false //changed
                || param.StdIFRIIFR == 0
                || param.BiasSymmetric == 0
                || param.DepthStation == 0
                || param.MagneticMud == false //changed
                || param.DREFr_Float == 0
                || param.DREF_Float == 0
                || param.DREFr_Fix == 0
                || param.DREF_Fix == 0
                || param.DSF == 0
                || param.DST == 0
                || param.DSTB == 0
                || param.SAG == 0
                || param.MXY1 == 0
                || param.MXY2 == 0
                || param.AB == 0
                || param.AS == 0
                || param.MB == 0
                || param.MS == 0
                || param.AMIC == 0
                || param.AMID == 0
                || param.AMIL == 0
                || param.AMIB == 0
                || param.AZ == 0
                || param.AZrandom == 0
                || param.DBH == 0
                || param.DBHrandom == 0
                || param.MFI == 0
                || param.MFIrandom == 0
                || param.MDI == 0
                || param.MDIrandom == 0
                || param.MM == 0
                || param.AccXYBias == 0
                || param.AccZBias == 0
                || param.AccSFE == 0
                || param.AccMis == 0
                || param.GravityB == 0
                || param.GyroXYrN == 0
                || param.GyroXYB1 == 0
                || param.GyroXYB2 == 0
                || param.GyroXYGdep1 == 0
                || param.GyroXYGdep2 == 0
                || param.GyroXYGdep3 == 0
                || param.GyroXYGdep4 == 0
                || param.GyroZrN == 0
                || param.GyroZB == 0
                || param.GyroZGdep1 == 0
                || param.GyroZGdep2 == 0
                || param.GyroSFE == 0
                || param.GyroMis == 0
                || string.IsNullOrEmpty(param.RelDepth.ToString())
                || string.IsNullOrEmpty(param.Misalign.ToString())
                || string.IsNullOrEmpty(param.TrueInc.ToString())
                || string.IsNullOrEmpty(param.CompassRef.ToString())
                || param.DStringMag == 0
                || param.GyroError == 0
                || param.AzimuthRef == 0
                || param.GyroCompass == 0
                || param.ConeInclination == 0
                || param.ConeAzimuth == 0
                || param.MassUnbalInput == 0
                || param.MassUnbalSpin == 0
                || param.GyroDrift == 0
                )
            {
                return true;
            }

            return false;
        }

        public bool IsParamListSurveyLegDataEmpty(List<OdisseusToolCodeParams> lstParam)
        {
            foreach (OdisseusToolCodeParams param in lstParam)
            {
                if (IsParamSurveyLegDataEmpty(param))
                    return true;
            }

            return false;
        }

        private bool IsParamSurveyLegDataEmpty(OdisseusToolCodeParams param)
        {
            if (string.IsNullOrEmpty(param.SurveyLegNo.ToString())
                || string.IsNullOrEmpty(param.ModelType.ToString())
                || string.IsNullOrEmpty(param.ToolType.ToString())
                || string.IsNullOrEmpty(param.LongSCC.ToString())
                || string.IsNullOrEmpty(param.SAGCorrected.ToString())
                || string.IsNullOrEmpty(param.StdIFRIIFR.ToString())
                || string.IsNullOrEmpty(param.BiasSymmetric.ToString())
                || string.IsNullOrEmpty(param.DepthStation.ToString())
                || string.IsNullOrEmpty(param.MagneticMud.ToString()))
            { return true; }
            else
            {
                return false;
            }
        }

        public bool IsParamWolffDeWardtDataHasNumeric(OdisseusToolCodeParams param)
        {
            if (double.IsNaN(param.RelDepth)
                || double.IsNaN(param.Misalign)
                || double.IsNaN(param.TrueInc)
                || double.IsNaN(param.CompassRef)
                || double.IsNaN(param.DStringMag)
                || double.IsNaN(param.GyroError)
                )
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool IsParamUncertDefaultHasNumeric(OdisseusToolCodeParams param)
        {
            if (double.IsNaN(param.DREF_Float)
                || double.IsNaN(param.DREF_Fix)
                || double.IsNaN(param.DSF)
                || double.IsNaN(param.DST)
                || double.IsNaN(param.DSTB)
                || double.IsNaN(param.SAG)
                || double.IsNaN(param.MXY1)
                || double.IsNaN(param.MXY2)
                )
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool IsParamIscWsaGyroDataHasNumeric(OdisseusToolCodeParams param)
        {
            if (double.IsNaN(param.AccXYBias)
                || double.IsNaN(param.AccZBias)
                || double.IsNaN(param.AccSFE)
                || double.IsNaN(param.AccMis)
                || double.IsNaN(param.GravityB)
                || double.IsNaN(param.GyroXYrN)
                || double.IsNaN(param.GyroXYB1)
                || double.IsNaN(param.GyroXYB2)
                || double.IsNaN(param.GyroXYGdep1)
                || double.IsNaN(param.GyroXYGdep2)
                || double.IsNaN(param.GyroXYGdep3)
                || double.IsNaN(param.GyroXYGdep4)
                || double.IsNaN(param.GyroZrN)
                || double.IsNaN(param.GyroZB)
                || double.IsNaN(param.GyroZGdep1)
                || double.IsNaN(param.GyroZGdep2)
                || double.IsNaN(param.GyroSFE)
                || double.IsNaN(param.GyroMis)
                )
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool IsParamBPTypeGyroDataHasNumeric(OdisseusToolCodeParams param)
        {
            if (double.IsNaN(param.AzimuthRef)
                || double.IsNaN(param.GyroCompass)
                || double.IsNaN(param.ConeInclination)
                || double.IsNaN(param.ConeAzimuth)
                || double.IsNaN(param.MassUnbalInput)
                || double.IsNaN(param.MassUnbalSpin)
                || double.IsNaN(param.GyroDrift)
                )
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool IsParamUncertOtherModelTypetHasNumeric(OdisseusToolCodeParams param)
        {
            if (double.IsNaN(param.AB)
                || double.IsNaN(param.AS)
                || double.IsNaN(param.MB)
                || double.IsNaN(param.MS)
                || double.IsNaN(param.AMIC)
                || double.IsNaN(param.AMID)
                || double.IsNaN(param.AMIL)
                || double.IsNaN(param.AMIB)
                || double.IsNaN(param.AZ)
                || double.IsNaN(param.AZrandom)
                || double.IsNaN(param.DBH)
                || double.IsNaN(param.DBHrandom)
                || double.IsNaN(param.MFI)
                || double.IsNaN(param.MFIrandom)
                || double.IsNaN(param.MDI)
                || double.IsNaN(param.MDIrandom)
                || double.IsNaN(param.MM)
                )
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}

using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Cloud.WebApp.ProcessingTests.ModelsComparer
{
    public class CorrectedSurveyValuesObjectsEqual
    {
        public static bool IsEqual(CorrectedSurveyValues newCorrectedSurveyvalue, CorrectedSurveyValues oldCorrectedSurveyvalue)
        {
            if (//newCorrectedSurveyvalue.Id.Equals(oldCorrectedSurveyvalue.Id) &&
                 //newCorrectedSurveyvalue.CorrectedSurveyId.Equals(oldCorrectedSurveyvalue.CorrectedSurveyId)
                Math.Abs((newCorrectedSurveyvalue.Gx ?? 0) - (oldCorrectedSurveyvalue.Gx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipIIFRQCMax) - (oldCorrectedSurveyvalue.DipIIFRQCMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipIIFRQCMin) - (oldCorrectedSurveyvalue.DipIIFRQCMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipIFRQCMax) - (oldCorrectedSurveyvalue.DipIFRQCMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipIFRQCMin) - (oldCorrectedSurveyvalue.DipIFRQCMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipMFMQCMax) - (oldCorrectedSurveyvalue.DipMFMQCMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipMFMQCMin) - (oldCorrectedSurveyvalue.DipMFMQCMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BtDipNomMax) - (oldCorrectedSurveyvalue.BtDipNomMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipNomMax) - (oldCorrectedSurveyvalue.DipNomMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipNomMin) - (oldCorrectedSurveyvalue.DipNomMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalNomMax) - (oldCorrectedSurveyvalue.BTotalNomMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalNomMin) - (oldCorrectedSurveyvalue.BTotalNomMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.AzRSSMax) - (oldCorrectedSurveyvalue.AzRSSMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.AzRSSMin) - (oldCorrectedSurveyvalue.AzRSSMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalIIFRQCMin) - (oldCorrectedSurveyvalue.BTotalIIFRQCMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalIIFRQCMax) - (oldCorrectedSurveyvalue.BTotalIIFRQCMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalIFRQCMin) - (oldCorrectedSurveyvalue.BTotalIFRQCMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalIFRQCMax) - (oldCorrectedSurveyvalue.BTotalIFRQCMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalMFMQCMin) - (oldCorrectedSurveyvalue.BTotalMFMQCMin)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalMFMQCMax) - (oldCorrectedSurveyvalue.BTotalMFMQCMax)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Depth) - (oldCorrectedSurveyvalue.Depth)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Gy ?? 0) - (oldCorrectedSurveyvalue.Gy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Gz ?? 0) - (oldCorrectedSurveyvalue.Gz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Bx ?? 0) - (oldCorrectedSurveyvalue.Bx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.By ?? 0) - (oldCorrectedSurveyvalue.By ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Bz ?? 0) - (oldCorrectedSurveyvalue.Bz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.GTotal) - (oldCorrectedSurveyvalue.GTotal)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.GxyzInclination) - (oldCorrectedSurveyvalue.GxyzInclination)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Goxy) - (oldCorrectedSurveyvalue.Goxy)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Boxy) - (oldCorrectedSurveyvalue.Boxy)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotal) - (oldCorrectedSurveyvalue.BTotal)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalDip) - (oldCorrectedSurveyvalue.BTotalDip)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalCalc) - (oldCorrectedSurveyvalue.BTotalCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalBzCalc) - (oldCorrectedSurveyvalue.BTotalBzCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalDipBzCalc) - (oldCorrectedSurveyvalue.BTotalDipBzCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BTotalDipBzMeasured) - (oldCorrectedSurveyvalue.BTotalDipBzMeasured)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Bv) - (oldCorrectedSurveyvalue.Bv)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BvBzCalc) - (oldCorrectedSurveyvalue.BvBzCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BvCalc) - (oldCorrectedSurveyvalue.BvCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Bh) - (oldCorrectedSurveyvalue.Bh)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BhCalc) - (oldCorrectedSurveyvalue.BhCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BhBzCalc) - (oldCorrectedSurveyvalue.BhBzCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.BzCalc) - (oldCorrectedSurveyvalue.BzCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Dip) - (oldCorrectedSurveyvalue.Dip)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipCalc) - (oldCorrectedSurveyvalue.DipCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.DipBzCalc) - (oldCorrectedSurveyvalue.DipBzCalc)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Azimuth) - (oldCorrectedSurveyvalue.Azimuth)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.LongCollarAzimuth) - (oldCorrectedSurveyvalue.LongCollarAzimuth)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.ShortCollarAzimuth) - (oldCorrectedSurveyvalue.ShortCollarAzimuth)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.NSDeparture) - (oldCorrectedSurveyvalue.NSDeparture)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.EWDeparture) - (oldCorrectedSurveyvalue.EWDeparture)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.TVD) - (oldCorrectedSurveyvalue.TVD)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.HighSide) - (oldCorrectedSurveyvalue.HighSide)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Declination) - (oldCorrectedSurveyvalue.Declination)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.Inclination) - (oldCorrectedSurveyvalue.Inclination)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.GridConvergence) - (oldCorrectedSurveyvalue.GridConvergence)) <= 0.00001
                && Math.Abs((newCorrectedSurveyvalue.HighSide) - (oldCorrectedSurveyvalue.HighSide)) <= 0.00001
                && newCorrectedSurveyvalue.CalculationType == oldCorrectedSurveyvalue.CalculationType
                && newCorrectedSurveyvalue.Deleted == oldCorrectedSurveyvalue.Deleted
                && newCorrectedSurveyvalue.Expired == oldCorrectedSurveyvalue.Expired
               )
            {
                return true;
            }
            return false;
        }
    }
}

using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class ShortSurveyObjectsEqual
    {
        public static bool IsEqual(ShortSurvey newShortSurvey, ShortSurvey oldShortSurvey)
        {
            if (newShortSurvey.Id.Equals(oldShortSurvey.Id)
                && newShortSurvey.RunId.Equals(oldShortSurvey.RunId)
                && Math.Abs((newShortSurvey.Depth) - (oldShortSurvey.Depth)) <= 0.00001
                && Math.Abs((newShortSurvey.Inclination ?? 0) - (oldShortSurvey.Inclination ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.Azimuth ?? 0) - (oldShortSurvey.Azimuth ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.GTotal ?? 0) - (oldShortSurvey.GTotal ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.BTotal ?? 0) - (oldShortSurvey.BTotal ?? 0)) <= 0.00001
                && newShortSurvey.SurveyType == oldShortSurvey.SurveyType
                && Math.Abs((newShortSurvey.NorthSouth ?? 0) - (oldShortSurvey.NorthSouth ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.EastWest ?? 0) - (oldShortSurvey.EastWest ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.Easting ?? 0) - (oldShortSurvey.Easting ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.Northing ?? 0) - (oldShortSurvey.Northing ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.Latitude ?? 0) - (oldShortSurvey.Latitude ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.Longitude ?? 0) - (oldShortSurvey.Longitude ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.TVD ?? 0) - (oldShortSurvey.TVD ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.TVDss ?? 0) - (oldShortSurvey.TVDss ?? 0)) <= 0.00001
                && newShortSurvey.Enabled == oldShortSurvey.Enabled
                && newShortSurvey.AzimuthType == oldShortSurvey.AzimuthType
                && newShortSurvey.ImportSource == oldShortSurvey.ImportSource
                && Math.Abs((newShortSurvey.CourseLength ?? 0) - (oldShortSurvey.CourseLength ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SigmaN ?? 0) - (oldShortSurvey.SigmaN ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SigmaE ?? 0) - (oldShortSurvey.SigmaE ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SigmaV ?? 0) - (oldShortSurvey.SigmaV ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SigmaL ?? 0) - (oldShortSurvey.SigmaL ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SigmaH ?? 0) - (oldShortSurvey.SigmaH ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SigmaA ?? 0) - (oldShortSurvey.SigmaA ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.BiasN ?? 0) - (oldShortSurvey.BiasN ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.BiasE ?? 0) - (oldShortSurvey.BiasE ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.BiasV ?? 0) - (oldShortSurvey.BiasV ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.BiasH ?? 0) - (oldShortSurvey.BiasH ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.BiasL ?? 0) - (oldShortSurvey.BiasL ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.BiasA ?? 0) - (oldShortSurvey.BiasA ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CorrHL ?? 0) - (oldShortSurvey.CorrHL ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CorrHA ?? 0) - (oldShortSurvey.CorrHA ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CorrLA ?? 0) - (oldShortSurvey.CorrLA ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.HMajSA ?? 0) - (oldShortSurvey.HMajSA ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.HMinSA ?? 0) - (oldShortSurvey.HMinSA ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.RotAng ?? 0) - (oldShortSurvey.RotAng ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SemiAx1 ?? 0) - (oldShortSurvey.SemiAx1 ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SemiAx2 ?? 0) - (oldShortSurvey.SemiAx2 ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.SemiAx3 ?? 0) - (oldShortSurvey.SemiAx3 ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CovNN ?? 0) - (oldShortSurvey.CovNN ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CovNE ?? 0) - (oldShortSurvey.CovNE ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CovNV ?? 0) - (oldShortSurvey.CovNV ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CovEE ?? 0) - (oldShortSurvey.CovEE ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CovEV ?? 0) - (oldShortSurvey.CovEV ?? 0)) <= 0.00001
                && Math.Abs((newShortSurvey.CovVV ?? 0) - (oldShortSurvey.CovVV ?? 0)) <= 0.00001
                && (newShortSurvey.ToolCode ?? "").Equals(oldShortSurvey.ToolCode ?? "")
                && DateTime.Equals(newShortSurvey.DateTime, oldShortSurvey.DateTime)
                //&& (newShortSurvey.CreatedBy ?? "").Equals(oldShortSurvey.CreatedBy ?? "")
                //&& (newShortSurvey.LastEditedBy ?? "").Equals(oldShortSurvey.LastEditedBy ?? "")
                //&& DateTime.Equals(newShortSurvey.CreatedTime, oldShortSurvey.CreatedTime)
                //&& DateTime.Equals(newShortSurvey.LastEditedTime, oldShortSurvey.LastEditedTime)
                
                )
            {
                return true;
            }
            return false;
        }
    }
}

using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class BGSDataPointObjectsEqual
    {
        public static bool IsEqual(BGSDataPoint newBgsDataPoint, BGSDataPoint oldBgsDataPoint)
        {
            if (newBgsDataPoint.Id.Equals(oldBgsDataPoint.Id)
                && newBgsDataPoint.CorrectedSurveyId.Equals(oldBgsDataPoint.CorrectedSurveyId)
                && Math.Abs((newBgsDataPoint.Inclination) - (oldBgsDataPoint.Inclination)) <= 0.00001
                && Math.Abs((newBgsDataPoint.Declination) - (oldBgsDataPoint.Declination)) <= 0.00001
                && Math.Abs((newBgsDataPoint.TotalIntensity) - (oldBgsDataPoint.TotalIntensity)) <= 0.00001
                && Math.Abs((newBgsDataPoint.Longitude) - (oldBgsDataPoint.Longitude)) <= 0.00001
                && Math.Abs((newBgsDataPoint.Latitude) - (oldBgsDataPoint.Latitude)) <= 0.00001
                && Math.Abs((newBgsDataPoint.TVDss) - (oldBgsDataPoint.TVDss)) <= 0.00001
                )
            {
                return true;
            }
            return false;
        }
    }
}

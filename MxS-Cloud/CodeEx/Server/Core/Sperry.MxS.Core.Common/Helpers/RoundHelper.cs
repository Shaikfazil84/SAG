using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Helpers
{
    public static class RoundHelper
    {
        public static void CorrectAzimuth(Well well)
        {
            if (well.Runs == null)
                return;
            foreach (var run in well.Runs)
            {
                if (run.State == MxSState.Deleted)
                    continue;
                run.ToolfaceOffset = Limit360(run.ToolfaceOffset);

                foreach (var rawSurvey in run.GetAllRawSurveys())
                {
                    if (rawSurvey.State == MxSState.Added || rawSurvey.State == MxSState.Modified)
                    {
                        rawSurvey.Azimuth = Limit360(rawSurvey.Azimuth);
                        rawSurvey.MWDLongCollar = Limit360(rawSurvey.MWDLongCollar);
                        rawSurvey.MWDShortCollar = Limit360(rawSurvey.MWDShortCollar);
                    }
                }

                foreach (var correctedSurvey in run.GetCorrectedSurveys())
                {
                    if (correctedSurvey.State == MxSState.Added || correctedSurvey.State == MxSState.Modified)
                    {
                        correctedSurvey.RigAzimuthLC = Limit360(correctedSurvey.RigAzimuthLC);
                        correctedSurvey.RigAzimuthSC = Limit360(correctedSurvey.RigAzimuthSC);
                        correctedSurvey.MWDLongCollar = Limit360(correctedSurvey.MWDLongCollar);
                        correctedSurvey.MWDShortCollar = Limit360(correctedSurvey.MWDShortCollar);
                        correctedSurvey.SolAzmLc = Limit360(correctedSurvey.SolAzmLc);
                        correctedSurvey.SolAzmSc = Limit360(correctedSurvey.SolAzmSc);
                        correctedSurvey.SolAzm = Limit360(correctedSurvey.SolAzm);
                        if (correctedSurvey.Values != null)
                            foreach (var value in correctedSurvey.Values)
                            {
                                if (value.State == MxSState.Added || value.State == MxSState.Modified)
                                {
                                    value.Azimuth = Limit360(value.Azimuth);
                                    value.LongCollarAzimuth = Limit360(value.LongCollarAzimuth);
                                    value.ShortCollarAzimuth = Limit360(value.ShortCollarAzimuth);
                                }
                            }
                    }
                }

            }
        }

        public static double? Limit360(double? value)
        {
            if (value.HasValue)
            {
                return Limit360(value.Value);
            }
            else
            {
                return value;
            }
        }

        public static double Limit360(double value)
        {
            const double limit = 360;
            double remind = value % limit;
            if (remind < 0)
                remind += limit;
            return remind;
        }
    }
}

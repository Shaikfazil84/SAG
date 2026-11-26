using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Processor.Common.Helper
{
    public class SurveyValidator
    {
        private const string EmptySurveySolutionErrorMessage = "Corresponding solution could not be found. End Depth and Pumps should be matching to the survey being processed.";
        private const string EmptyBsGxErrorMessage = "Survey cannot be processed with null G or B values. Enter either G or B values to process the survey.";
        private const string MessageForSurveyWithZeroDepth = "Input survey depth is zero.";

        public bool ValidateCorrectedSurvey(CorrectedSurvey correctedSurvey)
        {
            try
            {
                if (correctedSurvey == null) throw new ArgumentNullException("correctedSurvey");
                if (correctedSurvey.Depth.CompareDouble(0)) throw new Exception(MessageForSurveyWithZeroDepth);
                if (correctedSurvey.RawSurvey == null) throw new ArgumentNullException("rawSurvey");
                correctedSurvey.UpdateSolution();
                if (!correctedSurvey.HasSolution())
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = EmptySurveySolutionErrorMessage;  //"Find corresponding solution failed!";
                    return false;
                }

                //moved to before the getSolution as no need to get the solution if the depth is incorrect.
                if (correctedSurvey.Depth <= 0)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = "Corrected survey depth must bigger than zero!";
                    return false;
                }

                if (!correctedSurvey.RawSurvey.HasSolution())
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = EmptySurveySolutionErrorMessage;  //"Find corresponding solution failed!";
                    return false;
                }

                if (!CheckBsGsHaveValues(correctedSurvey))
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                if (correctedSurvey != null)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = "Exception: " + ex.Message;
                }
                return false;
            }
        }

        public bool ValidateRawSurvey(RawSurvey rawSurvey)
        {
            if (rawSurvey == null) throw new ArgumentNullException("rawSurvey");
            if (rawSurvey.Run == null) throw new ArgumentNullException("run");
            if (rawSurvey.Run.Well == null) throw new ArgumentNullException("well");
            // if (rawSurvey.Run.Solutions == null) throw new ArgumentNullException("solution");
            //   if (rawSurvey.Run.RawSurveys == null) throw new ArgumentNullException("rawSurveys");
            if (rawSurvey.Depth.CompareDouble(0)) throw new Exception(MessageForSurveyWithZeroDepth);
            var correctedSurvey = rawSurvey.CorrectedSurvey;
            var checkSurvey = correctedSurvey;// survey.CreateDefaultCorrectedSurvey();
            if (!CheckBsGsHaveValues(checkSurvey)) return false;

            if (rawSurvey.Depth < 0)
            {
                if (correctedSurvey != null)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = "Skipping survey invalid depth!";
                }
                return false;
            }

            if (rawSurvey.Bx + rawSurvey.By + GetBzForSpecialShortCollar(checkSurvey) == 0 ||
                   rawSurvey.Gx + rawSurvey.Gy + rawSurvey.Gz == 0)
            {
                if (correctedSurvey != null)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = EmptyBsGxErrorMessage;
                }
                return false;
            }

            // Solution solution = rawSurvey.Run.FindSolutions( rawSurvey.Depth, rawSurvey.PumpStatus).FirstOrDefault();
            Solution solution = rawSurvey.Solution;
            if (solution == null)
            {
                if (correctedSurvey != null)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = EmptySurveySolutionErrorMessage; // "Find corresponding solution failed!";
                }
                return false;
            }
            return true;
        }

        private double GetBzForSpecialShortCollar(CorrectedSurvey survey)
        {
            if (survey == null) return double.NaN;
            if (survey.Solution != null && survey.Solution.SolutionType == MxSSolutionType.ShortCollar && !survey.Bz.HasValue) return 0;
            return survey.Bz.Value;
        }

        private bool CheckBsGsHaveValues(CorrectedSurvey survey)
        {
            bool? isShortSurvey = survey?.RawSurvey?.IsShortSurvey();
            if (isShortSurvey != null && !isShortSurvey.Value)
            {
                if (!survey.Bx.HasValue ||
                !survey.By.HasValue ||
                !survey.Bz.HasValue
                && (survey.Solution == null || (survey.Solution != null && survey.Solution.SolutionType != MxSSolutionType.ShortCollar)) ||
                !survey.Gx.HasValue ||
                !survey.Gy.HasValue ||
                !survey.Gz.HasValue)
                {
                    survey.SurveyStatus = MxSSurveyStatus.Error;
                    survey.ErrorMessage = EmptyBsGxErrorMessage;
                    return false;
                }
            }
            return true;
        }
    }
}
